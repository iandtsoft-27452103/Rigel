Imports System.Drawing
Imports System.Numerics
Imports System.Runtime.InteropServices
Imports System.Threading
Module MCTS
    'I do not use array intentionally.
    Public mcts_tree0 As MCTSTree
    Public mcts_tree1 As MCTSTree
    Public mcts_tree2 As MCTSTree
    Public mcts_tree3 As MCTSTree
    Public mcts_tree4 As MCTSTree
    Public mcts_tree5 As MCTSTree
    Public Function InitNode() As Node
        Dim nd As Node
        nd = New Node
        With nd
            .Color = Black
            .ParentIndex = Integer.MaxValue
            .ThisIndex = Integer.MaxValue
            .TrialCount = 0
            .PlayoutCount = 0
            .WinCount = 0
            .DrawCount = 0
            .LostCount = 0
            .EvalCount = 0
            .WinRateSum = 0.0F
            .LostRateSum = 0.0F
            .IsLeaf = True
            .ChildIndexes = New List(Of Integer)
            .Move = 0
            .PolicyResult = 0.0F
        End With
        Return nd
    End Function
    Public Function InitMCTSTree(ByVal bt As BoardTree) As MCTSTree
        Dim mcts_t As MCTSTree
        mcts_t = New MCTSTree
        With mcts_t
            .BTree = bt.DeepCopy()
            .NodeList = New List(Of Node)
            .PlayOutCount = 0
            .RootOutput = Array.Empty(Of Single)()
            .ValueLambda = 0.5F
            .nthr = 30
            .TaskNumber = 0
            .SearchTimeLimit = 0
            .TimeBuffer = 500
            .sw = New Stopwatch()
            .queue_from_main_thread_p = New Queue(Of String)()
            .queue_to_main_thread_p = New Queue(Of String)
            .queue_from_main_thread_v = New Queue(Of String)()
            .queue_to_main_thread_v = New Queue(Of String)
            .tt = New TT2()
            .tt.value = New Dictionary(Of UInt128, Single)
            .is_abort = False
            .is_finished = False
        End With
        Return mcts_t
    End Function

    'TotalParam is not implemented.
    Public Function TotalParam(ByVal num_tasks As Integer, ByRef f As List(Of Single), ByRef t As List(Of Integer), ByVal use_draw As Boolean) As List(Of Integer)
        Dim value_max As Integer
        Dim max_index As Integer
        Dim limit As Integer
        Dim num_root_moves As Integer
        Dim trial_count_array As List(Of Integer)
        Dim win_rate_array As List(Of Single)
        Dim return_moves As List(Of Integer)
        Dim return_win_rate_array As List(Of Single)
        Dim return_trial_count_array As List(Of Integer)
        Dim i As Integer
        Dim j As Integer
        Dim temp_tree As MCTSTree

        trial_count_array = New List(Of Integer)
        win_rate_array = New List(Of Single)
        return_trial_count_array = New List(Of Integer)
        return_moves = New List(Of Integer)
        return_win_rate_array = New List(Of Single)
        num_root_moves = mcts_tree0.BTree.RootMoves.Count()

        Select Case num_root_moves
            Case 1
                limit = 1
            Case 2
                limit = 2
            Case Else
                limit = 3
        End Select

        If num_tasks > 0 Then
            For i = 1 To num_tasks - 1
                For j = 0 To num_root_moves - 1
                    temp_tree = GetMCTSObject(i)
                    mcts_tree0.NodeList(j + 1).TrialCount += temp_tree.NodeList(j + 1).TrialCount
                    mcts_tree0.NodeList(j + 1).WinCount += temp_tree.NodeList(j + 1).WinCount
                    mcts_tree0.NodeList(j + 1).DrawCount += temp_tree.NodeList(j + 1).DrawCount
                    mcts_tree0.NodeList(j + 1).LostCount += temp_tree.NodeList(j + 1).LostCount
                Next j
            Next i
        End If
        For i = 0 To num_root_moves - 1
            trial_count_array.Add(mcts_tree0.NodeList(i + 1).TrialCount)
        Next i
        For i = 0 To num_root_moves - 1
            If use_draw = True Then
                If trial_count_array(i) = 0 Then
                    win_rate_array.Add(0)
                Else
                    win_rate_array.Add(CSng(mcts_tree0.NodeList(i + 1).WinCount) + CSng(mcts_tree0.NodeList(i + 1).DrawCount) * 0.5 / CSng(trial_count_array(i)))
                End If
            Else
                If trial_count_array(i) = 0 Then
                    win_rate_array.Add(0)
                Else
                    win_rate_array.Add(CSng(mcts_tree0.NodeList(i + 1).WinCount) / CSng(trial_count_array(i)))
                End If
            End If
        Next i

        For i = 0 To limit - 1
            value_max = trial_count_array.Max()
            max_index = Array.IndexOf(trial_count_array.ToArray(), value_max)
            return_trial_count_array.Add(trial_count_array(max_index))
            trial_count_array(max_index) = Integer.MinValue
            return_moves.Add(mcts_tree0.BTree.RootMoves(max_index))
            return_win_rate_array.Add(win_rate_array(max_index))
        Next i

        f = return_win_rate_array
        t = return_trial_count_array

        Return return_moves
    End Function
    'Before calling this function, You must initialize MCTSTree object.
    Public Function GetMCTSObject(ByVal i As Integer)
        Dim obj As MCTSTree
        Select Case i
            Case 0
                obj = mcts_tree0
            Case 1
                obj = mcts_tree1
            Case 2
                obj = mcts_tree2
            Case 3
                obj = mcts_tree3
            Case 4
                obj = mcts_tree4
            Case 5
                obj = mcts_tree5
        End Select
        Return obj
    End Function
    Public Sub GenRootMoves(ByRef m As MCTSTree)
        Dim moves As Integer() = New Integer(Square_NB - 1) {}
        Dim sq As Integer
        Dim index As Integer = 0
        Dim bb = m.BTree.BB_Empty.DeepCopy()
        While bb.BBTest() > 0
            sq = bb.Square()
            bb = bb.BBXor(Tbl.ABB_Mask(sq))
            If IsMoveValid(m.BTree, sq, m.BTree.RootColor) Then
                moves(index) = sq
                index += 1
            End If
        End While
        For j = 0 To index - 1
            m.BTree.RootMoves.Add(moves(j))
        Next j
    End Sub

    Public Sub Root(ByRef mcts_t As MCTSTree)
        Dim root_node As Node
        Dim node As Node
        Dim i As Integer
        Dim elapsed As Long
        Dim t As Integer
        Dim u As Single
        Dim q As Single
        Dim ucb1_array As Single()
        Dim max_index As Integer
        Dim bt As BoardTree = New BoardTree
        Dim result As Integer
        'Dim result_array As List(Of Single)
        'result_array = New List(Of Single)
        With mcts_t
            .NodeList.Clear()
            root_node = InitNode()
            root_node.ThisIndex = 0
            .NodeList.Add(root_node)
            For i = 0 To .BTree.RootMoves.Count() - 1
                node = InitNode()
                node.Color = .BTree.RootColor
                node.Move = .BTree.RootMoves(i)
                node.ParentIndex = 0
                node.ThisIndex = i + 1
                .NodeList(0).ChildIndexes.Add(i + 1)
                node.PolicyResult = .RootOutput(i)
                'result_array(i) = .RootOutput(i)
                .NodeList.Add(node)
            Next i


            While True
                elapsed = .sw.ElapsedMilliseconds
                If .SearchTimeLimit < elapsed Then
                    Exit While
                End If

                If .is_abort = True Then
                    Exit While
                End If

                ucb1_array = New Single(.BTree.RootMoves.Count() - 1) {}
                t = 0
                i = 1
                While i < .BTree.RootMoves.Count()
                    t += .NodeList(i).PlayoutCount
                    i += 1
                End While
                i = 1
                While i < .BTree.RootMoves.Count()
                    u = .NodeList(i).PolicyResult * CSng(Math.Sqrt(t)) / CSng(.NodeList(i).PlayoutCount + 1)
                    q = 0.0F
                    If .NodeList(i).EvalCount > 0 And .NodeList(i).PlayoutCount > 0 Then
                        q = (CSng(1 - .ValueLambda) * (.NodeList(i).WinRateSum / CSng(.NodeList(i).EvalCount)) + .ValueLambda * (CSng(.NodeList(i).WinCount) / CSng(.NodeList(i).PlayoutCount)))
                    End If
                    ucb1_array(i - 1) = u + q
                    i += 1
                End While

                max_index = Array.IndexOf(ucb1_array, ucb1_array.Max()) + 1
                .BTree.DoMove(.BTree.RootMoves(max_index - 1), .BTree.RootColor, 1)
                If .NodeList(max_index).IsLeaf = True Then
                    elapsed = .sw.ElapsedMilliseconds
                    If .SearchTimeLimit < (elapsed + .TimeBuffer) Then
                        Exit While
                    End If
                    If .is_abort = True Then
                        Exit While
                    End If
                    If .NodeList(max_index).TrialCount >= .nthr Then
                        ExpandNode(mcts_t, .BTree.RootColor Xor 1, max_index, .BTree.Ply + 1)
                        If .is_abort = True Then
                            Exit While
                        End If
                    Else
                        bt.Init()
                        bt = .BTree.DeepCopy()
                        result = PlayOut(bt, .BTree.RootColor Xor 1, max_index, .BTree.Ply + 1)
                        EvalNode(mcts_t, max_index, .BTree.RootColor Xor 1)
                        If .is_abort = True Then
                            Exit While
                        End If
                        UpdateParam(mcts_t, max_index, result)
                    End If
                Else

                    elapsed = .sw.ElapsedMilliseconds
                    If .SearchTimeLimit < (elapsed + .TimeBuffer) Then
                        Exit While
                    End If
                    If .is_abort = True Then
                        Exit While
                    End If
                    DescendNode(mcts_t, .BTree.RootColor Xor 1, max_index, .nthr, .BTree.Ply + 1)
                End If
                .BTree.UnDoMove(.BTree.RootMoves(max_index - 1), .BTree.RootColor, 1)
            End While
        End With
    End Sub


    Private Sub ExpandNode(ByRef mcts_t As MCTSTree, ByVal c As Integer, ByVal parent_index As Integer, ByVal ply As Integer)
        Dim current_index As Integer
        Dim flag As Boolean = False
        Dim str_throw As String
        Dim str_receive As String
        Dim s As String()
        Dim s2 As String()
        Dim moves As List(Of Integer) = New List(Of Integer)
        Dim i As Integer
        Dim m As Integer
        Dim result As Integer
        With mcts_t
            str_throw = .BTree.BoardToString()
            str_throw = "p," & str_throw
            .queue_to_main_thread_p.Enqueue(str_throw)
            While .queue_from_main_thread_p.Count() = 0
                Thread.Sleep(1)
                If .is_abort Then
                    Return
                End If
            End While
            str_receive = .queue_from_main_thread_p.Dequeue() ' The data format is as "SQ0 0.65,SQ1 0.25,SQ2 0.1".
            s = str_receive.Split(",")
            moves.Clear()
            For i = 0 To s.Length() - 1
                Dim n As Node = New Node()
                n.Init()
                n.Color = c
                s2 = s(i).Split(" ")
                m = CInt(s2(0))
                If IsMoveValid(.BTree, m, c) = False Then
                    Continue For
                End If
                .BTree.DoMove(m, c, ply)
                n.ThisIndex = .NodeList.Count()
                n.ParentIndex = .NodeList(parent_index).ThisIndex
                n.Move = m
                moves.Add(m)
                .NodeList(parent_index).ChildIndexes.Add(n.ThisIndex)
                n.PolicyResult = CSng(s2(1)) 'Softmax function is already executed.
                .NodeList.Add(n)
                current_index = n.ThisIndex
                Dim bt As BoardTree = New BoardTree()
                bt.Init()
                bt = .BTree.DeepCopy()
                result = PlayOut(bt, c Xor 1, current_index, ply + 1)
                EvalNode(mcts_t, current_index, c Xor 1)
                UpdateParam(mcts_t, current_index, result)
                .BTree.UnDoMove(m, c, ply)
                flag = True
            Next
            If flag Then
                .NodeList(parent_index).IsLeaf = False
            End If
        End With
    End Sub

    Public Function PlayOut(ByRef temp_bt As BoardTree, ByVal start_color As Integer, ByVal node_index As Integer, ByVal temp_ply As Integer) As Integer
        Const ply_max As Integer = Square_NB + 1
        Dim result As Integer = 2
        Dim ply As Integer = temp_ply
        Dim color As Integer = start_color
        Dim pass_cnt As Integer = 0
        Dim legal_move_list As List(Of Integer) = New List(Of Integer)
        Dim moves As Integer() = New Integer(Square_NB - 1) {}
        Dim sq As Integer
        Dim index As Integer
        While ply < ply_max
                index = 0
                legal_move_list.Clear()
                Dim limit As Integer = 0
                Dim bb_empty = temp_bt.BB_Empty.DeepCopy()
                While bb_empty.BBTest() > 0
                    sq = bb_empty.Square()
                    bb_empty = bb_empty.BBXor(Tbl.ABB_Mask(sq))
                    If IsMoveValid(temp_bt, sq, temp_bt.RootColor) Then
                        moves(index) = sq
                        index += 1
                    End If
                End While
                For j = 0 To index - 1
                    legal_move_list.Add(moves(j))
                Next
                If ply = ply_max - 1 And legal_move_list.Count() > 0 Then
                    If CountTexture(temp_bt) = 0 Then
                        If temp_bt.RootColor = 0 Then
                            result = 0 ' Root color is the winner.
                        Else
                            result = 1 'Opponent color is the winner.
                        End If
                    Else
                        If temp_bt.RootColor = 0 Then
                            result = 1 ' Opponent color is the winner.
                        Else
                            result = 0 'Root color is the winner.
                        End If
                    End If
                    Exit While
                End If
                If pass_cnt < 2 Then
                    If legal_move_list.Count() = 0 Then
                        pass_cnt += 1
                        Continue While
                    End If
                Else
                    If CountTexture(temp_bt) = 0 Then
                        If temp_bt.RootColor = 0 Then
                            result = 0 ' Root color is the winner.
                        Else
                            result = 1 'Opponent color is the winner.
                        End If
                    Else
                        If temp_bt.RootColor = 0 Then
                            result = 1 ' Opponent color is the winner.
                        Else
                            result = 0 'Root color is the winner.
                        End If
                    End If
                    Exit While
                End If
                Dim random As Random = New Random
                Dim n As Integer = random.Next(legal_move_list.Count() - 1)
                temp_bt.DoMove(legal_move_list(n), color, ply)
                color = color Xor 1
                ply += 1
        End While
        Return result
    End Function

    Public Function CountTexture(ByVal bt As BoardTree) As Integer
        Dim black_count As Integer = 0
        Dim white_count As Integer = 0
        Dim i As Integer
        Dim j As Integer
        Dim sq As Integer
        Dim limit As Integer
        Dim count As Integer
        For i = 0 To Square_NB - 1
            limit = Tbl.PosCrossTable(i).Count() - 1
            count = 0
            For j = 0 To limit
                sq = Tbl.PosCrossTable(i)(j)
                If bt.SeqNumberTable(0, sq) <> Seq_Max Then
                    count += 1
                End If
            Next j
            If count = limit Then
                black_count += 1
            End If
        Next i
        For i = 0 To Square_NB - 1
            limit = Tbl.PosCrossTable(i).Count() - 1
            count = 0
            For j = 0 To limit
                sq = Tbl.PosCrossTable(i)(j)
                If bt.SeqNumberTable(1, sq) <> Seq_Max Then
                    count += 1
                End If
            Next j
            If count = limit Then
                white_count += 1
            End If
        Next i
        If black_count > white_count + 7 Then
            Return 0 'black_win
        End If
        Return 1 'white win
    End Function

    Private Sub EvalNode(ByRef mcts_t As MCTSTree, ByVal node_index As Integer, ByVal c As Integer)
        Dim f As Single
        Dim str_throw As String
        Dim str_receive As String
        Dim v As Single
        With mcts_t
            If .tt.value.TryGetValue(.BTree.CurrentHash, f) <> False Then
                .NodeList(node_index).WinRateSum = 1 - f
                .NodeList(node_index).LostRateSum = f
                .NodeList(node_index).EvalCount += 1
                Return
            End If
            str_throw = .BTree.BoardToString()
            str_throw = "v," & str_throw
            .queue_to_main_thread_v.Enqueue(str_throw)
            While .queue_from_main_thread_v.Count = 0
                Thread.Sleep(1)
                If .is_abort = True Then
                    Return
                End If
            End While
            str_receive = .queue_from_main_thread_v.Dequeue() 'string data format is like "0.65" .
            .queue_from_main_thread_v.Clear()
            v = CSng(str_receive)
            .NodeList(node_index).WinRateSum = 1 - v
            .NodeList(node_index).LostRateSum = v
            .NodeList(node_index).EvalCount += 1
            .tt.value.TryAdd(.BTree.CurrentHash, v)
        End With
    End Sub
    Private Sub UpdateParam(ByRef mcts_t As MCTSTree, ByVal node_index As Integer, ByVal result As Integer)
        Dim current_node As Node
        Dim delta As Single
        Dim delta2 As Single
        Dim index As Integer
        With mcts_t
            .NodeList(node_index).TrialCount += 1
            If result = 0 Then
                If .NodeList(node_index).Color = .BTree.RootColor Then
                    .NodeList(node_index).WinCount += 1
                Else
                    .NodeList(node_index).LostCount += 1
                End If
            ElseIf result = 1 Then
                If .NodeList(node_index).Color = .BTree.RootColor Then
                    .NodeList(node_index).LostCount += 1
                Else
                    .NodeList(node_index).WinCount += 1
                End If
            Else
                .NodeList(node_index).DrawCount += 1
            End If
            current_node = .NodeList(node_index)
            If current_node.Color = .BTree.RootColor Then
                delta = .NodeList(node_index).WinRateSum
                delta2 = .NodeList(node_index).LostRateSum
            Else
                delta = .NodeList(node_index).LostRateSum
                delta2 = .NodeList(node_index).WinRateSum
            End If
            If current_node.ParentIndex = 0 Then
                Return
            End If
            While True
                index = current_node.ParentIndex
                current_node = .NodeList(index)
                .NodeList(index).TrialCount += 1
                .NodeList(index).PlayoutCount += 1
                If result = 0 Then
                    If .NodeList(index).Color = .BTree.RootColor Then
                        .NodeList(index).WinCount += 1
                    Else
                        .NodeList(index).LostCount += 1
                    End If
                ElseIf result = 1 Then
                    If .NodeList(index).Color = .BTree.RootColor Then
                        .NodeList(index).LostCount += 1
                    Else
                        .NodeList(index).WinCount += 1
                    End If
                Else
                    .NodeList(index).DrawCount += 1
                End If
                If current_node.Color = .BTree.RootColor Then
                    .NodeList(index).WinRateSum += delta
                    .NodeList(index).LostRateSum += delta2
                Else
                    .NodeList(index).WinRateSum += delta2
                    .NodeList(index).LostRateSum += delta
                End If
                .NodeList(index).EvalCount += 1
                If current_node.ParentIndex = 0 Then
                    Exit While
                End If
            End While
        End With
    End Sub
    Private Sub DescendNode(ByRef mcts_t As MCTSTree, ByVal c As Integer, ByVal node_index As Integer, ByVal nthr As Integer, ByVal ply As Integer)
        Dim idx As Integer
        Dim flag As Boolean
        Dim elapsed As Long
        Dim t As Integer
        Dim i As Integer
        Dim u As Single
        Dim q As Single
        Dim ucb1_array As Single()
        Dim max_index As Integer
        Dim bt As BoardTree
        Dim result As Integer
        Dim current_node As Node
        Dim temp_color As Integer
        Dim index As Integer
        With mcts_t
            If .NodeList(node_index).ChildIndexes.Count = 0 Then
                Return
            End If
            idx = 0
            flag = False
            While True
                elapsed = mcts_t.sw.ElapsedMilliseconds
                If .SearchTimeLimit < (elapsed + .TimeBuffer) Then
                    Exit While
                End If
                If .is_abort = True Then
                    Exit While
                End If
                ucb1_array = New Single(.NodeList(node_index).ChildIndexes.Count) {}
                t = 0
                i = 0
                While i < .NodeList(node_index).ChildIndexes.Count
                    idx = .NodeList(node_index).ChildIndexes(i)
                    t += .NodeList(idx).PlayoutCount
                    i += 1
                End While
                i = 0
                While i < .NodeList(node_index).ChildIndexes.Count
                    idx = .NodeList(node_index).ChildIndexes(i)
                    u = .NodeList(idx).PolicyResult * CSng(Math.Sqrt(t)) / CSng(.NodeList(idx).PlayoutCount + 1)
                    q = 0.0F
                    If .NodeList(idx).EvalCount > 0 And .NodeList(idx).PlayoutCount > 0 Then
                        q = (1 - .ValueLambda) * (.NodeList(idx).WinRateSum / CSng(.NodeList(idx).EvalCount)) + .ValueLambda * (CSng(.NodeList(idx).WinCount) / (CSng(.NodeList(idx).PlayoutCount)))
                    End If
                    ucb1_array(i) = u + q
                    i += 1
                End While
                max_index = Array.IndexOf(ucb1_array, ucb1_array.Max())
                idx = .NodeList(node_index).ChildIndexes(max_index)
                .BTree.DoMove(.NodeList(idx).Move, c, ply)
                If .NodeList(idx).IsLeaf = True Then
                    elapsed = .sw.ElapsedMilliseconds
                    If .SearchTimeLimit < (elapsed + .TimeBuffer) Then
                        flag = True
                        GoTo end_label
                    End If

                    If .is_abort = True Then
                        Exit While
                    End If

                    If .NodeList(idx).TrialCount >= .nthr Then
                        'ExpandNode(mcts_t, c Xor 1, idx, ply + 1)
                        If .is_abort = True Then
                            Exit While
                        End If
                    Else
                        bt = New BoardTree()
                        bt.Init()
                        bt = .BTree.DeepCopy()
                        result = PlayOut(bt, c Xor 1, idx, ply + 1)
                        EvalNode(mcts_t, idx, c Xor 1)
                        If .is_abort = True Then
                            Exit While
                        End If
                        .BTree.UnDoMove(.NodeList(idx).Move, c, ply)
                        AscendNode(mcts_t, c Xor 1, idx, result, ply)
                        Return
                    End If
                Else
                    elapsed = .sw.ElapsedMilliseconds
                    If .SearchTimeLimit < elapsed + .TimeBuffer Then
                        flag = True
                        GoTo end_label
                    End If

                    If .is_abort = True Then
                        Exit While
                    End If


                    DescendNode(mcts_t, c Xor 1, idx, nthr, ply + 1)
                    Return
                End If

                .BTree.UnDoMove(.NodeList(idx).Move, c, ply)
