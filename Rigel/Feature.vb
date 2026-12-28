Imports System.Windows

Module Feature
    Public Function MakeInputFeatures(ByVal bt As BoardTree, ByVal c As Integer) As Single()
        Const limit As Integer = 42
        Dim i As Integer
        Dim inputData(1 * 44 * 19 * 19 - 1) As Single
        'Black Stones, White Stones, Empty Squares
        For i = 0 To Square_NB - 1
            If bt.Board(i) = 0 Then
                inputData(i) = 1.0F
            ElseIf bt.Board(i) = 1 Then
                inputData(Square_NB + i) = 1.0F
            Else
                inputData(2 * Square_NB + i) = 1.0F
            End If
        Next i
        ' previous k moves
        Dim index As Integer = bt.CurrentMoves.Count - 1
        Dim index_t As Integer = 3
        If index >= 0 Then
            While True
                Dim sq = bt.CurrentMoves(index)
                inputData(index_t * Square_NB + sq) = 1.0F
                index -= 1
                index_t += 1
                If (index_t = limit Or index <= 0) Then
                    Exit While
                End If
            End While
        End If
        'color
        Dim start_index As Integer = (limit + 1) * Square_NB
        Dim end_index As Integer = (limit + 1) * Square_NB + Square_NB - 1
        Dim v As Integer = 1
        If c = White Then
            v = 0
        End If
        For i = start_index To end_index
            inputData(i) = c
        Next i
        Return inputData
    End Function
End Module
