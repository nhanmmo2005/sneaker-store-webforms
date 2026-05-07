<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="sneaker_store.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<h2 class="fw-bold mb-4">Dashboard</h2>

<div class="row g-4 mb-4">

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Tổng sản phẩm</p>
            <h3><asp:Literal ID="litProducts" runat="server"></asp:Literal></h3>
        </div>
    </div>

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Tổng đơn hàng</p>
            <h3><asp:Literal ID="litOrders" runat="server"></asp:Literal></h3>
        </div>
    </div>

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Khách hàng</p>
            <h3><asp:Literal ID="litUsers" runat="server"></asp:Literal></h3>
        </div>
    </div>

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Doanh thu</p>
            <h3><asp:Literal ID="litRevenue" runat="server"></asp:Literal></h3>
        </div>
    </div>

</div>

<div class="row g-4 mb-4">

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Chờ xác nhận</p>
            <h3 class="text-warning"><asp:Literal ID="litPending" runat="server"></asp:Literal></h3>
        </div>
    </div>

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Đang giao</p>
            <h3 class="text-primary"><asp:Literal ID="litShipping" runat="server"></asp:Literal></h3>
        </div>
    </div>

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Hoàn thành</p>
            <h3 class="text-success"><asp:Literal ID="litCompleted" runat="server"></asp:Literal></h3>
        </div>
    </div>

    <div class="col-lg-3 col-md-6">
        <div class="stat-card">
            <p>Đã hủy</p>
            <h3 class="text-danger"><asp:Literal ID="litCancelled" runat="server"></asp:Literal></h3>
        </div>
    </div>

</div>

<div class="admin-box table-responsive">
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h5 class="fw-bold mb-0">Đơn hàng mới nhất</h5>
        <a href="Orders.aspx" class="btn btn-sm btn-dark">Xem tất cả</a>
    </div>

    <asp:GridView ID="gvLatestOrders"
        runat="server"
        AutoGenerateColumns="False"
        CssClass="table table-hover align-middle">

        <Columns>
            <asp:BoundField DataField="OrderID" HeaderText="Mã đơn" />

            <asp:BoundField DataField="OrderDate"
                HeaderText="Ngày đặt"
                DataFormatString="{0:dd/MM/yyyy HH:mm}" />

            <asp:BoundField DataField="FullName" HeaderText="Khách hàng" />

            <asp:BoundField DataField="TotalAmount"
                HeaderText="Tổng tiền"
                DataFormatString="{0:N0} VNĐ" />

            <asp:TemplateField HeaderText="Trạng thái">
                <ItemTemplate>
                    <%# GetStatusBadge(Eval("Status").ToString()) %>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Chi tiết">
                <ItemTemplate>
                    <a href='OrderDetail.aspx?id=<%# Eval("OrderID") %>' class="btn btn-sm btn-outline-dark">
                        Xem
                    </a>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>

    </asp:GridView>
</div>

</asp:Content>