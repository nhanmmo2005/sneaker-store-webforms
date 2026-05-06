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
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (email == "" || password == "")
            {
                lblMessage.Text = "Vui lòng nhập đầy đủ thông tin.";
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT *
                    FROM Users
                    WHERE Email=@Email
                    AND Password=@Password
                    AND IsActive=1";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session["UserID"] =
                        reader["UserID"].ToString();

                    Session["FullName"] =
                        reader["FullName"].ToString();

                    Session["UserEmail"] =
                        reader["Email"].ToString();

                    Response.Redirect("Default.aspx");
                }
                else
                {
                    lblMessage.Text =
                        "Email hoặc mật khẩu không đúng.";
                }
            }
        }
    }
}