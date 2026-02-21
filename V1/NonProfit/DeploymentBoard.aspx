<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true" CodeFile="DeploymentBoard.aspx.cs" Inherits="V1_NonProfit_DeploymentBoard" %>
<%@ Register Src="~/V1/UserControls/TeamLogo.ascx" TagPrefix="uc1" TagName="TeamLogo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	<%@ Register Src="~/V1/UserControls/QrCodeControl.ascx" TagPrefix="uc" TagName="QrCodeControl" %>

	<link rel="stylesheet" href="/Homer/vendor/select2-3.5.2/select2.css" />
    <link rel="stylesheet" href="/Homer/vendor/select2-bootstrap/select2-bootstrap.css" />
    <link rel="stylesheet" href="/Homer/vendor/bootstrap-datepicker-master/dist/css/bootstrap-datepicker3.min.css" />
	<script src="https://cdnjs.cloudflare.com/ajax/libs/masonry/4.2.2/masonry.pkgd.min.js"></script>
	<script src="/Homer/vendor/jquery-ui/jquery-ui.min.js"></script>
	<script src="/Homer/vendor/select2-3.5.2/select2.min.js"></script>
    <link rel="stylesheet" href="/Homer/vendor/fooTable/css/footable.core.min.css" />
    <link href="/Homer/vendor/sweetalert/lib/sweet-alert.css" rel="stylesheet" />
    <script src="/Homer/vendor/sweetalert/lib/sweet-alert.min.js"></script>

	<style>
	.masonry-grid {
		display: flex; /* Fallback for Masonry */
		width: auto;
	}
	.masonry-grid .grid-item {
		border-radius: 6px !important; /* Slightly round the edges */
		background-color:white;
		padding:10px;
		margin-bottom:8px;
		max-width:170px;
		min-width:170px;
		max-height:150px;
		min-height:150px;
		color:darkslategrey;
		position: relative;
	}
    /* Basic hover effect for user-row */
    .grid-item:hover {
        background-color: #f0f8ff; /* Light blue background on hover */
        cursor: pointer; /* Change cursor to pointer */
    }

    /* Optional: Selected row styling */
    .grid-item.selected {
        background-color: #E8D3FE; /* Slightly darker blue when selected */
    }
	.grid-item.timesheet-active{
        background-color: #a7dc8e; /* Slightly darker blue when selected */
	}
	.grid-item .pinned-text {
		position: absolute;
		bottom: 10px; /* Adjust the spacing from the bottom */
		left: 50%; /* Center horizontally */
		transform: translateX(-50%); /* Adjust for centering */
		text-align: center; /* Optional: center-align the text */
		font-size: 10px; /* Adjust font size as needed */
		color: darkslategrey; /* Adjust color as needed */
		white-space: nowrap; /* Prevent text wrapping */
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
	.form-group {
        max-width: 150px;
        width: 100%; /* Ensures it doesn't exceed the max-width */
        margin: 0 auto; /* Centers the form-group if needed */
    }
	#editTimeSheetModal {
		z-index: 1050; /* Bootstrap default for modals */
	}
	.modal-backdrop {
		z-index: 1040; /* Ensure the backdrop is below the modal */
	}
	.fa-calendar:hover{
		cursor:pointer;
	}
	.form-control
	{width:200px;}

	/* Dark overlay for moody feel */
	.bg-darken {
		position: fixed;
		top: 0; left: 0;
		width: 100vw; height: 100vh;
		background: rgba(93, 46, 145, 0.4); /* 50% black for strong darkening */
		z-index: 1;
	}
	#wrapper{
		top:50px !important;
		background: linear-gradient(
		45deg,
		#ff7a00 0%,   /* orange  */
		#ffd166 18%,  /* yellow  */
		#ef4444 100%  /* red     */
		);
		background-attachment: fixed; /* nice feel on scroll */
		color: #ffffff;               /* readable on the gradient */
			
	}
	.profile-photo-container {
		position: relative; /* Establish a positioning context for the rank */
		display: inline-block; /* Ensure the container wraps tightly around the image */
	}

	.profile-photo-container .user-rank {
		position: absolute;
		top: 50%; /* Vertically center the rank */
		left: 100%; /* Position the rank to the right of the photo */
		transform: translate(10%, -50%); /* Adjust to center the rank on the right edge */
		background-color: #ff5722; /* Bright color for visibility */
		color: #fff; /* White text for contrast */
		font-size: 14px; /* Adjust font size */
		font-weight: bold;
		padding: 5px 10px; /* Add padding for better appearance */
		border-radius: 50%; /* Make it circular */
		box-shadow: 0 4px 6px rgba(0, 0, 0, 0.2); /* Add a shadow for emphasis */
		border: 2px solid #fff; /* Optional: Add a white border */
		text-align: center;
		z-index: 1; /* Ensure it appears above the image */
		white-space: nowrap; /* Prevent text wrapping */
	}
	</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<!-- Header -->
	<div class="container-fluid">
		<div style="text-align: center;">
			<h1 class="no-margin"><asp:Image runat="server" ID="imgTeamLogo" class="memberPhoto" style="width: 70px; height: auto;" /> <%=teamName%> Team Board</h1>
			<div class="row container-fluid">
				<div class="col-md-6">
					<asp:Label ID="lblDeploymentCount" runat="server" CssClass="small"></asp:Label>
					<div runat="server" id="divHideDeploymentSelect" visible="false">
						<select class="deployments-select2">
							<option></option>
							<optgroup label="Your Deployments Ordered By Most Recent to Oldest"></optgroup>
						</select>
					</div>
					<h3 class="no-margin"><%=_deploymentName%></h3>
					<h4 class="no-margin"><%=deploymentDate.ToLongDateString() %></h4>
					<label for="datePicker">Select Deployment Date:</label>
					<div class="form-group">
						<div class="input-group">
							<input type="text" id="datePicker" class="form-control" placeholder="Select a date" data-deployment-date="<%= deploymentDate.ToString("yyyy-MM-dd") %>" />
							<span class="input-group-addon" id="calendarIcon"><i class="fa fa-calendar"></i></span>
						</div>
						<button id="btnLoadBrief" class="btn btn-sm btn-primary m-t-sm" type="button">Open Full Brief</button>
					</div>
				</div>
				<div class="col-md-6 white">
					Scan to Track Your Time or <a href="/V1/TrackTime.aspx">Click Here</a>
					<uc:QrCodeControl ID="Qr1" runat="server" />
				</div>
			</div>
		</div>
	</div>
	<hr class="white-line" />
	<div class="container-fluid bodyColor" style="padding-bottom:200px !important;">
		<div id="masonry-grid" class="masonry-grid">
			<asp:Repeater ID="rptParticipants" runat="server" OnItemDataBound="rptParticipants_ItemDataBound">
				<ItemTemplate>
					<div class="grid-item text-left" id="divGridItem" runat="server" data-userid='<%# Eval("UserId") %>' data-organizationeventid='<%# Eval("OrganizationEventId") %>'>
						<div class="profile-photo-container">
							<asp:Image id="imgProfilePhoto" runat="server" CssClass="img-circle img-small" />
							<div class="user-rank" runat="server" id="divRank" visible="false">
								<asp:Literal ID="litRank" runat="server"></asp:Literal>
							</div>
						</div>
						<div class="m-t-sm">
							<strong>
								<uc1:TeamLogo runat="server" ID="ucTeamLogo" UserId='<%# Eval("UserId") %>' />
							</strong>
							<p class="small text-wrap">
								<asp:Literal ID="litPositionName" runat="server"></asp:Literal><br />
								<asp:Literal ID="litParticipantPhone" runat="server"></asp:Literal>
								<br />
								<span runat="server" visible="false" id="spanHTML" class="bg-warning bold-font" style="color:cadetblue; padding:3px;"><asp:Literal ID="litTimeIn" runat="server"></asp:Literal></span>
								<div class="pinned-text">
									<small class="text-muted" style="bottom:0px;">
										<div><asp:Literal ID="litTotalTime" runat="server"></asp:Literal></div>
										<div><asp:Literal ID="litLastActivity" runat="server"></asp:Literal></div>
									</small>
								</div>
							</p>
						</div>
					</div>
				</ItemTemplate>
			</asp:Repeater>
		</div>
	</div>
    <div id="divUserPositionsModal" class="modal fade hmodal-info" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-lg" role="document" style="color:darkslategrey;">
            <div class="modal-content">
                <div class="color-line"></div>
                <div class="modal-header">
					<button type="button" id="btnEditTime" visible="false" runat="server" ClientIDMode="static" class="btn btn-primary pull-right" data-toggle="modal" data-target="#editTimeSheetModal">
						Edit Timesheet
					</button>
					<asp:HyperLink ID="btnOpenTimesheet" runat="server" Target="_blank" CssClass="btn btn-primary pull-right" Text="Edit Timesheet"></asp:HyperLink>
                    <h5 class="modal-title"><span id="participantName"></span></h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                    <div class="panel-body">
                        <div class="row" style="padding:0px !important;">
                            <div class="col-xs-12">
                                <a id="linkViewProfile" href="#" target="_blank">View Profile</a><br />
								<div id="divPersonalInfo" ClientIDMode="static" runat="server" visible="false">
									Email: <span id="participantEmail"></span><br />
									Phone: <span id="participantPhone"></span>
								</div>
                                <br />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-body">
                    <table id="modalTable" class="footable" data-paging="false" data-filtering="true" data-page-size="100">
                        <thead>
                            <tr>
                                <th data-name="PositionName">Position Name</th>
                                <th data-name="DeploymentDate">Deployment Date</th>
                                <th data-name="ArrivalTime">Arrival Time</th>
                                <th data-name="DepartureTime">Leave Time</th>
                                <th data-hide="phone" data-name="IsRemote">Remote</th>
                            </tr>
                        </thead>
                        <tbody>
                            <!-- Data will be populated here by FooTable -->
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
				<div class="modal-footer">
					<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
				</div>
            </div>
        </div>
    </div>
		
	<div class="modal fade hmodal-info" id="editTimeSheetModal" tabindex="-1" role="dialog" aria-labelledby="editModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-md" role="document" style="color:darkslategrey;">
			<input type="hidden" id="hfUserId" />
			<input type="hidden" id="hfTimesheetId" />
			<input type="hidden" id="organizationEventId" />
			<input type="hidden" id="organizationId" />
			
            <div class="modal-content" style="color:darkslategrey;">
                <div class="color-line"></div>
				<!-- Slider Control -->
				<div class="modal-header" style="color:darkslategrey;">
					<h5 class="modal-title" id="editModalLabel">Edit Users Timesheet
						
					</h5>
					<small>Below there are two ways to edit or add time for a user.</small>
					<button type="button" class="close" data-dismiss="modal" aria-label="Close">
						<span aria-hidden="true">&times;</span>
					</button>
				</div>
				<div class="modal-body">
					1) Use this slider to quickly add time to the user. Press the 'Update Slider' button when done.
					<br />
					<label for="slider">Set Total Hours To: <span id="sliderValue">8</span> hours</label>
					<input 
						type="range" 
						id="slider" 
						min="1" 
						max="24" 
						value="8" 
						data-userid=""
						data-timesheetid="" 
						data-isapproved="" 
						data-timein="" 
						data-timeout="" 
						data-organizationeventid="" 
						data-organizationid="" 
					/>
				</div>
				<!-- Update Button -->
				<div class="row">
					<div class="col-xs-12">
						<button style="margin:5px;" type="button" id="btnTimeUpdate" class="btn btn-primary pull-right" onclick="updateTimesheet(true)">
							Update Slider
						</button>
					</div>
				</div>
				<hr class="color-line" />
				<div class="modal-body">
					2) Or you can choose to enter a precise Time In and Time Out using the input fields below.
					<div class="form-group">
						<label for="timeIn">Time In</label>
						<input type="datetime-local" id="timeIn" class="form-control" />
					</div>
					<div class="form-group">
						<label for="timeOut">Time Out</label>
						<input type="datetime-local" id="timeOut" class="form-control" />
					</div>
				</div>
				<div class="modal-footer">
					<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
					<button type="button" class="btn btn-primary" onclick="updateTimesheet(false)">Update Time In and Time Out</button>
				</div>
			</div>
		</div>
	</div>

	<script>
		$(document).ready(function () {

			var splash = document.getElementById("splash-screen");

			// Always hide splash on load
			if (splash) {
				splash.style.display = "none";
				splash.style.opacity = "0";
			}

			// Re-hide splash if page is restored from bfcache (back/forward navigation)
			window.addEventListener("pageshow", function (event) {
				if (splash) {
					splash.style.display = "none";
					splash.style.opacity = "0";
				}
			});



			var grid = document.querySelector('#masonry-grid');
			var masonry = new Masonry(grid, {
				itemSelector: '.grid-item',
				gutter: 10, // Add spacing between items
				percentPosition: true
			});

			var deploymentDate = $('#datePicker').data('deployment-date');





			// Function to format a date and time into "YYYY-MM-DDTHH:mm" (for datetime-local input)
			function formatDateTime(date, hours, minutes) {
				date.setUTCHours(hours, minutes, 0, 0); // Set hours and minutes in UTC
				return date.toISOString().slice(0, 16); // Format as "YYYY-MM-DDTHH:mm"
			}

			// Set default values for timeIn and timeOut
			function setTimeInputs(timeIn, timeOut) {
				var deploymentDateObj = new Date(deploymentDate);

				// If timeIn is provided, use it; otherwise, default to 8:00 AM
				var timeInValue = timeIn ? timeIn : formatDateTime(new Date(deploymentDateObj), 8, 0);

				// If timeOut is provided, use it; otherwise, default to 4:00 PM
				var timeOutValue = timeOut ? timeOut : formatDateTime(new Date(deploymentDateObj), 16, 0);

				// Set the input values
				$('#timeIn').val(timeInValue);
				$('#timeOut').val(timeOutValue);
			}

			// Example: Fetch timeIn and timeOut from data attributes or other sources
			var timeIn = $('#editTimeSheetModal #timeIn').data('timein'); // Replace with actual data source
			var timeOut = $('#editTimeSheetModal #timeOut').data('timeout'); // Replace with actual data source

			// Call the function to set the input values
			setTimeInputs(timeIn, timeOut);

			// Handle the "Edit Time" button click to populate the modal
			$('#btnEditTime').on('click', function () {
				var modal = $('#editTimeSheetModal');
				var timeIn = modal.data('timein'); // Get timeIn from modal data
				var timeOut = modal.data('timeout'); // Get timeOut from modal data

				// Set the input values in the modal
				setTimeInputs(timeIn, timeOut);
			});






			$('#calendarIcon').click(function () {
				$('#datePicker').focus(); // Opens the calendar
			});

			// Initialize the date picker
			$('#datePicker').datepicker({
				format: 'yyyy-mm-dd',
				autoclose: true
			}).datepicker('setDate', $('#datePicker').data('deployment-date'));

			// Automatically submit when a date is selected
			$('#datePicker').on('changeDate', function (e) {

				if (splash) {
					splash.style.display = "flex";
					splash.style.opacity = "1";
				}


				document.getElementById('btnLoadBrief').disabled = true;
				var selectedDate = $('#datePicker').val();
				if (selectedDate) {
					// Redirect to the updated URL with the selected date
				window.location.href = '/DeploymentBoard/<%=urlFriendlyName%>/' + selectedDate;
				}
			});

			// Handle the "Load Brief" button click
			$('#btnLoadBrief').click(function () {
				if (deploymentDate) {
					// Construct the URL with the deployment date
					var url = '/SituationReport/<%=urlFriendlyName%>/' + deploymentDate;

					// Redirect to the constructed URL
					window.location.href = url;
				} else {
					alert('Deployment date is not set.');
				}
			});
		});

		document.addEventListener("DOMContentLoaded", function () {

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

		$(window).on('load', function () {
			$('.footable').footable();
		});

		$('#splash-screen').fadeIn();
		$(document).ready(function () {
			$('#splash-screen').fadeOut();
			// When a row with a person's name is clicked
			$('.grid-item').on('click', function () {

				$('#splash-screen').fadeIn();

				// Wait for the modal to fully load
				$('#divUserPositionsModal').on('shown.bs.modal', function () {
					// Fade out the splash screen once the modal is fully loaded
					$('#splash-screen').fadeOut();
				});

				// Remove 'selected' class from all rows
				$('.grid-item').removeClass('selected');

				// Add 'selected' class to the clicked row
				$(this).addClass('selected');

				var gridItem			= $(this);
				var userId				= gridItem.data('userid'); // Assuming userId is stored in a data attribute
				var email				= gridItem.data('email');
				var phone				= gridItem.data('phone');
				var organizationEventId = gridItem.data('organizationeventid'); // Assuming organizationEventId is stored in a data attribute
				var organizationId		= gridItem.data('organizationid'); // Assuming organizationEventId is stored in a data attribute
				var timesheetId			= gridItem.data('timesheetid');
				var isApproved			= gridItem.data('isapproved');
				var timeIn				= gridItem.data('timein');
				var timeOut				= gridItem.data('timeout');
				var fullName			= gridItem.data('fullname');

				// Store the grid-item's data in the modal
				$('#participantName').text(fullName || "");
				$('#divUserPositionsModal').data('userid', userId || "");

				// Use the ClientID of the btnOpenTimesheet control
				var btnOpenTimesheet = document.getElementById('<%= btnOpenTimesheet.ClientID %>');
				var deploymentDate = $('#datePicker').data('deployment-date');
				var urlTimesheet = '/SituationReport/<%=urlFriendlyName%>/' + deploymentDate;

				// Dynamically set the href for btnOpenTimesheet
				if (btnOpenTimesheet && userId) {
					btnOpenTimesheet.href = urlTimesheet;
				} else if (btnOpenTimesheet) {
					btnOpenTimesheet.href = '#'; // Default or empty link if userId is not available
				}


				if (email) {
					$('#divUserPositionsModal').data('email', email || "");
				}
				if (phone) {
					$('#divUserPositionsModal').data('phone', phone || "");
				}
				if (organizationEventId) {
					$('#divUserPositionsModal').data('organizationeventid', organizationEventId || "");
				}
				if (timesheetId) {
					$('#divUserPositionsModal').data('timesheetid', timesheetId || "");
				}
				$('#divUserPositionsModal').data('isapproved', isApproved || "");
				if (timeIn) {
					$('#divUserPositionsModal').data('timein', timeIn || "");
				}
				if (timeOut) {
					$('#divUserPositionsModal').data('timeout', timeOut || "");
				}
				$('#divUserPositionsModal').data('fullname', fullName || "");

				<% if (teamRoles.IsTeamAdministrator || teamRoles.IsSiteAdministrator || teamRoles.IsTeamOwner) { %>
					$('#participantEmail').text(email || "");
					$('#participantPhone').text(phone || "");
				<% } %>
				
				var linkElement = document.getElementById("linkViewProfile");
				if (linkElement) linkElement.href = "/V1/Member/Default.aspx?userId=" + userId;


				if (organizationEventId) {
					$.ajax({
						type: "POST",
						url: "/V1/NonProfit/DeploymentBoard.aspx/GetUserEventPositions",
						data: JSON.stringify({ userId: userId, organizationEventId: organizationEventId }),
						contentType: "application/json; charset=utf-8",
						dataType: "json",
						success: function (response) {

							var data = (response && response.d) ? response.d : [];

							var $tbody = $('#modalTable tbody');
							$tbody.empty();

							// Local helpers for time formatting
							function toAmPmFromHms(hms) {
								// hms like "HH:mm:ss" from ArrivalTimeText/DepartureTimeText
								if (!hms) return "";
								var parts = hms.split(':');
								if (parts.length < 2) return hms;
								var d = new Date();
								d.setHours(parseInt(parts[0], 10) || 0, parseInt(parts[1], 10) || 0, parseInt(parts[2] || '0', 10) || 0, 0);
								// format as "h:mm tt"
								var hours = d.getHours();
								var minutes = d.getMinutes();
								var ampm = hours >= 12 ? 'PM' : 'AM';
								hours = hours % 12; if (hours === 0) hours = 12;
								var mm = minutes < 10 ? '0' + minutes : '' + minutes;
								return hours + ':' + mm + ' ' + ampm;
							}

							function displayAssignedTime(item, keyText, keyLegacy, isArrival) {
								// Prefer new text field (e.g., ArrivalTimeText), else legacy field (e.g., ArrivalTime) through your existing formatTime
								if (item[keyText]) return toAmPmFromHms(item[keyText]);
								if (item[keyLegacy] != null) return formatTime(item[keyLegacy], !!isArrival); // your existing helper
								return "";
							}

							$.each(data, function (i, item) {
								var arrivalTimeFormatted = displayAssignedTime(item, 'ArrivalTimeText', 'ArrivalTime', true);
								var departureTimeFormatted = displayAssignedTime(item, 'DepartureTimeText', 'DepartureTime', false);
								var remote = (item.IsRemote === true || item.IsRemote === 1) ? "Remote" : "Not Remote";

								// Try to normalize DeploymentDate if it comes as ISO/JSON date; otherwise show raw
								var deploymentDateText = item.DeploymentDate || "";
								try {
									// If it's an ISO string, pretty-print as M/D/YYYY
									var dt = new Date(item.DeploymentDate);
									if (!isNaN(dt.getTime())) {
										deploymentDateText = (dt.getMonth() + 1) + "/" + dt.getDate() + "/" + dt.getFullYear();
									}
								} catch (e) { /* ignore, keep original */ }

								var row =
									'<tr>' +
									'<td>' + (item.PositionName || '') + '</td>' +
									'<td>' + deploymentDateText + '</td>' +
									'<td>' + (arrivalTimeFormatted || '') + '</td>' +
									'<td>' + (departureTimeFormatted || '') + '</td>' +
									'<td>' + remote + '</td>' +
									'</tr>';

								$tbody.append(row);
							});

							// Reinitialize/redraw FooTable if needed
							$('#modalTable').trigger('footable_redraw'); // 'footable_initialized' may be a no-op; redraw is safer

							// Open the modal
							$('#divUserPositionsModal').modal('show');
						},
						error: function (xhr, status, error) {
							console.error("Error loading positions:", status, error);
						}
					});
				}
				else {
					// Open the modal
					$('#divUserPositionsModal').modal('show');
				}
			});
		});

		$('#btnEditTime').on('click', function (event) {
			event.stopPropagation(); // Prevent event propagation

			var modal = $('#divUserPositionsModal');
			var userId = modal.data('userid');
			var organizationEventId = modal.data('organizationeventid');
			var organizationId = modal.data('organizationid');
			var timesheetId = modal.data('timesheetid');
			var isApproved = modal.data('isapproved');
			var timeIn = modal.data('timein');
			var timeOut = modal.data('timeout');

			// Populate the editTimeSheetModal fields
			$('#editTimeSheetModal #hfUserId').val(userId);
			$('#editTimeSheetModal #hfTimesheetId').val(timesheetId);
			$('#editTimeSheetModal #timeIn').val(timeIn);
			$('#editTimeSheetModal #timeOut').val(timeOut);
			$('#editTimeSheetModal #organizationEventId').val(organizationEventId);
			$('#editTimeSheetModal #organizationId').val(organizationId);

			// Populate the slider's data attributes
			var slider = $('#editTimeSheetModal #slider');
			slider.attr('data-userid', userId);
			slider.attr('data-timesheetid', timesheetId);
			slider.attr('data-organizationEventId', organizationEventId);
			slider.attr('data-organizationId', organizationId);
			slider.attr('data-isapproved', isApproved);
			slider.attr('data-timein', timeIn);
			slider.attr('data-timeout', timeOut);

			// Disable fields if the timesheet is approved
			if (isApproved) {
				$('#editTimeSheetModal #timeIn').prop('disabled', true);
				$('#editTimeSheetModal #timeOut').prop('disabled', true);
			} else {
				$('#editTimeSheetModal #timeIn').prop('disabled', false);
				$('#editTimeSheetModal #timeOut').prop('disabled', false);
			}    // Ensure the modal is properly initialized and opened

			$('#editTimeSheetModal').modal({
				backdrop: 'static', // Prevent closing when clicking outside
				keyboard: false     // Prevent closing with the ESC key
			}).modal('show');
		});

		function updateTimesheet(isSliderUpdate) {
			// Common variables
			var timesheetId, userId, organizationId, organizationEventId, deploymentDate, timeIn, timeOut, hours;

			if (isSliderUpdate) {
				// Slider-specific variables
				const slider				= document.getElementById("slider");
				timesheetId					= slider.getAttribute("data-timesheetid");
				userId						= slider.getAttribute("data-userid");
				organizationId				= '<%=organizationId%>';
				organizationEventId			= '<%=organizationEventId%>';
				deploymentDate				= '<%=deploymentDate%>';
				timeIn						= slider.getAttribute("data-timein");
				timeOut						= ''; // Not used for slider updates
				hours						= parseInt(slider.value);
			} else {
				// Time-in/Time-out specific variables
				timesheetId					= $('#hfTimesheetId').val();
				userId						= $('#hfUserId').val();
				organizationId				= '<%=organizationId%>';
				organizationEventId			= '<%=organizationEventId%>';
				deploymentDate				= '<%=deploymentDate%>';
				timeIn						= $('#timeIn').val();
				timeOut						= $('#timeOut').val();
				hours						= 0; // Not used for time-in/time-out updates
			}

			// AJAX request
			$.ajax({
				type: "POST",
				url: "/V1/NonProfit/DeploymentBoard.aspx/UpdateTimesheetOrSlider",
				contentType: "application/json; charset=utf-8",
				data: JSON.stringify({
					timesheetId: timesheetId,
					userId: userId,
					organizationId: organizationId,
					organizationEventId: organizationEventId,
					timeIn: timeIn,
					timeOut: timeOut,
					hours: hours,
					deploymentDate: deploymentDate
				}),
				dataType: "json",
				success: function (response) {
					if (response.d.success) {
						swal({
							title: "Success!",
							text: "The user's time has been updated.",
							type: "success",
							showCancelButton: false,
							confirmButtonText: "OK",
							closeOnConfirm: true
						}, function () {
							// Close the modals
							$('#editTimeSheetModal').modal('hide');
							$('#divUserPositionsModal').modal('hide');
							// Reload the page
							location.reload();
						});
					} else {
						alert("Failed to update time: " + response.d.message);
					}
				},
				error: function () {
					alert("An error occurred while updating the time.");
				}
			});
		}

<%--		function saveTime() {
			var userId		= $('#hfUserId').val();
			var timesheetId = $('#hfTimesheetId').val();
			var timeIn		= $('#timeIn').val();
			var timeOut		= $('#timeOut').val();
			var hours		= '';

			$.ajax({
				type: 'POST',
				url: '/V1/NonProfit/DeploymentBoard.aspx/UpdateTimesheetOrSlider',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify({ timesheetId: timesheetId, userId: userId, organizationId: '<%=organizationId%>', organizationEventId: '<%=organizationEventId%>', timeIn: timeIn, timeOut: timeOut, hours: hours, deploymentDate: '<%=deploymentDate%>' }),
				dataType: 'json',
				success: function (response) {
					if (response.d.success) {
						swal({
							title: "Success!",
							text: "The user's time has been updated.",
							type: "success",
							showCancelButton: false,
							confirmButtonText: "OK",
							closeOnConfirm: true
						}, function () {
							// Close the modals
							$('#editTimeSheetModal').modal('hide');
							$('#divUserPositionsModal').modal('hide');
							// Reload the page
							location.reload();
						});
					} else {
						alert('Failed to update time.');
					}
				},
				error: function () {
					alert('An error occurred while updating the time.');
				}
			});
		}
		// AJAX call to update TimeOut
		function updateSliderTimeOut() {

			event.preventDefault();

			const slider			= document.getElementById("slider");
			var timesheetId			= slider.getAttribute("data-timesheetid");
			var userId				= slider.getAttribute("data-userid");
			var organizationId		= '<%=organizationId%>';
			var organizationEventId = '<%=organizationEventId%>';
			var deploymentDate		= '<%=deploymentDate%>';
			var timeIn				= slider.getAttribute("data-timein");
			var timeOut				= '';
			const hours				= parseInt(slider.value);

			$.ajax({
				type: "POST",
				url: "/V1/NonProfit/DeploymentBoard.aspx/UpdateTimesheetOrSlider",
				contentType: "application/json; charset=utf-8",
				data: JSON.stringify({ timesheetId: timesheetId, userId: userId, organizationId: organizationId, organizationEventId: organizationEventId, timeIn: timeIn, timeOut: timeOut, hours: hours, deploymentDate: deploymentDate }),
				dataType: "json",
				success: function (response) {
					if (response.d.success) {
						swal({
							title: "Success!",
							text: "The user's time has been updated.",
							type: "success",
							showCancelButton: false,
							confirmButtonText: "OK",
							closeOnConfirm: true
						}, function () {
							// Close the modals
							$('#editTimeSheetModal').modal('hide');
							$('#divUserPositionsModal').modal('hide');
							// Reload the page
							location.reload();
						});
					} else {
						alert("Failed to update TimeOut: " + response.d.message);
					}
				},
				error: function () {
					alert("An error occurred while updating TimeOut.");
				}
			});
		}--%>

		// Update slider value display and deactivate btnEditTime
		document.addEventListener("input", function (event) {
			if (event.target.type === "range") {
				const sliderId = event.target.id; // Get the slider's ID
				const sliderValueId = "sliderValue" + sliderId.replace("slider", ""); // Match the corresponding span ID
				const sliderValueElement = document.getElementById(sliderValueId);
				if (sliderValueElement) {
					sliderValueElement.innerText = event.target.value; // Update the displayed value
				}
			}
		});

		function formatPhoneNumber(phoneNumber) {
			// Remove all non-numeric characters from the input
			phoneNumber = phoneNumber.replace(/\D/g, '');

			// Check if the phone number has 10 digits
			if (phoneNumber.length === 10) {
				// Format the phone number as (###) ###-####
				var formattedPhoneNumber = phoneNumber.replace(/(\d{3})(\d{3})(\d{4})/, "($1) $2-$3");

				// Create a clickable link using the tel: protocol
				return `<a href="tel:${phoneNumber}">${formattedPhoneNumber}</a>`;
			} else {
				// Return the original input if it's not a 10-digit number, or you can handle other formats
				return phoneNumber;
			}
		}
		function formatEmail(email) {
			// Simple validation to check if the input looks like an email address
			if (email && email.includes('@')) {
				// Create a clickable link using the mailto: protocol
				return `<a href="mailto:${email}">${email}</a>`;
			} else {
				// Return the original input if it's not a valid email address
				return email;
			}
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
	<script src="/Homer/vendor/bootstrap-datepicker-master/dist/js/bootstrap-datepicker.min.js"></script>
</asp:Content>

