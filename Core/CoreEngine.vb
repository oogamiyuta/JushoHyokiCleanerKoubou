Imports System
Imports System.Collections.Generic
Imports System.Text
Imports System.Text.RegularExpressions
' 住所表記ゆれの統一(オフライン、外部送信なし)。元データは変更しない。
Public Module CoreEngine
    Public Function SampleText() As String
        Return "〒１０００００１,東京都千代田区千代田１丁目２番３号,ダミー 太郎" & vbCrLf &
               "100-0002,東京都　千代田区　丸の内 ２－３－４,ダミー 花子" & vbCrLf &
               "5300001,大阪府大阪市北区梅田3丁目1番1号,サンプル 商店"
    End Function
    Public Function ToHalfWidth(s As String) As String
        If s Is Nothing Then Return ""
        Dim sb As New StringBuilder()
        For Each ch As Char In s
            Dim code = AscW(ch)
            If code = &H3000 Then
                sb.Append(" "c)
            ElseIf code >= &HFF01 AndAlso code <= &HFF5E Then
                sb.Append(ChrW(code - &HFEE0))
            Else
                sb.Append(ch)
            End If
        Next
        Return sb.ToString()
    End Function
    Public Function NormalizePostal(s As String) As String
        Dim t = ToHalfWidth(If(s, "")).Trim().Replace("〒", "").Replace(" ", "")
        Dim m = Regex.Match(t, "^(\d{3})-?(\d{4})$")
        If m.Success Then Return m.Groups(1).Value & "-" & m.Groups(2).Value
        Return t
    End Function
    Public Function IsValidPostal(s As String) As Boolean
        Return Regex.IsMatch(NormalizePostal(s), "^\d{3}-\d{4}$")
    End Function
    Public Function NormalizeAddress(s As String) As String
        Dim t = ToHalfWidth(If(s, ""))
        For Each h In {"‐", "‑", "‒", "–", "—", "−", "―"}
            t = t.Replace(h, "-")
        Next
        t = t.Replace("ヵ", "ヶ").Replace("ケ丘", "ヶ丘")
        t = Regex.Replace(t, "(\d+)丁目(\d+)番地?(\d+)号", "$1-$2-$3")
        t = Regex.Replace(t, "(\d+)丁目(\d+)番地?", "$1-$2")
        t = Regex.Replace(t, "(\d+)番地(\d+)号", "$1-$2")
        t = Regex.Replace(t, "\s+", " ")
        t = Regex.Replace(t, "\s*-\s*", "-")
        t = Regex.Replace(t, "([都道府県市区町村]) ", "$1")
        Return t.Trim()
    End Function
    Public Function NormalizeField(s As String) As String
        Dim t = If(s, "").Trim()
        If Regex.IsMatch(ToHalfWidth(t).Replace("〒", "").Replace(" ", ""), "^\d{3}-?\d{4}$") Then
            Return NormalizePostal(t)
        End If
        Return NormalizeAddress(t)
    End Function
    Public Function ProcessText(input As String) As String
        If String.IsNullOrWhiteSpace(input) Then Return "入力が空です。宛名CSV(1行1件)を貼り付けてください。"
        Dim out As New List(Of String)()
        Dim changed = 0 : Dim total = 0
        For Each raw In input.Split({vbCrLf, vbLf}, StringSplitOptions.None)
            If raw.Trim() = "" Then Continue For
            total += 1
            Dim fields = raw.Split(","c)
            For i = 0 To fields.Length - 1
                fields(i) = NormalizeField(fields(i))
            Next
            Dim line = String.Join(",", fields)
            If line <> raw.Trim() Then changed += 1
            out.Add(line)
        Next
        out.Add("")
        out.Add("--- " & total & "件中 " & changed & "件を変更しました。元データは変更していません。郵便番号と住所の対応は自動では検証しません(オフラインのため)。")
        Return String.Join(vbCrLf, out)
    End Function
End Module
