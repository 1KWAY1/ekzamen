Attribute VB_Name = "ExcelToSql"
Option Explicit

Private gKeys As Object

Public Sub GenerateSql()
    Dim wb As Workbook, ws As Worksheet, sql As String, dbName As String, base As String
    Set wb = ActiveWorkbook

    base = wb.Name
    If InStrRev(base, ".") > 0 Then base = Left$(base, InStrRev(base, ".") - 1)

    dbName = InputBox("Имя базы данных на сервере:", "Генератор SQL", base)
    If Len(dbName) = 0 Then Exit Sub

    Set gKeys = CollectKeys(wb)

    sql = "IF DB_ID(N'" & dbName & "') IS NULL CREATE DATABASE [" & dbName & "];" & vbCrLf & "GO" & vbCrLf
    sql = sql & "USE [" & dbName & "];" & vbCrLf & "GO" & vbCrLf & vbCrLf
    sql = sql & BuildDrop(wb) & vbCrLf

    For Each ws In wb.Worksheets
        If Trim(CStr(ws.Cells(1, 1).Value)) <> "" Then
            sql = sql & BuildSheet(ws) & vbCrLf
        End If
    Next ws

    WriteUtf8 wb.Path & "\" & base & ".sql", sql
    MsgBox "Готово:" & vbCrLf & wb.Path & "\" & base & ".sql", vbInformation
End Sub

Private Function CollectKeys(wb As Workbook) As Object
    Dim res As Object: Set res = CreateObject("Scripting.Dictionary")
    Dim ws As Worksheet, c As Long, r As Long, lastC As Long, lastR As Long, firstRow As Long
    For Each ws In wb.Worksheets
        If Trim(CStr(ws.Cells(1, 1).Value)) <> "" Then
            lastC = LastCol(ws): lastR = LastRow(ws)
            firstRow = IIf(NoHeader(ws, lastC), 1, 2)
            For c = 1 To lastC
                Dim d As Object: Set d = CreateObject("Scripting.Dictionary")
                Dim n As Long: n = 0
                For r = firstRow To lastR
                    Dim v As String: v = CStr(ws.Cells(r, c).Value)
                    If Len(v) > 0 Then
                        n = n + 1
                        If Not d.Exists(v) Then d.Add v, 1
                    End If
                Next r
                If n >= 5 And d.Count >= n * 0.9 Then
                    Dim nm As String: nm = HeaderName(ws, c, lastC, firstRow)
                    If Not res.Exists(nm) Then res.Add nm, 1
                End If
            Next c
        End If
    Next ws
    Set CollectKeys = res
End Function

Private Function BuildDrop(wb As Workbook) As String
    Dim ws As Worksheet, c As Long, s As String
    Dim lastC As Long, lastR As Long, firstRow As Long, nmc As String
    Dim dicts As Object: Set dicts = CreateObject("Scripting.Dictionary")
    For Each ws In wb.Worksheets
        If Trim(CStr(ws.Cells(1, 1).Value)) <> "" Then
            s = s & "IF OBJECT_ID('[vw_" & ws.Name & "]','V') IS NOT NULL DROP VIEW [vw_" & ws.Name & "];" & vbCrLf
        End If
    Next ws
    For Each ws In wb.Worksheets
        If Trim(CStr(ws.Cells(1, 1).Value)) <> "" Then
            s = s & "IF OBJECT_ID('[" & ws.Name & "]','U') IS NOT NULL DROP TABLE [" & ws.Name & "];" & vbCrLf
        End If
    Next ws
    For Each ws In wb.Worksheets
        If Trim(CStr(ws.Cells(1, 1).Value)) <> "" Then
            lastC = LastCol(ws): lastR = LastRow(ws)
            firstRow = IIf(NoHeader(ws, lastC), 1, 2)
            For c = 1 To lastC
                nmc = HeaderName(ws, c, lastC, firstRow)
                If (InStr(ColType(ws, c, lastR, firstRow), "VARCHAR") > 0) And IsDictionary(ws, c, lastR, firstRow, nmc) Then
                    If Not dicts.Exists(nmc) Then dicts.Add nmc, 1
                End If
            Next c
        End If
    Next ws
    Dim k As Variant
    For Each k In dicts.Keys
        s = s & "IF OBJECT_ID('[" & k & "]','U') IS NOT NULL DROP TABLE [" & k & "];" & vbCrLf
    Next k
    BuildDrop = s & "GO" & vbCrLf
End Function

