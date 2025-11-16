 ' frmManageExams.vb
 ' Purpose: Manages the exam master list. Creates a dummy in-memory
 ' DataTable of exams, exposes simple search and refresh behavior, and
 ' binds the data to a DataGridView (`dgvExams`). This form is used by
 ' the dashboard navigation.
 
Imports System.Data
Imports System.Windows.Forms

Partial Public Class frmManageExams
    Inherits Form

    Private examsTable As DataTable

    Public Sub New()
        InitializeComponent()
        AddHandler Me.Load, AddressOf frmManageExams_Load
        AddHandler btnRefreshExams.Click, AddressOf btnRefreshExams_Click
        AddHandler txtExamSearch.TextChanged, AddressOf txtExamSearch_TextChanged
    End Sub

    Private Sub frmManageExams_Load(sender As Object, e As EventArgs)
        LoadDummyExams()
    End Sub

    Private Sub LoadDummyExams()
        examsTable = New DataTable()
        examsTable.Columns.Add("ID", GetType(Integer))
        examsTable.Columns.Add("Title", GetType(String))
        examsTable.Columns.Add("Subject", GetType(String))
        examsTable.Columns.Add("TimeLimit", GetType(Integer))
        examsTable.Columns.Add("DateCreated", GetType(Date))

        ' Updated dummy exams and subjects per request
        examsTable.Rows.Clear()
        examsTable.Rows.Add(1, "Midterm - React Native", "React-native", 60, DateTime.Today.AddDays(-30))
        examsTable.Rows.Add(2, "Final - ITELECT1", "ITELECT1", 120, DateTime.Today.AddDays(-10))
        examsTable.Rows.Add(3, "Quiz - Physics 2", "Physics 2", 20, DateTime.Today.AddDays(-5))
        examsTable.Rows.Add(4, "Midterm - VB.NET", "VB.net", 90, DateTime.Today.AddDays(-20))
        examsTable.Rows.Add(5, "Final - Project Management", "Project Management", 150, DateTime.Today.AddDays(-2))

        dgvExams.DataSource = examsTable
        dgvExams.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub btnRefreshExams_Click(sender As Object, e As EventArgs)
        ' For dummy data just reload the table
        LoadDummyExams()
    End Sub

    Private Sub txtExamSearch_TextChanged(sender As Object, e As EventArgs)
        If examsTable Is Nothing Then Return
        Dim filter As String = txtExamSearch.Text.Replace("'", "''")
        If String.IsNullOrWhiteSpace(filter) Then
            examsTable.DefaultView.RowFilter = String.Empty
        Else
            examsTable.DefaultView.RowFilter = String.Format("Title LIKE '%{0}%' OR Subject LIKE '%{0}%'", filter)
        End If
    End Sub

End Class
