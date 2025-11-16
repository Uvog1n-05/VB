 ' frmScheduleExam.vb
 ' Purpose: Provides scheduling UI to assign exams to classes, set
 ' dates/times, and manage a simple in-memory schedule DataTable. The
 ' form populates dropdowns with dummy exam/class/room data and allows
 ' adding or rescheduling entries shown in a DataGridView.
 
Imports System.Data
Imports System.Windows.Forms

Partial Public Class frmScheduleExam
    Inherits Form

    Private schedulesTable As DataTable

    Public Sub New()
        InitializeComponent()
        AddHandler Me.Load, AddressOf frmScheduleExam_Load
        AddHandler btnAssignExam.Click, AddressOf btnAssignExam_Click
        AddHandler btnReschedule.Click, AddressOf btnReschedule_Click
    End Sub

    Private Sub frmScheduleExam_Load(sender As Object, e As EventArgs)
        LoadDummyScheduleData()
    End Sub

    Private Sub LoadDummyScheduleData()
        ' Populate exams combo from ManageExams dummy data (same titles)
        cmbSelectExam.Items.Clear()
        cmbSelectExam.Items.Add("Midterm - React Native")
        cmbSelectExam.Items.Add("Final - ITELECT1")
        cmbSelectExam.Items.Add("Quiz - Physics 2")
        cmbSelectExam.Items.Add("Midterm - VB.NET")
        cmbSelectExam.Items.Add("Final - Project Management")

        ' Exam types
        cmbExamType.Items.Clear()
        cmbExamType.Items.Add("Prelim")
        cmbExamType.Items.Add("Midterm")
        cmbExamType.Items.Add("Semi")
        cmbExamType.Items.Add("Final")
        cmbExamType.SelectedIndex = 1 ' Midterm default

        ' Update class list to IT sections
        cmbClass.Items.Clear()
        cmbClass.Items.Add("IT-1A")
        cmbClass.Items.Add("IT-2B")
        cmbClass.Items.Add("IT-3C")
        cmbClass.Items.Add("IT-4A")

        ' Rooms dropdown
        cmbRoom.Items.Clear()
        cmbRoom.Items.Add("CL03")
        cmbRoom.Items.Add("CL02")
        cmbRoom.Items.Add("CL01")
        cmbRoom.Items.Add("CL04")

        schedulesTable = New DataTable()
        schedulesTable.Columns.Add("Exam", GetType(String))
        schedulesTable.Columns.Add("Type", GetType(String))
        schedulesTable.Columns.Add("Date", GetType(Date))
        schedulesTable.Columns.Add("Time", GetType(String))
        schedulesTable.Columns.Add("Class", GetType(String))
        schedulesTable.Columns.Add("Room", GetType(String))

        schedulesTable.Rows.Add("Midterm - React Native", "Midterm", DateTime.Today.AddDays(7), "09:00 AM", "IT-1A", "CL01")
        schedulesTable.Rows.Add("Final - ITELECT1", "Final", DateTime.Today.AddDays(14), "01:00 PM", "IT-3C", "CL02")
        schedulesTable.Rows.Add("Quiz - Physics 2", "Prelim", DateTime.Today.AddDays(3), "10:00 AM", "IT-2B", "CL03")

        dgvSchedules.DataSource = schedulesTable
        dgvSchedules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub

    Private Sub btnAssignExam_Click(sender As Object, e As EventArgs)
        If cmbSelectExam.SelectedItem Is Nothing Then
            MessageBox.Show("Please select an exam.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim exam As String = cmbSelectExam.SelectedItem.ToString()
        Dim typeVal As String = If(cmbExamType.SelectedItem IsNot Nothing, cmbExamType.SelectedItem.ToString(), String.Empty)
        Dim dateVal As Date = dtpScheduleDate.Value.Date
        Dim timeVal As String = dtpScheduleTime.Value.ToShortTimeString()
        Dim classVal As String = If(cmbClass.SelectedItem IsNot Nothing, cmbClass.SelectedItem.ToString(), String.Empty)
        Dim roomVal As String = If(cmbRoom.SelectedItem IsNot Nothing, cmbRoom.SelectedItem.ToString(), String.Empty)

        schedulesTable.Rows.Add(exam, typeVal, dateVal, timeVal, classVal, roomVal)
    End Sub

    Private Sub btnReschedule_Click(sender As Object, e As EventArgs)
        ' Update selected schedule entry with new values
        If dgvSchedules.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a schedule to reschedule.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim idx As Integer = dgvSchedules.SelectedRows(0).Index
        If idx < 0 OrElse idx >= schedulesTable.Rows.Count Then Return

        Dim row As DataRow = schedulesTable.Rows(idx)
        If cmbSelectExam.SelectedItem IsNot Nothing Then row("Exam") = cmbSelectExam.SelectedItem.ToString()
        If cmbExamType.SelectedItem IsNot Nothing Then row("Type") = cmbExamType.SelectedItem.ToString()
        row("Date") = dtpScheduleDate.Value.Date
        row("Time") = dtpScheduleTime.Value.ToShortTimeString()
        row("Class") = If(cmbClass.SelectedItem IsNot Nothing, cmbClass.SelectedItem.ToString(), String.Empty)
        row("Room") = If(cmbRoom.SelectedItem IsNot Nothing, cmbRoom.SelectedItem.ToString(), String.Empty)

        ' Refresh binding
        dgvSchedules.Refresh()
    End Sub
End Class
