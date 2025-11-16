 ' frmDashboard.Designer.vb
 ' Purpose: Designer-generated code for the dashboard UI. Declares
 ' panels, navigation buttons and the content panel used by
 ' `frmDashboard`. Contains `InitializeComponent` and dispose logic.
 ' This file is managed by the Windows Forms designer; avoid manual edits.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblHeaderTitle = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.pnlNav = New System.Windows.Forms.Panel()
        Me.btnManageExams = New System.Windows.Forms.Button()
        Me.btnScheduleExams = New System.Windows.Forms.Button()
        Me.btnStudentScores = New System.Windows.Forms.Button()
        Me.btnStudentList = New System.Windows.Forms.Button()
        Me.btnLogoutNav = New System.Windows.Forms.Button()
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.SuspendLayout()
        '
        'frmDashboard
        '
        Me.ClientSize = New System.Drawing.Size(1100, 720)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.BackColor = System.Drawing.ColorTranslator.FromHtml("#F3F4F6")
        Me.Name = "frmDashboard"
        Me.Text = "Dashboard"
        '
        'pnlHeader
        '
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Size = New System.Drawing.Size(1100, 72)
        Me.pnlHeader.BackColor = System.Drawing.ColorTranslator.FromHtml("#0E6EB8")
        '
        'lblHeaderTitle
        '
        Me.lblHeaderTitle = New System.Windows.Forms.Label()
        Me.lblHeaderTitle.Name = "lblHeaderTitle"
        Me.lblHeaderTitle.Text = "Exam Scheduling & Score Management"
        Me.lblHeaderTitle.Font = New System.Drawing.Font("Segoe UI Semibold", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblHeaderTitle.ForeColor = System.Drawing.Color.White
        Me.lblHeaderTitle.Location = New System.Drawing.Point(24, 18)
        Me.lblHeaderTitle.Size = New System.Drawing.Size(720, 36)
        '
        'btnLogout
        '
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.Location = New System.Drawing.Point(980, 20)
        Me.btnLogout.Size = New System.Drawing.Size(84, 32)
        Me.btnLogout.BackColor = System.Drawing.ColorTranslator.FromHtml("#F3F4F6")
        Me.btnLogout.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0E6EB8")
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.FlatAppearance.BorderSize = 0
        '
        'pnlNav
        '
        Me.pnlNav = New System.Windows.Forms.Panel()
        Me.pnlNav.Name = "pnlNav"
        Me.pnlNav.Location = New System.Drawing.Point(24, 96)
        Me.pnlNav.Size = New System.Drawing.Size(240, 600)
        Me.pnlNav.BackColor = System.Drawing.Color.White
        Me.pnlNav.BorderStyle = System.Windows.Forms.BorderStyle.None
        '
        'btnManageExams
        '
        Me.btnManageExams = New System.Windows.Forms.Button()
        Me.btnManageExams.Name = "btnManageExams"
        Me.btnManageExams.Text = "Manage Exams"
        Me.btnManageExams.Location = New System.Drawing.Point(16, 16)
        Me.btnManageExams.Size = New System.Drawing.Size(208, 44)
        Me.btnManageExams.BackColor = System.Drawing.ColorTranslator.FromHtml("#0E6EB8")
        Me.btnManageExams.ForeColor = System.Drawing.Color.White
        Me.btnManageExams.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnManageExams.FlatAppearance.BorderSize = 0
        Me.btnManageExams.Font = New System.Drawing.Font("Segoe UI Semibold", 10.0!, System.Drawing.FontStyle.Bold)
        '
        'btnScheduleExams
        '
        Me.btnScheduleExams = New System.Windows.Forms.Button()
        Me.btnScheduleExams.Name = "btnScheduleExams"
        Me.btnScheduleExams.Text = "Schedule Exams"
        Me.btnScheduleExams.Location = New System.Drawing.Point(16, 72)
        Me.btnScheduleExams.Size = New System.Drawing.Size(208, 44)
        Me.btnScheduleExams.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnScheduleExams.ForeColor = System.Drawing.ColorTranslator.FromHtml("#111827")
        Me.btnScheduleExams.BackColor = System.Drawing.Color.White
        Me.btnScheduleExams.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        '
        'btnStudentScores
        '
        Me.btnStudentScores = New System.Windows.Forms.Button()
        Me.btnStudentScores.Name = "btnStudentScores"
        Me.btnStudentScores.Text = "Student Scores"
        Me.btnStudentScores.Location = New System.Drawing.Point(16, 128)
        Me.btnStudentScores.Size = New System.Drawing.Size(208, 44)
        Me.btnStudentScores.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStudentScores.ForeColor = System.Drawing.ColorTranslator.FromHtml("#111827")
        Me.btnStudentScores.BackColor = System.Drawing.Color.White
        Me.btnStudentScores.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        '
        'btnStudentList
        '
        Me.btnStudentList = New System.Windows.Forms.Button()
        Me.btnStudentList.Name = "btnStudentList"
        Me.btnStudentList.Text = "Student List"
        Me.btnStudentList.Location = New System.Drawing.Point(16, 184)
        Me.btnStudentList.Size = New System.Drawing.Size(208, 44)
        Me.btnStudentList.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStudentList.ForeColor = System.Drawing.ColorTranslator.FromHtml("#111827")
        Me.btnStudentList.BackColor = System.Drawing.Color.White
        Me.btnStudentList.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        '
        'btnLogoutNav
        '
        Me.btnLogoutNav = New System.Windows.Forms.Button()
        Me.btnLogoutNav.Name = "btnLogoutNav"
        Me.btnLogoutNav.Text = "Logout"
        Me.btnLogoutNav.Location = New System.Drawing.Point(16, 240)
        Me.btnLogoutNav.Size = New System.Drawing.Size(208, 44)
        Me.btnLogoutNav.BackColor = System.Drawing.ColorTranslator.FromHtml("#EF4444")
        Me.btnLogoutNav.ForeColor = System.Drawing.Color.White
        Me.btnLogoutNav.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogoutNav.FlatAppearance.BorderSize = 0
        Me.btnLogoutNav.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        '
        'pnlContent
        '
        Me.pnlContent = New System.Windows.Forms.Panel()
        Me.pnlContent.Name = "pnlContent"
        Me.pnlContent.Location = New System.Drawing.Point(280, 96)
        Me.pnlContent.Size = New System.Drawing.Size(792, 600)
        Me.pnlContent.BackColor = System.Drawing.Color.White
        Me.pnlContent.BorderStyle = System.Windows.Forms.BorderStyle.None
        '
        'Add controls
        '
        Me.pnlHeader.Controls.Add(Me.lblHeaderTitle)
        Me.pnlHeader.Controls.Add(Me.btnLogout)
        Me.pnlNav.Controls.Add(Me.btnManageExams)
        Me.pnlNav.Controls.Add(Me.btnScheduleExams)
        Me.pnlNav.Controls.Add(Me.btnStudentScores)
        Me.pnlNav.Controls.Add(Me.btnStudentList)
        Me.pnlNav.Controls.Add(Me.btnLogoutNav)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlNav)
        Me.Controls.Add(Me.pnlContent)
        Me.ResumeLayout(False)
    End Sub

    Private WithEvents pnlHeader As System.Windows.Forms.Panel
    Private WithEvents lblHeaderTitle As System.Windows.Forms.Label
    Private WithEvents btnLogout As System.Windows.Forms.Button
    Private WithEvents pnlNav As System.Windows.Forms.Panel
    Private WithEvents btnManageExams As System.Windows.Forms.Button
    Private WithEvents btnScheduleExams As System.Windows.Forms.Button
    Private WithEvents btnStudentScores As System.Windows.Forms.Button
    Private WithEvents btnStudentList As System.Windows.Forms.Button
    Private WithEvents btnLogoutNav As System.Windows.Forms.Button
    Private WithEvents pnlContent As System.Windows.Forms.Panel
End Class
