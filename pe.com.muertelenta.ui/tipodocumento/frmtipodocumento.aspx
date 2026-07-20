<%@ Page Title="Muerte Lenta | Tipo Documento" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmtipodocumento.aspx.cs" Inherits="pe.com.muertelenta.ui.tipodocumento.frmtipodocumento" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label3" runat="server" Text="Codigo:"></asp:Label>
    <asp:TextBox ID="txtCod" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label1" runat="server" Text="Nombre:"></asp:Label>
    <asp:TextBox ID="txtNom" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label2" runat="server" Text="Estado:"></asp:Label>
    <asp:CheckBox ID="chkEst" runat="server" Text="Habilitado"/>
    <br />
    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
    <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" />
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('¿Quieres eliminar el registro?');" />
    <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" OnClick="btnHabilitar_Click" />
    <asp:Button ID="btnIrBuscar" runat="server" Text="Buscar" OnClick="btnIrBuscar_Click" />
    <br />
    <asp:GridView ID="gvTipoDocumento" runat="server" OnRowCommand="gvTipoDocumento_RowCommand" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
            <asp:TemplateField HeaderText="Estado">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("estado")) ? "Habilitado" : "Deshabilitado" %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" />
        </Columns>
    </asp:GridView>
</asp:Content>