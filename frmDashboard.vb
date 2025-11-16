' frmDashboard.vb
' Purpose: Main application dashboard. Hosts navigation buttons and a
' content panel where other forms or controls are shown. Handles
' navigation events to load `frmManageExams`, `frmScheduleExam`,
' `frmStudentList`, and `frmScoreManagement`. Maintains a reference
' to the login form (`ParentLogin`) so the login can be shown on logout.
'
Imports System
Imports System.Windows.Forms

Partial Public Class frmDashboard
    Inherits Form

    ' Reference back to login form so we can show it on logout
    Public Property ParentLogin As frmLogin

    Public Sub New()
        InitializeComponent()
        ' Wire navigation buttons
        AddHandler btnManageExams.Click, AddressOf btnManageExams_Click
        AddHandler btnScheduleExams.Click, AddressOf btnScheduleExams_Click
        AddHandler btnStudentList.Click, AddressOf btnStudentList_Click
        AddHandler btnStudentScores.Click, AddressOf btnStudentScores_Click
        AddHandler btnLogout.Click, AddressOf btnLogout_Click
        AddHandler btnLogoutNav.Click, AddressOf btnLogout_Click
    End Sub

    Private Sub ShowContent(ctrl As Control)
        ' Host forms or user controls inside pnlContent without animation.
        pnlContent.Controls.Clear()

        If TypeOf ctrl Is Form Then
            Dim f As Form = CType(ctrl, Form)
            f.TopLevel = False
            f.FormBorderStyle = FormBorderStyle.None
            f.Dock = DockStyle.Fill
            pnlContent.Controls.Add(f)
            f.Show()
        Else
            ctrl.Dock = DockStyle.Fill
            pnlContent.Controls.Add(ctrl)
            ctrl.Visible = True
        End If
    End Sub

    Private Sub btnManageExams_Click(sender As Object, e As EventArgs)
        Dim f As New frmManageExams()
        ShowContent(f)
    End Sub

    Private Sub btnScheduleExams_Click(sender As Object, e As EventArgs)
        Dim f As New frmScheduleExam()
        ShowContent(f)
    End Sub

    Private Sub btnStudentList_Click(sender As Object, e As EventArgs)
        Dim f As New frmStudentList()
        ShowContent(f)
    End Sub

    Private Sub btnStudentScores_Click(sender As Object, e As EventArgs)
        Dim f As New frmScoreManagement()
        ShowContent(f)
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs)
        ' Close dashboard and show login again
        If ParentLogin IsNot Nothing Then
            ParentLogin.Show()
        End If
        Me.Close()
    End Sub
End Class
