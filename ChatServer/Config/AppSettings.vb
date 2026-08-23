Namespace Config
    Public Class AppSettings
        Public Shared Property ServerPort As Integer = Constants.SERVER_PORT
        Public Shared Property MaxConnections As Integer = Constants.MAX_CONNECTIONS
        Public Shared Property BufferSize As Integer = Constants.BUFFER_SIZE
        Public Shared Property HeartbeatInterval As Integer = Constants.HEARTBEAT_INTERVAL
        Public Shared Property DatabaseConnectionString As String = Constants.DATABASE_CONNECTION_STRING
        Public Shared Property LogFilePath As String = Constants.LOG_FILE_PATH
        Public Shared Property EnableLogging As Boolean = True
        Public Shared Property MaxMessageLength As Integer = Constants.MAX_MESSAGE_LENGTH

        Public Shared Sub LoadSettings()
            ' Load from config file if needed
            If Not System.IO.Directory.Exists(LogFilePath) Then
                System.IO.Directory.CreateDirectory(LogFilePath)
            End If
        End Sub
    End Class
End Namespace