Imports System.Data.SqlClient
Namespace liblogin

    Public Class UserLogin
        Private lngUserId As Long
        Private strUserName As String
        Private strEmailAddress As String
        Private strPassword As String
        Private strCreateBy As String
        Private strCreateOn As String
        Private strUpdateBy As String
        Private strUpdateOn As String
        Private strErrorMgs As String

        Public Property UserId() As Long
            Get
                Return lngUserId
            End Get
            Set(value As Long)
                lngUserId = value
            End Set
        End Property
        Public Property UserName As String
            Get
                Return strUserName
            End Get
            Set(value As String)
                strUserName = value
            End Set
        End Property
        Public Property EmailAddress As String
            Get
                Return strEmailAddress
            End Get
            Set(value As String)
                strEmailAddress = value
            End Set
        End Property
        Public Property Password As String
            Get
                Return strPassword
            End Get
            Set(value As String)
                strPassword = value
            End Set
        End Property
        Public Property CreateBy As String
            Get
                Return strCreateBy
            End Get
            Set(value As String)
                strCreateBy = value
            End Set
        End Property
        Public Property CreateOn As String
            Get
                Return strCreateOn
            End Get
            Set(value As String)
                strCreateOn = value
            End Set
        End Property
        Public Property UpdateBy As String
            Get
                Return strUpdateBy
            End Get
            Set(value As String)
                strUpdateBy = value
            End Set

        End Property
        Public Property UpdateOn As String
            Get
                Return strUpdateOn
            End Get
            Set(value As String)
                strUpdateOn -= value
            End Set
        End Property
        Public Property ErrorMgs As String
            Get
                Return strErrorMgs
            End Get
            Set(value As String)
                strErrorMgs = value
            End Set
        End Property
        Public Sub New()
            lngUserId = 0
            strUserName = ""
            strEmailAddress = ""
            strPassword = ""
            strCreateBy = ""
            strCreateOn = ""
            strUpdateBy = ""
            strUpdateOn = ""
            strErrorMgs = ""
        End Sub
        Public Shared Function INSERTUSERLOGIN(ByVal pUserLogin As UserLogin) As UserLogin
            Try
                Using con As SqlConnection = DBConnection.DBConnection()
                    Using cmd As New SqlCommand("INSERT_SP_USER_LOGIN", con)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@p_USER_NAME", pUserLogin.UserName)
                        cmd.Parameters.AddWithValue("@p_EMAIL_ADDRESS", pUserLogin.EmailAddress)
                        cmd.Parameters.AddWithValue("@p_PASSWORD", pUserLogin.Password)
                        cmd.Parameters.AddWithValue("@p_CREATED_BY", pUserLogin.CreateBy)
                        cmd.Parameters.AddWithValue("@p_ERRORMGS", pUserLogin.ErrorMgs)
                        con.Open()
                        cmd.ExecuteNonQuery()
                        con.Close()
                    End Using

                End Using
            Catch ex As Exception

            End Try
            Return pUserLogin
        End Function
        Public Shared Function UPDATEUSERLOGIN(ByRef pUserLogin As UserLogin) As UserLogin
            Try
                Using con As SqlConnection = DBConnection.DBConnection()
                    Using cmd As New SqlCommand("UPDATE_SP_USER_LOGIN", con)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@p_USER_NAME", pUserLogin.UserName)
                        cmd.Parameters.AddWithValue("@p_EMAIL_ADDRESS", pUserLogin.EmailAddress)
                        cmd.Parameters.AddWithValue("@p_PASSWORD", pUserLogin.Password)
                        cmd.Parameters.AddWithValue("@p_UPDATED_BY", pUserLogin.UpdateBy)
                        cmd.Parameters.AddWithValue("@p_ERRORMGS", pUserLogin.ErrorMgs)
                        con.Open()
                        cmd.ExecuteNonQuery()
                        con.Close()
                    End Using
                End Using
            Catch ex As Exception

            End Try
            Return pUserLogin
        End Function
        Public Shared Function GETUSERLOGINDATA(ByVal pUserLogin As UserLogin) As UserLogin
            Dim pUserLogin1 As New UserLogin()
            Try
                Using con As SqlConnection = DBConnection.DBConnection()
                    Using cmd As New SqlCommand("SELECT_SP_USER_LOGIN", con)
                        cmd.CommandType = CommandType.StoredProcedure
                        cmd.Parameters.AddWithValue("@p_EMAIL_ADDRESS", pUserLogin.EmailAddress)
                        cmd.Parameters.AddWithValue("@p_PASSWORD", pUserLogin.Password)
                        con.Open()
                        Dim dr As SqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            pUserLogin1.UserId = Convert.ToInt32(dr("USER_ID"))
                            pUserLogin1.UserName = dr("USER_NAME")
                            pUserLogin1.EmailAddress = dr("EMAIL_ADDRESS")
                            pUserLogin1.Password = dr("PASSWORD")
                            pUserLogin1.CreateBy = dr("CREATED_BY")
                            pUserLogin1.CreateOn = dr("CREATED_ON")
                            pUserLogin1.UpdateBy = dr("UPDATED_BY")
                            pUserLogin1.UpdateOn = dr("UPDATED_ON")
                        End If
                        con.Close()
                    End Using
                End Using


            Catch ex As Exception

            End Try
            Return pUserLogin1
        End Function
        Public Shared Function GETALLDATA(ByRef pUserLogin As UserLogin) As ArrayList
            Dim pUserLoginList As New ArrayList()
            Try
                Using con As SqlConnection = DBConnection.DBConnection()
                    Using cmd As New SqlCommand("SELECT_SP_USER_LOGIN_ALL", con)
                        cmd.CommandType = CommandType.StoredProcedure
                        con.Open()
                        Dim dr As SqlDataReader = cmd.ExecuteReader()
                        While dr.Read()
                            Dim pUserLogin1 As New UserLogin()
                            pUserLogin1.UserId = Convert.ToInt32(dr("USER_ID"))
                            pUserLogin1.UserName = dr("USER_NAME")
                            pUserLogin1.EmailAddress = dr("EMAIL_ADDRESS")
                            pUserLogin1.Password = dr("PASSWORD")
                            pUserLogin1.CreateBy = dr("CREATED_BY")
                            pUserLogin1.CreateOn = dr("CREATED_ON")
                            pUserLogin1.UpdateBy = dr("UPDATED_BY")
                            pUserLogin1.UpdateOn = dr("UPDATED_ON")
                            pUserLoginList.Add(pUserLogin1)
                        End While
                        con.Close()
                    End Using
                End Using
            Catch ex As Exception

            End Try
            Return pUserLoginList
        End Function
    End Class
End Namespace
