Namespace Models
    Public Class Message
        Public Property MessageId As Integer
        Public Property SenderId As Integer
        Public Property SenderName As String
        Public Property RecipientId As Integer
        Public Property RecipientName As String
        Public Property ChatRoomId As Integer
        Public Property Content As String
        Public Property Timestamp As DateTime
        Public Property IsRead As Boolean
        Public Property MessageType As String ' "private" or "group"

        Public Sub New()
            Timestamp = DateTime.Now
            IsRead = False
            MessageType = "private"
        End Sub

        Public Sub New(senderId As Integer, senderName As String, content As String)
            Me.New()
            Me.SenderId = senderId
            Me.SenderName = senderName
            Me.Content = content
        End Sub
    End Class
End Namespace