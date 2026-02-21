<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TeamNavigation.ascx.cs" Inherits="V1_UserControls_TeamNavigation" %>

<style>
    .deployment:hover {
        background-color: darkseagreen;
        cursor: pointer;
    }

    .website:hover {
        background-color: #BCE8F1;
        cursor: pointer;
    }

    .caret {
        border-top: 4px solid;
        border-right: 4px solid transparent;
        border-left: 4px solid transparent;
        display: inline-block;
        width: 0;
        height: 0;
        vertical-align: middle;
        transition: transform 0.3s ease-in-out;
    }

    .caret-up {
        transform: rotate(180deg);
    }

    .panelNav:hover {
        background-color: #E8D3FE;
    }

    .text-website {
        color: white;
    }

    .v1 {
        display: flex;
        align-items: center;
        gap: 8px;
        margin-left: 20px;
    }
	.m-b-lg
	{
		margin-bottom:10px;
	}
	.partner-highlight {
		background: linear-gradient(135deg, #e6f9ec, #c8f4d8);
		border-left: 6px solid #28a745; /* green to match success button */
		border-radius: 10px;
		padding: 20px;
		margin-bottom: 20px;
		box-shadow: 0 2px 6px rgba(0, 0, 0, 0.1);
		font-size: .9em;
		font-weight: 500;
		color: #155724;
	}
	.partner-highlight i {
		margin-right: 5px;
	}

	.dashed-border {
		border: 2px dashed #6c757d; /* Dashed border with medium grey color */
		background-color: #f8f9fa; /* Light grey background */
		border-radius: 5px; /* Optional: Rounded corners */
		padding: 10px; /* Add some padding for spacing */
		margin-top: 10px; /* Add spacing above the element */
		display: inline-block; /* Ensure proper alignment */
	}
	.highlight-volunteer {
        background-color: #5d2e91; /* Slightly darker yellow on hover */
		font-weight: bold;
		color: #fff; /* Lighter text for readability */
        text-decoration: none; /* Ensure no underline on hover */
    }

    .highlight-volunteer:hover {
		background-color: #e9d2fe; /* Soft yellow background */
		color: #6f686c; /* Darker text for readability */
    }
</style>
<script type="text/javascript">
    $(document).ready(function () {

        $('#<%=divTeamConfiguration.ClientID%>').click(function () {
            window.location.href = '/V1/DeploymentDirectorSplash.html';
            return false;
        });

        $('#<%=divDeployment.ClientID%>').click(function () {
            window.location.href = '/V1/NonProfitAdministration/RespondToEvent.aspx?organizationId=<%=organizationId%>';
            return false;
		});

		// Change button text and caret direction based on collapse state
		$('#hpanelCollapse').on('shown.bs.collapse', function () {
			$('#toggleText').text('Close Page Menu');
			$('#toggleCaret').addClass('caret-up').removeClass('caret');
		});

		$('#hpanelCollapse').on('hidden.bs.collapse', function () {
			$('#toggleText').text('Expand Page Menu');
			$('#toggleCaret').addClass('caret').removeClass('caret-up');
		});

		function checkWindowSize() {
			if ($(window).width() < 768) {
				$('#hpanelCollapse').addClass('collapse'); // Collapse on small screens
			} else {
				$('#hpanelCollapse').removeClass('collapse'); // Expand on larger screens
			}
		}

		// Check window size on page load and window resize
		$(window).on('resize', checkWindowSize);
		checkWindowSize(); // Initial check on page load
	});

	$(document).ready(function () {
		$('#<%= hypRemoveConnection.ClientID %>').click(function (e) {
			e.preventDefault();

			// Replace these with actual organization IDs
			var requestingOrganizationId = '<%= requestingOrganizationId %>';
			var acceptingOrganizationId = '<%= organizationId %>';

			// Show SweetAlert confirmation dialog
			swal({
				title: "Are you sure?",
				text: "Do you really want to remove this connection? This action cannot be undone.",
				type: "warning",
				showCancelButton: true,
				confirmButtonColor: "#DD6B55",
				confirmButtonText: "Yes, Remove",
				cancelButtonText: "Cancel",
				closeOnConfirm: false,
				closeOnCancel: true
			},
				function (isConfirm) {
					if (isConfirm) {
						// Proceed with the AJAX request if the user confirms
						$.ajax({
							url: '/V1/Handlers/OrganizationPartnerRequest.ashx',
							type: 'POST',
							data: {
								action: 'remove',
								RequestingOrganizationId: requestingOrganizationId,
								AcceptingOrganizationId: acceptingOrganizationId
							},
							success: function (response) {
								if (response.success) {
									// Update the UI to reflect the removal
									$('#<%= hypRemoveConnection.ClientID %>').hide();

									// Update the litPartnerMessage control dynamically
									$('#<%= litPartnerMessage.ClientID %>')
										.text('Partnership removed.')
										.show();

                                // Show SweetAlert success message
                                swal("Connection Removed", "The partnership connection has been removed successfully.", "success");

                                // Reactivate the "Partner Request" button
                                $('#<%= hypPartner.ClientID %>')
                                    .removeClass('btn-secondary')
                                    .addClass('btn-success')
                                    .text('Partner Request')
                                    .prop('disabled', false)
                                    .show();
                            } else {
                                // Show SweetAlert error message
                                swal("Error", response.message, "error");
                            }
                        },
                        error: function (xhr) {
                            // Show SweetAlert error message
                            swal("Error", "An error occurred: " + xhr.responseText, "error");
                        }
                    });
                }
            });
        });

        $('#<%= hypPartner.ClientID %>').click(function (e) {
            e.preventDefault();

            // Replace these with actual organization IDs
            var requestingOrganizationId = '<%= requestingOrganizationId %>';
			var acceptingOrganizationId = '<%= organizationId %>';

			$.ajax({
				url: '/V1/Handlers/OrganizationPartnerRequest.ashx',
				type: 'POST',
				data: {
					RequestingOrganizationId: requestingOrganizationId,
					AcceptingOrganizationId: acceptingOrganizationId
				},
				success: function (response) {
					if (response.success) {
						// Update button style and text
						$('#<%= hypPartner.ClientID %>')
							.removeClass('btn-success')
							.addClass('btn-secondary')
							.text('Partnership Requested')
							.prop('disabled', true);

						// Show SweetAlert success message
						swal("Partnership Requested", "Your partnership request has been submitted successfully.", "success");
					} else {
						// Show SweetAlert error message
						swal("Error", response.message, "error");
					}
				},
				error: function (xhr) {
					// Show SweetAlert error message
					swal("Error", "An error occurred: " + xhr.responseText, "error");
				}
			});
		});
	});
</script>
<!-- Your splash loader markup -->
<div id="splashLoader" style="display:none;">
  <div class="spinner"></div>
</div>

<script>
	document.addEventListener("DOMContentLoaded", function () {
		// target all navigation links inside #memNavigation
		document.querySelectorAll("#memNavigation a").forEach(link => {
			link.addEventListener("click", function () {
				// Show the loader
				document.getElementById("splashLoader").style.display = "flex";
			});
		});
	});
</script>
<div class="hpanel">
	    <!-- Toggle button for mobile -->
    <asp:HyperLink runat="server" ID="hypVolunteerOpenings" CssClass="btn highlight-volunteer btn-block m-b-lg">	<i class="fa fa-life-ring font-bold"></i> Volunteer Openings</asp:HyperLink>
    <asp:HyperLink runat="server" ID="hypGetHelp" CssClass="btn btn-danger btn-block m-b-lg" Font-Bold="true">		<i class='fa fa-check-circle' style="font-size:20px; background-color: darkred; color: white; padding:1px; border-radius: 50%; border:2px dashed white; font-weight: 900;"></i> Ask For Help</asp:HyperLink>
	<asp:HyperLink runat="server" ID="hypDonate" CssClass="btn btn-success btn-block m-b-lg" Font-Bold="true">		<i class='fa fa-heart'></i> Donate</asp:HyperLink>
	<asp:HyperLink runat="server" ID="hypJoinTeam" CssClass="btn btn-success btn-block" Font-Bold="true">	<i class='fa fa-users'></i> Join</asp:HyperLink>
	<hr />
    <button id="toggleButton" class="btn btn-primary btn-block visible-xs" type="button" data-toggle="collapse" data-target="#hpanelCollapse" aria-expanded="false" aria-controls="hpanelCollapse">
		<span id="toggleText">Expand Page Menu</span>   <i id="toggleCaret" class="caret"></i>
	</button>
	<div id="hpanelCollapse" class="panel-body">
        <div id="memNavigation">
			<ul class="mailbox-list">
				<li <%=_teamBoardPageActive%>>
					<asp:HyperLink runat="server" ID="hypTeamBoard"><i class="fa fa-tachometer"></i> Team Board</asp:HyperLink>
				</li>
				<li <%=_todaysImpactPageActive%>>
					<asp:HyperLink runat="server" ID="hypTodaysImpact"><i class="fa fa-line-chart"></i> Today's Impact</asp:HyperLink>
				</li>
				<li <%=_activityPageActive%>>
					<asp:HyperLink runat="server" ID="hypActivity"><i class="fa fa-line-chart"></i> Overall Impact</asp:HyperLink>
				</li>
                <li <%=_deploymentPageActive%>>
                    <asp:HyperLink runat="server" ID="hypDeployments"><i class="fa fa-street-view"></i> Deployments</asp:HyperLink>
                </li>
                <hr runat="server" id="hrAdmin"></hr>
				<li>
				</li>
                <li>Coordinate Your Team</li>
                <li <%=_peoplePageActive%>>
                    <asp:HyperLink runat="server" ID="hypPeople"><i class="fa fa-sitemap"></i> All Team Members</asp:HyperLink>
                </li>
				<li runat="server" id="liTeamWebsite" visible="false">
					<asp:HyperLink runat="server" ID="hypTeamWebsite" CssClass="pay-only-feature">
						<i class="fa fa-globe font-bold"></i> Open Website 
						<i class="fa fa-arrow-up" style="font-size:14px; color:#808080;"></i>
					</asp:HyperLink>
					<div runat="server" id="divWebsiteAd" class="dashed-border" visible="false">
						<asp:Literal runat="server" ID="litWebsiteAd" Visible="false" Text="<i class='fa fa-info-circle'></i> Upgrade to activate the website feature."></asp:Literal>
					</div>
				</li>
				<li <%=_teamPageActive%>>
					<asp:HyperLink runat="server" ID="hypTeamName"><i class="fa fa-th-large"></i> About</asp:HyperLink>
				</li>
				<li <%=_programsPageActive%>>
					<asp:HyperLink runat="server" ID="hypPrograms"><i class="fa fa-superpowers"></i> Programs</asp:HyperLink>
				</li>
                <li <%=_teamRolesActive%>>
                    <asp:HyperLink runat="server" ID="hypTeamRoles"><i class="fa fa-graduation-cap"></i> Training</asp:HyperLink>
                </li>
                <li <%=_skillsPageActive%>>
                    <asp:HyperLink runat="server" ID="hypSkillsets"><i class="fa fa-user-md"></i> Skillsets</asp:HyperLink>
                </li>
                <li <%=_resourcesPageActive%>>
                    <asp:HyperLink runat="server" ID="hypResources"><i class="fa fa-truck"></i> Equipment</asp:HyperLink>
                </li>
                <li <%=_partnerPageActive%>>
                    <asp:HyperLink runat="server" ID="hypPartnerOrganizations"><i class="fa fa-handshake-o"></i> Partner Organizations</asp:HyperLink>
                </li>
                <li <%=_streamActive%>>
                    <asp:HyperLink runat="server" ID="hypStream"><i class="fa fa-home"></i> Posts</asp:HyperLink>
                </li>
                <li <%=_teamCalendarActive%>>
                    <asp:HyperLink runat="server" ID="hypTeamCalendar"><i class="fa fa-calendar"></i> Calendar</asp:HyperLink>
                </li>
            </ul>
            <hr runat="server" id="hr1"></hr>
            <ul class="mailbox-list" runat="server" id="ulAdmin" visible="false">
                <li <%=_teamManagement%>>
                    <asp:HyperLink runat="server" ID="hypTeamManagement" Visible="false"><i class="fa fa-users text-success"></i> Team Management
                    </asp:HyperLink>
                </li>
                <li <%=_caseManagement%>>
                    <asp:HyperLink runat="server" ID="hypCaseManagement" Visible="false"><i class="fa fa-shield text-success"></i> Case Management
                    </asp:HyperLink>
                </li>
            </ul>
            <hr>
            <ul class="mailbox-list">
                <li <%=_supportPageActive%>>
                    <asp:HyperLink runat="server" ID="hypSupport"><i class="fa fa-info-circle"></i> Support</asp:HyperLink>
                </li>
            </ul>
			<div runat="server" id="divPartners" visible="false" class="partner-highlight">
				<asp:Literal ID="litPartnerMessage" runat="server" Visible="false" Text="As a team owner, you can choose to partner your team with this and other teams. Use the button below to request a team partnership."></asp:Literal>
				<asp:HyperLink runat="server" ID="hypPartner" CssClass="btn btn-success btn-block m-t-md" Visible="false"><i class='fa fa-check'></i> Partner Request</asp:HyperLink>
				<asp:HyperLink runat="server" ID="hypRemoveConnection" CssClass="btn btn-danger btn-block m-t-md" Visible="false">
					<i class='fa fa-times'></i> Remove Connection
				</asp:HyperLink>
			</div>
        </div>
    </div>
</div>
<div id="desktopNavigation">
    <div id="desktopNavigation" class="m-b-lg">
        <div id="divTeamConfiguration" runat="server" class="alert alert-info text-center deployment">
            <h5 class="v1"><i class="fa fa-user pe-2x"></i><b>Launch Deployment Director Training</b>
            </h5>
            Team, Website, and Deployment Management
        </div>
    </div>
    <div id="divDeployment" runat="server" class="alert alert-success text-center deployment m-b-xs"
        visible="false">
        <h5 class="v1"><i class="fa fa-street-view pe-2x"></i><b>Create A New Deployment</b>
        </h5>
    </div>
</div>
