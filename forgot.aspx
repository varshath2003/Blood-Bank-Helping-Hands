<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="forgot.aspx.cs" Inherits="varshath.forgot" %>

<!DOCTYPE html>
<html>
<head>
    <title>Forgot Password</title>

    <link href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.0/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: linear-gradient(to right, #ff7e5f, #feb47b);
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            font-family: 'Arial', sans-serif;
            animation: fadeIn 2s ease-in-out;
        }

        @keyframes fadeIn {
            from {
                opacity: 0;
            }
            to {
                opacity: 1;
            }
        }

        .forgot-password-card {
            background: #fff;
            border-radius: 15px;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.2);
            padding: 30px;
            width: 100%;
            max-width: 400px;
            animation: slideIn 1.5s ease-in-out;
        }

        @keyframes slideIn {
            from {
                transform: translateY(-50px);
                opacity: 0;
            }
            to {
                transform: translateY(0);
                opacity: 1;
            }
        }

        .forgot-password-card h2 {
            text-align: center;
            margin-bottom: 20px;
            color: #ff7e5f;
            font-weight: bold;
        }

        .btn-custom {
            background-color: #ff7e5f;
            border: none;
            color: white;
            transition: background-color 0.3s ease-in-out;
        }

        .btn-custom:hover {
            background-color: #feb47b;
        }

        .form-label {
            font-weight: bold;
        }

        .form-control {
            border-radius: 10px;
        }

        .lblMessage {
            font-size: 0.9rem;
            margin-top: 10px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="forgot-password-card mx-auto">
            <h2>Forgot Password</h2>
            
            <div class="mb-3">
                <label for="txtUsername" class="form-label">Username:</label>
                <asp:TextBox ID="txtUsername" CssClass="form-control" runat="server" />
            </div>

            <div class="mb-3">
                <label for="txtEmail" class="form-label">Email:</label>
                <asp:TextBox ID="txtEmail" CssClass="form-control" runat="server" />
            </div>

            <div class="mb-3">
                <label for="txtNewPassword" class="form-label">New Password:</label>
                <asp:TextBox ID="txtNewPassword" CssClass="form-control" runat="server" TextMode="Password" />
            </div>

            <div class="mb-3">
                <label for="txtConfirmPassword" class="form-label">Confirm Password:</label>
                <asp:TextBox ID="txtConfirmPassword" CssClass="form-control" runat="server" TextMode="Password" />
            </div>

            <asp:Label ID="lblMessage" CssClass="lblMessage text-danger" runat="server"></asp:Label>

            <asp:Button ID="BtnUpdatePassword" CssClass="btn btn-custom w-100" runat="server" Text="Update Password" OnClick="BtnUpdatePassword_Click" />
        </div>
    </form>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.0/js/bootstrap.bundle.min.js"></script>
</body>
</html>
