using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace sneaker_store.Admin
{
    public partial class ProductEdit : System.Web.UI.Page
    {
        DbContext db = new DbContext();
        int productID = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!int.TryParse(Request.QueryString["id"], out productID))
            {
                Response.Redirect("Products.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadCategories();
                LoadBrands();
                LoadProduct();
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

        private void LoadProduct()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Products
                    WHERE ProductID=@ProductID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtProductName.Text = reader["ProductName"].ToString();
                    txtPrice.Text = Convert.ToDecimal(reader["Price"]).ToString("0");
                    txtOldPrice.Text = reader["OldPrice"] == DBNull.Value ? "" : Convert.ToDecimal(reader["OldPrice"]).ToString("0");
                    txtStock.Text = reader["Stock"].ToString();
                    txtDescription.Text = reader["Description"].ToString();
                    txtColor.Text = reader["Color"].ToString();

                    ddlCategory.SelectedValue = reader["CategoryID"].ToString();
                    ddlBrand.SelectedValue = reader["BrandID"].ToString();

                    chkFeatured.Checked = Convert.ToBoolean(reader["IsFeatured"]);

                    hfOldImage.Value = reader["MainImage"].ToString();
                    imgPreview.Src = GetImage(reader["MainImage"]);
                }
                else
                {
                    Response.Redirect("Products.aspx");
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string imagePath = hfOldImage.Value;

            if (fuImage.HasFile)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(fuImage.FileName);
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
                    UPDATE Products
                    SET
                        ProductName=@ProductName,
                        Description=@Description,
                        Price=@Price,
                        OldPrice=@OldPrice,
                        Stock=@Stock,
                        Color=@Color,
                        MainImage=@MainImage,
                        CategoryID=@CategoryID,
                        BrandID=@BrandID,
                        IsFeatured=@IsFeatured
                    WHERE ProductID=@ProductID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@ProductName", txtProductName.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@OldPrice", txtOldPrice.Text.Trim() == "" ? decimal.Parse(txtPrice.Text.Trim()) : decimal.Parse(txtOldPrice.Text.Trim()));
                cmd.Parameters.AddWithValue("@Stock", int.Parse(txtStock.Text.Trim()));
                cmd.Parameters.AddWithValue("@Color", txtColor.Text.Trim());
                cmd.Parameters.AddWithValue("@MainImage", imagePath);
                cmd.Parameters.AddWithValue("@CategoryID", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@BrandID", ddlBrand.SelectedValue);
                cmd.Parameters.AddWithValue("@IsFeatured", chkFeatured.Checked);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.CssClass = "d-block mb-3 fw-bold text-success";
            lblMessage.Text = "Cập nhật sản phẩm thành công.";

            LoadProduct();
        }

        private string GetImage(object imageObj)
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

            if (image.StartsWith("http") || image.StartsWith("/"))
            {
                return image;
            }

            return "/Uploads/Products/" + image;
        }
    }
}