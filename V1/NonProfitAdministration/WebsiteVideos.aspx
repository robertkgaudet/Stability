<%@ Page Title="" Language="C#" EnableEventValidation="false" ValidateRequest="false" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true"  CodeFile="WebsiteVideos.aspx.cs" Inherits="V1_NonProfit_WebsiteVideos" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">

		$(document).ready(function () {
			$('input[type="checkbox"]').each(function () {
				$(this).addClass("i-checks");
			});

			const organizationId = '<%=organizationId%>'; //Pass the program ID to the front-end.


			// Initial load
			loadVideoLinks();

			// Load video links
			function loadVideoLinks() {
				$.ajax({
					url: '/V1/Handlers/VideoWebsiteHandler.ashx',
					type: 'GET',
					data: { organizationId: organizationId },
					success: function (data) {
						const links = data;
						const list = $('#videoLinksList');
						list.empty(); // Clear existing links
						links.forEach(function (link) {

							list.append(
								'<li class="list-group-item" data-id="' + link.VideoLinkId + '">' +
								'<a href="' + link.URL + '" target="_blank">' + link.Title + '</a>' +
								'<p>' + link.Description + '</p>' + // Display the description
								'<button class="btn btn-danger btn-sm float-end delete-link m-l-lg" type="button">Delete</button>' +
								'</li>'
							);
						});
					},
					error: function () {
						alert("Failed to load video links.");
					}
				});
			}

			// Add new video link
			$('#addVideoLink').click(function () {
				const url = $('#txtVideoLink').val();
				const title = $('#txtTitle').val();
				const description = $('#txtDescription').val(); // Get the description

				if (!url) {
					alert('Please enter a valid URL.');
					return;
				}

				$.ajax({
					url: '/V1/Handlers/VideoWebsiteHandler.ashx',
					type: 'POST',
					data: {
						organizationId: organizationId,
						url: url,
						title: title,
						description: description // Include the description
					},
					success: function (response) {
						const link = response; // Parse the response for the new link
						$('#videoLinksList').prepend(
							'<li class="list-group-item" data-id="' + link.VideoLinkId + '">' +
							'<a href="' + link.URL + '" target="_blank">' + link.Title + '</a>' +
							'<p>' + link.Description + '</p>' + // Display the description
							'<button class="btn btn-danger btn-sm float-end delete-link m-l-lg" type="button">Delete</button>' +
							'</li>'
						);
						$('#txtTitle').val(''); // Clear the title field
						$('#txtVideoLink').val(''); // Clear the URL field
						$('#txtDescription').val(''); // Clear the description field
					},
					error: function () {
						alert('Failed to add the video link.');
					}
				});
			});

			// Delete video link
			$(document).on('click', '.delete-link', function (event) {
				const linkId = $(this).closest('li').data('id');
				console.log("Attempting to delete VideoLinkId:", linkId);

				// SweetAlert confirmation
				Swal.fire({
					title: 'Are you sure?',
					text: "This action will permanently delete the video link.",
					icon: 'warning',
					showCancelButton: true,
					confirmButtonColor: '#d33',
					cancelButtonColor: '#3085d6',
					confirmButtonText: 'Yes, delete it!',
					cancelButtonText: 'Cancel'
				}).then((result) => {
					if (result.isConfirmed) {
						// Proceed with the AJAX call if confirmed
						$.ajax({
							url: '/V1/Handlers/VideoWebsiteHandler.ashx',
							type: 'POST',
							data: { videoLinkId: linkId, method: 'DELETE' },
							success: function () {
								console.log("Deleted successfully.");
								Swal.fire(
									'Deleted!',
									'The video link has been deleted.',
									'success'
								);
								loadVideoLinks();
							},
							error: function (xhr, status, error) {
								console.error("Error deleting video link:", xhr.responseText, status, error);
								Swal.fire(
									'Error!',
									'Failed to delete the video link. Please try again.',
									'error'
								);
							}
						});
					}
				});
			});
		});
</script>
	<style>
    #txtDescription {
        height: auto !important; /* Allow the height to adjust based on rows */
        min-height: calc(1.5em * 4 + 0.75rem + 2px); /* Ensure it shows 4 rows */
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
            <h3 class="m-b-none"><i class="fa fa-archive"></i> Website Videos </h3>
            <small class="text-muted">Videos added here will appear in a carousel on your website homepage.</small>
        </div>
    </div>
    <div class="panel-body">
        <div class="form-group">

			<label class="col-sm-2 control-label">Website Video Links</label>
			<div class="col-xs-12 col-md-6">

				<div id="videoLinksContainer" class="video-links-container">
					<ul id="videoLinksList" class="list-group">
						<!-- Video links will be dynamically loaded here -->
					</ul>
					<div class="input-group mb-3">
						<input type="text" id="txtTitle" class="form-control" placeholder="Enter Video Title">
						<input type="text" id="txtVideoLink" class="form-control" placeholder="Enter Video URL">
						<textarea id="txtDescription" rows="5" class="form-control" placeholder="Enter Video Description"></textarea>
						<button id="addVideoLink" class="btn btn-primary pull-right m-t-md" type="button">Add Video Link</button>
					</div>
				</div>

			</div>
        </div>
    </div>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>