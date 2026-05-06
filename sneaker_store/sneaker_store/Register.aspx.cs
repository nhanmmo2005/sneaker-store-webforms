using sneaker_store.DAL;
using System;
using System.Data.SqlClient;

namespace sneaker_store
{
    public partial class Register : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            if (
                fullName == "" ||
                email == "" ||
                phone == "" ||
                password == "" ||
                confirmPassword == ""
                )
            {
                lblMessage.Text = "Vui lòng nhập đầy đủ thông tin.";
                return;
            }

            if (password != confirmPassword)
            {
                lblMessage.Text = "Mật khẩu xác nhận không khớp.";
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string checkQuery =
                    "SELECT COUNT(*) FROM Users WHERE Email=@Email";

                SqlCommand checkCmd =
                    new SqlCommand(checkQuery, conn);

                checkCmd.Parameters.AddWithValue("@Email", email);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    lblMessage.Text = "Email đã tồn tại.";
                    return;
                }

                string insertQuery = @"
                    INSERT INTO Users
                    (
                        FullName,
                        Email,
                        Password,
                        Phone
                    )
                    VALUES
                    (
                        @FullName,
                        @Email,
                        @Password,
                        @Phone
                    )";

                SqlCommand cmd =
                    new SqlCommand(insertQuery, conn);

                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@Phone", phone);

                cmd.ExecuteNonQuery();

                Response.Redirect("Login.aspx");
            }
        }
    }
}