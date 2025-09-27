<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Awelcome.aspx.cs" Inherits="varshath.Awelcome" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Helping Hands</title>
    
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css" rel="stylesheet">
    <link rel="stylesheet" type="text/css" href="styles.css">
    
    <style>
      body {
    margin: 0;
    font-family: 'Poppins', sans-serif;
    overflow: hidden;
}

/* Top Navigation Bar */
.topnav {
    display: flex;
    justify-content: center;
    align-items: center;
    background: linear-gradient(90deg, rgb(255, 255, 255),#f31919, #ffffff);
    padding: 10px 0;
    position: fixed;
    width: 100%;
    top: 0;
    z-index: 1000;
    box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.3);
}

/* Navigation Links */
.topnav a {
    text-decoration: none;
    color: #ffffff;
    font-size: 1.2rem;
    font-weight: bold;
    margin: 0 20px;
    transition: all 0.3s ease;
    position: relative;
}

/* Hover Effects for Navigation Links */
.topnav a::after {
    content: '';
    position: absolute;
    left: 50%;
    bottom: -5px;
    transform: translateX(-50%);
    width: 0%;
    height: 2px;
    background: #ffffff;
    transition: all 0.3s ease;
}

.topnav a:hover {
    color: #ffd700;
}

.topnav a:hover::after {
    width: 100%;
}

/* Full-Screen Background Image */
.full-screen-image {
    width: 100%;
    height: 100vh;
    object-fit: cover;
    position: absolute;
    z-index: -1;
    filter: brightness(70%) blur(0px); /* Slight darkening and blur for text clarity */
}

/* Responsive Design */
@media (max-width: 768px) {
    .topnav a {
        font-size: 1rem;
        margin: 0 10px;
    }
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg navbar-light topnav">
            <div class="container">
                <h2 class="navbar-brand mx-auto">Helping Hands</h2>
                <div class="collapse navbar-collapse justify-content-center">
                    <ul class="navbar-nav">
                        <li class="nav-item">
                            <a class="nav-link" href="Homepage.aspx">Home</a>
                        </li>
                        <li class="nav-item">
                            <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/Details.aspx" CssClass="nav-link">Details</asp:LinkButton>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="Search.aspx">Search</a>
                        </li>
                        <li class="nav-item">
                       <a class="nav-link" href="logout1.aspx">Logout</a>
                      </li>
                    </ul>
                </div>
            </div>
        </nav>
        <img class="full-screen-image" src="https://wallpapercave.com/wp/wp7898578.jpg" alt="Background image"/>
    </form>
    <script src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.5.4/dist/umd/popper.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
</body>
</html>