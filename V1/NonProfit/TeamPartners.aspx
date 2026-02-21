<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="TeamPartners.aspx.cs" Inherits="V1_NonProfit_TeamPartners" %>
<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	<link rel="stylesheet" href="vendor/fooTable/css/footable.core.min.css" />
    <style>
        /* Style for logo images */
        .partner-logo {
            width: 80px;
            height: 80px;
            object-fit: cover;
        }

        /* Style for table cells */
        .logo-cell {
            width: 100px; /* Ensures consistent width for logo cells */
            text-align: center;
        }

        /* Style for team details */
        .team-details {
            font-size: 0.9em;
            color: #555;
        }
		    /* Ensure the container has proper constraints */
    .container {
        max-width: 100%;
        overflow-x: auto; /* Allow horizontal scrolling if the table is too wide */
    }

    /* Ensure the table respects the container's width */
    .footable {
        width: 100%;
        table-layout: fixed; /* Prevent the table from expanding beyond its container */
    }

    /* Prevent table cells from overflowing */
    .footable td, .footable th {
        word-wrap: break-word;
        white-space: normal;
    }
    </style>
    <script src="vendor/fooTable/dist/footable.all.min.js"></script>
	<script type="text/javascript">
	$(document).ready(function () {
		// Accept Partner
		$('.accept-partner').click(function () {
			var partnerId = $(this).data('id');

			Swal.fire({
				title: "Are you sure?",
				text: "Do you want to accept this partnership?",
				icon: "warning",
				showCancelButton: true,
				confirmButtonColor: "#28a745",
				cancelButtonColor: "#d33",
				confirmButtonText: "Yes, Accept",
				cancelButtonText: "Cancel"
			}).then((result) => {
				if (result.isConfirmed) {
					$.ajax({
						type: "POST",
						url: "TeamPartners.aspx/HandlePartnerAction",
						contentType: "application/json; charset=utf-8",
						data: JSON.stringify({ action: "accept-partner", organizationOrganizationId: partnerId }),
						dataType: "json",
						success: function (response) {
							Swal.fire({
								title: "Accepted!",
								text: response.d,
								icon: "success",
								timer: 1500,
								showConfirmButton: false
							});
							setTimeout(function () {
								location.reload(); // Reload the page to update the list
							}, 1500);
						},
						error: function (xhr) {
							Swal.fire("Error", "An error occurred: " + xhr.responseText, "error");
						}
					});
				}
			});
		});

		// Delete Partner
		$('.delete-partner').click(function () {
			var partnerId = $(this).data('id');

			Swal.fire({
				title: "Are you sure?",
				text: "Do you want to delete this partnership?",
				icon: "warning",
				showCancelButton: true,
				confirmButtonColor: "#d33",
				cancelButtonColor: "#28a745",
				confirmButtonText: "Yes, Delete",
				cancelButtonText: "Cancel"
			}).then((result) => {
				if (result.isConfirmed) {
					$.ajax({
						type: "POST",
						url: "TeamPartners.aspx/HandlePartnerAction",
						contentType: "application/json; charset=utf-8",
						data: JSON.stringify({ action: "delete-partner", organizationOrganizationId: partnerId }),
						dataType: "json",
						success: function (response) {
							Swal.fire({
								title: "Deleted!",
								text: response.d,
								icon: "success",
								timer: 1500,
								showConfirmButton: false
							});
							setTimeout(function () {
								location.reload(); // Reload the page to update the list
							}, 1500);
						},
						error: function (xhr) {
							Swal.fire("Error", "An error occurred: " + xhr.responseText, "error");
						}
					});
				}
			});
		});

		// Handle Activate Resource Sharing button click
		$('.activate-resource-sharing').click(function () {
			var partnerId = $(this).data('id');

			Swal.fire({
				title: "Activate Resource Sharing? IMPORTANT, THIS CANNOT BE UNDONE",
				text: "Once activated, this feature cannot be deactivated and this relationship can never be deleted.",
				icon: "warning",
				showCancelButton: true,
				confirmButtonColor: "#28a745",
				cancelButtonColor: "#d33",
				confirmButtonText: "Yes, activate it!",
				cancelButtonText: "Cancel"
			}).then((result) => {
				if (result.isConfirmed) {
					// Call the WebMethod via AJAX
					$.ajax({
						type: "POST",
						url: "TeamPartners.aspx/ToggleResourceSharing",
						data: JSON.stringify({ organizationOrganizationId: partnerId }),
						contentType: "application/json; charset=utf-8",
						dataType: "json",
						success: function (response) {
							if (response.d) {
								Swal.fire({
									title: "Activated!",
									text: "Resource sharing has been activated.",
									icon: "success",
									timer: 1500,
									showConfirmButton: false
								});
								setTimeout(function () {
									location.reload(); // Reload the page to update the UI
								}, 1500);
							} else {
								Swal.fire("Error!", "Failed to activate resource sharing.", "error");
							}
						},
						error: function () {
							Swal.fire("Error!", "An error occurred while processing your request.", "error");
						}
					});
				}
			});
		});


		// Initialize Footable
		$('.footable').footable();

		// Ensure the table adjusts to the container's width
		$(window).on('resize', function () {
			$('.footable').trigger('footable_resize');
		});
	});
