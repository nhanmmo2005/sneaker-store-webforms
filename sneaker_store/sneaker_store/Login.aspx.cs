using sneaker_store.DAL;
using System;
using System.Data.SqlClient;

namespace sneaker_store
{
    public partial class Login : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string account = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (account == "" || password == "")
            {
                lblMessage.Text = "Vui lòng nhập đầy đủ thông tin.";
                return;
            }

            // Ưu tiên kiểm tra admin trước
            if (LoginAdmin(account, password))
            {
                Response.Redirect("Admin/Dashboard.aspx");
                return;
            }

            // Nếu không phải admin thì kiểm tra user
            if (LoginUser(account, password))
            {
                Response.Redirect("Default.aspx");
                return;
            }

            lblMessage.Text = "Tài khoản hoặc mật khẩu không đúng.";
        }

        private bool LoginAdmin(string username, string password)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Admins
                    WHERE Username=@Username
                    AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session.Clear();

                    Session["AdminID"] = reader["AdminID"].ToString();
                    Session["AdminName"] = reader["FullName"].ToString();
                    Session["Role"] = "Admin";

                    return true;
                }
            }

            return false;
        }

        private bool LoginUser(string email, string password)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Users
                    WHERE Email=@Email
                    AND Password=@Password
                    AND IsActive=1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session.Clear();

                    Session["UserID"] = reader["UserID"].ToString();
                    Session["FullName"] = reader["FullName"].ToString();
                    Session["UserEmail"] = reader["Email"].ToString();
                    Session["Role"] = "User";

                    return true;
                }
            }

            return false;
        }
    }
}