Private Function BuildSheet(ws As Worksheet) As String
    Dim lastC As Long, lastR As Long, c As Long, r As Long, firstRow As Long
    lastC = LastCol(ws): lastR = LastRow(ws)
    firstRow = IIf(NoHeader(ws, lastC), 1, 2)

    Dim typ() As String, isDict() As Boolean, nm() As String
    ReDim typ(1 To lastC): ReDim isDict(1 To lastC): ReDim nm(1 To lastC)
    For c = 1 To lastC
        nm(c) = HeaderName(ws, c, lastC, firstRow)
        typ(c) = ColType(ws, c, lastR, firstRow)
        isDict(c) = (InStr(typ(c), "VARCHAR") > 0) And IsDictionary(ws, c, lastR, firstRow, nm(c))
    Next c

    Dim s As String

    For c = 1 To lastC
        If isDict(c) Then
            Dim d As Object: Set d = CreateObject("Scripting.Dictionary")
            Dim mxLen As Long: mxLen = 0
            For r = firstRow To lastR
                Dim cellVal As String: cellVal = CStr(ws.Cells(r, c).Value)
                If Len(cellVal) > 0 Then
                    If Not d.Exists(cellVal) Then d.Add cellVal, 1
                    If Len(cellVal) > mxLen Then mxLen = Len(cellVal)
                End If
            Next r
            s = s & "IF OBJECT_ID('[" & nm(c) & "]','U') IS NULL CREATE TABLE [" & nm(c) & "] " & _
                    "([Id] INT IDENTITY(1,1) CONSTRAINT [PK_" & nm(c) & "] PRIMARY KEY, [Name] NVARCHAR(" & Bucket(mxLen) & ") NOT NULL CONSTRAINT [UQ_" & nm(c) & "] UNIQUE);" & vbCrLf
            Dim k As Variant
            For Each k In d.Keys
                s = s & "INSERT INTO [" & nm(c) & "] ([Name]) SELECT N'" & Esc(CStr(k)) & "' " & _
                        "WHERE NOT EXISTS (SELECT 1 FROM [" & nm(c) & "] WHERE [Name]=N'" & Esc(CStr(k)) & "');" & vbCrLf
            Next k
            s = s & "GO" & vbCrLf
        End If
    Next c

    s = s & "CREATE TABLE [" & ws.Name & "] (" & vbCrLf & "  [Id] INT IDENTITY(1,1) CONSTRAINT [PK_" & ws.Name & "] PRIMARY KEY," & vbCrLf
    For c = 1 To lastC
        If isDict(c) Then
            s = s & "  [" & nm(c) & "_id] INT NULL CONSTRAINT [FK_" & ws.Name & "_" & nm(c) & "] REFERENCES [" & nm(c) & "]([Id])"
        Else
            s = s & "  [" & nm(c) & "] " & typ(c)
        End If
        If c < lastC Then s = s & ","
        s = s & vbCrLf
    Next c
    s = s & ");" & vbCrLf & "GO" & vbCrLf

    Dim cols As String
    cols = ""
    For c = 1 To lastC
        cols = cols & IIf(isDict(c), "[" & nm(c) & "_id]", "[" & nm(c) & "]")
        If c < lastC Then cols = cols & ", "
    Next c
    For r = firstRow To lastR
        Dim vals As String: vals = ""
        For c = 1 To lastC
            If isDict(c) Then
                Dim dv As String: dv = CStr(ws.Cells(r, c).Value)
                If Len(dv) = 0 Then
                    vals = vals & "NULL"
                Else
                    vals = vals & "(SELECT [Id] FROM [" & nm(c) & "] WHERE [Name]=N'" & Esc(dv) & "')"
                End If
            Else
                vals = vals & SqlVal(ws.Cells(r, c).Value, typ(c))
            End If
            If c < lastC Then vals = vals & ", "
        Next c
        s = s & "INSERT INTO [" & ws.Name & "] (" & cols & ") VALUES (" & vals & ");" & vbCrLf
    Next r
    s = s & "GO" & vbCrLf

    s = s & "IF OBJECT_ID('[vw_" & ws.Name & "]','V') IS NOT NULL DROP VIEW [vw_" & ws.Name & "];" & vbCrLf & "GO" & vbCrLf
    s = s & "CREATE VIEW [vw_" & ws.Name & "] AS SELECT" & vbCrLf
    For c = 1 To lastC
        If isDict(c) Then
            s = s & "  d" & c & ".[Name] AS [" & nm(c) & "]"
        Else
            s = s & "  t.[" & nm(c) & "]"
        End If
        If c < lastC Then s = s & ","
        s = s & vbCrLf
    Next c
    s = s & "FROM [" & ws.Name & "] t" & vbCrLf
    For c = 1 To lastC
        If isDict(c) Then s = s & "  LEFT JOIN [" & nm(c) & "] d" & c & " ON d" & c & ".[Id]=t.[" & nm(c) & "_id]" & vbCrLf
    Next c
    s = s & ";" & vbCrLf & "GO" & vbCrLf

    BuildSheet = s
