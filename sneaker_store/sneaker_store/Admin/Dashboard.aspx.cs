using sneaker_store.DAL;
using System;
using System.Data.SqlClient;

namespace sneaker_store.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadStatistics();
            }
        }

        private void LoadStatistics()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                // PRODUCTS
                SqlCommand cmdProducts =
                    new SqlCommand(
                        "SELECT COUNT(*) FROM Products",
                        conn);

                litProducts.Text =
                    cmdProducts.ExecuteScalar().ToString();

                // ORDERS
                SqlCommand cmdOrders =
                    new SqlCommand(
                        "SELECT COUNT(*) FROM Orders",
                        conn);

                litOrders.Text =
                    cmdOrders.ExecuteScalar().ToString();

                // USERS
                SqlCommand cmdUsers =
                    new SqlCommand(
                        "SELECT COUNT(*) FROM Users",
                        conn);

                litUsers.Text =
                    cmdUsers.ExecuteScalar().ToString();

                // REVENUE
                SqlCommand cmdRevenue =
                    new SqlCommand(
                        "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders",
                        conn);

                decimal revenue =
                    Convert.ToDecimal(
                        cmdRevenue.ExecuteScalar());

                litRevenue.Text =
                    revenue.ToString("N0") + " VNĐ";
            }
        }
    }
}