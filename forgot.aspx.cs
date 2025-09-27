using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace varshath
{
    public partial class forgot: Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void BtnUpdatePassword_Click(object sender, EventArgs e)
        {
            // Retrieve user input
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmNewPassword = txtConfirmPassword.Text.Trim();

            // Validate inputs
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
            {
                lblMessage.Text = "Username and Email are required.";
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                lblMessage.Text = "Invalid email format.";
                return;
            }

            if (!Regex.IsMatch(newPassword, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{8,}$"))
            {
                lblMessage.Text = "Password must be at least 8 characters long and include an uppercase letter, a number, and a special character.";
                return;
            }

            if (newPassword != confirmNewPassword)
            {
                lblMessage.Text = "Passwords do not match.";
                return;
            }

            try
            {
                // Connect to the database
                using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=Bloodbank; integrated security=true"))
                {
                    con.Open();

                    // Check if the user exists
                    string checkQuery = "SELECT COUNT(*) FROM user1 WHERE username = @username AND Email = @Email";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@username", username);
                    checkCmd.Parameters.AddWithValue("@Email", email);

                    int userExists = (int)checkCmd.ExecuteScalar();

                    if (userExists == 1)
                    {
                        // Update the password
                        string updateQuery = "UPDATE user1 SET Password = @Password, confirmpassword = @Password WHERE username = @username AND Email = @Email";
                        SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                        updateCmd.Parameters.AddWithValue("@Password", newPassword);
                        updateCmd.Parameters.AddWithValue("@username", username);
                        updateCmd.Parameters.AddWithValue("@Email", email);

                        updateCmd.ExecuteNonQuery();

                        // Success message
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('Password updated successfully.');", true);
                        Response.Redirect("UserLogin.aspx");
                      //  lblMessage.Text = "Password updated successfully.";

                        // Optional: Log the password reset action
                        string auditQuery = "INSERT INTO AuditLog (Action, UserID) VALUES ('Password Reset', (SELECT UserID FROM user1 WHERE username = @username AND Email = @Email))";
                        SqlCommand auditCmd = new SqlCommand(auditQuery, con);
                        auditCmd.Parameters.AddWithValue("@username", username);
                        auditCmd.Parameters.AddWithValue("@Email", email);
                        auditCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        lblMessage.Text = "Invalid username or email.";
                    }
                }
            }
            catch (SqlException ex)
            {
                lblMessage.Text = $"Database error: {ex.Message}";
            }
            catch (Exception ex)
            {
                lblMessage.Text = $"An unexpected error occurred: {ex.Message}";
            }
        }
    }
}
