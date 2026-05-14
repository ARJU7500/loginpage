Imports liblogin.liblogin
Imports loginpage.liblogin
Public Class UsersLogin
    Inherits System.Web.UI.Page

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If Validation() = False Then
            Exit Sub
        End If
        Dim pUserLogin As New UserLogin
        pUserLogin.EmailAddress = txtEmail.Text
        pUserLogin.Password = txtPassword.Text
        UserLogin.GETUSERLOGINDATA(pUserLogin)
        If pUserLogin.EmailAddress = "" AndAlso pUserLogin.Password = "" Then

            lblError.InnerText = "User does not exist"
            lblError.Attributes("class") = "text-danger"
            txtEmail.Focus()
            Exit Sub

        End If

        If pUserLogin.Password <> txtPassword.Text Then

            lblError.InnerText = "Incorrect password"
            lblError.Attributes("class") = "text-danger"
            txtPassword.Focus()
            Exit Sub

        End If

        If pUserLogin.EmailAddress = txtEmail.Text.Trim() AndAlso
   pUserLogin.Password = txtPassword.Text.Trim() Then

            lblError.InnerText = "Congratulations! Login Successful"
            lblError.Attributes("class") = "text-success"

            Response.Redirect("~/Home/Home.aspx")

        End If

    End Sub

    Protected Function Validation() As Boolean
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
        Return True
    End Function
End Class