using sneaker_store.DAL;
using System;
using System.Data.SqlClient;

namespace sneaker_store.Admin
{
    public partial class Login : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (username == "" || password == "")
            {
                lblMessage.Text = "Please enter full information.";
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT *
                    FROM Admins
                    WHERE Username=@Username
                    AND Password=@Password";

                SqlCommand cmd =
                    new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    Session["AdminID"] =
                        reader["AdminID"].ToString();

                    Session["AdminName"] =
                        reader["FullName"].ToString();

                    Response.Redirect("Dashboard.aspx");
                }
                else
                {
                    lblMessage.Text =
                        "Invalid username or password.";
                }
            }
        }
    }
}