<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="sneaker_store.MyOrders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<section class="py-5">
    <div class="container">

        <h1 class="fw-bold mb-4">Đơn hàng của tôi</h1>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
            <div class="alert alert-warning">
                Bạn chưa có đơn hàng nào.
            </div>
            <a href="Products.aspx" class="btn btn-dark">Mua sắm ngay</a>
        </asp:Panel>

        <asp:Panel ID="pnlOrders" runat="server">
            <div class="table-box table-responsive">

                <asp:GridView ID="gvOrders"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle">

                    <Columns>
                        <asp:BoundField DataField="OrderID" HeaderText="Mã đơn" />

                        <asp:BoundField DataField="OrderDate"
                            HeaderText="Ngày đặt"
                            DataFormatString="{0:dd/MM/yyyy HH:mm}" />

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
                                    Xem chi tiết
                                </a>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>

                </asp:GridView>

            </div>
        </asp:Panel>

    </div>
</section>

</asp:Content>