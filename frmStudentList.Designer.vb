<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStudentList
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblTitleStudents = New System.Windows.Forms.Label()
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.txtSearchStudent = New System.Windows.Forms.TextBox()
        Me.btnSearchStudent = New System.Windows.Forms.Button()
        Me.btnClearSearch = New System.Windows.Forms.Button()
        Me.btnAddStudent = New System.Windows.Forms.Button()
        Me.dgvStudents = New System.Windows.Forms.DataGridView()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmStudentList
        '
        Me.ClientSize = New System.Drawing.Size(900, 640)
        Me.Name = "frmStudentList"
        Me.Text = "Student List"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F7FA")
        '
        'lblTitleStudents
        '
        Me.lblTitleStudents = New System.Windows.Forms.Label()
        Me.lblTitleStudents.Name = "lblTitleStudents"
        Me.lblTitleStudents.Text = "Student List"
        Me.lblTitleStudents.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitleStudents.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.lblTitleStudents.Location = New System.Drawing.Point(16, 16)
        Me.lblTitleStudents.Size = New System.Drawing.Size(300, 28)
        '
        'pnlTop
        '
        Me.pnlTop = New System.Windows.Forms.Panel()
        Me.pnlTop.Name = "pnlTop"
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Height = 56
        Me.pnlTop.Padding = New System.Windows.Forms.Padding(8)
        Me.pnlTop.BackColor = System.Drawing.Color.Transparent
        '
        'txtSearchStudent
        '
        Me.txtSearchStudent = New System.Windows.Forms.TextBox()
        Me.txtSearchStudent.Name = "txtSearchStudent"
        Me.txtSearchStudent.Size = New System.Drawing.Size(420, 32)
        Me.txtSearchStudent.Location = New System.Drawing.Point(8, 12)
        '
        'btnSearchStudent
        '
        Me.btnSearchStudent = New System.Windows.Forms.Button()
        Me.btnSearchStudent.Name = "btnSearchStudent"
        Me.btnSearchStudent.Text = "Search"
        Me.btnSearchStudent.Location = New System.Drawing.Point(440, 10)
        Me.btnSearchStudent.Size = New System.Drawing.Size(90, 32)
        '
        'btnClearSearch
        '
        Me.btnClearSearch = New System.Windows.Forms.Button()
        Me.btnClearSearch.Name = "btnClearSearch"
        Me.btnClearSearch.Text = "Clear"
        Me.btnClearSearch.Location = New System.Drawing.Point(540, 10)
        Me.btnClearSearch.Size = New System.Drawing.Size(90, 32)
        '
        'btnAddStudent
        '
        Me.btnAddStudent = New System.Windows.Forms.Button()
        Me.btnAddStudent.Name = "btnAddStudent"
        Me.btnAddStudent.Text = "Add Student"
        Me.btnAddStudent.Location = New System.Drawing.Point(640, 10)
        Me.btnAddStudent.Size = New System.Drawing.Size(110, 32)
        Me.btnAddStudent.BackColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.btnAddStudent.ForeColor = System.Drawing.Color.White
        '
        'dgvStudents
        '
        Me.dgvStudents = New System.Windows.Forms.DataGridView()
        Me.dgvStudents.Name = "dgvStudents"
        Me.dgvStudents.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvStudents.RowHeadersVisible = False
        Me.dgvStudents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStudents.AllowUserToAddRows = False
        Me.dgvStudents.AllowUserToDeleteRows = False
        Me.dgvStudents.RowTemplate.Height = 26
        Me.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStudents.ScrollBars = System.Windows.Forms.ScrollBars.Both
        '
        'Assemble controls
        '
        Me.pnlTop.Controls.Add(Me.txtSearchStudent)
        Me.pnlTop.Controls.Add(Me.btnSearchStudent)
        Me.pnlTop.Controls.Add(Me.btnClearSearch)
        Me.pnlTop.Controls.Add(Me.btnAddStudent)

        Me.Controls.Add(Me.dgvStudents)
        Me.Controls.Add(Me.pnlTop)
        Me.Controls.Add(Me.lblTitleStudents)

        Me.ResumeLayout(False)
    End Sub

    Private WithEvents lblTitleStudents As System.Windows.Forms.Label
    Private WithEvents pnlTop As System.Windows.Forms.Panel
    Private WithEvents txtSearchStudent As System.Windows.Forms.TextBox
    Private WithEvents btnSearchStudent As System.Windows.Forms.Button
    Private WithEvents btnClearSearch As System.Windows.Forms.Button
    Private WithEvents btnAddStudent As System.Windows.Forms.Button
    Private WithEvents dgvStudents As System.Windows.Forms.DataGridView
End Class
