Imports System.Net.Sockets
Imports System.Text
Imports System.Threading

Namespace Services
    Public Class ConnectionManager
        Private _tcpClient As TcpClient
        Private _networkStream As NetworkStream
        Private _isConnected As Boolean
        Private _receiveThread As Thread
        Public Event MessageReceived(sender As Object, e As MessageReceivedEventArgs)
        Public Event ConnectionStatusChanged(sender As Object, e As ConnectionStatusEventArgs)

        Public Function Connect(serverAddress As String, serverPort As Integer) As Boolean
            Try
                _tcpClient = New TcpClient()
                _tcpClient.Connect(serverAddress, serverPort)
                _networkStream = _tcpClient.GetStream()
                _isConnected = True

                ' Start receiving messages
                _receiveThread = New Thread(AddressOf ReceiveMessages)
                _receiveThread.IsBackground = True
                _receiveThread.Start()

                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(True, "Connected to server"))
                Return True
            Catch ex As Exception
                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(False, "Connection failed: " & ex.Message))
                Return False
            End Try
        End Function

        Public Sub Disconnect()
            Try
                _isConnected = False
                If _networkStream IsNot Nothing Then
                    _networkStream.Close()
                End If
                If _tcpClient IsNot Nothing Then
                    _tcpClient.Close()
                End If
                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(False, "Disconnected from server"))
            Catch ex As Exception
                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(False, "Disconnection error: " & ex.Message))
            End Try
        End Sub

        Public Sub SendMessage(message As String)
            Try
                If _isConnected AndAlso _networkStream IsNot Nothing Then
                    Dim buffer As Byte() = Encoding.UTF8.GetBytes(message)
                    _networkStream.Write(buffer, 0, buffer.Length)
                    _networkStream.Flush()
                End If
            Catch ex As Exception
                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(False, "Send error: " & ex.Message))
            End Try
        End Sub

        Private Sub ReceiveMessages()
            Try
                Dim buffer As Byte() = New Byte(4095) {}
                While _isConnected
                    Dim bytesRead As Integer = _networkStream.Read(buffer, 0, buffer.Length)
                    If bytesRead = 0 Then
                        Exit While
                    End If

                    Dim receivedData As String = Encoding.UTF8.GetString(buffer, 0, bytesRead)
                    RaiseEvent MessageReceived(Me, New MessageReceivedEventArgs(receivedData))
                End While
            Catch ex As Exception
                RaiseEvent ConnectionStatusChanged(Me, New ConnectionStatusEventArgs(False, "Receive error: " & ex.Message))
            Finally
                _isConnected = False
            End Try
        End Sub

        Public ReadOnly Property IsConnected As Boolean
            Get
                Return _isConnected
            End Get
        End Property
    End Class

    Public Class MessageReceivedEventArgs
        Inherits EventArgs
        Public Property Data As String

        Public Sub New(data As String)
            Me.Data = data
        End Sub
    End Class

    Public Class ConnectionStatusEventArgs
        Inherits EventArgs
        Public Property IsConnected As Boolean
        Public Property Message As String

        Public Sub New(isConnected As Boolean, message As String)
            Me.IsConnected = isConnected
            Me.Message = message
        End Sub
    End Class
End Namespace