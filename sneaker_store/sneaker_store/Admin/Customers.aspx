<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Customers.aspx.cs" Inherits="sneaker_store.Admin.Customers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<h2 class="fw-bold mb-4">Quản lý khách hàng</h2>

<div class="admin-box">

    <div class="row g-3 mb-4">
        <div class="col-md-5">
            <asp:TextBox ID="txtSearch"
                runat="server"
                CssClass="form-control"
                placeholder="Tìm theo tên, email hoặc số điện thoại">
            </asp:TextBox>
        </div>

        <div class="col-md-3">
            <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                <asp:ListItem Value="">Tất cả trạng thái</asp:ListItem>
                <asp:ListItem Value="1">Đang hoạt động</asp:ListItem>
                <asp:ListItem Value="0">Đã khóa</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="col-md-4">
            <asp:Button ID="btnFilter"
                runat="server"
                Text="Lọc khách hàng"
                CssClass="btn btn-dark"
                OnClick="btnFilter_Click" />
        </div>
    </div>

    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3 fw-bold"></asp:Label>

    <div class="table-responsive">

        <asp:GridView ID="gvCustomers"
            runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-hover align-middle"
            DataKeyNames="UserID"
            OnRowCommand="gvCustomers_RowCommand">

            <Columns>
                <asp:BoundField DataField="UserID" HeaderText="ID" />

                <asp:BoundField DataField="FullName" HeaderText="Họ tên" />

                <asp:BoundField DataField="Email" HeaderText="Email" />

                <asp:BoundField DataField="Phone" HeaderText="SĐT" />

                <asp:BoundField DataField="CreatedDate"
                    HeaderText="Ngày tạo"
                    DataFormatString="{0:dd/MM/yyyy}" />

                <asp:BoundField DataField="TotalOrders" HeaderText="Tổng đơn" />

                <asp:BoundField DataField="TotalSpent"
                    HeaderText="Tổng mua"
                    DataFormatString="{0:N0} VNĐ" />

                <asp:TemplateField HeaderText="Trạng thái">
                    <ItemTemplate>
                        <%# Convert.ToBoolean(Eval("IsActive"))
                            ? "<span class='badge bg-success'>Hoạt động</span>"
                            : "<span class='badge bg-danger'>Đã khóa</span>" %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Thao tác">
                    <ItemTemplate>
                        <asp:Button ID="btnToggle"
                            runat="server"
                            Text='<%# Convert.ToBoolean(Eval("IsActive")) ? "Khóa" : "Mở khóa" %>'
                            CssClass='<%# Convert.ToBoolean(Eval("IsActive")) ? "btn btn-sm btn-danger" : "btn btn-sm btn-success" %>'
                            CommandName="ToggleStatus"
                            CommandArgument='<%# Eval("UserID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>

    </div>

</div>

</asp:Content>