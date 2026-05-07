<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="sneaker_store.Admin.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<div class="d-flex justify-content-between align-items-center mb-4">
    <div>
        <h2 class="fw-bold mb-1">Quản lý sản phẩm</h2>
        <p class="text-muted mb-0">Thêm, sửa, tìm kiếm, lọc và ẩn/hiện sản phẩm</p>
    </div>

    <a href="ImportProducts.aspx" class="btn btn-success">
        Import Excel
    </a>
</div>

<asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3 fw-bold"></asp:Label>

<div class="row g-4">

    <!-- ADD PRODUCT FORM -->
    <div class="col-lg-4">
        <div class="admin-box">

            <h5 class="fw-bold mb-4">Thêm sản phẩm</h5>

            <div class="mb-3">
                <label class="form-label">Tên sản phẩm</label>
                <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label">Giá bán</label>
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Giá gốc</label>
                    <asp:TextBox ID="txtOldPrice" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Tồn kho</label>
                    <asp:TextBox ID="txtStock" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Màu sắc</label>
                    <asp:TextBox ID="txtColor" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

            <div class="mb-3 mt-3">
                <label class="form-label">Danh mục</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>

            <div class="mb-3">
                <label class="form-label">Thương hiệu</label>
                <asp:DropDownList ID="ddlBrand" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>

            <div class="mb-3">
                <label class="form-label">Mô tả</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
            </div>

            <div class="mb-3">
                <label class="form-label">Ảnh sản phẩm</label>
                <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control" />
            </div>

            <div class="form-check mb-3">
                <asp:CheckBox ID="chkFeatured" runat="server" CssClass="form-check-input" />
                <label class="form-check-label">Sản phẩm nổi bật</label>
            </div>

            <div class="d-grid">
                <asp:Button ID="btnAdd"
                    runat="server"
                    Text="Thêm sản phẩm"
                    CssClass="btn btn-dark"
                    OnClick="btnAdd_Click" />
            </div>

        </div>
    </div>

    <!-- PRODUCT LIST -->
    <div class="col-lg-8">
        <div class="admin-box">

            <h5 class="fw-bold mb-4">Danh sách sản phẩm</h5>

            <div class="row g-3 mb-4">

                <div class="col-md-4">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Tìm tên sản phẩm"></asp:TextBox>
                </div>

                <div class="col-md-3">
                    <asp:DropDownList ID="ddlFilterCategory" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-3">
                    <asp:DropDownList ID="ddlFilterBrand" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-2">
                    <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">Tất cả</asp:ListItem>
                        <asp:ListItem Value="1">Đang bán</asp:ListItem>
                        <asp:ListItem Value="0">Đã ẩn</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <asp:Button ID="btnFilter"
                        runat="server"
                        Text="Lọc sản phẩm"
                        CssClass="btn btn-dark me-2"
                        OnClick="btnFilter_Click" />

                    <asp:Button ID="btnReset"
                        runat="server"
                        Text="Xóa lọc"
                        CssClass="btn btn-outline-secondary"
                        OnClick="btnReset_Click" />
                </div>

            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvProducts"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle"
                    DataKeyNames="ProductID"
                    OnRowCommand="gvProducts_RowCommand">

                    <Columns>
                        <asp:BoundField DataField="ProductID" HeaderText="ID" />

                        <asp:TemplateField HeaderText="Ảnh">
                            <ItemTemplate>
                                <img src='<%# GetImage(Eval("MainImage")) %>'
                                    style="width:70px;height:70px;object-fit:cover;border-radius:8px;" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Sản phẩm">
                            <ItemTemplate>
                                <b><%# Eval("ProductName") %></b>
                                <br />
                                <small class="text-muted">
                                    <%# Eval("BrandName") %> / <%# Eval("CategoryName") %>
                                </small>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Price" HeaderText="Giá" DataFormatString="{0:N0} VNĐ" />

                        <asp:BoundField DataField="Stock" HeaderText="Kho" />

                        <asp:TemplateField HeaderText="Nổi bật">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsFeatured"))
                                    ? "<span class='badge bg-success'>Có</span>"
                                    : "<span class='badge bg-secondary'>Không</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsActive"))
                                    ? "<span class='badge bg-success'>Đang bán</span>"
                                    : "<span class='badge bg-danger'>Đã ẩn</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>
                                <a href='ProductEdit.aspx?id=<%# Eval("ProductID") %>' class="btn btn-sm btn-dark mb-1">
                                    Sửa
                                </a>

                                <asp:Button ID="btnToggle"
                                    runat="server"
                                    Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Ẩn" : "Hiện" %>'
                                    CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-sm btn-danger mb-1" : "btn btn-sm btn-success mb-1" %>'
                                    CommandName="ToggleStatus"
                                    CommandArgument='<%# Eval("ProductID") %>' />
                                <asp:Button ID="btnDelete"
    runat="server"
    Text="Xóa"
    CssClass="btn btn-sm btn-outline-danger mb-1"
    CommandName="DeleteProduct"
    CommandArgument='<%# Eval("ProductID") %>'
    OnClientClick="return confirm('Bạn có chắc muốn xóa vĩnh viễn sản phẩm này không?');" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>
            </div>

        </div>
    </div>

</div>

</asp:Content>