using sneaker_store.DAL;
using sneaker_store.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace sneaker_store
{
    public partial class Checkout : System.Web.UI.Page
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
                LoadUserInfo();
                LoadCart();
            }
        }

        private List<CartItem> GetCart()
        {
            var cart = Session["Cart"] as List<CartItem>;

            if (cart == null)
            {
                cart = new List<CartItem>();
                Session["Cart"] = cart;
            }

            return cart;
        }

        private void LoadUserInfo()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT FullName, Phone
                    FROM Users
                    WHERE UserID=@UserID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtReceiverName.Text = reader["FullName"].ToString();
                    txtPhone.Text = reader["Phone"].ToString();
                }
            }
        }

        private void LoadCart()
        {
            var cart = GetCart();

            if (cart.Count == 0)
            {
                Response.Redirect("Cart.aspx");
                return;
            }

            rptCart.DataSource = cart;
            rptCart.DataBind();

            decimal total = cart.Sum(x => x.Total);
            litTotal.Text = total.ToString("N0") + " VNĐ";
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            var cart = GetCart();

            if (cart.Count == 0)
            {
                Response.Redirect("Cart.aspx");
                return;
            }

            string receiverName = txtReceiverName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string note = txtNote.Text.Trim();

            if (receiverName == "" || phone == "" || address == "")
            {
                ShowMessage("Vui lòng nhập đầy đủ thông tin giao hàng.", false);
                return;
            }

            int userID = Convert.ToInt32(Session["UserID"]);
            decimal totalAmount = cart.Sum(x => x.Total);

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    int addressID = InsertAddress(conn, tran, userID, receiverName, phone, address);
                    int orderID = InsertOrder(conn, tran, userID, addressID, totalAmount, note);

                    foreach (var item in cart)
                    {
                        InsertOrderDetail(conn, tran, orderID, item);
                        UpdateStock(conn, tran, item);
                    }

                    tran.Commit();

                    Session["Cart"] = null;
                    Session["LastOrderID"] = orderID;

                    Response.Redirect("OrderSuccess.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;
                }
                catch (Exception ex)
                {
                    try
                    {
                        if (tran != null)
                        {
                            tran.Rollback();
                        }
                    }
                    catch
                    {
                        // Transaction đã hoàn tất thì bỏ qua
                    }

                    ShowMessage("Đặt hàng thất bại: " + ex.Message, false);
                }
            }
        }

        private int InsertAddress(SqlConnection conn, SqlTransaction tran, int userID, string receiverName, string phone, string address)
        {
            string query = @"
                INSERT INTO UserAddresses(UserID, ReceiverName, Phone, AddressDetail, IsDefault)
                OUTPUT INSERTED.AddressID
                VALUES(@UserID, @ReceiverName, @Phone, @AddressDetail, 0)";

            SqlCommand cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@ReceiverName", receiverName);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@AddressDetail", address);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private int InsertOrder(SqlConnection conn, SqlTransaction tran, int userID, int addressID, decimal totalAmount, string note)
        {
            string query = @"
                INSERT INTO Orders(UserID, AddressID, TotalAmount, Status, Note)
                OUTPUT INSERTED.OrderID
                VALUES(@UserID, @AddressID, @TotalAmount, 'Pending', @Note)";

            SqlCommand cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@UserID", userID);
            cmd.Parameters.AddWithValue("@AddressID", addressID);
            cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
            cmd.Parameters.AddWithValue("@Note", note);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void InsertOrderDetail(SqlConnection conn, SqlTransaction tran, int orderID, CartItem item)
        {
            string query = @"
                INSERT INTO OrderDetails(OrderID, ProductID, SizeNumber, Quantity, Price)
                VALUES(@OrderID, @ProductID, NULL, @Quantity, @Price)";

            SqlCommand cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@OrderID", orderID);
            cmd.Parameters.AddWithValue("@ProductID", item.ProductID);
            cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@Price", item.Price);

            cmd.ExecuteNonQuery();
        }

        private void UpdateStock(SqlConnection conn, SqlTransaction tran, CartItem item)
        {
            string query = @"
                UPDATE Products
                SET Stock = CASE 
                    WHEN Stock - @Quantity < 0 THEN 0 
                    ELSE Stock - @Quantity 
                END
                WHERE ProductID=@ProductID";

            SqlCommand cmd = new SqlCommand(query, conn, tran);
            cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@ProductID", item.ProductID);

            cmd.ExecuteNonQuery();
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.CssClass = success
                ? "d-block fw-bold mb-3 text-success"
                : "d-block fw-bold mb-3 text-danger";

            lblMessage.Text = message;
        }
    }
}