Imports System.IO
Imports System.Text
Imports Rigel.Common
'Imports BitBoard = System.UInt128
'Imports Move = System.UInt32

Module IO
    Public Function ReadRecords(ByVal file_name As String) As List(Of Record)
        Dim AppPath As String
        Dim FilePath As String
        Dim line As String
        Dim i As Integer
        Dim r As Record
        Dim records As List(Of Record)
        Dim s As String()
        Dim sr As StreamReader
        AppPath = AppDomain.CurrentDomain.SetupInformation.ApplicationBase
        FilePath = AppPath & "\\" & file_name
        sr = New StreamReader(FilePath, Encoding.UTF8)
        records = New List(Of Record)
        Do
            line = sr.ReadLine()
            s = line.Split(",")
            r = New Record()
            r.Init()
            r.Players(0) = s(0)
            r.Players(1) = s(1)
            Dim s2 = s(2).Substring(0, 1)
            If s2 = "B" Then
                r.Winner = Black
            End If
            If s2 = "W" Then
                r.Winner = White
            End If
            r.StrMoves = New List(Of String)
            r.Ply = s.Length - 3
            For i = 3 To r.Ply + 2
                r.StrMoves.Add(s(i))
                Dim sq = Array.IndexOf(Str_Square, s(i))
                r.Moves.Add(sq)
            Next i
            records.Add(r)
            If sr.EndOfStream Then
                Exit Do
            End If
        Loop
        sr.Close()
        Return records
    End Function
End Module
