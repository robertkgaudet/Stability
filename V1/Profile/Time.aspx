<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true" CodeFile="Time.aspx.cs" Inherits="V1_Profile_Time" %>
<%@ Register Src="~/V1/UserControls/MemberNavigation.ascx" TagPrefix="uc1" TagName="MemberNavigation" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	 <link rel="stylesheet" href="/Homer/vendor/sweetalert/lib/sweet-alert.css" />
	<style>
		.margin-top-20
		{
			margin:20px;
		}

		.table, .table-bordered
		{
			margin:0px;
		}

		.no-padding {
		  padding:0px;
		  margin:0px;
		}
		ul {
				padding:0px;
				margin:0px;
				list-style-type: none;
				display:block;
			}
		.row{padding:3px;}
		.container-fluid{margin:0px;}
		textarea.form-control {
			  height: auto !important;         /* override any fixed height */
			  min-height: calc(1.42857143em * 5 + 12px + 2px); /* 5 lines + padding + borders (BS3) */
			  /* fallback if calc not desired: */
			  /* min-height: 120px; */
			}

		.m-b-md
		{
			margin-bottom:3px;
		}
		.trackTime
		{
			background: #3b82f6;
		}
		/* --- Desktop / default styling (kept) --- */
		.btn-stability {
			background: #5d2e91;
			border: 3px solid #fff;
			color: #fff;
			border-radius: 16px;
			padding: 28px 22px;
			font-size: 22px;              /* bigger font */
			font-weight: 800;             /* very bold text */
			letter-spacing: 0.5px;        /* subtle spacing for clarity */
			text-transform: uppercase;    /* all caps for punch */
			text-shadow: 0 2px 4px rgba(0,0,0,0.4); /* adds depth */
			margin: 15px;
			width: 240px;
			height: 185px;
			display: inline-block;
			vertical-align: top;
			text-align: center;
			transition: transform .2s ease, box-shadow .2s ease;
			box-sizing: border-box;       /* prevent overflow when resized */
			pull-right;
		}
		.btn-stability:hover {
			transform: translateY(-3px) scale(1.03);
			box-shadow: 0 6px 14px rgba(0,0,0,0.45);
			text-decoration: none;
			color: #fff;
			cursor:pointer;
		}
		.btn-stability i {
			display: block;
			font-size: 46px;          /* bigger icon */
			font-weight: 900;
			margin-bottom: 14px;
			text-shadow: 0 2px 6px rgba(0,0,0,0.5);
		}
		.odd-timepunches {
			border: 1px solid #f8d7da; /* Lighter red border */
			border-radius: 8px; /* Rounded corners */
			padding: 10px; /* Add padding */
			background-color: #fffafa; /* Even lighter red background */
			margin-bottom: 5px;
		}

		.even-timepunches {
			border: 1px solid #dcdcdc; /* Light gray border */
			border-radius: 8px; /* Rounded corners */
			padding: 10px; /* Add padding */
			background-color: #f9f9f9; /* Very light gray background */
			margin-bottom: 5px;
		}
	</style>
	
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

	<script>
		function editTimePunch(timePunch, description, timesheetId) {

			// Directly use the timePunch value without converting it
			$('#timePunch').val(timePunch.slice(0, 16)); // Format for datetime-local input
			$('#modalDescription').val(description); // Set the description
			$('#hfTimesheetId').val(timesheetId); // Set the hidden field with the timesheetId
			$('#editModal').modal('show'); // Show the modal
		}
		function highlightOddTimePunches() {
			$('.timesheet-day').each(function () {
				const $punchesList = $(this).find('.punches-list');
				const punchCount = $punchesList.children().length;

				if (punchCount % 2 !== 0) {
					$(this).addClass('odd-timepunches').removeClass('even-timepunches'); // Add red border and remove gray border
				} else {
					$(this).addClass('even-timepunches').removeClass('odd-timepunches'); // Add gray border and remove red border
				}
			});
		}
		function saveTimePunch() {
			var timesheetId = $('#hfTimesheetId').val(); // Retrieve the timesheetId
			var newTime = $('#timePunch').val();
			var newDescription = $('#modalDescription').val();
			$.ajax({
				type: 'POST',
				url: 'Time.aspx/UpdateTimePunch',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify({ timesheetId: timesheetId, newTime: newTime, newDescription: newDescription }),
				success: function () {
					// Update the row dynamically
					var formattedTime = new Date(newTime).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' }); // Format time
					var $timeLabel = $('#time-' + timesheetId);
					var $descriptionLabel = $('#description-' + timesheetId);

					// Update the content
					$timeLabel.text(formattedTime);
					$descriptionLabel.text(newDescription);

					// Apply blink effect
					$timeLabel.fadeOut(200).fadeIn(200).fadeOut(200).fadeIn(200);
					$descriptionLabel.fadeOut(200).fadeIn(200).fadeOut(200).fadeIn(200);

					// Clear modal values
					document.getElementById('timePunch').value = ''; // Clear the time input field in the modal
					document.getElementById('description').value = ''; // Clear the description textarea in the modal
					document.getElementById('hfTimesheetId').value = ''; // Clear the hidden field for timesheetId

					// Hide the modal
					$('#editModal').modal('hide');
				},
				error: function (xhr, status, error) {
					alert('Error: ' + error);
				}
			});
		}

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
				url: "Time.aspx/DeleteTimesheet",
				contentType: "application/json; charset=utf-8",
				data: JSON.stringify({ timesheetId: timesheetId }),
				success: function (response) {
					// Access the 'd' property for the actual response
					const result = response.d;

					if (result.success) {
						// Remove the row dynamically
						$('#time-' + timesheetId).closest('div').fadeOut(300, function () {
							$(this).remove();
						});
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

		function openInsertModal(date) {
			$('#hfInsertDate').val(date); // Set the date in the hidden field
			$('#newTimePunch').val(date + "T00:00"); // Pre-set the date in the newTimePunch control
			$('#insertModal').modal('show'); // Show the modal
		}

		function openInsertModalForNewDay() {
			$('#hfInsertDate').val(''); // Clear the hidden field for the date
			$('#newTimePunch').val(''); // Clear the time input field
			$('#newDescription').val(''); // Clear the description field
			$('#insertModal').modal('show'); // Show the modal
		}


		function insertTimePunch() {
			var timePunchValue = $('#newTimePunch').val(); // Retrieve the full datetime value from the modal
			var description = $('#newDescription').val();
			var userTimeZone = $('#<%= hidUserTimeZone.ClientID %>').val(); // Get the user's timezone
			var userLocalTimeValue = $('#<%= hidLocalTime.ClientID %>').val(); // Get the user's local time
			var timesheetUserId = '<%=timesheetUserId.ToString()%>';
			var organizationId = $('#<%= hidOrganizationId.ClientID %>').val(); // Get the selected organization ID

			if (!timePunchValue) {
				swal("Error!", "Please select a date and time.", "error");
				return;
			}

			if (!organizationId) {
				swal("Error!", "Please select an organization.", "error");
				return;
			}

			if (!description) {
				swal("Error!", "Please enter a description.", "error");
				return;
			}

			$.ajax({
				type: 'POST',
				url: 'Time.aspx/InsertTimePunch',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify({
					description: description,
					timePunchValue: timePunchValue,
					userTimeZone: userTimeZone,
					userLocalTimeValue: userLocalTimeValue,
					timesheetUserId: timesheetUserId,
					organizationId: organizationId // Include the organization ID
				}),
				success: function (response) {
					const result = response.d;

					if (result.success) {
						// Append the new record dynamically
						const newRecord = `
							<div>
								<span>
									<b>${new Date(timePunchValue).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' })}</b>
								</span>
								<span>${description}</span>
							</div>
						`;
						const date = timePunchValue.split('T')[0];
						let $targetDay = $(`.timesheet-list .timesheet-day[data-date="${date}"]`);
						if ($targetDay.length === 0) {
							const newDay = `
								<div class="timesheet-day" data-date="${date}" style="display: none;">
									<h3>${new Date(date).toLocaleDateString()}</h3>
									<div class="punches-list">${newRecord}</div>
								</div>
							`;
							$('.timesheet-list').prepend(newDay);
							$targetDay = $(`.timesheet-list .timesheet-day[data-date="${date}"]`);
						} else {
							const $targetList = $targetDay.find('.punches-list');
							const $newElement = $(newRecord).hide();
							$targetList.append($newElement);
							$newElement.fadeIn(200).fadeOut(200).fadeIn(200);
						}

						$targetDay.fadeIn(200).fadeOut(200).fadeIn(200);
						highlightOddTimePunches();

						$('#newTimePunch').val('');
						$('#newDescription').val('');
						$('#hfInsertDate').val('');
						swal("Inserted!", "Your time punch has been added.", "success");
						$('#insertModal').modal('hide');
					} else {
						swal("Error!", result.message, "error");
					}
				},
				error: function (xhr, status, error) {
					swal("Error!", "An error occurred while inserting the time punch.", "error");
				}
			});
		}

		// Capture the user's timezone and store it in a hidden field
		document.addEventListener("DOMContentLoaded", function () {
			const userTimeZone = Intl.DateTimeFormat().resolvedOptions().timeZone;
			document.getElementById("<%= hidUserTimeZone.ClientID %>").value = userTimeZone;

			// Handle organization dropdown selection
			$("#organizationList.dropdown-menu li").click(function () {
				// Set values for organization
				const organizationId = $(this).attr('id');
				$("#<%=hidOrganizationId.ClientID%>").val(organizationId); // Populate hidden field
				$("#<%=lblOrganization.ClientID%>").html($(this).html());

				// Show organization label and enable organization button
				$("#divOrganizationLabel").css("display", "block");
			});
		});

		function setLocalTime() {
			var localTime = new Date().toISOString(); // Get local time in ISO format
			document.getElementById('<%= hidLocalTime.ClientID %>').value = localTime;
		}
		document.addEventListener("DOMContentLoaded", function () {
			highlightOddTimePunches(); // Highlight odd time punches on page load
		});
	</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<asp:HiddenField ID="hidUserTimeZone" runat="server" />
	<asp:HiddenField ID="hidLocalTime" runat="server" />
	<asp:HiddenField ID="hidOrganizationId" runat="server" />
	<div class="container" style="padding-bottom:100px !important;">

		<div class="row justify-content-center" style="margin-top:40px;">
			<div class="col-sm-8 col-lg-9">
				
				<div class="hpanel">
					<div class="panel-body member-panel-body">
						 <asp:HyperLink ID="hypTrackTime" CssClass="btn-stability trackTime" runat="server"><i class="uil uil-clock"></i>Track Time</asp:HyperLink>
						<h4>
							<asp:Literal ID="litTitle" runat="server"></asp:Literal>
						</h4>
						<asp:Button ID="btnAddNewDay" runat="server" CssClass="btn btn-primary m-b-md" 
						Text="Add New Day" 
						OnClientClick="setLocalTime(); openInsertModalForNewDay(); return false;" />
						<asp:DataList ID="dlTimesheet" runat="server" OnItemDataBound="dlTimesheet_ItemDataBound" CssClass="timesheet-list">
							<ItemTemplate>
								<div class="timesheet-day" data-date="<%# Eval("Date", "{0:yyyy-MM-dd}") %>">
									<h3>
										<asp:Label ID="lblDate" runat="server"></asp:Label>
										<small>
											<asp:Label ID="lblTotalTime" runat="server"></asp:Label>
										</small>
									</h3>
									<div class="punches-list">
										<asp:Repeater ID="rptPunches" runat="server" OnItemDataBound="rptPunches_ItemDataBound">
											<ItemTemplate>
												<div>
													<asp:Button ID="btnEdit" runat="server" CssClass="btn btn-sm btn-default m-b-md" Text="Edit" />
													<asp:Button ID="btnDelete" runat="server" CssClass="btn btn-sm btn-default m-b-md" Text="Delete" OnClientClick='<%# "confirmDelete(\"" + Eval("TimesheetId") + "\"); return false;" %>' />
													<span>
														<%# Container.ItemIndex % 2 == 0 ? "<i class=\"fa fa-hand-pointer-o fa-rotate-90\" style=\"color: green;\"></i>: " : "<i class=\"fa fa-hand-pointer-o fa-rotate-270\" style=\"color: red;\"></i>: " %>
														<span id="time-<%# Eval("TimesheetId") %>"><b><%# Eval("TimePunch", "{0:hh:mm tt}") %></b> <asp:Literal ID="litTimeZone" runat="server"></asp:Literal></span>
													</span>
													<span id="description-<%# Eval("TimesheetId") %>"><%# Eval("Description") %></span>
												</div>
											</ItemTemplate>
										</asp:Repeater>
									</div>
									<asp:Button ID="btnNewDailyTimePunch" runat="server" CssClass="btn btn-sm btn-default m-b-md" 
									Text="New Time Punch" 
									OnClientClick='<%# "setLocalTime(); openInsertModal(\"" + Eval("Date", "{0:yyyy-MM-dd}") + "\"); return false;" %>' />
								</div>
							</ItemTemplate>
						</asp:DataList>

						<!-- Modal for editing time punches -->
						<div class="modal fade" id="editModal" tabindex="-1" role="dialog" aria-labelledby="editModalLabel" aria-hidden="true">
							<div class="modal-dialog" role="document">
								<div class="modal-content">
									<div class="modal-header">
										<h5 class="modal-title" id="editModalLabel">Edit Time Punch</h5>
										<button type="button" class="close" data-dismiss="modal" aria-label="Close">
											<span aria-hidden="true">&times;</span>
										</button>
									</div>
									<div class="modal-body">
										<input type="hidden" id="hfTimesheetId" />
										<div class="form-group">
											<label for="timePunch">Time</label>
											<input type="datetime-local" id="timePunch" class="form-control" />
										</div>
										<div class="form-group">
											<label for="modalDescription">Description</label>
											<textarea id="modalDescription" rows="5" class="form-control" style="height:auto;"></textarea>
										</div>
									</div>
									<div class="modal-footer">
										<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
										<button type="button" class="btn btn-primary" onclick="saveTimePunch()">Save changes</button>
									</div>
								</div>
							</div>
						</div>

						<!-- Modal for inserting a new time punch -->
						<div class="modal fade" id="insertModal" tabindex="-1" role="dialog" aria-labelledby="insertModalLabel" aria-hidden="true">
							<div class="modal-dialog" role="document">
								<div class="modal-content">
									<div class="modal-header">
										<h5 class="modal-title" id="insertModalLabel">New Time Punch</h5>
										<button type="button" class="close" data-dismiss="modal" aria-label="Close">
											<span aria-hidden="true">&times;</span>
										</button>
									</div>
									<div class="modal-body">
										<input type="hidden" id="hfInsertDate" />

										<!-- Organization Dropdown -->
										<div id="divOrganizationDropdown" class="dropdown m-b-md">
											<label for="btn-OrganizationDropdownB">Choose An Organization</label>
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

										<div class="form-group">
											<label for="newTimePunch">Time</label>
											<input type="datetime-local" id="newTimePunch" class="form-control" />
										</div>
										<div class="form-group">
											<label for="newDescription">Description</label>
											<textarea id="newDescription" rows="5" class="form-control" style="height:auto;"></textarea>
										</div>
									</div>
									<div class="modal-footer">
										<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
										<button type="button" class="btn btn-primary" onclick="insertTimePunch()">Insert</button>
									</div>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
			<!-- NAVIGATION -->
			<div class="col-sm-4 col-lg-3">
				<uc1:MemberNavigation runat="server" ID="ucMemberNavigation" />
			</div>
		</div>
	</div>
	<script src="/Homer/vendor/sweetalert/lib/sweet-alert.min.js"></script>
	
</asp:Content>