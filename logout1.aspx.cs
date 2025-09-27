using System;
using System.Web.UI;

namespace varshath
{
    public partial class logout1 : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["UserName"] != null)
                {
                    UsernameLabel.Text = Session["UserName"].ToString();
                }
                else
                {
                    UsernameLabel.Text = "Username";
                }

                
                Session.Clear();
                Session.Abandon();
            }
        }
    }
}
