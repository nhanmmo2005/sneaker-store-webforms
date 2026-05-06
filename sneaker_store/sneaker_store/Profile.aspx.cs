using sneaker_store.DAL;
using System;
using System.Data.SqlClient;

namespace sneaker_store
{
    public partial class Profile : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT
                        FullName,
                        Email,
                        Phone
                    FROM Users
                    WHERE UserID=@UserID";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue(
                    "@UserID",
                    Session["UserID"]);

                conn.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtFullName.Text =
                        reader["FullName"].ToString();

                    txtEmail.Text =
                        reader["Email"].ToString();

                    txtPhone.Text =
                        reader["Phone"].ToString();
                }
            }
        }

        protected void btnSave_Click(
            object sender,
            EventArgs e)
        {
            string fullName =
                txtFullName.Text.Trim();

            string phone =
                txtPhone.Text.Trim();

            string currentPassword =
                txtCurrentPassword.Text;

            string newPassword =
                txtNewPassword.Text;

            string confirmPassword =
                txtConfirmPassword.Text;

            using (SqlConnection conn =
                db.GetConnection())
            {
                conn.Open();

                if (newPassword != "")
                {
                    if (newPassword != confirmPassword)
                    {
                        ShowMessage(
                            "Mật khẩu xác nhận không khớp.",
                            false);

                        return;
                    }

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM Users
                        WHERE UserID=@UserID
                        AND Password=@Password";

                    SqlCommand checkCmd =
                        new SqlCommand(
                            checkQuery,
                            conn);

                    checkCmd.Parameters.AddWithValue(
                        "@UserID",
                        Session["UserID"]);

                    checkCmd.Parameters.AddWithValue(
                        "@Password",
                        currentPassword);

                    int count =
                        Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                    if (count == 0)
                    {
                        ShowMessage(
                            "Mật khẩu hiện tại không đúng.",
                            false);

                        return;
                    }

                    string updatePassword = @"
                        UPDATE Users
                        SET
                            FullName=@FullName,
                            Phone=@Phone,
                            Password=@NewPassword
                        WHERE UserID=@UserID";

                    SqlCommand cmd =
                        new SqlCommand(
                            updatePassword,
                            conn);

                    cmd.Parameters.AddWithValue(
                        "@FullName",
                        fullName);

                    cmd.Parameters.AddWithValue(
                        "@Phone",
                        phone);

                    cmd.Parameters.AddWithValue(
                        "@NewPassword",
                        newPassword);

                    cmd.Parameters.AddWithValue(
                        "@UserID",
                        Session["UserID"]);

                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string updateQuery = @"
                        UPDATE Users
                        SET
                            FullName=@FullName,
                            Phone=@Phone
                        WHERE UserID=@UserID";

                    SqlCommand cmd =
                        new SqlCommand(
                            updateQuery,
                            conn);

                    cmd.Parameters.AddWithValue(
                        "@FullName",
                        fullName);

                    cmd.Parameters.AddWithValue(
                        "@Phone",
                        phone);

                    cmd.Parameters.AddWithValue(
                        "@UserID",
                        Session["UserID"]);

                    cmd.ExecuteNonQuery();
                }
            }

            ShowMessage(
                "Cập nhật thông tin thành công.",
                true);
        }

        private void ShowMessage(
            string message,
            bool success)
        {
            lblMessage.CssClass =
                success
                ? "d-block mb-3 fw-bold text-success"
                : "d-block mb-3 fw-bold text-danger";

            lblMessage.Text = message;
        }
    }
}