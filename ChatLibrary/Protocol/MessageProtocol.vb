Namespace Protocol
    Public Class MessageProtocol
        Public Property Command As String
        Public Property UserId As Integer
        Public Property Username As String
        Public Property Content As String
        Public Property RecipientId As Integer
        Public Property ChatRoomId As Integer
        Public Property Timestamp As DateTime
        Public Property Status As String
        Public Property Data As String ' JSON data

        Public Sub New()
            Timestamp = DateTime.Now
        End Sub

        Public Sub New(command As String)
            Me.New()
            Me.Command = command
        End Sub

        Public Function ToJson() As String
            ' Simple JSON serialization - can be enhanced with JSON library
            Return String.Format( _
                "{{""command"":""{0}"",""userId"":{1},""username"":""{2}"",""content"":""{3}"",""timestamp"":""{4:yyyy-MM-dd HH:mm:ss}""}}", _
                Command, UserId, Username, Content, Timestamp)
        End Function
    End Class
End Namespace