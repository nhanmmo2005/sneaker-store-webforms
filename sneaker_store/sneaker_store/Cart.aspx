<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="sneaker_store.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<section class="py-5">
    <div class="container">

        <h1 class="fw-bold mb-4">Giỏ hàng</h1>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false">
            <div class="alert alert-warning">
                Giỏ hàng của bạn đang trống.
            </div>

            <a href="Products.aspx" class="btn btn-dark">
                Tiếp tục mua hàng
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlCart" runat="server">

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="d-block mb-3 fw-bold">
            </asp:Label>

            <div class="table-box table-responsive">

                <asp:GridView ID="gvCart"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle"
                    OnRowCommand="gvCart_RowCommand">

                    <Columns>

                        <asp:TemplateField HeaderText="Ảnh">
                            <ItemTemplate>
                                <img src='<%# Eval("Image") %>'
                                    style="width:80px;height:80px;object-fit:cover;border-radius:10px;" />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Sản phẩm">
                            <ItemTemplate>
                                <b><%# Eval("ProductName") %></b>
                                <br />
                                <small class="text-muted">
                                    Size: <%# Eval("SizeNumber") %>
                                </small>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Price"
                            HeaderText="Giá"
                            DataFormatString="{0:N0} VNĐ" />

                        <asp:TemplateField HeaderText="Số lượng">
                            <ItemTemplate>
                                <asp:TextBox ID="txtQuantity"
                                    runat="server"
                                    Text='<%# Eval("Quantity") %>'
                                    CssClass="form-control"
                                    Style="width:90px;"
                                    TextMode="Number"
                                    min="1">
                                </asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:BoundField DataField="Total"
                            HeaderText="Thành tiền"
                            DataFormatString="{0:N0} VNĐ" />

                        <asp:TemplateField HeaderText="Thao tác">
                            <ItemTemplate>
                                <asp:Button ID="btnUpdate"
                                    runat="server"
                                    Text="Cập nhật"
                                    CssClass="btn btn-sm btn-dark me-2 mb-1"
                                    CommandName="UpdateItem"
                                    CommandArgument='<%# Eval("ProductID") + "|" + Eval("SizeNumber") %>' />

                                <asp:Button ID="btnRemove"
                                    runat="server"
                                    Text="Xóa"
                                    CssClass="btn btn-sm btn-danger mb-1"
                                    CommandName="RemoveItem"
                                    CommandArgument='<%# Eval("ProductID") + "|" + Eval("SizeNumber") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>

                </asp:GridView>

            </div>

            <div class="row mt-4">
                <div class="col-md-6">
                    <a href="Products.aspx" class="btn btn-outline-dark">
                        Tiếp tục mua hàng
                    </a>
                </div>

                <div class="col-md-6 text-md-end">
                    <h4 class="fw-bold">
                        Tổng tiền:
                        <asp:Literal ID="litTotal" runat="server"></asp:Literal>
                    </h4>

                    <a href="Checkout.aspx" class="btn btn-success btn-lg mt-2">
                        Thanh toán
                    </a>
                </div>
            </div>

        </asp:Panel>

    </div>
</section>

</asp:Content>