Imports System.Runtime.InteropServices
Imports Key = System.UInt128
Imports Rand = System.UInt128

Module Common
    Public Const Color_NB As Integer = 2
    Public Const Square_NB As Integer = 361
    Public Const File_NB As Integer = 19
    Public Const Rank_NB As Integer = 19
    Public Const Ply_Max As Integer = 512
    Public Const Seq_Max As Integer = 256
    Public Const BB_Cnt As Integer = 4
    Public ReadOnly BitDiff As Integer() = {33, 33, 33, 52}
    Public Const Value_Max As Integer = 32767
    Public Const Value_Min As Integer = -Value_Max
    Public Const Value_Draw As Integer = -1
    Public Const Value_Empty As Integer = 2
    Public Const Black As Integer = 0
    Public Const White As Integer = 1
    Public Const RandM As ULong = 397
    Public Const RandN As ULong = 624
    Public Const MaskU As ULong = 2147483648
    Public Const MaskL As ULong = 2147483647
    Public Const Mask32 As ULong = 4294967295
    Public ReadOnly FileStr2Num As New Dictionary(Of String, Integer) From {{"a", 0}, {"b", 1}, {"c", 2}, {"d", 3}, {"e", 4}, {"f", 5}, {"g", 6}, {"h", 7}, {"i", 8}, {"j", 9}, {"k", 10}, {"l", 11}, {"m", 12}, {"n", 13}, {"o", 14}, {"p", 15}, {"q", 16}, {"r", 17}, {"s", 18}}
    Public ReadOnly RankStr2Num As New Dictionary(Of String, Integer) From {{"a", 0}, {"b", 19}, {"c", 38}, {"d", 57}, {"e", 76}, {"f", 95}, {"g", 114}, {"h", 133}, {"i", 152}, {"j", 171}, {"k", 190}, {"l", 209}, {"m", 228}, {"n", 247}, {"o", 266}, {"p", 285}, {"q", 304}, {"r", 323}, {"s", 342}}
    Public ReadOnly Square_Edge As Integer() = {True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True,
               True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True, True}
    Public ReadOnly Index_BB As Integer() = {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
            2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
            2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
            2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
            2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
            2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2, 2,
            3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
            3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
            3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3,
            3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3, 3}
    Public ReadOnly Shift_Num As Integer() = {94, 93, 92, 91, 90, 89, 88, 87, 86, 85, 84, 83, 82, 81, 80, 79, 78, 77, 76,
             75, 74, 73, 72, 71, 70, 69, 68, 67, 66, 65, 64, 63, 62, 61, 60, 59, 58, 57,
             56, 55, 54, 53, 52, 51, 50, 49, 48, 47, 46, 45, 44, 43, 42, 41, 40, 39, 38,
             37, 36, 35, 34, 33, 32, 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19,
             18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0,
             94, 93, 92, 91, 90, 89, 88, 87, 86, 85, 84, 83, 82, 81, 80, 79, 78, 77, 76,
             75, 74, 73, 72, 71, 70, 69, 68, 67, 66, 65, 64, 63, 62, 61, 60, 59, 58, 57,
             56, 55, 54, 53, 52, 51, 50, 49, 48, 47, 46, 45, 44, 43, 42, 41, 40, 39, 38,
             37, 36, 35, 34, 33, 32, 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19,
             18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0,
             94, 93, 92, 91, 90, 89, 88, 87, 86, 85, 84, 83, 82, 81, 80, 79, 78, 77, 76,
             75, 74, 73, 72, 71, 70, 69, 68, 67, 66, 65, 64, 63, 62, 61, 60, 59, 58, 57,
             56, 55, 54, 53, 52, 51, 50, 49, 48, 47, 46, 45, 44, 43, 42, 41, 40, 39, 38,
             37, 36, 35, 34, 33, 32, 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19,
             18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0,
             75, 74, 73, 72, 71, 70, 69, 68, 67, 66, 65, 64, 63, 62, 61, 60, 59, 58, 57,
             56, 55, 54, 53, 52, 51, 50, 49, 48, 47, 46, 45, 44, 43, 42, 41, 40, 39, 38,
             37, 36, 35, 34, 33, 32, 31, 30, 29, 28, 27, 26, 25, 24, 23, 22, 21, 20, 19,
             18, 17, 16, 15, 14, 13, 12, 11, 10, 9, 8, 7, 6, 5, 4, 3, 2, 1, 0}
    Public ReadOnly Str_Square As String() = {"aa", "ba", "ca", "da", "ea", "fa", "ga", "ha", "ia", "ja", "ka", "la", "ma", "na", "oa", "pa", "qa", "ra", "sa",
              "ab", "bb", "cb", "db", "eb", "fb", "gb", "hb", "ib", "jb", "kb", "lb", "mb", "nb", "ob", "pb", "qb", "rb", "sb",
              "ac", "bc", "cc", "dc", "ec", "fc", "gc", "hc", "ic", "jc", "kc", "lc", "mc", "nc", "oc", "pc", "qc", "rc", "sc",
              "ad", "bd", "cd", "dd", "ed", "fd", "gd", "hd", "id", "jd", "kd", "ld", "md", "nd", "od", "pd", "qd", "rd", "sd",
              "ae", "be", "ce", "de", "ee", "fe", "ge", "he", "ie", "je", "ke", "le", "me", "ne", "oe", "pe", "qe", "re", "se",
              "af", "bf", "cf", "df", "ef", "ff", "gf", "hf", "if", "jf", "kf", "lf", "mf", "nf", "of", "pf", "qf", "rf", "sf",
              "ag", "bg", "cg", "dg", "eg", "fg", "gg", "hg", "ig", "jg", "kg", "lg", "mg", "ng", "og", "pg", "qg", "rg", "sg",
              "ah", "bh", "ch", "dh", "eh", "fh", "gh", "hh", "ih", "jh", "kh", "lh", "mh", "nh", "oh", "ph", "qh", "rh", "sh",
              "ai", "bi", "ci", "di", "ei", "fi", "gi", "hi", "ii", "ji", "ki", "li", "mi", "ni", "oi", "pi", "qi", "ri", "si",
              "aj", "bj", "cj", "dj", "ej", "fj", "gj", "hj", "ij", "jj", "kj", "lj", "mj", "nj", "oj", "pj", "qj", "rj", "sj",
              "ak", "bk", "ck", "dk", "ek", "fk", "gk", "hk", "ik", "jk", "kk", "lk", "mk", "nk", "ok", "pk", "qk", "rk", "sk",
              "al", "bl", "cl", "dl", "el", "fl", "gl", "hl", "il", "jl", "kl", "ll", "ml", "nl", "ol", "pl", "ql", "rl", "sl",
              "am", "bm", "cm", "dm", "em", "fm", "gm", "hm", "im", "jm", "km", "lm", "mm", "nm", "om", "pm", "qm", "rm", "sm",
              "an", "bn", "cn", "dn", "en", "fn", "gn", "hn", "in", "jn", "kn", "ln", "mn", "nn", "on", "pn", "qn", "rn", "sn",
              "ao", "bo", "co", "do", "eo", "fo", "go", "ho", "io", "jo", "ko", "lo", "mo", "no", "oo", "po", "qo", "ro", "so",
              "ap", "bp", "cp", "dp", "ep", "fp", "gp", "hp", "ip", "jp", "kp", "lp", "mp", "np", "op", "pp", "qp", "rp", "sp",
              "aq", "bq", "cq", "dq", "eq", "fq", "gq", "hq", "iq", "jq", "kq", "lq", "mq", "nq", "oq", "pq", "qq", "rq", "sq",
              "ar", "br", "cr", "dr", "er", "fr", "gr", "hr", "ir", "jr", "kr", "lr", "mr", "nr", "or", "pr", "qr", "rr", "sr",
              "as", "bs", "cs", "ds", "es", "fs", "gs", "hs", "is", "js", "ks", "ls", "ms", "ns", "os", "ps", "qs", "rs", "ss"}
    Public ReadOnly Str_Square2 As String() = {"1-1", "2-1", "3-1", "4-1", "5-1", "6-1", "7-1", "8-1", "9-1", "10-1", "11-1", "12-1", "13-1", "14-1", "15-1", "16-1", "17-1", "18-1", "19-1",
               "1-2", "2-2", "3-2", "4-2", "5-2", "6-2", "7-2", "8-2", "9-2", "10-2", "11-2", "12-2", "13-2", "14-2", "15-2", "16-2", "17-2", "18-2", "19-2",
               "1-3", "2-3", "3-3", "4-3", "5-3", "6-3", "7-3", "8-3", "9-3", "10-3", "11-3", "12-3", "13-3", "14-3", "15-3", "16-3", "17-3", "18-3", "19-3",
               "1-4", "2-4", "3-4", "4-4", "5-4", "6-4", "7-4", "8-4", "9-4", "10-4", "11-4", "12-4", "13-4", "14-4", "15-4", "16-4", "17-4", "18-4", "19-4",
               "1-5", "2-5", "3-5", "4-5", "5-5", "6-5", "7-5", "8-5", "9-5", "10-5", "11-5", "12-5", "13-5", "14-5", "15-5", "16-5", "17-5", "18-5", "19-5",
               "1-6", "2-6", "3-6", "4-6", "5-6", "6-6", "7-6", "8-6", "9-6", "10-6", "11-6", "12-6", "13-6", "14-6", "15-6", "16-6", "17-6", "18-6", "19-6",
               "1-7", "2-7", "3-7", "4-7", "5-7", "6-7", "7-7", "8-7", "9-7", "10-7", "11-7", "12-7", "13-7", "14-7", "15-7", "16-7", "17-7", "18-7", "19-7",
               "1-8", "2-8", "3-8", "4-8", "5-8", "6-8", "7-8", "8-8", "9-8", "10-8", "11-8", "12-8", "13-8", "14-8", "15-8", "16-8", "17-8", "18-8", "19-8",
               "1-9", "2-9", "3-9", "4-9", "5-9", "6-9", "7-9", "8-9", "9-9", "10-9", "11-9", "12-9", "13-9", "14-9", "15-9", "16-9", "17-9", "18-9", "19-9",
               "1-10", "2-10", "3-10", "4-10", "5-10", "6-10", "7-10", "8-10", "9-10", "10-10", "11-10", "12-10", "13-10", "14-10", "15-10", "16-10", "17-10", "18-10", "19-10",
               "1-11", "2-11", "3-11", "4-11", "5-11", "6-11", "7-11", "8-11", "9-11", "10-11", "11-11", "12-11", "13-11", "14-11", "15-11", "16-11", "17-11", "18-11", "19-11",
               "1-12", "2-12", "3-12", "4-12", "5-12", "6-12", "7-12", "8-12", "9-12", "10-12", "11-12", "12-12", "13-12", "14-12", "15-12", "16-12", "17-12", "18-12", "19-12",
               "1-13", "2-13", "3-13", "4-13", "5-13", "6-13", "7-13", "8-13", "9-13", "10-13", "11-13", "12-13", "13-13", "14-13", "15-13", "16-13", "17-13", "18-13", "19-13",
               "1-14", "2-14", "3-14", "4-14", "5-14", "6-14", "7-14", "8-14", "9-14", "10-14", "11-14", "12-14", "13-14", "14-14", "15-14", "16-14", "17-14", "18-14", "19-14",
               "1-15", "2-15", "3-15", "4-15", "5-15", "6-15", "7-15", "8-15", "9-15", "10-15", "11-15", "12-15", "13-15", "14-15", "15-15", "16-15", "17-15", "18-15", "19-15",
               "1-16", "2-16", "3-16", "4-16", "5-16", "6-16", "7-16", "8-16", "9-16", "10-16", "11-16", "12-16", "13-16", "14-16", "15-16", "16-16", "17-16", "18-16", "19-16",
               "1-17", "2-17", "3-17", "4-17", "5-17", "6-17", "7-17", "8-17", "9-17", "10-17", "11-17", "12-17", "13-17", "14-17", "15-17", "16-17", "17-17", "18-17", "19-17",
               "1-18", "2-18", "3-18", "4-18", "5-18", "6-18", "7-18", "8-18", "9-18", "10-18", "11-18", "12-18", "13-18", "14-18", "15-18", "16-18", "17-18", "18-18", "19-18",
               "1-19", "2-19", "3-19", "4-19", "5-19", "6-19", "7-19", "8-19", "9-19", "10-19", "11-19", "12-19", "13-19", "14-19", "15-19", "16-19", "17-19", "18-19", "19-19"}
    Public ReadOnly Bit_Delta As Integer() = {0, 95, 190, 285}
    Public Structure Table
        Public PosCrossTable As List(Of List(Of Integer))
        Public ABB_Mask As BitBoard()
        Public Sub Init()
            Dim a As System.UInt128 = 1
            ABB_Mask = New BitBoard(Square_NB - 1) {}
            For i As Integer = 0 To Square_NB - 1
                Dim index As Integer = Index_BB(i)
                ABB_Mask(i) = New BitBoard(0)
                ABB_Mask(i).p(index) = (a << Shift_Num(i))
            Next i
            Dim WallNorth As Integer() = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17}
            Dim WallWest As Integer() = {19, 38, 57, 76, 95, 114, 133, 152, 171, 190, 209, 228, 247, 266, 285, 304, 323}
            Dim WallEast As Integer() = {37, 56, 75, 94, 113, 132, 151, 170, 189, 208, 227, 246, 265, 284, 303, 322}
            Dim WallSouth As Integer() = {343, 344, 345, 346, 347, 348, 349, 350, 351, 352, 353, 354, 355, 356, 357, 358, 359}
            PosCrossTable = New List(Of List(Of Integer))
            Dim b As Boolean
            For i As Integer = 0 To Square_NB - 1
                Dim li = New List(Of Integer)
                PosCrossTable.Add(li)
                b = False
                If i = 0 Then
                    PosCrossTable(i).Add(1)
                    PosCrossTable(i).Add(19)
                    b = True
                End If
                If i = 18 Then
                    PosCrossTable(i).Add(17)
                    PosCrossTable(i).Add(37)
                    b = True
                End If
                If i = 342 Then
                    PosCrossTable(i).Add(323)
                    PosCrossTable(i).Add(343)
                    b = True
                End If
                If i = 360 Then
                    PosCrossTable(i).Add(341)
                    PosCrossTable(i).Add(359)
                    b = True
                End If
                If WallNorth.Contains(i) Then
                    PosCrossTable(i).Add(i - 1)
                    PosCrossTable(i).Add(i + 1)
                    PosCrossTable(i).Add(i + 19)
                    b = True
                End If
                If WallWest.Contains(i) Then
                    PosCrossTable(i).Add(i - 19)
                    PosCrossTable(i).Add(i + 1)
                    PosCrossTable(i).Add(i + 19)
                    b = True
                End If
                If WallEast.Contains(i) Then
                    PosCrossTable(i).Add(i - 19)
                    PosCrossTable(i).Add(i - 1)
                    PosCrossTable(i).Add(i + 19)
                    b = True
                End If
                If WallSouth.Contains(i) Then
                    PosCrossTable(i).Add(i - 19)
                    PosCrossTable(i).Add(i - 1)
                    PosCrossTable(i).Add(i + 1)
                    b = True
                End If
                If b = False Then
                    PosCrossTable(i).Add(i - 19)
                    PosCrossTable(i).Add(i - 1)
                    PosCrossTable(i).Add(i + 1)
                    PosCrossTable(i).Add(i + 19)
                End If
            Next i
        End Sub
    End Structure

    Public Tbl As Table

    Public Structure BitBoard
        Public p As System.UInt128()
        Public Sub New(ByVal v As System.UInt128)
            p = New System.UInt128(Common.BB_Cnt - 1) {}
            For i As Integer = 0 To Common.BB_Cnt - 1
                p(i) = v
            Next i
        End Sub
        Public Sub New(ByVal v0 As System.UInt128, ByVal v1 As System.UInt128)
            p = New System.UInt128(Common.BB_Cnt - 1) {}
            p(0) = v0
            p(1) = v0
            p(2) = v0
            p(3) = v1
        End Sub
        Public Function BBTest() As System.UInt128
            Return p(0) Or p(1) Or p(2) Or p(3)
        End Function
        Public Function Square() As System.UInt128
            If p(0) > 0 Then
                Return Square_NB - 1 - System.UInt128.TrailingZeroCount(p(0)) - Rank_NB * 14
            End If
            If p(1) > 0 Then
                Return Square_NB - 1 - System.UInt128.TrailingZeroCount(p(1)) - Rank_NB * 9
            End If
            If p(2) > 0 Then
                Return Square_NB - 1 - System.UInt128.TrailingZeroCount(p(2)) - Rank_NB * 4
            End If
            If p(3) <> 0 Then
                Return Square_NB - 1 - System.UInt128.TrailingZeroCount(p(3))
            End If
            Return Square_NB
        End Function
        Public Function DeepCopy() As BitBoard
            Dim bb = New BitBoard(0)
            For i As Integer = 0 To BB_Cnt - 1
                bb.p(i) = p(i)
            Next i
            Return bb
        End Function
        Public Sub BBIni()
            p(0) = p(1) = p(2) = p(3) = 0
        End Sub
        Public Function BBXor(ByVal bb As BitBoard) As BitBoard
            For i As Integer = 0 To BB_Cnt - 1
                p(i) = p(i) Xor bb.p(i)
            Next i
            Return Me
        End Function
        Public Function BBAnd(ByVal bb As BitBoard) As BitBoard
            For i As Integer = 0 To BB_Cnt - 1
                p(i) = p(i) And bb.p(i)
            Next i
            Return Me
        End Function
        Public Function BBOr(ByVal bb As BitBoard) As BitBoard
            For i As Integer = 0 To BB_Cnt - 1
                p(i) = p(i) Or bb.p(i)
            Next i
            Return Me
        End Function
    End Structure
    Public Structure Record
        Public Players As String()
        Public StrMoves As List(Of String)
        Public Moves As List(Of Integer)
        Public Winner As Integer
        Public Ply As Integer
        Public Sub Init()
            Players = New String() {"", ""}
            StrMoves = New List(Of String)
            Moves = New List(Of Integer)
            Winner = Black
            Ply = 0
        End Sub
    End Structure
    Public Structure Position
        Public PosiNumber As Integer
        Public RecordNumber As Integer
        Public Ply As Integer
        Public Sub New(ByVal pn As Integer, ByVal rn As Integer, ByVal temp_ply As Integer)
            PosiNumber = pn
            RecordNumber = rn
            Ply = Ply
        End Sub
    End Structure
    Public Structure BoardTree
        Public Board As Integer()
        Public BB_Stone As BitBoard()
        Public BB_Occupied As BitBoard
        Public BB_Empty As BitBoard
        Public CurrentMoves As List(Of Integer)
        Public NextSeqNum As Integer()
        Public SeqNumberTable As Integer(,)
        Public Seq_BB As BitBoard(,)
        Public Dame_BB As BitBoard(,)
        Public Agehama As Integer()
        Public Hash_Key As Key
        Public Hash_Array As List(Of Key)
        Public SavedAgehama As Integer(,)
        Public ConnectFlag As Boolean()
        Public SavedSeqNum As Integer(,)
        Public SavedSeqBB As BitBoard(,)
        Public SavedDameBB As BitBoard(,)
        Public SavedBaseSeqBB As BitBoard()
        Public SavedBaseDameBB As BitBoard()
        Public SavedBaseSeqNum As Integer()
        Public SavedOppSeqDameBB As BitBoard(,)
        Public SavedMadeDameBB As BitBoard(,)
        Public SavedOppSeqNum As Integer(,)
        Public RemovedSeqBB As BitBoard(,)
        Public RemovedSeqNum As Integer(,)
        Public ToriFlag As Boolean()
        Public KouSq As Integer
        Public KouArray As Integer()
        Public CurrentHash As Rand
        Public PrevHash As Rand
        Public Ply As Integer
        Public RootMoves As List(Of Integer)
        Public RootColor As Integer

        Public Sub Init()
            Board = New Integer(Square_NB - 1) {}
            For i As Integer = 0 To Square_NB - 1
                Board(i) = Value_Empty
            Next i
            BB_Stone = New BitBoard(Color_NB - 1) {}
            For i As Integer = 0 To Color_NB - 1
                BB_Stone(i) = New BitBoard(0)
            Next i
            BB_Occupied = New BitBoard(0)
            BB_Empty = New BitBoard(System.UInt128.Parse("39614081257132168796771975167"), System.UInt128.Parse("75557863725914323419135"))
            CurrentMoves = New List(Of Integer)
            NextSeqNum = New Integer(Color_NB - 1) {0, 0}
            SeqNumberTable = New Integer(Color_NB - 1, Square_NB - 1) {}
            For i As Integer = 0 To Color_NB - 1
                For j As Integer = 0 To Square_NB - 1
                    SeqNumberTable(i, j) = Square_NB
                Next j
            Next i
            Seq_BB = New BitBoard(Color_NB - 1, Seq_Max - 1) {}
            Dame_BB = New BitBoard(Color_NB - 1, Seq_Max - 1) {}
            For i As Integer = 0 To Color_NB - 1
                For j As Integer = 0 To Seq_Max - 1
                    Seq_BB(i, j) = New BitBoard(0)
                    Dame_BB(i, j) = New BitBoard(0)
                Next j
            Next i
            Agehama = New Integer(Color_NB - 1) {0, 0}
            Hash_Key = 0
            Hash_Array = New List(Of Key)
            SavedAgehama = New Integer(Color_NB - 1, Ply_Max - 1) {}
            ConnectFlag = New Boolean(Ply_Max - 1) {}
            SavedSeqNum = New Integer(Ply_Max - 1, 2) {}
            SavedSeqBB = New BitBoard(Ply_Max - 1, 2) {}
            SavedDameBB = New BitBoard(Ply_Max - 1, 2) {}
            SavedBaseSeqBB = New BitBoard(Ply_Max - 1) {}
            SavedBaseDameBB = New BitBoard(Ply_Max - 1) {}
            SavedBaseSeqNum = New Integer(Ply_Max - 1) {}
            SavedOppSeqDameBB = New BitBoard(Ply_Max - 1, 3) {}
            SavedMadeDameBB = New BitBoard(Ply_Max - 1, 3) {}
            RemovedSeqBB = New BitBoard(Ply_Max - 1, 3) {}
            SavedOppSeqNum = New Integer(Ply_Max - 1, 3) {}
            RemovedSeqNum = New Integer(Ply_Max - 1, 3) {}
            ToriFlag = New Boolean(Ply_Max - 1) {}
            KouArray = New Integer(Ply_Max - 1) {}
            For i As Integer = 0 To Ply_Max - 1
                SavedBaseSeqBB(i) = New BitBoard(0)
                SavedBaseDameBB(i) = New BitBoard(0)
                'SavedBaseSeqNum(i) = New Integer
                SavedBaseSeqNum(i) = Seq_Max
                KouArray(i) = Square_NB
                'ToriFlag(i) = New Boolean
                For j As Integer = 0 To 3
                    If j <> 3 Then
                        SavedSeqBB(i, j) = New BitBoard(0)
                        SavedDameBB(i, j) = New BitBoard(0)
                        SavedSeqNum(i, j) = Seq_Max
                    End If
                    SavedOppSeqDameBB(i, j) = New BitBoard(0)
                    SavedOppSeqNum(i, j) = Seq_Max
                    SavedMadeDameBB(i, j) = New BitBoard(0)
                    RemovedSeqBB(i, j) = New BitBoard(0)
                Next j
            Next i
            KouSq = Square_NB
            CurrentHash = 0
            Ply = 0
            RootMoves = New List(Of Integer)
            RootColor = Black
        End Sub

        Public Function DeepCopy() As BoardTree
            Dim bt As BoardTree = New BoardTree()
            With bt
                .Init()
                .Board = New Integer(Square_NB - 1) {}
                For i As Integer = 0 To Square_NB - 1
                    .Board(i) = Board(i)
                Next i
                .BB_Stone = New BitBoard(Color_NB - 1) {}
                For i As Integer = 0 To Color_NB - 1
                    .BB_Stone(i) = BB_Stone(i).DeepCopy()
                Next i
                .BB_Occupied = BB_Occupied.DeepCopy()
                .BB_Empty = BB_Empty.DeepCopy()
                .CurrentMoves = New List(Of Integer)
                For Each cm In CurrentMoves
                    .CurrentMoves.Add(cm)
                Next
                .NextSeqNum = {NextSeqNum(0), NextSeqNum(1)}
                .SeqNumberTable = New Integer(Color_NB - 1, Square_NB - 1) {}
                For i As Integer = 0 To Color_NB - 1
                    For j As Integer = 0 To Square_NB - 1
                        .SeqNumberTable(i, j) = SeqNumberTable(i, j)
                    Next j
                Next i
                .Seq_BB = New BitBoard(Color_NB - 1, Seq_Max - 1) {}
                .Dame_BB = New BitBoard(Color_NB - 1, Seq_Max - 1) {}
                For i As Integer = 0 To Color_NB - 1
                    For j As Integer = 0 To Seq_Max - 1
                        .Seq_BB(i, j) = Seq_BB(i, j).DeepCopy()
                        .Dame_BB(i, j) = Dame_BB(i, j).DeepCopy()
                    Next j
                Next i
                .Agehama = New Integer(Color_NB - 1) {Agehama(0), Agehama(1)}
                .Hash_Key = Hash_Key
                .Hash_Array = New List(Of Key)
                For Each h In Hash_Array
                    .Hash_Array.Add(h)
                Next
                .SavedAgehama = New Integer(Color_NB - 1, Ply_Max - 1) {}
                .ConnectFlag = New Boolean(Ply_Max - 1) {}
                .SavedSeqNum = New Integer(Ply_Max - 1, 2) {}
                .SavedSeqBB = New BitBoard(Ply_Max - 1, 2) {}
                .SavedDameBB = New BitBoard(Ply_Max - 1, 2) {}
                .SavedBaseSeqBB = New BitBoard(Ply_Max - 1) {}
                .SavedBaseDameBB = New BitBoard(Ply_Max - 1) {}
                .SavedBaseSeqNum = New Integer(Ply_Max - 1) {}
                .SavedOppSeqDameBB = New BitBoard(Ply_Max - 1, 3) {}
                .SavedMadeDameBB = New BitBoard(Ply_Max - 1, 3) {}
                .RemovedSeqBB = New BitBoard(Ply_Max - 1, 3) {}
                .SavedOppSeqNum = New Integer(Ply_Max - 1, 3) {}
                .RemovedSeqNum = New Integer(Ply_Max - 1, 3) {}
                .ToriFlag = New Boolean(Ply_Max - 1) {}
                .KouArray = New Integer(Ply_Max - 1) {}
                For i As Integer = 0 To Ply_Max - 1
                    .SavedBaseSeqBB(i) = SavedBaseSeqBB(i).DeepCopy()
                    .SavedBaseDameBB(i) = SavedBaseDameBB(i).DeepCopy()
                    'SavedBaseSeqNum(i) = New Integer
                    .SavedBaseSeqNum(i) = SavedBaseSeqNum(i)
                    .KouArray(i) = KouArray(i)
                    'ToriFlag(i) = New Boolean
                    For j As Integer = 0 To 3
                        If j <> 3 Then
                            .SavedSeqBB(i, j) = SavedSeqBB(i, j).DeepCopy()
                            .SavedDameBB(i, j) = SavedDameBB(i, j).DeepCopy()
                            .SavedSeqNum(i, j) = Seq_Max
                        End If
                        .SavedOppSeqDameBB(i, j) = SavedOppSeqDameBB(i, j).DeepCopy()
                        .SavedOppSeqNum(i, j) = Seq_Max
                        .SavedMadeDameBB(i, j) = SavedMadeDameBB(i, j).DeepCopy()
                        .RemovedSeqBB(i, j) = RemovedSeqBB(i, j).DeepCopy()
                    Next j
                Next i
                .KouSq = KouSq
                .CurrentHash = CurrentHash
                .Ply = Ply
                .RootMoves = New List(Of Integer)
                For Each rm In RootMoves
                    .RootMoves.Add(rm)
                Next
                .RootColor = RootColor
            End With
            Return bt
        End Function

        Public Sub DoMove(ByVal sq As Integer, ByVal color As Integer, ByVal temp_ply As Integer) 'plyは不要かも？
            Dim v0 = New List(Of Integer)
            Dim v1 = New List(Of Integer)
            Dim v2 = New List(Of Integer)
            Dim AddDameCount As Integer

            'If Seq_BB(1, 20).BBTest() > 0 Then
            'Dim a = 0
            'End If

            'Dim Count0 As Integer
            Board(sq) = color
            BB_Stone(color).p(Index_BB(sq)) = BB_Stone(color).p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
            BB_Occupied.p(Index_BB(sq)) = BB_Occupied.p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
            CurrentMoves.Add(sq)
            BB_Empty.p(Index_BB(sq)) = BB_Empty.p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
            PrevHash = CurrentHash
            Hash_Array.Add(Hash_Key)
            Hash_Key = Hash_Key Xor StoneRand(color, sq)
            SavedAgehama(color, temp_ply) = Agehama(color)
            SavedAgehama(color Xor 1, temp_ply) = Agehama(color Xor 1)
            KouSq = Square_NB
            KouArray(temp_ply) = Square_NB
            Dim limit = Tbl.PosCrossTable(sq).Count - 1
            Dim li = New List(Of Integer)
            For i As Integer = 0 To limit
                li.Add(Tbl.PosCrossTable(sq)(i))
            Next i
            Dim ConnectCount As Integer
            Dim ConnectSq = New List(Of Integer)
            Dim EmptySq = New List(Of Integer)
            'limit = li.Count - 1
            For i As Integer = 0 To limit
                If Board(li(i)) = color Then
                    ConnectSq.Add(li(i))
                    ConnectCount += 1
                End If
                If Board(li(i)) = Value_Empty Then
                    EmptySq.Add(li(i))
                    AddDameCount += 1
                End If
            Next i
            If ConnectCount = 0 Then
                ' 自分の石と連絡しない手の場合
                ConnectFlag(temp_ply) = False
                SeqNumberTable(color, sq) = NextSeqNum(color)
                Seq_BB(color, NextSeqNum(color)).p(Index_BB(sq)) = Seq_BB(color, NextSeqNum(color)).p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
                limit = EmptySq.Count - 1
                For i As Integer = 0 To limit
                    Dim v As Integer = EmptySq(i)
                    Dame_BB(color, NextSeqNum(color)).p(Index_BB(v)) = Dame_BB(color, NextSeqNum(color)).p(Index_BB(v)) Xor Tbl.ABB_Mask(v).p(Index_BB(v))
                Next i
                NextSeqNum(color) += 1
                v0.Add(SeqNumberTable(color, sq))
            Else
                '自分の石と連絡している場合の手（ノビ, サガリ, ツギ他）
                ConnectFlag(temp_ply) = True
                limit = ConnectSq.Count - 1
                For i As Integer = 0 To limit
                    If v0.Contains(SeqNumberTable(color, ConnectSq(i))) = False Then
                        v0.Add(SeqNumberTable(color, ConnectSq(i)))
                    End If
                Next i
                Dim BaseNumber = v0(0)
                SeqNumberTable(color, sq) = BaseNumber
                SavedBaseSeqNum(temp_ply) = BaseNumber
                SavedBaseSeqBB(temp_ply) = Seq_BB(color, BaseNumber).DeepCopy()
                SavedBaseDameBB(temp_ply) = Dame_BB(color, BaseNumber).DeepCopy()
                Seq_BB(color, BaseNumber).p(Index_BB(sq)) = Seq_BB(color, BaseNumber).p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
                limit = EmptySq.Count - 1
                For i As Integer = 0 To limit
                    Dim v As Integer = EmptySq(i)
                    If (Dame_BB(color, BaseNumber).p(Index_BB(v)) And Tbl.ABB_Mask(v).p(Index_BB(v))) = 0 Then
                        Dame_BB(color, BaseNumber).p(Index_BB(v)) = Dame_BB(color, BaseNumber).p(Index_BB(v)) Xor Tbl.ABB_Mask(v).p(Index_BB(v))
                    End If
                Next i
                If v0.Count > 1 Then
                    limit = v0.Count - 1
                    Dim index As Integer = 0
                    For i As Integer = 0 To limit
                        If v0(i) = BaseNumber Then
                            Continue For
                        End If
                        SavedSeqNum(temp_ply, index) = v0(i)
                        SavedSeqBB(temp_ply, index) = Seq_BB(color, v0(i)).DeepCopy()
                        SavedDameBB(temp_ply, index) = Dame_BB(color, v0(i)).DeepCopy()
                        Seq_BB(color, BaseNumber) = Seq_BB(color, BaseNumber).BBOr(Seq_BB(color, v0(i)))
                        Dame_BB(color, BaseNumber) = Dame_BB(color, BaseNumber).BBOr(Dame_BB(color, v0(i)))
                        'For j As Integer = 0 To BB_Cnt - 1
                        'Seq_BB(color, BaseNumber).p(j) = Seq_BB(color, BaseNumber).p(j) Or Seq_BB(color, v0(i)).p(j)
                        'Dame_BB(color, BaseNumber).p(j) = Dame_BB(color, BaseNumber).p(j) Or Dame_BB(color, v0(i)).p(j)
                        'Next j
                        Dim bb = Seq_BB(color, v0(i)).DeepCopy()
                        While bb.BBTest() > 0
                            Dim pos = bb.Square()
                            bb.p(Index_BB(pos)) = bb.p(Index_BB(pos)) Xor Tbl.ABB_Mask(pos).p(Index_BB(pos))
                            SeqNumberTable(color, pos) = BaseNumber
                        End While
                        Seq_BB(color, v0(i)).BBIni()
                        Dame_BB(color, v0(i)).BBIni()
                        index += 1
                    Next i
                End If
                Dame_BB(color, BaseNumber).p(Index_BB(sq)) = Dame_BB(color, BaseNumber).p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
            End If
            ' 4つの連をツグ手の場合、相手の駄目を詰めないので終了
            If ConnectCount = 4 Then
                Ply += 1
                CurrentHash = Hash_Key
                Return
            End If

            '自分の石と連絡せず、相手の駄目も詰めない手の場合終了
            If AddDameCount = 4 Then
                Ply += 1
                CurrentHash = Hash_Key
                Return
            End If
            Dim count As Integer = 0
            Dim tori_cnt As Integer = 0
            Dim m As Integer = 0
            Dim n As Integer = 0
            limit = li.Count - 1
            For i As Integer = 0 To limit
                If Board(li(i)) = (color Xor 1) Then
                    v1.Add(SeqNumberTable((color Xor 1), li(i)))
                    v2.Add(li(i))
                    n += 1
                End If
            Next i
            Dim vs = New List(Of Integer)
            limit = v1.Count - 1
            For i As Integer = 0 To limit
                Dim a As Integer = v1(i)
                If vs.Contains(a) Then
                    Continue For
                End If
                Dim b As Integer = v2(i)
                vs.Add(a)
                Dim temp_bb = (Dame_BB(color Xor 1, a).p(Index_BB(sq)) And Tbl.ABB_Mask(sq).p(Index_BB(sq)))
                'Dim temp_bb = Dame_BB(color Xor 1, a)
                'temp_bb = temp_bb.BBAnd(Tbl.ABB_Mask(b)) 'If (Dame_BB(color Xor 1, a).p(Index_BB(sq)) And Tbl.ABB_Mask(sq).p(Index_BB(sq))) > 0 Then
                If temp_bb > 0 Then
                    SavedOppSeqNum(temp_ply, count) = a
                    SavedOppSeqDameBB(temp_ply, count) = Dame_BB(color Xor 1, a).DeepCopy()
                    Dame_BB(color Xor 1, a).p(Index_BB(sq)) = Dame_BB(color Xor 1, a).p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
                    count += 1
                    Dim bb_compare As System.UInt128 = Dame_BB(color Xor 1, a).p(0) Or Dame_BB(color Xor 1, a).p(1) Or Dame_BB(color Xor 1, a).p(2) Or Dame_BB(color Xor 1, a).p(3)
                    If bb_compare = 0 Then
                        Dim l As Integer = 0
                        ' トリの手の場合
                        For j As Integer = 0 To BB_Cnt - 1
                            Dim bb0 As System.UInt128 = Seq_BB(color Xor 1, a).p(j)
                            l += System.UInt128.PopCount(bb0)
                        Next j
                        Agehama(color) += l
                        ToriFlag(temp_ply) = True

                        ' 取った相手の石の連・碁盤・空白の情報を更新する
                        Dim bb As BitBoard = Seq_BB(color Xor 1, a).DeepCopy()
                        BB_Empty = BB_Empty.BBXor(bb)
                        BB_Stone(color Xor 1) = BB_Stone(color Xor 1).BBXor(bb)
                        BB_Occupied = BB_Occupied.BBXor(bb)
                        While bb.BBTest() > 0
                            Dim pos = bb.Square()
                            bb = bb.BBXor(Tbl.ABB_Mask(pos))
                            SeqNumberTable(color Xor 1, pos) = Seq_Max
                            Board(pos) = Value_Empty
                            Hash_Key = Hash_Key Xor StoneRand(color Xor 1, pos)
                        End While
                        SavedMadeDameBB(temp_ply, m) = Seq_BB(color Xor 1, a).DeepCopy()
                        ' 自分の駄目を作る
                        bb = SavedMadeDameBB(temp_ply, m).DeepCopy()
                        While bb.BBTest() > 0
                            Dim pos = bb.Square()
                            bb = bb.BBXor(Tbl.ABB_Mask(pos))
                            Dim limit2 As Integer = Tbl.PosCrossTable(pos).Count - 1
                            Dim li2 = New List(Of Integer)
                            For j As Integer = 0 To limit2
                                Dim v As Integer = Tbl.PosCrossTable(pos)(j)
                                If li2.Contains(SeqNumberTable(color, v)) Then
                                    Continue For
                                End If
                                li2.Add(SeqNumberTable(color, v))
                                If Board(v) = color Then
                                    Dame_BB(color, SeqNumberTable(color, v)) = Dame_BB(color, SeqNumberTable(color, v)).BBXor(Tbl.ABB_Mask(pos))
                                    'If (Dame_BB(color, SeqNumberTable(color, v)).p(j) And Tbl.ABB_Mask(v).p(Index_BB(v))) = 0 Then
                                    'Dame_BB(color, SeqNumberTable(color, v)).p(j) = Dame_BB(color, SeqNumberTable(color, v)).p(j) Xor Tbl.ABB_Mask(pos).p(Index_BB(pos))
                                    'End If
                                End If
                            Next j
                        End While
                        ' 取った連番号と位置を保存する
                        RemovedSeqNum(temp_ply, tori_cnt) = a
                        RemovedSeqBB(temp_ply, m) = Seq_BB(color Xor 1, a).DeepCopy()
                        Seq_BB(color Xor 1, a).BBIni()
                        Dame_BB(color Xor 1, a).BBIni()
                        tori_cnt += 1
                        m += 1
                    End If
                End If
            Next i
            If AddDameCount = 0 And ConnectCount = 0 And ToriFlag(temp_ply) = True And m = 1 Then
                For i As Integer = 0 To n - 1
                    Dim cnt As Integer = 0
                    Dim index As Integer = 0
                    For j As Integer = 0 To BB_Cnt - 1
                        cnt += System.UInt128.PopCount(SavedMadeDameBB(temp_ply, i).p(j))
                        If cnt > 0 Then
                            index = j
                            Exit For
                        End If
                    Next j
                    If cnt = 1 Then
                        Dim pos = RemovedSeqBB(temp_ply, i).Square()
                        KouSq = pos
                        KouArray(temp_ply) = pos
                        Exit For
                    End If
                Next
            End If
            Ply += 1
            CurrentHash = Hash_Key
        End Sub
        Public Sub UnDoMove(ByVal sq As Integer, ByVal color As Integer, ByVal temp_ply As Integer)
            Board(sq) = Value_Empty
            BB_Stone(color).p(Index_BB(sq)) = BB_Stone(color).p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
            BB_Occupied.p(Index_BB(sq)) = BB_Occupied.p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
            Dim l As Integer = CurrentMoves.Count - 1
            CurrentMoves.RemoveAt(l)
            BB_Empty.p(Index_BB(sq)) = BB_Empty.p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
            CurrentHash = Hash_Key = PrevHash
            l = Hash_Array.Count - 1
            If l = 1 Then
                PrevHash = 0
            Else
                PrevHash = Hash_Array(l)
            End If
            l = Hash_Array.Count - 1
            Hash_Array.RemoveAt(l)
            Agehama(color) = SavedAgehama(color, temp_ply)
            Agehama(color Xor 1) = SavedAgehama(color Xor 1, temp_ply)
            If temp_ply = 1 Then
                KouSq = Square_NB
            Else
                KouSq = KouArray(temp_ply - 1)
            End If
            KouArray(temp_ply) = 0
            SeqNumberTable(color, sq) = Square_NB
            Ply -= 1
            If ConnectFlag(temp_ply) = False Then
                ' 自分の石と連絡していない手
                'SeqNumberTable(color, sq) = Square_NB
                Seq_BB(color, NextSeqNum(color) - 1).BBIni()
                Dame_BB(color, NextSeqNum(color) - 1).BBIni()
                NextSeqNum(color) -= 1
            Else
                ' 自分の石と連絡している場合の手（ノビ, サガリ, ツギ他）
                ' 基になる連番号の情報を戻す
                Seq_BB(color, SavedBaseSeqNum(temp_ply)) = SavedBaseSeqBB(temp_ply).DeepCopy()
                Dame_BB(color, SavedBaseSeqNum(temp_ply)) = SavedBaseDameBB(temp_ply).DeepCopy()
                'Dame_BB(color, SavedBaseSeqNum(temp_ply)).p(Index_BB(sq)) = Dame_BB(color, SavedBaseSeqNum(temp_ply)).p(Index_BB(sq)) Xor Tbl.ABB_Mask(sq).p(Index_BB(sq))
                ConnectFlag(temp_ply) = False
                SavedBaseSeqNum(temp_ply) = Seq_Max
                SavedBaseSeqBB(temp_ply).BBIni()
                SavedBaseDameBB(temp_ply).BBIni()
                For i As Integer = 0 To 2
                    If SavedSeqNum(temp_ply, i) = Seq_Max Then
                        Exit For
                    End If
                    Seq_BB(color, SavedSeqNum(temp_ply, i)) = SavedSeqBB(temp_ply, i).DeepCopy()
                    Dim bb As BitBoard = Seq_BB(color, SavedSeqNum(temp_ply, i)).DeepCopy()
                    While bb.BBTest() > 0
                        Dim pos = bb.Square()
                        bb = bb.BBXor(Tbl.ABB_Mask(pos))
                        SeqNumberTable(color, pos) = SavedSeqNum(temp_ply, i)
                    End While
                    Dame_BB(color, SavedSeqNum(temp_ply, i)) = SavedDameBB(temp_ply, i).DeepCopy()
                    SavedSeqNum(temp_ply, i) = Seq_Max
                    SavedSeqBB(temp_ply, i).BBIni()
                    SavedDameBB(temp_ply, i).BBIni()
                Next i
            End If
            For i As Integer = 0 To BB_Cnt - 1
                If SavedOppSeqNum(temp_ply, i) = Seq_Max Then
                    Exit For
                End If
                Dame_BB(color Xor 1, SavedOppSeqNum(temp_ply, i)) = SavedOppSeqDameBB(temp_ply, i).DeepCopy()
                SavedOppSeqNum(temp_ply, i) = Seq_Max
                SavedOppSeqDameBB(temp_ply, i).BBIni()
            Next i
            If ToriFlag(temp_ply) = True Then
                For i As Integer = 0 To 3
                    If RemovedSeqNum(temp_ply, i) = Seq_Max Then
                        Exit For
                    End If
                    Seq_BB(color Xor 1, RemovedSeqNum(temp_ply, i)) = RemovedSeqBB(temp_ply, i).DeepCopy()
                    Dim bb = RemovedSeqBB(temp_ply, i).DeepCopy()
                    BB_Empty = BB_Empty.BBXor(bb)
                    BB_Stone(color Xor 1) = BB_Stone(color Xor 1).BBXor(bb)
                    BB_Occupied = BB_Occupied.BBXor(bb)
                    While bb.BBTest() > 0
                        Dim pos = bb.Square()
                        bb = bb.BBXor(Tbl.ABB_Mask(pos))
                        SeqNumberTable(color Xor 1, pos) = RemovedSeqNum(temp_ply, i)
                        Board(pos) = color Xor 1
                    End While
                    RemovedSeqNum(temp_ply, i) = Seq_Max
                    RemovedSeqBB(temp_ply, i).BBIni()
                Next i
                For i As Integer = 0 To 3
                    If SavedMadeDameBB(temp_ply, i).BBTest() = 0 Then
                        Continue For
                    End If
                    Dim bb = SavedMadeDameBB(temp_ply, i).DeepCopy()
                    While bb.BBTest() > 0
                        Dim pos = bb.Square()
                        bb = bb.BBXor(Tbl.ABB_Mask(pos))
                        Dim limit = Tbl.PosCrossTable(pos).Count() - 1
                        For j As Integer = 0 To limit
                            Dim v = Tbl.PosCrossTable(pos)(j)
                            If Board(v) = color Then
                                If (Dame_BB(color, SeqNumberTable(color, v)).p(Index_BB(v)) And Tbl.ABB_Mask(v).p(Index_BB(v))) > 0 Then
                                    Dame_BB(color, SeqNumberTable(color, v)).p(Index_BB(v)) = Dame_BB(color, SeqNumberTable(color, v)).p(Index_BB(v)) Xor Tbl.ABB_Mask(v).p(Index_BB(v))
                                End If
                            End If
                        Next j
                    End While
                    SavedMadeDameBB(temp_ply, i).BBIni()
                Next i
            End If
        End Sub
        Public Function BoardToString() As String
            Dim i As Integer
            Dim s As String = ""
            For i = 0 To Square_NB - 1
                s += Board(i).ToString()
            Next i
            Dim mc = CurrentMoves.Count()
            Dim limit = 40 - mc
            i = mc - 1
            While i >= 0
                s += "-" + CurrentMoves(i).ToString()
                i -= 1
            End While
            For i = 0 To limit
                s += "-None"
            Next i
            If RootColor = Black Then
                s += "-b"
            Else
                s += "w"
            End If
            Return s
        End Function
    End Structure
    Public Structure TT2
        Public value As Dictionary(Of Rand, Single)
    End Structure
    Public Class Node
        Public Color As Integer
        Public ParentIndex As Integer
        Public ThisIndex As Integer
        Public TrialCount As Integer
        Public PlayoutCount As Integer
        Public WinCount As Integer
        Public DrawCount As Integer
        Public LostCount As Integer
        Public EvalCount As Integer
        Public WinRateSum As Single
        Public LostRateSum As Single
        Public IsLeaf As Boolean
        Public ChildIndexes As List(Of Integer)
        Public Move As Integer
        Public PolicyResult As Single
        Public Sub Init()
            Color = Black
            ParentIndex = Int32.MaxValue
            ThisIndex = Int32.MaxValue
            TrialCount = 0
            PlayoutCount = 0
            WinCount = 0
            DrawCount = 0
            LostCount = 0
            EvalCount = 0
            WinRateSum = 0.0F
            LostRateSum = 0.0F
            IsLeaf = True
            ChildIndexes = New List(Of Integer)
            'ChildIndexes.Clear()
            Move = 0 '361の方がよいか？
            PolicyResult = 0.0F
        End Sub
    End Class
    Public Class MCTSTree
        Public BTree As BoardTree
        Public NodeList As List(Of Node)
        Public PlayOutCount As Integer
        Public RootOutput As Single()
        'Public PlayOutCount As Integer
        Public ValueLambda As Single
        Public nthr As Integer
        Public TaskNumber As Integer
        Public SearchTimeLimit As Integer
        Public TimeBuffer As Integer
        Public sw As Stopwatch
        Public queue_from_main_thread_p As Queue(Of String)
        Public queue_to_main_thread_p As Queue(Of String)
        Public queue_from_main_thread_v As Queue(Of String)
        Public queue_to_main_thread_v As Queue(Of String)
        Public tt As TT2
        Public is_abort As Boolean
        Public is_finished As Boolean
        Public Sub Init()
            BTree.Init()
            NodeList = New List(Of Node)
            PlayOutCount = 0
            RootOutput = New Single(Square_NB - 1) {}
            ValueLambda = 0.5F 'temporary value
            nthr = 30
            TaskNumber = 0
            SearchTimeLimit = 0
            TimeBuffer = 500
            queue_from_main_thread_p = New Queue(Of String)
            queue_to_main_thread_p = New Queue(Of String)
            queue_from_main_thread_v = New Queue(Of String)
            queue_to_main_thread_v = New Queue(Of String)
            tt = New TT2()
            is_abort = False
            is_finished = False
        End Sub
    End Class
End Module
