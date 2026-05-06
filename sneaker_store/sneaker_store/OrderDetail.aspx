<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderDetail.aspx.cs" Inherits="sneaker_store.OrderDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<section class="py-5">
    <div class="container">

        <h1 class="fw-bold mb-4">
            Chi tiết đơn hàng #<asp:Literal ID="litOrderID" runat="server"></asp:Literal>
        </h1>

        <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
            <div class="alert alert-danger">
                Không tìm thấy đơn hàng.
            </div>
        </asp:Panel>

        <asp:Panel ID="pnlOrder" runat="server">

            <div class="row g-4 mb-4">

                <div class="col-lg-6">
                    <div class="form-box">
                        <h4 class="fw-bold mb-3">Thông tin đơn hàng</h4>
                        <p><b>Ngày đặt:</b> <asp:Literal ID="litOrderDate" runat="server"></asp:Literal></p>
                        <p><b>Trạng thái:</b> <asp:Literal ID="litStatus" runat="server"></asp:Literal></p>
                        <p><b>Tổng tiền:</b> <span class="text-danger fw-bold"><asp:Literal ID="litTotal" runat="server"></asp:Literal></span></p>
                        <p><b>Ghi chú:</b> <asp:Literal ID="litNote" runat="server"></asp:Literal></p>
                    </div>
                </div>

                <div class="col-lg-6">
                    <div class="form-box">
                        <h4 class="fw-bold mb-3">Thông tin giao hàng</h4>
                        <p><b>Người nhận:</b> <asp:Literal ID="litReceiver" runat="server"></asp:Literal></p>
                        <p><b>Số điện thoại:</b> <asp:Literal ID="litPhone" runat="server"></asp:Literal></p>
                        <p><b>Địa chỉ:</b> <asp:Literal ID="litAddress" runat="server"></asp:Literal></p>
                    </div>
                </div>

            </div>

            <div class="table-box table-responsive">
                <h4 class="fw-bold mb-3">Sản phẩm đã mua</h4>

                <asp:GridView ID="gvDetails"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle">

                    <Columns>
                        <asp:BoundField DataField="ProductName" HeaderText="Sản phẩm" />

                        <asp:BoundField DataField="Price"
                            HeaderText="Giá"
                            DataFormatString="{0:N0} VNĐ" />

                        <asp:BoundField DataField="Quantity" HeaderText="Số lượng" />

                        <asp:BoundField DataField="Total"
                            HeaderText="Thành tiền"
                            DataFormatString="{0:N0} VNĐ" />
                    </Columns>

                </asp:GridView>
            </div>

            <div class="mt-4">
                <a href="MyOrders.aspx" class="btn btn-outline-dark">Quay lại đơn hàng</a>
            </div>

        </asp:Panel>

    </div>
</section>

</asp:Content>