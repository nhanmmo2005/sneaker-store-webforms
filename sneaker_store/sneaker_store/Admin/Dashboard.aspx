<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="sneaker_store.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="fw-bold mb-4">
        Dashboard
    </h2>

    <div class="row g-4">

        <div class="col-lg-3">

            <div class="stat-card">

                <h3>
                    <asp:Literal ID="litProducts" runat="server"></asp:Literal>
                </h3>

                <p>Tổng sản phẩm</p>

            </div>

        </div>

        <div class="col-lg-3">

            <div class="stat-card">

                <h3>
                    <asp:Literal ID="litOrders" runat="server"></asp:Literal>
                </h3>

                <p>Tổng đơn hàng</p>

            </div>

        </div>

        <div class="col-lg-3">

            <div class="stat-card">

                <h3>
                    <asp:Literal ID="litUsers" runat="server"></asp:Literal>
                </h3>

                <p>Tổng khách hàng</p>

            </div>

        </div>

        <div class="col-lg-3">

            <div class="stat-card">

                <h3>
                    <asp:Literal ID="litRevenue" runat="server"></asp:Literal>
                </h3>

                <p>Doanh thu</p>

            </div>

        </div>

    </div>

</asp:Content>