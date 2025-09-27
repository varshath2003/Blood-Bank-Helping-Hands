<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="logout1.aspx.cs" Inherits="varshath.logout1" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<head runat="server">
    <title>Logout</title>
     <link href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.0/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        /* General body styling */
        body {
           height: 100vh;
            margin: 0;
            font-family: 'Arial', sans-serif;
            display: flex;
            justify-content: center;
            align-items:center;
            background: linear-gradient(120deg, #f44336, #d32f2f);
            overflow: hidden;
            color: #fff;

        }

        /* Message box styling */
        .message-box {
            text-align: center;
            background: rgba(255, 255, 255, 0.1);
            padding: 30px;
            border-radius: 15px;
            box-shadow: 0 8px 20px rgba(0, 0, 0, 0.3);
            animation: fadeIn 1s ease, slideUp 1s ease;
        }

        /* Heading styling */
        .message-box h2 {
            font-size: 36px;
            margin-bottom: 20px;
            font-weight: 700;
            color: #ffd700;
               }

         @keyframes fadeIn {
            from {
                opacity: 0;
            }
            to {
                opacity: 1;
            }
        }

        @keyframes slideUp {
            from {
                transform: translateY(20px);
            }
            to {
                transform: translateY(0);
            }
        }

        /* Paragraph styling */
        .message-box p {
           font-size: 18px;
            margin-bottom: 30px;
            color: #fff;
        }

        /* Button styling */
        .message-box a {
            display: inline-block;
            background: #fff;
            color: #f44336;
            font-size: 16px;
            font-weight: 500;
            text-decoration: none;
            padding: 12px 25px;
            border-radius: 25px;
            margin: 10px;
            transition: all 0.3s ease;
            box-shadow: 0 4px 10px rgba(255, 255, 255, 0.3);
        }

        .message-box a:hover {
            background: #f44336;
            color: #fff;
            transform: scale(1.1);
            box-shadow: 0 6px 15px rgba(255, 0, 0, 0.5);
        }
         body::before {
            content: "";
            position: absolute;
            top: -50%;
            left: -50%;
            width: 200%;
            height: 200%;
            background: radial-gradient(circle, rgba(255, 255, 255, 0.2), transparent);
            animation: rotateBackground 10s infinite linear;
            z-index: -1;
        }
          @keyframes rotateBackground {
            from {
                transform: rotate(0deg);
            }
            to {
                transform: rotate(360deg);
            }
        }
          .blood-icon {
            font-size: 50px;
            color: #fff;
            animation: pulse 2s infinite;
        }

        @keyframes pulse {
            0%, 100% {
                transform: scale(1);
                opacity: 1;
            }
            50% {
                transform: scale(1.2);
                opacity: 0.8;
            }
        }
        @keyframes fadeInScale {
            0% {
                opacity: 0;
                transform: scale(0.8);
            }
            100% {
                opacity: 1;
                transform: scale(1);
            }
        }

        @keyframes glow {
            from {
                box-shadow: 0 0 10px rgba(255, 255, 255, 0.5);
            }
            to {
                box-shadow: 0 0 20px rgba(255, 255, 255, 0.8);
            }
        }

        .logout-icon {
            font-size: 4rem;
            margin-bottom: 20px;
            animation: bounce 2s infinite;
        }

        @keyframes bounce {
            0%, 100% {
                transform: translateY(0);
            }
            50% {
                transform: translateY(-10px);
            }
        }
         .username {
            color: #fff; 
            background: linear-gradient(135deg, #ff7e5f, #feb47b); 
            padding: 15px 30px;
            border-radius: 8px;
            font-size: 1.5rem; 
            font-weight: bold;
            text-align: center;
            box-shadow: 0px 4px 10px rgba(0, 0, 0, 0.25); 
            transition: transform 0.3s ease-in-out, box-shadow 0.3s ease-in-out;
        }

        .username:hover {
            transform: scale(1.05); 
            box-shadow: 0px 8px 20px rgba(0, 0, 0, 0.35);
        }
        .matter {
            font-size: 2rem;
            font-weight: bold;
            letter-spacing: 2px; 
            overflow: hidden;
            white-space: nowrap;
            border-right: 4px solid rgba(255, 255, 255, 0.75);
            width: 0;
            color: linear-gradient(#90deg, #ff6b6b, #f8d800);
            background: -webkit-linear-gradient(90deg, #ff6b6b, #f8d800);
            -webkit-background-clip: text;
            -webkit-text-fill-color: #2e2b2b; 
            animation: typing 4s steps(35, end), blink 0.8s step-end infinite;
            font-style:italic;
        }

      
        @keyframes typing {
            from {
                width: 0;
            }
            to {
                width: 50ch; 
            }
        }

       
        @keyframes blink {
            from {
                border-right-color: rgba(255, 255, 255, 0.75);
            }
            to {
                border-right-color: transparent;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="message-box"> 
             <div class="blood-icon">💉</div>
             <h2>THANK YOU VISIT AGAIN !</h2>
             <div class="username">
            <asp:Label ID="UsernameLabel" runat="server"></asp:Label> 
                </div>
             <div class="logout-icon">👋</div>
            <p class="matter">THANK YOU...GIVE BLOOD SAVE LIFE</p>
           <a href="UserLogin.aspx">Click to Login</a>
            <a href="Homepage.aspx">Click to Home</a>
        </div>
    </form>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.0/js/bootstrap.bundle.min.js"></script>
</body>
</html>
