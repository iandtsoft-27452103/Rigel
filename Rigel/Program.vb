Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Hello World!")
        Dim bb As BitBoard = New BitBoard(0)
        bb.p(0) = 1
        Dim bt As BoardTree
        bt.Init()
        bb.p(0) = 2
        Dim sq = bb.Square()
        Tbl = New Table()
        Tbl.Init()
        RandAlloc()
        IniRand(5489)
        IniRandomTable()
        'Dim records = ReadRecords("test_records.txt")
        'TestDoMove()
        TestUnDoMove()
    End Sub
End Module
