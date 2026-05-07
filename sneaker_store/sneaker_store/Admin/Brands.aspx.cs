using sneaker_store.DAL;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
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
                return;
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
                StringBuilder query = new StringBuilder();

                query.Append(@"
                    SELECT BrandID, BrandName, IsActive
                    FROM Brands
                    WHERE 1=1
                ");

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = conn;

                string search = txtSearch.Text.Trim();

                if (search != "")
                {
                    query.Append(" AND BrandName LIKE @Search ");
                    cmd.Parameters.AddWithValue("@Search", "%" + search + "%");
                }

                if (ddlStatus.SelectedValue != "")
                {
                    query.Append(" AND IsActive=@IsActive ");
                    cmd.Parameters.AddWithValue("@IsActive", ddlStatus.SelectedValue);
                }

                query.Append(" ORDER BY BrandID DESC ");

                cmd.CommandText = query.ToString();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvBrands.DataSource = dt;
                gvBrands.DataBind();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string brandName = txtBrandName.Text.Trim();

            if (brandName == "")
            {
                ShowMessage("Vui lòng nhập tên thương hiệu.", false);
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Brands
                    WHERE BrandName=@BrandName";

                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@BrandName", brandName);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    ShowMessage("Thương hiệu này đã tồn tại.", false);
                    return;
                }

                string query = @"
                    INSERT INTO Brands(BrandName, IsActive)
                    VALUES(@BrandName, 1)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BrandName", brandName);

                cmd.ExecuteNonQuery();
            }

            txtBrandName.Text = "";
            ShowMessage("Thêm thương hiệu thành công.", true);
            LoadBrands();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            LoadBrands();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ddlStatus.SelectedIndex = 0;
            LoadBrands();
        }

        protected void gvBrands_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvBrands.EditIndex = e.NewEditIndex;
            LoadBrands();
        }

        protected void gvBrands_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvBrands.EditIndex = -1;
            LoadBrands();
        }

        protected void gvBrands_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int brandID = Convert.ToInt32(gvBrands.DataKeys[e.RowIndex].Value);

            string brandName =
                ((TextBox)gvBrands.Rows[e.RowIndex].Cells[1].Controls[0]).Text.Trim();

            if (brandName == "")
            {
                ShowMessage("Tên thương hiệu không được để trống.", false);
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Brands
                    WHERE BrandName=@BrandName
                    AND BrandID<>@BrandID";

                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@BrandName", brandName);
                checkCmd.Parameters.AddWithValue("@BrandID", brandID);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    ShowMessage("Tên thương hiệu này đã tồn tại.", false);
                    return;
                }

                string query = @"
                    UPDATE Brands
                    SET BrandName=@BrandName
                    WHERE BrandID=@BrandID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@BrandName", brandName);
                cmd.Parameters.AddWithValue("@BrandID", brandID);

                cmd.ExecuteNonQuery();
            }

            gvBrands.EditIndex = -1;
            ShowMessage("Cập nhật thương hiệu thành công.", true);
            LoadBrands();
        }

        protected void gvBrands_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                int brandID = Convert.ToInt32(e.CommandArgument);

                using (SqlConnection conn = db.GetConnection())
                {
                    string query = @"
                        UPDATE Brands
                        SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END
                        WHERE BrandID=@BrandID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@BrandID", brandID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowMessage("Cập nhật trạng thái thương hiệu thành công.", true);
                LoadBrands();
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