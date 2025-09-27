using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace YourNamespace
{
    public partial class ContactUs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string message = txtMessage.Text.Trim();

            // Validate inputs
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message))
            {
                lblMessage.Text = "All fields are required.";
                lblMessage.CssClass = "text-danger";
                return;
            }
            try
            {
                SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=Bloodbank;integrated security=true");
                
                    con.Open();

                    string query = @"INSERT INTO ContactMessages (Name, Email, Subject, Message)VALUES (@Name, @Email, @Subject, @Message)";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Subject", subject);
                    cmd.Parameters.AddWithValue("@Message", message);

                    cmd.ExecuteNonQuery();

                }

                lblMessage.Text = "Thank you for contacting us! Your message has been submitted successfully.";
                lblMessage.CssClass = "text-success";

                // Clear the fields
                txtName.Text = "";
                txtEmail.Text = "";
                txtSubject.Text = "";
                txtMessage.Text = "";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "An error occurred while saving your message. Please try again later.";
                lblMessage.CssClass = "text-danger";
                // Log the exception (optional)
                Console.WriteLine(ex.Message);
            }
        }
    }
}
