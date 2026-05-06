<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ProductEdit.aspx.cs" Inherits="sneaker_store.Admin.ProductEdit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<h2 class="fw-bold mb-4">Sửa sản phẩm</h2>

<div class="admin-box">

    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-3 fw-bold"></asp:Label>

    <div class="row g-4">

        <div class="col-lg-8">

            <div class="mb-3">
                <label class="form-label">Tên sản phẩm</label>
                <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>

            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label">Giá bán</label>
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Giá gốc</label>
                    <asp:TextBox ID="txtOldPrice" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Tồn kho</label>
                    <asp:TextBox ID="txtStock" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Màu sắc</label>
                    <asp:TextBox ID="txtColor" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Danh mục</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Thương hiệu</label>
                    <asp:DropDownList ID="ddlBrand" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
            </div>

            <div class="mb-3 mt-3">
                <label class="form-label">Mô tả</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>
            </div>

            <div class="form-check mb-3">
                <asp:CheckBox ID="chkFeatured" runat="server" CssClass="form-check-input" />
                <label class="form-check-label">Sản phẩm nổi bật</label>
            </div>

            <div class="mb-3">
                <label class="form-label">Upload ảnh mới</label>
                <asp:FileUpload ID="fuImage" runat="server" CssClass="form-control" />
            </div>

            <asp:HiddenField ID="hfOldImage" runat="server" />

            <div class="d-flex gap-2">
                <asp:Button ID="btnUpdate"
                    runat="server"
                    Text="Cập nhật sản phẩm"
                    CssClass="btn btn-dark"
                    OnClick="btnUpdate_Click" />

                <a href="Products.aspx" class="btn btn-outline-secondary">Quay lại</a>
            </div>

        </div>

        <div class="col-lg-4">
            <label class="form-label">Ảnh hiện tại</label>
            <img id="imgPreview" runat="server" class="img-fluid rounded-4 border" />
        </div>

    </div>

</div>

</asp:Content>