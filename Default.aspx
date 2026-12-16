<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/WebsiteHomePage.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        Response.Redirect("landing.html");
    }
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
</asp:Content>