<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="logout.aspx.cs" Inherits="varshath.logout" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Logout</title>
    
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0-alpha3/dist/css/bootstrap.min.css" rel="stylesheet">
        <style>
        
body {
    font-family: 'Poppins', sans-serif;
    margin: 0;
    padding: 0;
    background-color: #121212;
}

.colorful-animation {
    font-size: 3rem;
    font-weight: bold;
    text-transform: uppercase;
    background: linear-gradient(90deg, #ff6ec4, #7873f5, #42e695, #ff9a76);
    background-size: 400% 400%;
    color: transparent;
    background-clip: text;
    -webkit-background-clip: text;
    animation: gradientMove 6s infinite, textGlow 2s infinite;
}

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

@keyframes textGlow {
    0%, 100% {
        text-shadow: 0 0 10px #ff6ec4, 0 0 20px #7873f5, 0 0 30px #42e695, 0 0 40px #ff9a76;
    }
    50% {
        text-shadow: 0 0 20px #ff6ec4, 0 0 30px #7873f5, 0 0 40px #42e695, 0 0 50px #ff9a76;
    }
}

button {
    font-size: 1.2rem;
    padding: 0.7rem 1.5rem;
    border-radius: 30px;
    border: 2px solid #fff;
    transition: all 0.3s ease;
}

button:hover {
    background: linear-gradient(90deg, #ff6ec4, #7873f5, #42e695);
    color: #fff;
    border: none;
    box-shadow: 0 0 10px #ff6ec4, 0 0 20px #7873f5, 0 0 30px #42e695;
}
.text-light {
    color: #f8f9fa; /* Light color, suitable for dark backgrounds */
}

.mt-3 {
    margin-top: 1rem; /* Top margin of 1 rem */
}

/* Optional: Add styles for better alignment and visuals */
.centered-message {
    text-align: center; /* Center align the text */
    font-family: Arial, sans-serif; /* Use a clean, readable font */
    font-size: 1.2rem; /* Adjust font size */
    background-color: #343a40; /* Optional: Dark background for contrast */
    padding: 10px; /* Add some padding for spacing */
    border-radius: 5px; /* Slight rounding of the edges */
}

    </style>
    
</head>
<body class="d-flex justify-content-center align-items-center vh-100 bg-dark">
    <div class="text-center">
        <h1 class="colorful-animation">THANK YOU VISITE AGAIN</h1>
        <p class="  centered-message text-light mt-3">You have been logged out. Redirecting to the homepage...</p>
        <button class="btn btn-outline-light mt-4" onclick="redirect()">Click to Homepage</button>
    </div>
   <script>
      function redirect() {
            window.location.href = "Homepage.aspx"; 
        }
    </script>
</body>
</html>
