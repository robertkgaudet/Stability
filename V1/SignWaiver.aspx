<%@ Page Title="" Language="C#" EnableEventValidation="false" ValidateRequest="false" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true"  CodeFile="SignWaiver.aspx.cs" Inherits="V1_SignWaiver" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        /* Style for the disabled button */
        .btn-disabled {
            background-color: #d6d6d6 !important;
            border-color: #d6d6d6 !important;
            color: #888 !important;
            cursor: not-allowed !important;
        }
    </style>
    <script type="text/javascript">
		$(document).ready(function () {
			// Enable the button only after the user scrolls to the bottom of the waiver
			$('#<%=waiverDiv.ClientID%>').on('scroll', function () {
                var scrollHeight = $(this)[0].scrollHeight; // Total height of the content
                var scrollTop = $(this).scrollTop(); // Current scroll position
                var clientHeight = $(this).outerHeight(); // Visible height of the div

				// Check if the user has scrolled to the bottom
				if (scrollTop + clientHeight >= scrollHeight) {
					$('#<%=btnSignWaiver.ClientID%>').prop('disabled', false).removeClass('btn-disabled'); // Enable the button
				}
			});
		});
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
            <h3 class="m-b-none"><i class="fa fa-archive"></i> <asp:Literal ID="litWaiverTitle" runat="server"></asp:Literal></h3>
        </div>
    </div>
    <div class="panel-body">
        <div class="form-group">
            <div id="divUpdateMessage" runat="server" class="alert alert-success text-center" visible="false">
                <i class="fa fa-2x fa-check-circle"></i>
                <hr />
                Update Complete
            </div>

            <!-- Scrollable Waiver Div -->
			Scroll to the bottom of the waiver to sign it.
            <div id="waiverDiv" runat="server" style="height: 300px !important; overflow-y: scroll; border: 1px solid #ccc; padding: 10px;">
                <!-- Waiver content will be dynamically loaded here -->
            </div>

            <div class="col-sm-12 m-t-lg text-center">
                <asp:Button ID="btnSignWaiver" runat="server" Text="I Agree and Sign the Waiver" OnClick="btnSignWaiver_Click"
                    CssClass="btn btn-success btn-disabled" Enabled="false" />
            </div>
        </div>
    </div>

    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>