using System;

namespace sneaker_store
{
    public partial class OrderSuccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["LastOrderID"] == null)
            {
                Response.Redirect("Products.aspx");
                return;
            }

            if (!IsPostBack)
            {
                litOrderID.Text = Session["LastOrderID"].ToString();
            }
        }
    }
}