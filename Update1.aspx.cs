using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace varshath
{
    public partial class Updare : System.Web.UI.Page
    {
        private void get()
        {
            using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true"))
            {
                string userId = Session["userId"].ToString();
                con.Open();
                string aa = "SELECT * FROM user1 WHERE UserID = @UserID";
                using (SqlCommand cmd = new SqlCommand(aa, con))
                {

                    cmd.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userId;
                    //cmd.Parameters.AddWithValue("@UserID", userId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    GridView1.DataSource = dt;
                    GridView1.DataBind();

                }
            }
        }
                 protected  void Page_Load(object sender, EventArgs e)
            {
            if (!IsPostBack)
            {
                get();
            }
            //    if (Session["UserID"] == null)
            //    {
            //    Response.Redirect("ADlogin.aspx");
            //}
            //    else
            //    {
            //      get();
            //    }
            if (Session["userId"] == null)
            {
                // Redirect to admin page
                Response.Redirect("~/AdminPage.aspx"); // Update the path to your admin page
            }

            if (!IsPostBack)
            {
                load(); // Load data only if the page is not being loaded due to a postback
            }
        }
        protected void load()
        {
            try
            {
                // Ensure Session["userId"] is not null
                if (Session["userId"] == null)
                {
                    throw new Exception("Session expired or user is not logged in.");
                }

                string userId = Session["userId"].ToString();

                using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true"))
                {
                    con.Open();
                    string query = "SELECT * FROM user1 WHERE userid = @userId";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                // Bind the data to the GridView or process it as needed
                                // Example:
                                GridView1.DataSource = dr;
                                GridView1.DataBind();
                            }
                            else
                            {
                                // Handle the case where no data is returned
                                Response.Write("No data found for the provided user ID.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error and redirect to the admin page
                Response.Redirect("~/AdminPage.aspx"); // Update the path as needed
            }
        }
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
            {

            }

            protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
            {


                GridView1.EditIndex = e.NewEditIndex;
                get();  // Rebind the data for the GridView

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
                if (string.IsNullOrEmpty(state))
                {
                    Response.Write("<script>alert('State not found for the selected city.');</script>");
                }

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
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                // Get the userid (primary key) for the row being updated
                int userid = Convert.ToInt32(GridView1.DataKeys[e.RowIndex]?.Values["userid"]);

                // Retrieve updated values from the GridView controls
                GridViewRow row = GridView1.Rows[e.RowIndex];

                TextBox txtUsername = row.FindControl("TextBox2") as TextBox;
                DropDownList ddlBloodGroup = row.FindControl("ddlBloodGroup") as DropDownList;
                TextBox txtPhoneNo = row.FindControl("TextBox4") as TextBox;
                TextBox txtEmail = row.FindControl("TextBox5") as TextBox;
                DropDownList ddlCity = row.FindControl("ddlCity") as DropDownList;

                if (txtUsername == null || ddlBloodGroup == null || txtPhoneNo == null || txtEmail == null || ddlCity == null)
                {
                    throw new Exception("One or more controls were not found. Ensure control IDs in the code match those in the GridView.");
                }

                string username = txtUsername.Text;
                string bloodgroup = ddlBloodGroup.SelectedItem?.Text;
                string phoneno = txtPhoneNo.Text;
                string email = txtEmail.Text;
                string city = ddlCity.SelectedValue;
               // Session["userId"] = userIdFrombloodbank;
                // Update the record in the database
                using (SqlConnection con = new SqlConnection("data source=DESKTOP-G412064\\SQLEXPRESS;database=bloodbank;integrated security=true"))
                {
                    con.Open();
                    string updateQuery = @"UPDATE user1 
                                   SET username = @username, 
                                       bloodgroup = @bloodgroup, 
                                       phoneno = @phoneno, 
                                       email = @email, 
                                       city = @city 
                                   WHERE userid = @userid";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@bloodgroup", bloodgroup);
                        cmd.Parameters.AddWithValue("@phoneno", phoneno);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@city", city);
                        cmd.Parameters.AddWithValue("@userid", userid);

                        // Execute the update command
                        cmd.ExecuteNonQuery();
                    }
                }

                // Reset edit index and refresh GridView to show updated data
                GridView1.EditIndex = -1;
                get();
            }
            catch (Exception ex)
            {
                // Handle the exception (log it or display an error message)
                Response.Write($"Error: {ex.Message}");
            }
        }


        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
            {
                // Set EditIndex to -1 to cancel edit mode
                GridView1.EditIndex = -1;

                // Rebind the data to refresh the GridView and exit edit mode
                get();
            }
        }
    }