<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TrackTime.aspx.cs" Inherits="V1_TrackTime" %>

<%@ Register Src="~/V1/UserControls/SpinningLogo.ascx" TagPrefix="uc1" TagName="SpinningLogo" %>

<!DOCTYPE html>
<html lang="en">
<head>
	<meta charset="UTF-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1.0">
	<title>Your Time Is Worth $30/Hour to Your Community – Sign In to Earn Impact</title>
	<meta name="description" content="Track your time and turn every hour into $30 of civic value. Log in, rise through the ranks, and help your community get stronger.">


	<link rel="stylesheet" href="/Homer/vendor/bootstrap/dist/css/bootstrap.css" />
	<link rel="stylesheet" href="/Homer/vendor/bootstrap-toggle-master/css/bootstrap2-toggle.css" />
	<link rel="stylesheet" href="/Homer/vendor/fontawesome/css/font-awesome.css" />
	<link rel="stylesheet" href="/Homer/styles/style.css">
	<link rel="stylesheet" href="https://unicons.iconscout.com/release/v4.2.0/css/line.css">

	<!-- Vendor scripts -->
	<script src="https://code.jquery.com/jquery-3.3.1.js" integrity="sha256-2Kok7MbOyxpgUVvAk/HJ2jigOSYS2auK4Pfzbm7uH60=" crossorigin="anonymous"></script>

	<style>
		html, body {
			height: 100%;
			margin: 0;
			font-family: "Segoe UI", Arial, sans-serif;
		}

		body {
			background-color: #000; /* fallback if no bg image/video */
			background-size: cover;
			background-position: center center;
			background-repeat: no-repeat;
			background-attachment: fixed;
			justify-content: center;
			align-items: flex-start;
			display: flex;
			padding-top: 40px;
		}
		#divOrganizationLabel {
			display: none;
		}
		.bg-video, .bg-image {
			position: fixed;
			top: 0;
			left: 0;
			width: 100vw;
			height: 100vh;
			z-index: 0;
		}

		.bg-video {
			object-fit: cover;
		}

		.bg-image {
			background-size: cover;
			background-position: center center;
		}


		h1 {
			margin-top: 0;
			font-size: 1.6em;
			text-align: center;
			color: #2c3e50;
		}

		p.subtitle {
			text-align: center;
			color: #555;
			margin-bottom: 24px;
		}

		.radio-group label {
			font-weight: normal;
			margin-right: 12px;
			font-size: 0.9em;
		}

		input[type="text"], select {
			width: 100%;
			padding: 8px;
			font-size: 1em;
			margin-bottom: 16px;
			border: 1px solid #ccc;
			border-radius: 4px;
			box-sizing: border-box;
		}

		button {
			width: 100%;
			padding: 12px;
			background-color: #62cc30;
			color: #fff;
			font-size: 1em;
			border: none;
			border-radius: 4px;
			cursor: pointer;
		}

		button:hover {
			background-color: #1a242f !important;
			color: #fff !important;
		}

		.impact-box {
			background: #f0f9ff;
			border: 1px solid #b6e0fe;
			color: #055160;
			padding: 16px;
			margin: 24px 0;
			border-radius: 4px;
			font-size: 0.95em;
		}

		.leaderboard {
			margin-top: 24px;
			font-size: 0.95em;
		}

			.leaderboard h2 {
				margin-bottom: 8px;
				font-size: 1.1em;
				color: #2c3e50;
			}

			.leaderboard ol {
				padding-left: 20px;
				margin: 0;
			}

			.leaderboard li {
				margin-bottom: 4px;
			}




		.user-avatar {
			width: 80px;
			height: 80px;
			border-radius: 50%;
			object-fit: cover;
			margin-right: 30px;
			border: 2px solid rgba(255,255,255,0.6);
			box-shadow: 0 1px 4px rgba(0,0,0,0.4);
		}

		.user-welcome {
			text-align:left;
			margin-right: 6px;
		}

		a {
			color: rgba(44, 62, 80, 0.85);
		}

		#splash-screen {
			position: fixed;
			inset: 0;
			background-color: rgba(67, 40, 116, 0.9); /* Stability purple at 50% opacity */
			display: flex;
			flex-direction: column;
			justify-content: center;
			align-items: center;
			z-index: 9999;
			color: white;
			text-align: center;
			font-family: "Segoe UI", sans-serif;
			transition: opacity 0.8s ease;
		}

			#splash-screen img {
				width: 100px;
				height: 100px;
				margin-bottom: 20px;
				animation: spin 2s linear infinite;
			}

			#splash-screen h1 {
				margin: 0;
				font-size: 1.8em;
				font-weight: bold;
			}

			#splash-screen p {
				font-size: 1em;
				margin-top: 5px;
				opacity: 0.9;
			}

		.user-profile .signout-link {
			color: #fff;
			text-decoration: none;
			margin-left: 4px;
			transition: color .2s ease;
		}

		.user-profile .signout-link:hover {
			text-decoration: underline;
		}

		.user-profile {
			position: static; /* not fixed */
			align-items: center; /* Vertically center the content */
			justify-content: center; /* Horizontally center the content */
			margin-bottom: 12px;
			display: flex;
			align-items: center;
			font-size: 14px;
			font-weight: 500;
			color: rgba(44, 62, 80, 0.85);
		}

		@media (max-width:768px) {
			.user-profile {
				float: none;
				justify-content: center;
			}
		}
		.timeRecordingContainer {
			display: none; /* Hidden by default */
			padding:10px 15px 20px 15px;
			margin:16px 0px;
			border: 3px double #ccc;
			border-radius: 4px;
			background-color: #fff;
			font-size: 1em;
			color: #333;
		}

		timeRecordingContainer strong {
			display: block;
			margin-bottom: 8px;
			font-weight: bold;
			color: #62cc30;
		}

		.timeContainer, .timeContainerOut {
			margin: 15px 5px;
			padding: 20px; /* Add internal spacing */
			border: 6px solid #ddd; /* Light gray border */
			border-radius: 8px; /* Rounded corners */
			background-color: #f9f9f9; /* Subtle background color */
			box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1); /* Subtle shadow for depth */
			transition: transform 0.2s ease, box-shadow 0.2s ease; /* Smooth hover effect */
			z-index:10;
			margin-bottom:40px;
			width:96%;
		}
		@media (max-width:768px) {
			.timeContainer {
				width: 100%
			}
		}

		.timeContainer:hover {
			transform: translateY(-2px); /* Slight lift on hover */
			box-shadow: 0 4px 8px rgba(0, 0, 0, 0.15); /* Enhanced shadow on hover */
		}

		.timeContainerOut{
			width:100% !important;
		}

		.container-fluid {
			margin: 15px 5px 250px; /* top left/right bottom */
			padding: 0 15px; /* Adds left and right padding */
			background: #fff;
			box-shadow: 
				0 0 6px rgba(93, 46, 145, 0.8), 
				0 0 12px rgba(93, 46, 145, 0.6),
				0 0 24px rgba(93, 46, 145, 0.4);
			padding: 24px 32px;
			border: 5px solid #5d2e91;
			border-radius: 6px;
			max-width: 900px; /* Limits the width to a common size */
		}
		form label {
			display: block;
			margin: 12px 0 4px;
			font-size: 1.2em; /* Increased font size for better readability */
			color: #444;
			line-height: 1.5; /* Added line height for better spacing */
		}
		#deploymentPositionsList li {
			cursor: pointer; /* Change cursor to pointer/hand */
			padding: 8px 12px; /* Add padding for better spacing */
			transition: background-color 0.2s ease; /* Smooth hover effect */
		}

		#deploymentPositionsList li:hover {
			background-color: #f0f9ff; /* Highlight row on hover */
			color: #62cc30; /* Optional: Change text color on hover */
		}
		.position
		{margin-top:15px;}
		#divOrganizationDropdown {
			position: relative; /* Establish a stacking context for the dropdown */
		}

		#organizationList {
			position: absolute; /* Ensure it is positioned relative to the parent */
			z-index: 1050; /* Higher than most elements to appear on top */
			background-color: #fff; /* Ensure the dropdown has a background */
			box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1); /* Add a subtle shadow for visibility */
			border: 1px solid #ccc; /* Add a border to distinguish it */
			width: 100%; /* Ensure it spans the width of the parent */
		}
		#organizationList.dropdown
		{z-index:100000 !important;}
		.button-center {
			display: flex;
			justify-content: center; /* Centers horizontally */
			align-items: center;    /* Centers vertically */
		}
		.btn-control-panel
		{
			background: #5d2e91;
			color:white;
			margin-top:5px
		}
		.track-time-profile {
			color: #5d2e91; /* Dark purple text */
			text-decoration: none; /* Remove underline */
			transition: color 0.3s ease; /* Smooth transition for hover effect */
		}

		.track-time-profile:hover {
			color: #a084ca; /* Light purple text on hover */
			text-decoration: underline; /* Optional: Add underline on hover */
		}
		/* center the toggle container and stop the button stretching full width */
		.button-center {
			width: 50% !important;
			margin: 0 auto;               /* center the block itself */
			display: flex;
			justify-content: center;      /* center the button inside */
		}

		.button-center .btn {
			width: auto !important;       /* override global full-width button rule */
			min-width: 220px;             /* sensible minimum so it doesn't shrink too small */
		}
	</style>
	<script>

		$(document).ready(function () {

			$("body").tooltip({ selector: '[data-toggle=tooltip]' });

			// Handle organization dropdown selection
			$("#organizationList.dropdown-menu li").click(function () {
				// Set values for organization
				const organizationId = $(this).attr('id');
				$("#<%=hidOrganizationId.ClientID%>").val(organizationId); // Populate hidden field
				$("#<%=lblOrganization.ClientID%>").html($(this).html());

				// Show organization label and enable organization button
				$("#divOrganizationLabel").css("display", "block");
				$("#btnLogNonDeployedTime").prop("disabled", false);

				// Clear deployment values, hide its label, and disable deployment button
				$("#<%=hidDeploymentId.ClientID%>").val('');
				$("#<%=lblDeployment.ClientID%>").html('');
				$("#deploymentPositionsList").empty();
				$("#divDeploymentLabel").css("display", "none");
				$("#btnLogDeployedTime").prop("disabled", true);

				// Hide positions dropdown
				$("#divDeploymentPositionsDropdown").css("display", "none");
			});

			// Handle deployment dropdown selection
			$("#deploymentList.dropdown-menu li").click(function () {
				// Set values for deployment
				var deploymentId = $(this).attr('id');
				var organizationId = $(this).data('organization-id'); // Read the organization-id

				$("#<%=hidDeploymentId.ClientID%>").val(deploymentId);
				$("#<%=hidOrganizationId.ClientID%>").val(organizationId); // Populate hidden field

				$("#<%=lblDeployment.ClientID%>").html($(this).html());

				// Show deployment label and enable deployment button
				$("#divDeploymentLabel").css("display", "block");
				$("#btnLogDeployedTime").prop("disabled", false);

				// Show positions dropdown
				$("#divDeploymentPositionsDropdown").css("display", "block");

				// Clear organization values, hide its label, and disable organization button
				$("#<%=lblOrganization.ClientID%>").html('');
				$("#divOrganizationLabel").css("display", "none");
				$("#btnLogNonDeployedTime").prop("disabled", true);
			});

			// Initially disable both buttons
			$("#btnLogDeployedTime").prop("disabled", true);
			$("#btnLogNonDeployedTime").prop("disabled", true);
			$("#divDeploymentPositionsDropdown").css("display", "none");

			// Handle deployment dropdown selection
			$("#deploymentList.dropdown-menu li").click(function () {
				const deploymentId = $(this).attr('id');

				// Fetch positions for the selected deployment
				$.ajax({
					type: "POST",
					url: "TrackTime.aspx/GetPositions",
					data: JSON.stringify({ deploymentId: deploymentId }),
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function (response) {
						const positions = response.d;
						const positionsList = $("#deploymentPositionsList");
						positionsList.empty();

						if (positions.length > 0) {
							// Populate positions dropdown with briefcase icon
							positions.forEach(function (position) {
								positionsList.append(`
									<li id="${position.Id}">
										<i class="fa fa-briefcase text-success"></i> ${position.Text}
									</li>
								`);
												});

												// Add "Other (Not Listed)" option
												positionsList.append(`
								<li id="other">
									<i class="fa fa-briefcase text-warning"></i> Other (Not Listed)
								</li>
							`);

							// Show positions dropdown if positions exist
							$("#divDeploymentPositionsDropdown").css("display", "block");
						} else {
							// Hide positions dropdown if no positions exist
							$("#divDeploymentPositionsDropdown").css("display", "none");
						}
					},
					error: function (xhr, status, error) {
						console.error("Error fetching positions:", error);
					}
				});
			});


			$(document).on("click", "#deploymentPositionsList li", function () {
				const positionName = $(this).text().trim();
				const deploymentName = $("#<%=lblDeployment.ClientID%>").html().split("<br>")[0].trim(); // Keep only the deployment name

				// Update the deployment label with the deployment name and position name
				$("#<%=lblDeployment.ClientID%>").html(`
					${deploymentName} <br />
					<i class="fa fa-briefcase text-success"></i> ${positionName}
				`);

				// Store the selected position ID in the hidden field
				$("#<%=hidDeploymentPositionId.ClientID%>").val($(this).attr("id"));
			});
		});
		


		// Capture the user's timezone and store it in a hidden field
		document.addEventListener("DOMContentLoaded", function () {


			setLocalTime();

			const userTimeZone = Intl.DateTimeFormat().resolvedOptions().timeZone;
			document.getElementById("<%= hidUserTimeZone.ClientID %>").value = userTimeZone;
		});

		function setLocalTime() {
			var now = new Date();
			var localTime = now.getFullYear() + '-' +
				String(now.getMonth() + 1).padStart(2, '0') + '-' +
				String(now.getDate()).padStart(2, '0') + 'T' +
				String(now.getHours()).padStart(2, '0') + ':' +
				String(now.getMinutes()).padStart(2, '0') + ':' +
				String(now.getSeconds()).padStart(2, '0'); 
			document.getElementById('<%= hidLocalTime.ClientID %>').value = localTime;
		}
	</script>
