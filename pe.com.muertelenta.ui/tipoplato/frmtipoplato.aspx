<%@ Page Title="Muerte Lenta | Tipo de Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmtipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmtipoplato" %>
<%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>--%>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label3" runat="server" Text="Codigo::"></asp:Label>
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
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('¿Quieres eleminar el plato?');" />
    <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" OnClick="btnHabilitar_Click" />
    <br />
    <asp:GridView ID="gvTipoPlato" runat="server" OnRowCommand="gvTipoPlato_RowCommand" AutoGenerateColumns="false">
        <%--agregamos columnas--%>
        <Columns>
            <%--por cada columna de la tabla se agrega un BoundField--%>
            <%--DataField es valor que se va agregar y viene del BO--%>
            <%--HeaderText es el valor que se va a mostrar en la tabla--%>
            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
            <%--estado trabaja con TemplateField--%>
            <asp:TemplateField HeaderText="Estado">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("estado"))?"Habilitado":"Deshabilitado" %>
                </ItemTemplate>
            </asp:TemplateField>
            <%--fin de los BoundField--%>
            <%--agregamos un boton para seleccionar--%>
            <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" />
        </Columns>
        <%--fin de las columnas--%>
    </asp:GridView>
</asp:Content>