End Function

Private Function NoHeader(ws As Worksheet, lastC As Long) As Boolean
    Dim c As Long, v As Variant
    For c = 1 To lastC
        v = ws.Cells(1, c).Value
        If IsNumeric(v) Or IsDate(v) Then NoHeader = True: Exit Function
    Next c
    If lastC = 1 Then
        Dim h As String: h = CStr(ws.Cells(1, 1).Value)
        If InStr(h, ",") > 0 Or Len(h) > 25 Then NoHeader = True
    End If
End Function

Private Function HeaderName(ws As Worksheet, c As Long, lastC As Long, firstRow As Long) As String
    If firstRow = 1 Then
        HeaderName = IIf(lastC = 1, ws.Name, "Колонка" & c)
    Else
        Dim h As String: h = Trim$(CStr(ws.Cells(1, c).Value))
        HeaderName = IIf(Len(h) = 0, "Колонка" & c, h)
    End If
End Function

Private Function IsDescriptive(ByVal s As String) As Boolean
    Dim keys As Variant, k As Variant
    keys = Array("наимен", "назван", "фио", "имя", "описан", "адрес", "логин", "парол", "почт", "email", "e-mail", "телефон", "артикул", "код", "коммент", "примечан", "ссылк", "url")
    For Each k In keys
        If InStr(1, s, CStr(k), vbTextCompare) > 0 Then IsDescriptive = True: Exit Function
    Next k
End Function

Private Function IsDictionary(ws As Worksheet, c As Long, lastR As Long, firstRow As Long, ByVal nm As String) As Boolean
    If IsDescriptive(nm) Then Exit Function
    If Not gKeys Is Nothing Then If gKeys.Exists(nm) Then Exit Function
    Dim d As Object: Set d = CreateObject("Scripting.Dictionary")
    Dim r As Long, v As String, rows As Long, hasComma As Boolean, mx As Long
    rows = 0: hasComma = False: mx = 0
    For r = firstRow To lastR
        v = CStr(ws.Cells(r, c).Value)
        If Len(v) > 0 Then
            rows = rows + 1
            If InStr(v, ",") > 0 Then hasComma = True
            If Len(v) > mx Then mx = Len(v)
            If Not d.Exists(v) Then d.Add v, 1
        End If
    Next r
    IsDictionary = (Not hasComma) And (mx <= 100) And (d.Count >= 1) And (d.Count <= 50) And (d.Count <= rows * 0.6)
End Function

Private Function LastCol(ws As Worksheet) As Long
    LastCol = ws.Cells(1, ws.Columns.Count).End(xlToLeft).Column
End Function

Private Function LastRow(ws As Worksheet) As Long
    LastRow = ws.Cells(ws.Rows.Count, 1).End(xlUp).Row
End Function

Private Function ColType(ws As Worksheet, c As Long, lastR As Long, firstRow As Long) As String
    Dim r As Long, v As Variant, sv As String
    Dim hasData As Boolean, allDate As Boolean, allInt As Boolean, allNum As Boolean
    Dim maxLen As Long, nonAsc As Boolean, maxAbs As Double, maxScale As Long
    hasData = False: allDate = True: allInt = True: allNum = True
    maxLen = 0: nonAsc = False: maxAbs = 0: maxScale = 0
    For r = firstRow To lastR
        v = ws.Cells(r, c).Value
        sv = CStr(v)
        If Len(sv) > 0 Then
            hasData = True
            Select Case VarType(v)
                Case vbDate
                    allInt = False: allNum = False
                Case vbInteger, vbLong, vbSingle, vbDouble, vbCurrency, vbDecimal
                    allDate = False
                    If v <> Int(v) Then allInt = False
                    If Abs(v) > maxAbs Then maxAbs = Abs(v)
                    If InStr(1, sv, "E", vbTextCompare) = 0 Then
                        Dim pp As Long
                        pp = InStr(sv, ",")
                        If pp = 0 Then pp = InStr(sv, ".")
                        If pp > 0 Then
                            If Len(sv) - pp > maxScale Then maxScale = Len(sv) - pp
                        End If
                    End If
                Case Else
                    allInt = False: allNum = False
                    If Not IsDateStr(sv) Then allDate = False
            End Select
            If Len(sv) > maxLen Then maxLen = Len(sv)
            If Not nonAsc Then nonAsc = HasNonAscii(sv)
        End If
    Next r
    If Not hasData Then ColType = "NVARCHAR(255) NULL": Exit Function
    If allDate Then ColType = "DATE NULL": Exit Function
    If allInt Then
        If maxAbs > 2147483647# Then ColType = "VARCHAR(" & Bucket(maxLen) & ") NULL" Else ColType = "INT NULL"
        Exit Function
    End If
    If allNum Then
        Dim sc As Long: sc = maxScale
        If sc < 2 Then sc = 2
        If sc > 6 Then sc = 6
        Dim intDig As Long: intDig = Len(CStr(Int(maxAbs)))
        If intDig < 1 Then intDig = 1
        Dim prec As Long: prec = intDig + sc + 2
        If prec > 18 Then prec = 18
        If prec < sc + 1 Then prec = sc + 1
        ColType = "DECIMAL(" & prec & "," & sc & ") NULL"
        Exit Function
    End If
    Dim baseType As String
    If nonAsc Then baseType = "NVARCHAR" Else baseType = "VARCHAR"
    ColType = baseType & "(" & Bucket(maxLen) & ") NULL"