end_label:
                If flag = True Then
                    current_node = .NodeList(idx)
                    temp_color = c Xor 1
                    While True
                        index = current_node.ParentIndex
                        current_node = .NodeList(index)
                        If current_node.ParentIndex = 0 Then
                            Exit While
                        End If
                        .BTree.UnDoMove(current_node.Move, temp_color, ply)
                        temp_color = temp_color Xor 1
                    End While
                    Exit While
                End If
            End While
        End With
    End Sub
    Private Sub AscendNode(ByRef mcts_t As MCTSTree, ByVal c As Integer, ByVal node_index As Integer, ByVal result As Integer, ByVal ply As Integer)
        Dim current_node As Node
        Dim delta As Single
        Dim delta2 As Single
        Dim temp_color As Integer
        Dim temp_ply As Integer
        Dim index As Integer
        With mcts_t
            .NodeList(node_index).TrialCount += 1
            If result = 0 Then
                If .NodeList(node_index).Color = .BTree.RootColor Then
                    .NodeList(node_index).WinCount += 1
                Else
                    .NodeList(node_index).LostCount += 1
                End If
            ElseIf result = 1 Then
                If .NodeList(node_index).Color = .BTree.RootColor Then
                    .NodeList(node_index).LostCount += 1
                Else
                    .NodeList(node_index).WinCount += 1
                End If
            Else
                .NodeList(node_index).DrawCount += 1
            End If
            current_node = .NodeList(node_index)
            If current_node.Color = .BTree.RootColor Then
                delta = .NodeList(node_index).WinRateSum
                delta2 = .NodeList(node_index).LostRateSum
            Else
                delta = .NodeList(node_index).LostRateSum
                delta2 = .NodeList(node_index).WinRateSum
            End If
            If current_node.ParentIndex = 0 Then
                Return
            End If
            temp_color = c
            temp_ply = ply
            While True
                index = current_node.ParentIndex
                current_node = .NodeList(index)
                .NodeList(index).TrialCount += 1
                .NodeList(index).PlayoutCount += 1
                If result = 0 Then
                    If .NodeList(index).Color = .BTree.RootColor Then
                        .NodeList(index).WinCount += 1
                    Else
                        .NodeList(index).LostCount += 1
                    End If
                ElseIf result = 1 Then
                    If .NodeList(index).Color = .BTree.RootColor Then
                        .NodeList(index).LostCount += 1
                    Else
                        .NodeList(index).WinCount += 1
                    End If
                Else
                    .NodeList(index).DrawCount += 1
                End If

                If current_node.Color = .BTree.RootColor Then
                    .NodeList(index).WinRateSum += delta
                    .NodeList(index).LostRateSum += delta2
                Else
                    .NodeList(index).WinRateSum += delta2
                    .NodeList(index).LostRateSum += delta
                End If

                .NodeList(index).EvalCount += 1
                If current_node.ParentIndex = 0 Then
                    Exit While
                End If
                .BTree.UnDoMove(current_node.Move, temp_color, temp_ply)
                temp_color = temp_color Xor 1
                temp_ply -= 1
            End While
        End With
    End Sub
End Module
