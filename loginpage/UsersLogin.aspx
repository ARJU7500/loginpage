<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="UsersLogin.aspx.vb" Inherits="loginpage.UsersLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>login page</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" 
      rel="stylesheet" />
</head>
<body>
    <%--<form id="form1" runat="server">
        <div>

        </div>
    </form>--%>
   <form id="form1" runat="server">

        <div class="container d-flex justify-content-center align-items-center min-vh-100">

            <div class="card shadow p-4 rounded-4" style="width: 400px;">
                <div class="text-center mb-3">
    <p id="lblError"
       runat="server"
       class="fw-semibold">
    </p>
</div>
                <div class="text-center mb-4">
                    <h2 class="fw-bold">Login</h2>
                    <p class="text-muted">Please login to your account</p>
                </div>

                <!-- Error Message -->
                <asp:Label ID="lblMessage"
                           runat="server"
                           CssClass="text-danger d-block text-center mb-3">
                </asp:Label>

                <!-- Email -->
                <div class="mb-3">
                    <label class="form-label fw-semibold">
                        Email Address
                    </label>

                    <asp:TextBox ID="txtEmail"
                                 runat="server"
                                 CssClass="form-control"
                                 placeholder="Enter your email">
                    </asp:TextBox>
                </div>

                <!-- Password -->
                <div class="mb-3">
                    <label class="form-label fw-semibold">
                        Password
                    </label>

                    <asp:TextBox ID="txtPassword"
                                 runat="server"
                                 TextMode="Password"
                                 CssClass="form-control"
                                 placeholder="Enter your password">
                    </asp:TextBox>
                </div>

                <!-- Login Button -->
                <div class="d-grid mb-3">
                    <asp:Button ID="btnLogin"
                                runat="server"
                                Text="Login"
                                CssClass="btn btn-primary" />
                </div>

                <!-- Register Link -->
                <div class="text-center">
                    <span class="text-muted">
                        Don't have an account?
                    </span>

                    <a href="./Register.aspx"
                       class="text-decoration-none fw-semibold">
                        Register
                    </a>
                </div>

            </div>

        </div>

    </form>

</body>
</html>
