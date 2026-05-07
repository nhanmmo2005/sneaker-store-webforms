<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="sneaker_store.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<section class="py-5">
    <div class="container">

        <div class="row justify-content-center">

            <div class="col-lg-5 col-md-7">

                <div class="form-box">

                    <h2 class="fw-bold mb-2 text-center">
                        Đăng nhập
                    </h2>

                    <p class="text-muted text-center mb-4">
                        Đăng nhập tài khoản
                    </p>

                    <div class="mb-3">
                        <label class="form-label">
                            Email / Username
                        </label>

                        <asp:TextBox ID="txtEmail"
                            runat="server"
                            CssClass="form-control"
                            placeholder="Nhập email hoặc username">
                        </asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label">
                            Mật khẩu
                        </label>

                        <asp:TextBox ID="txtPassword"
                            runat="server"
                            CssClass="form-control"
                            TextMode="Password"
                            placeholder="Nhập mật khẩu">
                        </asp:TextBox>
                    </div>

                    <div class="d-grid mb-3">
                        <asp:Button ID="btnLogin"
                            runat="server"
                            Text="Đăng nhập"
                            CssClass="btn btn-dark btn-lg"
                            OnClick="btnLogin_Click" />
                    </div>

                    <asp:Label ID="lblMessage"
                        runat="server"
                        CssClass="text-danger fw-bold">
                    </asp:Label>

                    <div class="text-center mt-3">
                        Chưa có tài khoản?
                        <a href="Register.aspx">
                            Đăng ký ngay
                        </a>
                    </div>

                </div>

            </div>

        </div>

    </div>
</section>

</asp:Content>