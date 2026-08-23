Namespace Protocol
    Public Class CommandType
        Public Const LOGIN As String = "LOGIN"
        Public Const REGISTER As String = "REGISTER"
        Public Const LOGOUT As String = "LOGOUT"
        Public Const SEND_MESSAGE As String = "SEND_MESSAGE"
        Public Const RECEIVE_MESSAGE As String = "RECEIVE_MESSAGE"
        Public Const GET_USERS As String = "GET_USERS"
        Public Const USER_STATUS As String = "USER_STATUS"
        Public Const CREATE_ROOM As String = "CREATE_ROOM"
        Public Const JOIN_ROOM As String = "JOIN_ROOM"
        Public Const LEAVE_ROOM As String = "LEAVE_ROOM"
        Public Const GET_ROOMS As String = "GET_ROOMS"
        Public Const DELETE_ROOM As String = "DELETE_ROOM"
        Public Const HEARTBEAT As String = "HEARTBEAT"
        Public Const ERROR As String = "ERROR"
    End Class
End Namespace