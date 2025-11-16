 ' frmScoreManagement.Designer.vb
 ' Purpose: Designer-generated UI for score management. Declares
 ' controls used to filter, view and interact with exam scores.
 ' Managed by the Windows Forms designer.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmScoreManagement
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.Container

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
        Me.lblTitleScores = New System.Windows.Forms.Label()
        Me.cmbFilterExam = New System.Windows.Forms.ComboBox()
        Me.cmbFilterClass = New System.Windows.Forms.ComboBox()
        Me.btnLoadScores = New System.Windows.Forms.Button()
        Me.btnExportScores = New System.Windows.Forms.Button()
        Me.dgvScores = New System.Windows.Forms.DataGridView()
        Me.btnSaveScores = New System.Windows.Forms.Button()
        Me.btnCancelScores = New System.Windows.Forms.Button()
        CType(Me.dgvScores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmScoreManagement
        '
        Me.ClientSize = New System.Drawing.Size(980, 680)
        Me.Name = "frmScoreManagement"
        Me.Text = "Student Scores"
        Me.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F7FA")
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        '
        'lblTitleScores
        '
        Me.lblTitleScores = New System.Windows.Forms.Label()
        Me.lblTitleScores.Name = "lblTitleScores"
        Me.lblTitleScores.Text = "Student Scores"
        Me.lblTitleScores.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitleScores.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.lblTitleScores.Location = New System.Drawing.Point(16, 16)
        Me.lblTitleScores.Size = New System.Drawing.Size(300, 28)
        '
        'cmbFilterExam
        '
        Me.cmbFilterExam = New System.Windows.Forms.ComboBox()
        Me.cmbFilterExam.Name = "cmbFilterExam"
        Me.cmbFilterExam.Location = New System.Drawing.Point(16, 56)
        Me.cmbFilterExam.Size = New System.Drawing.Size(300, 32)
        Me.cmbFilterExam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        '
        'cmbFilterClass
        '
        Me.cmbFilterClass = New System.Windows.Forms.ComboBox()
        Me.cmbFilterClass.Name = "cmbFilterClass"
        Me.cmbFilterClass.Location = New System.Drawing.Point(336, 56)
        Me.cmbFilterClass.Size = New System.Drawing.Size(180, 32)
        Me.cmbFilterClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        '
        'btnLoadScores
        '
        Me.btnLoadScores = New System.Windows.Forms.Button()
        Me.btnLoadScores.Name = "btnLoadScores"
        Me.btnLoadScores.Text = "Load"
        Me.btnLoadScores.Location = New System.Drawing.Point(536, 56)
        Me.btnLoadScores.Size = New System.Drawing.Size(90, 32)
        '
        'btnExportScores
        '
        Me.btnExportScores = New System.Windows.Forms.Button()
        Me.btnExportScores.Name = "btnExportScores"
        Me.btnExportScores.Text = "Export CSV"
        Me.btnExportScores.Location = New System.Drawing.Point(636, 56)
        Me.btnExportScores.Size = New System.Drawing.Size(110, 32)
        '
        'dgvScores
        '
        Me.dgvScores = New System.Windows.Forms.DataGridView()
        Me.dgvScores.Name = "dgvScores"
        Me.dgvScores.Location = New System.Drawing.Point(16, 104)
        Me.dgvScores.Size = New System.Drawing.Size(948, 480)
        Me.dgvScores.AllowUserToAddRows = False
        Me.dgvScores.AllowUserToDeleteRows = False
        Me.dgvScores.RowHeadersVisible = False
        Me.dgvScores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvScores.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvScores.ScrollBars = System.Windows.Forms.ScrollBars.Both
        '
        'btnSaveScores
        '
        Me.btnSaveScores = New System.Windows.Forms.Button()
        Me.btnSaveScores.Name = "btnSaveScores"
        Me.btnSaveScores.Text = "Save Scores"
        Me.btnSaveScores.Location = New System.Drawing.Point(784, 600)
        Me.btnSaveScores.Size = New System.Drawing.Size(180, 40)
        Me.btnSaveScores.BackColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.btnSaveScores.ForeColor = System.Drawing.Color.White
        '
        'btnCancelScores
        '
        Me.btnCancelScores = New System.Windows.Forms.Button()
        Me.btnCancelScores.Name = "btnCancelScores"
        Me.btnCancelScores.Text = "Cancel"
        Me.btnCancelScores.Location = New System.Drawing.Point(584, 600)
        Me.btnCancelScores.Size = New System.Drawing.Size(180, 40)
        '
        'Add controls
        '
        Me.Controls.Add(Me.lblTitleScores)
        Me.Controls.Add(Me.cmbFilterExam)
        Me.Controls.Add(Me.cmbFilterClass)
        Me.Controls.Add(Me.btnLoadScores)
        Me.Controls.Add(Me.btnExportScores)
        Me.Controls.Add(Me.dgvScores)
        Me.Controls.Add(Me.btnSaveScores)
        Me.Controls.Add(Me.btnCancelScores)
        Me.ResumeLayout(False)
    End Sub

    Private WithEvents lblTitleScores As System.Windows.Forms.Label
    Private WithEvents cmbFilterExam As System.Windows.Forms.ComboBox
    Private WithEvents cmbFilterClass As System.Windows.Forms.ComboBox
    Private WithEvents btnLoadScores As System.Windows.Forms.Button
    Private WithEvents btnExportScores As System.Windows.Forms.Button
    Private WithEvents dgvScores As System.Windows.Forms.DataGridView
    Private WithEvents btnSaveScores As System.Windows.Forms.Button
    Private WithEvents btnCancelScores As System.Windows.Forms.Button
End Class
