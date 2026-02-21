<%@ Page Title="List Tickets" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true" CodeFile="ListTickets.aspx.cs" Inherits="V1_ListTickets" %>
<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="/Homer/vendor/footable/css/footable.core.min.css" />
    <script src="/Homer/vendor/footable/js/footable.min.js"></script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
            <h1 class="m-b-none"><i class="fa fa-user-md"></i> Tickets</h1>
        </div>
    </div>
    <div class="m-t-md">
        <div class="table-responsive">
            <table class="footable table table-stripped" data-page-size="10">
                <thead>
                    <tr>
                        <th data-toggle="true">Ticket Number</th>
                        <th>Full Name</th>
                        <th>Email</th>
                        <th>Phone Number</th>
                        <th data-hide="phone">Address</th>
                        <th data-hide="phone,tablet">Description</th>
                        <th data-hide="phone,tablet">Created On</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptTickets" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td>
									<h2>
                                    <a href="ViewTicket.aspx?ticketid=<%# Eval("HelpNumber") %>">
                                        <%# Eval("HelpNumber") %>
                                    </a></h2>
                                </td>
                                <td><%# Eval("FullName") %></td>
                                <td><%# Eval("Email") %></td>
                                <td><%# Eval("PhoneNumber") %></td>
                                <td><%# Eval("Address") %></td>
                                <td><div style="max-height: 120px; overflow-y: auto; border: 1px solid #ccc; padding:10px;"> <%# Eval("Description") %> </div> </td>
                                <td><%# Eval("CreatedOn") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
                <tfoot>
                    <tr>
                        <td colspan="7">
                            <div class="footable-pagination"></div>
                        </td>
                    </tr>
                </tfoot>
            </table>
        </div>
    </div>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>