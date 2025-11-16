 ' frmManageExams.Designer.vb
 ' Purpose: Designer-generated layout for the Manage Exams form. Declares
 ' data grid view, search textbox and buttons used to display and
 ' manipulate exam entries. Managed by Windows Forms designer.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmManageExams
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
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.splitMain = New System.Windows.Forms.SplitContainer()
        Me.pnlToolbar = New System.Windows.Forms.Panel()
        Me.btnAddExam = New System.Windows.Forms.Button()
        Me.btnEditExam = New System.Windows.Forms.Button()
        Me.btnDeleteExam = New System.Windows.Forms.Button()
        Me.txtExamSearch = New System.Windows.Forms.TextBox()
        Me.btnRefreshExams = New System.Windows.Forms.Button()
        Me.btnToggleDetails = New System.Windows.Forms.Button()
        Me.dgvExams = New System.Windows.Forms.DataGridView()
        Me.grpExamDetails = New System.Windows.Forms.GroupBox()
        Me.txtExamTitle = New System.Windows.Forms.TextBox()
        Me.txtSubject = New System.Windows.Forms.TextBox()
        Me.numTimeLimit = New System.Windows.Forms.NumericUpDown()
        Me.btnSaveExam = New System.Windows.Forms.Button()
        Me.btnCancelExam = New System.Windows.Forms.Button()
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.splitMain.Panel1.SuspendLayout()
        Me.splitMain.Panel2.SuspendLayout()
        Me.splitMain.SuspendLayout()
        CType(Me.dgvExams, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.numTimeLimit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmManageExams
        '
        Me.ClientSize = New System.Drawing.Size(900, 640)
        Me.Name = "frmManageExams"
        Me.Text = "Manage Exams"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F7FA")
        '
        'lblFormTitle
        '
        Me.lblFormTitle = New System.Windows.Forms.Label()
        Me.lblFormTitle.Name = "lblFormTitle"
        Me.lblFormTitle.Text = "Manage Exams"
        Me.lblFormTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.lblFormTitle.Location = New System.Drawing.Point(16, 12)
        Me.lblFormTitle.Size = New System.Drawing.Size(300, 28)
        '
        'splitMain
        '
        Me.splitMain = New System.Windows.Forms.SplitContainer()
        Me.splitMain.Name = "splitMain"
        Me.splitMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.splitMain.Location = New System.Drawing.Point(0, 48)
        Me.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal
        Me.splitMain.SplitterDistance = 420
        Me.splitMain.IsSplitterFixed = False
        Me.splitMain.Panel2Collapsed = True
        '
        'pnlToolbar (inside splitMain.Panel1)
        '
        Me.pnlToolbar = New System.Windows.Forms.Panel()
        Me.pnlToolbar.Name = "pnlToolbar"
        Me.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlToolbar.Height = 48
        Me.pnlToolbar.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlToolbar.BackColor = System.Drawing.Color.Transparent
        '
        'btnAddExam
        '
        Me.btnAddExam = New System.Windows.Forms.Button()
        Me.btnAddExam.Name = "btnAddExam"
        Me.btnAddExam.Text = "Add Exam"
        Me.btnAddExam.Size = New System.Drawing.Size(100, 32)
        Me.btnAddExam.BackColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.btnAddExam.ForeColor = System.Drawing.Color.White
        Me.btnAddExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddExam.FlatAppearance.BorderSize = 0
        Me.btnAddExam.Location = New System.Drawing.Point(8, 8)
        '
        'btnEditExam
        '
        Me.btnEditExam = New System.Windows.Forms.Button()
        Me.btnEditExam.Name = "btnEditExam"
        Me.btnEditExam.Text = "Edit"
        Me.btnEditExam.Size = New System.Drawing.Size(80, 32)
        Me.btnEditExam.Location = New System.Drawing.Point(116, 8)
        Me.btnEditExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        '
        'btnDeleteExam
        '
        Me.btnDeleteExam = New System.Windows.Forms.Button()
        Me.btnDeleteExam.Name = "btnDeleteExam"
        Me.btnDeleteExam.Text = "Delete"
        Me.btnDeleteExam.Size = New System.Drawing.Size(80, 32)
        Me.btnDeleteExam.Location = New System.Drawing.Point(204, 8)
        Me.btnDeleteExam.BackColor = System.Drawing.ColorTranslator.FromHtml("#D9534F")
        Me.btnDeleteExam.ForeColor = System.Drawing.Color.White
        Me.btnDeleteExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        '
        'txtExamSearch
        '
        Me.txtExamSearch = New System.Windows.Forms.TextBox()
        Me.txtExamSearch.Name = "txtExamSearch"
        Me.txtExamSearch.Size = New System.Drawing.Size(260, 26)
        Me.txtExamSearch.Location = New System.Drawing.Point(300, 11)
        '
        'btnRefreshExams
        '
        Me.btnRefreshExams = New System.Windows.Forms.Button()
        Me.btnRefreshExams.Name = "btnRefreshExams"
        Me.btnRefreshExams.Text = "Refresh"
        Me.btnRefreshExams.Size = New System.Drawing.Size(80, 32)
        Me.btnRefreshExams.Location = New System.Drawing.Point(572, 8)
        Me.btnRefreshExams.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        '
        'btnToggleDetails
        '
        Me.btnToggleDetails = New System.Windows.Forms.Button()
        Me.btnToggleDetails.Name = "btnToggleDetails"
        Me.btnToggleDetails.Text = "Show Details"
        Me.btnToggleDetails.Size = New System.Drawing.Size(100, 32)
        Me.btnToggleDetails.Location = New System.Drawing.Point(660, 8)
        Me.btnToggleDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        '
        'dgvExams (inside splitMain.Panel1)
        '
        Me.dgvExams = New System.Windows.Forms.DataGridView()
        Me.dgvExams.Name = "dgvExams"
        Me.dgvExams.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvExams.RowHeadersVisible = False
        Me.dgvExams.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvExams.AllowUserToAddRows = False
        Me.dgvExams.AllowUserToDeleteRows = False
        Me.dgvExams.AllowUserToOrderColumns = False
        Me.dgvExams.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvExams.RowTemplate.Height = 26
        Me.dgvExams.ScrollBars = System.Windows.Forms.ScrollBars.Both

        '
        'grpExamDetails (inside splitMain.Panel2)
        '
        Me.grpExamDetails = New System.Windows.Forms.GroupBox()
        Me.grpExamDetails.Name = "grpExamDetails"
        Me.grpExamDetails.Text = "Exam Details"
        Me.grpExamDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpExamDetails.BackColor = System.Drawing.Color.White

        '
        'txtExamTitle
        '
        Me.txtExamTitle = New System.Windows.Forms.TextBox()
        Me.txtExamTitle.Name = "txtExamTitle"
        Me.txtExamTitle.Location = New System.Drawing.Point(16, 24)
        Me.txtExamTitle.Size = New System.Drawing.Size(360, 24)

        '
        'txtSubject
        '
        Me.txtSubject = New System.Windows.Forms.TextBox()
        Me.txtSubject.Name = "txtSubject"
        Me.txtSubject.Location = New System.Drawing.Point(392, 24)
        Me.txtSubject.Size = New System.Drawing.Size(200, 24)

        '
        'numTimeLimit
        '
        Me.numTimeLimit = New System.Windows.Forms.NumericUpDown()
        Me.numTimeLimit.Name = "numTimeLimit"
        Me.numTimeLimit.Location = New System.Drawing.Point(608, 24)
        Me.numTimeLimit.Size = New System.Drawing.Size(80, 24)
        Me.numTimeLimit.Minimum = 0
        Me.numTimeLimit.Maximum = 300

        '
        'btnSaveExam
        '
        Me.btnSaveExam = New System.Windows.Forms.Button()
        Me.btnSaveExam.Name = "btnSaveExam"
        Me.btnSaveExam.Text = "Save"
        Me.btnSaveExam.Size = New System.Drawing.Size(90, 36)
        Me.btnSaveExam.BackColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.btnSaveExam.ForeColor = System.Drawing.Color.White
        Me.btnSaveExam.Location = New System.Drawing.Point(704, 16)

        '
        'btnCancelExam
        '
        Me.btnCancelExam = New System.Windows.Forms.Button()
        Me.btnCancelExam.Name = "btnCancelExam"
        Me.btnCancelExam.Text = "Cancel"
        Me.btnCancelExam.Size = New System.Drawing.Size(90, 36)
        Me.btnCancelExam.Location = New System.Drawing.Point(704, 56)

        '
        'Assemble controls
        '
        ' place toolbar buttons into pnlToolbar
        Me.pnlToolbar.Controls.Add(Me.btnAddExam)
        Me.pnlToolbar.Controls.Add(Me.btnEditExam)
        Me.pnlToolbar.Controls.Add(Me.btnDeleteExam)
        Me.pnlToolbar.Controls.Add(Me.txtExamSearch)
        Me.pnlToolbar.Controls.Add(Me.btnRefreshExams)
        Me.pnlToolbar.Controls.Add(Me.btnToggleDetails)

        ' panel1: toolbar + grid
        Me.splitMain.Panel1.Controls.Add(Me.dgvExams)
        Me.splitMain.Panel1.Controls.Add(Me.pnlToolbar)

        ' panel2: details
        Me.grpExamDetails.Controls.Add(Me.txtExamTitle)
        Me.grpExamDetails.Controls.Add(Me.txtSubject)
        Me.grpExamDetails.Controls.Add(Me.numTimeLimit)
        Me.grpExamDetails.Controls.Add(Me.btnSaveExam)
        Me.grpExamDetails.Controls.Add(Me.btnCancelExam)
        Me.splitMain.Panel2.Controls.Add(Me.grpExamDetails)

        ' Add top label and split container to form
        Me.Controls.Add(Me.splitMain)
        Me.Controls.Add(Me.lblFormTitle)

        Me.splitMain.Panel1.ResumeLayout(False)
        Me.splitMain.Panel1.PerformLayout()
        Me.splitMain.Panel2.ResumeLayout(False)
        CType(Me.splitMain, System.ComponentModel.ISupportInitialize).EndInit()
        Me.splitMain.ResumeLayout(False)
        CType(Me.dgvExams, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.numTimeLimit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Private WithEvents lblFormTitle As System.Windows.Forms.Label
    Private WithEvents splitMain As System.Windows.Forms.SplitContainer
    Private WithEvents pnlToolbar As System.Windows.Forms.Panel
    Private WithEvents btnAddExam As System.Windows.Forms.Button
    Private WithEvents btnEditExam As System.Windows.Forms.Button
    Private WithEvents btnDeleteExam As System.Windows.Forms.Button
    Private WithEvents txtExamSearch As System.Windows.Forms.TextBox
    Private WithEvents btnRefreshExams As System.Windows.Forms.Button
    Private WithEvents btnToggleDetails As System.Windows.Forms.Button
    Private WithEvents dgvExams As System.Windows.Forms.DataGridView
    Private WithEvents grpExamDetails As System.Windows.Forms.GroupBox
    Private WithEvents txtExamTitle As System.Windows.Forms.TextBox
    Private WithEvents txtSubject As System.Windows.Forms.TextBox
    Private WithEvents numTimeLimit As System.Windows.Forms.NumericUpDown
    Private WithEvents btnSaveExam As System.Windows.Forms.Button
    Private WithEvents btnCancelExam As System.Windows.Forms.Button
End Class
