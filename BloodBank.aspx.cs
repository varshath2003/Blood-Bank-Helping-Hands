//using System;
//using System.Data;
//using System.Data.SqlClient;
//using System.Web.UI;
//using System.Web.UI.WebControls;
//using System.Windows.Forms;
//namespace varshath
//{
//    public partial class Register : System.Web.UI.Page
//    {
//        protected void Page_Load(object sender, EventArgs e)
//        {

//            if (!IsPostBack)
//            {
//                state(); // Load states when the page is first loaded
//                LoadBloodGroups(); // Load blood groups on page load
//                city();

//            }
//        }


//        public void city()
//        {
//            int sid;


//            if (int.TryParse(DropDownList2.SelectedValue, out sid) && sid != 0) // Check if a valid state is selected
//            {
//                using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412O64\\SQLEXPRESS; database=Bloodbank; integrated security=true"))
//                {
//                    con.Open();
//                    string qq = "SELECT * FROM city1 WHERE sid = @sid";
//                    SqlCommand cmd = new SqlCommand(qq, con);
//                    cmd.Parameters.AddWithValue("@sid", sid);
//                    SqlDataAdapter da = new SqlDataAdapter(cmd);
//                    DataTable dt = new DataTable();
//                    da.Fill(dt);
//                    DropDownList3.DataSource = dt;
//                    DropDownList3.DataTextField = "cname";
//                    DropDownList3.DataValueField = "cid";
//                    DropDownList3.DataBind();
//                    DropDownList3.Items.Insert(0, new ListItem("Select City", "0")); // Add a default item
//                }
//            }
//            else
//            {
//                DropDownList3.Items.Clear(); // Clear cities if no state is selected
//                DropDownList3.Items.Insert(0, new ListItem("Select City", "0"));
//            }
//        }

//        public void state()
//        {
//            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412O64\\SQLEXPRESS; database=Bloodbank; integrated security=true"))
//            {
//                con.Open();
//                string qq = "SELECT * FROM state1";
//                SqlCommand cmd = new SqlCommand(qq, con);
//                SqlDataAdapter da = new SqlDataAdapter(cmd);
//                DataTable dt = new DataTable();
//                da.Fill(dt);
//                DropDownList2.DataSource = dt;
//                DropDownList2.DataTextField = "sname";
//                DropDownList2.DataValueField = "sid";
//                DropDownList2.DataBind();
//                DropDownList2.Items.Insert(0, new ListItem("Select State", "0")); // Add a default item
//            }
//        }
//        private void LoadBloodGroups()
//        {

//            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412O64\\SQLEXPRESS; database=Bloodbank; integrated security=true"))
//            {
//                con.Open();
//                using (SqlCommand cmd = new SqlCommand("proc_bloodgroup1", con))
//                {
//                    SqlDataAdapter da = new SqlDataAdapter(cmd);
//                    DataTable dt = new DataTable();
//                    da.Fill(dt);

//                    DropDownList1.DataSource = dt;
//                    DropDownList1.DataTextField = "Goupname";
//                    DropDownList1.DataValueField = "Bid";
//                    DropDownList1.DataBind();
//                    DropDownList1.Items.Insert(0, new ListItem("Select Groupname", "0"));
//                }
//            }
//        }



//        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
//        {
//            city();
//        }

//        protected void Button2_Click1(object sender, EventArgs e)
//        {
//            string StateId = DropDownList2.SelectedItem.ToString();
//            if (DropDownList2.SelectedValue == "0" || DropDownList3.SelectedValue == "0")
//            {
//                MessageBox.Show("Please select a state and a city.");
//                return;
//            }
//            string CityId = DropDownList3.SelectedItem.ToString(); // Selected city ID
//            string username = TextBox1.Text;
//            if (string.IsNullOrWhiteSpace(username))
//            {
//                MessageBox.Show("Username cannot be empty.");
//                return;
//            }
//            string password = TextBox2.Text;
//            string conpassword = TextBox3.Text;
//            if (!System.Text.RegularExpressions.Regex.IsMatch(TextBox2.Text, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&#])[A-Za-z\d@$!%*?&#]{8,}$"))
//            {
//                MessageBox.Show("Password must be at least 8 characters long and include an uppercase letter, a number, and a special character.");
//                return;
//            }
//            string Email = TextBox4.Text;
//            if (!System.Text.RegularExpressions.Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
//            {
//                MessageBox.Show("Please enter a valid email address.");
//                return;
//            }
//            string Phoneno = ph.Text;
//            if (!System.Text.RegularExpressions.Regex.IsMatch(Phoneno, @"^\d{10}$"))
//            {
//                MessageBox.Show("Please enter a valid 10-digit phone number.");
//                return;
//            }

