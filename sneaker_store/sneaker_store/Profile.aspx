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

                    <div class="mb-3">

                        <label class="form-label">
                            Họ tên
                        </label>

                        <asp:TextBox ID="txtFullName"
                            runat="server"
                            CssClass="form-control">
                        </asp:TextBox>

                    </div>

                    <div class="mb-3">

                        <label class="form-label">
                            Email
                        </label>

                        <asp:TextBox ID="txtEmail"
                            runat="server"
                            CssClass="form-control"
                            Enabled="false">
                        </asp:TextBox>

                    </div>

                    <div class="mb-3">

                        <label class="form-label">
                            Số điện thoại
                        </label>

                        <asp:TextBox ID="txtPhone"
                            runat="server"
                            CssClass="form-control">
                        </asp:TextBox>

                    </div>

                    <hr class="my-4" />

                    <h4 class="fw-bold mb-3">
                        Đổi mật khẩu
                    </h4>

                    <div class="mb-3">

                        <label class="form-label">
                            Mật khẩu hiện tại
                        </label>

                        <asp:TextBox ID="txtCurrentPassword"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Password">
                        </asp:TextBox>

                    </div>

                    <div class="mb-3">

                        <label class="form-label">
                            Mật khẩu mới
                        </label>

                        <asp:TextBox ID="txtNewPassword"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Password">
                        </asp:TextBox>

                    </div>

                    <div class="mb-4">

                        <label class="form-label">
                            Nhập lại mật khẩu mới
                        </label>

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