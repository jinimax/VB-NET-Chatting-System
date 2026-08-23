Namespace Models
    Public Class User
        Public Property UserId As Integer
        Public Property Username As String
        Public Property Email As String
        Public Property FullName As String
        Public Property IsOnline As Boolean
        Public Property Status As String
        Public Property Avatar As Byte()

        Public Sub New()
            IsOnline = False
            Status = "Available"
        End Sub

        Public Sub New(userId As Integer, username As String, fullName As String)
            Me.New()
            Me.UserId = userId
            Me.Username = username
            Me.FullName = fullName
        End Sub
    End Class
End Namespace