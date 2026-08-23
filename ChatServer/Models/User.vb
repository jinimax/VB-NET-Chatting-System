Namespace Models
    Public Class User
        Public Property UserId As Integer
        Public Property Username As String
        Public Property Email As String
        Public Property PasswordHash As String
        Public Property FullName As String
        Public Property IsOnline As Boolean
        Public Property CreatedAt As DateTime
        Public Property LastLogin As DateTime
        Public Property Avatar As Byte()
        Public Property Status As String

        Public Sub New()
            CreatedAt = DateTime.Now
            IsOnline = False
            Status = "Available"
        End Sub

        Public Sub New(username As String, email As String, fullName As String)
            Me.New()
            Me.Username = username
            Me.Email = email
            Me.FullName = fullName
        End Sub
    End Class
End Namespace