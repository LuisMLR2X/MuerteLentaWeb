<%@ Page Title="Muerte Lenta | Empleado" Language="C#" MasterPageFile="~/templates/Plantilla.Master" AutoEventWireup="true" CodeBehind="frmempleado.aspx.cs" Inherits="pe.com.muertelenta.ui.empleado.frmempleado" ValidateRequest="false" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:Label ID="Label1" runat="server" Text="Codigo:"></asp:Label>
    <asp:TextBox ID="txtCod" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label2" runat="server" Text="Nombre:"></asp:Label>
    <asp:TextBox ID="txtNom" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label3" runat="server" Text="Apellido Paterno:"></asp:Label>
    <asp:TextBox ID="txtApePat" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label4" runat="server" Text="Apellido Materno:"></asp:Label>
    <asp:TextBox ID="txtApeMat" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label5" runat="server" Text="Num. Documento:"></asp:Label>
    <asp:TextBox ID="txtNumDoc" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label6" runat="server" Text="Fecha Nacimiento:"></asp:Label>
    <asp:TextBox ID="txtFec" runat="server" TextMode="Date"></asp:TextBox>
    <br />
    <asp:Label ID="Label7" runat="server" Text="Dirección:"></asp:Label>
    <asp:TextBox ID="txtDir" runat="server" TextMode="MultiLine"></asp:TextBox>
    <br />
    <asp:Label ID="Label8" runat="server" Text="Teléfono:"></asp:Label>
    <asp:TextBox ID="txtTel" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label9" runat="server" Text="Celular:"></asp:Label>
    <asp:TextBox ID="txtCel" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label10" runat="server" Text="Correo:"></asp:Label>
    <asp:TextBox ID="txtCor" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label11" runat="server" Text="Usuario:"></asp:Label>
    <asp:TextBox ID="txtUsu" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label12" runat="server" Text="Clave:"></asp:Label>
    <asp:TextBox ID="txtCla" runat="server" TextMode="Password"></asp:TextBox>
    <br />
    <asp:Label ID="Label13" runat="server" Text="Sueldo:"></asp:Label>
    <asp:TextBox ID="txtSue" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label14" runat="server" Text="Num. Horas:"></asp:Label>
    <asp:TextBox ID="txtNumHor" runat="server"></asp:TextBox>
    <br />
    <asp:Label ID="Label15" runat="server" Text="Distrito:"></asp:Label>
    <asp:DropDownList ID="ddlDistrito" runat="server"></asp:DropDownList>
    <br />
    <asp:Label ID="Label16" runat="server" Text="Rol:"></asp:Label>
    <asp:DropDownList ID="ddlRol" runat="server"></asp:DropDownList>
    <br />
    <asp:Label ID="Label17" runat="server" Text="Sexo:"></asp:Label>
    <asp:DropDownList ID="ddlSexo" runat="server"></asp:DropDownList>
    <br />
    <asp:Label ID="Label18" runat="server" Text="Tipo Documento:"></asp:Label>
    <asp:DropDownList ID="ddlTipoDoc" runat="server"></asp:DropDownList>
    <br />
    <asp:Label ID="Label19" runat="server" Text="Estado Civil:"></asp:Label>
    <asp:DropDownList ID="ddlEstadoCivil" runat="server"></asp:DropDownList>
    <br />
    <asp:Label ID="Label20" runat="server" Text="Estado:"></asp:Label>
    <asp:CheckBox ID="chkEst" runat="server" Text="Habilitado"/>
    <br />
    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
    <asp:Button ID="btnRegistrar" runat="server" Text="Registrar" OnClick="btnRegistrar_Click" />
    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" OnClientClick="return confirm('¿Quieres eliminar el registro?');" />
    <asp:Button ID="btnHabilitar" runat="server" Text="Habilitar" OnClick="btnHabilitar_Click" />
    <asp:Button ID="btnIrBuscar" runat="server" Text="Buscar" OnClick="btnIrBuscar_Click" />
    <br />
    <asp:GridView ID="gvEmpleado" runat="server" OnRowCommand="gvEmpleado_RowCommand" AutoGenerateColumns="false">
        <Columns>
            <asp:BoundField DataField="codigo" HeaderText="Codigo" />
            <asp:BoundField DataField="nombre" HeaderText="Nombre" />
            <asp:BoundField DataField="apepat" HeaderText="Ape. Paterno" />
            <asp:BoundField DataField="apemat" HeaderText="Ape. Materno" />
            <asp:BoundField DataField="numdoc" HeaderText="Documento" />
            <asp:TemplateField HeaderText="Estado">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("estado")) ? "Habilitado" : "Deshabilitado" %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:ButtonField Text="Seleccionar" CommandName="Seleccionar" />
        </Columns>
    </asp:GridView>
</asp:Content>