<%@ Page Title="Muerte Lenta | Refrigerable Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmrefrigerableplato.aspx.cs" Inherits="pe.com.muertelenta.ui.refrigerableplato.frmrefrigerableplato" %>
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
    <asp:Button ID="btnBuscar" runat="server" Text="Buscar" OnClick="btnBuscar_Click" />
    <br />
    <asp:GridView ID="gvRefrigerablePlato" runat="server" OnRowCommand="gvRefrigerablePlato_RowCommand" AutoGenerateColumns="false">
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