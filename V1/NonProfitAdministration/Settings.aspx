<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true"  CodeFile="Settings.aspx.cs" Inherits="V1_NonProfit_Settings" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/Homer/vendor/iCheck/icheck.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('input[type="checkbox"]').each(function () {
                $(this).addClass("i-checks");
            });
        });
    </script>
	<style>
		.pay-only-feature {
    background-color: #f8f9fa; /* Light grey background */
    border: 2px dashed #6c757d; /* Dashed border with medium grey color */
    border-radius: 5px; /* Optional: Rounded corners */
    padding: 10px; /* Add some padding for spacing */
    margin-bottom: 15px; /* Add spacing below the feature */
    box-shadow: 0 2px 6px rgba(0, 0, 0, 0.1); /* Optional: Subtle shadow for emphasis */
}

.pay-only-feature:hover {
    background-color: #e2e6ea; /* Slightly darker grey on hover */
    border-color: #5a6268; /* Darker grey border on hover */
}
	</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
            <h1 class="m-b-none"><i class="fa fa-cog"></i>Settings</h1>
            <small class="text-muted">Adjust Team Settings.</small>
        </div>
    </div>
    <div class="panel-body">
        <div class="form-group">
            <div id="divUpdateMessage" runat="server" class="alert alert-success text-center" visible="false">
                <i class="fa fa-2x fa-check-circle"></i>
                <hr />
                Update Complete
            </div>
			
			<div class="col-sm-12 m-t-md pay-only-feature" runat="server" id="divWebsite" visible="false">
				<div>
					<label>
						<input runat="server" type="checkbox" id="chkWebsite" class="i-checks">
						Turn on Website Feature (This is an Upgrade Feature By The Site Administrator Only)
					</label>
						
                    <div class="form-group">
                        <label class="col-sm-3 control-label">Proxy Website URL</label>
                        <div class="col-sm-6">
                            <input type="text" runat="server" id="txtProxyWebsiteURL" class="form-control" placeholder="URL for Proxy Website">
                        </div>
                    </div>
				</div>
			</div>
            <div class="col-sm-12 m-t-md">
                <div>
					<asp:LinkButton ID="btnPaymentConfig" runat="server" Text="Edit Donation Settings" OnClick="btnPaymentConfig_Click"/>
                    - Raise money for your organization by configuring the Stability donation features.
                </div>
           <hr />
			</div>
			
            <div class="col-sm-12 m-t-md">
                <div>
                    <label>
                        <input runat="server" type="checkbox" id="chkEnableTicketing" class="i-checks">
                        Allow the public to request help.</label>
                </div>
            </div>
                 <% if (User.IsInRole("Administrator") || isOwner) { %>
            <div class="col-sm-12 m-t-md">
                <div>
                    <label>
                        <input runat="server" type="checkbox" id="chkEnableTeamVerification" class="i-checks">
                        Enable Team Member Verification</label>
                </div>
            </div>
             <% } %>
            <div class="col-sm-12 m-t-md">
                <div>
                    <label>
                        <input runat="server" type="checkbox" id="chkHideTeamList" class="i-checks">
                        Hide my team list from my team members.</label>
                </div>
            </div>
            <div class="col-sm-12 m-t-lg">
                <asp:Button ID="btnSubmit" runat="server" Text="Update Settings" OnClick="btnSubmit_Click"
                    CssClass="btn btn-primary" />
            </div>

        </div>
    </div>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>
