 ' frmLogin.Designer.vb
 ' Purpose: Designer-generated layout for the login UI. Defines labels,
 ' textboxes, buttons and their visual properties. Managed by the
 ' Windows Forms designer; avoid manual changes unless necessary.

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.lblAppTitle = New System.Windows.Forms.Label()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.lblUsername = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.lblPassword = New System.Windows.Forms.Label()
        Me.txtPassword = New System.Windows.Forms.TextBox()
        Me.chkRemember = New System.Windows.Forms.CheckBox()
        Me.btnLogin = New System.Windows.Forms.Button()
        Me.lblLoginError = New System.Windows.Forms.Label()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'frmLogin
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.ClientSize = New System.Drawing.Size(460, 340)
        Me.BackColor = System.Drawing.ColorTranslator.FromHtml("#F3F4F6")
        Me.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "frmLogin"
        Me.Text = "Login"
        '
        'lblAppTitle
        '
        Me.lblAppTitle.Name = "lblAppTitle"
        Me.lblAppTitle.Text = "Exam Scheduler"
        Me.lblAppTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblAppTitle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#0E6EB8")
        Me.lblAppTitle.Location = New System.Drawing.Point(88, 20)
        Me.lblAppTitle.Size = New System.Drawing.Size(356, 36)
        Me.lblAppTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'picLogo
        '
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Location = New System.Drawing.Point(16, 16)
        Me.picLogo.Size = New System.Drawing.Size(56, 56)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        '
        'lblUsername
        '
        Me.lblUsername.Name = "lblUsername"
        Me.lblUsername.Text = "Username"
        Me.lblUsername.Location = New System.Drawing.Point(48, 92)
        Me.lblUsername.Size = New System.Drawing.Size(380, 18)
        Me.lblUsername.ForeColor = System.Drawing.ColorTranslator.FromHtml("#374151")
        '
        'txtUsername
        '
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Location = New System.Drawing.Point(48, 112)
        Me.txtUsername.Size = New System.Drawing.Size(364, 30)
        Me.txtUsername.BackColor = System.Drawing.Color.White
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        '
        'lblPassword
        '
        Me.lblPassword.Name = "lblPassword"
        Me.lblPassword.Text = "Password"
        Me.lblPassword.Location = New System.Drawing.Point(48, 152)
        Me.lblPassword.Size = New System.Drawing.Size(380, 18)
        Me.lblPassword.ForeColor = System.Drawing.ColorTranslator.FromHtml("#374151")
        '
        'txtPassword
        '
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Location = New System.Drawing.Point(48, 172)
        Me.txtPassword.Size = New System.Drawing.Size(364, 30)
        Me.txtPassword.UseSystemPasswordChar = True
        Me.txtPassword.BackColor = System.Drawing.Color.White
        Me.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        '
        'chkRemember
        '
        Me.chkRemember.Name = "chkRemember"
        Me.chkRemember.Text = "Remember me"
        Me.chkRemember.Location = New System.Drawing.Point(48, 212)
        Me.chkRemember.Size = New System.Drawing.Size(140, 24)
        Me.chkRemember.ForeColor = System.Drawing.ColorTranslator.FromHtml("#6B7280")
        '
        'btnLogin
        '
        Me.btnLogin.Name = "btnLogin"
        Me.btnLogin.Text = "Sign in"
        Me.btnLogin.Location = New System.Drawing.Point(312, 204)
        Me.btnLogin.Size = New System.Drawing.Size(100, 36)
        Me.btnLogin.BackColor = System.Drawing.ColorTranslator.FromHtml("#0E6EB8")
        Me.btnLogin.ForeColor = System.Drawing.Color.White
        Me.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogin.FlatAppearance.BorderSize = 0
        Me.btnLogin.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        '
        'lblLoginError
        '
        Me.lblLoginError.Name = "lblLoginError"
        Me.lblLoginError.Text = String.Empty
        Me.lblLoginError.ForeColor = System.Drawing.ColorTranslator.FromHtml("#D9534F")
        Me.lblLoginError.Location = New System.Drawing.Point(48, 252)
        Me.lblLoginError.Size = New System.Drawing.Size(364, 18)
        '
        'Add controls
        '
        Me.Controls.Add(Me.lblAppTitle)
        Me.Controls.Add(Me.picLogo)
        Me.Controls.Add(Me.lblUsername)
        Me.Controls.Add(Me.txtUsername)
        Me.Controls.Add(Me.lblPassword)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.chkRemember)
        Me.Controls.Add(Me.btnLogin)
        Me.Controls.Add(Me.lblLoginError)
        Me.AcceptButton = Me.btnLogin
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Private WithEvents lblAppTitle As System.Windows.Forms.Label
    Private WithEvents picLogo As System.Windows.Forms.PictureBox
    Private WithEvents lblUsername As System.Windows.Forms.Label
    Private WithEvents txtUsername As System.Windows.Forms.TextBox
    Private WithEvents lblPassword As System.Windows.Forms.Label
    Private WithEvents txtPassword As System.Windows.Forms.TextBox
    Private WithEvents chkRemember As System.Windows.Forms.CheckBox
    Private WithEvents btnLogin As System.Windows.Forms.Button
    Private WithEvents lblLoginError As System.Windows.Forms.Label
End Class
