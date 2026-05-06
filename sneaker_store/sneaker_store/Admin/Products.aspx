<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="sneaker_store.Admin.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <div class="d-flex justify-content-between align-items-center mb-4">

        <div>
            <h2 class="fw-bold mb-1">
                Quản lý sản phẩm
            </h2>

            <p class="text-muted mb-0">
                Quản lý toàn bộ sản phẩm giày
            </p>
        </div>

    </div>

    <div class="row g-4">

        <!-- FORM -->

        <div class="col-lg-4">

            <div class="admin-box">

                <h5 class="fw-bold mb-4">
                    Thêm sản phẩm
                </h5>

                <div class="mb-3">
                    <label class="form-label">Tên sản phẩm</label>

                    <asp:TextBox ID="txtProductName"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="mb-3">
                    <label class="form-label">Giá bán</label>

                    <asp:TextBox ID="txtPrice"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="mb-3">
                    <label class="form-label">Giá gốc</label>

                    <asp:TextBox ID="txtOldPrice"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="mb-3">
                    <label class="form-label">Tồn kho</label>

                    <asp:TextBox ID="txtStock"
                        runat="server"
                        CssClass="form-control">
                    </asp:TextBox>
                </div>

                <div class="mb-3">
                    <label class="form-label">Danh mục</label>

                    <asp:DropDownList ID="ddlCategory"
                        runat="server"
                        CssClass="form-select">
                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label class="form-label">Thương hiệu</label>

                    <asp:DropDownList ID="ddlBrand"
                        runat="server"
                        CssClass="form-select">
                    </asp:DropDownList>
                </div>

                <div class="mb-3">
                    <label class="form-label">Mô tả</label>

                    <asp:TextBox ID="txtDescription"
                        runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="4">
                    </asp:TextBox>
                </div>

                <div class="mb-3">
                    <label class="form-label">Ảnh sản phẩm</label>

                    <asp:FileUpload ID="fuImage"
                        runat="server"
                        CssClass="form-control" />
                </div>

                <div class="form-check mb-3">

                    <asp:CheckBox ID="chkFeatured"
                        runat="server"
                        CssClass="form-check-input" />

                    <label class="form-check-label">
                        Sản phẩm nổi bật
                    </label>

                </div>

                <div class="d-grid">

                    <asp:Button ID="btnAdd"
                        runat="server"
                        Text="Thêm sản phẩm"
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
                    Danh sách sản phẩm
                </h5>

                <div class="table-responsive">

                    <asp:GridView ID="gvProducts"
                        runat="server"
                        AutoGenerateColumns="False"
                        CssClass="table table-hover align-middle"
                        DataKeyNames="ProductID"
                        OnRowDeleting="gvProducts_RowDeleting">

                        <Columns>

                            <asp:BoundField DataField="ProductID"
                                HeaderText="ID" />

                            <asp:TemplateField HeaderText="Ảnh">

                                <ItemTemplate>

                                    <img src='<%# Eval("MainImage") %>' />

                                </ItemTemplate>

                            </asp:TemplateField>

                            <asp:BoundField DataField="ProductName"
                                HeaderText="Tên sản phẩm" />

                            <asp:BoundField DataField="Price"
                                HeaderText="Giá bán"
                                DataFormatString="{0:N0} VNĐ" />

                            <asp:BoundField DataField="Stock"
                                HeaderText="Kho" />

                            <asp:BoundField DataField="CategoryName"
                                HeaderText="Danh mục" />

                            <asp:BoundField DataField="BrandName"
                                HeaderText="Brand" />

                            <asp:TemplateField HeaderText="Nổi bật">

                                <ItemTemplate>

                                    <%# Convert.ToBoolean(Eval("IsFeatured"))
                                        ? "<span class='badge bg-success'>YES</span>"
                                        : "<span class='badge bg-secondary'>NO</span>" %>

                                </ItemTemplate>

                            </asp:TemplateField>

                           <asp:TemplateField HeaderText="Thao tác">
    <ItemTemplate>
        <a href='ProductEdit.aspx?id=<%# Eval("ProductID") %>' class="btn btn-sm btn-dark me-2">
            Sửa
        </a>

        <asp:Button ID="btnHide"
            runat="server"
            Text="Ẩn"
            CssClass="btn btn-sm btn-danger"
            CommandName="Delete"
            OnClientClick="return confirm('Bạn có chắc muốn ẩn sản phẩm này?');" />
    </ItemTemplate>
</asp:TemplateField>

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </div>

</asp:Content>