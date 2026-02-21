<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true" CodeFile="VolunteerOpenings.aspx.cs" Inherits="V1_NonProfit_VolunteerOpenings" %>
<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	<script src="https://cdnjs.cloudflare.com/ajax/libs/masonry/4.2.2/masonry.pkgd.min.js"></script>
		<script>
			$(document).ready(function () {
				$('.masonry-grid').masonry({
					itemSelector: '.masonry-item',
					columnWidth: '.masonry-item',
					percentPosition: true
				});
			});
	</script>
	<style>
		/* Masonry grid container */
		.masonry-grid {
			max-width: 100%; /* Ensure the grid does not exceed the parent's width */
			width: 100%; /* Set the grid's width to fully utilize the parent's width */
			margin: 0 auto; /* Center the grid horizontally within the parent */
			display: flex; /* Use flexbox for alignment */
			flex-wrap: wrap; /* Allow items to wrap to the next row */
			gap: 20px; /* Add consistent spacing between items */
			box-sizing: border-box; /* Include padding and border in width calculations */
		}
		/* Masonry items */
		.masonry-item {
			margin: 10px; /* Adjust spacing between items */
			width: calc(50% - 20px); /* 3 items across on large screens */
			cursor: pointer; /* Change cursor to pointer */
			text-decoration: none; /* Remove underline */
			transition: transform 0.3s ease, box-shadow 0.3s ease; /* Smooth hover effect */
			position: relative; /* Ensure the item is positioned for pseudo-elements */
			z-index: 0; /* Set default stacking context */
		}

		/* Hover effect: rocking */
		.masonry-item:hover {
			transform: scale(1.05); /* Extrude effect */
			animation: rocking 1.5s infinite ease-in-out; /* Apply rocking animation */
			box-shadow: 0 10px 20px rgba(0, 0, 0, 0.3); /* Add shadow for depth */
			z-index: 1; /* Bring the hovered item to the front */
		}

		/* Rocking animation */
		@keyframes rocking {
			0% {
				transform: rotate(0deg); /* Start at neutral position */
			}
			25% {
				transform: rotate(2deg); /* Slight tilt to the right */
			}
			50% {
				transform: rotate(0deg); /* Back to neutral */
			}
			75% {
				transform: rotate(-2deg); /* Slight tilt to the left */
			}
			100% {
				transform: rotate(0deg); /* Back to neutral */
			}
		}
		



		@media (max-width: 1166px) {
			.masonry-item {
				width: calc(100% - 20px); /* 1 items across on small screens */
			}
		}
		@media (max-width: 767px) {
			.masonry-item {
				width: calc(100% - 20px); /* 1 items across on small screens */
			}
		}

		/* Make masonry-item clickable */
		.masonry-item {
			cursor: pointer; /* Change cursor to pointer */
			text-decoration: none; /* Remove underline */
			transition: transform 0.3s ease, box-shadow 0.3s ease; /* Smooth hover effect */
		}
		
		.team-member {
			position: relative;
			height: 200px; /* Adjust height as needed */
			background-repeat: no-repeat;
			background-size: cover;
			background-position: center top;
			border-radius: 10px;
			overflow: hidden;
		}

		.team-member .overlay {
			position: absolute;
			bottom: 0;
			left: 0;
			right: 0;
			background: rgba(0, 0, 0, 0.5); /* Add a semi-transparent overlay */
			color: white;
			padding: 10px;
			text-align: center;
		}
		.overlay {
			position: absolute;
			bottom: 0;
			left: 0;
			right: 0;
			background: rgba(0, 0, 0, 0.7); /* Dark semi-transparent background */
			color: white;
			padding: 15px;
			text-align: left; /* Align text to the left for readability */
			border-radius: 0 0 10px 10px; /* Match the card's rounded corners */
		}

		.overlay-title {
			font-size: 2.0rem;
			font-weight: bold;
			margin: 0 0 10px 0; /* Add spacing below the title */
			color: white;
		}

		.overlay-subtitle {
			font-size: 1.2rem;
			font-weight: 600;
			margin: 0 0 15px 0; /* Add spacing below the subtitle */
			color: white;
		}

		.overlay-details p {
			margin: 1px 0; /* Add spacing between details */
			font-size: 0.9rem; /* Slightly smaller font for details */
		}

		.overlay-details strong {
			color: #f0ad4e; /* Highlight labels with a contrasting color */
		}

		 .no-openings-message {
			 text-align: center;
			 font-size: 1.2rem;
			 color: #666;
			margin: 20px 0;
		 }
		 .logo-overlay {
				position: absolute;
				bottom: 10px; /* Adjust as needed */
				left: 10px; /* Adjust as needed */
				z-index: 2; /* Ensure it appears above other elements */
		}

		.logo-square {
			width: 30px; /* Adjust size as needed */
			height: 30px; /* Adjust size as needed */
			border-radius: 5px; /* Optional: Add rounded corners */
			box-shadow: 0 2px 4px rgba(0, 0, 0, 0.4); /* Optional: Add a subtle shadow */
		}
	</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	
				<uc1:TeamHeader runat="server" ID="ucTeamHeader" />
					<asp:HyperLink ID="hypOpeningsByDate" runat="server" CssClass="btn btn-success pull-right" Text="Openings Sorted by Date">
					</asp:HyperLink>

					<h2>Volunteer Opportunities
						<br /><small style="font-size:14px;">Choose a role to see the dates, get trained and volunteer!</small>
					</h2>

					<!-- SPEICIFIC VOLUNTEER OPENINGS AREA START -->
					<i id="VolunteerOpenings"></i>
					<div class="our-team grey-bg section-padding" id="divSpecificVolunteerOpenings" runat="server">
							<div class="row">
								<div class="col-md-12">
									<div class="masonry-grid">
										<asp:Repeater ID="rptSpecificVolunteerOpenings" runat="server" OnItemDataBound="rptSpecificVolunteerOpenings_ItemDataBound">
											<ItemTemplate>
												<!-- Team Member -->
												<asp:HyperLink ID="hypMasonryItem" runat="server" CssClass="masonry-item rounded-shadow" Target="_blank">
													<div class="team-member rounded-shadow" style="background-image: url('<%# DataBinder.Eval(Container.DataItem, "PhotoFilename") %>'); background-size: cover; background-position: center top;">
														<div class="overlay">
															<h3 class="overlay-title">
																<asp:Literal ID="litPositionName" runat="server" />
															</h3>
															<h4 class="overlay-subtitle">
																<asp:Literal ID="litDeploymentName" runat="server" />
															</h4>
															<div class="overlay-details">
																<p>
																	<strong>Days:</strong> <asp:Literal ID="litNumberOfOpenings" runat="server" />
																</p>
																<p>
																	<strong>Certification:</strong> <asp:Literal ID="litRequiresCertification" runat="server" />
																</p>
																<p>
																	<strong>Deployment:</strong> <asp:Literal ID="litRequiresDeployment" runat="server" />
																</p>
															</div>
														</div>
														<!-- LogoSquare Overlay -->
														<div class="logo-overlay">
															<asp:Image ID="imgLogoSquare" runat="server" CssClass="logo-square" ImageUrl='<%# DataBinder.Eval(Container.DataItem, "LogoSquare") %>' />
														</div>
													</div>
												</asp:HyperLink>
											</ItemTemplate>
										</asp:Repeater>
										<asp:PlaceHolder ID="phNoOpeningsMessage" runat="server" Visible="false">
											<div class="no-openings-message">
												<p>No openings at this time. Please check back later!</p>
											</div>
										</asp:PlaceHolder>
									</div>
								</div>
							</div>
						</div> 
					<!-- SPEICIFIC VOLUNTEER OPENINGS AREA END -->
				<uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>