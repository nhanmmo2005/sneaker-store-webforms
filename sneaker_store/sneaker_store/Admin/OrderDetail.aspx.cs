using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace sneaker_store.Admin
{
    public partial class OrderDetail : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        int orderID = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null)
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
                        U.FullName,
                        U.Email,
                        U.Phone AS UserPhone,
                        A.ReceiverName,
                        A.Phone AS ReceiverPhone,
                        A.AddressDetail
                    FROM Orders O
                    LEFT JOIN Users U ON O.UserID = U.UserID
                    LEFT JOIN UserAddresses A ON O.AddressID = A.AddressID
                    WHERE O.OrderID=@OrderID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    litOrderID.Text = reader["OrderID"].ToString();
                    litCustomer.Text = reader["FullName"].ToString();
                    litEmail.Text = reader["Email"].ToString();
                    litPhone.Text = reader["ReceiverPhone"].ToString();
                    litAddress.Text = reader["AddressDetail"].ToString();

                    litOrderDate.Text = Convert.ToDateTime(reader["OrderDate"]).ToString("dd/MM/yyyy HH:mm");
                    litTotal.Text = Convert.ToDecimal(reader["TotalAmount"]).ToString("N0") + " VNĐ";
                    litNote.Text = reader["Note"].ToString();

                    ddlStatus.SelectedValue = reader["Status"].ToString();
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

        protected void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    UPDATE Orders
                    SET Status=@Status
                    WHERE OrderID=@OrderID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.CssClass = "d-block mt-3 fw-bold text-success";
            lblMessage.Text = "Cập nhật trạng thái thành công.";
        }

        private void ShowNotFound()
        {
            pnlOrder.Visible = false;
            pnlNotFound.Visible = true;
        }
    }
}