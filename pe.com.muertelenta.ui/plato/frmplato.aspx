<%@ Page Title="Muerte Lenta | Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmplato" ValidateRequest="false" %>
<%@ Page Title="Muerte Lenta | Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmplato" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="Codigo:"></asp:Label>
    <asp:TextBox ID="txtCod" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label2" runat="server" Text="Nombre:"></asp:Label>
    <asp:TextBox ID="txtNom" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label3" runat="server" Text="Descripción:"></asp:Label>
    <asp:TextBox ID="txtDesc" runat="server" TextMode="MultiLine"></asp:TextBox>
    <br />
    <asp:Label ID="Label4" runat="server" Text="Precio:"></asp:Label>
    <asp:TextBox ID="txtPre" runat="server" TextMode="Number"></asp:TextBox>
    <br />
    <asp:Label ID="Label5" runat="server" Text="Cantidad:"></asp:Label>
    <asp:TextBox ID="txtCan" runat="server" TextMode="Number"></asp:TextBox>
    <br />
    <asp:Label ID="Label6" runat="server" Text="Fecha Ingreso:"></asp:Label>
    <asp:TextBox ID="txtFecIng" runat="server" TextMode="Date"></asp:TextBox>
    <br />
    <asp:Label ID="Label7" runat="server" Text="Fecha Caducidad:"></asp:Label>
    <asp:TextBox ID="txtFecCad" runat="server" TextMode="Date"></asp:TextBox>
    <br />
    <asp:Label ID="Label8" runat="server" Text="Tipo Plato:"></asp:Label>
    <asp:DropDownList ID="ddlTipoPlato" runat="server"></asp:DropDownList>
    <br />
    <asp:Label ID="Label9" runat="server" Text="Refrigerable:"></asp:Label>
    <asp:DropDownList ID="ddlRefPlato" runat="server"></asp:DropDownList>
    <br />
    <asp:Label ID="Label10" runat="server" Text="Estado:"></asp:Label>
    <asp:CheckBox ID="chkEst" runat="server" Text="Habilitado" />
    <br />
    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
    <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" />
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('¿Quieres eliminar el registro?');" />
    <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" OnClick="btnHabilitar_Click" />
    <asp:Button ID="btnIrBuscar" runat="server" Text="Buscar" OnClick="btnIrBuscar_Click" />
    <br />
    <asp:GridView ID="gvPlato" runat="server" OnRowCommand="gvPlato_RowCommand" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
            <asp:BoundField DataField="precio" HeaderText="Precio" />
            <asp:BoundField DataField="cantidad" HeaderText="Cantidad" />
            <asp:BoundField DataField="fechaingreso" HeaderText="F. Ingreso" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="fechacaducidad" HeaderText="F. Caducidad" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:TemplateField HeaderText="Tipo Plato">
                <ItemTemplate><%# Eval("tipoplato.nombre") %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Refrigerable">
                <ItemTemplate><%# Eval("refrigerableplato.nombre") %></ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Estado">
                <ItemTemplate><%# Convert.ToBoolean(Eval("estado")) ? "Habilitado" : "Deshabilitado" %></ItemTemplate>
            </asp:TemplateField>
            <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" />
        </Columns>
    </asp:GridView>
</asp:Content>