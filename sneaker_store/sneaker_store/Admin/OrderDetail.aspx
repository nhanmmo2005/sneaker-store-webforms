<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="OrderDetail.aspx.cs" Inherits="sneaker_store.Admin.OrderDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<h2 class="fw-bold mb-4">
    Chi tiết đơn hàng #<asp:Literal ID="litOrderID" runat="server"></asp:Literal>
</h2>

<asp:Panel ID="pnlNotFound" runat="server" Visible="false">
    <div class="alert alert-danger">Không tìm thấy đơn hàng.</div>
</asp:Panel>

<asp:Panel ID="pnlOrder" runat="server">

    <div class="row g-4 mb-4">
        <div class="col-lg-6">
            <div class="admin-box">
                <h5 class="fw-bold mb-3">Thông tin khách hàng</h5>
                <p><b>Khách hàng:</b> <asp:Literal ID="litCustomer" runat="server"></asp:Literal></p>
                <p><b>Email:</b> <asp:Literal ID="litEmail" runat="server"></asp:Literal></p>
                <p><b>SĐT:</b> <asp:Literal ID="litPhone" runat="server"></asp:Literal></p>
                <p><b>Địa chỉ:</b> <asp:Literal ID="litAddress" runat="server"></asp:Literal></p>
            </div>
        </div>

        <div class="col-lg-6">
            <div class="admin-box">
                <h5 class="fw-bold mb-3">Thông tin đơn hàng</h5>
                <p><b>Ngày đặt:</b> <asp:Literal ID="litOrderDate" runat="server"></asp:Literal></p>
                <p><b>Tổng tiền:</b> <span class="text-danger fw-bold"><asp:Literal ID="litTotal" runat="server"></asp:Literal></span></p>
                <p><b>Ghi chú:</b> <asp:Literal ID="litNote" runat="server"></asp:Literal></p>

                <label class="form-label fw-bold">Cập nhật trạng thái</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select mb-3">
                    <asp:ListItem Value="Pending">Chờ xác nhận</asp:ListItem>
                    <asp:ListItem Value="Confirmed">Đã xác nhận</asp:ListItem>
                    <asp:ListItem Value="Shipping">Đang giao</asp:ListItem>
                    <asp:ListItem Value="Completed">Hoàn thành</asp:ListItem>
                    <asp:ListItem Value="Cancelled">Đã hủy</asp:ListItem>
                </asp:DropDownList>

                <asp:Button ID="btnUpdateStatus"
                    runat="server"
                    Text="Cập nhật trạng thái"
                    CssClass="btn btn-dark"
                    OnClick="btnUpdateStatus_Click" />

                <asp:Label ID="lblMessage" runat="server" CssClass="d-block mt-3 fw-bold"></asp:Label>
            </div>
        </div>
    </div>

    <div class="admin-box table-responsive">
        <h5 class="fw-bold mb-3">Sản phẩm trong đơn</h5>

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

        <a href="Orders.aspx" class="btn btn-outline-dark mt-3">Quay lại danh sách</a>
    </div>

</asp:Panel>

</asp:Content>