End Function

Private Function HasNonAscii(ByVal s As String) As Boolean
    Dim i As Long
    For i = 1 To Len(s)
        If AscW(Mid$(s, i, 1)) > 127 Then HasNonAscii = True: Exit Function
    Next i
End Function

Private Function Bucket(ByVal n As Long) As String
    Dim sizes As Variant, x As Variant
    sizes = Array(10, 20, 30, 50, 100, 150, 200, 255, 500, 1000, 2000, 4000)
    For Each x In sizes
        If n <= x Then Bucket = CStr(x): Exit Function
    Next x
    Bucket = "MAX"
End Function

Private Function SqlVal(v As Variant, t As String) As String
    If Len(CStr(v)) = 0 Then SqlVal = "NULL": Exit Function
    If Left$(t, 4) = "DATE" Then SqlVal = DateToSql(v): Exit Function
    If InStr(t, "INT") > 0 Or Left$(t, 7) = "DECIMAL" Then SqlVal = Replace(CStr(v), ",", "."): Exit Function
    SqlVal = "N'" & Esc(CStr(v)) & "'"
End Function

Private Function IsDateStr(ByVal s As String) As Boolean
    Dim p() As String, yy As Long
    s = Trim(s)
    If InStr(s, ".") > 0 Then
        p = Split(s, ".")
        If UBound(p) <> 2 Then Exit Function
        If Not (IsNumeric(p(0)) And IsNumeric(p(1)) And IsNumeric(p(2))) Then Exit Function
        yy = Val(p(2))
    ElseIf InStr(s, "-") > 0 Then
        p = Split(s, "-")
        If UBound(p) <> 2 Then Exit Function
        If Not (IsNumeric(p(0)) And IsNumeric(p(1)) And IsNumeric(p(2))) Then Exit Function
        yy = Val(p(0))
    Else
        Exit Function
    End If
    IsDateStr = (yy >= 1900 And yy <= 2100)
End Function

Private Function DateToSql(ByVal v As Variant) As String
    Dim s As String, d As Long, m As Long, y As Long, p() As String, dt As Date, e As Long
    If VarType(v) = vbDate Then DateToSql = "'" & Format$(v, "yyyy-mm-dd") & "'": Exit Function
    s = Trim(CStr(v))
    If Len(s) = 0 Then DateToSql = "NULL": Exit Function
    If InStr(s, ".") > 0 Then
        p = Split(s, ".")
        If UBound(p) = 2 Then d = Val(p(0)): m = Val(p(1)): y = Val(p(2))
    ElseIf InStr(s, "-") > 0 Then
        p = Split(s, "-")
        If UBound(p) = 2 Then y = Val(p(0)): m = Val(p(1)): d = Val(p(2))
    End If
    If y < 1 Or m < 1 Or d < 1 Then DateToSql = "NULL": Exit Function
    On Error Resume Next
    dt = DateSerial(y, m, d)
    e = Err.Number
    On Error GoTo 0
    If e <> 0 Then DateToSql = "NULL" Else DateToSql = "'" & Format$(dt, "yyyy-mm-dd") & "'"
End Function

Private Function Esc(ByVal s As String) As String
    Esc = Replace(s, "'", "''")
End Function

Private Sub WriteUtf8(ByVal path As String, ByVal text As String)
    Dim st As Object
    Set st = CreateObject("ADODB.Stream")
    st.Type = 2
    st.Charset = "utf-8"
    st.Open
    st.WriteText text
    st.SaveToFile path, 2
    st.Close
End Sub
