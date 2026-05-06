<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderSuccess.aspx.cs" Inherits="sneaker_store.OrderSuccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<section class="py-5">
    <div class="container text-center">

        <div class="form-box mx-auto" style="max-width:650px;">
            <h1 class="fw-bold text-success mb-3">Đặt hàng thành công</h1>

            <p class="fs-5">
                Cảm ơn bạn đã mua hàng tại UrbanStep.
            </p>

            <p>
                Mã đơn hàng của bạn:
                <b>#<asp:Literal ID="litOrderID" runat="server"></asp:Literal></b>
            </p>

            <p class="text-muted">
                Nhân viên sẽ liên hệ xác nhận đơn hàng trong thời gian sớm nhất.
            </p>

            <div class="mt-4">
                <a href="Products.aspx" class="btn btn-dark">Tiếp tục mua hàng</a>
                <a href="MyOrders.aspx" class="btn btn-outline-dark ms-2">Xem đơn hàng</a>
            </div>
        </div>

    </div>
</section>

</asp:Content>