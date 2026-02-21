<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true"  CodeFile="TimesheetEdit.aspx.cs" Inherits="V1_NonProfitAdministration_TimesheetEdit" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
	<style>
		.user-detail {
			border: 1px solid #ddd; /* Light gray border */
			background-color: #f9f9f9; /* Subtle light gray background */
			padding: 10px; /* Add some padding inside the div */
			margin-bottom: 10px; /* Add spacing between user-detail divs */
			border-radius: 5px; /* Rounded corners for a softer look */
			font-style: normal;
			font-weight: normal; /* Override inherited bold styles */
		}

		.ui-autocomplete {
			z-index: 1060 !important; /* Ensure it is higher than the Bootstrap modal (z-index: 1050) */
			position: absolute; /* Ensure proper positioning */
			background-color: #fff; /* Ensure visibility */
			border: 1px solid #ccc; /* Add a border for clarity */
			max-height: 200px; /* Limit the height */
			overflow-y: auto; /* Add scroll for long lists */
		}
		.modal {
			z-index: 1050; /* Ensure the modal has the correct z-index */
		}
		.modal-backdrop {
			z-index: 1040; /* Ensure the backdrop is behind the modal */
		}
	</style>
	<link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
	<script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
            <h3 class="m-b-none"><i class="fa fa-clock-o"></i> Timesheet Management</h3>
            <small class="text-muted">Choose a deployment to update the time and info.</small>
				<h4>How to update time.</h4>
				<ol>
					<li>
						Choose a deployment by clicking on the Deployment Name you want to edit.
					</li>
					<li>
						Use the slider to adjust by the hour, then select the green Update Time Out button. Once done, the blue button will not be able to be used until you refresh the page.
						(Faster but less accruate.)
					</li>
					<li>
						Use the blue edit button to be more exact. This will open a new window where you will be able to precisely edit time. (Takes more time, but 100% accurate.)
					</li>
					<li>
						Click the blue 'Insert A New Timesheet Record' to add a new time entry.
					</li>
				</ol>
        </div>
    </div>
    <div class="panel-body">
		<asp:Repeater ID="rptDeployments" runat="server" OnItemDataBound="rptDeployments_ItemDataBound">
			<ItemTemplate>
				<div class="panel panel-default">
					<div class="panel-heading" role="tab" id="heading<%# Container.ItemIndex %>">
						<h4 class="panel-title">
							<a data-toggle="collapse" data-parent="#accordion" href="#collapse<%# Container.ItemIndex %>">
								<%# Eval("DeploymentName") %> - <%# Eval("DisasterName") %>
							</a>
						</h4>
					</div>
					<div id="collapse<%# Container.ItemIndex %>" class="panel-collapse collapse">
						<div class="panel-body">
							<button type="button" class="btn btn-primary m-b-lg" data-toggle="modal" data-target="#addTimesheetModal" data-organizationeventid="<%# Eval("OrganizationEventId") %>">
								Insert A New Timesheet Record
							</button>

