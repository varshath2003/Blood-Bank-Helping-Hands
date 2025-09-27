<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Update1.aspx.cs" Inherits="varshath.Updare" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        
body {
    font-family: Arial, sans-serif;
    margin: 0;
    padding: 0;
    background-color: #f8f9fa;
    background-image:url('images/p.jpg');
}

/* GridView container styling */
form {
    display: flex;
    justify-content: center;
    align-items: center;
    padding: 20px;
}

/* GridView styling */
.auto-style1 {
    width: 80%;
    margin-top: 50px;
    border-collapse: collapse;
    border: 1px solid #ddd;
    border-radius: 8px;
    background-color: #fff;
}

/* GridView alternating row styling */
.GridView1 AlternatingRowStyle {
    background-color: #f2f2f2;
}

/* Header style for GridView */
.GridView1 th {
    background-color: #1C5E55;
    color: #fff;
    font-weight: bold;
    text-align: center;
    padding: 10px;
}

/* Row style for GridView */
.GridView1 td {
    padding: 10px;
    text-align: center;
    background-color: #E3EAEB;
    color: #333;
}

/* Edit Row Styling */
.GridView1 .edit-row {
    background-color: #7C6F57;
    color: #fff;
}

/* Selected Row Style */
.GridView1 .selected-row {
    background-color: #C5BBAF;
    font-weight: bold;
}

/* Cell sorting styling */
.GridView1 .sorted-ascending-cell {
    background-color: #F8FAFA;
}

.GridView1 .sorted-descending-cell {
    background-color: #D4DFE1;
}

/* Edit item styling for GridView */
.GridView1 .edit-item {
    background-color: #fff;
    padding: 10px;
    text-align: center;
}

/* DropDown styling in GridView */
.GridView1 select {
    width: 100%;
    padding: 8px 12px;
    border: 1px solid #ccc;
    border-radius: 4px;
}

/* Label styling in GridView */
.GridView1 label {
    display: inline-block;
    padding: 6px 12px;
    color: #333;
}

/* Footer style for GridView */
.GridView1 .footer-style {
    background-color: #1C5E55;
    color: #fff;
    font-weight: bold;
    text-align: center;
}

/* Header Style for GridView */
.GridView1 .header-style {
    background-color: #1C5E55;
    color: #fff;
    font-weight: bold;
    text-align: center;
}

/* Pager style */
.GridView1 .pager-style {
    background-color: #666666;
    color: white;
    text-align: center;
    padding: 5px;
}

/* Hover effect for GridView rows */
.GridView1 tr:hover {
    background-color: #ddd;
}

/* GridView styling for responsiveness */
@media (max-width: 768px) {
    .auto-style1 {
        width: 100%;
        margin-top: 20px;
    }

    .GridView1 td, .GridView1 th {
        padding: 6px;
    }

    .GridView1 select, .GridView1 input {
        width: 100%;
    }
}

        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
        </div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="auto-style1" AutoGenerateEditButton="True" OnRowEditing="GridView1_RowEditing" OnRowUpdating="GridView1_RowUpdating" DataKeyNames="userid,city" OnRowCancelingEdit="GridView1_RowCancelingEdit" CellPadding="4" ForeColor="#333333" GridLines="None">
            <AlternatingRowStyle BackColor="White" />
            <Columns>
                <asp:TemplateField HeaderText="uid">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("userid") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label1" runat="server" Text='<%# Bind("userid") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="uname">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("username") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label2" runat="server" Text='<%# Bind("username") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField HeaderText="Blood Group" SortExpression="bloodgroup">
            <ItemTemplate>
                <%# Eval("bloodgroup") %>
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlBloodGroup" runat="server">
                    
                </asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>
                <asp:TemplateField HeaderText="phno">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("phoneno") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label4" runat="server" Text='<%# Bind("phoneno") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="email">
                    <EditItemTemplate>
                        <asp:TextBox ID="TextBox5" runat="server" Text='<%# Bind("Email") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="Label5" runat="server" Text='<%# Bind("Email") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="City" SortExpression="city">
            <ItemTemplate>
               <asp:Label ID="lblCity" runat="server" Text='<%# Eval("city") %>'  />
            </ItemTemplate>
            <EditItemTemplate>
                <asp:DropDownList ID="ddlCity" runat="server">
               
                </asp:DropDownList>
            </EditItemTemplate>
        </asp:TemplateField>
            </Columns>
            <EditRowStyle BackColor="#7C6F57" />
            <FooterStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <HeaderStyle BackColor="#1C5E55" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#666666" ForeColor="White" HorizontalAlign="Center" />
            <RowStyle BackColor="#E3EAEB" />
            <SelectedRowStyle BackColor="#C5BBAF" Font-Bold="True" ForeColor="#333333" />
            <SortedAscendingCellStyle BackColor="#F8FAFA" />
            <SortedAscendingHeaderStyle BackColor="#246B61" />
            <SortedDescendingCellStyle BackColor="#D4DFE1" />
            <SortedDescendingHeaderStyle BackColor="#15524A" />
        </asp:GridView>
    </form>
</body>
</html>
