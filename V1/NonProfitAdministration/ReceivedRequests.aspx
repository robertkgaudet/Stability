<%@ Page Title="" Language="C#" AutoEventWireup="true" MasterPageFile="~/V1/MasterPages/Homer.master"
    CodeFile="ReceivedRequests.aspx.cs" Inherits="V1_NonProfit_ReceivedRequests" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>

<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script>
		//function confirmJoinTeam(event, senderId, organizationId) {
		//	event.preventDefault();
		//	swal({
		//		title: "Are you sure you want this user to join the team?",
		//		text: "",
		//		icon: "success", // Use "success" for SweetAlert 1.1.3
		//		showCancelButton: true, // Enables the cancel button
		//		confirmButtonText: "Yes, Join!", // Text for the confirm button
		//		cancelButtonText: "No" // Text for the cancel button
		//	}, function (isConfirm) { // Callback function for button click
		//		if (isConfirm) {
		//			// If "Yes, Join!" is clicked
		//			$.ajax({
		//				type: "POST",
		//				url: "ReceivedRequests.aspx/UpdateUserStatus",
		//				data: JSON.stringify({ senderId: senderId, organizationId: organizationId }),
		//				contentType: "application/json; charset=utf-8",
		//				dataType: "json",
		//				success: function (response) {
		//					swal("Success", response.d, "success", function () {
		//						const row = document.getElementById("row_" + senderId);
		//						if (row) {
		//							row.remove();
		//						} else {
		//							console.error("Row not found: row_" + senderId);
		//						}
		//					});
		//				},
		//				error: function (xhr, status, error) {
		//					console.error("Error:", error);
		//					swal("Error", "An error occurred while processing the request.", "error");
		//				}
		//			});
		//		} else {
		//			// If "No" is clicked, do nothing
		//		}
		//	});
		//}


		//function updateStatus(event, userId, organizationId, status, statusMessage) {
		//	event.preventDefault();
		//	swal({
		//		title: "Are you sure you want to '" + statusMessage  + "' this user?",
		//		text: "",
		//		icon: "warning",
		//		showCancelButton: true,
		//		confirmButtonText: "Yes, " + statusMessage + "!",
		//		cancelButtonText: "No",
		//		dangerMode: true
		//	}, function (isConfirm) {
		//		if (isConfirm) {
		//			$.ajax({
		//				type: "POST",
		//				url: "ReceivedRequests.aspx/UpdateUserStatus",
		//				data: JSON.stringify({
		//					userId: userId,
		//					organizationId: organizationId,
		//					status: status,
		//					reapplyDate: ''
		//				}),
		//				contentType: "application/json; charset=utf-8",
		//				dataType: "json",
		//				success: function (response) {
		//					swal({
		//						title: "User " + statusMessage,
		//						text: response.d,
		//						type: "success"
		//					}, function () {
		//						const row = document.getElementById("row_" + userId);
		//						if (row) {
		//							row.remove();
		//						} else {
		//							console.error("Row not found: row_" + userId);
		//						}
		//					});
		//				},
		//				error: function () {
		//					swal("Error", "Something went wrong while rejecting.", "error");
		//				}
		//			});
		//		}
		//	});
		//}

		//function confirmReject(event, senderId, organizationId) {
		//	event.preventDefault();
		//	swal({
		//		title: "Are you sure you want to reject this request?",
		//		text: "",
		//		icon: "warning",
		//		showCancelButton: true,
		//		confirmButtonText: "Yes, Reject!",
		//		cancelButtonText: "No",
		//		dangerMode: true
		//	}, function (isConfirm) {
		//		if (isConfirm) {
		//			$.ajax({
		//				type: "POST",
		//				url: "ReceivedRequests.aspx/UpdateUserStatus",
		//				data: JSON.stringify({ senderId: senderId, organizationId: organizationId }),
		//				contentType: "application/json; charset=utf-8",
		//				dataType: "json",
		//				success: function (response) {
		//					swal("Rejected", response.d, "success", function () {
		//						const row = document.getElementById("row_" + senderId);
		//						alert(row);
		//						if (row) {
		//							row.remove();
		//						} else {
		//							console.error("Row not found: row_" + senderId);
		//						}
		//					});
		//				},
		//				error: function () {
		//					swal("Error", "Something went wrong while rejecting.", "error");
		//				}
		//			});
		//		}
		//	});
		//}

		//function confirmBlock(event, senderId, organizationId) {
		//	event.preventDefault();
		//	swal({
		//		title: "Block User?",
		//		text: "Are you sure you want to block this user from joining the team?",
		//		icon: "warning",
		//		showCancelButton: true,
		//		confirmButtonText: "Yes, Block",
		//		cancelButtonText: "No",
		//		dangerMode: true
		//	}, function (isConfirm) {
		//		if (isConfirm) {
		//			$.ajax({
		//				type: "POST",
		//				url: "ReceivedRequests.aspx/UpdateUserStatus",
		//				data: JSON.stringify({ senderId: senderId, organizationId: organizationId }),
		//				contentType: "application/json; charset=utf-8",
		//				dataType: "json",
		//				success: function (response) {
		//					swal("Blocked", response.d, "success", function () {
		//						const row = document.getElementById("row_" + senderId);
		//						if (row) {
		//							row.remove();
		//						} else {
		//							console.error("Row not found: row_" + senderId);
		//						}
		//					});
		//				},
		//				error: function () {
		//					swal("Error", "Something went wrong while blocking.", "error");
		//				}
		//			});
		//		}
		//	});
		//}

		function updateStatus(event, userId, organizationId, status, statusMessage) {
			event.preventDefault();

			Swal.fire({
				title: "Are you sure you want to '" + statusMessage + "' this user?",
				icon: "warning",
				showCancelButton: true,
				confirmButtonText: "Yes, " + statusMessage + "!",
				cancelButtonText: "No",
				confirmButtonColor: "#d33"
			}).then((result) => {
				if (result.isConfirmed) {
					$.ajax({
						type: "POST",
						url: "ReceivedRequests.aspx/UpdateUserStatus",
						data: JSON.stringify({
							userId: userId,
							organizationId: organizationId,
							status: status,
							reapplyDate: ''
						}),
						contentType: "application/json; charset=utf-8",
						dataType: "json",
						success: function (response) {
							Swal.fire({
								title: "User " + statusMessage,
								text: response.d,
								icon: "success"
							}).then(() => {
								const row = document.getElementById("row_" + userId);
								if (row) {
									row.remove();
								} else {
									console.error("Row not found: row_" + userId);
								}
							});
						},
						error: function () {
							Swal.fire("Error", "Something went wrong while rejecting.", "error");
						}
					});
				}
			});
		}

		function confirmDeny(event, userId, organizationId) {
			event.preventDefault();

			Swal.fire({
				title: "Deny Request",
				text: "Are you sure you want to deny this request? Please select a reapply date:",
				input: "date",
				showCancelButton: true,
				confirmButtonText: "Yes",
				cancelButtonText: "Cancel",
				icon: "warning"
			}).then((result) => {
				if (result.isConfirmed) {
					const inputDate = result.value;
					let isValidDate = !isNaN(Date.parse(inputDate));

					if (!isValidDate) {
						Swal.fire("Invalid Date", "Please enter a valid date.", "error");
						return;
					}

					$.ajax({
						type: "POST",
						url: "ReceivedRequests.aspx/UpdateUserStatus",
						data: JSON.stringify({
							userId: userId,
							organizationId: organizationId,
							status: '4',
							reapplyDate: inputDate
						}),
						contentType: "application/json; charset=utf-8",
						dataType: "json",
						success: function (response) {
							Swal.fire("Denied", response.d, "success").then(() => {
								const row = document.getElementById("row_" + userId);
								if (row) {
									row.remove();
								} else {
									console.error("Row not found: row_" + userId);
								}
							});
						},
						error: function () {
							Swal.fire("Error", "Something went wrong while denying.", "error");
						}
					});
				} else if (result.dismiss === Swal.DismissReason.cancel) {
					// Optional: handle cancellation
				}
			});
		}


	</script>
	<style>

		/* Custom SweetAlert2 Theme for Stability.org */