<div id='accordionContainer<%# Eval("OrganizationEventId") %>' class="panel-group">
    <asp:Repeater ID="rptTeamMembers" runat="server" OnItemDataBound="rptTeamMembers_ItemDataBound">
        <ItemTemplate>
            <!-- Use OrganizationEventId + UserId to produce unique ids per collapse -->
            <div class="panel panel-default">
                <div class="panel-heading" role="tab" id='memberHeading_<%# Eval("OrganizationEventId") %>_<%# Eval("UserId") %>'>
                    <h5 class="panel-title">
                        <a data-toggle="collapse" data-parent="#accordionContainer<%# Eval("OrganizationEventId") %>" href="#memberCollapse_<%# Eval("OrganizationEventId") %>_<%# Eval("UserId") %>">
                            <%# Eval("FullName") %> - Total: <%# Eval("TotalTime") %> hrs
                        </a>
                    </h5>
                </div>

                <div id="memberCollapse_<%# Eval("OrganizationEventId") %>_<%# Eval("UserId") %>" class="panel-collapse collapse" role="tabpanel" aria-labelledby="memberHeading_<%# Eval("OrganizationEventId") %>_<%# Eval("UserId") %>">
                    <div class="panel-body">
                        <div class="user-detail" style='<%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "background-color:#d4edda;" : "" %>'>
                            <div class="card-header">
                                <strong><%# Eval("FullName") %></strong>
                                <br />
                                <small><%# Eval("Email") %> | <%# Eval("PhoneNumber") %></small>
                            </div>

                            <div class="card-body">
                                <%# Eval("Description") %>
                                <h4 id="totalTime<%# Eval("UserId") %>" style='<%# (bool)Eval("IsTotalTimeRed") ? "color:red;" : "" %>'>
                                    Total Time: <%# Eval("TotalTime") %> hours
                                </h4>

                                <asp:Repeater ID="rptTimePeriods" runat="server">
                                    <ItemTemplate>
                                        <div class="time-entry" style="border: 1px solid #ccc; padding: 10px; margin-bottom: 10px;">
                                            ➡️ <%# Eval("TimeInFormatted") %><br />
                                            ⬅️ <span id="timeOutDisplay<%# Eval("TimesheetId") %>"><%# Eval("TimeOutDisplay") %></span><br />
                                            <label for="slider<%# Eval("TimesheetId") %>">Set Hours: </label>
                                            <input type="range" id="slider<%# Eval("TimesheetId") %>" min="1" max="24" value="8"
                                                   oninput="document.getElementById('sliderValue<%# Eval("TimesheetId") %>').innerText = this.value;"
                                                   <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %> />
                                            <span id="sliderValue<%# Eval("TimesheetId") %>">8</span> hrs
                                            <br />
                                            <button class="btn btn-success" onclick="updateTimeOut('<%# Eval("TimesheetId") %>', '<%# Eval("TimeIn", "{0:yyyy-MM-ddTHH:mm:ss}") %>')" <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>>
                                                Update Slider Time Out
                                            </button>
                                            <button class="btn btn-primary" data-toggle="modal" data-target="#editModal"
                                                    data-userid="<%# Eval("UserId") %>" 
                                                    data-timein="<%# Eval("TimeIn", "{0:yyyy-MM-ddTHH:mm:ss}") %>" 
                                                    data-timeout='<%# Eval("TimeOut") != null ? Eval("TimeOut", "{0:yyyy-MM-ddTHH:mm:ss}") : "NA" %>'
                                                    <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>>
                                                Edit
                                            </button>
                                            <button class="btn btn-danger btn-delete-timesheet" data-timesheetid="<%# Eval("TimesheetId") %>" <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>>
                                                Delete
                                            </button>
                                            <br />
                                            <small><small>ID: <%# Eval("TimesheetId") %></small></small>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</div>
						</div>
					</div>
				</div>
			</ItemTemplate>
		</asp:Repeater>

