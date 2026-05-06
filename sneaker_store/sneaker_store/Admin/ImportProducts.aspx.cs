using sneaker_store.DAL;
using ExcelDataReader;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;

namespace sneaker_store.Admin
{
    public partial class ImportProducts : System.Web.UI.Page
    {
        DbContext db = new DbContext();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["AdminID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (!fuExcel.HasFile)
            {
                ShowMessage("Vui lòng chọn file Excel.", false);
                return;
            }

            string extension = Path.GetExtension(fuExcel.FileName).ToLower();

            if (extension != ".xls" && extension != ".xlsx")
            {
                ShowMessage("Chỉ hỗ trợ file Excel .xls hoặc .xlsx.", false);
                return;
            }

            try
            {
                DataTable dt = ReadExcelToDataTable();

                if (dt == null || dt.Rows.Count == 0)
                {
                    ShowMessage("File Excel không có dữ liệu.", false);
                    return;
                }

                Session["ExcelData"] = dt;

                BindPreview(dt);
                BindMappingColumns(dt);

                pnlMapping.Visible = true;

                ShowMessage("Đọc file Excel thành công. Hãy chọn cột tương ứng để import.", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Lỗi đọc Excel: " + ex.Message, false);
            }
        }

        private DataTable ReadExcelToDataTable()
        {
            DataTable dt = new DataTable();

            using (Stream stream = fuExcel.FileContent)
            {
                using (IExcelDataReader reader = ExcelReaderFactory.CreateReader(stream))
                {
                    bool isHeaderRow = true;

                    while (reader.Read())
                    {
                        if (isHeaderRow)
                        {
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                string columnName = "";

                                if (reader.GetValue(i) != null)
                                {
                                    columnName = reader.GetValue(i).ToString().Trim();
                                }

                                if (columnName == "")
                                {
                                    columnName = "Column" + (i + 1);
                                }

                                if (dt.Columns.Contains(columnName))
                                {
                                    columnName = columnName + "_" + (i + 1);
                                }

                                dt.Columns.Add(columnName);
                            }

                            isHeaderRow = false;
                        }
                        else
                        {
                            DataRow row = dt.NewRow();
                            bool hasData = false;

                            for (int i = 0; i < dt.Columns.Count; i++)
                            {
                                object value = null;

                                if (i < reader.FieldCount)
                                {
                                    value = reader.GetValue(i);
                                }

                                string text = value == null ? "" : value.ToString().Trim();

                                if (text != "")
                                {
                                    hasData = true;
                                }

                                row[i] = text;
                            }

                            if (hasData)
                            {
                                dt.Rows.Add(row);
                            }
                        }
                    }
                }
            }

            return dt;
        }

        private void BindPreview(DataTable dt)
        {
            DataTable preview = dt.Clone();

            int maxRows = dt.Rows.Count > 10 ? 10 : dt.Rows.Count;

            for (int i = 0; i < maxRows; i++)
            {
                preview.ImportRow(dt.Rows[i]);
            }

            gvPreview.DataSource = preview;
            gvPreview.DataBind();
        }

        private void BindMappingColumns(DataTable dt)
        {
            ClearDropdowns();

            AddDefaultItemToDropdowns();

            foreach (DataColumn col in dt.Columns)
            {
                AddColumnToDropdowns(col.ColumnName);
            }

            AutoSelectColumn(ddlName, "name", "ten", "tên", "product", "san pham", "sản phẩm");
            AutoSelectColumn(ddlPrice, "price", "gia", "giá", "gia ban", "giá bán");
            AutoSelectColumn(ddlOldPrice, "oldprice", "old price", "gia goc", "giá gốc", "gia cu", "giá cũ");
            AutoSelectColumn(ddlStock, "stock", "ton", "tồn", "quantity", "so luong", "số lượng", "sl");
            AutoSelectColumn(ddlDescription, "description", "desc", "mo ta", "mô tả");
            AutoSelectColumn(ddlColor, "color", "mau", "màu", "mau sac", "màu sắc");
            AutoSelectColumn(ddlCategory, "category", "danh muc", "danh mục", "loai", "loại");
            AutoSelectColumn(ddlBrand, "brand", "thuong hieu", "thương hiệu", "hang", "hãng");
            AutoSelectColumn(ddlImage, "image", "anh", "ảnh", "hinh", "hình", "url");
        }

