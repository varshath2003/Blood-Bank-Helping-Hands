<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Search.aspx.cs" Inherits="varshath.Search" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" type="text/css" href="styles.css" />
    <title>Search Page</title>
    <style>
        /* General body styling */
        body {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            margin: 0;
            background: url('images/g.jpg') no-repeat;
            background-size: cover;
            background-position: center;
            font-family: Arial, sans-serif;
        }
        /* Form container styling */
        .form-container {
            background-color: transparent;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            width: 400px;
        }
        /* Form group styling */
        .form-group {
            margin-bottom: 20px;
        }
        /* Label styling */
        .form-label {
            display: block;
            font-weight: bold;
            color: #333;
            margin-bottom: 8px;
        }
        /* DropDownList and Button styling */
        .form-control {
            width: 100%;
            padding: 8px 12px;
            border: 1px solid #ced4da;
            border-radius: 4px;
            font-size: 16px;
            color: #495057;
        }
        .form-control:focus {
            border-color: #80bdff;
            box-shadow: 0 0 5px rgba(0, 123, 255, 0.25);
        }
        .search-btn {
            width: 100%;
            background-color: #007bff;
            color: #fff;
            border: none;
            padding: 10px 15px;
            font-size: 16px;
            font-weight: bold;
            border-radius: 4px;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }
        .search-btn:hover {
            background-color: #0056b3;
        }
        /* GridView styling */
        .results-grid {
            margin-top: 30px;
            width: 100%;
        }
        .table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 20px;
            backdrop-filter: blur(10px); /* Blur effect */
            -webkit-backdrop-filter: blur(10px); /* Support for Safari */
        }
        .table-bordered {
            border: 1px solid rgba(255, 255, 255, 0.2); /* Subtle border */
            background: rgba(255, 255, 255, 0.1); /* Transparent background */
        }
        .table-bordered th,
        .table-bordered td {
            border: 1px solid rgba(255, 255, 255, 0.2); /* Subtle border for cells */
            padding: 8px;
            text-align: left;
            color: #333; /* Text color */
        }
        .table-bordered th {
            background-color: rgba(0, 123, 255, 0.8); /* Semi-transparent header */
            color: white;
            text-align: center;
            font-weight: bold;
        }
        .table-bordered td {
            color: #333;
        }
        .table-bordered tr:hover {
            background-color: rgba(0, 123, 255, 0.2); /* Hover effect */
        }
        /* Responsive styling */
        @media (max-width: 768px) {
            .results-grid {
                width: 100%;
                overflow-x: auto;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" class="form-container">
        <div>
            <asp:Label ID="LabelMessage" runat="server"></asp:Label>
        </div>
        <div class="form-group">
            <label for="DropDownList1" class="form-label">Bloodgroup</label>
            <asp:DropDownList ID="DropDownList1" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
        <div class="form-group">
            <label for="DropDownList2" class="form-label">State</label>
            <asp:DropDownList ID="DropDownList2" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged"></asp:DropDownList>
        </div>
        <div class="form-group">
            <label for="DropDownList3" class="form-label">City</label>
            <asp:DropDownList ID="DropDownList3" runat="server" CssClass="form-control"></asp:DropDownList>
        </div>
        <div class="form-group">
            <asp:Button ID="Button1" runat="server" CssClass="btn btn-primary search-btn" OnClick="Button1_Click" Text="Search" />
        </div>
        <div class="results-grid">
            <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="userid" HeaderText="User ID" />
                    <asp:BoundField DataField="username" HeaderText="Username" />
                    <asp:BoundField DataField="Bloodgroup" HeaderText="Blood Group" />
                    <asp:BoundField DataField="phoneno" HeaderText="Phone Number" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="city" HeaderText="City" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
