Imports System.Text.RegularExpressions

Namespace Utils
    Public Class Validation
        Public Shared Function IsValidUsername(username As String) As Boolean
            If String.IsNullOrWhiteSpace(username) Then Return False
            If username.Length < 3 OrElse username.Length > 20 Then Return False
            Return Regex.IsMatch(username, "^[a-zA-Z0-9_]+$")
        End Function

        Public Shared Function IsValidPassword(password As String) As Boolean
            If String.IsNullOrWhiteSpace(password) Then Return False
            If password.Length < 8 Then Return False
            Return True
        End Function

        Public Shared Function IsValidEmail(email As String) As Boolean
            Try
                Dim emailAddress As New System.Net.Mail.MailAddress(email)
                Return True
            Catch
                Return False
            End Try
        End Function

        Public Shared Function IsValidMessage(message As String) As Boolean
            If String.IsNullOrWhiteSpace(message) Then Return False
            If message.Length > 5000 Then Return False
            Return True
        End Function
    End Class
End Namespace