Namespace Config
    Public Class Constants
        Public Const SERVER_PORT As Integer = 5000
        Public Const MAX_CONNECTIONS As Integer = 100
        Public Const BUFFER_SIZE As Integer = 4096
        Public Const HEARTBEAT_INTERVAL As Integer = 30000 ' 30 seconds
        Public Const CONNECTION_TIMEOUT As Integer = 300000 ' 5 minutes
        Public Const DATABASE_CONNECTION_STRING As String = "Server=.;Database=ChatSystemDB;Integrated Security=true;"
        Public Const LOG_FILE_PATH As String = "Logs"
        Public Const MAX_MESSAGE_LENGTH As Integer = 5000
        Public Const PASSWORD_MIN_LENGTH As Integer = 8
    End Class
End Namespace