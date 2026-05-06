<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="sneaker_store.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="py-5">
        <div class="container">

            <div class="row justify-content-center">

                <div class="col-lg-5">

                    <div class="form-box">

                        <h2 class="fw-bold mb-4 text-center">
                            Đăng ký tài khoản
                        </h2>

                        <div class="mb-3">
                            <label class="form-label">Họ và tên</label>

                            <asp:TextBox ID="txtFullName"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Nhập họ tên">
                            </asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Email</label>

                            <asp:TextBox ID="txtEmail"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Email"
                                placeholder="Nhập email">
                            </asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Số điện thoại</label>

                            <asp:TextBox ID="txtPhone"
                                runat="server"
                                CssClass="form-control"
                                placeholder="Nhập số điện thoại">
                            </asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Mật khẩu</label>

                            <asp:TextBox ID="txtPassword"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Password"
                                placeholder="Nhập mật khẩu">
                            </asp:TextBox>
                        </div>

                        <div class="mb-3">
                            <label class="form-label">Xác nhận mật khẩu</label>

                            <asp:TextBox ID="txtConfirmPassword"
                                runat="server"
                                CssClass="form-control"
                                TextMode="Password"
                                placeholder="Nhập lại mật khẩu">
                            </asp:TextBox>
                        </div>

                        <div class="d-grid mb-3">

                            <asp:Button ID="btnRegister"
                                runat="server"
                                Text="Đăng ký"
                                CssClass="btn btn-dark btn-lg"
                                OnClick="btnRegister_Click" />

                        </div>

                        <asp:Label ID="lblMessage"
                            runat="server"
                            CssClass="text-danger">
                        </asp:Label>

                        <div class="text-center mt-3">
                            Đã có tài khoản?
                            <a href="Login.aspx">
                                Đăng nhập
                            </a>
                        </div>

                    </div>

                </div>

            </div>

        </div>
    </section>

</asp:Content>