<script>
	// Toggle deploy / daily panels
	(function () {
		// run when DOM ready
		$(function () {
			var $org = $('#divOrganization');
			var $dep = $('#divDeployment');
			var $btn = $('#btnToggleTracking');

			// Default: show deployed panel, hide organization (daily)
			$org.hide();
			$dep.show();

			// initial button html with icon: clicking first time should load Daily Time Tracking
			$btn.html('<i class="fa fa-exchange" style="color: #ddd; font-size: 1.2em; margin-right:8px;"></i> Switch To Daily Time Tracking');

			function animateIn($element) {
				var $panel = $element.closest('.element');
				$panel.addClass('animated zoomIn').one('animationend webkitAnimationEnd oAnimationEnd MSAnimationEnd', function () {
					$panel.removeClass('animated zoomIn');
				});
			}

			$btn.on('click', function () {
				if ($dep.is(':visible')) {
					// show organization (daily)
					$dep.hide();
					$org.show();
					animateIn($org);
					$btn.html('<i class="fa fa-exchange" style="color: #ddd; font-size: 1.2em; margin-right:8px;"></i> Switch To Deployed Time Tracking');
				} else {
					// show deployed
					$org.hide();
					$dep.show();
					animateIn($dep);
					$btn.html('<i class="fa fa-exchange" style="color: #ddd; font-size: 1.2em; margin-right:8px;"></i> Switch To Daily Time Tracking');
				}
			});
		});
	})();
