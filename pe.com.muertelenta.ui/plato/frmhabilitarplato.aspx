<%@ Page Title="Habilitar Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitarplato.aspx.cs" Inherits="pe.com.muertelenta.ui.plato.frmhabilitarplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Habilitar Plato</h2>
    <asp:Button ID="btnRegresar" runat="server" Text="Regresar" OnClick="btnRegresar_Click" />
    <br /><br />
    <asp:GridView ID="gvPlato" runat="server" OnRowCommand="gvPlato_RowCommand" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="precio" HeaderText="Precio" />
            <asp:TemplateField HeaderText="Tipo Plato">
                <ItemTemplate>
                    <%# Eval("tipoplato.nombre") %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Estado">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("estado")) ? "Habilitado" : "Deshabilitado" %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:ButtonField Text="Habilitar" CommandName="Habilitar" />
        </Columns>
    </asp:GridView>
</asp:Content>