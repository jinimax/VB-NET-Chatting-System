Imports System.IO

Namespace Utils
    Public Class Logger
        Private Shared _logPath As String
        Private Shared _lockObj As New Object()

        Public Shared Sub Initialize(logPath As String)
            _logPath = logPath
            If Not Directory.Exists(_logPath) Then
                Directory.CreateDirectory(_logPath)
            End If
        End Sub

        Public Shared Sub Log(message As String, Optional level As String = "INFO")
            Try
                SyncLock _lockObj
                    Dim logFile As String = Path.Combine(_logPath, DateTime.Now.ToString("yyyy-MM-dd") & ".log")
                    Dim logMessage As String = String.Format("[{0:yyyy-MM-dd HH:mm:ss}] [{1}] {2}", DateTime.Now, level, message)
                    File.AppendAllText(logFile, logMessage & Environment.NewLine)
                    Console.WriteLine(logMessage)
                End SyncLock
            Catch ex As Exception
                Console.WriteLine("Error writing to log: " & ex.Message)
            End Try
        End Sub

        Public Shared Sub LogError(message As String)
            Log(message, "ERROR")
        End Sub

        Public Shared Sub LogWarning(message As String)
            Log(message, "WARNING")
        End Sub

        Public Shared Sub LogInfo(message As String)
            Log(message, "INFO")
        End Sub
    End Class
End Namespace