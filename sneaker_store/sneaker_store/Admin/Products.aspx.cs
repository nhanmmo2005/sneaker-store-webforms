using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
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
            }

            if (!IsPostBack)
            {
                LoadCategories();
                LoadBrands();
                LoadProducts();
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query =
                    "SELECT * FROM Categories WHERE IsActive=1";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, conn);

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
                string query =
                    "SELECT * FROM Brands WHERE IsActive=1";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                ddlBrand.DataSource = dt;
                ddlBrand.DataTextField = "BrandName";
                ddlBrand.DataValueField = "BrandID";
                ddlBrand.DataBind();
            }
        }

        private void LoadProducts()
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
                    WHERE P.IsActive=1
                    ORDER BY P.ProductID DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gvProducts.DataSource = dt;
                gvProducts.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string imagePath = "";

            if (fuImage.HasFile)
            {
                string fileName =
                    Guid.NewGuid().ToString()
                    + Path.GetExtension(fuImage.FileName);

                string folderPath =
                    Server.MapPath("~/Uploads/Products/");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fullPath =
                    Path.Combine(folderPath, fileName);

                fuImage.SaveAs(fullPath);

                imagePath =
                    "/Uploads/Products/" + fileName;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    INSERT INTO Products
                    (
                        ProductName,
                        Description,
                        Price,
                        OldPrice,
                        Stock,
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
                        @MainImage,
                        @CategoryID,
                        @BrandID,
                        @IsFeatured,
                        1
                    )";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@ProductName",
                    txtProductName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Description",
                    txtDescription.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Price",
                    decimal.Parse(txtPrice.Text));

                cmd.Parameters.AddWithValue(
                    "@OldPrice",
                    decimal.Parse(txtOldPrice.Text));

                cmd.Parameters.AddWithValue(
                    "@Stock",
                    int.Parse(txtStock.Text));

                cmd.Parameters.AddWithValue(
                    "@MainImage",
                    imagePath);

                cmd.Parameters.AddWithValue(
                    "@CategoryID",
                    ddlCategory.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@BrandID",
                    ddlBrand.SelectedValue);

                cmd.Parameters.AddWithValue(
                    "@IsFeatured",
                    chkFeatured.Checked);

                cmd.ExecuteNonQuery();

                lblMessage.Text =
                    "Thêm sản phẩm thành công.";

                ClearForm();

                LoadProducts();
            }
        }

        private void ClearForm()
        {
            txtProductName.Text = "";
            txtDescription.Text = "";
            txtPrice.Text = "";
            txtOldPrice.Text = "";
            txtStock.Text = "";
            chkFeatured.Checked = false;
        }

        protected void gvProducts_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            int productID =
                Convert.ToInt32(
                    gvProducts.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    UPDATE Products
                    SET IsActive=0
                    WHERE ProductID=@ProductID";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@ProductID",
                    productID);

                cmd.ExecuteNonQuery();
            }

            LoadProducts();
        }
    }
}