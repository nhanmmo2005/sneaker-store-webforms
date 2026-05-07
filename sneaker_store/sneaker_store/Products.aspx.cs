using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace sneaker_store
{
    public partial class Products : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadBrands();

                ApplyQueryStringFilter();

                LoadProducts();
            }
        }

        private void ApplyQueryStringFilter()
        {
            string search = Request.QueryString["search"];
            string categoryName = Request.QueryString["categoryName"];

            if (!string.IsNullOrEmpty(search))
            {
                txtSearch.Text = search.Trim();
            }

            if (!string.IsNullOrEmpty(categoryName))
            {
                foreach (System.Web.UI.WebControls.ListItem item in ddlCategory.Items)
                {
                    if (item.Text.Equals(categoryName, StringComparison.OrdinalIgnoreCase))
                    {
                        ddlCategory.SelectedValue = item.Value;
                        break;
                    }
                }
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT CategoryID, CategoryName
                    FROM Categories
                    WHERE IsActive = 1
                    ORDER BY CategoryName";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryID";
                ddlCategory.DataBind();

                ddlCategory.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Tất cả danh mục", ""));
            }
        }

        private void LoadBrands()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT BrandID, BrandName
                    FROM Brands
                    WHERE IsActive = 1
                    ORDER BY BrandName";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlBrand.DataSource = dt;
                ddlBrand.DataTextField = "BrandName";
                ddlBrand.DataValueField = "BrandID";
                ddlBrand.DataBind();

                ddlBrand.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Tất cả thương hiệu", ""));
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
                        C.CategoryName,
                        B.BrandName
                    FROM Products P
                    LEFT JOIN Categories C ON P.CategoryID = C.CategoryID
                    LEFT JOIN Brands B ON P.BrandID = B.BrandID
                    WHERE P.IsActive = 1
                ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                string search = txtSearch.Text.Trim();

                if (search != "")
                {
                    query.Append(" AND P.ProductName LIKE @Search ");
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                if (ddlCategory.SelectedValue != "")
                {
                    query.Append(" AND P.CategoryID = @CategoryID ");
                    cmd.Parameters.AddWithValue("@CategoryID", ddlCategory.SelectedValue);
                }

                if (ddlBrand.SelectedValue != "")
                {
                    query.Append(" AND P.BrandID = @BrandID ");
                    cmd.Parameters.AddWithValue("@BrandID", ddlBrand.SelectedValue);
                }

                if (ddlPrice.SelectedValue == "1")
                {
                    query.Append(" AND P.Price < 2000000 ");
                }
                else if (ddlPrice.SelectedValue == "2")
                {
                    query.Append(" AND P.Price >= 2000000 AND P.Price <= 4000000 ");
                }
                else if (ddlPrice.SelectedValue == "3")
                {
                    query.Append(" AND P.Price > 4000000 ");
                }

                query.Append(" ORDER BY P.ProductID DESC ");

                cmd.CommandText = query.ToString();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptProducts.DataSource = dt;
                rptProducts.DataBind();

                litTotal.Text = dt.Rows.Count + " sản phẩm";

                pnlNoProduct.Visible = dt.Rows.Count == 0;
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlCategory.SelectedIndex = 0;
            ddlBrand.SelectedIndex = 0;
            ddlPrice.SelectedIndex = 0;

            LoadProducts();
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