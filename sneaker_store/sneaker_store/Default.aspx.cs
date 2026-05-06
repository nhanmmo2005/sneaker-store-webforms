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
            }
        }

        private void LoadFeaturedProducts()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT TOP 8 *
                    FROM Products
                    WHERE IsFeatured = 1
                    AND IsActive = 1
                    ORDER BY CreatedDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                rptFeaturedProducts.DataSource = dt;
                rptFeaturedProducts.DataBind();
            }
        }
    }
}