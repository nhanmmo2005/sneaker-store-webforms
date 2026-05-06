using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace sneaker_store
{
    public partial class OrderDetail : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        int orderID = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!int.TryParse(Request.QueryString["id"], out orderID))
            {
                ShowNotFound();
                return;
            }

            if (!IsPostBack)
            {
                LoadOrder();
                LoadOrderDetails();
            }
        }

        private void LoadOrder()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT
                        O.OrderID,
                        O.OrderDate,
                        O.TotalAmount,
                        O.Status,
                        O.Note,
                        A.ReceiverName,
                        A.Phone,
                        A.AddressDetail
                    FROM Orders O
                    LEFT JOIN UserAddresses A ON O.AddressID = A.AddressID
                    WHERE O.OrderID=@OrderID
                    AND O.UserID=@UserID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    litOrderID.Text = reader["OrderID"].ToString();
                    litOrderDate.Text = Convert.ToDateTime(reader["OrderDate"]).ToString("dd/MM/yyyy HH:mm");
                    litStatus.Text = GetStatusBadge(reader["Status"].ToString());
                    litTotal.Text = Convert.ToDecimal(reader["TotalAmount"]).ToString("N0") + " VNĐ";
                    litNote.Text = reader["Note"].ToString();

                    litReceiver.Text = reader["ReceiverName"].ToString();
                    litPhone.Text = reader["Phone"].ToString();
                    litAddress.Text = reader["AddressDetail"].ToString();
                }
                else
                {
                    ShowNotFound();
                }
            }
        }

        private void LoadOrderDetails()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT
                        P.ProductName,
                        OD.Price,
                        OD.Quantity,
                        (OD.Price * OD.Quantity) AS Total
                    FROM OrderDetails OD
                    LEFT JOIN Products P ON OD.ProductID = P.ProductID
                    WHERE OD.OrderID=@OrderID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvDetails.DataSource = dt;
                gvDetails.DataBind();
            }
        }

        private void ShowNotFound()
        {
            pnlOrder.Visible = false;
            pnlNotFound.Visible = true;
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