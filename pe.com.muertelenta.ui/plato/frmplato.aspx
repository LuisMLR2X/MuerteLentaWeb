<%@ Page Title="Muerte Lenta | Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-4">
        <div class="card shadow border-0">
            <div class="card-header bg-dark text-white">
                <h4 class="mb-0">Mantenimiento de Plato</h4>
            </div>
            <div class="card-body">
                <div class="row g-3">
                    <div class="col-md-3">
                        <asp:Label ID="Label3" runat="server" Text="Código:" CssClass="form-label fw-bold" AssociatedControlID="txtCod"></asp:Label>
                        <asp:TextBox ID="txtCod" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-9">
                        <asp:Label ID="Label1" runat="server" Text="Nombre:" CssClass="form-label fw-bold" AssociatedControlID="txtNom"></asp:Label>
                        <asp:TextBox ID="txtNom" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-12">
                        <asp:Label ID="Label4" runat="server" Text="Descripción:" CssClass="form-label fw-bold" AssociatedControlID="txtDes"></asp:Label>
                        <asp:TextBox ID="txtDes" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="Label5" runat="server" Text="Precio:" CssClass="form-label fw-bold" AssociatedControlID="txtPre"></asp:Label>
                        <asp:TextBox ID="txtPre" runat="server" TextMode="Number" step="0.01" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="Label8" runat="server" Text="Cantidad:" CssClass="form-label fw-bold" AssociatedControlID="txtCan"></asp:Label>
                        <asp:TextBox ID="txtCan" runat="server" TextMode="Number" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="Label6" runat="server" Text="Fecha de ingreso:" CssClass="form-label fw-bold" AssociatedControlID="txtFecPre"></asp:Label>
                        <asp:TextBox ID="txtFecPre" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="Label7" runat="server" Text="Fecha de caducidad:" CssClass="form-label fw-bold" AssociatedControlID="txtFecCad"></asp:Label>
                        <asp:TextBox ID="txtFecCad" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="col-md-5">
                        <asp:Label ID="Label9" runat="server" Text="Tipo de plato:" CssClass="form-label fw-bold" AssociatedControlID="cboTipoPlato"></asp:Label>
                        <asp:DropDownList ID="cboTipoPlato" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="col-md-5">
                        <asp:Label ID="Label10" runat="server" Text="Refrigerable:" CssClass="form-label fw-bold" AssociatedControlID="cboRefrigerable"></asp:Label>
                        <asp:DropDownList ID="cboRefrigerable" runat="server" CssClass="form-select"></asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <asp:Label ID="Label2" runat="server" Text="Estado:" CssClass="form-label fw-bold"></asp:Label>
                        <div class="form-check form-switch">
                            <asp:CheckBox ID="chkEst" runat="server" ClientIDMode="Static" />
                            <asp:Label ID="Label11" runat="server" Text="Habilitado" CssClass="form-check-label" AssociatedControlID="chkEst"></asp:Label>
                        </div>
                    </div>
                </div>

                <div class="d-flex flex-wrap gap-2 my-4">
                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="btn btn-dark" />
                    <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" CssClass="btn btn-primary" />
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" CssClass="btn btn-success" />
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('¿Quieres eliminar el plato?');" CssClass="btn btn-danger" />
                    <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" OnClick="btnHabilitar_Click" CssClass="btn btn-warning" />
                    <asp:Button ID="btnIrBuscar" runat="server" Text="Buscar" OnClick="btnIrBuscar_Click" CssClass="btn btn-info" />
                </div>

                <div class="mb-3">
                    <span class="badge bg-secondary">
                        <asp:Label ID="lblCantidad" runat="server"></asp:Label>
                    </span>
                </div>

                <div class="table-responsive">
                    <asp:GridView ID="gvPlato" runat="server" OnRowCommand="gvPlato_RowCommand" AutoGenerateColumns="false" CssClass="table table-striped table-hover table-bordered">
                        <Columns>
                            <asp:BoundField DataField="codigo" HeaderText="Código" HeaderStyle-CssClass="table-dark" />
                            <asp:BoundField DataField="nombre" HeaderText="Nombre" HeaderStyle-CssClass="table-dark" />
                            <asp:BoundField DataField="descripcion" HeaderText="Descripción" HeaderStyle-CssClass="table-dark" />
                            <asp:BoundField DataField="precio" HeaderText="Precio" HeaderStyle-CssClass="table-dark" />
                            <asp:BoundField DataField="cantidad" HeaderText="Cantidad" HeaderStyle-CssClass="table-dark" />
                            <asp:BoundField DataField="fechaingreso" HeaderText="F. Ingreso" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="table-dark" />
                            <asp:BoundField DataField="fechacaducidad" HeaderText="F. Caducidad" DataFormatString="{0:yyyy-MM-dd}" HeaderStyle-CssClass="table-dark" />
                            <asp:TemplateField HeaderText="Tipo de plato" HeaderStyle-CssClass="table-dark">
                                <ItemTemplate><%# Eval("tipoplato.nombre") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Refrigerable" HeaderStyle-CssClass="table-dark">
                                <ItemTemplate><%# Eval("refrigerableplato.nombre") %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Estado" HeaderStyle-CssClass="table-dark">
                                <ItemTemplate><%# Convert.ToBoolean(Eval("estado")) ? "Habilitado" : "Deshabilitado" %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" HeaderStyle-CssClass="table-dark" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
            <div class="card-footer text-muted text-center">
                Muerte Lenta - Platos
            </div>
        </div>
    </div>
</asp:Content>