</script>
	<asp:PlaceHolder ID="BgMedia" runat="server" />
</head>
<body>
	<div class="container-fluid">
		<h1><i class="uil uil-clock"></i> Track Your Time</h1>
		<p class="subtitle">Every hour you track is worth <strong>$30</strong> to your community. Sign in and start converting time into trust.</p>

		<form runat="server">
			<p class="subtitle">
				<asp:Label ID="lblTotalTimeTracked" runat="server"></asp:Label>
				<asp:Label ID="lblTimePunches" runat="server"></asp:Label>
			</p>
			<asp:HiddenField ID="hidUserTimeZone" runat="server" />
			<asp:HiddenField ID="hidLocalTime" runat="server" />
			<asp:HiddenField ID="hidOrganizationId" runat="server" />
			<!-- User profile bar (only when logged in) -->

			<asp:LoginView runat="server" ID="loginView">
				<LoggedInTemplate>
					<div class="user-profile">
						<asp:Image ID="UserAvatar" runat="server" CssClass="user-avatar" />
						<span class="user-welcome">
							<asp:HyperLink ID="hypUsername" runat="server" NavigateUrl="/V1/Member/Default.aspx" Font-Underline="true" CssClass="track-time-profile"></asp:HyperLink><br />
							<asp:HyperLink ID="hypTimesheet" runat="server" Text="View/Edit Timesheet" Visible="false" NavigateUrl="/V1/Profile/Time.aspx" Font-Underline="true" CssClass="track-time-profile"></asp:HyperLink><br />
							<a href="/V1/LandingPage.aspx" class="btn btn-outline btn-primary2">Back to Control Panel 👉</a>
						</span>
						<br />
					</div>
				</LoggedInTemplate>
				<AnonymousTemplate>
					<div class="user-profile">
						<a href="/SignIn?returnurl=/V1/TrackTime.aspx" class="btn btn-primary signout-link">Sign In To Track Time</a>
					</div>
				</AnonymousTemplate>
			</asp:LoginView>
			<div id="divTimeInInfo" class="timeContainerOut" runat="server" visible="false">
				<h3>Current Time Tracking</h3>
				<p>
					<strong>Time In:</strong> <asp:Label ID="lblTimeIn" runat="server" Text=""></asp:Label><br />
					<strong>Elapsed Time:</strong> <asp:Label ID="lblElapsedTime" runat="server" Text=""></asp:Label><br />
					<strong>Organization:</strong> <asp:Label ID="lblOrganizationName" runat="server" Text=""></asp:Label><br />
					<asp:PlaceHolder ID="phDeploymentInfo" runat="server">
						<strong>Deployment:</strong> <asp:Label ID="lblDeploymentName" runat="server" Text=""></asp:Label><br />
					</asp:PlaceHolder>
					<asp:PlaceHolder ID="phPositionInfo" runat="server">
						<strong>Position:</strong> <asp:Label ID="lblPositionName" runat="server" Text=""></asp:Label>
					</asp:PlaceHolder>
				</p>
			</div>
			<div id="divEndTimeTracking" class="timeContainerOut" runat="server" visible="false">
				<h3>End Time Tracking</h3>
				<p>Please enter a description of the work completed:</p>
				<textarea id="txtWorkDescription" class="form-control" runat="server" rows="5" cols="50" required></textarea>
				<br />
				<asp:Button ID="btnEndTimeTracking" runat="server" Text="End Time Tracking" OnClientClick="setLocalTime();" OnClick="btnEndTimeTracking_Click" CssClass="btn btn-primary" />
			</div>
			<div class="color-line m-b-md"></div>

			<div class="row" id="divTimeTracking" runat="server" visible="false">
				<!-- Organization (Daily) panel wrapped for animation -->
				<div class="animate-panel" data-effect="zoomIn" data-child="element">
					<div class="element col-md-12">
						<div id="divOrganization" class="timeContainer">
							<p class="bold-font font-size-large"><i class="uil uil-clock" style="color: #5d2e91; font-size: 1.5em;"></i> Daily Time Tracking</p>
							Record your service hours, even if you’re not part of a specific deployment.
							<br /><br />
							<div id="divOrganizationDropdown" class="dropdown m-b-md">
								<button id="btn-OrganizationDropdownB" class="btn dropdown-toggle dropdown-chooseOrganization" type="button" data-toggle="dropdown">
									<i class="fa fa-caret-down"></i> Choose An Organization <i class="fa fa-users"></i>
								</button>
								<ul id="organizationList" class="dropdown-menu">
									<asp:Literal ID="litOrganizations" runat="server"></asp:Literal>
								</ul>
							</div>
							<div id="divOrganizationLabel" class="timeRecordingContainer">
								<strong>You selected:</strong><br />
								<asp:Label ID="lblOrganization" runat="server"></asp:Label>
							</div>
							<div class="button-center">
								<asp:Button ID="btnLogNonDeployedTime" runat="server" Text="Log Non-Deployed Time" OnClientClick="setLocalTime();" OnClick="btnLogNonDeployedTime_Click" CssClass="btn btn-success" />
							</div>
						</div>
					</div>
				</div>

				<!-- Deployment (Deployed) panel wrapped for animation -->
				<div class="animate-panel" data-effect="zoomIn" data-child="element">
					<div class="element col-md-12">
						<div id="divDeployment" class="timeContainer" runat="server" visible="false">
							<p class="bold-font"><i class="uil uil-watch-alt" style="color: #5d2e91; font-size: 1.5em;"></i> Deployed Time Tracking</p>
							Join a specific mission and track your time for reporting, coordination, and impact.
							<br /><br />
							<asp:Literal ID="litTimeMessage" runat="server" Visible="false" Text="Join A Team or Create A Deployment To Track Time"></asp:Literal>

							<div id="divDeploymentDropdown" class="dropdown m-b-md">
								<button id="btn-DeploymentDropdown" class="btn dropdown-toggle dropdown-chooseDeployment" type="button" data-toggle="dropdown">
									<i class="fa fa-caret-down"></i> Choose A Deployment <i class="fa fa-street-view"></i>
								</button>
								<ul id="deploymentList" class="dropdown-menu">
									<asp:Literal ID="litDeployments" runat="server"></asp:Literal>
								</ul>
							</div>

							<div id="divDeploymentPositionsDropdown" class="dropdown m-b-md position" style="display: none;">
								<button id="btn-DeploymentPositionsDropdown" class="btn dropdown-toggle dropdown-choosePosition" type="button" data-toggle="dropdown">
									<i class="fa fa-caret-down"></i> Choose A Position <i class="fa fa-briefcase"></i>
								</button>
								<ul id="deploymentPositionsList" class="dropdown-menu">
									<!-- Positions will be dynamically populated here -->
								</ul>
							</div>

							<div id="divDeploymentLabel" class="timeRecordingContainer">
								<strong>You selected:</strong><br />
								<asp:Label ID="lblDeployment" runat="server"></asp:Label>
							</div>

							<asp:HiddenField ID="hidDeploymentId" runat="server" />
							<asp:HiddenField ID="hidDeploymentPositionId" runat="server" />
							<div class="button-center">
								<asp:Button ID="btnLogDeployedTime" runat="server" Text="Log Deployed Time" OnClientClick="setLocalTime();" OnClick="btnLogDeployedTime_Click" CssClass="btn btn-success" />
							</div>
						</div>
					</div>
				</div>
			</div>
			<br />
			<div class="button-center" runat="server" id="btnSwitch" style="margin-bottom:10px; margin-top:20px;">
				<button type="button" id="btnToggleTracking" class="btn btn-default">Switch To Daily Time Tracking</button>
			</div>

			<script>
				(function () {

					var now = new Date();
					var localTime = now.getFullYear() + '-' +
						String(now.getMonth() + 1).padStart(2, '0') + '-' +
						String(now.getDate()).padStart(2, '0') + 'T' +
						String(now.getHours()).padStart(2, '0') + ':' +
						String(now.getMinutes()).padStart(2, '0') + ':' +
						String(now.getSeconds()).padStart(2, '0'); 

					var url = new URL(window.location.href);
					var qp = url.searchParams;

					// If localTime already on URL, do nothing (prevents reload loop)
					if (qp.has("localTime")) return;

					// Otherwise, add it once and reload without adding a history entry
					qp.set("localTime", localTime);

					// Optional extras if you want them:
					// qp.set("tz", Intl.DateTimeFormat().resolvedOptions().timeZone || "");
					// qp.set("offsetMinutes", String(now.getTimezoneOffset())); // minutes behind UTC

					window.location.replace(url.toString());
				})();
			</script>




		</form>

		<div class="impact-box">
			<strong>Did you know?</strong> Every hour not logged is <strong>$30 lost</strong> in community value.If it’s not tracked — it didn’t happen.
		</div>

		<div class="leaderboard">
			<h2>Top Impact Earners This Week</h2>
			<ol>
				<li>Alex M. – 27.5 hrs</li>
				<li>Jordan P. – 22 hrs</li>
				<li>Samira K. – 20 hrs</li>
			</ol>
			<p><a href="/my-rank">See your rank</a> and start climbing ⬆️</p>
		</div>
	</div>
	<script src="/Homer/vendor/bootstrap/dist/js/bootstrap.min.js"></script>
	<script src="/Homer/vendor/bootstrap-toggle-master/js/bootstrap-toggle.js"></script>
</body>
</html>
