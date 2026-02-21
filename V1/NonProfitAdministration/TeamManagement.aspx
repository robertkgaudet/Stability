<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true" CodeFile="TeamManagement.aspx.cs" Inherits="V1_NonProfit_TeamRoles" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<link rel="stylesheet" href="/Homer/vendor/summernote/dist/summernote.css" />
<link rel="stylesheet" href="/Homer/vendor/summernote/dist/summernote-bs3.css" />
<script src="/Homer/vendor/summernote/dist/summernote.min.js"></script>
 <script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>
    <style>
        .card-body {
            padding: 5px;
        }

        .align-items-start {
            margin-top: 10px;
            font-size: 15px;
            display: flex;
            align-items: center;
            gap: 8px;
            font-weight: 500;
            text-decoration: none;
            transition: all 0.2s ease-in-out;
        }



        .card-header {
            height: 25px;
            font-size: 1rem;
        }

        u {
            text-decoration: none;
        }

        .card-header-container {
            margin-top: 40px;
        }
    </style>
   <script src="https://unpkg.com/sweetalert/dist/sweetalert.min.js"></script>

<script type="text/javascript">
    function confirmDeactivation() {
        var btn = document.getElementById('<%= btnDeactivatePage.ClientID %>');
        var text = btn.innerText.trim().toLowerCase();
        var isReactivation = text.includes("re-activate");
        var action = isReactivation ? "reactivate" : "deactivate";
        var confirmText = isReactivation ? "Yes, reactivate it!" : "Yes, deactivate it!";
        var messageText = "You are about to " + action + " this team.";
        swal({
            title: "Are you sure?",
            text: messageText,
            icon: "warning",
            buttons: {
                cancel: "Cancel",
                confirm: {
                    text: confirmText,
                    value: true,
                    visible: true,
                    className: "",
                    closeModal: true
                }
            },
        }).then((willChange) => {
            if (willChange) {
                __doPostBack('<%= btnDeactivatePage.UniqueID %>', '');

            }
        });

        return false;
	}

	$(document).ready(function () {
		$('#txtEmail').summernote({
			toolbar: [
				['style', ['bold', 'italic']],
				['alignment', ['ul', 'ol', 'paragraph']],
				['fontname', ['fontname']],
				['fontsize', ['fontsize']],
				['color', ['color']],
				['height', ['height']],
				['insert', ['picture', 'link', 'table']],

			],
			height: 100
		});
	});

	function sendEmail() {
			var userMessage = document.getElementById('<%=txtEmail.ClientID %>').value; // here

			$.ajax({
				type: "POST",
				url: "TeamManagement.aspx/SendEmail",
				data: JSON.stringify({ organizationId: '<%=organizationId%>', userMessage: userMessage }),
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function (response) {
					// Display success message using a native alert
					alert("Email sent successfully!");

					// Clear the message window
					document.getElementById('<%= txtEmail.ClientID %>').value = "";
						$('#<%= txtEmail.ClientID %>').summernote('code', '');

						// Hide the message window and send button
						$('#divEmail').hide();

						// Optionally, you can show a confirmation message in the UI
						$('<div class="email-sent-message">Email has been sent successfully!</div>')
							.appendTo('.modal-body')
							.css({
								color: 'green',
								fontWeight: 'bold',
								marginTop: '10px'
							});
					},
					error: function (xhr, status, error) {
					console.error(xhr.responseText);
					swal({
						title: "Send All Team Email",
						text: "An error occurred while sending the email. " + xhr.responseText,
						type: "warning"
					});
				}
			});
			updateCheckboxSelection();
		}
