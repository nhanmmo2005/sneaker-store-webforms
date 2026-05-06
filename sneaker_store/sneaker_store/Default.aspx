<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="sneaker_store.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- HERO SECTION -->
    <section class="hero-section">
        <div class="container">
            <div class="row align-items-center">

                <div class="col-lg-6">
                    <h1 class="hero-title">
                        UrbanStep Sneaker Store
                    </h1>

                    <p class="hero-text mt-3">
                        Khám phá bộ sưu tập sneaker mới nhất với phong cách hiện đại,
                        năng động và cá tính.
                    </p>

                    <div class="mt-4">
                        <a href="Products.aspx" class="btn btn-light btn-lg">
                            Mua ngay
                        </a>
                    </div>
                </div>

                <div class="col-lg-6 text-center mt-4 mt-lg-0">
                    <img src="https://images.unsplash.com/photo-1542291026-7eec264c27ff?q=80&w=1200&auto=format&fit=crop"
                        class="img-fluid rounded-4 shadow"
                        style="max-height:450px; object-fit:cover;" />
                </div>

            </div>
        </div>
    </section>

    <!-- FEATURED PRODUCTS -->
    <section class="py-5">
        <div class="container">

            <div class="d-flex justify-content-between align-items-center mb-4">
                <h2 class="section-title mb-0">
                    Sản phẩm nổi bật
                </h2>

                <a href="Products.aspx" class="btn btn-dark">
                    Xem tất cả
                </a>
            </div>

            <div class="row g-4">

                <asp:Repeater ID="rptFeaturedProducts" runat="server">

                    <ItemTemplate>

                        <div class="col-lg-3 col-md-6">

                            <div class="product-card">

                                <img src='<%# Eval("MainImage") %>'
                                    class="product-img" />

                                <div class="product-body">

                                    <div class="product-name">
                                        <%# Eval("ProductName") %>
                                    </div>

                                    <div class="mt-2">

                                        <span class="product-price">
                                            <%# String.Format("{0:N0} VNĐ", Eval("Price")) %>
                                        </span>

                                        <br />

                                        <span class="old-price">
                                            <%# String.Format("{0:N0} VNĐ", Eval("OldPrice")) %>
                                        </span>

                                    </div>

                                    <div class="mt-3 d-grid gap-2">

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
    </section>

    <!-- BRANDS -->
    <section class="py-5 bg-white">
        <div class="container">

            <h2 class="section-title text-center">
                Thương hiệu nổi bật
            </h2>

            <div class="row text-center g-4 mt-3">

                <div class="col-md-2 col-6">
                    <div class="p-4 border rounded-4 fw-bold">
                        Nike
                    </div>
                </div>

                <div class="col-md-2 col-6">
                    <div class="p-4 border rounded-4 fw-bold">
                        Adidas
                    </div>
                </div>

                <div class="col-md-2 col-6">
                    <div class="p-4 border rounded-4 fw-bold">
                        Puma
                    </div>
                </div>

                <div class="col-md-2 col-6">
                    <div class="p-4 border rounded-4 fw-bold">
                        Converse
                    </div>
                </div>

                <div class="col-md-2 col-6">
                    <div class="p-4 border rounded-4 fw-bold">
                        Vans
                    </div>
                </div>

                <div class="col-md-2 col-6">
                    <div class="p-4 border rounded-4 fw-bold">
                        New Balance
                    </div>
                </div>

            </div>

        </div>
    </section>

</asp:Content>