<%--							<asp:Repeater ID="rptUsers" runat="server">
								<ItemTemplate>
									<div class="user-detail" style='<%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "background-color:#d4edda;" : "" %>'>
										<div class="card-header-container">
											<div class="card-header">
												<button type="button" id="btnApprove<%# Eval("TimesheetId") %>" class="btn btn-success btn-approve-timesheet pull-right" data-timesheetid="<%# Eval("TimesheetId") %>" <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>>
													Approve
												</button>
												<strong><%# Eval("FullName") %></strong>
											</div>
											<div class="card-body gy-3">
												<small>
												<%# Eval("Email") %>
												<br />
												<%# Eval("PhoneNumber") %></small>
											</div>
											<div class="card-body gy-3 panel-body" style="margin:20px 0px;">
												<%# Eval("Description") %></small>
											</div>
										</div>
										<p>
											<h4 id="totalTime<%# Eval("TimesheetId") %>" style='<%# Eval("IsTotalTimeRed").ToString() == "True" ? "color:red;" : Eval("TotalTime").ToString() == "0.00" ? "color:red;" : "" %>'>
												Total Time: <%# Eval("TotalTime") %> hours
											</h4>
											<br />
											➡️ <%# Eval("TimeIn", "{0:M/d/yyyy h:mm tt}") %>
											<br />
											⬅️ <span id="timeOutDisplay<%# Eval("TimesheetId") %>"><%# Eval("TimeOutDisplay") %></span>
										</p>
										<!-- Slider Control -->
										<div>
											<label for="slider<%# Eval("TimesheetId") %>">Set Total Hours To: <span id="sliderValue<%# Eval("TimesheetId") %>">8</span> hours</label>
											<input type="range" id="slider<%# Eval("TimesheetId") %>" min="1" max="24" value="8"  <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>/>
										</div>

										<!-- Update Button -->
										<div class="row">
											<div class="col-xs-12">
												<button style="margin:5px;" type="button" id="btnTimeUpdate" class="btn btn-success pull-left" onclick="updateTimeOut('<%# Eval("TimesheetId") %>', '<%# Eval("TimeIn", "{0:yyyy-MM-ddTHH:mm:ss}") %>')" <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>>
													Update Slider Time Out
												</button>
												<div class="pull-right">
													<button style="margin:5px;" type="button" id="btnEditTime<%# Eval("TimesheetId") %>" class="btn btn-primary" data-toggle="modal" data-target="#editModal" 
														data-userid="<%# Eval("UserId") %>" 
														data-timein="<%# Eval("TimeIn", "{0:yyyy-MM-ddTHH:mm:ss}") %>" 
														data-timeout='<%# Eval("TimeOut") != null ? Eval("TimeOut", "{0:yyyy-MM-ddTHH:mm:ss}") : "NA" %>'
														 <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>>
														Edit Details
													</button>
													<button style="margin:5px;" type="button" class="btn btn-danger btn-delete-timesheet" data-timesheetid="<%# Eval("TimesheetId") %>" <%# Eval("IsApproved") != null && Eval("IsApproved").ToString() == "True" ? "disabled" : "" %>>
														Delete
													</button>
													<br />
													<small><small><%# Eval("TimesheetId") %></small></small>
												</div>
											</div>
										</div>
									</div>
								</ItemTemplate>
							</asp:Repeater>--%>
    </div>



	<div class="modal fade" id="addTimesheetModal" tabindex="-1" role="dialog" aria-labelledby="addTimesheetModalLabel" aria-hidden="true">
		<div class="modal-dialog" role="document">
			<div class="modal-content">
				<div class="modal-header">
					<h5 class="modal-title" id="addTimesheetModalLabel">Add A New Timesheet Record</h5>
					<button type="button" class="close m-b-md" data-dismiss="modal" aria-label="Close">
						<span aria-hidden="true">&times;</span>
					</button>
				</div>
				<div class="modal-body">
					<input type="hidden" id="hfOrganizationEventId" />
					<div class="form-group">
						<label for="userSearch">User</label>
						<input type="text" id="userSearch" class="form-control" placeholder="Search for a user" />
					</div>
					<div class="form-group">
						<label for="positionSelect">Position</label>
						<select id="positionSelect" class="form-control"></select>
					</div>
					<div class="form-group">
						<label for="txtdescription">Detailed Description of Work</label>
						<textarea id="txtdescription" class="form-control" rows="3"></textarea>
					</div>
					<div class="form-group">
						<label for="deploymentDate">Date</label>
						<input type="date" id="deploymentDate" class="form-control" />
					</div>
					<div class="form-group">
						<label for="arrivalTime">Arrival Time</label>
						<input type="time" id="arrivalTime" class="form-control" value="08:00" />
					</div>
					<div class="form-group">
						<label for="departureTime">Departure Time</label>
						<input type="time" id="departureTime" class="form-control" value="16:00" />
					</div>
				</div>
				<div class="modal-footer">
					<button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button>
					<button type="button" class="btn btn-primary" onclick="addTimesheet()">Add Timesheet</button>
				</div>
			</div>
		</div>
	</div>





	<div class="modal fade" id="editModal" tabindex="-1" role="dialog" aria-labelledby="editModalLabel" aria-hidden="true">
		<div class="modal-dialog" role="document">
			<div class="modal-content">
				<div class="modal-header">
					<h5 class="modal-title" id="editModalLabel">Edit Total Time</h5>
					<button type="button" class="close" data-dismiss="modal" aria-label="Close">
						<span aria-hidden="true">&times;</span>
					</button>
				</div>
				<div class="modal-body">
					<input type="hidden" id="hfUserId" />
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
					<button type="button" class="btn btn-primary" onclick="saveTime()">Save changes</button>
				</div>
			</div>
		</div>
	</div>
	<script>
		$(document).on('click', '.btn-approve-timesheet', function () {
			var $btn = $(this);
			var timesheetId = $btn.data('timesheetid');

			Swal.fire({
				title: 'Are you sure?',
				text: "This will permanently approve the timesheet record, it cannot be un-done without system approval.",
				icon: 'question',
				showCancelButton: true,
				confirmButtonColor: '#28a745',
				cancelButtonColor: '#d33',
				confirmButtonText: 'Yes, approve it!'
			}).then((result) => {
				if (result.isConfirmed) {
					$.ajax({
						type: "POST",
						url: "Timesheets.aspx/ApproveTimesheet",
						contentType: "application/json; charset=utf-8",
						data: JSON.stringify({ timesheetId: timesheetId }),
						dataType: "json",
						success: function (response) {
							if (response.d && response.d.success) {
								// Change the background color of the user-detail div
								var $userDetail = $btn.closest('.user-detail');
								$userDetail.css('background-color', '#d4edda'); // Subtle green
								// Disable all buttons within the user-detail panel
								$userDetail.find('button').prop('disabled', true);
								// Disable the slider within the user-detail panel
								$userDetail.find('input[type="range"]').prop('disabled', true);
								Swal.fire('Approved!', 'The timesheet record has been approved.', 'success');
							} else {
								Swal.fire('Error', (response.d && response.d.message) ? response.d.message : 'Unknown error', 'error');
							}
						},
						error: function () {
							Swal.fire('Error', 'An error occurred while approving the timesheet.', 'error');
						}
					});
				}
			});
		});




		$(document).on('click', '.btn-delete-timesheet', function () {
			var $btn = $(this);
			var timesheetId = $btn.data('timesheetid');

			Swal.fire({
				title: 'Are you sure?',
				text: "This will delete the timesheet record.",
				icon: 'warning',
				showCancelButton: true,
				confirmButtonColor: '#d33',
				cancelButtonColor: '#3085d6',
				confirmButtonText: 'Yes, delete it!'
			}).then((result) => {
				if (result.isConfirmed) {
					$.ajax({
						type: "POST",
						url: "Timesheets.aspx/DeleteTimesheet",
						contentType: "application/json; charset=utf-8",
						data: JSON.stringify({ timesheetId: timesheetId }),
						dataType: "json",
						success: function (response) {
							if (response.d && response.d.success) {
								$btn.closest('.user-detail').remove();
								Swal.fire('Deleted!', 'The timesheet record has been deleted.', 'success');
							} else {
								Swal.fire('Error', (response.d && response.d.message) ? response.d.message : 'Unknown error', 'error');
							}
						},
						error: function () {
							Swal.fire('Error', 'An error occurred while deleting the timesheet.', 'error');
						}
					});
				}
			});
		});




		$(document).ready(function () {
			// Open modal and set OrganizationEventId
			$('#addTimesheetModal').on('show.bs.modal', function (event) {
				var button = $(event.relatedTarget);
				var organizationEventId = button.data('organizationeventid');
				$('#hfOrganizationEventId').val(organizationEventId);

				// Populate positions dropdown
				$.ajax({
					type: 'POST',
					url: 'Timesheets.aspx/GetPositions',
					contentType: 'application/json; charset=utf-8',
					data: JSON.stringify({ organizationId: '<%= organizationId %>' }),
					dataType: 'json',
					success: function (response) {
						var positions = response.d;
						var positionSelect = $('#positionSelect');
						positionSelect.empty();
						positions.forEach(function (position) {
							positionSelect.append(new Option(position.Name, position.PositionId));
						});
					},
					error: function () {
						alert('Failed to load positions.');
					}
				});
			});

			// Autocomplete for user search
			$('#userSearch').autocomplete({
				appendTo: '#addTimesheetModal', // Append the dropdown to the modal
				source: function (request, response) {
					$.ajax({
						type: 'POST',
						url: 'Timesheets.aspx/SearchUsers',
						contentType: 'application/json; charset=utf-8',
						data: JSON.stringify({ searchTerm: request.term, organizationId: '<%= organizationId %>' }),
						dataType: 'json',
						success: function (data) {
							response($.map(data.d, function (item) {
								return { label: item.FullName, value: item.UserId };
							}));
						},
						error: function () {
							alert('Failed to search users.');
						}
					});
				},
				select: function (event, ui) {
					$('#userSearch').val(ui.item.label);
					$('#userSearch').data('selectedUserId', ui.item.value);
					// Prevent the default behavior of setting the value to UserId
					return false;
				}
			});
		});

		// Add timesheet
		function addTimesheet() {
			var organizationEventId = $('#hfOrganizationEventId').val();
			var userId = $('#userSearch').data('selectedUserId');
			var positionId = $('#positionSelect').val();
			var txtdescription = $('#txtdescription').val();
			var deploymentDate = $('#deploymentDate').val();
			var arrivalTime = $('#arrivalTime').val();
			var departureTime = $('#departureTime').val();

			$.ajax({
				type: 'POST',
				url: 'Timesheets.aspx/AddTimesheet',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify({
					organizationEventId: organizationEventId,
					organizationId: '<%= organizationId %>',
					userId: userId,
					positionId: positionId,
					description: txtdescription,
					deploymentDate: deploymentDate,
					arrivalTime: arrivalTime,
					departureTime: departureTime
				}),
				dataType: 'json',
				success: function (response) {
					if (response.d.success) {
						Swal.fire('Success', 'Timesheet added successfully!', 'success');
						// Add the new record to the top of the user-detail list
						var newRecord = response.d.newRecordHtml;
						$('#collapse' + organizationEventId + ' .panel-body').prepend(newRecord);
						$('#addTimesheetModal').modal('hide');
					} else {
						Swal.fire('Error', response.d.message, 'error');
					}
				},
				error: function () {
					Swal.fire('Error', 'An error occurred while adding the timesheet.', 'error');
				}
			});
		}





















		$('#editModal').on('show.bs.modal', function (event) {
			var button = $(event.relatedTarget); // Button that triggered the modal
			var userId = button.data('userid');
			var timeIn = button.data('timein');
			var timeOut = button.data('timeout');

			var modal = $(this);
			modal.find('#hfUserId').val(userId);
			modal.find('#timeIn').val(timeIn);
			modal.find('#timeOut').val(timeOut);
		});

		function saveTime() {
			var userId = $('#hfUserId').val();
			var timeIn = $('#timeIn').val();
			var timeOut = $('#timeOut').val();

			$.ajax({
				type: 'POST',
				url: 'Timesheets.aspx/UpdateTimesheet',
				contentType: 'application/json; charset=utf-8',
				data: JSON.stringify({ userId: userId, timeIn: timeIn, timeOut: timeOut }),
				dataType: 'json',
				success: function (response) {
					if (response.d.success) {
						alert('Time updated successfully!');
						location.reload();
					} else {
						alert('Failed to update time.');
					}
				},
				error: function () {
					alert('An error occurred while updating the time.');
				}
			});
		}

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

		// AJAX call to update TimeOut
		function updateTimeOut(timesheetId, timeIn) {
			event.preventDefault();

			const slider = document.getElementById("slider" + timesheetId);
			const hours = parseInt(slider.value);

			$.ajax({
				type: "POST",
				url: "Timesheets.aspx/UpdateTimeOut",
				contentType: "application/json; charset=utf-8",
				data: JSON.stringify({ timesheetId: timesheetId, timeIn: timeIn, hours: hours }),
				dataType: "json",
				success: function (response) {
					if (response.d.success) {

						// Update TimeOutDisplay
						const timeOutElement = document.querySelector(`#timeOutDisplay${timesheetId}`);
						if (timeOutElement) {
							timeOutElement.innerText = response.d.timeOutDisplay; // Update with new TimeOutDisplay
						}

						// Update TotalTime
						const totalTimeElement = document.querySelector(`#totalTime${timesheetId}`);
						if (totalTimeElement) {
							totalTimeElement.innerText = "Total Time: " + `${response.d.totalTime} hours`; // Update with new TotalTime
						}

						// Deactivate the corresponding btnEditTime button
						const btnEditTime = document.querySelector(`#btnEditTime${timesheetId}`);
						if (btnEditTime) {
							btnEditTime.disabled = true; // Disable the button
						}
					} else {
						alert("Failed to update TimeOut: " + response.d.message);
					}
				},
				error: function () {
					alert("An error occurred while updating TimeOut.");
				}
			});
		}
	</script>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>
