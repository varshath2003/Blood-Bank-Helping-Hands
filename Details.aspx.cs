using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace varshath
{
    public partial class Details : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                get();
            }
        }
        private void get()
        {
            SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=Bloodbank;integrated security=true");
            con.Open();
            string query = "SELECT * FROM userdetails "; // Specify only the columns you need
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    GridView1.DataSource = ds;
                    GridView1.DataBind();
                }
            }
        }
        private string GetStateFromCity(string city)
        {
            string state = string.Empty;
            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true"))
            {
                con.Open();
                string query = "SELECT sid FROM City1 WHERE cname = @city";  // Assuming cname is the column for city name
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@city", city);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    state = reader["sid"].ToString(); // Get the state ID (sid) for the city
                }
                reader.Close();
            }
            return state;
        }

        private void PopulateBloodGroupDropDown(DropDownList ddlBloodGroup)
        {
            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("proc_bloodgroup1", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlBloodGroup.DataSource = dt;
                ddlBloodGroup.DataTextField = "Goupname";
                ddlBloodGroup.DataValueField = "Bid";
                ddlBloodGroup.DataBind();
                ddlBloodGroup.Items.Insert(0, new ListItem("Select Blood Group", "0"));
            }
        }

        private void PopulateCityDropDown(DropDownList ddlCity, string stateId)
        {
            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true"))
            {
                con.Open();
                string query = "SELECT cname FROM City1 WHERE sid = @stateId"; // Filter by state id (sid)
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@stateId", stateId);
                SqlDataReader reader = cmd.ExecuteReader();

                ddlCity.DataSource = reader;
                ddlCity.DataTextField = "cname"; // Assuming cname is the city name
                ddlCity.DataValueField = "cname"; // Assuming cname is used as value as well
                ddlCity.DataBind();
                reader.Close();

                ddlCity.Items.Insert(0, new ListItem("Select City", "0"));
            }
        }
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            get();
            // Rebind the data for the GridView

            DropDownList ddlBloodGroup = (DropDownList)GridView1.Rows[e.NewEditIndex].FindControl("ddlBloodGroup");
            DropDownList ddlCity = (DropDownList)GridView1.Rows[e.NewEditIndex].FindControl("ddlCity");

            // Populate Blood Group DropDownList
            PopulateBloodGroupDropDown(ddlBloodGroup);


            string selectedCity = GridView1.DataKeys[e.NewEditIndex].Values["city"].ToString();

            if (!string.IsNullOrEmpty(selectedCity))
            {
                // Get the state ID based on the selected city
                string selectedState = GetStateFromCity(selectedCity);

                // Populate the City DropDownList based on the state
                // DropDownList ddlCity = (DropDownList)GridView1.Rows[e.NewEditIndex].FindControl("ddlCity");
                PopulateCityDropDown(ddlCity, selectedState);
            }
            else
            {
                // Handle case where city value is not available
                Response.Write("City is null or empty");
            }


        }
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int userid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            //int userid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            // Get the values from the GridView controls
            string username = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("TextBox2")).Text;
            string bloodgroup = ((DropDownList)GridView1.Rows[e.RowIndex].FindControl("ddlBloodGroup")).SelectedItem.ToString();
            string phoneno = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("TextBox4")).Text;
            string email = ((TextBox)GridView1.Rows[e.RowIndex].FindControl("TextBox5")).Text;
            string city = ((DropDownList)GridView1.Rows[e.RowIndex].FindControl("ddlCity")).SelectedValue;
            // Update the record in the database
            if (city == "0" || bloodgroup == "0")
            {
                Response.Write("<script>alert('Please select valid values for city and blood group.');</script>");
                return;
            }
            else
            {
                SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true");
                con.Open();
                string updateQuery = "UPDATE user1 SET username = @username, bloodgroup = @bloodgroup, phoneno = @phoneno, email = @email, city = @city WHERE userid = @userid";
                SqlCommand cmd = new SqlCommand(updateQuery, con);

                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@bloodgroup", bloodgroup);
                cmd.Parameters.AddWithValue("@phoneno", phoneno);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@city", city);
                cmd.Parameters.AddWithValue("@userid", userid);

                cmd.ExecuteNonQuery();
                con.Close();
                Response.Write("<script>alert('Record updated successfully.');</script>");
                GridView1.EditIndex = -1;
                get();
            }
        }
        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            int userid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true"))
            {
                con.Open();
                string deleteQuery = "DELETE FROM user1 WHERE userid = @userid";
                SqlCommand cmd = new SqlCommand(deleteQuery, con);
                cmd.Parameters.AddWithValue("@userid", userid);

                cmd.ExecuteNonQuery();
            }

            // Rebind the data to reflect the deletion
            get();

        


        // Response.Write("<script>alert('Error: " + ex.Message + "');</script>");


    
           }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Response.Write("<script>alert('canceled Done');</script>");
            get();
        }
    }
}


