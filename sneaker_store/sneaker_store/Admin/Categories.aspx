<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="sneaker_store.Admin.Categories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">

        <div>
            <h2 class="fw-bold mb-1">
                Quản lý danh mục
            </h2>

            <p class="text-muted mb-0">
                Quản lý danh mục sản phẩm
            </p>
        </div>

    </div>

    <div class="row g-4">

        <!-- FORM -->

        <div class="col-lg-4">

            <div class="admin-box">

                <h5 class="fw-bold mb-4">
                    Thêm danh mục
                </h5>

                <div class="mb-3">

                    <label class="form-label">
                        Tên danh mục
                    </label>

                    <asp:TextBox ID="txtCategoryName"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Nhập tên danh mục">
                    </asp:TextBox>

                </div>

                <div class="d-grid">

                    <asp:Button ID="btnAdd"
                        runat="server"
                        Text="Thêm danh mục"
                        CssClass="btn btn-dark"
                        OnClick="btnAdd_Click" />

                </div>

                <asp:Label ID="lblMessage"
                    runat="server"
                    CssClass="text-success mt-3 d-block">
                </asp:Label>

            </div>

        </div>

        <!-- TABLE -->

        <div class="col-lg-8">

            <div class="admin-box">

                <h5 class="fw-bold mb-4">
                    Danh sách danh mục
                </h5>

                <div class="table-responsive">

                    <asp:GridView ID="gvCategories"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-hover align-middle"
                        DataKeyNames="CategoryID"
                        OnRowEditing="gvCategories_RowEditing"
                        OnRowCancelingEdit="gvCategories_RowCancelingEdit"
                        OnRowUpdating="gvCategories_RowUpdating"
                        OnRowDeleting="gvCategories_RowDeleting">

                        <Columns>

                            <asp:BoundField DataField="CategoryID"
                                HeaderText="ID"
                                ReadOnly="True" />

                            <asp:BoundField DataField="CategoryName"
                                HeaderText="Tên danh mục" />

                            <asp:TemplateField HeaderText="Trạng thái">

                                <ItemTemplate>

                                    <%# Convert.ToBoolean(Eval("IsActive")) 
                                        ? "<span class='badge bg-success'>Hiển thị</span>" 
                                        : "<span class='badge bg-danger'>Ẩn</span>" %>

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:CommandField ShowEditButton="True"
                                EditText="Sửa"
                                UpdateText="Lưu"
                                CancelText="Hủy" />

                            <asp:CommandField ShowDeleteButton="True"
                                DeleteText="Ẩn" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </div>

</asp:Content>