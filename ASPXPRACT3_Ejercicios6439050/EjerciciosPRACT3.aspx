<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EjerciciosPRACT3.aspx.cs" Inherits="ASPXPRACT3_Ejercicios6439050.EjerciciosPRACT3" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<title></title>
</head>

<body>
<form id="form1" runat="server">

<div>

<h2>Enter Product</h2>

Category
<asp:DropDownList ID="ddlCategory" runat="server"></asp:DropDownList>

<br />

Supplier
<asp:DropDownList ID="ddlSupplier" runat="server"></asp:DropDownList>

<br />

Product
<asp:TextBox ID="txtProduct" runat="server"></asp:TextBox>

<br />

Description
<asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3"></asp:TextBox>

<br />

Image
<asp:TextBox ID="txtImage" runat="server"></asp:TextBox>

<br />

Price
<asp:TextBox ID="txtPrice" runat="server"></asp:TextBox>

<br />

Number in Stock
<asp:TextBox ID="txtNumberInStock" runat="server"></asp:TextBox>

<br />

Number on Order
<asp:TextBox ID="txtNumberOnOrder" runat="server"></asp:TextBox>

<br />

Reorder Level
<asp:TextBox ID="txtReorderLevel" runat="server"></asp:TextBox>

<br />

<asp:Button
ID="btnConfirm"
runat="server"
Text="Confirm"
OnClick="btnConfirm_Click"/>

</div>

</form>

</body>
</html>
