<%@ Page Title="" Language="C#" EnableEventValidation="false" ValidateRequest="false" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true"  CodeFile="AddEditWaiver.aspx.cs" Inherits="V1_NonProfit_AddEditWaiver" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script src="/Homer/vendor/iCheck/icheck.min.js"></script>
    <link rel="stylesheet" href="/Homer/vendor/summernote/dist/summernote.css" />
    <link rel="stylesheet" href="/Homer/vendor/summernote/dist/summernote-bs3.css" />
    <script type="text/javascript">
		$(document).ready(function () {

			// Initialize Summernote
			$('#<%=txtWaiverBody.ClientID%>').summernote({
				height: 300,
				placeholder: 'Enter waiver text here...',
				toolbar: [
					['style', ['bold', 'italic', 'underline', 'clear']],
					['para', ['ul', 'ol', 'paragraph']],
					['insert', ['link']]
				]
			});

			// Initialize iCheck for checkbox
			$('input[type="checkbox"]').each(function () {
				$(this).addClass("i-checks");
			});
		});
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
            <h3 class="m-b-none"><i class="fa fa-archive"></i> Waivers </h3>
            <small class="text-muted">Waiver Management</small>
        </div>
    </div>
    <div class="panel-body">
        <div class="form-group">
            <div id="divUpdateMessage" runat="server" class="alert alert-success text-center" visible="false">
                <i class="fa fa-2x fa-check-circle"></i>
                <hr />
                Update Complete
            </div>

            <!-- Waiver Title -->
            <div class="col-sm-12 m-t-lg">
                <label for="txtWaiverTitle">Waiver Title</label>
                <asp:TextBox ID="txtWaiverTitle" runat="server" CssClass="form-control" placeholder="Enter waiver title"></asp:TextBox>
            </div>

            <!-- Waiver Body -->
            <div class="col-sm-12 m-t-lg">
                <label for="txtWaiverBody">Waiver Text</label>
                <textarea id="txtWaiverBody" runat="server" class="form-control"></textarea>
            </div>

            <!-- Waiver Active Checkbox -->
            <div class="col-sm-12 m-t-lg">
                <label>
                    <input type="checkbox" id="chkIsActive" runat="server" /> Active
                </label>
            </div>

            <div class="col-sm-12 m-t-lg">
                <asp:Button ID="Button2" runat="server" Text="Update Waiver" OnClick="btnSubmit_Click"
                    CssClass="btn btn-primary" />
            </div>
        </div>
    </div>
    <!-- New Panel for Users Who Signed the Waiver -->
    <div class="panel-body">
        <h2>Users Who Signed the Waiver</h2>
			<asp:GridView ID="gvSignedUsers" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
				<Columns>
					<asp:TemplateField HeaderText="Name">
						<ItemTemplate>
							<a href='/V1/Member/Default.aspx?userId=<%# Eval("UserId") %>' target="_blank">
								<%# Eval("Firstname") %> <%# Eval("Lastname") %>
							</a>
						</ItemTemplate>
					</asp:TemplateField>
					<asp:BoundField DataField="PhoneNumber" HeaderText="Phone Number" />
					<asp:BoundField DataField="City" HeaderText="City" />
					<asp:BoundField DataField="State" HeaderText="State" />
					<asp:BoundField DataField="Zip" HeaderText="Zip Code" />
					<asp:BoundField DataField="CreatedOn" HeaderText="Signed On" DataFormatString="{0:MM/dd/yyyy}" />
				</Columns>
			</asp:GridView>
    </div>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
    <script src="/Homer/vendor/summernote/dist/summernote.min.js"></script>
</asp:Content>