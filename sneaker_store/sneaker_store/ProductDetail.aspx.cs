using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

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
                    LEFT JOIN Categories C
                        ON P.CategoryID = C.CategoryID
                    LEFT JOIN Brands B
                        ON P.BrandID = B.BrandID
                    WHERE P.ProductID=@ProductID
                    AND P.IsActive=1";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@ProductID",
                    productID);

                conn.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    litName.Text =
                        reader["ProductName"].ToString();

                    litBrand.Text =
                        reader["BrandName"].ToString();

                    litCategory.Text =
                        reader["CategoryName"].ToString();

                    litPrice.Text =
                        String.Format(
                            "{0:N0} VNĐ",
                            reader["Price"]);

                    litOldPrice.Text =
                        reader["OldPrice"] == DBNull.Value
                        ? ""
                        : String.Format(
                            "{0:N0} VNĐ",
                            reader["OldPrice"]);

                    litColor.Text =
                        reader["Color"].ToString();

                    litStock.Text =
                        reader["Stock"].ToString();

                    litDescription.Text =
                        reader["Description"].ToString();

                    imgProduct.Src =
                        GetImage(reader["MainImage"]);
                }
                else
                {
                    ShowNotFound();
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

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@ProductID",
                    productID);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                rptRelated.DataSource = dt;
                rptRelated.DataBind();
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            int quantity = 1;

            int.TryParse(txtQuantity.Text, out quantity);

            if (quantity <= 0)
            {
                quantity = 1;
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
                    var cart = Session["Cart"] as System.Collections.Generic.List<sneaker_store.Models.CartItem>;

                    if (cart == null)
                    {
                        cart = new System.Collections.Generic.List<sneaker_store.Models.CartItem>();
                    }

                    var existingItem = cart.Find(x => x.ProductID == productID);

                    if (existingItem != null)
                    {
                        existingItem.Quantity += quantity;
                    }
                    else
                    {
                        cart.Add(new sneaker_store.Models.CartItem
                        {
                            ProductID = productID,
                            ProductName = reader["ProductName"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Image = GetImage(reader["MainImage"]),
                            Quantity = quantity
                        });
                    }

                    Session["Cart"] = cart;

                    lblMessage.CssClass = "d-block mt-3 fw-bold text-success";
                    lblMessage.Text = "Đã thêm sản phẩm vào giỏ hàng.";
                }
            }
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