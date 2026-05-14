Imports System.Data.SqlClient
Imports System.Configuration
Public Class DBConnection
    Public Shared Function DBConnection() As SqlConnection
        Dim con As String = ConfigurationManager.ConnectionStrings("SQLConnection").ConnectionString
        Dim conn As New SqlConnection(con)
        Return conn
    End Function
End Class
