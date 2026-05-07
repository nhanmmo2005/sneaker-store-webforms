using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace sneaker_store
{
    public partial class Default : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFeaturedProducts();
                LoadAllProducts();
            }
        }

        private void LoadFeaturedProducts()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT TOP 8
                        P.ProductID,
                        P.ProductName,
                        P.Price,
                        P.OldPrice,
                        P.Stock,
                        P.MainImage,
                        C.CategoryName,
                        B.BrandName
                    FROM Products P
                    LEFT JOIN Categories C ON P.CategoryID = C.CategoryID
                    LEFT JOIN Brands B ON P.BrandID = B.BrandID
                    WHERE P.IsFeatured = 1
                    AND P.IsActive = 1
                    ORDER BY P.ProductID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptFeaturedProducts.DataSource = dt;
                rptFeaturedProducts.DataBind();

                pnlNoFeatured.Visible = dt.Rows.Count == 0;
            }
        }

        private void LoadAllProducts()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT TOP 12
                        P.ProductID,
                        P.ProductName,
                        P.Price,
                        P.OldPrice,
                        P.Stock,
                        P.MainImage,
                        C.CategoryName,
                        B.BrandName
                    FROM Products P
                    LEFT JOIN Categories C ON P.CategoryID = C.CategoryID
                    LEFT JOIN Brands B ON P.BrandID = B.BrandID
                    WHERE P.IsActive = 1
                    ORDER BY P.ProductID DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                rptAllProducts.DataSource = dt;
                rptAllProducts.DataBind();

                pnlNoProducts.Visible = dt.Rows.Count == 0;
            }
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