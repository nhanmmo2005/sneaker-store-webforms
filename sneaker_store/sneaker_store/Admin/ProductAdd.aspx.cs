using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace sneaker_store.Admin
{
    public partial class ProductAdd : System.Web.UI.Page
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
    }
}