using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace varshath
{
    public partial class login1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string userid = TextBox1.Text.Trim();
            string password = TextBox2.Text.Trim();

            if (string.IsNullOrEmpty(userid) || string.IsNullOrEmpty(password))
            {
                Label1.Text = "Please enter both userid and password.";
                Label1.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                using (SqlConnection cn = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=Bloodbank;integrated security=true"))
                {
                    string query = "SELECT Userid,Password FROM Admin2 WHERE Userid = @UserId AND Password = @Password";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@userid", userid);
                        cmd.Parameters.AddWithValue("@Password", password);

                        cn.Open();
                        object userId = cmd.ExecuteScalar();

                        if (userId != null)
                        {
                            Session["UserID"] = userId.ToString();
                            Session["UserName"] =userId;
                            Response.Redirect("Awelcome.aspx");
                        }
                        else
                        {
                            Label1.Text = "Invalid username or password.";
                            Label1.ForeColor = System.Drawing.Color.Red;
                        }
                    }
                }
            }
            catch (Exception exs)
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