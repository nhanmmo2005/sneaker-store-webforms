<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Brands.aspx.cs" Inherits="sneaker_store.Admin.Brands" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<div class="d-flex justify-content-between align-items-center mb-4">
    <div>
        <h2 class="fw-bold mb-1">Quản lý thương hiệu</h2>
        <p class="text-muted mb-0">Thêm, sửa, tìm kiếm và ẩn/hiện thương hiệu</p>
    </div>
</div>

<asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3 fw-bold"></asp:Label>

<div class="row g-4">

    <div class="col-lg-4">
        <div class="admin-box">
            <h5 class="fw-bold mb-4">Thêm thương hiệu</h5>

            <div class="mb-3">
                <label class="form-label">Tên thương hiệu</label>
                <asp:TextBox ID="txtBrandName"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Ví dụ: Nike, Adidas, Puma">
                </asp:TextBox>
            </div>

            <div class="d-grid">
                <asp:Button ID="btnAdd"
                    runat="server"
                    Text="Thêm thương hiệu"
                    CssClass="btn btn-dark"
                    OnClick="btnAdd_Click" />
            </div>
        </div>
    </div>

    <div class="col-lg-8">
        <div class="admin-box">

            <h5 class="fw-bold mb-4">Danh sách thương hiệu</h5>

            <div class="row g-3 mb-4">
                <div class="col-md-6">
                    <asp:TextBox ID="txtSearch"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Tìm tên thương hiệu">
                    </asp:TextBox>
                </div>

                <div class="col-md-3">
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                        <asp:ListItem Value="">Tất cả</asp:ListItem>
                        <asp:ListItem Value="1">Đang hiển thị</asp:ListItem>
                        <asp:ListItem Value="0">Đã ẩn</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="col-md-3">
                    <asp:Button ID="btnFilter"
                        runat="server"
                        Text="Lọc"
                        CssClass="btn btn-dark me-2"
                        OnClick="btnFilter_Click" />

                    <asp:Button ID="btnReset"
                        runat="server"
                        Text="Xóa"
                        CssClass="btn btn-outline-secondary"
                        OnClick="btnReset_Click" />
                </div>
            </div>

            <div class="table-responsive">
                <asp:GridView ID="gvBrands"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle"
                    DataKeyNames="BrandID"
                    OnRowEditing="gvBrands_RowEditing"
                    OnRowCancelingEdit="gvBrands_RowCancelingEdit"
                    OnRowUpdating="gvBrands_RowUpdating"
                    OnRowCommand="gvBrands_RowCommand">

                    <Columns>
                        <asp:BoundField DataField="BrandID"
                            HeaderText="ID"
                            ReadOnly="True" />

                        <asp:BoundField DataField="BrandName"
                            HeaderText="Tên thương hiệu" />

                        <asp:TemplateField HeaderText="Trạng thái">
                            <ItemTemplate>
                                <%# Convert.ToBoolean(Eval("IsActive"))
                                    ? "<span class='badge bg-success'>Đang hiển thị</span>"
                                    : "<span class='badge bg-danger'>Đã ẩn</span>" %>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:CommandField ShowEditButton="True"
                            EditText="Sửa"
                            UpdateText="Lưu"
                            CancelText="Hủy" />

                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>
                                <asp:Button ID="btnToggle"
                                    runat="server"
                                    Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Ẩn" : "Hiện lại" %>'
                                    CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-sm btn-danger" : "btn btn-sm btn-success" %>'
                                    CommandName="ToggleStatus"
                                    CommandArgument='<%# Eval("BrandID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                </asp:GridView>
            </div>

        </div>
    </div>

</div>

</asp:Content>