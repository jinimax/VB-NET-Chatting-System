Imports System.Data
Imports System.Data.SqlClient

Namespace Database
    Public Class DatabaseConnection
        Private _connectionString As String

        Public Sub New(connectionString As String)
            _connectionString = connectionString
        End Sub

        Public Function GetConnection() As SqlConnection
            Return New SqlConnection(_connectionString)
        End Function

        Public Function ExecuteQuery(query As String) As DataTable
            Try
                Using connection As SqlConnection = GetConnection()
                    connection.Open()
                    Dim adapter As New SqlDataAdapter(query, connection)
                    Dim dataTable As New DataTable()
                    adapter.Fill(dataTable)
                    Return dataTable
                End Using
            Catch ex As Exception
                Utils.Logger.LogError("Database query error: " & ex.Message)
                Return Nothing
            End Try
        End Function

        Public Function ExecuteNonQuery(query As String) As Integer
            Try
                Using connection As SqlConnection = GetConnection()
                    connection.Open()
                    Dim command As New SqlCommand(query, connection)
                    Return command.ExecuteNonQuery()
                End Using
            Catch ex As Exception
                Utils.Logger.LogError("Database command error: " & ex.Message)
                Return -1
            End Try
        End Function
    End Class
End Namespace