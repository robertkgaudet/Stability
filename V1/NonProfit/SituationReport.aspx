<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/1-Column-Child.master" AutoEventWireup="true" CodeFile="SituationReport.aspx.cs" Inherits="V1_NonProfit_SituationReport" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/1-Column-Child.master"%>
<%@ Register Src="~/V1/UserControls/ActivityDashboard.ascx" TagPrefix="uc1" TagName="ActivityDashboard" %>
<%@ Register Src="~/V1/UserControls/TeamLogo.ascx" TagPrefix="uc1" TagName="TeamLogo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="/Homer/vendor/fooTable/css/footable.core.min.css" />
	<link rel="stylesheet" href="/Homer/vendor/sweetalert/lib/sweet-alert.css" />
    <style>
    /* Basic hover effect for user-row */
    .user-row:hover {
        background-color: #f0f8ff; /* Light blue background on hover */
        cursor: pointer; /* Change cursor to pointer */
    }

    /* Optional: Selected row styling */
    .user-row.selected {
        background-color: #E8D3FE; /* Slightly darker blue when selected */
    }

    /* Style all <td> elements in the table */
    #modalTable td {
        padding: 5px;
        border: 1px solid #ddd;
        text-align: left;
        font-size: 14px;
        color: #333;
    }

        /* Style specific columns using nth-child */
        #modalTable td:nth-child(1) {
            font-weight: bold; /* Make the first column bold */
        }

        #modalTable td:nth-child(5), #modalTable td:nth-child(6) {
            text-align: center; /* Center-align the Arrival and Departure Time columns */
            background-color: #f9f9f9; /* Set a light background color for these columns */
        }
    .modal-dialog {
        max-width: 90%;
        max-height: 90%;
    }

    .modal-body {
        overflow-y: auto;
        max-height: calc(100vh - 200px); /* Adjust the height based on your modal header and footer */
    }
    .user-name {
        margin-right: 5px;
        color: #333 !important;
        font-weight: normal !important;
        font-family: "Helvetica Neue", Helvetica, Arial, sans-serif;
        font-size: 14px;
    }
    #participantName {
    }

  </style>
    <style>
    .section {
      background: #fff;
      border: 1px solid #ccc;
      border-radius: 6px;
      padding: 25px;
      margin-bottom: 30px;
    }
    .label-badge {
      background: #d9edf7;
      color: #31708f;
      padding: 6px 12px;
      border-radius: 15px;
      display: inline-block;
      margin-right: 10px;
      margin-bottom: 5px;
    }
    .btn-yellow {
      background-color: #f0ad4e;
      color: #fff;
      border: none;
    }
    .btn-yellow:hover {
      background-color: #ec971f;
    }

   .memberPhoto {
		width: 40px;
		height: 40px;
		border-radius: 50%;
		object-fit: cover; /* Ensures the image covers the entire area */
		border: 2px solid black; /* Adds the white border */
		position: relative;
		background-color: white;
	}
    .panel { background-color:#14172a; border-color: rgba(255,255,255,.12); }
    .panel>.panel-heading { background-color: rgba(255,255,255,.06); border-color: rgba(255,255,255,.12); color:#eef0ff; }
    .list-group-item { background-color:#14172a; border-color: rgba(255,255,255,.12); color:#eef0ff; }
    .table>thead>tr>th, .table>tbody>tr>td { border-color: rgba(255,255,255,.12); }
    .placeholder { color:#9398b3; font-style:italic; }
    .map-box { height:240px; border:1px dashed rgba(255,255,255,.2); display:flex; align-items:center; justify-content:center; color:#9398b3; }

	.masonry-grid {
		display: flex; /* Fallback for Masonry */
		margin-left: -10px; /* Adjust for gutter */
		width: auto;
	}

	.masonry-grid .grid-item {
		width: 100%; /* Default width for Masonry items */
		max-width: 255px; /* Set the maximum width */
		margin-bottom: 20px !important; /* Add spacing between items */
		border-top: 2px solid #5e2e91;
		border-radius: 6px !important; /* Slightly round the edges */
	}

	.grid-container {
		display: grid;
		grid-template-columns: repeat(3, 1fr); /* Three equal columns */
		grid-template-rows: repeat(2, auto); /* Two rows */
		gap: 1px; /* Space between cells */
		background-color: #ccc; /* Border color */
		text-align:left;
	}

	.grid-container > div {
		background-color: #fff; /* Cell background */
		padding: 10px; /* Optional padding */
	}

	.grid-container > div:nth-child(-n+3) {
		border-top: none; /* Remove top border for first row */
	}

	.grid-container > div:nth-last-child(-n+3) {
		border-bottom: none; /* Remove bottom border for last row */
	}

	.grid-container > div:nth-child(3n+1) {
		border-left: none; /* Remove left border for first column */
	}

	.grid-container > div:nth-child(3n) {
		border-right: none; /* Remove right border for last column */
	}
	.chart-container {
		position: relative;
		width: 100%; /* Full width */
		max-width: 100%; /* Prevent overflow */
		height: auto; /* Maintain aspect ratio */
		margin: 0 auto; /* Center the chart */
	}
	.nav-tabs .fa {
		color: #00a4ae; /* Replace with your desired color */
	}
	/* Bootstrap 3-friendly card look */
	.stats-grid .stat-card{
		background:#fff;
		border:1px solid #e7eaec;
		border-radius:6px;
		padding:12px 14px;
		margin-bottom:5px;
		min-height:120px;
	}

	.stats-label-home{
		display:block;
		color:#9aa0a6; /* subtle */
		text-transform:uppercase;
		letter-spacing:.03em;
	}

	.stat-value{
		margin:4px 0 6px;
		font-weight:600;
		line-height:1.2;
	}

	.break-lines{
		word-wrap:break-word;
		word-break:break-word; /* long addresses on mobile */
		white-space:normal;
	}

	/* tighten font sizes on very small screens */
	@media (max-width: 480px){
		.stat-value{ font-size:14px; }
		.stats-label-home{ font-size:10px; }
	}
	@media (max-width: 768px) { /* Target devices with a width of 768px or less */
    .nav-tabs i {
        font-size: 16px; /* Adjust the icon size */
    }

    .nav-tabs a {
        font-size: 0; /* Hide the text label */
    }

    .nav-tabs a i {
        font-size: 16px; /* Ensure the icon size is visible */
    }
	.hasTimeSheetRowColor{
		background-color:#e9d2fe !important;
	}
}
</style>
<style>
/* Make Add Volunteer modal auto-size with content (NO internal scrolling) */
#addVolunteerModal .modal-dialog {
    max-width: 900px;
}

#addVolunteerModal .modal-content,
#addVolunteerModal .modal-body {
    overflow: visible;
}

/* Kill Bootstrap transform so autocomplete positions correctly */
#addVolunteerModal .modal-dialog {
    transform: none !important;
}

/* Autocomplete container */
.ui-autocomplete {
    position: absolute;
    z-index: 100000 !important;
    max-height: 220px;
    overflow-y: auto;
    background: #ffffff;
    border: 1px solid #d6d9e6;   /* softer border */
    border-radius: 6px;
    box-shadow: 0 8px 20px rgba(0,0,0,0.08);

    /* REMOVE BULLETS */
    list-style: none !important;
}

/* Remove bullets from li explicitly (jQuery UI is stubborn) */
.ui-autocomplete li {
    list-style: none !important;
}

/* Each selectable row */
.ui-autocomplete .ui-menu-item-wrapper {
    padding: 8px 14px;
    cursor: pointer !important;     /* FORCE hand cursor */
    border-radius: 4px;
}
/* Hover + keyboard highlight (SOFT color) */
.ui-autocomplete .ui-menu-item-wrapper:hover,
.ui-autocomplete .ui-state-active,
.ui-autocomplete .ui-state-focus {
    background-color: #4967CB;
    color: white;
}

/* Optional: smooth hover feel */
.ui-autocomplete .ui-menu-item-wrapper {
    transition: background-color 0.15s ease-in-out;
}




</style>
	<link rel="stylesheet" href="/Homer/vendor/select2-3.5.2/select2.css" />
    <link rel="stylesheet" href="/Homer/vendor/select2-bootstrap/select2-bootstrap.css" />
	<script src="https://cdnjs.cloudflare.com/ajax/libs/masonry/4.2.2/masonry.pkgd.min.js"></script>
	<script src="/Homer/vendor/nestable/jquery.nestable.js"></script>
	<script src="/Homer/vendor/jquery-ui/jquery-ui.min.js"></script>
	<script src="/Homer/vendor/jquery-flot/jquery.flot.js"></script>
	<script src="/Homer/vendor/jquery-flot/jquery.flot.resize.js"></script>
	<script src="/Homer/vendor/jquery-flot/jquery.flot.pie.js"></script>
	<script src="/Homer/scripts/charts.js"></script>
	<script src="/Homer/vendor/chartjs/Chart.min.js"></script>
	<script src="/Homer/vendor/sparkline/index.js"></script>
	<script src="/Homer/vendor/select2-3.5.2/select2.min.js"></script>

	<script>
		document.addEventListener("DOMContentLoaded", function () {

			// Debug: Check if organizationEvents is defined
			console.log("OrganizationEvents Data:", organizationEvents);

			// Populate the <select> element with options
			const selectElement = $(".deployments-select2");
			organizationEvents.forEach(event => {
				selectElement.append(new Option(event.CampaignName, event.OrganizationEventId));
			});

			// Initialize select2 without the 'data' option
			selectElement.select2({
				width: '300px',
				placeholder: 'Choose a Deployment',
				allowClear: true
			});

			// Debug: Check the options added to the <select> element
			console.log("Select Element Options:", selectElement.html());

			// Pre-select the current organizationEventId if it exists in the URL
			const urlParams = new URLSearchParams(window.location.search);
			const currentEventId = urlParams.get("organizationEventId");
			if (currentEventId) {
				selectElement.val(currentEventId).trigger("change");
			}

			// Handle selection change
			selectElement.on("change", function (e) {
				const selectedEventId = $(this).val();
				const url = new URL(window.location.href);

				if (selectedEventId) {
					// Add or update the organizationEventId parameter
					url.searchParams.set("organizationEventId", selectedEventId);
				} else {
					// Remove the organizationEventId parameter
					url.searchParams.delete("organizationEventId");
				}

				// Refresh the page with the updated URL
				window.location.href = url.toString();
			});
		});
</script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<asp:HyperLink runat="server" ID="hypDeploymentBoard" Target="_blank" CssClass="btn btn-info pull-right">
		Open Deployment Board
	</asp:HyperLink>
	<uc1:ActivityDashboard runat="server" ID="ucActivityDashboard" />
	<hr class="color-line" />
	<!-- Header -->
	<div>
		<div style="text-align: center;">
			<asp:Image runat="server" ID="imgTeamLogo" class="memberPhoto" style="width: 70px; height: auto;" />
			<h4><%=_teamName%> Brief</h4>
		</div>
		<div runat="server" id="divHideDeploymentSelect" visible="false">
			<asp:Label ID="lblDeploymentCount" runat="server" CssClass="small"></asp:Label>
			<br />
			<select class="deployments-select2">
				<option></option>
				<optgroup label="Your Deployments Ordered By Most Recent to Oldest"></optgroup>
			</select>
		</div>
	</div>	
	<h1 class="no-margin"><%=_deploymentName%></h1>
	<b>Report Date: <%=_deploymentDate.ToLongDateString() %></b>
	<input type="hidden" id="hdnDeploymentDate" value="<%= _deploymentDate.ToString("yyyy-MM-dd") %>" />
	<br />
	<br />
	<br />
	<asp:Panel ID="pnlReportContent" runat="server">
			<div class="hpanel">
				<ul class="nav nav-tabs">
					<li class="active"><a data-toggle="tab" href="#tab-6"><i class="fa fa-home pe-2x"></i> Home</a></li>
					<li><a data-toggle="tab" href="#tab-8"><i class="fa fa-id-card pe-2x"></i> Positions</a></li>
					<li><a data-toggle="tab" href="#tab-7"><i class="fa fa-clock-o pe-2x"></i> Timesheet</a></li>
					<li><a data-toggle="tab" href="#tab-1"><i class="fa fa-bar-chart pe-2x"></i> Dashboard</a></li>
					<li><a data-toggle="tab" href="#tab-5"><i class="fa fa-street-view pe-2x"></i> Utilization</a></li>
					<li><a data-toggle="tab" href="#tab-2"> <i class="fa fa-file-text pe-2x"></i> Operations</a></li>
					<li><a data-toggle="tab" href="#tab-4"><i class="fa fa-print pe-2x"></i> Print</a></li>	
				</ul>
				<div class="tab-content">
					<div id="tab-8" class="tab-pane">
						<div class="panel-body">
							<table id="tblPositions" class="footable table table-stripped" data-page-size="50" data-filter=#filter>
								<thead>
									<tr>
										<th data-toggle="true">Position</th>
									</tr>
								</thead>
								<tbody>
									<asp:Repeater ID="rptPositions" runat="server" OnItemDataBound="rptPositions_ItemDataBound">
										<ItemTemplate>
											<tr>
												<td style="line-height:1.5em;">
													<asp:Label CssClass="text-info font-bold" ID="lblPosition" runat="server"></asp:Label>
													<br />
													<asp:Label CssClass="text-info" ID="lblTime" runat="server"></asp:Label>
													<div class="text-muted small M-0">
														<asp:Literal ID="litRemainingPositions" runat="server"></asp:Literal>
													</div>
													<asp:HyperLink ID="hypGetTrained" Font-Underline="true" Target="_blank" runat="server" Text="Training"></asp:HyperLink>
													<i class="fa fa-book"></i>
												</td>
											</tr>
										</ItemTemplate>
									</asp:Repeater>
								</tbody>
								<tfoot>
									<tr>
										<td colspan="5">
											<ul class="pagination pull-right"></ul>
										</td>
									</tr>
								</tfoot>
							</table>
						</div>
					</div>
					<div id="tab-6" class="tab-pane active">
						<div class="panel-body">
							<!-- Responsive stat grid for Bootstrap 3.3.7 -->
							<div class="m-t-xl m-b-xl">
							  <div class="row stats-grid">

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Disaster Name:</small>
									<h5 class="stat-value"><%=_disasterName%></h5>
									<div>Type: <b><%=_disasterType%></b></div>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Deployment:</small>
									<h5 class="stat-value"><%=_deploymentName%></h5>
									<div>Status: <b><%=_deploymentStatus%></b></div>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Deployment Dates:</small>
									<h5 class="stat-value"><%=_deploymentBeginDate%> - <%=_deploymentEndDate%></h5>
									<h1 class="stat-value"><%=_totalDaysDeployed%> Days</h1>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Team:</small>
									<h5 class="stat-value"><%=_teamName%></h5>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Location:</small>
									<h5 class="stat-value break-lines"><%=_deploymentAddress%></h5>
									<div>County: <b><%=_deploymentCounty%></b></div>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Total Hours:</small>
									<h1 class="stat-value">---</h1>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Total Volunteers Deployed:</small>
									<h1 class="stat-value"><%=_totalVolunteersDeployed%></h1>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Total $ Impact:</small>
									<h1 class="stat-value">---</h1>
								  </div>
								</div>

								<div class="col-xs-12 col-sm-6 col-md-3">
								  <div class="stat-card">
									<small class="stats-label-home">Elderly Population:</small>
									<h5 class="stat-value"><%=_elderlyPopulation%></h5>
								  </div>
								</div>
							  </div>
							</div>
						</div>
					</div>
					<div id="tab-7" class="tab-pane">
						<div class="panel-body">
							<div class="row m-b-lg">
								<div class="col-xs-12">
									<h1 class="m-b-lg">Volunteers for <%=_deploymentDate.ToShortDateString()%></h1>
									<button type="button" id="btnAddVolunteer" class="btn btn-md m-b-lg btn-primary pull-right">Add Volunteer</button>
									<table id="tblParticipants" class="footable table table-stripped toggle-arrow-tiny" data-page-size="50" data-filter=#filter>
										<thead>
											<tr>
												<th data-toggle="true">Participant Name</th>
												<th>Role (Arrival - Departure)</th>
												<th data-hide="phone, tablet">Phone</th>
											</tr>
										</thead>
										<tbody>
											<asp:Repeater ID="rptParticipants" runat="server" OnItemDataBound="rptParticipants_ItemDataBound">
												<ItemTemplate>
													<tr class="user-row <%=hasTimeSheetRowColor%>" data-userid='<%# Eval("UserId") %>' data-organizationeventid='<%# Eval("OrganizationEventId") %>'>
														<td>
															<asp:Image id="imgProfilePhoto" runat="server" CssClass="memberPhoto pull-left m-r-sm" />
															<uc1:TeamLogo runat="server" ID="ucTeamLogo" UserId='<%# Eval("UserId") %>' PageName="participants" />
														</td>
														<td class="text-left">
															<b><asp:Literal ID="litPositionName" runat="server"></asp:Literal></b>
														</td>
														<td class="text-left">
															<asp:Literal ID="litParticipantPhone" runat="server"></asp:Literal>
														</td>
													</tr>
												</ItemTemplate>
											</asp:Repeater>
										</tbody>
										<tfoot>
											<tr>
												<td colspan="5">
													<ul class="pagination pull-right"></ul>
												</td>
											</tr>
										</tfoot>
									</table>
								</div>
							</div>
						</div>
					</div>
					<div id="tab-1" class="tab-pane">
						<div class="panel-body">
							<h4>Impact Dashboard - <%=_deploymentDate.ToLongDateString() %></h4>
							<div class="row m-b-lg">
								<div class="col-xs-12">
									This section shows key charts and metrics that capture the team’s impact today. Review progress, trends, and performance insights to see how today’s efforts are making a difference.
								</div>
							</div>
							<div id="masonry-grid" class="masonry-grid">
								<div class="hpanel hbgviolet grid-item">
									<div class="panel-body h-200">
										<h4 class="no-margins">
											<i class="pe-7s-date fa-1x"></i> Days on the Ground
										</h4>
										<h1 class="font-extra-bold m-xs" style="font-size: 9rem;">
											<%=_currentDaysDeployed%>
										</h1>
										<small class="stats-label m-b-md">(Of <b><%=_totalDaysDeployed%></b> Days Deployed)</small><br />
										<small class="stats-label m-b-md"><%=_deploymentBeginDate%></small><br />
										<small class="stats-label m-b-md">Thru<br /> <%=_deploymentEndDate%></small>
									</div>
								</div>
								<div class="hpanel hbgviolet grid-item">
									<div class="panel-body h-200">
										<h4 class="no-margins">
											<i class="pe-7s-id fa-1x m-xs"></i> Volunteers
										</h4>
										<small class="stats-label m-b-md"><%=_deploymentDate.ToLongDateString()%></small>
										
										<h1 class="font-extra-bold no-margins"><%=_totalVolunteersToday%></h1>
										<small class="stats-label m-b-md">(Of <%=_totalVolunteersDeployed%> Deployed)</small>
										<h1 class="font-extra-bold no-margins"><%=_totalHoursToday%></h1>
										<small class="stats-label m-b-md"><i class="pe-7s-timer fa-1x"></i> days hours</small>
										<h1 class="font-extra-bold no-margins"><%=_totalFinancialImpactToday%></h1>
										<small class="stats-label m-b-md"><i class="pe-7s-graph2 fa-1x"></i> days impact</small>
									</div>
								</div>
								<div class="hpanel hbgviolet grid-item">
									<div class="panel-body h-200" style="padding:8px;">
										<h4 class="no-margins">
											<i class="pe-7s-date fa-1x"></i> Volunteer Hours
										</h4>
										<div class="table-responsive no-margins" style="max-height: 500px; overflow-y: auto;">
											<table class="table">
												<tbody>
													<tr>
														<td>
															Jon R
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Camille G
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Rob G
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Becky L
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Jon R
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Camille G
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Rob G
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Becky L
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Jon R
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Camille G
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Rob G
														</td>
														<td>7 hours</td>
													</tr>
													<tr>
														<td>
															Becky L
														</td>
														<td>7 hours</td>
													</tr>
												</tbody>
											</table>
										</div>
									</div>
								</div>
								<div class="hpanel hbgviolet grid-item">
									<div class="panel-body h-200">
										<h4 class="no-margins">
											<i class="pe-7s-ticket fa-1x m-b-md"></i> Tickets
										</h4>
								
										<h1 class="font-extra-bold no-margins">12</h1>
										<small class="stats-label m-b-md"><i class="pe-7s-users fa-1x"></i> new</small>
										<h1 class="font-extra-bold no-margins">3</h1>
										<small class="stats-label m-b-md"><i class="pe-7s-timer fa-1x"></i> active</small>
										<h1 class="font-extra-bold no-margins">23</h1>
										<small class="stats-label m-b-md"><i class="pe-7s-graph2 fa-1x"></i> closed</small>
									</div>
								</div>
								<div class="hpanel hbgviolet grid-item">
									<div class="panel-body h-200">
										<h4 class="no-margins">
											<i class="pe-7s-gift fa-1x m-b-md"></i> Donated Goods
										</h4>
								
										<h1 class="font-extra-bold no-margins">12</h1>
										<small class="stats-label m-b-md"><i class="pe-7s-users fa-1x"></i> total</small>
										<h1 class="font-extra-bold no-margins">578</h1>
										<small class="stats-label m-b-md"><i class="pe-7s-timer fa-1x"></i> hours</small>
										<h1 class="font-extra-bold no-margins">$84,987</h1>
										<small class="stats-label m-b-md"><i class="pe-7s-graph2 fa-1x"></i> impact</small>
									</div>
								</div>
							</div>
						</div>
					</div>
					<div id="tab-2" class="tab-pane">
						<div class="panel-body">
							<h4>Operations Overview - <%=_deploymentDate.ToLongDateString() %></h4>
							<div class="row">
								<div class="col-xs-12">
									A snapshot of today’s deployments, impact stories, and critical funding highlights. See where teams are working, the difference they’ve made on the ground, and the key lessons shaping tomorrow’s response.
								</div>
							</div>
							<!-- Current Deployments -->
							<div class="section">
								<h4>📍 Active Deployments</h4>
								<asp:Repeater ID="rptDeployments" runat="server">
									<ItemTemplate>
										<span class="label-badge"><b><%# Eval("DeploymentName") %></b> - <%# Eval("EventName") %></span>
									</ItemTemplate>
								</asp:Repeater>
							</div>
							<!-- Daily Summary & Impact Story -->
							<div class="section">
								<h4>📅 Daily Overview & Impact Story</h4>
								<p><strong>Daily Summary:</strong> Today’s operations focused on flood relief in the Mississippi Delta region. Volunteer teams cleared debris from 18 properties, delivered over 90 essential supply kits, and provided wellness checks to 42 residents still without power. Rapid coordination between Stability.org partners enabled coverage across 4 rural parishes.</p>
								<p><strong>Impact Story:</strong> In Issaquena County, our team discovered an elderly couple stranded without transportation or power for four days. Volunteers navigated flooded backroads to bring supplies, charge their medical equipment using portable solar units, and coordinate with local responders to evacuate them to safety. Their gratitude was immense and a reminder of why this mission matters.</p>
							</div>

							<!-- Funders Summary -->
							<div class="section" style="background-color: #fcf8e3; border-left: 5px solid #f0ad4e;">
								<h4>🔎 Funders Highlights</h4>
								<ul>
									<li>💡 93% of donations deployed within 48 hours</li>
									<li>📦 578 resources delivered to 3 counties</li>
									<li>👩‍⚕️ 12 medics and 4 logistics coordinators activated</li>
									<li>🤝 Partnered with 3 local churches and Rotary Club District 6840</li>
									<li>📍 Focused response in rural underserved areas</li>
									<li>🧠 Lessons learned: Need to pre-stage fuel and solar power</li>
								</ul>
								<a href="https://stability.org/donate" class="btn btn-yellow btn-lg">💛 Donate For These Deployments</a>
							</div>
						</div>
					</div>
					<div id="tab-4" class="tab-pane">
						<div class="panel-body">
							<h4>Print Report - <%=_deploymentDate.ToLongDateString() %></h4>
						</div>
					</div>
					<div id="tab-5" class="tab-pane">
						<div class="panel-body">
							<h4>Volunteer Snapshot - <%=_deploymentDate.ToLongDateString() %></h4>
							<h2 class="m-t-none">Volunteer Snapshot</h2>
							<div class="small m-t-xs">
								These two graphs show the story of our deployment day by day.
								The blue graph tracks the number of work orders—requests for help from survivors.
								The green shows the number of volunteers committed to meet those needs, the gray shows the number who have said they may be available to help.
								Together, they illustrate the balance between community requests and our team’s capacity to respond.
							</div>
							<div class="m-t-md">
								<div class="chart-container">
									<canvas id="lineOptions"></canvas>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
	</asp:Panel>
		

    <div id="myModal" class="modal fade" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document">
            <div class="modal-content">
                <div class="color-line"></div>
                <div class="modal-header">
                    <h5 class="modal-title"><span id="participantName"></span></h5>
                    <div class="panel-body">
                        <div class="row" style="padding:0px !important;">
                            <div class="col-xs-12">
                                <a id="linkViewProfile" href="#" target="_blank">View Profile</a><br />
                                Email: <span id="participantEmail"></span><br />
                                Phone: <span id="participantPhone"></span>
                                <br />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-body">
					<table id="timesheetTable" class="footable" data-paging="false" data-filtering="true" data-page-size="100">
                        <tbody>
                            <!-- Data will be populated here by FooTable -->
                        </tbody>
					</table>
					<button type="button" class="btn btn-sm m-t-md btn-default" id="btnOpenInsertModal">New Time Entry</button>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
	
		
	<!-- Paste this modal markup near the bottom of the page (e.g. before the closing </form> or before the footer) -->
	<!-- Modal for editing time punches -->
	<div class="modal fade" id="editModal" tabindex="-1" role="dialog" aria-labelledby="editModalLabel" aria-hidden="true">
		<div class="modal-dialog" role="document">
			<div class="modal-content">
				<div class="color-line"></div>
				<div class="modal-header">
					<h5 class="modal-title" id="editModalLabel">Edit Time Punch</h5>
				</div>
				<div class="modal-body">
					<input type="hidden" id="hfTimesheetId" />
					<div class="form-group">
						<label for="timePunch">Time</label>
						<input type="datetime-local" id="timePunch" class="form-control" style="padding:10px; font-size:1.5em;" />
					</div>
					<div class="form-group">
						<label for="modalDescription">Detailed Description</label> (A detailed description of your work is important for impact reporting.)
						<div class="note-content">
							<textarea id="modalDescription" class="form-control" style="padding:10px; font-size:1.5em; height:160px; min-height:120px; max-height:50vh; resize:vertical; overflow:auto;"></textarea>
						</div>
					</div>
				</div>
				<div class="modal-footer">
					<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
					<button type="button" class="btn btn-primary" onclick="saveTimePunch()">Save changes</button>
				</div>
			</div>
		</div>
	</div>
		
	<!-- Add Volunteer modal and supporting JS -->
	<div class="modal fade" id="addVolunteerModal" tabindex="-1" role="dialog" aria-labelledby="addVolunteerLabel" aria-hidden="true">
	  <div class="modal-dialog" role="document">
		<div class="modal-content">
			<div class="color-line"></div>
		  <div class="modal-header hmodal-info">
			<h5 class="modal-title" id="addVolunteerLabel">Add Volunteer to Deployment</h5>
		  </div>
		  <div class="modal-body">
			<input type="hidden" id="hfAddVolunteerUserId" />
			<div class="form-group">
			  <label for="volunteerSearch">Volunteer (search organization members)</label>
				<div class="autocomplete-wrap">
					<input id="volunteerSearch" class="form-control" placeholder="Type name..." />
				</div>
			</div>
			<div class="form-group">
			  <label for="selOpenPositions">Position (available today for this deployment)</label>
			  <select id="selOpenPositions" class="form-control"></select>
			</div>
		  </div>
		  <div class="modal-footer">
			<button type="button" id="btnConfirmAddVolunteer" class="btn btn-primary">Add Volunteer</button>
			<button type="button" class="btn btn-secondary" data-dismiss="modal">Cancel</button>
		  </div>
		</div>
	  </div>
	</div>

	<!-- Modal for inserting a new time punch -->
	<div class="modal fade" id="insertModal" tabindex="-1" role="dialog" aria-labelledby="insertModalLabel" aria-hidden="true">
		<div class="modal-dialog modal-sm" role="document">
			<div class="modal-content">
				<div class="color-line"></div>
				<div class="modal-header">
					<h5 class="modal-title" id="insertModalLabel">New Time Punch</h5>
				</div>
				<div class="modal-body">
					<input type="hidden" id="hfInsertUserId" />
					<input type="hidden" id="hfInsertDate" />
					<input type="hidden" id="hfPageOrganizationId" value="<%= organizationId %>" />
					<input type="hidden" id="hfPageOrganizationEventId" value="<%= organizationEventId %>" />

					<div id="divOrganizationLabel" class="timeRecordingContainer">
						<strong>You selected:</strong><br />
						<asp:Label ID="lblOrganization" runat="server"></asp:Label>
					</div>

					<div class="form-group">
						<label for="newTimePunch">Time</label>
						<input type="time" id="newTimePunch" class="form-control" style="padding:10px; font-size:1.5em;" />
					</div>
					<div class="form-group">
						<label for="modalDescription">Detailed Description</label> (A detailed description of your work is important for impact reporting.)
						<div class="note-content">
							<textarea id="newDescription" class="form-control" style="padding:10px; font-size:1.5em; height:160px; min-height:120px; max-height:50vh; resize:vertical; overflow:auto;"></textarea>
						</div>
					</div>
				</div>
				<div class="modal-footer">
					<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
					<button type="button" class="btn btn-primary" onclick="insertTimePunch()">Insert</button>
				</div>
			</div>
		</div>
	</div>



	<script>
		$(document).ready(function () {

			var grid = document.querySelector('#masonry-grid');
			var masonry = new Masonry(grid, {
				itemSelector: '.grid-item',
				gutter: 10, // Add spacing between items
				percentPosition: true
			});

			// Reinitialize Masonry when the tab becomes active
			$('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
				var targetTab = $(e.target).attr('href'); // Get the target tab ID
				if (targetTab === '#tab-1') { // Check if the active tab is the one containing the Masonry grid
					masonry.layout(); // Trigger Masonry layout
				}
			});

			var lineData = {
				labels: [<%=availableDates%>],
				datasets: [
					{
						label: "Confirmed Volunteers",
						backgroundColor: 'rgba(98, 203, 49, .6)',
						pointBorderWidth: 1,
						pointBackgroundColor: "rgba(98, 203, 49,1)",
						pointRadius: 3,
						pointBorderColor: '#ffffff',
						borderWidth: 2,
						data: [<%=teamCounts%>]
					},
					{
						label: "Help Requests",
						backgroundColor: 'rgba(61, 169, 252, .7)',
						pointBorderWidth: 1,
						pointBackgroundColor: "rgba(61, 169, 252,1)",
						pointRadius: 3,
						pointBorderColor: '#ffffff',
						borderWidth: 2,
						data: [6, 14, 29, 17, 76, 4, 17]
					},
					{
						label: "Unconfirmed Volunteers",
						backgroundColor: 'rgba(204, 204, 204, .4)',
						pointBorderWidth: 1,
						pointBackgroundColor: "rgba(204, 204, 204, 1)",
						pointRadius: 3,
						pointBorderColor: '#ffffff',
						borderWidth: 2,
						data: [22, 44, 67, 43, 76, 45, 4]
					}
				]
			};

			var lineOptions = {
				responsive: true,
				maintainAspectRatio: true,
				aspectRatio: 2, // Adjust aspect ratio
				plugins: {
					legend: {
						labels: {
							font: {
								size: window.innerWidth < 768 ? 10 : 12 // Adjust font size for mobile
							}
						}
					}
				},
				scales: {
					x: {
						ticks: {
							font: {
								size: window.innerWidth < 768 ? 8 : 10 // Adjust x-axis font size
							},
							maxRotation: 45, // Rotate labels for better readability
							minRotation: 0
						}
					},
					y: {
						ticks: {
							font: {
								size: window.innerWidth < 768 ? 8 : 10 // Adjust y-axis font size
							}
						}
					}
				}
			};

			var ctx = document.getElementById("lineOptions").getContext("2d");
			new Chart(ctx, { type: 'line', data: lineData, options: lineOptions });

			//BEGIN NESTABLE EXPAND/COLLAPSE
			// activate Nestable for list 2
			$('#nestable2').nestable({
				group: 1
			}).on('change', updateOutput);

			// Collapse all items on page load
			$('#nestable2').nestable('collapseAll');

			var updateOutput = function (e) {
				var list = e.length ? e : $(e.target),
					output = list.data('output');

				if (window.JSON) {
					output.val(window.JSON.stringify(list.nestable('serialize')));
				} else {
					output.val('JSON browser support required for this demo.');
				}
			};

			$('#nestable-menu').on('click', function (e) {
				var target = $(e.target),
					action = target.data('action');
				if (action === 'expand-all') {
					$('.dd').nestable('expandAll');
				}
				if (action === 'collapse-all') {
					$('.dd').nestable('collapseAll');
				}
			});
			//END NESTABLE EXPAND/COLLAPSE
		});

		$(window).on('load', function () {
			$('.footable').footable();
		});

	</script>
		<script>
			// Remove any previous handlers and attach one delegated handler
			$(document).off('click', '.user-row');
			$(document).on('click', '.user-row', function (e) {
				e.preventDefault();

				// Visual selection
				$('.user-row').removeClass('selected');
				$(this).addClass('selected');

				var userId = $(this).data('userid');
				var organizationEventId = $(this).data('organizationeventid');
				if (!userId || !organizationEventId) {
					console.warn('Missing userId or organizationEventId on row.');
					return;
				}

				// Prepare modal header and profile link (email/phone remain blank unless you add a separate call)
				$('#participantName').text('Loading...');
				$('#linkViewProfile').attr('href', '/V1/Member/Default.aspx?userId=' + userId);
				$('#participantEmail').text('');
				$('#participantPhone').text('');

				// Fetch timesheets and show modal when ready
				refreshTimesheetTable(userId, organizationEventId);
			});

			function refreshTimesheetTable(userId, organizationEventId) {
				// set hidden user id for inserts
				$('#hfInsertUserId').val(userId);

				var date = $('#hdnDeploymentDate').val();
				var $tbody = $('#timesheetTable tbody').empty();
				$tbody.append('<tr><td colspan="5"><em>Loading...</em></td></tr>');

				// return the jqXHR so callers can chain .done/.fail
				return $.ajax({
					type: "POST",
					url: "/V1/NonProfit/SituationReport.aspx/GetUserEventTimesheets",
					data: JSON.stringify({ userId: userId, organizationEventId: organizationEventId, date: date }),
					contentType: "application/json; charset=utf-8",
					dataType: "json"
				}).done(function (response) {
					var res = response && (response.d || response) || {};
					var items = res.Items || [];

					// Populate profile header
					var profile = res.Profile || { Fullname: '', Email: '', PhoneNumber: '' };
					$('#participantName').text(profile.Fullname || 'Participant');
					$('#participantEmail').html(formatEmail(profile.Email || ''));
					$('#participantPhone').html(formatPhoneNumber(profile.PhoneNumber || ''));
					$('#linkViewProfile').attr('href', '/V1/Member/Default.aspx?userId=' + encodeURIComponent(userId));

					// Append total hours after participant name
					$('#participantName').find('small.timesheet-total').remove();
					var totalText = res.TotalHours || '0h 0m';
					$('#participantName').append(' <small class="timesheet-total">Total: ' + htmlEncode(totalText) + '</small>');

					// Toggle modal border to indicate needs-fix (odd punches)
					if (res.NeedsFix) {
						$('#myModal .modal-content').css('border', '3px solid #d9534f'); // red
					} else {
						$('#myModal .modal-content').css('border', '');
					}

					// Render table rows
					renderTimesheetTable(items);

					// Show modal after content is ready
					$('#myModal').modal('show');
				}).fail(function (xhr, status, err) {
					console.error('GetUserEventTimesheets error:', err, xhr && xhr.responseText);
					$('#timesheetTable tbody').empty().append('<tr><td colspan="5"><em>Error loading punches.</em></td></tr>');
					$('#participantName').text('Participant');
					$('#participantEmail').text('');
					$('#participantPhone').text('');
					$('#myModal .modal-content').css('border', '');
					$('#myModal').modal('show');
				});
			}
			// Render timesheet rows into #timesheetTable tbody
			function renderTimesheetTable(items) {
				var $tbody = $('#timesheetTable tbody').empty();

				if (!items || items.length === 0) {
					$tbody.append('<tr><td colspan="5"><em>No time punches for this user/date.</em></td></tr>');
					$('#timesheetTable').trigger('footable_initialized');
					return;
				}

				$.each(items, function (i, item) {
					var id = item.TimesheetId;
					var timeIso = item.TimePunchIso || '';
					var timeFormatted = item.TimePunchFormatted || '';
					var tz = item.TimeZone || '';
					var desc = item.Description || '';

					// Determine 1-based row number and alternate rotation + color
					var rowNumber = i + 1;
					var isEven = (rowNumber % 2 === 0);
					var rotationClass = isEven ? 'fa-rotate-270' : 'fa-rotate-90';
					var color = isEven ? 'red' : 'green';

					// Put the punch block into a single row spanning columns (keeps UI compact)
					var row = '<tr>' +
						'<td colspan="5">' +
						'<input type="button" value="Edit" onclick="editTimePunch(\'' + encodeJsString(timeIso) + '\', \'' + encodeJsString(desc) + '\', \'' + id + '\'); return false;" class="btn btn-sm btn-default m-b-md" /> ' +
						'<input type="button" value="Delete" onclick="confirmDelete(\'' + id + '\'); return false;" class="btn btn-sm btn-default m-b-md" /> ' +
						'<span style="margin-left:8px;"><i class="fa fa-hand-pointer-o ' + rotationClass + '" style="color:' + color + '"></i> <span id="time-' + id + '"><b>' + htmlEncode(timeFormatted) + '</b> ' + htmlEncode(tz) + '</span></span> ' +
						'<span id="description-' + id + '" style="margin-left:10px;">' + htmlEncode(desc) + '</span>' +
						'</td>' +
						'</tr>';
					$tbody.append(row);
				});

				// Re-init Footable on updated table
				try { $('#timesheetTable').trigger('footable_initialized'); } catch (e) { /* ignore */ }
			}

			// Opens the modal and populates fields.
			function editTimePunch(timePunch, description, timesheetId) {
				// Defensive: if timePunch is null/undefined leave blank
				var formatted = '';
				if (timePunch) {
					// If value already contains 'T' and at least yyyy-MM-ddTHH:mm, slice to 16 chars
					if (timePunch.indexOf('T') !== -1) formatted = timePunch.slice(0, 16);
					else {
						// try ISO-conversion: replace space with 'T' then slice
						formatted = (timePunch + '').replace(' ', 'T').slice(0, 16);
					}
				}

				$('#timePunch').val(formatted);
				$('#modalDescription').val(description || '');
				$('#hfTimesheetId').val(timesheetId || '');
				$('#editModal').modal('show');
			}

			function saveTimePunch() {
				var timesheetId = $('#hfTimesheetId').val();
				var newTimeIso = $('#timePunch').val();    // datetime-local value "yyyy-MM-ddTHH:mm"
				var newDescription = $('#modalDescription').val();

				if (!timesheetId) {
					alert('Missing timesheet id.');
					return;
				}

				$.ajax({
					type: 'POST',
					url: "/V1/NonProfit/SituationReport.aspx/UpdateTimePunch",
					contentType: 'application/json; charset=utf-8',
					data: JSON.stringify({ timesheetId: timesheetId, newTimeIso: newTimeIso, newDescription: newDescription }),
					dataType: 'json'
				}).done(function (response) {
					var result = response && response.d ? response.d : response;

					if (result && (result.success === true || typeof result.success === 'undefined')) {

						// Compute a nicely formatted time string (fallback to raw string if parsing fails)
						var dateObj = null;
						if (newTimeIso) {
							try {
								dateObj = new Date(newTimeIso);
								if (isNaN(dateObj.getTime())) dateObj = new Date(newTimeIso.replace(' ', 'T'));
							} catch (e) {
								dateObj = null;
							}
						}
						var formattedTime = dateObj ? dateObj.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }) : (newTimeIso || '');

						var $timeLabel = $('#time-' + timesheetId);
						var $descriptionLabel = $('#description-' + timesheetId);

						if ($timeLabel.length) $timeLabel.text(formattedTime);
						if ($descriptionLabel.length) $descriptionLabel.text(newDescription);

						// Blink effect to highlight the change
						if ($timeLabel.length) $timeLabel.fadeOut(200).fadeIn(200).fadeOut(200).fadeIn(200);
						if ($descriptionLabel.length) $descriptionLabel.fadeOut(200).fadeIn(200).fadeOut(200).fadeIn(200);

						// Clear modal inputs and hide modal
						$('#timePunch').val('');
						$('#modalDescription').val('');
						$('#hfTimesheetId').val('');
						$('#editModal').modal('hide');

						// Refresh the timesheet table (this will update the timesheet-total shown in the participant header)
						var $sel = $('.user-row.selected');
						if ($sel.length) {
							refreshTimesheetTable($sel.data('userid'), $sel.data('organizationeventid'));
						}
					} else {
						alert('Save failed.');
					}
				}).fail(function (xhr, status, error) {
					var msg = xhr.responseText || error || 'Save failed';
					alert('Error saving time punch: ' + msg);
				});
			}

			(function () {
				// open modal button
				$(document).on('click', '#btnAddVolunteer', function (e) {
					e.preventDefault();
					// clear inputs
					$('#hfAddVolunteerUserId').val('');
					$('#volunteerSearch').val('');
					$('#selOpenPositions').empty();

					// load open positions for the event
					var organizationEventId = $('#hfPageOrganizationEventId').val() || '';
					if (!organizationEventId) {
						swal('Error!', 'No deployments exist.', 'error');
						return;
					}
					$.ajax({
						type: 'POST',
						url: '/V1/NonProfit/SituationReport.aspx/GetOpenPositions',
						contentType: 'application/json; charset=utf-8',
						dataType: 'json',
						data: JSON.stringify({
							organizationEventId: organizationEventId,
							deploymentDate: $('#hdnDeploymentDate').val()   // <-- new parameter
						})
					}).done(function (resp) {
						var list = resp && (resp.d || resp) || [];
						var $sel = $('#selOpenPositions');
						$sel.empty();
						// Add blank / choose
						$sel.append($('<option/>').val('').text('-- choose a position --'));
						list.forEach(function (p) {
							$sel.append($('<option/>').val(p.OrganizationEventPositionId).text(p.PositionName));
						});
						$('#addVolunteerModal').modal('show');
					}).fail(function () {
						swal('Error!', 'Could not load open positions.', 'error');
					});
				});

				$('#volunteerSearch').autocomplete({
					minLength: 2,
					delay: 250,

					// THIS is the correct append target
					appendTo: '#addVolunteerModal .autocomplete-wrap',

					source: function (request, response) {
						var orgId = $('#hfPageOrganizationId').val();
						if (!orgId) { response([]); return; }

						$.ajax({
							url: '/V1/NonProfit/SituationReport.aspx/SearchOrganizationMembers',
							type: 'POST',
							contentType: 'application/json; charset=utf-8',
							dataType: 'json',
							data: JSON.stringify({
								organizationId: orgId,
								q: request.term
							})
						}).done(function (res) {
							var list = res && (res.d || res) || [];
							response(list.map(u => ({
								label: u.Fullname,
								value: u.Fullname,
								userId: u.UserId
							})));
						}).fail(() => response([]));
					},

					select: function (e, ui) {
						$('#hfAddVolunteerUserId').val(ui.item.userId);
					},

					change: function (e, ui) {
						if (!ui.item) $('#hfAddVolunteerUserId').val('');
					}
				});


				// confirm & submit
				$(document).on('click', '#btnConfirmAddVolunteer', function (e) {
					e.preventDefault();
					var userId = $('#hfAddVolunteerUserId').val() || '';
					var selPosition = $('#selOpenPositions').val() || '';
					var organizationId = $('#hfPageOrganizationId').val() || '';
					var organizationEventId = $('#hfPageOrganizationEventId').val() || '';
					var deploymentDate = $('#hdnDeploymentDate').val() || '';

					if (!userId) {
						swal('Error!', 'Please choose a volunteer from the search results.', 'error');
						return;
					}
					if (!selPosition) {
						swal('Error!', 'Please choose a position.', 'error');
						return;
					}
					if (selPosition === 'other' && !other.trim()) {
						swal('Error!', 'Please enter the other position name.', 'error');
						return;
					}

					swal({
						title: 'Confirm',
						text: 'Add this volunteer to the deployment?',
						type: 'warning',
						showCancelButton: true,
						confirmButtonText: 'Yes, add',
						cancelButtonText: 'Cancel'
					}, function (isConfirm) {
						if (!isConfirm) return;

						// call server
						$.ajax({
							type: 'POST',
							url: '/V1/NonProfit/SituationReport.aspx/InsertClaimedPosition',
							contentType: 'application/json; charset=utf-8',
							dataType: 'json',
							data: JSON.stringify({
								userId: userId,
								organizationEventPositionId: selPosition,
								organizationEventId: organizationEventId,
								organizationId: organizationId,
								deploymentDate: deploymentDate
							})
						}).done(function (resp) {
							var r = resp && (resp.d || resp) || {};
							if (r.success) {
								$('#addVolunteerModal').modal('hide');
								swal('Added!', 'Volunteer added successfully.', 'success');
								// refresh page so participant list is updated server-side
								/*setTimeout(function () { location.reload(); }, 600);*/
								// Try to open the participant timesheet modal for the newly added user
								// `userId` and `organizationEventId` are captured from the outer scope
								refreshTimesheetTable(userId, organizationEventId)
									.done(function () {
										// Ensure insertion helpers are set so the user can add a time immediately
										$('#hfInsertUserId').val(userId);
										$('#hfInsertDate').val($('#hdnDeploymentDate').val() || '');

										// Prefill a sensible default time (current local HH:mm)
										var now = new Date();
										var hh = String(now.getHours()).padStart(2, '0');
										var mm = String(now.getMinutes()).padStart(2, '0');
										$('#newTimePunch').val(hh + ':' + mm);
										$('#newDescription').val('');

										// Show the New Time Punch modal (user can also use existing punches in the participant modal)
										$('#insertModal').modal('show');
									})
									.fail(function () {
										// If we couldn't refresh (participant not present server-side yet), fall back to reload
										setTimeout(function () { location.reload(); }, 600);
									});
							} else {
								swal('Error!', r.message || 'Insert failed.', 'error');
							}
						}).fail(function (xhr) {
							swal('Error!', 'An error occurred inserting the volunteer.', 'error');
						});
					});
				});
			})();


			function confirmDelete(timesheetId) {
				swal({
					title: "Are you sure?",
					text: "You won't be able to revert this!",
					type: "warning",
					showCancelButton: true,
					confirmButtonColor: "#3085d6",
					cancelButtonColor: "#d33",
					confirmButtonText: "Yes, delete it!",
					cancelButtonText: "No, cancel",
					closeOnConfirm: false, // Keep the dialog open until the action completes
					closeOnCancel: true
				}, function (isConfirm) {
					if (isConfirm) {
						deleteTimesheet(timesheetId);
					}
				});
			}

			function deleteTimesheet(timesheetId) {
				$.ajax({
					type: "POST",
					url: "/V1/NonProfit/SituationReport.aspx/DeleteTimesheet",
					contentType: "application/json; charset=utf-8",
					data: JSON.stringify({ timesheetId: timesheetId }),
					success: function (response) {
						// Access the 'd' property for the actual response
						const result = response.d;

						if (result.success) {
							// Remove the row dynamically

							var $sel = $('.user-row.selected');
							// Replaced the row-removal with a refresh call to reload the timesheet table for the selected user/event
							if ($sel.length) {
								refreshTimesheetTable($sel.data('userid'), $sel.data('organizationeventid'));
							}
							swal("Deleted!", "Your timesheet has been deleted.", "success");
						} else {
							swal("Error!", result.message, "error");
						}
					},
					error: function (xhr, status, error) {
						swal("Error!", "An error occurred while deleting the timesheet.", "error");
					}
				});
			}

			function insertTimePunch() {
				var rawValue = $('#newTimePunch').val(); // "HH:mm" (time input) or "yyyy-MM-ddTHH:mm" (datetime-local)
				var description = $('#newDescription').val();
				var userTimeZone = (Intl && Intl.DateTimeFormat) ? Intl.DateTimeFormat().resolvedOptions().timeZone : '';
				var userLocalTimeValue = new Date().toISOString();

				// prefer explicit hidden field, fallback to selected row attribute
				var timesheetUserId = ($('#hfInsertUserId').val() || $('.user-row.selected').data('userid') || '').toString();
				var organizationId = $('#hfPageOrganizationId').val() || '';
				var organizationEventId = $('#hfPageOrganizationEventId').val() || '';

				if (!rawValue) {
					swal("Error!", "Please select a time.", "error");
					return;
				}
				if (!organizationId) {
					swal("Error!", "Organization ID is missing for this page.", "error");
					return;
				}
				if (!organizationEventId) {
					swal("Error!", "Organization Event ID is missing for this page.", "error");
					return;
				}
				if (!description) {
					swal("Error!", "Please enter a description.", "error");
					return;
				}
				if (!timesheetUserId) {
					swal("Error!", "No participant selected. Re-open the participant modal and try again.", "error");
					return;
				}

				// Build timePunchValue — always use the page date when input type is "time"
				var timePunchValue = rawValue;
				if ($('#newTimePunch').attr('type') === 'time') {
					var datePart = $('#hdnDeploymentDate').val() || new Date().toISOString().slice(0, 10);
					timePunchValue = datePart + 'T' + rawValue.slice(0, 5);
				}

				$.ajax({
					type: 'POST',
					url: '/V1/NonProfit/SituationReport.aspx/InsertTimePunch',
					contentType: 'application/json; charset=utf-8',
					dataType: 'json',
					data: JSON.stringify({
						description: description,
						timePunchValue: timePunchValue,
						userTimeZone: userTimeZone,
						userLocalTimeValue: userLocalTimeValue,
						timesheetUserId: timesheetUserId,
						organizationId: organizationId,
						organizationEventId: organizationEventId
					})
				}).done(function (response) {
					var result = response && (response.d || response) || {};
					if (result.success) {
						var newTimesheetId = result.timesheetId || null;

						var $sel = $('.user-row.selected');
						if ($sel.length) {
							// Refresh the timesheet table and then handle UI updates for edit modal
							refreshTimesheetTable($sel.data('userid'), $sel.data('organizationeventid'))
								.done(function () {
									swal("Inserted!", "Your time punch has been added.", "success");

									// hide insert modal
									$('#insertModal').modal('hide');

									// If the edit modal is currently visible (open under insert modal),
									// open/populate it for the newly created timesheet so it reflects the new data.
									// Use the same timePunchValue and description we just inserted.
									if (newTimesheetId && $('#editModal').is(':visible')) {
										// editTimePunch expects (timePunchIso, description, timesheetId)
										editTimePunch(timePunchValue, description, newTimesheetId);
									}
								})
								.fail(function () {
									// If refresh failed, still hide insert modal and show message
									$('#insertModal').modal('hide');
									swal("Inserted!", "Time punch added but couldn't refresh list.", "warning");
								});
						} else {
							// no selected row — just hide and notify
							$('#insertModal').modal('hide');
							swal("Inserted!", "Your time punch has been added.", "success");
						}

						$('#newTimePunch').val('');
						$('#newDescription').val('');
						$('#hfInsertDate').val('');
					} else {
						swal("Error!", result.message || "Insert failed.", "error");
					}
				}).fail(function () {
					swal("Error!", "An error occurred while inserting the time punch.", "error");
				});
			}





			//function insertTimePunch() {
			//	var rawValue = $('#newTimePunch').val(); // "HH:mm" (time input) or "yyyy-MM-ddTHH:mm" (datetime-local)
			//	var description = $('#newDescription').val();
			//	var userTimeZone = (Intl && Intl.DateTimeFormat) ? Intl.DateTimeFormat().resolvedOptions().timeZone : '';
			//	var userLocalTimeValue = new Date().toISOString();

			//	// prefer explicit hidden field, fallback to selected row attribute
			//	var timesheetUserId = ($('#hfInsertUserId').val() || $('.user-row.selected').data('userid') || '').toString();
			//	var organizationId = $('#hfPageOrganizationId').val() || '';
			//	var organizationEventId = $('#hfPageOrganizationEventId').val() || '';

			//	if (!rawValue) {
			//		swal("Error!", "Please select a time.", "error");
			//		return;
			//	}
			//	if (!organizationId) {
			//		swal("Error!", "Organization ID is missing for this page.", "error");
			//		return;
			//	}
			//	if (!organizationEventId) {
			//		swal("Error!", "Organization Event ID is missing for this page.", "error");
			//		return;
			//	}
			//	if (!description) {
			//		swal("Error!", "Please enter a description.", "error");
			//		return;
			//	}
			//	if (!timesheetUserId) {
			//		swal("Error!", "No participant selected. Re-open the participant modal and try again.", "error");
			//		return;
			//	}

			//	// Build timePunchValue — always use the page date when input type is "time"
			//	var timePunchValue = rawValue;
			//	if ($('#newTimePunch').attr('type') === 'time') {
			//		var datePart = $('#hdnDeploymentDate').val() || new Date().toISOString().slice(0, 10);
			//		timePunchValue = datePart + 'T' + rawValue.slice(0, 5);
			//	}

			//	$.ajax({
			//		type: 'POST',
			//		url: '/V1/NonProfit/SituationReport.aspx/InsertTimePunch',
			//		contentType: 'application/json; charset=utf-8',
			//		dataType: 'json',
			//		data: JSON.stringify({
			//			description: description,
			//			timePunchValue: timePunchValue,
			//			userTimeZone: userTimeZone,
			//			userLocalTimeValue: userLocalTimeValue,
			//			timesheetUserId: timesheetUserId,
			//			organizationId: organizationId,
			//			organizationEventId: organizationEventId
			//		})
			//	}).done(function (response) {
			//		var result = response && (response.d || response) || {};
			//		if (result.success) {
			//			var $sel = $('.user-row.selected');
			//			if ($sel.length) {
			//				refreshTimesheetTable($sel.data('userid'), $sel.data('organizationeventid'))
			//					.done(function () { swal("Inserted!", "Your time punch has been added.", "success"); })
			//					.fail(function () { swal("Inserted!", "Time punch added but couldn't refresh list.", "warning"); });
			//			} else {
			//				swal("Inserted!", "Your time punch has been added.", "success");
			//			}
			//			$('#newTimePunch').val('');
			//			$('#newDescription').val('');
			//			$('#hfInsertDate').val('');
			//			$('#insertModal').modal('hide');
			//		} else {
			//			swal("Error!", result.message || "Insert failed.", "error");
			//		}
			//	}).fail(function () {
			//		swal("Error!", "An error occurred while inserting the time punch.", "error");
			//	});
			//}

			$(document).on('click', '#btnOpenInsertModal', function (e) {
				e.preventDefault();

				var userId = $('#hfInsertUserId').val() || $('.user-row.selected').data('userid');
				if (!userId) {
					swal("Error!", "No participant selected.", "error");
					return;
				}

				// set hidden user id for inserts and force the insert date to the page date
				$('#hfInsertUserId').val(userId);
				$('#hfInsertDate').val($('#hdnDeploymentDate').val() || '');

				// Prefill time-only (HH:mm) with current local time
				var now = new Date();
				var hh = String(now.getHours()).padStart(2, '0');
				var mm = String(now.getMinutes()).padStart(2, '0');
				$('#newTimePunch').val(hh + ':' + mm);

				$('#newDescription').val('');
				var pageOrg = $('#hfPageOrganizationId').val();
				if (pageOrg) {
					$('#hfOrganizationId').val(pageOrg);
				}

				$('#insertModal').modal('show');
			});

			// Utilities
			function encodeJsString(str) {
				if (!str) return '';
				return String(str).replace(/\\/g, '\\\\').replace(/'/g, '\\\'').replace(/\r?\n/g, '\\n');
			}
			function htmlEncode(value) {
				return $('<div/>').text(value || '').html();
			}
			function formatPhoneNumber(phone) {
				if (!phone) return '';
				phone = String(phone).replace(/\D/g, '');
				if (phone.length === 10) return '<a href="tel:' + phone + '">(' + phone.slice(0, 3) + ') ' + phone.slice(3, 6) + '-' + phone.slice(6) + '</a>';
				return phone;
			}
			function formatEmail(email) {
				if (!email) return '';
				return email.indexOf('@') !== -1 ? '<a href="mailto:' + email + '">' + htmlEncode(email) + '</a>' : htmlEncode(email);
			}

		function formatTime(timeObject, isArrivalTime) {
			// Check if timeObject is null or undefined
			if (!timeObject || timeObject.Hours === undefined || timeObject.Minutes === undefined) {
				return isArrivalTime ? "Arrive anytime" : ""; // Custom text for empty arrival time or empty string for departure time
			}

			var hours = timeObject.Hours;
			var minutes = timeObject.Minutes;
			var ampm = hours >= 12 ? 'PM' : 'AM';

			// Convert hours to 12-hour format
			hours = hours % 12;
			hours = hours ? hours : 12; // The hour '0' should be '12'

			// Ensure minutes are two digits
			minutes = minutes < 10 ? '0' + minutes : minutes;

			// Format the time string as "H:MM AM/PM"
			return hours + ':' + minutes + ' ' + ampm;
		}

		</script>
    <script src="/Homer/vendor/fooTable/dist/footable.all.min.js"></script>
	<script src="/Homer/vendor/sweetalert/lib/sweet-alert.min.js"></script>
</asp:Content>

