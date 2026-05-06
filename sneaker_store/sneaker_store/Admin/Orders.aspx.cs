using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace sneaker_store.Admin
{
    public partial class Orders : System.Web.UI.Page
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
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                StringBuilder query = new StringBuilder();

                query.Append(@"
                    SELECT
                        O.OrderID,
                        O.OrderDate,
                        O.TotalAmount,
                        O.Status,
                        U.FullName,
                        U.Phone
                    FROM Orders O
                    LEFT JOIN Users U ON O.UserID = U.UserID
                    WHERE 1=1
                ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                string search = txtSearch.Text.Trim();

                if (search != "")
                {
                    query.Append(" AND (U.FullName LIKE @Search OR U.Phone LIKE @Search) ");
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                if (ddlStatus.SelectedValue != "")
                {
                    query.Append(" AND O.Status=@Status ");
                    cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                }

                query.Append(" ORDER BY O.OrderID DESC ");

                cmd.CommandText = query.ToString();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvOrders.DataSource = dt;
                gvOrders.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadOrders();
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