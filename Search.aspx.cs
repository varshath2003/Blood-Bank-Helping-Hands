using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace varshath
{
    public partial class Search : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                state(); 
                LoadBloodGroups();
            }
        }

        public void state()
        {
            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS; database=Bloodbank; integrated security=true"))
            {
                con.Open();
                string qq = "SELECT * FROM state1";
                SqlCommand cmd = new SqlCommand(qq, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                DropDownList2.DataSource = dt;
                DropDownList2.DataTextField = "sname";
                DropDownList2.DataValueField = "sid";
                DropDownList2.DataBind();
                DropDownList2.Items.Insert(0, new ListItem("Select State", "0")); // Add a default item
            }
        }

        public void city()
        {
            int sid;
            if (int.TryParse(DropDownList2.SelectedValue, out sid) && sid != 0) // Check if a valid state is selected
            {
                using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS; database=Bloodbank; integrated security=true"))
                {
                    con.Open();
                    string qq = "SELECT * FROM city1 WHERE sid = @sid";
                    SqlCommand cmd = new SqlCommand(qq, con);
                    cmd.Parameters.AddWithValue("@sid", sid);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DropDownList3.DataSource = dt;
                    DropDownList3.DataTextField = "cname";
                    DropDownList3.DataValueField = "cid";
                    DropDownList3.DataBind();
                    DropDownList3.Items.Insert(0, new ListItem("Select City", "0")); // Add a default item
                }
            }
            else
            {

                //DropDownList1.Items.Clear();
                //DropDownList2.Items.Clear();
                DropDownList3.Items.Clear(); // Clear cities if no state is selected
                DropDownList3.Items.Insert(0, new ListItem("Select City", "0"));
                LabelMessage.Text = "Please select a valid state to load cities."; // Add a message
                LabelMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {
            city(); // Populate cities based on selected state
        }

        private void LoadBloodGroups()
        {
            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS; database=Bloodbank; integrated security=true"))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("proc_bloodgroup1", con))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    DropDownList1.DataSource = dt;
                    DropDownList1.DataTextField = "Goupname";
                    DropDownList1.DataValueField = "Bid";
                    DropDownList1.DataBind();
                    DropDownList1.Items.Insert(0, new ListItem("Select Groupname", "0"));
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string bloodgroup = DropDownList1.SelectedItem.Text;
            string state = DropDownList2.SelectedItem.Text;
            string city = DropDownList3.SelectedItem.Text;

            if (bloodgroup == "Select Groupname" || state == "Select State" || city == "Select City")
            {
                LabelMessage.Text = "Please select valid Blood Group, State, and City.";
                LabelMessage.ForeColor = System.Drawing.Color.Red;
                GridView1.DataSource = null;
                GridView1.DataBind();
                return;
            }

            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS; database=Bloodbank; integrated security=true"))
            {
                con.Open();
                string query = "SELECT userid, username, Bloodgroup, phoneno, Email, city FROM user1 WHERE bloodgroup = @Bloodgroup AND state = @state AND city = @city";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Bloodgroup", bloodgroup);
                cmd.Parameters.AddWithValue("@state", state);
                cmd.Parameters.AddWithValue("@city", city);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    GridView1.DataSource = dt;
                    GridView1.DataBind();
                    LabelMessage.Text = $"{dt.Rows.Count} results found.";
                    LabelMessage.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();
                    LabelMessage.Text = "No records found for the selected criteria.";
                    LabelMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
    }
}
