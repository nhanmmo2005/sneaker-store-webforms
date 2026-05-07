<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="sneaker_store.Profile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<section class="py-5">

    <div class="container">

        <div class="row justify-content-center">

            <div class="col-lg-8">

                <div class="form-box">

                    <h1 class="fw-bold mb-4">
                        Thông tin cá nhân
                    </h1>

                    <asp:Label ID="lblMessage"
                        runat="server"
                        CssClass="d-block mb-3 fw-bold">
                    </asp:Label>

                    <h4 class="fw-bold mb-3">
                        Thông tin tài khoản
                    </h4>

                    <div class="mb-3">
                        <label class="form-label">Họ tên</label>

                        <asp:TextBox ID="txtFullName"
                            runat="server"
                            CssClass="form-control">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Email</label>

                        <asp:TextBox ID="txtEmail"
                            runat="server"
                            CssClass="form-control"
                            Enabled="false">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Số điện thoại</label>

                        <asp:TextBox ID="txtPhone"
                            runat="server"
                            CssClass="form-control">
                        </asp:TextBox>
                    </div>

                    <hr class="my-4" />

                    <h4 class="fw-bold mb-3">
                        Địa chỉ giao hàng mặc định
                    </h4>

                    <div class="mb-3">
                        <label class="form-label">Tên người nhận</label>

                        <asp:TextBox ID="txtReceiverName"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Nhập tên người nhận">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Số điện thoại nhận hàng</label>

                        <asp:TextBox ID="txtReceiverPhone"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Nhập số điện thoại nhận hàng">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Địa chỉ chi tiết</label>

                        <asp:TextBox ID="txtAddress"
                            runat="server"
                            CssClass="form-control"
                            TextMode="MultiLine"
                            Rows="3"
                            placeholder="Số nhà, đường, phường/xã, quận/huyện, tỉnh/thành">
                        </asp:TextBox>
                    </div>

                    <hr class="my-4" />

                    <h4 class="fw-bold mb-3">
                        Đổi mật khẩu
                    </h4>

                    <div class="alert alert-info">
                        Nếu không muốn đổi mật khẩu, hãy để trống 3 ô bên dưới.
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Mật khẩu hiện tại</label>

                        <asp:TextBox ID="txtCurrentPassword"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Password">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">Mật khẩu mới</label>

                        <asp:TextBox ID="txtNewPassword"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Password">
                        </asp:TextBox>
                    </div>

                    <div class="mb-4">
                        <label class="form-label">Nhập lại mật khẩu mới</label>

                        <asp:TextBox ID="txtConfirmPassword"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Password">
                        </asp:TextBox>
                    </div>

                    <div class="d-grid">

                        <asp:Button ID="btnSave"
                            runat="server"
                            Text="Cập nhật thông tin"
                            CssClass="btn btn-dark btn-lg"
                            OnClick="btnSave_Click" />

                    </div>

                </div>

            </div>

        </div>

    </div>

</section>

</asp:Content>