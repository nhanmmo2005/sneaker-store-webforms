using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace sneaker_store
{
    public partial class MyOrders : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT OrderID, OrderDate, TotalAmount, Status
                    FROM Orders
                    WHERE UserID=@UserID
                    ORDER BY OrderID DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvOrders.DataSource = dt;
                gvOrders.DataBind();

                pnlEmpty.Visible = dt.Rows.Count == 0;
                pnlOrders.Visible = dt.Rows.Count > 0;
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