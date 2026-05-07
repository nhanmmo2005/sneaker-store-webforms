using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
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
                return;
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
                StringBuilder query = new StringBuilder();

                query.Append(@"
                    SELECT CategoryID, CategoryName, IsActive
                    FROM Categories
                    WHERE 1=1
                ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                string search = txtSearch.Text.Trim();

                if (search != "")
                {
                    query.Append(" AND CategoryName LIKE @Search ");
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                if (ddlStatus.SelectedValue != "")
                {
                    query.Append(" AND IsActive=@IsActive ");
                    cmd.Parameters.AddWithValue("@IsActive", ddlStatus.SelectedValue);
                }

                query.Append(" ORDER BY CategoryID DESC ");

                cmd.CommandText = query.ToString();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvCategories.DataSource = dt;
                gvCategories.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string categoryName = txtCategoryName.Text.Trim();

            if (categoryName == "")
            {
                ShowMessage("Vui lòng nhập tên danh mục.", false);
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Categories
                    WHERE CategoryName=@CategoryName";

                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@CategoryName", categoryName);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    ShowMessage("Danh mục này đã tồn tại.", false);
                    return;
                }

                string query = @"
                    INSERT INTO Categories(CategoryName, IsActive)
                    VALUES(@CategoryName, 1)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoryName", categoryName);

                cmd.ExecuteNonQuery();
            }

            txtCategoryName.Text = "";
            ShowMessage("Thêm danh mục thành công.", true);
            LoadCategories();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadCategories();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlStatus.SelectedIndex = 0;
            LoadCategories();
        }

        protected void gvCategories_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvCategories.EditIndex = e.NewEditIndex;
            LoadCategories();
        }

        protected void gvCategories_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvCategories.EditIndex = -1;
            LoadCategories();
        }

        protected void gvCategories_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int categoryID = Convert.ToInt32(gvCategories.DataKeys[e.RowIndex].Value);

            string categoryName =
                ((TextBox)gvCategories.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();

            if (categoryName == "")
            {
                ShowMessage("Tên danh mục không được để trống.", false);
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Categories
                    WHERE CategoryName=@CategoryName
                    AND CategoryID<>@CategoryID";

                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@CategoryName", categoryName);
                checkCmd.Parameters.AddWithValue("@CategoryID", categoryID);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    ShowMessage("Tên danh mục này đã tồn tại.", false);
                    return;
                }

                string query = @"
                    UPDATE Categories
                    SET CategoryName=@CategoryName
                    WHERE CategoryID=@CategoryID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CategoryName", categoryName);
                cmd.Parameters.AddWithValue("@CategoryID", categoryID);

                cmd.ExecuteNonQuery();
            }

            gvCategories.EditIndex = -1;
            ShowMessage("Cập nhật danh mục thành công.", true);
            LoadCategories();
        }

        protected void gvCategories_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                int categoryID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = db.GetConnection())
                {
                    string query = @"
                        UPDATE Categories
                        SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                        WHERE CategoryID=@CategoryID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowMessage("Cập nhật trạng thái danh mục thành công.", true);
                LoadCategories();
            }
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