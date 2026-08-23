Imports System.Net.Sockets
Imports System.Text
Imports System.Threading

Namespace Core
    Public Class ClientHandler
        Private _clientId As Integer
        Private _clientSocket As TcpClient
        Private _serverManager As ServerManager
        Private _userId As Integer
        Private _username As String

        Public Sub New(clientId As Integer, clientSocket As TcpClient, serverManager As ServerManager)
            _clientId = clientId
            _clientSocket = clientSocket
            _serverManager = serverManager
        End Sub

        Public Sub HandleClient()
            Try
                Dim buffer As Byte() = New Byte(Config.Constants.BUFFER_SIZE - 1) {}
                Dim networkStream As NetworkStream = _clientSocket.GetStream()

                While _clientSocket.Connected
                    Dim bytesRead As Integer = networkStream.Read(buffer, 0, buffer.Length)
                    If bytesRead = 0 Then
                        Exit While
                    End If

                    Dim receivedData As String = Encoding.UTF8.GetString(buffer, 0, bytesRead)
                    Utils.Logger.LogInfo("Received from client " & _clientId & ": " & receivedData)

                    ' Process the message
                    Dim response As String = MessageProcessor.ProcessMessage(receivedData, Me)
                    
                    ' Send response
                    SendMessage(response)
                End While
            Catch ex As Exception
                Utils.Logger.LogError("Error handling client " & _clientId & ": " & ex.Message)
            Finally
                _clientSocket.Close()
                _serverManager.RemoveClient(_clientId)
            End Try
        End Sub

        Public Sub SendMessage(message As String)
            Try
                Dim buffer As Byte() = Encoding.UTF8.GetBytes(message)
                Dim networkStream As NetworkStream = _clientSocket.GetStream()
                networkStream.Write(buffer, 0, buffer.Length)
                networkStream.Flush()
            Catch ex As Exception
                Utils.Logger.LogError("Error sending message to client " & _clientId & ": " & ex.Message)
            End Try
        End Sub

        Public Property UserId As Integer
            Get
                Return _userId
            End Get
            Set(value As Integer)
                _userId = value
            End Set
        End Property

        Public Property Username As String
            Get
                Return _username
            End Get
            Set(value As String)
                _username = value
            End Set
        End Property
    End Class
End Namespace