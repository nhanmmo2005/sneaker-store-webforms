<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="sneaker_store.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="us-home-banner">
        <div class="container">
            <div class="us-banner-box">

                <div class="us-banner-content">
                    <span>URBANSTEP 2026</span>

                    <h1>Giày sneaker chính hãng cho phong cách mỗi ngày</h1>

                    <p>
                        Khám phá các mẫu Nike, Adidas, Converse, New Balance và nhiều sản phẩm đang có sẵn tại UrbanStep.
                    </p>

                    <div class="mt-4">
                        <a href="Products.aspx" class="btn btn-danger btn-lg px-4">Mua ngay</a>
                        <a href="#latest-products" class="btn btn-outline-light btn-lg px-4 ms-2">Xem sản phẩm</a>
                    </div>
                </div>

                <div class="us-banner-img">
                    <img src="https://images.unsplash.com/photo-1542291026-7eec264c27ff?q=80&w=1200&auto=format&fit=crop" />
                </div>

            </div>
        </div>
    </section>

    <section class="us-policy-section">
        <div class="container">
            <div class="row g-3">

                <div class="col-md-3 col-6">
                    <div class="us-policy-card">
                        <i class="fa-solid fa-truck-fast"></i>
                        <b>FREESHIP</b>
                        <span>Miễn phí ship cho mọi đơn hàng</span>
                    </div>
                </div>

                <div class="col-md-3 col-6">
                    <div class="us-policy-card">
                        <i class="fa-solid fa-rotate-left"></i>
                        <b>ĐỔI TRẢ</b>
                        <span>Trong vòng 7 ngày</span>
                    </div>
                </div>

                <div class="col-md-3 col-6">
                    <div class="us-policy-card">
                        <i class="fa-solid fa-money-bill-wave"></i>
                        <b>COD</b>
                        <span>Thanh toán khi nhận hàng</span>
                    </div>
                </div>

                <div class="col-md-3 col-6">
                    <div class="us-policy-card">
                        <i class="fa-solid fa-headset"></i>
                        <b>SUPPORT</b>
                        <span>Hỗ trợ khách hàng</span>
                    </div>
                </div>

            </div>
        </div>
    </section>

    <section class="us-category-section">
        <div class="container">

            <div class="us-section-head">
                <h2>Danh mục nổi bật</h2>
                <p>Chọn nhanh dòng sản phẩm bạn quan tâm</p>
            </div>

            <div class="row g-3">

                <div class="col-lg-3 col-6">
                    <a href="Products.aspx?categoryName=Sneaker" class="us-category-card">
                        <span><i class="fa-solid fa-shoe-prints"></i></span>
                        <b>Sneaker</b>
                    </a>
                </div>

                <div class="col-lg-3 col-6">
                    <a href="Products.aspx?categoryName=Running" class="us-category-card">
                        <span><i class="fa-solid fa-person-running"></i></span>
                        <b>Running</b>
                    </a>
                </div>

                <div class="col-lg-3 col-6">
                    <a href="Products.aspx?categoryName=Basketball" class="us-category-card">
                        <span><i class="fa-solid fa-basketball"></i></span>
                        <b>Basketball</b>
                    </a>
                </div>

                <div class="col-lg-3 col-6">
                    <a href="Products.aspx?categoryName=Lifestyle" class="us-category-card">
                        <span><i class="fa-solid fa-fire"></i></span>
                        <b>Lifestyle</b>
                    </a>
                </div>

            </div>
        </div>
    </section>

    <section class="us-products-section">
        <div class="container">

            <div class="us-section-title-row">
                <div>
                    <h2>Sản phẩm nổi bật</h2>
                    <p>Các mẫu giày đang được quan tâm nhiều</p>
                </div>

                <a href="Products.aspx">Xem tất cả</a>
            </div>

            <asp:Panel ID="pnlNoFeatured" runat="server" Visible="false">
                <div class="alert alert-warning">Chưa có sản phẩm nổi bật.</div>
            </asp:Panel>

            <div class="row g-3">

                <asp:Repeater ID="rptFeaturedProducts" runat="server">
                    <ItemTemplate>

                        <div class="col-lg-3 col-md-4 col-6">
                            <div class="us-product-card">

                                <div class="us-product-img-wrap">
                                    <span class="us-product-badge">Hot</span>
                                    <img src='<%# GetImage(Eval("MainImage")) %>' />
                                </div>

                                <div class="us-product-info">
                                    <div class="us-product-meta">
                                        <%# Eval("BrandName") %> / <%# Eval("CategoryName") %>
                                    </div>

                                    <a class="us-product-name" href='ProductDetail.aspx?id=<%# Eval("ProductID") %>'>
                                        <%# Eval("ProductName") %>
                                    </a>

                                    <div class="us-product-price">
                                        <%# String.Format("{0:N0}₫", Eval("Price")) %>
                                    </div>

                                    <div class="us-product-old">
                                        <%# Eval("OldPrice") == DBNull.Value ? "" : String.Format("{0:N0}₫", Eval("OldPrice")) %>
                                    </div>

                                    <a href='ProductDetail.aspx?id=<%# Eval("ProductID") %>' class="us-product-btn">
                                        Xem chi tiết
                                    </a>
                                </div>

                            </div>
                        </div>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

        </div>
    </section>

    <section class="us-products-section bg-white" id="latest-products">
        <div class="container">

            <div class="us-section-title-row">
                <div>
                    <h2>Sản phẩm mới nhất</h2>
                    <p>Danh sách sản phẩm đang có trên hệ thống</p>
                </div>

                <a href="Products.aspx">Xem thêm</a>
            </div>

            <asp:Panel ID="pnlNoProducts" runat="server" Visible="false">
                <div class="alert alert-warning">Chưa có sản phẩm nào.</div>
            </asp:Panel>

            <div class="row g-3">

                <asp:Repeater ID="rptAllProducts" runat="server">
                    <ItemTemplate>

                        <div class="col-lg-3 col-md-4 col-6">
                            <div class="us-product-card">

                                <div class="us-product-img-wrap">
                                    <span class="us-product-badge">New</span>
                                    <img src='<%# GetImage(Eval("MainImage")) %>' />
                                </div>

                                <div class="us-product-info">
                                    <div class="us-product-meta">
                                        <%# Eval("BrandName") %> / <%# Eval("CategoryName") %>
                                    </div>

                                    <a class="us-product-name" href='ProductDetail.aspx?id=<%# Eval("ProductID") %>'>
                                        <%# Eval("ProductName") %>
                                    </a>

                                    <div class="us-product-price">
                                        <%# String.Format("{0:N0}₫", Eval("Price")) %>
                                    </div>

                                    <div class="us-product-stock">
                                        Kho còn: <%# Eval("Stock") %>
                                    </div>

                                    <a href='ProductDetail.aspx?id=<%# Eval("ProductID") %>' class="us-product-btn">
                                        Xem chi tiết
                                    </a>
                                </div>

                            </div>
                        </div>

                    </ItemTemplate>
                </asp:Repeater>

            </div>

        </div>
    </section>

</asp:Content>