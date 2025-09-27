<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserLogin.aspx.cs" Inherits="varshath.UserLogin" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Secure User Login</title>
    <link href="https://unpkg.com/boxicons@2.1.4/css/boxicons.min.css" rel="stylesheet" />
    <style>
        /* Slide-in Animation */
        @keyframes slideIn {
            0% {
                transform: translateY(-100%);
                opacity: 0;
            }
            100% {
                transform: translateY(0);
                opacity: 1;
            }
        }

        /* Blinking Animation */
        @keyframes blink {
            0% { opacity: 1; }
            50% { opacity: 0.5; }
            100% { opacity: 1; }
        }

        body {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            background: url('images/o.jpg') no-repeat center center / cover;
        }

        form {
            border: 2px solid #660066;
            padding: 30px 40px;
            border-radius: 10px;
            background: rgba(255, 255, 255, 0.8);
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            backdrop-filter: blur(10px);
            animation: slideIn 1.5s ease-out; /* Apply slide-in animation to the form */
        }

        .input-box {
            margin-bottom: 15px;
            color: black;
        }

        .input-control {
            width: 100%;
            padding: 10px;
            font-size: 1rem;
            border: 1px solid #ccc;
            border-radius: 5px;
            margin-top: 5px;
        }

        .input-control:focus {
            border-color: #660066;
            box-shadow: 0 0 5px rgba(102, 0, 102, 0.5);
            outline: none;
        }

        .btn-login {
            width: 48%;
            height: 40px;
            margin-top: 15px;
            font-size: 1rem;
            border: none;
            border-radius: 5px;
            cursor: pointer;
        }

        .btn-login.login {
            background-color: lime;
        }

        .btn-login.clear {
            background-color: red;
        }

        .btn-login:hover {
            background: linear-gradient(90deg, #ff6ec4, #7873f5, #42e695);
            color: #fff;
            box-shadow: 0 0 10px #ff6ec4, 0 0 20px #7873f5, 0 0 30px #42e695;
        }

@keyframes drip {
    0%, 100% {
        transform: scaleY(1) translateY(0);
        opacity: 2;
    }
    50% {
        transform: scaleY(1.5) translateY(10px);
        opacity: 0.8;
    }
}

h2 {
    font-size: 3rem;
    text-align: center;
    color: #8B0000; 
    text-transform: uppercase;
    font-weight: bold;
    position: relative;
    text-shadow: 
        0 0 5px #8B0000,
        0 0 10px #8B0000,
        0 0 15px #FF0000;
    letter-spacing: 3px;
    animation: bloodDrip 2s infinite;
}
h2::after {
    content: '';
    position: absolute;
    top: 100%;
    left: 50%;
    width: 5px;
    height: 20px;
    background: linear-gradient(to bottom, #8B0000, #FF0000);
    border-radius: 50%;
    animation: drip 1.5s infinite ease-in-out;
    transform-origin: top;
}

        .cra p {
            text-align: center;
            margin-top: 10px;
            font-size: 1rem;
        }

        .cra a {
            color: #660066;
            text-decoration: none;
            font-weight: bold;
        }

        /* Spinner Styling */
        .spinner-overlay {
           position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.5); /* Semi-transparent background */
            display: none; /* Hidden by default */
            flex-direction: column;
            align-items: center;
            justify-content: center;
            z-index: 1000;
        }

        .spinner {
            width: 50px;
            height: 50px;
            border: 5px solid #f3f3f3;
            border-top: 5px solid #660066;
            border-radius: 50%;
            animation: spin 1s linear infinite;
        }

        @keyframes spin {
            0% {
                transform: rotate(0deg);
            }
            100% {
                transform: rotate(360deg);
            }
        }
        .loading-text {
            margin-top: 15px;
            color: #fff;
            font-size: 18px;
            font-family: Arial, sans-serif;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <h2>User Login</h2>
        <div class="input-box">
            <i class="bx bxs-user"></i>
            <asp:Label ID="Label1" runat="server" Text="Username"></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server" CssClass="input-control" Placeholder="Enter username"></asp:TextBox>
        </div>
        <div class="input-box">
            <i class="bx bxs-lock"></i>
            <asp:Label ID="Label2" runat="server" Text=""></asp:Label>
            <asp:TextBox ID="TextBox2" runat="server" CssClass="input-control" TextMode="Password" Placeholder="Enter password"></asp:TextBox>
        </div>
        <div class="cra">
            <p>Create Account ? <a href="Register.aspx">Register</a></p>
        </div>
         <div class="forgot">
     &nbsp;&nbsp;&nbsp; <a href="forgot.aspx">Forgot password</a>
 </div>
        <div>
            <asp:Button ID="Button1" runat="server" Text="Login" CssClass="btn-login login" OnClientClick="showSpinner()" OnClick="Button1_Click" />
            <asp:Button ID="Button2" runat="server" Text="Clear" CssClass="btn-login clear" OnClick="Button2_Click" />
        </div>
    </form>
    <div id="spinnerOverlay" class="spinner-overlay">
        <div class="spinner"></div>
         <div class="loading-text">Loading...</div>
    </div>

    <script>
        function showSpinner() {
            document.getElementById("spinnerOverlay").style.display = "flex";
        }
    </script>
</body>
</html>
