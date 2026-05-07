using sneaker_store.DAL;
using sneaker_store.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace sneaker_store
{
    public partial class ProductDetail : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        int productID = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["id"], out productID))
            {
                ShowNotFound();
                return;
            }

            if (!IsPostBack)
            {
                LoadProduct();
                LoadSizes();
                LoadRelatedProducts();
            }
        }

        private void LoadProduct()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT
                        P.*,
                        C.CategoryName,
                        B.BrandName
                    FROM Products P
                    LEFT JOIN Categories C ON P.CategoryID = C.CategoryID
                    LEFT JOIN Brands B ON P.BrandID = B.BrandID
                    WHERE P.ProductID=@ProductID
                    AND P.IsActive=1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    litName.Text = reader["ProductName"].ToString();
                    litBrand.Text = reader["BrandName"].ToString();
                    litCategory.Text = reader["CategoryName"].ToString();

                    litPrice.Text = string.Format("{0:N0} VNĐ", reader["Price"]);

                    litOldPrice.Text =
                        reader["OldPrice"] == DBNull.Value
                        ? ""
                        : string.Format("{0:N0} VNĐ", reader["OldPrice"]);

                    litColor.Text = reader["Color"].ToString();
                    litStock.Text = reader["Stock"].ToString();

                    string description = reader["Description"].ToString();
                    litDescription.Text = description == "" ? "Chưa có mô tả sản phẩm." : description;

                    imgProduct.Src = GetImage(reader["MainImage"]);
                }
                else
                {
                    ShowNotFound();
                }
            }
        }

        private void LoadSizes()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT SizeNumber, Quantity
                    FROM ProductSizes
                    WHERE ProductID=@ProductID
                    AND Quantity > 0
                    ORDER BY SizeNumber";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlSize.Items.Clear();

                if (dt.Rows.Count == 0)
                {
                    ddlSize.Items.Add(new ListItem("Hết size", ""));
                    btnAddToCart.Enabled = false;
                    btnAddToCart.Text = "Hết hàng";
                    return;
                }

                foreach (DataRow row in dt.Rows)
                {
                    string size = row["SizeNumber"].ToString();
                    string quantity = row["Quantity"].ToString();

                    ddlSize.Items.Add(
                        new ListItem("Size " + size + " - còn " + quantity, size)
                    );
                }
            }
        }

        private void LoadRelatedProducts()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT TOP 4 *
                    FROM Products
                    WHERE ProductID != @ProductID
                    AND IsActive=1
                    ORDER BY NEWID()";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptRelated.DataSource = dt;
                rptRelated.DataBind();
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (ddlSize.SelectedValue == "")
            {
                ShowMessage("Vui lòng chọn size giày.", false);
                return;
            }

            int sizeNumber = Convert.ToInt32(ddlSize.SelectedValue);

            int quantity;

            if (!int.TryParse(txtQuantity.Text.Trim(), out quantity))
            {
                ShowMessage("Số lượng không hợp lệ.", false);
                return;
            }

            if (quantity < 1)
            {
                ShowMessage("Số lượng phải lớn hơn hoặc bằng 1.", false);
                return;
            }

            int availableQuantity = GetSizeQuantity(productID, sizeNumber);

            if (availableQuantity <= 0)
            {
                ShowMessage("Size này hiện đã hết hàng.", false);
                return;
            }

            if (quantity > availableQuantity)
            {
                ShowMessage("Số lượng vượt quá tồn kho của size này.", false);
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT ProductID, ProductName, Price, MainImage
                    FROM Products
                    WHERE ProductID=@ProductID
                    AND IsActive=1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    var cart = Session["Cart"] as List<CartItem>;

                    if (cart == null)
                    {
                        cart = new List<CartItem>();
                    }

                    CartItem existingItem = cart.Find(
                        x => x.ProductID == productID && x.SizeNumber == sizeNumber
                    );

                    if (existingItem != null)
                    {
                        if (existingItem.Quantity + quantity > availableQuantity)
                        {
                            ShowMessage("Tổng số lượng trong giỏ vượt quá tồn kho của size này.", false);
                            return;
                        }

                        existingItem.Quantity += quantity;
                    }
                    else
                    {
                        cart.Add(new CartItem
                        {
                            ProductID = productID,
                            ProductName = reader["ProductName"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Image = GetImage(reader["MainImage"]),
                            Quantity = quantity,
                            SizeNumber = sizeNumber
                        });
                    }

                    Session["Cart"] = cart;

                    ShowMessage("Đã thêm sản phẩm vào giỏ hàng.", true);
                }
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

        private void ShowMessage(string message, bool success)
        {
            lblMessage.CssClass = success
                ? "d-block mt-3 fw-bold text-success"
                : "d-block mt-3 fw-bold text-danger";

            lblMessage.Text = message;
        }

        private void ShowNotFound()
        {
            pnlProduct.Visible = false;
            pnlNotFound.Visible = true;
        }

        public string GetImage(object imageObj)
        {
            string image = "";

            if (imageObj != null)
            {
                image = imageObj.ToString();
            }

            if (image == "")
            {
                return "https://images.unsplash.com/photo-1542291026-7eec264c27ff?q=80&w=1200&auto=format&fit=crop";
            }

            if (image.StartsWith("http"))
            {
                return image;
            }

            if (image.StartsWith("/"))
            {
                return image;
            }

            return "/Uploads/Products/" + image;
        }
    }
}