        private void ClearDropdowns()
        {
            ddlName.Items.Clear();
            ddlPrice.Items.Clear();
            ddlOldPrice.Items.Clear();
            ddlStock.Items.Clear();
            ddlDescription.Items.Clear();
            ddlColor.Items.Clear();
            ddlCategory.Items.Clear();
            ddlBrand.Items.Clear();
            ddlImage.Items.Clear();
        }

        private void AddDefaultItemToDropdowns()
        {
            AddDefaultItem(ddlName);
            AddDefaultItem(ddlPrice);
            AddDefaultItem(ddlOldPrice);
            AddDefaultItem(ddlStock);
            AddDefaultItem(ddlDescription);
            AddDefaultItem(ddlColor);
            AddDefaultItem(ddlCategory);
            AddDefaultItem(ddlBrand);
            AddDefaultItem(ddlImage);
        }

        private void AddDefaultItem(DropDownList ddl)
        {
            ddl.Items.Add(new ListItem("-- Không import --", ""));
        }

        private void AddColumnToDropdowns(string columnName)
        {
            ddlName.Items.Add(new ListItem(columnName, columnName));
            ddlPrice.Items.Add(new ListItem(columnName, columnName));
            ddlOldPrice.Items.Add(new ListItem(columnName, columnName));
            ddlStock.Items.Add(new ListItem(columnName, columnName));
            ddlDescription.Items.Add(new ListItem(columnName, columnName));
            ddlColor.Items.Add(new ListItem(columnName, columnName));
            ddlCategory.Items.Add(new ListItem(columnName, columnName));
            ddlBrand.Items.Add(new ListItem(columnName, columnName));
            ddlImage.Items.Add(new ListItem(columnName, columnName));
        }

        private void AutoSelectColumn(DropDownList ddl, params string[] keywords)
        {
            foreach (ListItem item in ddl.Items)
            {
                string text = item.Text.ToLower();

                foreach (string keyword in keywords)
                {
                    if (text.Contains(keyword.ToLower()))
                    {
                        ddl.SelectedValue = item.Value;
                        return;
                    }
                }
            }
        }

        protected void btnImport_Click(object sender, EventArgs e)
        {
            DataTable dt = Session["ExcelData"] as DataTable;

            if (dt == null)
            {
                ShowMessage("Không tìm thấy dữ liệu Excel. Vui lòng upload lại.", false);
                return;
            }

            if (ddlName.SelectedValue == "" || ddlPrice.SelectedValue == "")
            {
                ShowMessage("Bắt buộc phải chọn cột Tên sản phẩm và Giá bán.", false);
                return;
            }

            int successCount = 0;
            int errorCount = 0;

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                foreach (DataRow row in dt.Rows)
                {
                    try
                    {
                        string productName = GetCell(row, ddlName);
                        string priceText = GetCell(row, ddlPrice);

                        if (productName == "" || priceText == "")
                        {
                            errorCount++;
                            continue;
                        }

                        decimal price;

                        if (!TryParseMoney(priceText, out price))
                        {
                            errorCount++;
                            continue;
                        }

                        decimal oldPrice = price;

                        if (ddlOldPrice.SelectedValue != "")
                        {
                            decimal parsedOldPrice;

                            if (TryParseMoney(GetCell(row, ddlOldPrice), out parsedOldPrice))
                            {
                                oldPrice = parsedOldPrice;
                            }
                        }

                        int stock = 0;

                        if (ddlStock.SelectedValue != "")
                        {
                            int parsedStock;

                            if (int.TryParse(NormalizeNumber(GetCell(row, ddlStock)), out parsedStock))
                            {
                                stock = parsedStock;
                            }
                        }

                        string description = GetCell(row, ddlDescription);
                        string color = GetCell(row, ddlColor);
                        string image = GetCell(row, ddlImage);

                        int categoryID = 1;
                        string categoryName = GetCell(row, ddlCategory);

                        if (categoryName != "")
                        {
                            categoryID = GetOrCreateCategory(conn, categoryName);
                        }

                        int brandID = 1;
                        string brandName = GetCell(row, ddlBrand);

                        if (brandName != "")
                        {
                            brandID = GetOrCreateBrand(conn, brandName);
                        }

                        InsertProduct(
                            conn,
                            productName,
                            price,
                            oldPrice,
                            stock,
                            description,
                            color,
                            image,
                            categoryID,
                            brandID
                        );

                        successCount++;
                    }
                    catch
                    {
                        errorCount++;
                    }
                }
            }

