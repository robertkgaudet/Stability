<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/1-Column-Child.master" AutoEventWireup="true" CodeFile="TeamRole.aspx.cs" Inherits="V1_NonProfit_TeamRole" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	 <link rel="stylesheet" href="/Homer/vendor/sweetalert/lib/sweet-alert.css" />
	<style>
		.video-container {
			padding-bottom: 56.25%; /* 16:9 aspect ratio (divide height by width) */
			height: 0;
			max-width: 100%;
			background: #000;
		}

		.video-container iframe {
			position: absolute;
			top: 0;
			left: 0;
			width: 100%;
			height: 100%;
		}
	</style>

	<style>
	  #notes {
		max-height: 300px;
		overflow-y: auto;
	  }

	  /* Custom scrollbar styling */
	  #notes::-webkit-scrollbar {
		width: 8px; /* Adjust the width to make it smaller */
	  }

	  #notes::-webkit-scrollbar-thumb {
		background-color: #cccccc; /* You can change this color as needed */
		border-radius: 4px; /* Optional: round the edges */
	  }

	  #notes::-webkit-scrollbar-track {
		background: #f1f1f1; /* Optional: color for the scrollbar track */
	  }
	</style>
    <script>
		function printChecklist(divId) {
			// Get the content of the section to print
			var printContent = document.getElementById(divId).innerHTML;
			// Create a new window or document
			var originalContents = document.body.innerHTML;
			document.body.innerHTML = printContent;
			window.print();
			document.body.innerHTML = originalContents;
			//location.reload(); // Reload to restore event listeners if needed
		}

		$(document).ready(function () {
			$("body").tooltip({ selector: '[data-toggle=tooltip]' });
		});
    </script>
	
	<style>
		.copy-link {
            color: blue;
            cursor: pointer;
            text-decoration: underline;
        }
		a
		{
			color:black;
		}
		a:hover
		{
			color:darkgreen;
		}
		
        .circle {
            display: inline-block;
            padding: 0px;
			background-color:#9B59B6;
			color: white;
            border-radius: 50%; /* Creates the circular shape */
            text-align: center; /* Horizontally center the text */
            font-size: 12px; /* Font size of the number */	
            width: 30px; /* Circle width */
            height: 30px; /* Circle height */
            line-height: 30px; /* Vertically center the text */
			margin-right:10px;
			cursor:pointer;
        }
		.circle:hover{cursor:pointer;}
		.ui-accordion .ui-accordion-content 
		{
            padding: 10px;
			background-color:red !important;
        }
			@media (min-width: 1200px) {
			.col-lg-9 {
				width: 100%;
			}
		}
		.map
		{
			height:600px;
		}
		#divMap
		{
			height:600px;
		}
	</style>
	<script>
		var recipientsName;
		var recipientsEmail;
		var message;
		var teamName;
		var divMessageSuccess;
		var divMessageTextBox;
		var divMessageError;
		var divErrorMessage
		var btnSend;
		var messageModelTitle;
		var txtMessage;

		$(document).ready(function () {
			messageModelTitle = document.getElementById('messageModelTitle');
			txtMessage = document.getElementById('<%=txtMessage.ClientID%>');
			divMessageTextBox = document.getElementById('messageTextBox');
			btnSend = document.getElementById('btnSend');
			divMessageError = document.getElementById('divMessageError');
			divErrorMessage = document.getElementById('divErrorMessage');

			divMessageSuccess = document.getElementById('divMessageSuccess');
			divMessageSuccess.style.visibility = 'visible';
			divMessageSuccess.hidden = true;
			divMessageTextBox.hidden = false;
			btnSend.hidden = false;

			divMessageError.style.visibility = 'hidden';
			divErrorMessage.style.visibility = 'hidden';
			divMessageError.hidden = true;
			divErrorMessage.hidden = true;

			$('.insert-btn').on('click', function (e) {
				e.preventDefault(); // Prevent the default action

				var $thisButton = $(this); // Store the button reference
				var organizationEventPositionId = $thisButton.data('value');
				var organizationEventId = $thisButton.data('organization-event-id'); // Retrieve data-organization-event-id


				// SweetAlert 1.x confirmation
				swal({
					title: 'Are you sure?',
					text: 'Do you want to claim this spot? By claiming this spot, you are committing to an important role that others are counting on. Please ensure you can follow through and show up as scheduled.',
					type: 'warning',
					showCancelButton: true,
					confirmButtonColor: '#3085d6',
					cancelButtonColor: '#d33',
					confirmButtonText: 'Yes, claim it!',
					cancelButtonText: 'No, cancel',
					closeOnConfirm: false, // Keep dialog open until confirmation action completes
					closeOnCancel: true
				}, function (isConfirm) {
					if (isConfirm) {
						// Call the AJAX function if confirmed
						insertPositionRecord(organizationEventPositionId, organizationEventId);

						// Disable the button and update its appearance
						$thisButton.prop('disabled', true);
						$thisButton.removeClass('btn-success');
						$thisButton.addClass('btn-default');
						$thisButton.prop('value', 'Spot Claimed');

						// Show success message
						swal('Claimed!', 'The spot has been claimed.', 'success');
					} else {
						// Optional: Show cancellation message
						swal('Cancelled', 'The spot was not claimed.', 'error');
					}
				});
			});

			$('.delete-btn').on('click', function (e) {
				e.preventDefault(); // Prevent the default action

				var $thisButton = $(this); // Store the button reference
				var organizationEventPositionId = $thisButton.data('value');

				// SweetAlert 1.x confirmation
				swal({
					title: 'Are you sure?',
					text: 'Do you really want to delete this spot? All claimed spots will also be removed.',
					type: 'warning',
					showCancelButton: true,
					confirmButtonColor: '#d33',
					cancelButtonColor: '#3085d6',
					confirmButtonText: 'Yes, delete it!',
					cancelButtonText: 'No, cancel',
					closeOnConfirm: false, // Keep dialog open until confirmation action completes
					closeOnCancel: true
				}, function (isConfirm) {
					if (isConfirm) {
						// Call the AJAX function if confirmed
						deletePositionRecord(organizationEventPositionId);

						// Disable the button and update its appearance
						$thisButton.prop('disabled', true);
						$thisButton.removeClass('btn-danger');
						$thisButton.addClass('btn-default');
						var $prevButton = $thisButton.prev('.insert-btn');
						$prevButton.prop('disabled', true);
						$prevButton.addClass('btn-default');
						$thisButton.prop('value', 'Spot Deleted');

						// Show success message
						swal('Deleted!', 'The spot has been deleted.', 'success');
					} else {
						// Optional: Show cancellation message
						swal('Cancelled', 'The spot was not deleted.', 'error');
					}
				});
			});
		});

		function copyToClipboard(link) {
			// Create a temporary input to hold the link
			var tempInput = document.createElement("input");
			tempInput.value = link;
			document.body.appendChild(tempInput);
			tempInput.select();
			document.execCommand("copy");
			document.body.removeChild(tempInput);

			// Optional: Show a message or alert
			alert("Link copied to clipboard!");
		}

		function sendClick(object) {
			message = txtMessage.value;
			teamName = '<%=teamName%>';
			signedInUserFullName = '<%=signedInUserFullName%>';
			organizationId = '<%=organizationId%>';
			urlFriendlyName = '<%=urlFriendlyName%>';
			sendMessage(signedInUserFullName, organizationId, recipientsName, recipientsEmail, teamName, message, urlFriendlyName);
		}

		function btnClick(object) {
			txtMessage.value = "";
			divMessageSuccess.style.visibility = 'hidden';
			divMessageSuccess.hidden = true;

			divMessageTextBox.style.visibility = 'visible';

			btnSend.style.visibility = 'visible';
			divMessageTextBox.hidden = false;
			btnSend.hidden = false;

			divMessageError.style.visibility = 'hidden';
			divErrorMessage.style.visibility = 'hidden';
			divMessageError.hidden = true;
			divErrorMessage.hidden = true;

			recipientsName = object.getAttribute('data-name');
			recipientsEmail = object.getAttribute('data-email');
			messageModelTitle.innerHTML = "This will send " + recipientsName + " an email from the Stability platform.";

			return false;
		}

		function sendMessage(signedInUserFullName, organizationId, recipientsName, recipientsEmail, teamName, message, urlFriendlyName)
		{
			$.ajax
			(
				{
					type: "POST",
					url: "/V1/Handlers/MessageMember.ashx",
					data: JSON.stringify({ urlFriendlyName: urlFriendlyName, senderName: signedInUserFullName, organizationId: organizationId, recipientsName: recipientsName, recipientsEmail: recipientsEmail, teamName: teamName, message: message }),
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function (response) {
						//alert(divMessageSuccess);
						//alert(divTextBody);
						divMessageSuccess.style.visibility = 'visible';
						divMessageTextBox.style.visibility = 'hidden';
						btnSend.style.visibility = 'hidden';
						divMessageSuccess.hidden = false;
						divMessageTextBox.hidden = true;
						btnSend.hidden = true;
					},
					error: function (xhr, status, error) {
						alert(xhr.responseText);
						/*var err = eval("(" + xhr.responseText + ")");*/
						divMessageError.style.visibility = 'visible';
						divErrorMessage.style.visibility = 'visible';
						divMessageError.hidden = false;
						divErrorMessage.hidden = false;
						divErrorMessage.innerHTML += xhr.responseText;
					}
				}
			);
		}

		function deletePositionRecord(organizationEventPositionId) {
			$.ajax({
				type: "POST",
				url: "/V1/NonProfit/TeamRole.aspx/DeleteUserOrganizationEventPosition",
				data: JSON.stringify({ organizationEventPositionId: organizationEventPositionId }),
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function (response) {
					//alert(response.d); // Displays the response from the WebMethod
					toastr.success(response.d);
				},
				error: function (xhr, status, error) {
					console.error("Error: " + error);
				}
			});
		}

		function insertPositionRecord(organizationEventPositionId, organizationEventId) {
			$.ajax({
				type: "POST",
				url: "/V1/NonProfit/TeamRole.aspx/InsertUserOrganizationEventPosition",
				data: JSON.stringify({ organizationEventPositionId: organizationEventPositionId, organizationEventId: organizationEventId, userId: '<%=userId%>', organizationId: '<%=organizationId%>' }),
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function (response) {
					//alert(response.d); // Displays the response from the WebMethod
					toastr.success(response.d);
				},
				error: function (xhr, status, error) {
					console.error("Error: " + error);
				}
			});
		}

		toastr.options = {
			"debug": false,
			"newestOnTop": false,
			"positionClass": "toast-top-center",
			"closeButton": true,
			"toastClass": "animated fadeInDown",
		};
	</script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="row">
        <div class="col-md-3">
            <div class="hpanel panel-group">
                <div class="panel-body">
					<asp:HyperLink id="hypLogo" runat="server">
					<asp:Image runat="server" id="imgLogo" Width="200px"></asp:Image>
					</asp:HyperLink>
                    <div class="text-center text-muted font-bold">
						<asp:Label ID="lblProgramName" runat="server" Text="Team Training and Role Information"></asp:Label>
					</div>
                </div>
                <div class="panel-section">

                    <div class="input-group">
						<asp:HyperLink ID="hypProgramRoles" runat="server"></asp:HyperLink><br />
						<a href="/V1/NonProfit/TeamRoles.aspx?organizationId=<%=organizationId%>">All Team Roles</a>
                    </div>
                    <button type="button" data-toggle="collapse" data-target="#notes" class="btn-sm visible-xs visible-sm collapsed btn-default btn btn-block m-t-sm">
                        All Roles <i class="fa fa-angle-down"></i>
                    </button>
                </div>

                <div id="notes" class="collapse" style="max-height: 600px; overflow-y: auto;">
					<asp:Repeater ID="dlPositions" runat="server" OnItemDataBound="dlPositions_ItemDataBound">
						<ItemTemplate>
							<div class="panel-body note-link">
								<asp:HyperLink ID="hypRoles" runat="server">
									<h5 class="m-b-xs">
										<asp:Literal ID="litRoleName" runat="server"></asp:Literal>
										<i runat="server" id="iVideo" class="fa fa-youtube-play pull-right" visible="false" data-toggle="tooltip" data-placement="top" title="Has Training Video"></i>
										<i runat="server" id="iChecklist" class="fa fa-check-square pull-right" visible="false" data-toggle="tooltip" data-placement="top" title="Has Associated Checklist"></i>
									</h5>
									<small class="text-muted">
										<asp:Literal ID="litDeploymentStatus" runat="server"></asp:Literal>
									</small>
								</asp:HyperLink>
							</div>
						</ItemTemplate>
					</asp:Repeater>
                </div>
            </div>
        </div>

        <div class="col-md-9">
			<div class="btn-group" runat="server" id="divEditAdd" visible="false">
				<button class="btn btn-sm btn-default" runat="server" id="btnEdit"><i class='fa fa-edit'></i> Edit</button>
				<button class="btn btn-sm btn-default" runat="server" id="btnAddRole"><i class='fa fa-vcard'></i> Add Role</button>
			</div>
			<h2><asp:Literal ID="litRoleName" runat="server"></asp:Literal></h2>
			<asp:Literal ID="litPositionSummary" runat="server"></asp:Literal>
			<ul class="nav nav-tabs">
				<li class="active"><a data-toggle="tab" href="#tab-6">Openings</a></li>
				<li class=""><a data-toggle="tab" href="#tab-3">Training</a></li>
				<li class=""><a data-toggle="tab" href="#tab-1">Role Description</a></li>
				<li class=""><a data-toggle="tab" href="#tab-4">Checklist</a></li>
				<li class=""><a data-toggle="tab" href="#tab-2">Programs</a></li>
				<li class=""><a data-toggle="tab" href="#tab-5">History</a></li>
			</ul>
            <div class="tab-content">
				<div id="tab-6" class="tab-pane active">
					<div class="panel-body">
						<table id="tblPositions" class="footable table table-stripped toggle-arrow-tiny" data-page-size="50" data-filter=#filter>
							<thead>
								<tr>
									<th data-toggle="true">Position</th>
									<th data-hide="phone">Participants</th>
									<th></th>
								</tr>
							</thead>
							<tbody>
								<asp:Repeater ID="rptPositions" runat="server" OnItemDataBound="rptPositions_ItemDataBound">
									<ItemTemplate>
										<tr>
											<td style="line-height:1.5em;">
														
												<asp:Label CssClass="text-info font-bold" ID="lblPosition" runat="server"></asp:Label>
												<br />
												<asp:Label CssClass="text-info" Font-Size="Larger" ID="litDate" runat="server"></asp:Label>
												<br />
												<asp:Label CssClass="text-info" Font-Size="Larger" ID="lblTime" runat="server"></asp:Label>
											</td>
											<td>
												<asp:Literal ID="litParticipants" runat="server"></asp:Literal>
											</td>
											<td>
												<asp:Button ID="btnSignUp" runat="server"></asp:Button>
												<div class="text-muted small M-0">
													<asp:Literal ID="litRemainingPositions" runat="server"></asp:Literal>
												</div>
												<asp:Button ID="btnDeleteSpot" runat="server" Visible="false"></asp:Button>
												<asp:HyperLink ID="hypSignIn" runat="server" Visible="false"></asp:HyperLink>
											</td>
										</tr>
									</ItemTemplate>
								</asp:Repeater>
							</tbody>
						</table>
					</div>
				</div>
				<div id="tab-3" class="tab-pane">
					<div class="panel-body">
						<div class="hpanel" id="divTrainingVideo" runat="server" visible="false">
							<div class="panel-body">
								<div class="video-container">
									<iframe width="560" height="315" src="https://www.youtube.com/embed/<%=videoId%>"
										title="YouTube video player"
										frameborder="0"
										allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share"
										referrerpolicy="strict-origin-when-cross-origin"
										allowfullscreen></iframe>
								</div>
							</div>
							<hr />
						</div>
						<div class="hpanel">
						<button class="btn btn-success pull-right" onclick="printChecklist('divTraining')">Print Training</button>
						<br /><br />
							<div class="panel-body">
								<div id="divTraining">
									<h3><%=positionName%> Training</h3>
									<asp:Literal ID="litTrainingText" runat="server"></asp:Literal>
								</div>
							</div>
						</div>
					</div>
				</div>
				<div id="tab-1" class="tab-pane">
					<div class="hpanel">
						<div class="panel-body">
							<button class="btn btn-success pull-right" onclick="printChecklist('divDescription')">Print Description</button>
							<br />
							<div id="divDescription">
								<h3><%=positionName%> Description</h3>
								<div class="text-muted">
									<ul>
									<asp:Literal ID="litDeploymentStatus" runat="server"></asp:Literal>
									<asp:Literal ID="litRequiresTraininig" runat="server"></asp:Literal>
									<asp:Literal ID="litRequiresCertification" runat="server"></asp:Literal>
									<asp:Literal ID="litSharedOrTeam" runat="server"></asp:Literal>
									</ul>
								</div>
								<hr/>
								<div class="note-content">
									<asp:Literal ID="litRoleDescription" runat="server"></asp:Literal>
								</div>
							</div>
						</div>
					</div>
				</div>
				<div id="tab-2" class="tab-pane">
					<div class="panel-body">
						<div class="hpanel">
							<div class="panel-body">
								<div id="divPrograms">
									<h3><i><%=positionName%></i> Programs</h3>
									<asp:Repeater ID="ProgramRepeater" runat="server">
										<ItemTemplate>
											<tr>
												<td>
													<h5><%# Eval("ProgramName") %></h5>
													<%# Eval("ProgramDescription") %>
												</td>
											</tr>
										</ItemTemplate>
									</asp:Repeater>
								</div>
							</div>
						</div>
					</div>
				</div>
				<div id="tab-4" class="tab-pane">
					<div class="panel-body">
						<div>
							<button class="btn btn-success pull-right" onclick="printChecklist('divChecklist')">Print Checklist</button>
							<div class="modal fade" id="divChecklist" tabindex="-1" role="dialog" aria-hidden="true">
								<div class="modal-dialog">
									<div class="modal-content">
										<div class="color-line"></div>
										<div class="modal-header text-center">
											<h4 class="modal-title">
												<asp:Literal id="litChecklistPostionName" runat="server"></asp:Literal>
											</h4>
											<small class="font-bold">
												<asp:Literal id="litChecklistPositionSummary" runat="server"></asp:Literal>
											</small>
										</div>
										<div class="modal-body">
											<p>
												<asp:Literal id="litChecklistPrintable" runat="server"></asp:Literal>
											</p>
										</div>
									</div>
								</div>
							</div>
							<br />
							<asp:Literal ID="litChecklist" runat="server"></asp:Literal>
						</div>
					</div>
				</div>
				<div id="tab-5" class="tab-pane">
					<div class="hpanel">
						<div class="panel-body">
							<h6>Number of Days Volunteered</h6>
							<asp:Repeater ID="UserCountRepeater" runat="server">
								<ItemTemplate>
										<%# Eval("Firstname") %> <%# Eval("Lastname") %> - <strong><%# Eval("Count") %></strong>, 
								</ItemTemplate>
							</asp:Repeater>
							<div class="v-timeline vertical-container animate-panel"  data-child="vertical-timeline-block" data-delay="1">
								<asp:Repeater ID="rptEvent" runat="server">
									<ItemTemplate>
										<div class="vertical-timeline-block">
											<div class="vertical-timeline-icon navy-bg">
												<i class="fa fa-calendar"></i>
											</div>
											<div class="vertical-timeline-content">
												<div class="p-sm">
													<span class="vertical-date pull-right">
														<%# Eval("EventName") %>
													</span>
													<h2>
														<%# Eval("DeploymentDate") %>
													</h2>
													<p>
														<asp:Repeater ID="UserRepeater" runat="server" DataSource='<%# Eval("Users") %>'>
															<ItemTemplate>
																<div>
																	<a href="/V1/Member/Default.aspx?userid=<%# Eval("UserId") %>">
																		<%# Eval("Firstname") %> <%# Eval("Lastname") %>
																	</a>
																</div>
															</ItemTemplate>
														</asp:Repeater>
													</p>
												</div>
											</div>
										</div>
									</ItemTemplate>
								</asp:Repeater>
							</div>
						</div>
					</div>
				</div>
            </div>
        </div>
		
		<div class="modal fade" id="messageMemberModal" tabindex="-1" role="dialog" aria-hidden="true">
			<div class="modal-dialog">
				<div class="modal-content">
					<div class="color-line"></div>
					<div class="modal-header text-center">
						<h5 class="modal-title">Send a Message</h5>
						<div id="divMessageSuccess" class="alert alert-success text-uppercase">
							<i class="fa fa-envelope"></i> Your message has been sent.
						</div>
						<div id="divMessageError" class="alert alert-warning text-uppercase">
							<i class="fa fa-envelope"></i> 
							<div id="divErrorMessage"></div>
						</div>
					</div>
					<div class="modal-body" id="messageTextBox">
						<p>
							<div id="messageModelTitle"></div>
							<asp:TextBox TextMode="MultiLine" Width="100%" Rows="5" runat="server" ID="txtMessage"></asp:TextBox>
						</p>
					</div>
					<div class="modal-footer">
						<button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
						<button type="button" class="btn btn-primary" id="btnSend" onclick="return sendClick(this);">Send</button>
					</div>
				</div>
			</div>
		</div>
	</div>
	<script src="/Homer/vendor/sweetalert/lib/sweet-alert.min.js"></script>
</asp:Content>