//            Validate language selection
//            string lang = string.Empty;
//            if (CheckBox1.Checked) lang += CheckBox1.Text + ",";
//            if (CheckBox2.Checked) lang += CheckBox2.Text + ",";
//            if (CheckBox3.Checked) lang += CheckBox3.Text + ",";
//            if (string.IsNullOrEmpty(lang))
//            {
//                MessageBox.Show("Please select a language");
//                return;
//            }

//            Validate gender selection
//            string Gender = string.Empty;
//            if (R1.Checked) Gender = R1.Text;
//            else if (R2.Checked) Gender = R2.Text;
//            else if (R3.Checked) Gender = R3.Text;
//            else
//            {
//                MessageBox.Show("Please select a gender.");
//                return;
//            }
//            if (TextBox2.Text != TextBox3.Text)
//            {
//                MessageBox.Show("Passwords do not match.");
//                return;
//            }
//            if (DropDownList1.SelectedValue == "0")
//            {
//                MessageBox.Show("Please select a blood group.");
//                return;
//            }
//            try
//            {
//                SqlConnection con = new SqlConnection("data source=DESKTOP-G412O64\\SQLEXPRESS;database=Bloodbank;integrated security=true");

//                con.Open();
//                string query = @"INSERT INTO user1 
//                                 (username, Password, confirmpassword, Gender, language, Bloodgroup, Email, Phoneno, state, city) 
//                                  OUTPUT INSERTED.UserID
//                                 VALUES (@username, @Password, @confirmpassword, @Gender, @language, @Bloodgroup, @Email, @Phoneno, @state, @city)";

//                SqlCommand cmd = new SqlCommand(query, con);

//                cmd.Parameters.AddWithValue("@username", username);
//                cmd.Parameters.AddWithValue("@Password", TextBox2.Text);
//                cmd.Parameters.AddWithValue("@confirmpassword", TextBox3.Text);
//                cmd.Parameters.AddWithValue("@Gender", Gender);
//                cmd.Parameters.AddWithValue("@language", lang.TrimEnd(',')); // Remove trailing comma
//                cmd.Parameters.AddWithValue("@Bloodgroup", DropDownList1.SelectedItem.ToString()); // Assume Bloodgroup is the selected item in DropDownList1
//                cmd.Parameters.AddWithValue("@Email", Email);
//                cmd.Parameters.AddWithValue("@Phoneno", Phoneno);
//                cmd.Parameters.AddWithValue("@state", StateId);
//                cmd.Parameters.AddWithValue("@city", CityId);
//                int newUserId = (int)cmd.ExecuteScalar(); // Retrieve the new UserID

//                Insert into AuditLog
//                string auditQuery = "INSERT INTO AuditLog (Action, UserID) VALUES (@Action, @UserID)";
//                SqlCommand auditCmd = new SqlCommand(auditQuery, con);
//                auditCmd.Parameters.AddWithValue("@Action", "User Registration");
//                auditCmd.Parameters.AddWithValue("@UserID", newUserId);
//                auditCmd.ExecuteNonQuery();
//                string emailCheckQuery = "SELECT COUNT(*) FROM user1 WHERE Email = @Email";
//                SqlCommand emailCheckCmd = new SqlCommand(emailCheckQuery, con);
//                emailCheckCmd.Parameters.AddWithValue("@Email", Email);

//                int count = Convert.ToInt32(emailCheckCmd.ExecuteScalar());
//                if (count > 1)
//                {
//                    MessageBox.Show("This email is already registered. Please use a different email.");
//                    return;
//                }
//            }
//            catch (SqlException ex)
//            {
//                MessageBox.Show($"Database Error: {ex.Message}");
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"An unexpected error occurred: {ex.Message}");
//            }

//            ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('REGISTER IS SUCCESSFUL');", true);
//            Response.Redirect("Homepage.aspx");
//        }


//        protected void Button1_Click(object sender, EventArgs e)
//        {
//            TextBox1.Text = "";
//            TextBox2.Text =
//          TextBox2.Text = "";
//            TextBox4.Text = "";
//            TextBox3.Text = "";
//            ph.Text = "";
//            DropDownList1.Text = null;
//            DropDownList2.Text = null;
//            DropDownList3.Text = null;
//            CheckBox1.Checked = false;
//            CheckBox2.Checked = false;
//            CheckBox3.Checked = false;
//            R1.Checked = false;
//            R2.Checked = false;
//            R3.Checked = false;
//        }
//    }
//}