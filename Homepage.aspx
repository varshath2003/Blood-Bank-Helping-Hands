<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Responsive Full-Screen Layout with Slideshow</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@400;600&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/css/bootstrap.min.css">
    <style>
        body, html {
            height: 100%;
            margin: 0;
            font-family: 'Poppins', sans-serif;
        }

        /* Full-Screen Carousel */
        .carousel {
            position: relative;
            width: 100%;
            height: 100vh;
            overflow: hidden;
        }

        .carousel-item img {
            width: 100%;
            height: 100vh;
            object-fit: cover;
        }

        /* Navigation Bar */
        .navbar {
            background: linear-gradient(90deg, #6a11cb, #2575fc);
            box-shadow: 0 4px 15px rgba(0, 0, 0, 0.3);
            border-radius: 8px;
            margin: 10px auto;
            padding: 10px;
            z-index: 1000;
        }

        .navbar-nav .nav-link {
            color: #fff;
            font-size: 18px;
            font-weight: bold;
            margin: 5px;
            transition: all 0.3s ease;
        }

        .navbar-nav .nav-link:hover {
            background: rgba(255, 255, 255, 0.2);
            color: #FFD700;
            transform: scale(1.1);
            box-shadow: 0 0 10px rgba(255, 255, 255, 0.5);
        }

        .navbar-nav .active {
            background-color: #ffffff;
            color: #6a11cb !important;
            font-weight: bold;
        }

        .footer {
            background-color: rgba(0, 0, 0, 0.8);
            color: #fff;
            padding: 20px 0;
            text-align: center;
            position: relative;
            z-index: 1000;
        }

        .footer a {
            color: #FFD700;
            text-decoration: none;
            font-weight: bold;
        }

        .footer a:hover {
            text-decoration: underline;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <!-- Navigation Bar -->
        <nav class="navbar navbar-expand-lg navbar-light">
            <div class="container">
                <a class="navbar-brand text-white font-weight-bold" href="Homepage.aspx">HOME</a>

                <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#navbarNav" aria-controls="navbarNav" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="navbarNav">
                    <ul class="navbar-nav ml-auto">
                        <li class="nav-item">
                            <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="~/Register.aspx" class="nav-link">REGISTER</asp:LinkButton>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="Search.aspx">SEARCH</a>
                        </li>
                        <li class="nav-item dropdown">
                            <a class="nav-link dropdown-toggle" href="#" id="navbarDropdown" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">LOGIN</a>
                            <div class="dropdown-menu" aria-labelledby="navbarDropdown">
                                <a class="dropdown-item" href="UserLogin.aspx">USER LOGIN</a>
                                <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/ADlogin.aspx" class="dropdown-item">ADMIN LOGIN</asp:LinkButton>
                            </div>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="Logout1.aspx">Logout</a>
                        </li>
                    </ul>
                </div>
            </div>
        </nav>

        <!-- Carousel -->
        <div id="carouselExample" class="carousel slide" data-ride="carousel" data-interval="3000">
            <div class="carousel-inner">
                <div class="carousel-item active">
                    <img src="https://wallpapercave.com/wp/wp7897996.jpg" class="d-block w-100" alt="Blood Donation 1" />
                </div>
                <div class="carousel-item">
                    <img src="https://wallpapercave.com/wp/wp7898008.jpg" class="d-block w-100" alt="Blood Donation 2">
                </div>
                <div class="carousel-item">
                    <img src="https://wallpapercave.com/wp/wp4323458.jpg" class="d-block w-100" alt="Blood Donation 3">
                </div>
                <div class="carousel-item">
                    <img src="https://wallpapercave.com/wp/wp4323461.png" class="d-block w-100" alt="Blood Donation 4">
                </div>
            </div>
            <a class="carousel-control-prev" href="#carouselExample" role="button" data-slide="prev">
                <span class="carousel-control-prev-icon" aria-hidden="true"></span>
                <span class="sr-only">Previous</span>
            </a>
            <a class="carousel-control-next" href="#carouselExample" role="button" data-slide="next">
                <span class="carousel-control-next-icon" aria-hidden="true"></span>
                <span class="sr-only">Next</span>
            </a>
        </div>

        <!-- Footer -->
        <div class="footer">
            <p>Have questions? <a href="ContactUs.aspx" class="animated-link">CONTACT US</a></p>
        </div>
    </form>

    <script src="https://code.jquery.com/jquery-3.5.1.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/popper.js@1.16.1/dist/umd/popper.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.5.2/js/bootstrap.min.js"></script>
</body>
</html>
