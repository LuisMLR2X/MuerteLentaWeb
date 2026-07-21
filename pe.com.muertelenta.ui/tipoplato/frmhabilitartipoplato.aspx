<%@ Page Title="Habilitar Tipo Plato" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitartipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmhabilitartipoplato" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmhabilitartipoplato.aspx.cs" Inherits="pe.com.muertelenta.ui.tipoplato.frmhabilitartipoplato" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"></asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Habilitar / Deshabilitar Tipo de Plato</h2>
    <asp:Button ID="btnRegresar" runat="server" Text="Regresar" OnClick="btnRegresar_Click" />
    <br /><br />
    <asp:GridView ID="gvTipoPlato" runat="server" OnRowCommand="gvTipoPlato_RowCommand" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
            <asp:TemplateField HeaderText="Estado">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("estado")) ? "Habilitado" : "Deshabilitado" %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Acciones">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkHabilitar" runat="server"
                        CommandName="Habilitar" CommandArgument='<%# Container.DataItemIndex %>'
                        OnClientClick='<%# Convert.ToBoolean(Eval("estado")) ? "return false;" : "return confirm(\"¿Deseas habilitar este Tipo de Plato?\");" %>'
                        Visible='<%# !Convert.ToBoolean(Eval("estado")) %>'>
                        Habilitar
                    </asp:LinkButton>
                    <asp:LinkButton ID="lnkDeshabilitar" runat="server"
                        CommandName="Deshabilitar" CommandArgument='<%# Container.DataItemIndex %>'
                        OnClientClick='<%# Convert.ToBoolean(Eval("estado")) ? "return confirm(\"¿Deseas deshabilitar este Tipo de Plato?\");" : "return false;" %>'
                        Visible='<%# Convert.ToBoolean(Eval("estado")) %>'>
                        Deshabilitar
                    </asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>