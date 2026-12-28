Imports Key = System.UInt128
Imports Rand = System.UInt128

Module Test
    Public Sub TestDoMove()
        Dim records = ReadRecords("test_records.txt")
        Dim record = records(21)
        Dim bt = New BoardTree()
        bt.Init()
        Dim color = 0
        For i As Integer = 0 To record.Ply - 1
            Dim m = record.Moves(i)
            bt.DoMove(m, color, i + 1)
            color = color Xor 1
            If i = 265 Then
                Dim a = bt.Seq_BB(1, 17) '16777216
                Dim b = bt.SeqNumberTable(0, 253)
                Dim c = bt.SeqNumberTable(1, 319)
                Dim d = bt.Dame_BB(1, 17) '8796093022272
                OutBoard0(bt)
                OutBoard1(bt)
                Dim b_agehama = bt.Agehama(0)
                Console.WriteLine("黒のアゲハマ: " + b_agehama.ToString())
                Dim w_agehama = bt.Agehama(1)
                Console.WriteLine("白のアゲハマ: " + w_agehama.ToString())
                Exit For
            End If
        Next i
    End Sub
    Public Sub TestUnDoMove()
        Dim records = ReadRecords("test_records.txt")
        Dim record = records(45)
        Dim bt = New BoardTree()
        bt.Init()
        Dim color = 0
        For i As Integer = 0 To record.Ply - 1
            Dim m = record.Moves(i)
            bt.DoMove(m, color, i + 1)
            color = color Xor 1
            If i = 297 Then
                'Dim a = bt.Seq_BB(1, 17) '16777216
                'Dim b = bt.SeqNumberTable(0, 253)
                'Dim c = bt.SeqNumberTable(1, 319)
                'Dim a = bt.Seq_BB(0, 3).DeepCopy()
                bt.UnDoMove(m, color Xor 1, i + 1)
                'Dim d = bt.Seq_BB(0, 3).DeepCopy() '8796093022272
                OutBoard0(bt)
                OutBoard1(bt)
                Dim b_agehama = bt.Agehama(0)
                Console.WriteLine("黒のアゲハマ: " + b_agehama.ToString())
                Dim w_agehama = bt.Agehama(1)
                Console.WriteLine("白のアゲハマ: " + w_agehama.ToString())
                Exit For
            End If
        Next i
    End Sub
    Public Sub OutBoard0(ByVal bt As BoardTree)
        Dim cnt As Integer = 0
        Dim cnt2 As Integer = 1
        Dim s As String = ""
        Console.WriteLine("   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19" + vbCrLf)
        For i As Integer = 0 To Square_NB - 1
            If cnt = 0 Then
                If cnt2 < 10 Then
                    s += CStr(cnt2) + " | "
                Else
                    s += CStr(cnt2) + "| "
                End If
            End If
            Select Case bt.Board(i)
                Case Black
                    s += "○ | "
                Case White
                    s += "● | "
                Case Else
                    s += "  | "
            End Select
            cnt += 1
            If cnt = Rank_NB Then
                Console.WriteLine(s + vbCrLf)
                s = ""
                cnt = 0
                cnt2 += 1
            End If
        Next i
    End Sub
    Public Sub OutBoard1(ByVal bt As BoardTree)
        Dim squares As Integer() = New Integer(Square_NB - 1) {}
        For i As Integer = 0 To Square_NB - 1
            squares(i) = Value_Empty
        Next i
        Dim bb = bt.BB_Stone(0).DeepCopy()
        While bb.BBTest() > 0
            Dim sq = bb.Square()
            squares(sq) = Black
            bb.BBXor(Tbl.ABB_Mask(sq))
        End While
        bb = bt.BB_Stone(1).DeepCopy()
        While bb.BBTest() > 0
            Dim sq = bb.Square()
            squares(sq) = White
            bb.BBXor(Tbl.ABB_Mask(sq))
        End While
        Dim cnt As Integer = 0
        Dim cnt2 As Integer = 1
        Dim s As String = ""
        Console.WriteLine("   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19" + vbCrLf)
        For i As Integer = 0 To Square_NB - 1
            If cnt = 0 Then
                If cnt2 < 10 Then
                    s += CStr(cnt2) + " | "
                Else
                    s += CStr(cnt2) + "| "
                End If
            End If
            Select Case squares(i)
                Case Black
                    s += "○ | "
                Case White
                    s += "● | "
                Case Else
                    s += "  | "
            End Select
            cnt += 1
            If cnt = Rank_NB Then
                Console.WriteLine(s + vbCrLf)
                s = ""
                cnt = 0
                cnt2 += 1
            End If
        Next i
    End Sub
End Module
