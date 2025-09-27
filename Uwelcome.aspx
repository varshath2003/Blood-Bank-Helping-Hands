<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Uwelcome.aspx" Inherits="varshath.Uwelcome" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Welcome Page</title>
    <style>
        /* General Body Styling */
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
    background: linear-gradient(90deg, #ff6ec4, #7873f5, #42e695);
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
    filter: brightness(70%) blur(1px); /* Slight darkening and blur for text clarity */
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
    
    <nav>
        <div class="topnav">
            <a href="Homepage.aspx" title="Go to Homepage">Home</a>
            <a href="Update1.aspx" title="Update your details">Update</a>
            <a href="Search.aspx" title="Search records">Search</a>
            <a href="logout1.aspx" title="Search records">Logout</a>
        </div>
    </nav>
    <form id="form1" runat="server">
        <img class="full-screen-image" src="https://images.pexels.com/photos/5340267/pexels-photo-5340267.jpeg?auto=compress&cs=tinysrgb&w=1260&h=750&dpr=1" alt="Background image"/>
    </form>
</body>
</html>
