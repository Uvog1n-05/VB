Imports System.Windows.Forms
Imports System.Drawing

Partial Public Class frmLogin
    Inherits Form

    Public Sub New()
        InitializeComponent()
        ' Wire events
        AddHandler btnLogin.Click, AddressOf btnLogin_Click
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs)
        ' Simple UI-only validation
        lblLoginError.Text = String.Empty
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            lblLoginError.Text = "Please enter username and password."
            Return
        End If

        ' Open dashboard and pass reference to this login form so dashboard can show it on logout
        Dim dash As New frmDashboard()
        dash.ParentLogin = Me
        dash.Show()

        ' Hide login while dashboard is open
        Me.Hide()
    End Sub

End Class
