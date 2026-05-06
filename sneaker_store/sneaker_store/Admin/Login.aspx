<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="sneaker_store.Admin.Login" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <title>Admin Login</title>

    <meta charset="utf-8" />

    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: #111827;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            font-family: Arial;
        }

        .login-box {
            width: 100%;
            max-width: 420px;
            background: white;
            padding: 35px;
            border-radius: 16px;
        }
    </style>

</head>

<body>

    <form id="form1" runat="server">

        <div class="login-box">

            <h2 class="text-center fw-bold mb-4">
                Admin Login
            </h2>

            <div class="mb-3">

                <label class="form-label">
                    Username
                </label>

                <asp:TextBox ID="txtUsername"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Enter username">
                </asp:TextBox>

            </div>

            <div class="mb-3">

                <label class="form-label">
                    Password
                </label>

                <asp:TextBox ID="txtPassword"
                    runat="server"
                    CssClass="form-control"
                    TextMode="Password"
                    placeholder="Enter password">
                </asp:TextBox>

            </div>

            <div class="d-grid mb-3">

                <asp:Button ID="btnLogin"
                    runat="server"
                    Text="Login"
                    CssClass="btn btn-dark btn-lg"
                    OnClick="btnLogin_Click" />

            </div>

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="text-danger">
            </asp:Label>

        </div>

    </form>

</body>
</html>