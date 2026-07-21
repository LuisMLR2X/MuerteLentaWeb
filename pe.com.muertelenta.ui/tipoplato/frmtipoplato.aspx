<%@ Page Title="Muerte Lenta | Tipo de Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmtipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmtipoplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <div class="card shadow border-0">
            <div class="card-header bg-dark text-white d-flex justify-content-between align-items-center">
                <h4 class="mb-0">Mantenimiento de Tipo de Plato</h4>
            </div>
            <div class="row justify-content-center">
                <div class="card-body">
                    <div class="col-3">
                        <asp:Label ID="Label3" runat="server" Text="Codigo:" CssClass="form-label fw-bold"></asp:Label>
                        <asp:TextBox ID="txtCod" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-6">
                        <asp:Label ID="Label1" runat="server" Text="Nombre:" CssClass="form-label fw-bold"></asp:Label>
                        <asp:TextBox ID="txtNom" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-6">
                        <asp:Label ID="Label2" runat="server" Text="Estado:" CssClass="form-label fw-bold"></asp:Label>
                        <div class="form-check form-switch">
                            <asp:CheckBox ID="chkEst" runat="server" ClientIDMode="Static" />
                            <asp:Label ID="Label4" runat="server" Text="Habilitado" CssClass="form-check-label"></asp:Label>
                        </div>
                    </div>
                    <div class="mb-3"></div>
                    <div class="d-flex">
                        <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="btn btn-dark" />
                        <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" CssClass="btn btn-primary" />
                        <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" CssClass="btn btn-success" />
                        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('¿Quieres eliminar el tipo plato?');" CssClass="btn btn-danger" />
                        <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" OnClick="btnHabilitar_Click" CssClass="btn btn-warning" />
                        <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" CssClass="btn btn-info" />
                    </div>
                    <div class="mb-3"></div>
                    <div class="mb-3">
                        <span class="badge bg-secondary">
                            <asp:Label ID="lblCantidad" runat="server" Text=""></asp:Label>
                        </span>
                    </div>
                    <div class="table-responsive">
                        <asp:GridView ID="gvTipoPlato" runat="server" OnRowCommand="gvTipoPlato_RowCommand" AutoGenerateColumns="false" CssClass="table table-striped table-hover table-bordered">
                            <Columns>
                                <asp:BoundField DataField="codigo" HeaderText="Codigo" HeaderStyle-CssClass="table-dark" />
                                <asp:BoundField DataField="nombre" HeaderText="Nombre" HeaderStyle-CssClass="table-dark" />
                                <asp:TemplateField HeaderText="Estado" HeaderStyle-CssClass="table-dark">
                                    <ItemTemplate>
                                        <%# Convert.ToBoolean(Eval("estado")) ? "Habilitado" : "Deshabilitado" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" HeaderStyle-CssClass="table-dark" />
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <div class="card-footer text-muted text-center">
                    Muerte Lenta - Tipos de Plato
                </div>
            </div>
        </div>
    </div>
</asp:Content>