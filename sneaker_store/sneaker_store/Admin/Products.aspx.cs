using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;

namespace sneaker_store.Admin
{
    public partial class Products : System.Web.UI.Page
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
                LoadCategories();
                LoadBrands();
                LoadFilterCategories();
                LoadFilterBrands();
                LoadProducts();
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT CategoryID, CategoryName FROM Categories WHERE IsActive=1 ORDER BY CategoryName";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();
            }
        }

        private void LoadBrands()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT BrandID, BrandName FROM Brands WHERE IsActive=1 ORDER BY BrandName";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlBrand.DataSource = dt;
                ddlBrand.DataTextField = "BrandName";
                ddlBrand.DataValueField = "BrandID";
                ddlBrand.DataBind();
            }
        }

        private void LoadFilterCategories()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlFilterCategory.DataSource = dt;
                ddlFilterCategory.DataTextField = "CategoryName";
                ddlFilterCategory.DataValueField = "CategoryID";
                ddlFilterCategory.DataBind();

                ddlFilterCategory.Items.Insert(0, new ListItem("Tất cả danh mục", ""));
            }
        }

        private void LoadFilterBrands()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = "SELECT BrandID, BrandName FROM Brands ORDER BY BrandName";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlFilterBrand.DataSource = dt;
                ddlFilterBrand.DataTextField = "BrandName";
                ddlFilterBrand.DataValueField = "BrandID";
                ddlFilterBrand.DataBind();

                ddlFilterBrand.Items.Insert(0, new ListItem("Tất cả thương hiệu", ""));
            }
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                StringBuilder query = new StringBuilder();

                query.Append(@"
                    SELECT
                        P.ProductID,
                        P.ProductName,
                        P.Price,
                        P.OldPrice,
                        P.Stock,
                        P.MainImage,
                        P.IsFeatured,
                        P.IsActive,
                        C.CategoryName,
                        B.BrandName
                    FROM Products P
                    LEFT JOIN Categories C ON P.CategoryID = C.CategoryID
                    LEFT JOIN Brands B ON P.BrandID = B.BrandID
                    WHERE 1=1
                ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                string search = txtSearch.Text.Trim();

                if (search != "")
                {
                    query.Append(" AND P.ProductName LIKE @Search ");
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                if (ddlFilterCategory.SelectedValue != "")
                {
                    query.Append(" AND P.CategoryID=@CategoryID ");
                    cmd.Parameters.AddWithValue("@CategoryID", ddlFilterCategory.SelectedValue);
                }

                if (ddlFilterBrand.SelectedValue != "")
                {
                    query.Append(" AND P.BrandID=@BrandID ");
                    cmd.Parameters.AddWithValue("@BrandID", ddlFilterBrand.SelectedValue);
                }

                if (ddlFilterStatus.SelectedValue != "")
                {
                    query.Append(" AND P.IsActive=@IsActive ");
                    cmd.Parameters.AddWithValue("@IsActive", ddlFilterStatus.SelectedValue);
                }

                query.Append(" ORDER BY P.ProductID DESC ");

                cmd.CommandText = query.ToString();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvProducts.DataSource = dt;
                gvProducts.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();

            if (productName == "")
            {
                ShowMessage("Vui lòng nhập tên sản phẩm.", false);
                return;
            }

            decimal price;

            if (!decimal.TryParse(txtPrice.Text.Trim(), out price))
            {
                ShowMessage("Giá bán không hợp lệ.", false);
                return;
            }

            decimal oldPrice = price;

            if (txtOldPrice.Text.Trim() != "")
            {
                decimal.TryParse(txtOldPrice.Text.Trim(), out oldPrice);
            }

            int stock = 0;

            if (txtStock.Text.Trim() != "")
            {
                int.TryParse(txtStock.Text.Trim(), out stock);
            }

            string imagePath = "";

            if (fuImage.HasFile)
            {
                string extension = Path.GetExtension(fuImage.FileName).ToLower();

                if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
                {
                    ShowMessage("Chỉ cho phép upload ảnh .jpg, .jpeg, .png, .webp.", false);
                    return;
                }

                string fileName = Guid.NewGuid().ToString() + extension;
                string folderPath = Server.MapPath("~/Uploads/Products/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                fuImage.SaveAs(Path.Combine(folderPath, fileName));
                imagePath = "/Uploads/Products/" + fileName;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    INSERT INTO Products
                    (
                        ProductName,
                        Description,
                        Price,
                        OldPrice,
                        Stock,
                        Color,
                        MainImage,
                        CategoryID,
                        BrandID,
                        IsFeatured,
                        IsActive
                    )
                    VALUES
                    (
                        @ProductName,
                        @Description,
                        @Price,
                        @OldPrice,
                        @Stock,
                        @Color,
                        @MainImage,
                        @CategoryID,
                        @BrandID,
                        @IsFeatured,
                        1
                    )";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ProductName", productName);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@OldPrice", oldPrice);
                cmd.Parameters.AddWithValue("@Stock", stock);
                cmd.Parameters.AddWithValue("@Color", txtColor.Text.Trim());
                cmd.Parameters.AddWithValue("@MainImage", imagePath);
                cmd.Parameters.AddWithValue("@CategoryID", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@BrandID", ddlBrand.SelectedValue);
                cmd.Parameters.AddWithValue("@IsFeatured", chkFeatured.Checked);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            ShowMessage("Thêm sản phẩm thành công.", true);
            ClearForm();
            LoadProducts();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlFilterCategory.SelectedIndex = 0;
            ddlFilterBrand.SelectedIndex = 0;
            ddlFilterStatus.SelectedIndex = 0;

            LoadProducts();
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                int productID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = db.GetConnection())
                {
                    string query = @"
                UPDATE Products
                SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                WHERE ProductID=@ProductID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowMessage("Cập nhật trạng thái sản phẩm thành công.", true);
                LoadProducts();
            }

            if (e.CommandName == "DeleteProduct")
            {
                int productID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = db.GetConnection())
                {
                    conn.Open();

                    // Xóa size của sản phẩm trước
                    string deleteSizes = @"
                DELETE FROM ProductSizes
                WHERE ProductID=@ProductID";

                    SqlCommand cmdSizes = new SqlCommand(deleteSizes, conn);
                    cmdSizes.Parameters.AddWithValue("@ProductID", productID);
                    cmdSizes.ExecuteNonQuery();

                    // Xóa sản phẩm
                    string deleteProduct = @"
                DELETE FROM Products
                WHERE ProductID=@ProductID";

                    SqlCommand cmdProduct = new SqlCommand(deleteProduct, conn);
                    cmdProduct.Parameters.AddWithValue("@ProductID", productID);
                    cmdProduct.ExecuteNonQuery();
                }

                ShowMessage("Xóa sản phẩm thành công.", true);
                LoadProducts();
            }
        }

        private void ClearForm()
        {
            txtProductName.Text = "";
            txtPrice.Text = "";
            txtOldPrice.Text = "";
            txtStock.Text = "";
            txtColor.Text = "";
            txtDescription.Text = "";
            chkFeatured.Checked = false;
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.CssClass = success
                ? "d-block mb-3 fw-bold text-success"
                : "d-block mb-3 fw-bold text-danger";

            lblMessage.Text = message;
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