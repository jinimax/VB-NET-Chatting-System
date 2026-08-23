Imports System.Collections.Generic

Namespace Models
    Public Class ChatRoom
        Public Property ChatRoomId As Integer
        Public Property RoomName As String
        Public Property Description As String
        Public Property CreatorId As Integer
        Public Property CreatedAt As DateTime
        Public Property MaxMembers As Integer
        Public Property IsPrivate As Boolean
        Public Property Members As List(Of User)

        Public Sub New()
            CreatedAt = DateTime.Now
            IsPrivate = False
            MaxMembers = 100
            Members = New List(Of User)()
        End Sub

        Public Sub New(roomName As String, creatorId As Integer)
            Me.New()
            Me.RoomName = roomName
            Me.CreatorId = creatorId
        End Sub
    End Class
End Namespace