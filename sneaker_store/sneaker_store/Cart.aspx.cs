using sneaker_store.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;

namespace sneaker_store
{
    public partial class Cart : System.Web.UI.Page
    {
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

        private void ShowMessage(string message)
        {
            lblMessage.CssClass = "d-block mb-3 fw-bold text-danger";
            lblMessage.Text = message;
        }
    }
}