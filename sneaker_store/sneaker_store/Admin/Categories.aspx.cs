using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace sneaker_store.Admin
{
    public partial class Categories : System.Web.UI.Page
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
            }
        }

        private void LoadCategories()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query =
                    "SELECT * FROM Categories ORDER BY CategoryID DESC";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                gvCategories.DataSource = dt;
                gvCategories.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string categoryName =
                txtCategoryName.Text.Trim();

            if (categoryName == "")
            {
                lblMessage.Text =
                    "Vui lòng nhập tên danh mục.";
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    INSERT INTO Categories
                    (
                        CategoryName,
                        IsActive
                    )
                    VALUES
                    (
                        @CategoryName,
                        1
                    )";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CategoryName",
                    categoryName);

                cmd.ExecuteNonQuery();

                txtCategoryName.Text = "";

                lblMessage.Text =
                    "Thêm danh mục thành công.";

                LoadCategories();
            }
        }

        protected void gvCategories_RowEditing(
            object sender,
            GridViewEditEventArgs e)
        {
            gvCategories.EditIndex = e.NewEditIndex;

            LoadCategories();
        }

        protected void gvCategories_RowCancelingEdit(
            object sender,
            GridViewCancelEditEventArgs e)
        {
            gvCategories.EditIndex = -1;

            LoadCategories();
        }

        protected void gvCategories_RowUpdating(
            object sender,
            GridViewUpdateEventArgs e)
        {
            int categoryID =
                Convert.ToInt32(
                    gvCategories.DataKeys[e.RowIndex].Value);

            string categoryName =
                ((TextBox)gvCategories.Rows[e.RowIndex]
                .Cells[1].Controls[0]).Text;

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    UPDATE Categories
                    SET CategoryName=@CategoryName
                    WHERE CategoryID=@CategoryID";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CategoryName",
                    categoryName);

                cmd.Parameters.AddWithValue(
                    "@CategoryID",
                    categoryID);

                cmd.ExecuteNonQuery();
            }

            gvCategories.EditIndex = -1;

            LoadCategories();
        }

        protected void gvCategories_RowDeleting(
            object sender,
            GridViewDeleteEventArgs e)
        {
            int categoryID =
                Convert.ToInt32(
                    gvCategories.DataKeys[e.RowIndex].Value);

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    UPDATE Categories
                    SET IsActive=0
                    WHERE CategoryID=@CategoryID";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@CategoryID",
                    categoryID);

                cmd.ExecuteNonQuery();
            }

            LoadCategories();
        }
    }
}