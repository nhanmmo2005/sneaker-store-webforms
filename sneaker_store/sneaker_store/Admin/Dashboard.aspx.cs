using sneaker_store.DAL;
using System;
using System.Data;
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
                return;
            }

            if (!IsPostBack)
            {
                LoadStatistics();
                LoadLatestOrders();
            }
        }

        private void LoadStatistics()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                litProducts.Text = ExecuteScalar(conn, "SELECT COUNT(*) FROM Products WHERE IsActive=1").ToString();
                litOrders.Text = ExecuteScalar(conn, "SELECT COUNT(*) FROM Orders").ToString();
                litUsers.Text = ExecuteScalar(conn, "SELECT COUNT(*) FROM Users").ToString();

                decimal revenue = Convert.ToDecimal(
                    ExecuteScalar(conn, "SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE Status='Completed'")
                );

                litRevenue.Text = revenue.ToString("N0") + " VNĐ";

                litPending.Text = ExecuteScalar(conn, "SELECT COUNT(*) FROM Orders WHERE Status='Pending'").ToString();
                litShipping.Text = ExecuteScalar(conn, "SELECT COUNT(*) FROM Orders WHERE Status='Shipping'").ToString();
                litCompleted.Text = ExecuteScalar(conn, "SELECT COUNT(*) FROM Orders WHERE Status='Completed'").ToString();
                litCancelled.Text = ExecuteScalar(conn, "SELECT COUNT(*) FROM Orders WHERE Status='Cancelled'").ToString();
            }
        }

        private object ExecuteScalar(SqlConnection conn, string query)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            return cmd.ExecuteScalar();
        }

        private void LoadLatestOrders()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT TOP 8
                        O.OrderID,
                        O.OrderDate,
                        O.TotalAmount,
                        O.Status,
                        U.FullName
                    FROM Orders O
                    LEFT JOIN Users U ON O.UserID = U.UserID
                    ORDER BY O.OrderID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvLatestOrders.DataSource = dt;
                gvLatestOrders.DataBind();
            }
        }

        public string GetStatusBadge(string status)
        {
            if (status == "Pending")
                return "<span class='badge bg-warning text-dark'>Chờ xác nhận</span>";

            if (status == "Confirmed")
                return "<span class='badge bg-info'>Đã xác nhận</span>";

            if (status == "Shipping")
                return "<span class='badge bg-primary'>Đang giao</span>";

            if (status == "Completed")
                return "<span class='badge bg-success'>Hoàn thành</span>";

            if (status == "Cancelled")
                return "<span class='badge bg-danger'>Đã hủy</span>";

            return "<span class='badge bg-secondary'>" + status + "</span>";
        }
    }
}