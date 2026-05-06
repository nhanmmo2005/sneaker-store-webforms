<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ImportProducts.aspx.cs" Inherits="sneaker_store.Admin.ImportProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <h2 class="fw-bold mb-4">Import sản phẩm từ Excel</h2>

    <div class="admin-box">

        <div class="alert alert-info">
            <b>Hướng dẫn:</b> Upload file Excel, sau đó chọn cột tương ứng. 
            Bắt buộc phải chọn <b>Tên sản phẩm</b> và <b>Giá bán</b>. 
            Các cột khác có thể để "-- Không import --".
        </div>

        <div class="mb-3">
            <label class="form-label">Chọn file Excel</label>
            <asp:FileUpload ID="fuExcel" runat="server" CssClass="form-control" />
        </div>

        <div class="d-grid mb-4">
            <asp:Button ID="btnUpload"
                runat="server"
                Text="Đọc file Excel"
                CssClass="btn btn-dark"
                OnClick="btnUpload_Click" />
        </div>

        <asp:Panel ID="pnlMapping" runat="server" Visible="false">

            <h5 class="fw-bold mb-3">Mapping cột dữ liệu</h5>

            <div class="row g-3">

                <div class="col-md-6">
                    <label class="form-label">Cột tên sản phẩm <span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddlName" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột giá bán <span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddlPrice" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột giá gốc</label>
                    <asp:DropDownList ID="ddlOldPrice" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột tồn kho</label>
                    <asp:DropDownList ID="ddlStock" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột mô tả</label>
                    <asp:DropDownList ID="ddlDescription" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột màu sắc</label>
                    <asp:DropDownList ID="ddlColor" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột danh mục</label>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột thương hiệu</label>
                    <asp:DropDownList ID="ddlBrand" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">Cột ảnh / Image URL</label>
                    <asp:DropDownList ID="ddlImage" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

            </div>

            <div class="d-grid mt-4">
                <asp:Button ID="btnImport"
                    runat="server"
                    Text="Import Products"
                    CssClass="btn btn-success"
                    OnClick="btnImport_Click" />
            </div>

        </asp:Panel>

        <asp:Label ID="lblMessage" runat="server" CssClass="d-block mt-3 fw-bold"></asp:Label>

        <hr />

        <h5 class="fw-bold mb-3">Preview dữ liệu</h5>

        <div class="table-responsive">
            <asp:GridView ID="gvPreview"
                runat="server"
                CssClass="table table-bordered table-hover align-middle">
            </asp:GridView>
        </div>

    </div>

</asp:Content>