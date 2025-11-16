 ' frmStudentList.vb
 ' Purpose: Shows a list of students in a DataGridView backed by an
 ' in-memory DataTable. Provides simple search and clear functionality.
 ' The dummy student data is populated on load.
 
Imports System.Data
Imports System.Windows.Forms

Partial Public Class frmStudentList
    Inherits Form

    Private studentsTable As DataTable

    Public Sub New()
        InitializeComponent()
        AddHandler Me.Load, AddressOf frmStudentList_Load
        AddHandler btnSearchStudent.Click, AddressOf btnSearchStudent_Click
        AddHandler btnClearSearch.Click, AddressOf btnClearSearch_Click
    End Sub

    Private Sub frmStudentList_Load(sender As Object, e As EventArgs)
        LoadDummyStudents()
    End Sub

    Private Sub LoadDummyStudents()
        studentsTable = New DataTable()
        studentsTable.Columns.Add("ID", GetType(Integer))
        studentsTable.Columns.Add("FirstName", GetType(String))
        studentsTable.Columns.Add("LastName", GetType(String))
        studentsTable.Columns.Add("StudentNumber", GetType(String))
        studentsTable.Columns.Add("Course", GetType(String))
        studentsTable.Columns.Add("YearLevel", GetType(Integer))

        ' Updated student list per request: all Course = IT
        studentsTable.Rows.Add(1, "John", "Graciosa", "S1001", "IT", 2)
        studentsTable.Rows.Add(2, "jm", "Auxillo", "S1002", "IT", 3)
        studentsTable.Rows.Add(3, "Kenan", "Cunado", "S1003", "IT", 1)
        studentsTable.Rows.Add(4, "MJ", "Peligrino", "S1004", "IT", 4)
        studentsTable.Rows.Add(5, "Dimalibot", "Bonn", "S1005", "IT", 2)

        dgvStudents.DataSource = studentsTable
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub btnSearchStudent_Click(sender As Object, e As EventArgs)
        If studentsTable Is Nothing Then Return
        Dim filter As String = txtSearchStudent.Text.Replace("'", "''")
        If String.IsNullOrWhiteSpace(filter) Then
            studentsTable.DefaultView.RowFilter = String.Empty
        Else
            studentsTable.DefaultView.RowFilter = String.Format("FirstName LIKE '%{0}%' OR LastName LIKE '%{0}%' OR StudentNumber LIKE '%{0}%'", filter)
        End If
    End Sub

    Private Sub btnClearSearch_Click(sender As Object, e As EventArgs)
        txtSearchStudent.Text = String.Empty
        studentsTable.DefaultView.RowFilter = String.Empty
    End Sub
End Class