            Session["ExcelData"] = null;
            pnlMapping.Visible = false;
            gvPreview.DataSource = null;
            gvPreview.DataBind();

            ShowMessage("Import xong. Thành công: " + successCount + " sản phẩm. Lỗi: " + errorCount + " dòng.", true);
        }

        private string GetCell(DataRow row, DropDownList ddl)
        {
            if (ddl.SelectedValue == "")
            {
                return "";
            }

            if (!row.Table.Columns.Contains(ddl.SelectedValue))
            {
                return "";
            }

            return row[ddl.SelectedValue].ToString().Trim();
        }

        private bool TryParseMoney(string input, out decimal result)
        {
            input = NormalizeNumber(input);

            return decimal.TryParse(input, out result);
        }

        private string NormalizeNumber(string input)
        {
            if (input == null)
            {
                return "0";
            }

            return input
                .Replace("VNĐ", "")
                .Replace("VND", "")
                .Replace("vnđ", "")
                .Replace("vnd", "")
                .Replace(",", "")
                .Replace(".", "")
                .Replace(" ", "")
                .Trim();
        }

        private int GetOrCreateCategory(SqlConnection conn, string categoryName)
        {
            string checkQuery = @"
                SELECT CategoryID
                FROM Categories
                WHERE CategoryName=@CategoryName";

            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@CategoryName", categoryName);

            object result = checkCmd.ExecuteScalar();

            if (result != null)
            {
                return Convert.ToInt32(result);
            }

            string insertQuery = @"
                INSERT INTO Categories(CategoryName, IsActive)
                OUTPUT INSERTED.CategoryID
                VALUES(@CategoryName, 1)";

            SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
            insertCmd.Parameters.AddWithValue("@CategoryName", categoryName);

            return Convert.ToInt32(insertCmd.ExecuteScalar());
        }

        private int GetOrCreateBrand(SqlConnection conn, string brandName)
        {
            string checkQuery = @"
                SELECT BrandID
                FROM Brands
                WHERE BrandName=@BrandName";

            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            checkCmd.Parameters.AddWithValue("@BrandName", brandName);

            object result = checkCmd.ExecuteScalar();

            if (result != null)
            {
                return Convert.ToInt32(result);
            }

            string insertQuery = @"
                INSERT INTO Brands(BrandName, IsActive)
                OUTPUT INSERTED.BrandID
                VALUES(@BrandName, 1)";

            SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
            insertCmd.Parameters.AddWithValue("@BrandName", brandName);

            return Convert.ToInt32(insertCmd.ExecuteScalar());
        }

        private void InsertProduct(
            SqlConnection conn,
            string productName,
            decimal price,
            decimal oldPrice,
            int stock,
            string description,
            string color,
            string image,
            int categoryID,
            int brandID)
        {
            string query = @"
                INSERT INTO Products
                (
                    ProductName,
                    Price,
                    OldPrice,
                    Stock,
                    Description,
                    Color,
                    MainImage,
                    CategoryID,
                    BrandID,
                    IsFeatured,
                    IsActive
                )
                VALUES
                (
                    @ProductName,
                    @Price,
                    @OldPrice,
                    @Stock,
                    @Description,
                    @Color,
                    @MainImage,
                    @CategoryID,
                    @BrandID,
                    @IsFeatured,
                    @IsActive
                )";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@ProductName", productName);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@OldPrice", oldPrice);
            cmd.Parameters.AddWithValue("@Stock", stock);
            cmd.Parameters.AddWithValue("@Description", description);
            cmd.Parameters.AddWithValue("@Color", color);
            cmd.Parameters.AddWithValue("@MainImage", image);
            cmd.Parameters.AddWithValue("@CategoryID", categoryID);
            cmd.Parameters.AddWithValue("@BrandID", brandID);
            cmd.Parameters.AddWithValue("@IsFeatured", false);
            cmd.Parameters.AddWithValue("@IsActive", true);

            cmd.ExecuteNonQuery();
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.CssClass = success
                ? "d-block mt-3 fw-bold text-success"
                : "d-block mt-3 fw-bold text-danger";

            lblMessage.Text = message;
        }
    }
}