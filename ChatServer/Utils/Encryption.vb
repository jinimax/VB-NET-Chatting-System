Imports System.Security.Cryptography
Imports System.Text

Namespace Utils
    Public Class Encryption
        Public Shared Function HashPassword(password As String) As String
            Using sha256 As SHA256 = SHA256.Create()
                Dim hashedBytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
                Return Convert.ToBase64String(hashedBytes)
            End Using
        End Function

        Public Shared Function VerifyPassword(password As String, hash As String) As Boolean
            Dim hashOfInput As String = HashPassword(password)
            Return hashOfInput = hash
        End Function

        Public Shared Function GenerateSalt() As String
            Using rng As New RNGCryptoServiceProvider()
                Dim tokenData As Byte() = New Byte(31) {}
                rng.GetBytes(tokenData)
                Return Convert.ToBase64String(tokenData)
            End Using
        End Function
    End Class
End Namespace