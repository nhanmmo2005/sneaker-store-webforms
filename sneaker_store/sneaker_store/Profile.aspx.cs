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
                LoadDefaultAddress();
            }
        }

        private void LoadProfile()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT FullName, Email, Phone
                    FROM Users
                    WHERE UserID=@UserID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtFullName.Text = reader["FullName"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtPhone.Text = reader["Phone"].ToString();

                    txtReceiverName.Text = reader["FullName"].ToString();
                    txtReceiverPhone.Text = reader["Phone"].ToString();
                }
            }
        }

        private void LoadDefaultAddress()
        {
            using (SqlConnection conn = db.GetConnection())
            {
                string query = @"
                    SELECT TOP 1 ReceiverName, Phone, AddressDetail
                    FROM UserAddresses
                    WHERE UserID=@UserID
                    AND IsDefault=1
                    ORDER BY AddressID DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtReceiverName.Text = reader["ReceiverName"].ToString();
                    txtReceiverPhone.Text = reader["Phone"].ToString();
                    txtAddress.Text = reader["AddressDetail"].ToString();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            string receiverName = txtReceiverName.Text.Trim();
            string receiverPhone = txtReceiverPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (fullName == "" || phone == "")
            {
                ShowMessage("Vui lòng nhập họ tên và số điện thoại.", false);
                return;
            }

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                UpdateBasicProfile(conn, fullName, phone);

                if (receiverName != "" && receiverPhone != "" && address != "")
                {
                    SaveDefaultAddress(conn, receiverName, receiverPhone, address);
                }

                if (newPassword != "" || currentPassword != "" || confirmPassword != "")
                {
                    if (currentPassword == "" || newPassword == "" || confirmPassword == "")
                    {
                        ShowMessage("Nếu đổi mật khẩu, vui lòng nhập đầy đủ 3 ô mật khẩu.", false);
                        return;
                    }

                    if (newPassword != confirmPassword)
                    {
                        ShowMessage("Mật khẩu xác nhận không khớp.", false);
                        return;
                    }

                    bool currentPasswordOk = CheckCurrentPassword(conn, currentPassword);

                    if (!currentPasswordOk)
                    {
                        ShowMessage("Mật khẩu hiện tại không đúng.", false);
                        return;
                    }

                    UpdatePassword(conn, newPassword);
                }
            }

            Session["FullName"] = fullName;

            ShowMessage("Cập nhật thông tin thành công.", true);
        }

        private void UpdateBasicProfile(SqlConnection conn, string fullName, string phone)
        {
            string query = @"
                UPDATE Users
                SET FullName=@FullName,
                    Phone=@Phone
                WHERE UserID=@UserID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

            cmd.ExecuteNonQuery();
        }

        private void SaveDefaultAddress(SqlConnection conn, string receiverName, string receiverPhone, string address)
        {
            string resetQuery = @"
                UPDATE UserAddresses
                SET IsDefault=0
                WHERE UserID=@UserID";

            SqlCommand resetCmd = new SqlCommand(resetQuery, conn);
            resetCmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
            resetCmd.ExecuteNonQuery();

            string insertQuery = @"
                INSERT INTO UserAddresses
                (
                    UserID,
                    ReceiverName,
                    Phone,
                    AddressDetail,
                    IsDefault
                )
                VALUES
                (
                    @UserID,
                    @ReceiverName,
                    @Phone,
                    @AddressDetail,
                    1
                )";

            SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
            insertCmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
            insertCmd.Parameters.AddWithValue("@ReceiverName", receiverName);
            insertCmd.Parameters.AddWithValue("@Phone", receiverPhone);
            insertCmd.Parameters.AddWithValue("@AddressDetail", address);

            insertCmd.ExecuteNonQuery();
        }

        private bool CheckCurrentPassword(SqlConnection conn, string currentPassword)
        {
            string query = @"
                SELECT COUNT(*)
                FROM Users
                WHERE UserID=@UserID
                AND Password=@Password";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
            cmd.Parameters.AddWithValue("@Password", currentPassword);

            int count = Convert.ToInt32(cmd.ExecuteScalar());

            return count > 0;
        }

        private void UpdatePassword(SqlConnection conn, string newPassword)
        {
            string query = @"
                UPDATE Users
                SET Password=@Password
                WHERE UserID=@UserID";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Password", newPassword);
            cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);

            cmd.ExecuteNonQuery();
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