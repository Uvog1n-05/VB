 ' frmScheduleExam.Designer.vb
 ' Purpose: Designer-generated layout for scheduling exams. Declares
 ' comboboxes, date/time pickers, DataGridView and buttons for
 ' assigning and rescheduling exams. Managed by the Windows Forms designer.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmScheduleExam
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
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSelectExam = New System.Windows.Forms.Label()
        Me.cmbSelectExam = New System.Windows.Forms.ComboBox()
        Me.lblExamType = New System.Windows.Forms.Label()
        Me.cmbExamType = New System.Windows.Forms.ComboBox()
        Me.lblExamDate = New System.Windows.Forms.Label()
        Me.dtpScheduleDate = New System.Windows.Forms.DateTimePicker()
        Me.lblExamTime = New System.Windows.Forms.Label()
        Me.dtpScheduleTime = New System.Windows.Forms.DateTimePicker()
        Me.lblAssignClass = New System.Windows.Forms.Label()
        Me.cmbClass = New System.Windows.Forms.ComboBox()
        Me.lblRoom = New System.Windows.Forms.Label()
        Me.cmbRoom = New System.Windows.Forms.ComboBox()
        Me.btnAssignExam = New System.Windows.Forms.Button()
        Me.btnReschedule = New System.Windows.Forms.Button()
        Me.btnCancelSchedule = New System.Windows.Forms.Button()
        Me.dgvSchedules = New System.Windows.Forms.DataGridView()
        CType(Me.dgvSchedules, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmScheduleExam
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(820, 520)
        Me.Name = "frmScheduleExam"
        Me.Text = "Schedule Exam"
        Me.BackColor = System.Drawing.ColorTranslator.FromHtml("#F5F7FA")
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        '
        'lblTitle
        '
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Text = "Schedule Exam"
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.lblTitle.Location = New System.Drawing.Point(16, 16)
        Me.lblTitle.Size = New System.Drawing.Size(300, 28)
        '
        'lblSelectExam
        '
        Me.lblSelectExam.Name = "lblSelectExam"
        Me.lblSelectExam.Text = "Exam"
        Me.lblSelectExam.Location = New System.Drawing.Point(16, 56)
        Me.lblSelectExam.Size = New System.Drawing.Size(100, 18)
        '
        'cmbSelectExam
        '
        Me.cmbSelectExam.Name = "cmbSelectExam"
        Me.cmbSelectExam.Location = New System.Drawing.Point(16, 76)
        Me.cmbSelectExam.Size = New System.Drawing.Size(300, 32)
        Me.cmbSelectExam.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        '
        'lblExamType
        '
        Me.lblExamType.Name = "lblExamType"
        Me.lblExamType.Text = "Type"
        Me.lblExamType.Location = New System.Drawing.Point(332, 56)
        Me.lblExamType.Size = New System.Drawing.Size(100, 18)
        '
        'cmbExamType
        '
        Me.cmbExamType.Name = "cmbExamType"
        Me.cmbExamType.Location = New System.Drawing.Point(332, 76)
        Me.cmbExamType.Size = New System.Drawing.Size(160, 32)
        Me.cmbExamType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        '
        'lblExamDate
        '
        Me.lblExamDate.Name = "lblExamDate"
        Me.lblExamDate.Text = "Date"
        Me.lblExamDate.Location = New System.Drawing.Point(504, 56)
        Me.lblExamDate.Size = New System.Drawing.Size(100, 18)
        '
        'dtpScheduleDate
        '
        Me.dtpScheduleDate.Name = "dtpScheduleDate"
        Me.dtpScheduleDate.Location = New System.Drawing.Point(504, 76)
        Me.dtpScheduleDate.Size = New System.Drawing.Size(180, 32)
        Me.dtpScheduleDate.Format = System.Windows.Forms.DateTimePickerFormat.Long
        '
        'lblExamTime
        '
        Me.lblExamTime.Name = "lblExamTime"
        Me.lblExamTime.Text = "Time"
        Me.lblExamTime.Location = New System.Drawing.Point(16, 120)
        Me.lblExamTime.Size = New System.Drawing.Size(100, 18)
        '
        'dtpScheduleTime
        '
        Me.dtpScheduleTime.Name = "dtpScheduleTime"
        Me.dtpScheduleTime.Location = New System.Drawing.Point(16, 140)
        Me.dtpScheduleTime.Size = New System.Drawing.Size(180, 32)
        Me.dtpScheduleTime.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpScheduleTime.ShowUpDown = True
        '
        'lblAssignClass
        '
        Me.lblAssignClass.Name = "lblAssignClass"
        Me.lblAssignClass.Text = "Class / Section"
        Me.lblAssignClass.Location = New System.Drawing.Point(208, 120)
        Me.lblAssignClass.Size = New System.Drawing.Size(120, 18)
        '
        'cmbClass
        '
        Me.cmbClass.Name = "cmbClass"
        Me.cmbClass.Location = New System.Drawing.Point(208, 140)
        Me.cmbClass.Size = New System.Drawing.Size(180, 32)
        Me.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        '
        'lblRoom
        '
        Me.lblRoom.Name = "lblRoom"
        Me.lblRoom.Text = "Room"
        Me.lblRoom.Location = New System.Drawing.Point(408, 120)
        Me.lblRoom.Size = New System.Drawing.Size(80, 18)
        '
        'cmbRoom
        '
        Me.cmbRoom.Name = "cmbRoom"
        Me.cmbRoom.Location = New System.Drawing.Point(408, 140)
        Me.cmbRoom.Size = New System.Drawing.Size(120, 32)
        Me.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        '
        'btnAssignExam
        '
        Me.btnAssignExam.Name = "btnAssignExam"
        Me.btnAssignExam.Text = "Schedule"
        Me.btnAssignExam.Location = New System.Drawing.Point(540, 200)
        Me.btnAssignExam.Size = New System.Drawing.Size(100, 36)
        Me.btnAssignExam.BackColor = System.Drawing.ColorTranslator.FromHtml("#0078D7")
        Me.btnAssignExam.ForeColor = System.Drawing.Color.White
        '
        'btnReschedule
        '
        Me.btnReschedule.Name = "btnReschedule"
        Me.btnReschedule.Text = "Reschedule"
        Me.btnReschedule.Location = New System.Drawing.Point(660, 200)
        Me.btnReschedule.Size = New System.Drawing.Size(100, 36)
        Me.btnReschedule.BackColor = System.Drawing.ColorTranslator.FromHtml("#F59E0B")
        Me.btnReschedule.ForeColor = System.Drawing.Color.White
        Me.btnReschedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        '
        'btnCancelSchedule
        '
        Me.btnCancelSchedule.Name = "btnCancelSchedule"
        Me.btnCancelSchedule.Text = "Cancel"
        Me.btnCancelSchedule.Location = New System.Drawing.Point(660, 248)
        Me.btnCancelSchedule.Size = New System.Drawing.Size(80, 36)
        '
        'dgvSchedules
        '
        Me.dgvSchedules = New System.Windows.Forms.DataGridView()
        Me.dgvSchedules.Name = "dgvSchedules"
        Me.dgvSchedules.Location = New System.Drawing.Point(16, 296)
        Me.dgvSchedules.Size = New System.Drawing.Size(784, 200)
        Me.dgvSchedules.AllowUserToAddRows = False
        Me.dgvSchedules.AllowUserToDeleteRows = False
        Me.dgvSchedules.RowHeadersVisible = False
        Me.dgvSchedules.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvSchedules.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.dgvSchedules.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.dgvSchedules.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        '
        'Add controls
        '
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.lblSelectExam)
        Me.Controls.Add(Me.cmbSelectExam)
        Me.Controls.Add(Me.lblExamType)
        Me.Controls.Add(Me.cmbExamType)
        Me.Controls.Add(Me.lblExamDate)
        Me.Controls.Add(Me.dtpScheduleDate)
        Me.Controls.Add(Me.lblExamTime)
        Me.Controls.Add(Me.dtpScheduleTime)
        Me.Controls.Add(Me.lblAssignClass)
        Me.Controls.Add(Me.cmbClass)
        Me.Controls.Add(Me.lblRoom)
        Me.Controls.Add(Me.cmbRoom)
        Me.Controls.Add(Me.btnAssignExam)
        Me.Controls.Add(Me.btnReschedule)
        Me.Controls.Add(Me.btnCancelSchedule)
        Me.Controls.Add(Me.dgvSchedules)
        Me.ResumeLayout(False)
    End Sub

    Private WithEvents lblTitle As System.Windows.Forms.Label
    Private WithEvents lblSelectExam As System.Windows.Forms.Label
    Private WithEvents cmbSelectExam As System.Windows.Forms.ComboBox
    Private WithEvents lblExamDate As System.Windows.Forms.Label
    Private WithEvents dtpScheduleDate As System.Windows.Forms.DateTimePicker
    Private WithEvents lblExamTime As System.Windows.Forms.Label
    Private WithEvents dtpScheduleTime As System.Windows.Forms.DateTimePicker
    Private WithEvents lblAssignClass As System.Windows.Forms.Label
    Private WithEvents cmbClass As System.Windows.Forms.ComboBox
    Private WithEvents lblRoom As System.Windows.Forms.Label
    Private WithEvents cmbRoom As System.Windows.Forms.ComboBox
    Private WithEvents btnAssignExam As System.Windows.Forms.Button
    Private WithEvents btnReschedule As System.Windows.Forms.Button
    Private WithEvents btnCancelSchedule As System.Windows.Forms.Button
    Private WithEvents dgvSchedules As System.Windows.Forms.DataGridView
    Private WithEvents cmbExamType As System.Windows.Forms.ComboBox
    Private WithEvents lblExamType As System.Windows.Forms.Label
End Class
