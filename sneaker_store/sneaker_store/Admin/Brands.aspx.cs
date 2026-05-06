using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace sneaker_store.Admin
{
    public partial class Brands : System.Web.UI.Page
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
                LoadBrands();
            }
        }

        private void LoadBrands()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query =
                    "SELECT * FROM Brands ORDER BY BrandID DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gvBrands.DataSource = dt;
                gvBrands.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string brandName =
                txtBrandName.Text.Trim();

            if (brandName == "")
            {
                lblMessage.Text =
                    "Vui lòng nhập tên thương hiệu.";
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    INSERT INTO Brands
                    (
                        BrandName,
                        IsActive
                    )
                    VALUES
                    (
                        @BrandName,
                        1
                    )";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@BrandName",
                    brandName);

                cmd.ExecuteNonQuery();

                txtBrandName.Text = "";

                lblMessage.Text =
                    "Thêm thương hiệu thành công.";

                LoadBrands();
            }
        }

        protected void gvBrands_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvBrands.EditIndex = e.NewEditIndex;

            LoadBrands();
        }

        protected void gvBrands_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvBrands.EditIndex = -1;

            LoadBrands();
        }

        protected void gvBrands_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            int brandID =
                Convert.ToInt32(
                    gvBrands.DataKeys[e.RowIndex].Value);

            string brandName =
                ((TextBox)gvBrands.Rows[e.RowIndex]
                .Cells[1].Controls[0]).Text;

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    UPDATE Brands
                    SET BrandName=@BrandName
                    WHERE BrandID=@BrandID";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@BrandName",
                    brandName);

                cmd.Parameters.AddWithValue(
                    "@BrandID",
                    brandID);

                cmd.ExecuteNonQuery();
            }

            gvBrands.EditIndex = -1;

            LoadBrands();
        }

        protected void gvBrands_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            int brandID =
                Convert.ToInt32(
                    gvBrands.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    UPDATE Brands
                    SET IsActive=0
                    WHERE BrandID=@BrandID";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@BrandID",
                    brandID);

                cmd.ExecuteNonQuery();
            }

            LoadBrands();
        }
    }
}