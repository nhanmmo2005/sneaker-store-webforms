<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="sneaker_store.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<section class="py-5">
    <div class="container">

        <h1 class="fw-bold mb-4">Thanh toán</h1>

        <div class="row g-4">

            <div class="col-lg-7">
                <div class="form-box">

                    <h4 class="fw-bold mb-3">Thông tin giao hàng</h4>

                    <div class="mb-3">
                        <label class="form-label">Người nhận</label>
                        <asp:TextBox ID="txtReceiverName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Số điện thoại</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Địa chỉ nhận hàng</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Ghi chú</label>
                        <asp:TextBox ID="txtNote" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>

                    <div class="alert alert-info">
                        Phương thức thanh toán: <b>COD - Thanh toán khi nhận hàng</b>
                    </div>

                    <asp:Label ID="lblMessage" runat="server" CssClass="d-block fw-bold mb-3"></asp:Label>

                    <asp:Button ID="btnPlaceOrder"
                        runat="server"
                        Text="Đặt hàng"
                        CssClass="btn btn-success btn-lg"
                        OnClick="btnPlaceOrder_Click" />

                </div>
            </div>

            <div class="col-lg-5">
                <div class="table-box">

                    <h4 class="fw-bold mb-3">Đơn hàng của bạn</h4>

                    <asp:Repeater ID="rptCart" runat="server">
                        <ItemTemplate>
                            <div class="d-flex justify-content-between border-bottom py-2">
                                <div>
                                    <b><%# Eval("ProductName") %></b>
                                    <br />
                                    <small>Size: <%# Eval("SizeNumber") %> | Số lượng: <%# Eval("Quantity") %></small>

                                </div>
                                <div class="fw-bold">
                                    <%# String.Format("{0:N0} VNĐ", Eval("Total")) %>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <div class="d-flex justify-content-between mt-3 fs-5">
                        <b>Tổng cộng</b>
                        <b class="text-danger">
                            <asp:Literal ID="litTotal" runat="server"></asp:Literal>
                        </b>
                    </div>

                </div>
            </div>

        </div>

    </div>
</section>

</asp:Content>