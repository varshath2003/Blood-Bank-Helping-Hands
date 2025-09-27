using System;
using System.Data.SqlClient;
using System.Web.UI;

namespace varshath
{
    public partial class UserLogin : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label1.Text = string.Empty; 
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string username = TextBox1.Text.Trim();
            string password = TextBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Label1.Text = "Please enter both username and password.";
                Label1.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=Bloodbank;integrated security=true"))
                {
                    string query = "SELECT UserID FROM user1 WHERE UserName = @UserName AND Password = @Password";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@UserName", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        cn.Open();
                        object userId = cmd.ExecuteScalar();

                        if (userId != null)
                        {
                            Session["UserID"] = userId.ToString();
                            Session["UserName"] = username; 
                            Response.Redirect("Uwelcome.aspx");
                        }
                        else
                        {
                            Label1.Text = "Invalid username or password.";
                            Label1.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Label1.Text = "An error occurred. Please contact support.";
                
            }
        }



        protected void Button2_Click(object sender, EventArgs e)
        {
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;
            Label1.Text = string.Empty;
            Label2.Text = string.Empty;
        }
    }
}
