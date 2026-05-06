<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="sneaker_store.Admin.Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<h2 class="fw-bold mb-4">Quản lý đơn hàng</h2>

<div class="admin-box">

    <div class="row g-3 mb-4">
        <div class="col-md-4">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" placeholder="Tìm theo tên / SĐT"></asp:TextBox>
        </div>

        <div class="col-md-3">
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                <asp:ListItem Value="">Tất cả trạng thái</asp:ListItem>
                <asp:ListItem Value="Pending">Chờ xác nhận</asp:ListItem>
                <asp:ListItem Value="Confirmed">Đã xác nhận</asp:ListItem>
                <asp:ListItem Value="Shipping">Đang giao</asp:ListItem>
                <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="col-md-3">
            <asp:Button ID="btnFilter" runat="server" Text="Lọc đơn hàng" CssClass="btn btn-dark" OnClick="btnFilter_Click" />
        </div>
    </div>

    <div class="table-responsive">
        <asp:GridView ID="gvOrders"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-hover align-middle">

            <Columns>
                <asp:BoundField DataField="OrderID" HeaderText="Mã đơn" />

                <asp:BoundField DataField="OrderDate"
                    HeaderText="Ngày đặt"
                    DataFormatString="{0:dd/MM/yyyy HH:mm}" />

                <asp:BoundField DataField="FullName" HeaderText="Khách hàng" />

                <asp:BoundField DataField="Phone" HeaderText="SĐT" />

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
                        <a href='OrderDetail.aspx?id=<%# Eval("OrderID") %>' class="btn btn-sm btn-dark">
                            Xem
                        </a>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>
    </div>

</div>

</asp:Content>