<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="varshath.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registration Form</title>
    <link rel="stylesheet" type="text/css" href="styles.css" />
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color:transparent;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            background-image:url('images/3788802.jpg');
            background-size: cover;
            background-position: center;
        }

        form {
            background-color:transparent;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            width: 100%;
            max-width: 600px;
        }

        label {
            font-weight: bold;
            color:black;
        }

        .form-control {
            border: 1px solid #ced4da;
            border-radius: 4px;
            padding: 5px;
            font-size: 14px;
            color:#414041;
            width: 100%;
        }

        .form-control:focus {
            border-color:black;
            box-shadow: 0 0 5px rgba(0, 123, 255, 0.25);
        }

        .btn {
            font-size: 16px;
            padding: 10px 20px;
            border-radius: 4px;
            margin-right: 10px;
        }

        .btn-primary {
            background-color: #007bff;
            border-color: #007bff;
            color: #fff;
        }

        .btn-primary:hover {
            background-color: #0056b3;
            border-color: #0056b3;
        }

        .btn-secondary {
            background-color: #6c757d;
            border-color: #6c757d;
            color: #fff;
        }
        /* Styling for the login container */
.login {
    text-align: center;
    margin-top: 20px;
    font-family: 'Poppins', sans-serif;
}

/* Paragraph styling */
.login p {
   color: #000;
}

/* Gradient animation for the text */
@keyframes gradientMove {
    0% {
        background-position: 0% 50%;
    }
    50% {
        background-position: 100% 50%;
    }
    100% {
        background-position: 0% 50%;
    }
}

/* Link styling */
.login a {
    font-weight: bold;
    color: #42e695; /* Initial link color */
    text-decoration: none;
    transition: color 0.3s ease, text-shadow 0.3s ease;
}

/* Hover effect for the link */
.login a:hover {
    color:floralwhite;
    text-shadow: 0 0 10px #ff6ec4, 0 0 15px #7873f5, 0 0 20px #42e695;
}

        .btn-secondary:hover {
            background-color: #5a6268;
            border-color: #545b62;
        }

        @media (max-width: 768px) {
            .form-group.row {
                display: flex;
                flex-direction: column;
                align-items: flex-start;
            }

            .form-group.row label {
                margin-bottom: 5px;
            }

            .form-group.row .col-sm-10 {
                width: 100%;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="container mt-5">
        <div class="form-group row">
            <label for="TextBox1" class="col-sm-2 col-form-label">Username</label>
            <div class="col-sm-10">
                <asp:TextBox ID="TextBox1" runat="server" CssClass="form-control" Placeholder="Enter your username"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="TextBox2" class="col-sm-2 col-form-label">Password</label>
            <div class="col-sm-10">
                <asp:TextBox ID="TextBox2" runat="server" TextMode="Password" CssClass="form-control" Placeholder="Enter your password"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="TextBox3" class="col-sm-2 col-form-label">Confirm Password</label>
            <div class="col-sm-10">
                <asp:TextBox ID="TextBox3" runat="server" TextMode="Password" CssClass="form-control" Placeholder="Re-enter your password"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-2 col-form-label">Gender</label>
            <div class="col-sm-10">
                <asp:RadioButton ID="R1" runat="server" GroupName="Gender" Text="Male" />
                <asp:RadioButton ID="R2" runat="server" GroupName="Gender" Text="Female" />
                <asp:RadioButton ID="R3" runat="server" GroupName="Gender" Text="Others" />
            </div>
        </div>

        <div class="form-group">
            <label for="DropDownList1">Blood Group</label>
            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control">
                <asp:ListItem Value="A+">A+</asp:ListItem>
                <asp:ListItem Value="B+">B+</asp:ListItem>
                <asp:ListItem Value="O+">O+</asp:ListItem>
                <asp:ListItem Value="AB+">AB+</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="form-group">
            <label for="DropDownList2">State</label>
            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged"></asp:DropDownList>
        </div>

        <div class="form-group">
            <label for="DropDownList3">City</label>
            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>

        <div class="form-group row">
            <label for="ph" class="col-sm-2 col-form-label">Phone No.</label>
            <div class="col-sm-10">
                <asp:TextBox ID="ph" runat="server" CssClass="form-control" Placeholder="Enter your phone number"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label for="TextBox4" class="col-sm-2 col-form-label">Email</label>
            <div class="col-sm-10">
                <asp:TextBox ID="TextBox4" runat="server" CssClass="form-control" Placeholder="Enter your email"></asp:TextBox>
            </div>
        </div>

        <div class="form-group row">
            <label class="col-sm-2 col-form-label">Language</label>
            <div class="col-sm-10">
                <asp:CheckBox ID="CheckBox1" runat="server" Text="Telugu" />
                <asp:CheckBox ID="CheckBox2" runat="server" Text="Kannada" />
                <asp:CheckBox ID="CheckBox3" runat="server" Text="Hindi" />
            </div>
        </div>

        <div class="login">
            <p>Already have an account? <a href="UserLogin.aspx">Login</a></p>
        </div>

        <div class="form-group row">
            <div class="col-sm-10 offset-sm-2">
                <asp:Button ID="Button1" runat="server" CssClass="btn btn-secondary" Text="Clear" OnClick="Button1_Click" />
                <asp:Button ID="Button2" runat="server" CssClass="btn btn-primary" Text="Submit" OnClick="Button2_Click1" />
            </div>
        </div>
    </form>
</body>
</html>
