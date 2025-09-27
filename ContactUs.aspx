<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ContactUs.aspx.cs" Inherits="YourNamespace.ContactUs" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Contact Us</title>
    <!-- Bootstrap CSS -->
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css">
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f4f4f9;
        }

        .contact-header {
            background: linear-gradient(90deg, #007bff, #00c851);
            color: white;
            text-align: center;
            padding: 30px 20px;
        }

        .contact-header h1 {
            font-size: 2.5rem;
        }

        .form-container {
            margin: 40px auto;
            background-color: white;
            padding: 30px 20px;
            border-radius: 8px;
            box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.1);
        }

        .btn-primary {
            background-color: #007bff;
            border: none;
        }

        .btn-primary:hover {
            background-color: #00c851;
            border: none;
        }
    </style>
</head>
<body>
    <!-- Header Section -->
    <div class="contact-header">
        <h1>Contact Us</h1>
        <p>We'd love to hear from you! Please fill out the form below.</p>
    </div>

    <!-- Contact Form Section -->
    <div class="container form-container">
        <h3 class="text-center">Send Us a Message</h3>
        <asp:Label ID="lblMessage" runat="server" CssClass="text-success"></asp:Label>
        <form id="form1" runat="server">
            <div class="form-group">
                <label for="txtName">Your Name</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" Placeholder="Enter your name"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtEmail">Your Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Placeholder="Enter your email"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtSubject">Subject</label>
                <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" Placeholder="Subject"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtMessage">Your Message</label>
                <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-control" Placeholder="Type your message here..."></asp:TextBox>
            </div>
            <asp:Button ID="btnSubmit" runat="server" Text="Send Message" CssClass="btn btn-primary btn-block" OnClick="btnSubmit_Click" />
        </form>
    </div>

    <!-- Footer -->
    <footer class="text-center mt-5">
        <p>© 2024 Your Company. All Rights Reserved.</p>
    </footer>

    <!-- Bootstrap JS -->
    <script src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.9.3/dist/umd/popper.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
</body>
</html>
