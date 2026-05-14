Imports liblogin.liblogin

Public Class Register
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then

        End If
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        If Validation() = False Then
            Exit Sub
        End If
        Dim pUserLogin As UserLogin = ReturnUserLoginData()
        If hdnUserId.Value > 0 Then
            UserLogin.UPDATEUSERLOGIN(pUserLogin)
        Else
            UserLogin.INSERTUSERLOGIN(pUserLogin)
        End If
        If pUserLogin.ErrorMgs = "" Then
            lblError.InnerText = "data saved sucessfully"
            lblError.Attributes("class") = "text-sucess"
            Response.Redirect("~/UsersLogin.aspx")
        Else
            lblError.InnerText = "somthing went wrong please try agian"
            lblError.Attributes("class") = "text-danger"
            Response.Redirect("~/Register.aspx")
        End If
    End Sub
    Function ReturnUserLoginData() As UserLogin
        Dim pUserLogin As New UserLogin
        If hdnUserId.Value > 0 Then
            pUserLogin.UserName = txtUserName.Text.Trim()
            pUserLogin.EmailAddress = txtEmail.Text.Trim()
            pUserLogin.Password = txtPassword.Text.Trim()
            pUserLogin.UpdateBy = ""
        Else
            'pUserLogin.UserId = 0
            pUserLogin.UserName = txtUserName.Text.Trim()
            pUserLogin.EmailAddress = txtEmail.Text.Trim()
            pUserLogin.Password = txtPassword.Text.Trim()
            pUserLogin.CreateBy = ""
        End If
        Return pUserLogin
    End Function
    Protected Function Validation() As Boolean
        If String.IsNullOrWhiteSpace(txtUserName.Text) Then
            lblError.InnerText = "Please Enter User Name"
            lblError.Attributes("class") = "text-danger"
            txtUserName.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtEmail.Text) Then
            lblError.InnerText = "please EnterEmail Address"
            lblError.Attributes("class") = "text-danger"
            txtEmail.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(txtPassword.Text) Then
            lblError.InnerText = "Please Enter password"
            lblError.Attributes("class") = "text-danger"
            txtPassword.Focus()
            Return False
        End If
        If txtPassword.Text.Length < 8 Then
            lblError.InnerText = "password must be >8"
            lblError.Attributes("class") = "text-danger"
            txtPassword.Focus()
            Return False
        End If
        If txtDOB.Text = "" Then
            lblError.InnerText = "select DOB"
            lblError.Attributes("class") = "text-danger"
            txtDOB.Focus()
            Return False
        End If
        Return True
    End Function
End Class