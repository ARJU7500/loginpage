<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Register.aspx.vb" Inherits="loginpage.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" 
      rel="stylesheet" />
</head>
<body>
        <form id="form2" runat="server">

        <div class="container">
            <div class="row justify-content-center align-items-center min-vh-100">
                <div class="text-center mb-3">
    <p id="lblError"
       runat="server"
       class="fw-semibold">
    </p>
</div>
                <div class="col-md-5">

                    <div class="card shadow p-4 rounded-4">

                        <div class="text-center mb-4">
                            <h2 class="fw-bold">Register</h2>
                            <p class="text-muted">
                                Create your account
                            </p>
                        </div>

                        <!-- Username -->
                        <div class="mb-3">

                            <label class="form-label fw-semibold">
                                User Name
                            </label>

                            <asp:TextBox ID="txtUserName"
                                         runat="server"
                                         CssClass="form-control"
                                         placeholder="Enter User Name">
                            </asp:TextBox>
                           <asp:HiddenField ID="hdnUserId" runat="server" Value="0" />
                        </div>

                        <!-- Email -->
                        <div class="mb-3">

                            <label class="form-label fw-semibold">
                                Email Address
                            </label>

                            <asp:TextBox ID="txtEmail"
                                         runat="server"
                                         CssClass="form-control"
                                         TextMode="Email"
                                         placeholder="Enter Email" required >
                            </asp:TextBox>

                        </div>

                        <!-- Password -->
                        <div class="mb-3">

                            <label class="form-label fw-semibold">
                                Password
                            </label>

                            <asp:TextBox ID="txtPassword"
                                         runat="server"
                                         CssClass="form-control"
                                         TextMode="Password"
                                         placeholder="Enter Password">
                            </asp:TextBox>

                        </div>

                        <!-- DOB -->
                        <div class="mb-3">

                            <label class="form-label fw-semibold">
                                Date Of Birth
                            </label>

                            <asp:TextBox ID="txtDOB"
                                         runat="server"
                                         CssClass="form-control"
                                         TextMode="Date">
                            </asp:TextBox>

                        </div>

                        <!-- Register Button -->
                        <div class="d-grid mb-3">

                            <asp:Button ID="btnRegister"
                                        runat="server"
                                        Text="Register"
                                        CssClass="btn btn-success" />

                        </div>

                        <!-- Login Link -->
                        <div class="text-center">

                            <span class="text-muted">
                                Already have an account?
                            </span>

                            <a href="./UserLogin.aspx"
                               class="text-decoration-none fw-semibold">
                                Login
                            </a>

                        </div>

                    </div>

                </div>

            </div>

        </div>

    </form>
</body>
</html>
