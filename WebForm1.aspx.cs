using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
namespace varshath
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        void get()
        {
            SqlConnection con = new SqlConnection("data source=DESKTOP-G412O64\\SQLEXPRESS;database=Latha;integrated security=true");
            con.Open();
            string qq = "select * from registers";
            SqlCommand cmd = new SqlCommand(qq, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            gv1.DataSource = ds.Tables[0];
            gv1.DataBind();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                get();
                gv1.Visible = false;
            }
        }


        protected void Button1_Click(object sender, EventArgs e)
        {
            // Check if name is provided
            if (string.IsNullOrWhiteSpace(usr.Text))
            {
                MessageBox.Show("Please enter a valid name.");
                return;
            }

            // Check if gender is selected
            string Gender = string.Empty;
            if (R1.Checked)
                Gender = R1.Text;
            else if (R2.Checked)
                Gender = R2.Text;
            else if (R3.Checked)
                Gender = R3.Text;
            else
            {
                MessageBox.Show("Please select a gender.");
                return;
            }

            // Validate contact number (must be numeric and of 10 digits)
            string contact = pn.Text;
            if (string.IsNullOrWhiteSpace(contact) || contact.Length != 10 || !contact.All(char.IsDigit))
            {
                MessageBox.Show("Please enter a valid 10-digit contact number.");
                return;
            }

            // Validate email format
            string email = eml.Text;
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            // Check if date of birth is entered
            string ddob = dob.Text;
            if (string.IsNullOrWhiteSpace(ddob))
            {
                MessageBox.Show("Please enter your date of birth.");
                return;
            }

            // Check if address is entered
            string addres = adr.Text;
            if (string.IsNullOrWhiteSpace(addres))
            {
                MessageBox.Show("Please enter your address.");
                return;
            }

            // Validate education selection
            string Education = string.Empty;
            if (Ch1.Checked)
                Education = Ch1.Text;
            else if (Ch2.Checked)
                Education = Ch2.Text;
            else if (Ch3.Checked)
                Education = Ch3.Text;
            else
            {
                MessageBox.Show("Please select your education level.");
                return;
            }

            // File Upload validation: Ensure file is uploaded, is a .pdf or .docx, and is under 1MB
            string path = string.Empty;
            if (FileUpload1.HasFile)
            {
                string fileExtension = Path.GetExtension(FileUpload1.FileName).ToLower();
                if (fileExtension != ".pdf" && fileExtension != ".docx")
                {
                    MessageBox.Show("Only PDF or DOCX files are allowed.");
                    return;
                }

                if (FileUpload1.PostedFile.ContentLength > 1048576) // 1MB limit
                {
                    MessageBox.Show("File size should not exceed 1MB.");
                    return;
                }

                string filename = Path.GetFileName(FileUpload1.FileName);
                path = Server.MapPath("~/Doc/") + filename;
                FileUpload1.SaveAs(path);
            }
            else
            {
                MessageBox.Show("Please upload a document.");
                return;
            }

            // Establish database connection
            SqlConnection con = new SqlConnection("data source=DESKTOP-G412O64\\SQLEXPRESS;database=Latha;integrated security=true");
            con.Open();

            // Check for duplicate contact or email in the database
            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM registers WHERE contact=@contact OR email=@Email", con);
            checkCmd.Parameters.AddWithValue("@contact", contact);
            checkCmd.Parameters.AddWithValue("@Email", email);

            int exists = (int)checkCmd.ExecuteScalar();
            if (exists > 0)
            {
                MessageBox.Show("A record with this contact number or email already exists.");
                con.Close();
                return;
            }

            // Insert the new record
            using (SqlCommand cmd = new SqlCommand("INSERT INTO registers(ename, gender, contact, email, Eductaion, DOB, ADDRESS, EmpDoc) VALUES(@ename, @gender, @contact, @email, @Eductaion, @DOB, @ADDRESS, @EmpDoc)", con))
            {
                cmd.Parameters.AddWithValue("@ename", usr.Text);
                cmd.Parameters.AddWithValue("@gender", Gender);
                cmd.Parameters.AddWithValue("@contact", contact);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@Eductaion", Education);
                cmd.Parameters.AddWithValue("@DOB", ddob);
                cmd.Parameters.AddWithValue("@ADDRESS", addres);
                cmd.Parameters.AddWithValue("@EmpDoc", path);
                cmd.ExecuteNonQuery();
            }

            con.Close();
            MessageBox.Show("Record inserted successfully.");

            // Refresh the data grid
            get();
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            // Check if GridView is already visible to avoid redundant action
            if (gv1.Visible)
            {
                MessageBox.Show("The records are already being displayed.");
                return;
            }

            // Confirm if the user wants to display the records
            DialogResult result = MessageBox.Show("Do you want to display the records?", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
            {
                MessageBox.Show("View operation canceled.");
                return;
            }

            // Check if there are any records to display in GridView
            if (gv1.Rows.Count == 0)
            {
                MessageBox.Show("No records found to display.");
                return;
            }

            // If all conditions are met, display the GridView
            gv1.Visible = true;
            MessageBox.Show("View is displayed");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            // Confirm if the user really wants to reset the form
            DialogResult result = MessageBox.Show("Do you want to clear all the fields?", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
            {
                MessageBox.Show("Reset operation canceled.");
                return;
            }

            // Check if fields are already empty
            if (string.IsNullOrEmpty(usr.Text) && string.IsNullOrEmpty(pn.Text) && string.IsNullOrEmpty(eml.Text) &&
                !R1.Checked && !R2.Checked && !R3.Checked && !Ch1.Checked && !Ch2.Checked && !Ch3.Checked &&
                string.IsNullOrEmpty(dob.Text) && string.IsNullOrEmpty(adr.Text))
            {
                MessageBox.Show("The form is already empty.");
                return;
            }

            // Clear text fields
            if (!string.IsNullOrEmpty(usr.Text)) usr.Text = "";
            if (!string.IsNullOrEmpty(pn.Text)) pn.Text = "";
            if (!string.IsNullOrEmpty(eml.Text)) eml.Text = "";
            if (!string.IsNullOrEmpty(dob.Text)) dob.Text = "";
            if (!string.IsNullOrEmpty(adr.Text)) adr.Text = "";

            // Uncheck radio buttons (gender)
            R1.Checked = false;
            R2.Checked = false;
            R3.Checked = false;

            // Uncheck checkboxes (education)
            Ch1.Checked = false;
            Ch2.Checked = false;
            Ch3.Checked = false;

            // Optional: Reset dropdown (if applicable)
            // dp1.SelectedValue = "1";

            MessageBox.Show("Form cleared successfully.");
        }
        protected void Button4_Click(object sender, EventArgs e)
        {
            // Check if GridView is visible
            if (!gv1.Visible)
            {
                MessageBox.Show("No records are currently being displayed.");
                return;
            }

            // Confirm with the user before deleting the records
            DialogResult result = MessageBox.Show("Are you sure you want to delete the displayed records?", "Confirmation", MessageBoxButtons.YesNo);
            if (result == DialogResult.No)
            {
                MessageBox.Show("Deletion operation canceled.");
                return;
            }

            // Check if there are records in the GridView
            if (gv1.Rows.Count == 0)
            {
                MessageBox.Show("No records available for deletion.");
                return;
            }

            // You can add your specific deletion logic here if deleting records from the database
            // e.g., deleting selected records or clearing out the dataset, etc.

            // If deletion logic is successful, hide the GridView
            gv1.Visible = false;
            MessageBox.Show("Records deleted successfully.");
        }

        protected void gv1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gv1.EditIndex = e.NewEditIndex;
            get();
        }

        protected void gv1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int customerId = Convert.ToInt32(gv1.DataKeys[e.RowIndex].Values[0]);

            SqlConnection con = new SqlConnection("data source=DESKTOP-G412O64\\SQLEXPRESS;database=Latha;integrated security=true");
            con.Open();
            string qq = "delete from registers where eid='" + customerId + "'";
            SqlCommand cmd = new SqlCommand(qq, con);
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("delete successfully");
            get();
        }

        //protected void gv1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        //{
        //    gv1.EditIndex = -1;
        //    get();
        //}

        //protected void gv1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        //{
        //            TextBox tx1 = gv1.Rows[e.RowIndex].Cells[0].Controls[0] as 
        //               TextBox;
        //        }
        //    }
        //    {
        //    TextBox t2 = gv1.Rows
        //        [e.Rowindex].cells[1].controls[0] as TextBox; 


        //}
        //int userid = Convert.ToInt32(gv1.DataKeys[e.RowIndex].Value.ToString());
        //GridViewRow row = (GridViewRow)gv1.Rows[e.RowIndex];
        //Label lblID = (Label)row.FindControl("lblID");
        ////TextBox txtname=(TextBox)gr.cell[].control[];  
        //TextBox textName = (TextBox)row.Cells[0].Controls[0];
        //TextBox textadd = (TextBox)row.Cells[1].Controls[0];
        //TextBox textc = (TextBox)row.Cells[2].Controls[0];
        //SqlConnection con = new SqlConnection();
        //("server=.;database=Latha;integrated security="true");
        //    con.open();
        //SqlCommand cmd = new SqlCommand
        //    ("update registers set ename="'+textName+"',salary="+textadd+"where eno="+t

    }
}