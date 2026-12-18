Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Text
Public Module SelfTestRunner
    Private _pass As Integer
    Private _fail As Integer
    Private ReadOnly _lines As New List(Of String)()
    Private Sub Check(name As String, ok As Boolean, detail As String)
        If ok Then _pass += 1 Else _fail += 1
        _lines.Add(If(ok, "PASS", "FAIL") & ": " & name & If(detail = "", "", " (" & detail & ")"))
    End Sub
    Public Function Run(outDir As String) As Integer
        _pass = 0 : _fail = 0 : _lines.Clear()
        Try

            Check("全角数字を半角化", CoreEngine.ToHalfWidth("１２３ＡＢ") = "123AB", "")
            Check("郵便番号7桁をハイフン形式へ", CoreEngine.NormalizePostal("〒１０００００１") = "100-0001", "")
            Check("郵便番号検証OK", CoreEngine.IsValidPostal("1000001"), "")
            Check("郵便番号検証NG", Not CoreEngine.IsValidPostal("100-001"), "")
            Check("丁目・番・号をハイフン化", CoreEngine.NormalizeAddress("千代田１丁目２番３号").Contains("千代田1-2-3"), CoreEngine.NormalizeAddress("千代田１丁目２番３号"))
            Check("全角ハイフン統一", CoreEngine.NormalizeAddress("丸の内２－３").Contains("丸の内2-3"), "")
            Check("全角スペース除去(市区町村後)", Not CoreEngine.NormalizeAddress("東京都　千代田区").Contains(" "), CoreEngine.NormalizeAddress("東京都　千代田区"))
            Check("サンプル処理に統一済み郵便番号", CoreEngine.ProcessText(CoreEngine.SampleText()).Contains("100-0001"), "")
            Check("サンプル処理に1-2-3", CoreEngine.ProcessText(CoreEngine.SampleText()).Contains("1-2-3"), "")
            Check("空入力は案内", CoreEngine.ProcessText("").Contains("空"), "")
            Check("元文字列は不変更", CoreEngine.SampleText().Contains("１０００００１"), "")
            Check("番地・号のみも変換", CoreEngine.NormalizeAddress("梅田3番地1号").Contains("梅田3-1"), "")

        Catch ex As Exception
            Check("例外なし", False, ex.Message)
        End Try
        _lines.Insert(0, "住所表記ゆれクリーナー工房(無料版) selftest: " & _pass & "/" & (_pass + _fail) & " 合格")
        Try
            Directory.CreateDirectory(outDir)
            File.WriteAllLines(Path.Combine(outDir, "selftest-report.txt"), _lines, New UTF8Encoding(False))
        Catch
        End Try
        For Each line In _lines
            Console.WriteLine(line)
        Next
        Return If(_fail = 0, 0, 1)
    End Function
End Module
