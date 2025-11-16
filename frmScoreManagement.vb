 ' frmScoreManagement.vb
 ' Purpose: UI for loading and viewing student scores for exams. Uses a
 ' DataTable (`scoresTable`) with dummy records and supports filtering
 ' by exam and class. Binds data to `dgvScores`.
 
Imports System.Data
Imports System.Windows.Forms

Partial Public Class frmScoreManagement
    Inherits Form

    Private scoresTable As DataTable

    Public Sub New()
        InitializeComponent()
        AddHandler Me.Load, AddressOf frmScoreManagement_Load
        AddHandler btnLoadScores.Click, AddressOf btnLoadScores_Click
    End Sub

    Private Sub frmScoreManagement_Load(sender As Object, e As EventArgs)
        LoadDummyScoreData()
    End Sub

    Private Sub LoadDummyScoreData()
        ' populate exams and classes (updated to match ManageExams)
        cmbFilterExam.Items.Clear()
        cmbFilterExam.Items.Add("Midterm - React Native")
        cmbFilterExam.Items.Add("Final - ITELECT1")
        cmbFilterExam.Items.Add("Quiz - Physics 2")
        cmbFilterExam.Items.Add("Midterm - VB.NET")
        cmbFilterExam.Items.Add("Final - Project Management")

        cmbFilterClass.Items.Clear()
        cmbFilterClass.Items.Add("IT-1A")
        cmbFilterClass.Items.Add("IT-2B")
        cmbFilterClass.Items.Add("IT-3C")
        cmbFilterClass.Items.Add("IT-4A")

        scoresTable = New DataTable()
        scoresTable.Columns.Add("StudentNumber", GetType(String))
        scoresTable.Columns.Add("StudentName", GetType(String))
        scoresTable.Columns.Add("Score", GetType(Integer))
        scoresTable.Columns.Add("Exam", GetType(String))
        scoresTable.Columns.Add("Class", GetType(String))
        scoresTable.Columns.Add("Type", GetType(String))

        scoresTable.Rows.Clear()
        scoresTable.Rows.Add("S1001", "John Graciosa", 85, "Midterm - React Native", "IT-1A", "Midterm")
        scoresTable.Rows.Add("S1002", "jm Auxillo", 92, "Final - ITELECT1", "IT-2B", "Final")
        scoresTable.Rows.Add("S1003", "Kenan Cunado", 76, "Quiz - Physics 2", "IT-3C", "Prelim")
        scoresTable.Rows.Add("S1004", "MJ Peligrino", 68, "Midterm - VB.NET", "IT-4A", "Midterm")
        scoresTable.Rows.Add("S1005", "Dimalibot Bonn", 74, "Final - Project Management", "IT-1A", "Final")

        dgvScores.DataSource = scoresTable
        dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvScores.ScrollBars = ScrollBars.Both
        dgvScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Sub btnLoadScores_Click(sender As Object, e As EventArgs)
        ' If no exam selected, show all. Otherwise filter by selected exam and optional class.
        If scoresTable Is Nothing Then Return

        Dim exam As String = If(cmbFilterExam.SelectedItem IsNot Nothing, cmbFilterExam.SelectedItem.ToString(), String.Empty)
        Dim classFilter As String = If(cmbFilterClass.SelectedItem IsNot Nothing, cmbFilterClass.SelectedItem.ToString(), String.Empty)

        Dim dv As DataView = New DataView(scoresTable)
        Dim filterParts As New System.Collections.Generic.List(Of String)()
        If Not String.IsNullOrEmpty(exam) Then
            filterParts.Add(String.Format("Exam = '{0}'", exam.Replace("'", "''")))
        End If
        If Not String.IsNullOrEmpty(classFilter) Then
            filterParts.Add(String.Format("Class = '{0}'", classFilter.Replace("'", "''")))
        End If
        Dim filter As String = String.Join(" AND ", filterParts)
        dv.RowFilter = filter

        dgvScores.DataSource = dv
    End Sub
End Class
