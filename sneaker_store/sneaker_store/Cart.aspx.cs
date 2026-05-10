using sneaker_store.DAL;
using sneaker_store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace sneaker_store
{
    public partial class Cart : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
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

        private void LoadCart()
        {
            lblMessage.Text = "";

            var cart = GetCart();

            if (cart.Count == 0)
            {
                pnlEmpty.Visible = true;
                pnlCart.Visible = false;
                return;
            }

            pnlEmpty.Visible = false;
            pnlCart.Visible = true;

            gvCart.DataSource = cart;
            gvCart.DataBind();

            decimal total = cart.Sum(x => x.Total);

            litTotal.Text = total.ToString("N0") + " VNĐ";
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string[] args = e.CommandArgument.ToString().Split('|');

            int productID = Convert.ToInt32(args[0]);
            int sizeNumber = Convert.ToInt32(args[1]);

            var cart = GetCart();

            if (e.CommandName == "RemoveItem")
            {
                cart.RemoveAll(x => x.ProductID == productID && x.SizeNumber == sizeNumber);

                Session["Cart"] = cart;

                LoadCart();
                return;
            }

            if (e.CommandName == "UpdateItem")
            {
                GridViewRow row = ((Button)e.CommandSource).NamingContainer as GridViewRow;

                TextBox txtQuantity = row.FindControl("txtQuantity") as TextBox;

                int quantity;

                if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
                {
                    ShowMessage("Số lượng không hợp lệ.");
                    return;
                }

                if (quantity < 1)
                {
                    ShowMessage("Số lượng phải lớn hơn hoặc bằng 1.");
                    return;
                }

                int availableQuantity = GetSizeQuantity(productID, sizeNumber);

                if (availableQuantity <= 0)
                {
                    ShowMessage("Size này hiện đã hết hàng.");
                    return;
                }

                if (quantity > availableQuantity)
                {
                    ShowMessage("Số lượng cập nhật vượt quá tồn kho. Size " + sizeNumber + " chỉ còn " + availableQuantity + " sản phẩm.");
                    return;
                }

                CartItem item = cart.FirstOrDefault(
                    x => x.ProductID == productID && x.SizeNumber == sizeNumber
                );

                if (item != null)
                {
                    item.Quantity = quantity;
                }

                Session["Cart"] = cart;

                LoadCart();
                return;
            }
        }

        private int GetSizeQuantity(int productID, int sizeNumber)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT Quantity
                    FROM ProductSizes
                    WHERE ProductID=@ProductID
                    AND SizeNumber=@SizeNumber";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);
                cmd.Parameters.AddWithValue("@SizeNumber", sizeNumber);

                conn.Open();

                object result = cmd.ExecuteScalar();

                if (result == null)
                {
                    return 0;
                }

                return Convert.ToInt32(result);
            }
        }

        private void ShowMessage(string message)
        {
            lblMessage.CssClass = "d-block mb-3 fw-bold text-danger";
            lblMessage.Text = message;
        }
    }
}