</script>

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />

    <div class="content animate-panel" data-child="hpanel" data-effect="fadeInDown">
        <div class="container-fluid response-tools-section">
            <!-- Admin Tools -->

			<div class="card-header-container">
				<div class="card-header">
					<h4><u>Important Links</u></h4>
				</div>
				<div style="border: 1px solid #ccc; padding: 16px; border-radius: 8px; max-width: 600px; font-family: Arial, sans-serif; background: #f9f9f9;">
					<h3 style="margin-top: 0;">Share Your Volunteer Openings</h3>
					<p style="margin-bottom: 8px;">Share this link to recruit volunteers:</p>
  
					<div style="display: flex; align-items: center; margin-bottom: 12px;">
						<asp:TextBox ID="txtVolunteerOpeningsLink" ClientIDMode="Static" runat="server" ReadOnly="true" style="flex: 1; padding: 8px; border: 1px solid #ccc; border-radius: 4px; font-size: 14px;"></asp:TextBox>
						<button type="button" onclick="copyVolunteerLink()" style="margin-left: 8px; padding: 8px 12px; font-size: 14px; background-color: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer;">
						Copy
						</button>
					</div>

					<h3 style="margin-top: 0;">Share Your Registration Link</h3>
					<p style="margin-bottom: 8px;">Share this link to invite members to join your organization directly:</p>
  
					<div style="display: flex; align-items: center; margin-bottom: 12px;">
						<asp:TextBox ID="txtJoinLink" ClientIDMode="Static" runat="server" ReadOnly="true" style="flex: 1; padding: 8px; border: 1px solid #ccc; border-radius: 4px; font-size: 14px;"></asp:TextBox>
						<button type="button" onclick="copyJoinLink()" style="margin-left: 8px; padding: 8px 12px; font-size: 14px; background-color: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer;">
						Copy
						</button>
					</div>
					
					<h3 style="margin-top: 0;">Share Your Help Link</h3>
					<p style="margin-bottom: 8px;">Share this link to let anyone ask for help from you directly:</p>
  
					<div style="display: flex; align-items: center; margin-bottom: 12px;">
						<asp:TextBox ID="txtHelpLink" ClientIDMode="Static" runat="server" ReadOnly="true" style="flex: 1; padding: 8px; border: 1px solid #ccc; border-radius: 4px; font-size: 14px;"></asp:TextBox>
						<button type="button" onclick="copyHelpLink()" style="margin-left: 8px; padding: 8px 12px; font-size: 14px; background-color: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer;">
						Copy
						</button>
					</div>

					<p style="font-size: 12px; color: #666;">
					These links are unique to your organization and can be posted on your website, shared in emails, or sent via text.
					</p>
				</div>

				<script>
					function copyVolunteerLink() {
						const linkInput = document.getElementById("txtVolunteerOpeningsLink");
						linkInput.select();
						linkInput.setSelectionRange(0, 99999); // For mobile compatibility

						navigator.clipboard.writeText(linkInput.value).then(function () {
							alert("Link copied to clipboard!");
						}, function (err) {
							alert("Failed to copy link: " + err);
						});
					}

					function copyJoinLink() {
						const linkInput = document.getElementById("txtJoinLink");
						linkInput.select();
						linkInput.setSelectionRange(0, 99999); // For mobile compatibility

						navigator.clipboard.writeText(linkInput.value).then(function () {
							alert("Link copied to clipboard!");
						}, function (err) {
							alert("Failed to copy link: " + err);
						});
					}

					function copyHelpLink() {
						const linkInput = document.getElementById("txtHelpLink");
						linkInput.select();
						linkInput.setSelectionRange(0, 99999); // For mobile compatibility

						navigator.clipboard.writeText(linkInput.value).then(function () {
							alert("Link copied to clipboard!");
						}, function (err) {
							alert("Failed to copy link: " + err);
						});
					}
					
				</script>
			</div>

			
            <div class="card-header-container">
                <div class="card-header">
                    <h4><u>Member Manager</u></h4>
                </div>
                <div class="card-body row gy-3">
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-users text-success"></i>
                        <asp:HyperLink runat="server" ID="hypNewTeamMember" CssClass="text-decoration-none">New Team Members</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-user-plus text-success"></i>
                        <asp:HyperLink runat="server" ID="hypInviteTeam" CssClass="text-decoration-none">Invite Team Members</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-indent"></i>
                        <asp:HyperLink runat="server" ID="hypInvitedMembers">Invited Members</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2" runat="server" visible="false" id="hiddenRequest">
                        <i class="fa fa-user-plus"></i>
                        <asp:HyperLink runat="server" ID="hypRequest">Pending Team Member Requests</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2" runat="server" visible="false" id="divTimesheets">
                        <i class="fa fa-map-signs"></i>
                        <asp:HyperLink runat="server" ID="hypTimesheets">Timesheet Management</asp:HyperLink>
                    </div>
                </div>
			</div>

            <div class="card-header-container">
                <div class="card-header">
                    <h4><u>Administrative Tools</u></h4>
                </div>
                <div class="card-body row gy-3">
                    <div class="col-md-4 d-flex align-items-start gap-2" runat="server" visible="false" id="hypDonationDashboards">
                        <i class="fa fa-tachometer text-primary"></i>
                        <asp:HyperLink runat="server" ID="hypDonationDashboard">Donations Dashboard</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2" runat="server" visible="false" id="divWaivers">
                        <i class="fa fa-user-plus"></i>
                        <asp:HyperLink runat="server" ID="hypTeamWaiver">Team Waiver</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2" runat="server" visible="false" id="divLocationsMapping">
                        <i class="fa fa-map-signs"></i>
                        <asp:HyperLink runat="server" ID="hypCounties">Location Mapping</asp:HyperLink>
                    </div>
                </div>
            </div>
			
            <!-- Image Manager -->
            <div class="card-header-container">
                <div class="card-header">
                    <h4><u>Website Manager</u></h4>
                </div>
                <div class="card-body row gy-3">
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-upload text-primary"></i>
                        <asp:HyperLink runat="server" ID="hypLogoUpload">Upload Website Logo</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-upload text-primary"></i>
                        <asp:HyperLink runat="server" ID="hypHomepageVideos">Manage Homepage Videos</asp:HyperLink>
					</div>
				</div>
			</div>
            <!-- Image Manager -->
            <div class="card-header-container">
                <div class="card-header">
                    <h4><u>Image Manager</u></h4>
                </div>
                <div class="card-body row gy-3">
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-upload text-primary"></i>
                        <asp:HyperLink runat="server" ID="hypSquareLogoUpload">Upload Team Logo</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-image text-primary"></i>
                        <asp:HyperLink runat="server" ID="hypCoverImageUpload">Upload Cover Image</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-camera text-primary"></i>
                        <asp:HyperLink runat="server" ID="hypManagePhotos">Manage Photos</asp:HyperLink>
                    </div>
                </div>
            </div>

            <!-- Messaging -->
            <div class="card-header-container">
                <div class="card-header">
                    <h4><u>Message All Team Members</u></h4>
                </div>
                <div class="card-body row gy-3">
                    <div class="col-md-4 d-flex align-items-start gap-2">
						<asp:HyperLink type="button" runat="server" ID="hypEmailAllTeamMembers" data-toggle="modal" data-target="#myModal">
							<i class="fa fa-envelope-open"></i>
							Email All Team Members
						</asp:HyperLink>
						<div class="modal fade" id="myModal" tabindex="-1" role="dialog" aria-hidden="true">
							<div class="modal-dialog">
								<div class="modal-content">
									<div class="color-line"></div>
									<div class="modal-header">
										<h4 class="modal-title">Send Email To <%=teamSize%> Team Members</h4>
										<span>Your email will be delivered right away.
											<ul class="font-bold">
												<li><%=senderName%>, <%=senderEmail%></li>
												<li><%=teamName%></li>
											</ul>
										</span>
									</div>
									<div class="modal-body">
										<div id="divEmail" runat="server" class="input-group">
											<asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter Email Text"
												ClientIDMode="Static" TextMode="MultiLine" ValidateRequestMode="Disabled" Rows="3"></asp:TextBox>
											<div class="input-group-append">
												<button type="button" class="ladda-button pull-right ladda-button-demo ladda-button-email btn btn-primary b2"
													data-style="slide-right" onclick="sendEmail()">
													Send Email</button>
											</div>
										</div>
									</div>
									<div class="modal-footer">
										<button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
									</div>
								</div>
							</div>
						</div>
					</div>
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-envelope"></i>
                        <asp:HyperLink runat="server" ID="hypMail" Visible="true">Email Select Team Members</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2">
                        <i class="fa fa-file-text text-warning"></i>
                        <asp:HyperLink runat="server" ID="hypSms" Visible="true">Text Team Members</asp:HyperLink>
                    </div>
                </div>
            </div>

            <!-- Others -->
            <div class="card-header-container">
                <div class="card-header">
                    <h4><u>Others</u></h4>
                </div>
                <div class="card-body row gy-3">
                    <div class="col-md-3 d-flex align-items-start gap-2" runat="server" visible="false" id="hypUpdateTeamInfos">
                        <i class="fa fa-pencil text-warning"></i>
                        <asp:HyperLink runat="server" ID="hypUpdateTeamInfo">Update Team Info</asp:HyperLink>
                    </div>
                    <div class="col-md-3 d-flex align-items-start gap-2" runat="server" visible="false" id="hypSettingss">
                        <i class="fa fa-cog"></i>
                        <asp:HyperLink runat="server" ID="hypSettings">Settings</asp:HyperLink>
                    </div>
                    <div class="col-md-3 d-flex align-items-start gap-2">
                        <i class="fa fa-clipboard text-danger"></i>
                        <asp:HyperLink runat="server" ID="hypTickets">Tickets</asp:HyperLink>
                    </div>
                    <div class="col-md-3 d-flex align-items-start gap-2">
                        <i class="fa fa-file-text text-warning"></i>
                        <asp:HyperLink runat="server" ID="hypReports">Reports</asp:HyperLink>
                    </div>
                    <div class="col-md-4 d-flex align-items-start gap-2 mt-3" runat="server" visible="false" id="btnDeactivatePages">
                        <i class="fa fa-ban text-danger"></i>
                        <asp:LinkButton ID="btnDeactivatePage" runat="server" OnClick="btnChangePageStatus_Click" OnClientClick=" return confirmDeactivation() ;"> 

                             <i class="fa fa-ban text-danger me-1"></i>
    <span id="deactivateText"><%# btnDeactivatePage.Text %></span>
                        </asp:LinkButton>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>

