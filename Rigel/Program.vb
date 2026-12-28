Imports System

Module Program
    Sub Main(args As String())
        Console.WriteLine("Hello World!")
        Dim num_tasks As Integer = CInt(args(0))
        Dim thinking_time As Integer = CInt(args(1))
        Dim analyze_file_name As String = args(2)
        Dim record_file_name As String = args(3)
        Dim str_game_date As String = args(4)
        Dim str_match_name As String = args(5)
        Dim str_black_player As String = args(6)
        Dim str_white_player As String = args(7)
        'Dim bb As BitBoard = New BitBoard(0)
        'bb.p(0) = 1
        'Dim bt As BoardTree
        'bt.Init()
        'bb.p(0) = 2
        'Dim sq = bb.Square()
        Tbl = New Table()
        Tbl.Init()
        RandAlloc()
        IniRand(5489)
        IniRandomTable()
        'Dim records = ReadRecords("test_records.txt")
        'TestDoMove()
        'TestUnDoMove()
        'LoadModel()
        'AnalyzeRecord(2, 10, "analyze_result.txt", "20220403_nhk_hai.txt", "2022年4月3日", "第70回NHK杯1回戦", "鈴木歩七段", "沼舘沙輝哉七段")
        AnalyzeRecord(num_tasks, thinking_time, analyze_file_name, record_file_name, str_game_date, str_match_name, str_black_player, str_white_player)
    End Sub
End Module
