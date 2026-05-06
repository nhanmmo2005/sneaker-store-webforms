using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;

namespace sneaker_store.Admin
{
    public partial class Customers : System.Web.UI.Page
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
                LoadCustomers();
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                StringBuilder query = new StringBuilder();

                query.Append(@"
                    SELECT
                        U.UserID,
                        U.FullName,
                        U.Email,
                        U.Phone,
                        U.CreatedDate,
                        U.IsActive,
                        COUNT(O.OrderID) AS TotalOrders,
                        ISNULL(SUM(O.TotalAmount), 0) AS TotalSpent
                    FROM Users U
                    LEFT JOIN Orders O ON U.UserID = O.UserID
                    WHERE 1=1
                ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                string search = txtSearch.Text.Trim();

                if (search != "")
                {
                    query.Append(@"
                        AND (
                            U.FullName LIKE @Search
                            OR U.Email LIKE @Search
                            OR U.Phone LIKE @Search
                        )
                    ");

                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                if (ddlStatus.SelectedValue != "")
                {
                    query.Append(" AND U.IsActive=@IsActive ");
                    cmd.Parameters.AddWithValue("@IsActive", ddlStatus.SelectedValue);
                }

                query.Append(@"
                    GROUP BY
                        U.UserID,
                        U.FullName,
                        U.Email,
                        U.Phone,
                        U.CreatedDate,
                        U.IsActive
                    ORDER BY U.UserID DESC
                ");

                cmd.CommandText = query.ToString();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvCustomers.DataSource = dt;
                gvCustomers.DataBind();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        protected void gvCustomers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                int userID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = db.GetConnection())
                {
                    string query = @"
                        UPDATE Users
                        SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                        WHERE UserID=@UserID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                lblMessage.CssClass = "d-block mb-3 fw-bold text-success";
                lblMessage.Text = "Cập nhật trạng thái khách hàng thành công.";

                LoadCustomers();
            }
        }
    }
}