</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	
				<uc1:TeamHeader runat="server" ID="ucTeamHeader" />
	
					<div class="container mt-4">
						<h4>Partner Organizations</h4>
						<table class="footable table" data-filtering="true" id="acceptedPartnersTable">
							<tbody>
								<asp:Repeater ID="AcceptedPartnersRepeater" runat="server" OnItemDataBound="AcceptedPartnersRepeater_ItemDataBound">
									<ItemTemplate>
										<tr>
											<td class="logo-cell">
												<img src='<%# DataBinder.Eval(Container.DataItem, "LogoSquare") %>' alt="Logo" class="partner-logo" />
											</td>
											<td>
												<a href="/team/<%# DataBinder.Eval(Container.DataItem, "URLFriendlyName") %>">
													<%# DataBinder.Eval(Container.DataItem, "Name") %>
												</a> <asp:Label ID="ResourceSharingLabel" runat="server" Text="Resource Sharing" data-toggle="tooltip" title="You and this team are sharing resources. This is reflected in your rank calculations and may be reflecting all reporting." CssClass="label label-success" Visible="false"></asp:Label>
												<div class="team-details">
													<p><%# DataBinder.Eval(Container.DataItem, "Description") %></p>
													<p>Members: <%# DataBinder.Eval(Container.DataItem, "MemberCount") %></p>
													<p>Rank: <%# DataBinder.Eval(Container.DataItem, "RankSummary") %></p>
												</div>
											</td>
											<td>
												<button type="button" class="btn btn-primary btn-sm activate-resource-sharing" runat="server" id="btnShareResources" Visible="false" data-id='<%# DataBinder.Eval(Container.DataItem, "OrganizationOrganizationId") %>'>
													Activate Resource Sharing
												</button>
												<button type="button" id="btnDelete" runat="server" class="btn btn-danger btn-sm delete-partner" data-id='<%# DataBinder.Eval(Container.DataItem, "OrganizationOrganizationId") %>'>
													Delete
												</button>
											</td>
										</tr>
									</ItemTemplate>
								</asp:Repeater>
								<tr id="Tr2" runat="server" visible="false">
									<td colspan="3" class="text-center">No partners found.</td>
								</tr>
								<tr id="Tr1" runat="server" visible="false">
									<td colspan="3" class="text-center">No partners found.</td>
								</tr>
								<tr id="AcceptedPartnersEmptyRow" runat="server" visible="false">
									<td colspan="3" class="text-center">No partners found.</td>
								</tr>
							</tbody>
						</table>

						<div id="pendingRequestsToAcceptContainer" runat="server">
							<h4>Pending Requests to Accept</h4>
							<table class="footable table" data-filtering="true" id="requestsToAcceptTable">
								<tbody>
									<asp:Repeater ID="RequestsToAcceptRepeater" runat="server">
										<ItemTemplate>
											<tr>
												<td class="logo-cell">
													<img src='<%# Eval("LogoSquare") %>' alt="Logo" class="partner-logo" />
												</td>
												<td>
													<a href="/team/<%# Eval("URLFriendlyName") %>"><%# Eval("Name") %></a>
													<div class="team-details">
														<p><%# Eval("Description") %></p>
														<p>Members: <%# Eval("MemberCount") %></p>
														<p>Rank: <%# Eval("RankSummary") %></p>
													</div>
												</td>
												<td>
													<button type="button" class="btn btn-success btn-sm accept-partner" data-id='<%# Eval("OrganizationOrganizationId") %>'>Accept</button>
													<button type="button" class="btn btn-danger btn-sm delete-partner" data-id='<%# Eval("OrganizationOrganizationId") %>'>Delete</button>
												</td>
											</tr>
										</ItemTemplate>
									</asp:Repeater>
									<tr id="RequestsToAcceptEmptyRow" runat="server" visible="false">
										<td colspan="3" class="text-center">No pending requests to accept.</td>
									</tr>
								</tbody>
							</table>
						</div>

						<div id="pendingRequestsSentContainer" runat="server">
							<h4>Pending Requests Sent</h4>
							<table class="footable table" data-filtering="true" id="requestsSentTable">
								<tbody>
									<asp:Repeater ID="RequestsSentRepeater" runat="server">
										<ItemTemplate>
											<tr>
												<td class="logo-cell">
													<img src='<%# Eval("LogoSquare") %>' alt="Logo" class="partner-logo" />
												</td>
												<td>
													<a href="/team/<%# Eval("URLFriendlyName") %>"><%# Eval("Name") %></a>
													<div class="team-details">
														<p><%# Eval("Description") %></p>
														<p>Members: <%# Eval("MemberCount") %></p>
														<p>Rank: <%# Eval("RankSummary") %></p>
													</div>
												</td>
												<td>
													<button type="button" class="btn btn-danger btn-sm delete-partner" data-id='<%# Eval("OrganizationOrganizationId") %>'>Delete</button>
												</td>
											</tr>
										</ItemTemplate>
									</asp:Repeater>
									<tr id="RequestsSentEmptyRow" runat="server" visible="false">
										<td colspan="3" class="text-center">No pending requests sent.</td>
									</tr>
								</tbody>
							</table>
						</div>
					</div>

	
				<uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>