.swal2-popup {
	font-family: 'Helvetica Neue', 'Segoe UI', sans-serif;
	border-radius: 12px;
	padding: 2rem;
	width: 100%;
	max-width: 500px;
	box-shadow: 0 8px 32px rgba(0, 0, 0, 0.2);
}

.swal2-title {
	font-size: 1.8rem;
	color: #12355b; /* deep navy */
	font-weight: 700;
}

.swal2-html-container {
	font-size: 1.2rem;
	color: #1d2d44;
}

.swal2-input {
	font-size: 1.1rem;
	padding: 0.75rem;
	border-radius: 6px;
	border: 1px solid #ccc;
}

.swal2-confirm,
.swal2-cancel {
	font-size: 1.1rem !important;
	padding: 0.75rem 1.5rem !important;
	border-radius: 8px !important;
	font-weight: 600;
}

.swal2-confirm {
	background-color: #1565c0 !important; /* vibrant blue */
	color: #fff !important;
}

.swal2-cancel {
	background-color: #e0e0e0 !important;
	color: #333 !important;
}

.swal2-styled:focus {
	box-shadow: 0 0 0 3px rgba(21, 101, 192, 0.3) !important;
}
	</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <table class="table table-bordered">
        <thead>
            <tr>
                <th>User Details</th>
                <th text-align: center;">Actions</th>
            </tr>
        </thead>
        <tbody>
            <asp:Repeater ID="rptRequests" runat="server" OnItemDataBound="rptRequests_ItemDataBound">
                <ItemTemplate>
                    <tr id="row_<%# Eval("UserId") %>" data-userid="<%# Eval("UserId") %>">
                        <td>
							<asp:HyperLink ID="hypUser" runat="server" Target="_blank"></asp:HyperLink>
                        </td>
                        <td style="text-align: center;">
                            <button type="button" class="btn btn-success"
                                onclick="updateStatus(event, '<%# Eval("UserId") %>', '<%= _organizationId %>', '1', 'Accept')">
                                Accept
                            </button>
                            <button type="button" class="btn btn-danger"
                                onclick="updateStatus(event, '<%# Eval("UserId") %>', '<%= _organizationId %>', '2', 'Reject')">
                                Reject
                            </button>
                            <button type="button" class="btn btn-warning"
                                onclick="updateStatus(event, '<%# Eval("UserId") %>', '<%= _organizationId %>', '5', 'Block')">
                                Block
                            </button>
                            <button type="button" class="btn btn-secondary"
                                onclick="confirmDeny(event, '<%# Eval("UserId") %>', '<%= _organizationId %>')">
                                Deny
                            </button>
                        </td>

                    </tr>
                </ItemTemplate>
            </asp:Repeater>
        </tbody>
    </table>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>

