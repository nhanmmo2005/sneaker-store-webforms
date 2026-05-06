<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="sneaker_store.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="py-5">
        <div class="container">

            <div class="mb-4 text-center">
                <h1 class="fw-bold">Tất cả sản phẩm</h1>
                <p class="text-muted">Tìm kiếm và lựa chọn đôi giày phù hợp với phong cách của bạn</p>
            </div>

            <div class="row g-4">

                <!-- FILTER -->
                <div class="col-lg-3">
                    <div class="form-box">

                        <h5 class="fw-bold mb-3">Bộ lọc sản phẩm</h5>

                        <div class="mb-3">
                            <label class="form-label">Tìm kiếm</label>
                            <asp:TextBox ID="txtSearch"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Nhập tên giày">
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
                            <label class="form-label">Khoảng giá</label>
                            <asp:DropDownList ID="ddlPrice"
                                runat="server"
                                CssClass="form-select">
                                <asp:ListItem Value="">Tất cả giá</asp:ListItem>
                                <asp:ListItem Value="1">Dưới 2 triệu</asp:ListItem>
                                <asp:ListItem Value="2">Từ 2 - 4 triệu</asp:ListItem>
                                <asp:ListItem Value="3">Trên 4 triệu</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <div class="d-grid gap-2">
                            <asp:Button ID="btnFilter"
                                runat="server"
                                Text="Lọc sản phẩm"
                                CssClass="btn btn-dark"
                                OnClick="btnFilter_Click" />

                            <asp:Button ID="btnReset"
                                runat="server"
                                Text="Xóa bộ lọc"
                                CssClass="btn btn-outline-secondary"
                                OnClick="btnReset_Click" />
                        </div>

                    </div>
                </div>

                <!-- PRODUCTS -->
                <div class="col-lg-9">

                    <div class="d-flex justify-content-between align-items-center mb-3">
                        <h5 class="fw-bold mb-0">
                            Danh sách sản phẩm
                        </h5>

                        <span class="text-muted">
                            <asp:Literal ID="litTotal" runat="server"></asp:Literal>
                        </span>
                    </div>

                    <asp:Panel ID="pnlNoProduct" runat="server" Visible="false">
                        <div class="alert alert-warning">
                            Không tìm thấy sản phẩm phù hợp.
                        </div>
                    </asp:Panel>

                    <div class="row g-4">

                        <asp:Repeater ID="rptProducts" runat="server">
                            <ItemTemplate>

                                <div class="col-lg-4 col-md-6">
                                    <div class="product-card">

                                        <img src='<%# GetImage(Eval("MainImage")) %>'
                                            class="product-img" />

                                        <div class="product-body">

                                            <div class="d-flex justify-content-between mb-2">
                                                <span class="badge bg-dark">
                                                    <%# Eval("BrandName") %>
                                                </span>

                                                <span class="badge bg-secondary">
                                                    <%# Eval("CategoryName") %>
                                                </span>
                                            </div>

                                            <div class="product-name">
                                                <%# Eval("ProductName") %>
                                            </div>

                                            <div class="mt-2">
                                                <span class="product-price">
                                                    <%# String.Format("{0:N0} VNĐ", Eval("Price")) %>
                                                </span>

                                                <br />

                                                <span class="old-price">
                                                    <%# Eval("OldPrice") == DBNull.Value ? "" : String.Format("{0:N0} VNĐ", Eval("OldPrice")) %>
                                                </span>
                                            </div>

                                            <div class="mt-2 text-muted small">
                                                Kho còn:
                                                <%# Eval("Stock") %>
                                            </div>

                                            <div class="mt-3 d-grid">
                                                <a href='ProductDetail.aspx?id=<%# Eval("ProductID") %>'
                                                    class="btn btn-dark">
                                                    Xem chi tiết
                                                </a>
                                            </div>

                                        </div>

                                    </div>
                                </div>

                            </ItemTemplate>
                        </asp:Repeater>

                    </div>

                </div>

            </div>

        </div>
    </section>

</asp:Content>