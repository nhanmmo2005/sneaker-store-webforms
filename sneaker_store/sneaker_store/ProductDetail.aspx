<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="sneaker_store.ProductDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="py-5">

        <div class="container">

            <asp:Panel ID="pnlProduct" runat="server">

                <div class="row g-5">

                    <!-- IMAGE -->

                    <div class="col-lg-5">

                        <img id="imgProduct"
                            runat="server"
                            class="img-fluid rounded-4 shadow-sm w-100" />

                    </div>

                    <!-- INFO -->

                    <div class="col-lg-7">

                        <div class="mb-2">

                            <span class="badge bg-dark me-2">
                                <asp:Literal ID="litBrand"
                                    runat="server">
                                </asp:Literal>
                            </span>

                            <span class="badge bg-secondary">
                                <asp:Literal ID="litCategory"
                                    runat="server">
                                </asp:Literal>
                            </span>

                        </div>

                        <h1 class="fw-bold mb-3">

                            <asp:Literal ID="litName"
                                runat="server">
                            </asp:Literal>

                        </h1>

                        <div class="mb-3">

                            <span class="fs-2 fw-bold text-danger">

                                <asp:Literal ID="litPrice"
                                    runat="server">
                                </asp:Literal>

                            </span>

                            <span class="old-price ms-3">

                                <asp:Literal ID="litOldPrice"
                                    runat="server">
                                </asp:Literal>

                            </span>

                        </div>

                        <div class="mb-3">

                            <strong>Màu sắc:</strong>

                            <span class="text-muted">

                                <asp:Literal ID="litColor"
                                    runat="server">
                                </asp:Literal>

                            </span>

                        </div>

                        <div class="mb-3">

                            <strong>Tồn kho:</strong>

                            <span class="text-success">

                                <asp:Literal ID="litStock"
                                    runat="server">
                                </asp:Literal>

                            </span>

                        </div>

                        <div class="mb-4">

                            <strong>Mô tả sản phẩm</strong>

                            <p class="text-muted mt-2">

                                <asp:Literal ID="litDescription"
                                    runat="server">
                                </asp:Literal>

                            </p>

                        </div>

                        <div class="row g-3 align-items-center">

                            <div class="col-md-3">

                                <asp:TextBox ID="txtQuantity"
                                    runat="server"
                                    CssClass="form-control"
                                    Text="1"
                                    TextMode="Number">
                                </asp:TextBox>

                            </div>

                            <div class="col-md-9">

                                <asp:Button ID="btnAddToCart"
                                    runat="server"
                                    Text="Thêm vào giỏ hàng"
                                    CssClass="btn btn-dark w-100 py-2"
                                    OnClick="btnAddToCart_Click" />

                            </div>

                        </div>

                        <asp:Label ID="lblMessage"
                            runat="server"
                            CssClass="d-block mt-3 fw-bold">
                        </asp:Label>

                    </div>

                </div>

                <!-- RELATED -->

                <div class="mt-5">

                    <h3 class="fw-bold mb-4">
                        Sản phẩm liên quan
                    </h3>

                    <div class="row g-4">

                        <asp:Repeater ID="rptRelated"
                            runat="server">

                            <ItemTemplate>

                                <div class="col-lg-3 col-md-6">

                                    <div class="product-card">

                                        <img src='<%# GetImage(Eval("MainImage")) %>'
                                            class="product-img" />

                                        <div class="product-body">

                                            <div class="product-name">
                                                <%# Eval("ProductName") %>
                                            </div>

                                            <div class="product-price mt-2">
                                                <%# String.Format("{0:N0} VNĐ", Eval("Price")) %>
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

            </asp:Panel>

            <!-- NOT FOUND -->

            <asp:Panel ID="pnlNotFound"
                runat="server"
                Visible="false">

                <div class="alert alert-danger">
                    Không tìm thấy sản phẩm.
                </div>

            </asp:Panel>

        </div>

    </section>

</asp:Content>