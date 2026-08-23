Public Class LoginForm
    Inherits Form

    Private components As System.ComponentModel.IContainer
    Private txtUsername As TextBox
    Private txtPassword As TextBox
    Private btnLogin As Button
    Private btnRegister As Button
    Private lblStatus As Label
    Private connectionManager As Services.ConnectionManager

    Public Sub New()
        InitializeComponent()
        connectionManager = New Services.ConnectionManager()
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()

        ' Form
        Me.ClientSize = New Size(400, 300)
        Me.Name = "LoginForm"
        Me.Text = "Chat System - Login"
        Me.StartPosition = FormStartPosition.CenterScreen

        ' Username Label
        Dim lblUsername As New Label()
        lblUsername.Text = "Username:"
        lblUsername.Location = New Point(50, 50)
        lblUsername.Size = New Size(100, 20)

        ' Username TextBox
        txtUsername = New TextBox()
        txtUsername.Location = New Point(150, 50)
        txtUsername.Size = New Size(200, 20)

        ' Password Label
        Dim lblPass As New Label()
        lblPass.Text = "Password:"
        lblPass.Location = New Point(50, 100)
        lblPass.Size = New Size(100, 20)

        ' Password TextBox
        txtPassword = New TextBox()
        txtPassword.Location = New Point(150, 100)
        txtPassword.Size = New Size(200, 20)
        txtPassword.UseSystemPasswordChar = True

        ' Login Button
        btnLogin = New Button()
        btnLogin.Text = "Login"
        btnLogin.Location = New Point(150, 150)
        btnLogin.Size = New Size(100, 30)
        AddHandler btnLogin.Click, AddressOf BtnLogin_Click

        ' Register Button
        btnRegister = New Button()
        btnRegister.Text = "Register"
        btnRegister.Location = New Point(260, 150)
        btnRegister.Size = New Size(90, 30)
        AddHandler btnRegister.Click, AddressOf BtnRegister_Click

        ' Status Label
        lblStatus = New Label()
        lblStatus.Text = "Ready"
        lblStatus.Location = New Point(50, 200)
        lblStatus.Size = New Size(300, 60)
        lblStatus.AutoSize = True

        ' Add controls
        Me.Controls.Add(lblUsername)
        Me.Controls.Add(txtUsername)
        Me.Controls.Add(lblPass)
        Me.Controls.Add(txtPassword)
        Me.Controls.Add(btnLogin)
        Me.Controls.Add(btnRegister)
        Me.Controls.Add(lblStatus)

        Me.ResumeLayout()
    End Sub

    Private Sub BtnLogin_Click(sender As Object, e As EventArgs)
        Dim username As String = txtUsername.Text
        Dim password As String = txtPassword.Text

        If Not Validation.IsValidUsername(username) Then
            lblStatus.Text = "Invalid username"
            Return
        End If

        If Not Validation.IsValidPassword(password) Then
            lblStatus.Text = "Invalid password"
            Return
        End If

        lblStatus.Text = "Logging in..."
        ' TODO: Send login request to server
    End Sub

    Private Sub BtnRegister_Click(sender As Object, e As EventArgs)
        ' TODO: Open registration form
        MessageBox.Show("Registration feature coming soon!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
End Class