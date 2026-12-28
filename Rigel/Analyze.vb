Imports System.Drawing
Imports System.IO
Imports System.Reflection
Imports System.Reflection.Emit
Imports System.Text
Imports System.Text.Json
Imports System.Threading
Imports Microsoft.ML.OnnxRuntime
Imports Microsoft.ML.OnnxRuntime.Tensors

Module Analyze
    Public sessionOptions As New SessionOptions()
    Public policy_session As InferenceSession
    Public value_session As InferenceSession

    Public Sub AnalyzeRecord(ByVal num_tasks As Integer, ByVal thinking_time As Integer, ByVal analyze_file_name As String, ByVal record_file_name As String,
                             ByVal str_game_date As String, ByVal str_match_name As String, ByVal str_black_player As String, ByVal str_white_player As String)
        Dim AppPath As String
        Dim FilePath As String
        Dim r As Record
        Dim records As List(Of Record)
        Dim sw As StreamWriter
        Dim enc As UTF8Encoding
        Dim i As Integer
        Dim denomi As Integer
        Dim denomi_black As Integer
        Dim denomi_white As Integer
        Dim move_first_accuracy As Integer() = New Integer(1) {}
        Dim move_second_accuracy As Integer() = New Integer(1) {}
        Dim move_third_accurasy As Integer() = New Integer(1) {}
        Dim m As Integer
        Dim bt As BoardTree = New BoardTree
        Dim c As Integer
        Dim str_result As String
        Dim str_mate_pv As String
        LoadModel()
        AppPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase
        records = ReadRecords(record_file_name)
        r = records(0)
        FilePath = AppPath & "\\" & analyze_file_name
        enc = New UTF8Encoding(False)
        'ToDo: ログの出力フォーマットはなるべくAsklepiosと同じにする。
        sw = New StreamWriter(FilePath, False, enc)
        sw.WriteLine("対局日：" & str_game_date)
        sw.WriteLine()
        sw.WriteLine("棋戦名：" & str_match_name)
        sw.WriteLine()
        sw.WriteLine("先手：" & str_black_player)
        sw.WriteLine()
        sw.WriteLine("後手：" & str_white_player)
        sw.WriteLine()
        bt.Init()
        c = Black
        str_result = ""
        str_mate_pv = ""
        denomi = r.Moves.Count()
        denomi_black = 0
        denomi_white = 0
        bt.Init()
        For i = 0 To r.Moves.Count() - 1
            'If i = 6 Then
            'Exit For
            'End If
            bt.RootColor = c
            str_result = ""
            Console.WriteLine("ply = " & (i + 1).ToString())
            SearchWrapper(bt, num_tasks, thinking_time, str_result, r.Moves(i), r.StrMoves(i), move_first_accuracy, move_second_accuracy, move_third_accurasy)
            Dim str_color As String = "●"
            If c = White Then
                str_color = "○"
            End If
            str_result = "ply=" & (i + 1).ToString() & ", 棋譜の手: " & str_color & Str_Square2(r.Moves(i)) & ", " & str_result
            sw.WriteLine(str_result)
            'a:
            m = r.Moves(i)
            bt.DoMove(m, c, i + 1)
            c = c Xor 1
            If c = Black Then
                denomi_black += 1
            Else
                denomi_white += 1
            End If
            'Exit For
        Next i

        sw.WriteLine()

        Dim temp_n As Integer
        Dim temp_s As String
        'temp_n = move_first_accuracy(0) + move_second_accuracy(0) + move_third_accurasy(0)
        temp_n = move_first_accuracy(0)
        temp_s = temp_n.ToString() & " / " & denomi_black.ToString() & " = " & (temp_n / denomi_black).ToString("P2")
        sw.WriteLine("先手一致率：" & temp_s)
        sw.WriteLine()
        'temp_n = move_first_accuracy(1) + move_second_accuracy(1) + move_third_accurasy(1)
        temp_n = move_first_accuracy(1)
        temp_s = temp_n.ToString() & " / " & denomi_white.ToString() & " = " & (temp_n / denomi_white).ToString("P2")
        sw.WriteLine("後手一致率：" & temp_s)
        sw.WriteLine()
        temp_n = move_first_accuracy(0) + move_first_accuracy(1)
        temp_s = temp_n.ToString() & " / " & denomi.ToString() & " = " & (temp_n / denomi).ToString("P2")
        sw.WriteLine("全体一致率：" & temp_s)
        sw.WriteLine()
        temp_n = move_first_accuracy(0) + move_second_accuracy(0) + move_third_accurasy(0) + move_first_accuracy(1) + move_second_accuracy(1) + move_third_accurasy(1)
        temp_s = temp_n.ToString() & " / " & denomi.ToString() & " = " & (temp_n / denomi).ToString("P2")
        sw.WriteLine("3位以内の確率：" & temp_s)
        sw.WriteLine()
        sw.WriteLine("解析エンジン名：Altair Ver.1.1.0")
        sw.Close()
    End Sub

    Public Sub LoadModel()
        sessionOptions.AppendExecutionProvider_CUDA(deviceId:=0)
        policy_session = New InferenceSession("model.onnx", sessionOptions)
        value_session = New InferenceSession("model_value.onnx", sessionOptions)

        'warming up model
        'GPUにデータを飛ばした後の初回実行は時間がかかるので、ウォーミングアップする。
        Dim inputData(1 * 44 * 19 * 19 - 1) As Single
        Dim inputTensor = New DenseTensor(Of Single)(inputData, New Integer() {1, 44, 19, 19})
        Dim inputName = policy_session.InputMetadata.Keys.First()

        ' prediction
        Using results = policy_session.Run(New List(Of NamedOnnxValue) From {
            NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
        })
            ' get outputs.
            For Each result In results
                Console.WriteLine($"Output: {result.Name}")
                Dim outputTensor = result.AsTensor(Of Single)()
                Console.WriteLine($"First value: {outputTensor(0)}")
            Next
        End Using

        inputName = value_session.InputMetadata.Keys.First()
        ' prediction
        Using results = value_session.Run(New List(Of NamedOnnxValue) From {
            NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
        })
            ' get outputs.
            For Each result In results
                Console.WriteLine($"Output: {result.Name}")
                Dim outputTensor = result.AsTensor(Of Single)()
                Console.WriteLine($"First value: {outputTensor(0)}")
            Next
        End Using
    End Sub

    Public Function SetPosition(ByVal str_position As String) As BoardTree
        Dim bt As BoardTree = New BoardTree
        bt.Init()
        Dim s0 As String() = str_position.Split(",")
        Dim s1 As String() = s0(0).Split("-")
        Dim str_board As String = s1(0)
        Dim str_color As String = s1(s1.Length - 1)
        For i As Integer = 0 To str_board.Length - 1
            Dim c As Char = str_board(i)
            If c = "0"c Then
                bt.Board(i) = 0
            ElseIf c = "1"c Then
                bt.Board(i) = 1
            ElseIf c = "2"c Then
                bt.Board(i) = 2
            End If
        Next i
        For i As Integer = 1 To 40
            If s1(i) = "None" Then
                Exit For
            Else
                bt.CurrentMoves.Add(Integer.Parse(s1(i)))
            End If
        Next i
        If str_color = "b" Then
            bt.RootColor = Black
        Else
            bt.RootColor = White
        End If
        Return bt
    End Function

    Private Sub SetRootOutput(ByRef m As MCTSTree)
        Dim inputData(1 * 105 * 9 * 9 - 1) As Single
        m.RootOutput = New Single(m.BTree.RootMoves.Count() - 1) {}
        inputData = MakeInputFeatures(m.BTree, m.BTree.RootColor)
        Dim inputTensor = New DenseTensor(Of Single)(inputData, New Integer() {1, 44, 19, 19})
        Dim inputName = policy_session.InputMetadata.Keys.First()
        Dim outputTensor As Tensor(Of Single)
        Dim i As Integer
        Dim lbl As Label
        Dim li_v = New List(Of Single)
        Dim newShape As Integer() = {1, 1, 361}
        Dim tempRootOutput = New Single(m.BTree.RootMoves.Count() - 1) {}
        Dim limit As Integer = 4
        Dim idxes = New List(Of Integer)
        Dim temp_index As Integer
        Dim temp_values = New List(Of Single)
        Dim temp_value As Single
        Dim temp_moves = New List(Of Integer)
        Dim outputs_sum As Single

        ' prediction
        Using results = policy_session.Run(New List(Of NamedOnnxValue) From {
            NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
        })
            ' get outputs.
            For Each result In results
                outputTensor = result.AsTensor(Of Single)
            Next
        End Using

        outputTensor = outputTensor.Reshape(newShape)

        li_v = New List(Of Single)
        For i = 0 To m.BTree.RootMoves.Count() - 1
            Dim v = outputTensor(0, 0, m.BTree.RootMoves(i))
            li_v.Add(v)
        Next i

        For i = 0 To m.BTree.RootMoves.Count() - 1
            tempRootOutput(i) = li_v(i)
        Next i

        If m.BTree.RootMoves.Count() < limit Then
            limit = m.BTree.RootMoves.Count()
        End If

        For i = 0 To limit - 1
            temp_index = Array.IndexOf(tempRootOutput, tempRootOutput.Max())
            temp_value = tempRootOutput(temp_index)
            idxes.Add(temp_index)
            temp_values.Add(temp_value)
            tempRootOutput(temp_index) = Single.MinValue
        Next i

        For i = 0 To idxes.Count - 1
            temp_moves.Add(m.BTree.RootMoves(idxes(i)))
        Next i
        m.BTree.RootMoves = New List(Of Integer)()
        m.RootOutput = New Single(temp_moves.Count - 1) {}
        outputs_sum = temp_values.Sum()
        For i = 0 To idxes.Count - 1
            m.BTree.RootMoves.Add(temp_moves(i))
            m.RootOutput(i) = temp_values(i) / outputs_sum
        Next i
    End Sub


    'str_test_v = 'v,0011201021021002102001120102102100210200112010210210021020011201021021002102001120102102100210200112010210210021020011201021021002102001120102102100210200112010210210021020011201021021002102001120102102100210200112010210210021020011201021021002102001120102102100210200112010210210021020011201021021002102001120102102100210200112010210210021020011201021021002102-0-1-2-3-4-5-6-7-8-9-10-11-12-13-14-15-16-17-18-19-20-21-22-23-24-25-26-27-28-29-30-31-32-33-34-35-36-37-38-39-None-b'
    Public Function ExecPolicy(ByVal str_positions As String()) As String()
        Dim outputTensor As Tensor(Of Single)
        Dim bb As BitBoard = New BitBoard()
        Dim bt As BoardTree = New BoardTree()
        Dim moves As Integer() = New Integer(Square_NB - 1) {}
        Dim li_moves As List(Of List(Of Integer)) = New List(Of List(Of Integer))()
        Dim i As Integer
        Dim j As Integer
        Dim sq As Integer
        Dim batch_size As Integer = str_positions.Length
        Dim str_out As String() = New String(batch_size - 1) {}
        Dim str_moves As List(Of String) = New List(Of String)
        Dim outputs As List(Of Single) = New List(Of Single)
        Dim inputData As Single() = New Single(1 * 44 * 19 * 19 - 1) {}
        Dim inputData2 As Single() = New Single(batch_size * 44 * 19 * 19 - 1) {}
        Dim newShape As Integer() = {batch_size, 1, 19 * 19}
        For i = 0 To batch_size - 1
            li_moves.Add(New List(Of Integer)())
        Next i
        For i = 0 To batch_size - 1
            Try
                bt.Init()
                bt = SetPosition(str_positions(i))
                inputData = MakeInputFeatures(bt, bt.RootColor)
            Catch ex As Exception
                Console.WriteLine("例外が発生しましたが、処理を続行します。")
                'Console.WriteLine(str_sfen(i))
            End Try
            Dim index = 0
            bb = bt.BB_Empty.DeepCopy()
            While bb.BBTest() > 0
                sq = bb.Square()
                bb = bb.BBXor(Tbl.ABB_Mask(sq))
                If IsMoveValid(bt, sq, bt.RootColor) Then
                    moves(index) = sq
                    index += 1
                End If
            End While
            For j = 0 To index - 1
                li_moves(i).Add(moves(j))
            Next j
            inputData.CopyTo(inputData2, (i * 1 * 44 * 19 * 19))
        Next i
        Dim inputTensor = New DenseTensor(Of Single)(inputData2, New Integer() {batch_size, 44, 19, 19})
        Dim inputName = policy_session.InputMetadata.Keys.First()

        ' prediction
        Using results = policy_session.Run(New List(Of NamedOnnxValue) From {
            NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
        })
            ' get outputs.
            For Each result In results
                outputTensor = result.AsTensor(Of Single)
            Next
        End Using
        outputTensor = outputTensor.Reshape(newShape)
        For i = 0 To batch_size - 1
            Dim li_v As List(Of Single) = New List(Of Single)
            Dim limit = li_moves(i).Count() - 1
            For j = 0 To limit
                sq = li_moves(i)(j)
                Dim v = outputTensor(i, 0, sq)
                li_v.Add(v)
            Next

            Dim limit2 As Integer = 4

            If limit < limit2 Then
                limit2 = limit
            End If

            Dim temp_index As Integer
            Dim temp_value As Single
            Dim idxes = New List(Of Integer)
            Dim temp_values = New List(Of Single)
            Dim temp_moves = New List(Of Integer)
            For j = 0 To limit2 - 1
                temp_index = li_v.IndexOf(li_v.Max())
                temp_value = li_v(temp_index)
                idxes.Add(temp_index)
                temp_values.Add(temp_value)
                li_v(temp_index) = Single.MinValue
            Next j

            For j = 0 To idxes.Count - 1
                temp_moves.Add(li_moves(i)(idxes(j)))
                'str_moves.Add((Str_Square(li_moves(i)(idxes(j)))))
                str_moves.Add(idxes(j))
            Next j

            'softmax function
            str_out(i) = ""
            For j = 0 To temp_moves.Count - 1
                If j <> 0 Then
                    str_out(i) = str_out(i) & ","
                End If
                Dim v = temp_values(j)
                outputs.Add(v)
                str_out(i) = str_out(i) & str_moves(j) & " " & v.ToString()
            Next j
            str_moves.Clear()
            outputs.Clear()
        Next i
        Return str_out
    End Function

    Public Function ExecValue(ByVal str_positions As String()) As String()
        Dim outputTensor As Tensor(Of Single)
        Dim i As Integer
        Dim batch_size As Integer = str_positions.Length()
        Dim bt As BoardTree = New BoardTree()
        Dim str_out As String()

        str_out = New String(batch_size - 1) {}

        Dim inputData As Single() = New Single(1 * 44 * 19 * 19 - 1) {}
        Dim inputData2 As Single() = New Single(batch_size * 44 * 19 * 19 - 1) {}
        For i = 0 To batch_size - 1
            bt.Init()
            bt = SetPosition(str_positions(i))
            inputData = MakeInputFeatures(bt, bt.RootColor)
            inputData.CopyTo(inputData2, (i * 1 * 44 * 19 * 19))
        Next i

        'Dim inputData2 As Single() = New Single(batch_size * 105 * 9 * 9) {}
        Dim inputTensor = New DenseTensor(Of Single)(inputData2, New Integer() {batch_size, 44, 19, 19})
        Dim inputName = value_session.InputMetadata.Keys.First()

        ' prediction
        Using results = value_session.Run(New List(Of NamedOnnxValue) From {
            NamedOnnxValue.CreateFromTensor(inputName, inputTensor)
        })
            ' get outputs.
            For Each result In results
                outputTensor = result.AsTensor(Of Single)
            Next
        End Using

        For i = 0 To batch_size - 1
            str_out(i) = Sigmoid(outputTensor(i)).ToString()
        Next i

        Return str_out
    End Function

    Private Function Sigmoid(ByVal x As Single)
        Return 1.0F / (1.0F + Math.Exp(-x))
    End Function

    Public Function IsMoveValid(bt As BoardTree, move As Integer, color As Integer) As Boolean
        Dim empty_count As Integer = 0
        Dim opponent_count As Integer = 0
        Dim my_near_seq As List(Of Integer) = New List(Of Integer)()
        Dim opp_near_seq As List(Of Integer) = New List(Of Integer)()
        Dim li = Tbl.PosCrossTable(move).ToList()
        Dim i As Integer
        Dim j As Integer
        Dim count As Integer
        Dim limit As Integer
        'moveの位置が空白でなかったら非合法手
        If bt.Board(move) <> 2 Then
            Return False
        End If

        '直前のコウの取り返しは非合法手
        If move = bt.KouSq Then
            Return False
        End If
        limit = li.Count() - 1
        For i = 0 To limit
            If bt.Board(li(i)) = color Then
                my_near_seq.Add(bt.SeqNumberTable(color, li(i)))
            ElseIf bt.Board(li(i)) = (color ^ 1) Then
                opp_near_seq.Add(bt.SeqNumberTable(color Xor 1, li(i)))
                opponent_count += 1
            ElseIf bt.Board(li(i)) = 2 Then
                empty_count += 1
            End If
        Next i
        limit = my_near_seq.Count() - 1
        For i = 0 To limit
            If my_near_seq(i) = Square_NB Then
                Continue For
            End If
            count = 0
            For j = 0 To BB_Cnt - 1
                count += UInt128.PopCount(bt.Dame_BB(color, my_near_seq(i)).p(0))
            Next j

            '自分の駄目を埋める手かつ駄目の数が2以上だったら合法手
            If count >= 2 Then
                Return True
            ElseIf count = 1 Then
                ' 石を打つ位置の周囲4マスに空白がある場合は駄目が増えるので合法手
                If empty_count > 0 Then
                    Return True
                End If
            End If
        Next

        '相手の一眼を埋める手でなければ合法手
        limit = opp_near_seq.Count - 1
        If opponent_count <= 3 Then
            If opponent_count <= li.Count() - 1 Then
                Return True
            ElseIf opponent_count = li.Count() Then
                ' 相手の一眼を埋める場合、相手の連の駄目がその一眼のみだったら合法手
                count = 0
                For j = 0 To BB_Cnt - 1
                    count += UInt128.PopCount(bt.Dame_BB(color, my_near_seq(i)).p(0))
                    If count = 1 Then
                        Return True
                    End If
                Next j
            End If
        End If
        'ここに到達する場合は相手の一眼を埋める場合かつ相手の連の駄目が2以上、すなわち自殺手である。
        Return False
    End Function
    Private Sub SearchWrapper(ByRef bt As BoardTree, ByVal num_tasks As Integer, ByVal thinking_time As Integer, ByRef str_result As String, ByVal record_move As Integer, ByVal str_record_move As String,
                              ByRef move_first_accuracy As Integer(), ByRef move_second_accuracy As Integer(), ByRef move_third_accurasy As Integer())
        Dim i As Integer
        For i = 0 To num_tasks - 1
            'sDeepCopy(bt, False)
            Select Case i
                Case 0
                    mcts_tree0 = InitMCTSTree(bt)
                    mcts_tree0.TaskNumber = 0
                    'mcts_tree0'.BTree = bt.DeepCopy()
                    GenRootMoves(mcts_tree0)
                    mcts_tree0.SearchTimeLimit = thinking_time * 1000
                    SetRootOutput(mcts_tree0)
                Case 1
                    mcts_tree1 = InitMCTSTree(bt)
                    mcts_tree1.TaskNumber = 1
                    'mcts_tree1.BTree = bt.DeepCopy()
                    GenRootMoves(mcts_tree1)
                    mcts_tree1.SearchTimeLimit = thinking_time * 1000
                    SetRootOutput(mcts_tree1)
                Case 2
                    mcts_tree2 = InitMCTSTree(bt)
                    mcts_tree2.TaskNumber = 2
                    'mcts_tree2.BTree = bt.DeepCopy()'
                    GenRootMoves(mcts_tree2)
                    mcts_tree2.SearchTimeLimit = thinking_time * 1000
                    SetRootOutput(mcts_tree2)
                Case 3
                    mcts_tree3 = InitMCTSTree(bt)
                    mcts_tree3.TaskNumber = 3
                    'mcts_tree3.BTree = bt.DeepCopy()
                    GenRootMoves(mcts_tree3)
                    mcts_tree3.SearchTimeLimit = thinking_time * 1000
                    SetRootOutput(mcts_tree3)
                Case 4
                    mcts_tree4 = InitMCTSTree(bt)
                    mcts_tree4.TaskNumber = 4
                    'mcts_tree4.BTree = bt.DeepCopy()
                    GenRootMoves(mcts_tree4)
                    mcts_tree4.SearchTimeLimit = thinking_time * 1000
                    SetRootOutput(mcts_tree4)
                Case 5
                    mcts_tree5 = InitMCTSTree(bt)
                    mcts_tree5.TaskNumber = 5
                    'mcts_tree5.BTree = bt.DeepCopy()
                    GenRootMoves(mcts_tree5)
                    mcts_tree5.SearchTimeLimit = thinking_time * 1000
                    SetRootOutput(mcts_tree5)
            End Select
        Next i

        Dim task0 As Task
        Dim task1 As Task
        Dim task2 As Task
        Dim task3 As Task
        Dim task4 As Task
        Dim task5 As Task
        For i = 0 To num_tasks - 1
            Select Case i
                Case 0
                    task0 = Task.Run(Sub()
                                         Root(mcts_tree0)
                                     End Sub)
                Case 1
                    task1 = Task.Run(Sub()
                                         Root(mcts_tree1)
                                     End Sub)
                Case 2
                    task2 = Task.Run(Sub()
                                         Root(mcts_tree2)
                                     End Sub)
                Case 3
                    task3 = Task.Run(Sub()
                                         Root(mcts_tree3)
                                     End Sub)
                Case 4
                    task4 = Task.Run(Sub()
                                         Root(mcts_tree4)
                                     End Sub)
                Case 5
                    task5 = Task.Run(Sub()
                                         Root(mcts_tree5)
                                     End Sub)
            End Select
        Next i

        Dim index As Integer = 0
        Dim str_policy_requests As String() = New String(num_tasks - 1) {}
        Dim str_value_requests As String() = New String(num_tasks - 1) {}
        Dim temp_s As String
        Dim temp_s2 As String()
        Dim sw As Stopwatch = New Stopwatch
        Dim base_time As Long
        Dim elapsed As Long
        Dim flag As Boolean
        Dim is_completed As Boolean
        Dim p As Integer
        Dim v As Integer
        Dim cnt As Integer
        For i = 0 To num_tasks - 1
            str_policy_requests(i) = ""
            str_value_requests(i) = ""
        Next i
        flag = False
        is_completed = False
        p = 0
        v = 0
        cnt = 0
        sw.Start()
        Dim cnt_0 = 0
        Dim cnt_1 = 0
        base_time = sw.ElapsedMilliseconds

        While True
            Select Case index
                Case 0
                    If mcts_tree0.queue_to_main_thread_p.Count > 0 Then
                        temp_s = mcts_tree0.queue_to_main_thread_p.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_policy_requests(index) = temp_s2(1)
                        p += 1
                    ElseIf mcts_tree0.queue_to_main_thread_v.Count > 0 Then
                        temp_s = mcts_tree0.queue_to_main_thread_v.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_value_requests(index) = temp_s2(1)
                        v += 1
                    End If
                Case 1
                    If mcts_tree1.queue_to_main_thread_p.Count > 0 Then
                        temp_s = mcts_tree1.queue_to_main_thread_p.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_policy_requests(index) = temp_s2(1)
                        p += 1
                    ElseIf mcts_tree1.queue_to_main_thread_v.Count > 0 Then
                        temp_s = mcts_tree1.queue_to_main_thread_v.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_value_requests(index) = temp_s2(1)
                        v += 1
                    End If
                Case 2
                    If mcts_tree2.queue_to_main_thread_p.Count > 0 Then
                        temp_s = mcts_tree2.queue_to_main_thread_p.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_policy_requests(index) = temp_s2(1)
                        'mcts_tree2.queue_to_main_thread_p.Clear()
                        p += 1
                    ElseIf mcts_tree2.queue_to_main_thread_v.Count > 0 Then
                        temp_s = mcts_tree2.queue_to_main_thread_v.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_value_requests(index) = temp_s2(1)
                        v += 1
                    End If
                Case 3
                    If mcts_tree3.queue_to_main_thread_p.Count > 0 Then
                        temp_s = mcts_tree3.queue_to_main_thread_p.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_policy_requests(index) = temp_s2(1)
                        p += 1
                    ElseIf mcts_tree3.queue_to_main_thread_v.Count > 0 Then
                        temp_s = mcts_tree3.queue_to_main_thread_v.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_value_requests(index) = temp_s2(1)
                        v += 1
                    End If
                Case 4
                    If mcts_tree4.queue_to_main_thread_p.Count > 0 Then
                        temp_s = mcts_tree4.queue_to_main_thread_p.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_policy_requests(index) = temp_s2(1)
                        p += 1
                    ElseIf mcts_tree4.queue_to_main_thread_v.Count > 0 Then
                        temp_s = mcts_tree4.queue_to_main_thread_v.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_value_requests(index) = temp_s2(1)
                        v += 1
                    End If
                Case 5
                    If mcts_tree5.queue_to_main_thread_p.Count > 0 Then
                        temp_s = mcts_tree5.queue_to_main_thread_p.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_policy_requests(index) = temp_s2(1)
                        p += 1
                    ElseIf mcts_tree5.queue_to_main_thread_v.Count > 0 Then
                        temp_s = mcts_tree5.queue_to_main_thread_v.Dequeue()
                        temp_s2 = temp_s.Split(",")
                        str_value_requests(index) = temp_s2(1)
                        v += 1
                    End If
            End Select

            If v = num_tasks Or p = num_tasks Then
                flag = True
            End If

            '制限時間に達したらis_abortをTrueにする。
            elapsed = sw.ElapsedMilliseconds
            If elapsed - base_time > 300 Then
                base_time = elapsed
                flag = True
            End If
            If elapsed > thinking_time * 1000 Then
                For i = 0 To num_tasks - 1
                    Select Case i
                        Case 0
                            mcts_tree0.is_abort = True
                        Case 1
                            mcts_tree1.is_abort = True
                        Case 2
                            mcts_tree2.is_abort = True
                        Case 3
                            mcts_tree3.is_abort = True
                        Case 4
                            mcts_tree4.is_abort = True
                        Case 5
                            mcts_tree5.is_abort = True
                    End Select
                Next i
            End If

            If flag = True Then
                While True
                    If p = 0 And v = 0 Then
                        Exit While
                    End If
                    If p > 0 Then
                        Dim str_position As String() = New String(p - 1) {}
                        Dim idx As Integer = 0
                        For i = 0 To p - 1
                            str_position(i) = ""
                        Next i
                        For i = 0 To num_tasks - 1
                            If str_policy_requests(i) <> "" Then
                                str_position(idx) = str_policy_requests(i)
                                idx += 1
                            End If
                            If idx = p Then
                                Exit For
                            End If
                        Next i
                        Dim str_ret As String() = ExecPolicy(str_position)
                        idx = 0
                        For i = 0 To num_tasks - 1
                            If str_policy_requests(i) <> "" Then
                                Select Case i
                                    Case 0
                                        mcts_tree0.queue_from_main_thread_p.Enqueue(str_ret(idx))
                                    Case 1
                                        mcts_tree1.queue_from_main_thread_p.Enqueue(str_ret(idx))
                                    Case 2
                                        mcts_tree2.queue_from_main_thread_p.Enqueue(str_ret(idx))
                                    Case 3
                                        mcts_tree3.queue_from_main_thread_p.Enqueue(str_ret(idx))
                                    Case 4
                                        mcts_tree4.queue_from_main_thread_p.Enqueue(str_ret(idx))
                                    Case 5
                                        mcts_tree5.queue_from_main_thread_p.Enqueue(str_ret(idx))
                                End Select
                                idx += 1
                            End If
                            If idx = p Then
                                Exit For
                            End If
                        Next i
                        p = 0
                        Exit While
                    End If
                    If v > 0 Then
                        Dim str_position As String() = New String(v - 1) {}
                        Dim idx As Integer = 0
                        For i = 0 To v - 1
                            str_position(i) = ""
                        Next i
                        For i = 0 To num_tasks - 1
                            If str_value_requests(i) <> "" Then
                                str_position(idx) = str_value_requests(i)
                                idx += 1
                            End If
                            If idx = v Then
                                Exit For
                            End If
                        Next i
                        Dim str_ret As String() = New String() {}
                        Try
                            str_ret = ExecValue(str_position) 'ここでエラーが起こることが多いので、例外処理を入れる。
                        Catch ex As Exception
                            Console.WriteLine("例外が発生しましたが、処理を続行します。")
                            Dim temp_l As Integer = str_position.Length
                            str_ret = New String(temp_l - 1) {}
                            For i = 0 To temp_l - 1
                                str_ret(i) = "0.0"
                            Next i
                        End Try
                        idx = 0
                        For i = 0 To num_tasks - 1
                            If str_value_requests(i) <> "" Then
                                Select Case i
                                    Case 0
                                        mcts_tree0.queue_from_main_thread_v.Enqueue(str_ret(idx))
                                    Case 1
                                        mcts_tree1.queue_from_main_thread_v.Enqueue(str_ret(idx))
                                    Case 2
                                        mcts_tree2.queue_from_main_thread_v.Enqueue(str_ret(idx))
                                    Case 3
                                        mcts_tree3.queue_from_main_thread_v.Enqueue(str_ret(idx))
                                    Case 4
                                        mcts_tree4.queue_from_main_thread_v.Enqueue(str_ret(idx))
                                    Case 5
                                        mcts_tree5.queue_from_main_thread_v.Enqueue(str_ret(idx))
                                End Select
                                idx += 1
                            End If
                            If idx = v Then
                                Exit For
                            End If
                        Next i
                        v = 0
                        Exit While
                    End If
                End While
                flag = False
            End If

            cnt = 0
            For i = 0 To num_tasks - 1
                Select Case i
                    Case 0
                        If task0.IsCompleted = True Then
                            cnt += 1
                        End If
                    Case 1
                        If task1.IsCompleted = True Then
                            cnt += 1
                        End If
                    Case 2
                        If task2.IsCompleted = True Then
                            cnt += 1
                        End If
                    Case 3
                        If task3.IsCompleted = True Then
                            cnt += 1
                        End If
                    Case 4
                        If task4.IsCompleted = True Then
                            cnt += 1
                        End If
                    Case 5
                        If task5.IsCompleted = True Then
                            cnt += 1
                        End If
                End Select
            Next i

            If cnt = num_tasks Then
                Exit While
            End If

            index += 1
            If index = num_tasks Then
                index = 0
            End If
        End While

        Dim win_rate_array As List(Of Single) = New List(Of Single)
        Dim trial_count_array As List(Of Integer) = New List(Of Integer)
        Dim moves = TotalParam(num_tasks, win_rate_array, trial_count_array, False)
        For i = 0 To moves.Count - 1
            Dim sr As String = ""
            If moves(i) = record_move Then
                sr = "result= ○"
                Select Case i
                    Case 0
                        move_first_accuracy(bt.RootColor) += 1
                    Case 1
                        move_second_accuracy(bt.RootColor) += 1
                    Case 2
                        move_third_accurasy(bt.RootColor) += 1
                End Select
            Else
                sr = "result= ×"
            End If
            Dim str_color As String
            If bt.RootColor = Black Then
                str_color = "●"
            Else
                str_color = "○"
            End If
            'Dim sq = Array.IndexOf(Str_Square, str_record_move)
            Dim sq = moves(i)
            Dim s As String = "候補手" & (i + 1).ToString() & ": " & str_color & Str_Square2(sq) & ", " & sr & ", 勝率：" & win_rate_array(i).ToString() & ", 訪問回数" & trial_count_array(i).ToString() & ", "
            str_result = str_result & s
            Console.WriteLine(s)
        Next i
    End Sub
End Module
