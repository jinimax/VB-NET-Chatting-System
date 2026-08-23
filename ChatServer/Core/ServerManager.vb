Imports System.Net
Imports System.Net.Sockets
Imports System.Collections.Generic
Imports System.Threading

Namespace Core
    Public Class ServerManager
        Private _tcpListener As TcpListener
        Private _isRunning As Boolean
        Private _clients As New Dictionary(Of Integer, ClientHandler)
        Private _lockObj As New Object()
        Private _userId As Integer = 0

        Public Sub New(port As Integer)
            _tcpListener = New TcpListener(IPAddress.Any, port)
        End Sub

        Public Sub Start()
            Try
                _tcpListener.Start()
                _isRunning = True
                Utils.Logger.LogInfo("Server started on port " & _tcpListener.LocalEndpoint.ToString())

                ' Start accepting connections
                While _isRunning
                    Dim clientSocket As TcpClient = _tcpListener.AcceptTcpClient()
                    Dim clientId As Integer = System.Threading.Interlocked.Increment(_userId)
                    
                    Dim clientHandler As New ClientHandler(clientId, clientSocket, Me)
                    SyncLock _lockObj
                        _clients.Add(clientId, clientHandler)
                    End SyncLock

                    Dim thread As New Thread(AddressOf clientHandler.HandleClient)
                    thread.IsBackground = True
                    thread.Start()

                    Utils.Logger.LogInfo("Client " & clientId & " connected. Total clients: " & _clients.Count)
                End While
            Catch ex As Exception
                Utils.Logger.LogError("Server error: " & ex.Message)
            End Try
        End Sub

        Public Sub [Stop]()
            _isRunning = False
            _tcpListener.Stop()
            Utils.Logger.LogInfo("Server stopped")
        End Sub

        Public Sub BroadcastMessage(message As String, excludeClientId As Integer)
            SyncLock _lockObj
                For Each kvp In _clients
                    If kvp.Key <> excludeClientId Then
                        kvp.Value.SendMessage(message)
                    End If
                Next
            End SyncLock
        End Sub

        Public Sub RemoveClient(clientId As Integer)
            SyncLock _lockObj
                If _clients.ContainsKey(clientId) Then
                    _clients.Remove(clientId)
                    Utils.Logger.LogInfo("Client " & clientId & " disconnected. Total clients: " & _clients.Count)
                End If
            End SyncLock
        End Sub

        Public Function GetConnectedClients() As Integer
            SyncLock _lockObj
                Return _clients.Count
            End SyncLock
        End Function
    End Class
End Namespace