<%@ Page Title="" Language="C#" MasterPageFile="~/site/MasterPages/Default.master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="site_Default" %>
<%@ MasterType VirtualPath="~/site/MasterPages/Default.master"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 <script src="https://cdnjs.cloudflare.com/ajax/libs/masonry/4.2.2/masonry.pkgd.min.js"></script>
    <!-- Leaflet CSS and JS -->
    <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
    <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
	<script>

		$(document).ready(function () {
			$("#<%=btnSubmit.ClientID%>").attr("disabled", true);
			$("#<%=txtCountyState.ClientID%>").select2({
				placeholder: "Search by county...",
				minimumInputLength: 2,
				ajax: {
					url: "https://www.stability.org/V1/Handlers/CountySearchHandler.ashx",
					dataType: 'json',
					data: function (term) {
						return {
							q: term, // Search term
							stateCode: "FL", // Static state code for Florida
							organizationId: "<%=organizationId%>" // Search term
						};
					},
					results: function (data) {
						return { results: data }; // Map the returned data to Select2 format
					}
				},
				formatResult: function (item) {
					return item.text; // Display the county and state combination
				},
				formatSelection: function (item) {
					// Save county/state names to hidden fields
					$("#<%= hfCountyName.ClientID %>").val(item.county);
					$("#<%= hfStateName.ClientID %>").val(item.state);
					$("#<%= hfReturnedOrganizationId.ClientID %>").val(item.returnedOrganizationId);
					$("#divReturnedOrganizationName").html("Join " + item.returnedOrganizationName + " By Clicking Below.");
					$("#<%= btnSubmit.ClientID %>").val("Join " + item.returnedOrganizationName + " in " + item.county + " County");

					if (item.county && item.state) {
						$("#<%= btnSubmit.ClientID %>").prop("disabled", false);
					}

					return item.text; // Display the selected county and state
				}
			});

			$('.masonry-grid').masonry({
				itemSelector: '.masonry-item',
				columnWidth: '.masonry-item',
				percentPosition: true
			});

			$(".partner-wrap").owlCarousel({
				items: 1, // Number of items to display
				loop: true, // Enable looping
				autoplay: true, // Enable autoplay
				autoplayTimeout: 5000, // Autoplay interval (5 seconds)
				autoplayHoverPause: true, // Pause on hover
				nav: true, // Enable navigation arrows
				dots: true // Enable dots for navigation
			});
		});

		document.addEventListener("DOMContentLoaded", function () {
			// Initialize Owl Carousel
			const slider = $(".owl-carousel").owlCarousel({
				items: 1, // Number of items to display
				loop: true, // Enable looping
				autoplay: false, // Enable autoplay
				autoplayTimeout: 5000, // Autoplay interval (5 seconds)
				autoplayHoverPause: true, // Pause on hover
			});
		});
		</script>
	<% if (showDeploymentMap) { %>
		<script>

		function initGoogleMap() {
			// Retry mechanism to ensure the element is available
			const retryInterval = setInterval(() => {
				const mapDiv = document.getElementById("google-map");
				if (mapDiv) {
					clearInterval(retryInterval); // Stop retrying once the element is found

					// Create the map
					const map = new google.maps.Map(mapDiv, {
						center: { lat: 32.7765, lng: -83.5002 }, // Center on southeastern US
						zoom: 6, // Adjust zoom level for a broader view
						disableDefaultUI: true, // Disable all default UI controls
						fullscreenControl: false, // Disable fullscreen control
						mapTypeControl: false, // Disable map type control
						streetViewControl: false, // Disable street view control
					});
				} else {
					console.error("Error: Element with ID 'google-map' not found in the DOM.");
				}
			}, 100); // Retry every 100ms
		}

	</script>

	<script src="https://maps.googleapis.com/maps/api/js?key=<%=mapApiKey%>&callback=initGoogleMap&loading=async" async defer></script>
	<% } %>
	<style>
		/* Masonry grid container */
		.masonry-grid {
			margin: -10px; /* Adjust spacing between items */
		}

		/* Masonry items */
		.masonry-item {
			margin: 10px; /* Adjust spacing between items */
			width: calc(16.6667% - 20px); /* 6 items across on large screens */
		}

		/* Make masonry-item clickable */
		.masonry-item {
			cursor: pointer; /* Change cursor to pointer */
			text-decoration: none; /* Remove underline */
			transition: transform 0.3s ease, box-shadow 0.3s ease; /* Smooth hover effect */
		}

		/* Hover effect */
		.team-member:hover {
			transform: scale(1.05); /* Slightly enlarge the item */
			box-shadow: 0 8px 12px rgba(0, 0, 0, 0.2); /* Add shadow on hover */
		}

		/* Team member styling */
		.team-member {
			display: flex;
			flex-direction: column;
			justify-content: space-between;
			height: 220px; /* Fixed height for all items */
			padding: 15px;
			background-color: #fff;
			border-radius: 10px;
			box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
		}

		/* Circular image styling */
		.circle-image {
			width: 50px;
			height: 50px;
			border-radius: 50%;
			object-fit: cover;
			display: block;
			margin: 0 auto;
		}

		/* Center text under the image */
		.member-detail {
			text-align: center;
		}

		.member-name {
			font-size: 1.2rem;
			font-weight: bold;
			margin-top: 10px;
		}

		.member-title {
			font-size: 1rem;
			color: #666;
			margin-top: 5px;
		}

		/* Roles section styling */
		.member-roles {
			font-size: 0.85rem; /* Smaller text */
			margin-top: -30px; /* Add spacing */
			text-align: center; /* Center align */
			color: #6c757d; /* Subtle muted color */
		}
		/* Ensure each role name does not wrap */
		.role {
			white-space: nowrap; /* Prevent word wrapping for individual roles */
		}
		/* Slight green background for Team Owner */
		.team-owner .team-member {
			background-color: #e8f5e9; /* Light green */
			border: 1px solid #a5d6a7; /* Slightly darker green border */
		}

		/* Ensure Volunteer Coordinator styling takes precedence over Team Admin */
		.volunteer-coordinator .team-member {
			background-color: #f3e5f5; /* Light purple */
			border: 1px solid #d1c4e9; /* Slightly darker purple border */
		}

		/* Ensure Team Admin styling takes precedence unless overridden by Volunteer Coordinator or Team Owner */
		.team-administrator .team-member {
			background-color: #e3f2fd; /* Light cobaltblue */
			border: 1px solid #90caf9; /* Slightly darker cobaltblue border */
		}

		 /*Role-specific colors */
		.team-owner-legend {
			background-color: #e8f5e9;/*  Light green */
			border-color: #a5d6a7;/*  Slightly darker green border */
		}

		.volunteer-coordinator-legend {
			background-color: #f3e5f5;/*  Light purple */
			border-color: #d1c4e9;/*  Slightly darker purple border */
		}

		.team-administrator-legend {
			background-color: #e3f2fd;/*  Light cobaltblue */
			border-color: #90caf9; /* Slightly darker cobaltblue border */
		}
		/* Legend container styling */
		.team-legend {
			display: flex;
			justify-content: center; /* Center the legend */
			flex-wrap: wrap; /* Allow items to wrap if needed */
			margin-bottom: 20px; /* Add spacing below the legend */
			padding: 10px;
		}

		/* Individual legend item styling */
		.legend-item {
			display: flex;
			align-items: center;
			margin: 10px; /* Add spacing between items */
			padding: 15px; /* Increase padding for better spacing */
			border-radius: 5px; /* Rounded corners */
			border: 1px solid; /* Border color will match the role */
			flex-direction: column; /* Stack title and description vertically */
			text-align: center; /* Center-align text */
		}

		/* Color indicator styling */
		.legend-color {
			width: 30px; /* Larger color indicator */
			height: 30px;
			border-radius: 50%; /* Circular color indicator */
			margin-bottom: 10px; /* Spacing below the color */
		}

		/* Title styling */
		.legend-title {
			font-size: 1.5rem; /* Larger font size for title */
			color: #333; /* Dark text for readability */
		}

		/* Description styling */
		.legend-description {
			font-size: 1.5rem; /* Larger font size for description */
			color: #555; /* Slightly muted text for description */
		}
		/* Responsive layout */
		@media (max-width: 1199px) {
			.masonry-item {
				width: calc(33.3333% - 20px); /* 3 items across on medium screens */
			}
		}

		@media (max-width: 767px) {
			.masonry-item {
				width: calc(50% - 20px); /* 2 items across on small screens */
			}
		}

		/* Testimonial area styling */
		.testimonial-area {
			position: relative; /* Ensure content is positioned relative to the map */
			overflow: hidden; /* Prevent content overflow */
		}

		/* Google Map */
		#google-map {
			position: absolute;
			top: 0;
			left: 0;
			width: 100%;
			height: 100%;
			z-index: 1; /* Place map behind content */
			display: block; /* Ensure map is visible */
		}

		/* Red Overlay */
		.map-overlay {
			position: absolute;
			top: 0;
			left: 0;
			width: 100%;
			height: 100%;
			background-color: rgba(255, 0, 0, 0.5); /* Red with 50% opacity */
			z-index: 2; /* Place overlay above map but behind content */
		}

		/* Content inside testimonial */
		.testimonial-area .container {
			position: relative;
			z-index: 3; /* Ensure content is above the map and overlay */
		}

		/* Buttons container */
		.quote-buttons {
			margin-top: 15px;
			text-align: center; /* Center-align buttons */
			z-index: 500; /* Ensure content is above the map and overlay */
		}

		.btn-volunteer, .btn-donate {
			background-color: white !important; /* Force white background */
			color: #dc3545; /* Red text */
			padding: 10px 20px;
			border-radius: 25px; /* Rounded edges */
			border: 2px solid #dc3545; /* Red border */
			text-decoration: none;
			font-size:20px;
			display: inline-block;
			transition: background-color 0.3s ease, color 0.3s ease;
			z-index: 6; /* Ensure content is above the map and overlay */
		}

		.btn-volunteer:hover, .btn-donate:hover {
			background-color: #dc3545 !important; /* Red background on hover */
			color: white !important; /* White text on hover */
		}

		.background-with-overlay {
			position: relative;
			background-image: url('https://www.stability.org/V1/Images/hurricane_debby_background.jpg');
			background-size: cover;
			background-position: center;
			color: white;
		}

		.background-with-overlay::before {
			content: "";
			position: absolute;
			top: 0; left: 0; right: 0; bottom: 0;
			background-color: rgba(0, 71, 171, 0.4); /* Cobalt Blue at 40% opacity */
			z-index: 1;
		}

		.background-with-overlay > * {
			position: relative;
			z-index: 2;
		}
		.row-adjustment{
			margin-top:-10px !important;
		}
		.sectino-intro
		{
			max-width:700px !important;
		}
/*		.about-area
		{height:500px !important;}*/
		.row::after {
			content: "";
			display: table;
			clear: both;
		}

		.slide-caption {
			text-align: center;
			margin-top: 10px;
			padding: 10px;
			border-radius: 5px;
			/* Removed transition property */
		}

		.slide-caption h1 {
			font-size: 1.5rem;
			margin: 0;
		}

		.slide-caption p {
			font-size: 1rem;
			margin: 5px 0 0;
		}

		.single-slide iframe {
			position: relative;
			z-index: 2;
		}
		.home3-overly {
			position: relative;
			background-size: cover;
			z-index: 1;
			overflow: hidden;
		}
		.member-name-large {
			font-size: 130%; /* Increase font size by 50% */
		}
		.quote-thumb:hover
		{
			cursor:pointer;
		}
		.owl-prev, .owl-next {
			background-color: white !important; /* Set the background color to white */
			color: black !important; /* Set the text/icon color to black for contrast */
			border: 1px solid #ccc; /* Optional: Add a border for better visibility */
			border-radius: 50% !important; /* Make the buttons circular */
			width: 50px !important; /* Set a fixed width */
			height: 50px !important; /* Set a fixed height */
			align-items: center !important; /* Vertically center the content */
			justify-content: center !important; /* Horizontally center the content */
			box-shadow: 0 2px 5px rgba(0, 0, 0, 0.2) !important; /* Optional: Add a subtle shadow */
			cursor: pointer; /* Change the cursor to a pointer */
			transition: background-color 0.3s ease, color 0.3s ease; /* Smooth hover effect */
		}
		.owl-prev span, .owl-next span {
			position: relative; /* Position relative to the button */
			top: 20px; /* Drop the text 20px */
		}
		.owl-prev:hover, .owl-next:hover {
			background-color: #f0f0f0 !important; /* Light gray background on hover */
			color: #333 !important; /* Darker text/icon color on hover */
		}



		.footer-affiliate-links {
			display: flex;
			justify-content: space-between;
			align-items: center;
			background-color: red;
			color: white;
			padding: 10px;
			border-top: 1px solid #fff;
			width: 100%; /* Ensures it fits within the container */
			box-sizing: border-box; /* Includes padding in the width calculation */
		}

		.footer-affiliate-link {
			flex: 1;
			text-align: center;
			text-decoration: none;
			color: white;
			font-weight: bold;
			transition: transform 0.2s ease-in-out;
			margin: 0 5px; /* Adds spacing between the links */
		}

		.footer-affiliate-link:hover {
			transform: scale(1.1);
			text-decoration: underline;
		}

		.team-member {
			position: relative;
			height: 220px; /* Adjust height as needed */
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
		
		/* Ensure masonry grid uses the larger card height (last rule to guarantee precedence) */
		.masonry-grid .team-member {
			height: 220px !important;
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
		.specific-volunteer-openings-grid .masonry-item {
			width: calc(33.3333% - 20px); /* 3 items across on large screens */
		}

		@media (max-width: 1199px) {
			.specific-volunteer-openings-grid .masonry-item {
				width: calc(50% - 20px); /* 2 items across on medium screens */
			}
		}

		@media (max-width: 767px) {
			.specific-volunteer-openings-grid .masonry-item {
				width: calc(100% - 20px); /* 1 item across on small screens */
			}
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




<asp:Content ID="contentImpact" runat="server" ContentPlaceHolderID="cphImpact">
        <!-- PURE FUN AREA START -->
        <section class="home3-fun section-padding">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="sectino-intro">
                            <h2 class="section-heading">OUR IMPACT BY THE NUMBERS</h2>
                            <p>No request for us is ever too small. We find countless creative ways to help a community in crisis. Here is the result our impact on the community.</p>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="p-fun-wrap">
                            <div class="single-fun">
                                <i class="fa fa-heart"></i>
                                <h5>Volunteer Hours</h5>
                                <span class="counter">
									<asp:Literal ID="litVolunteerHours" runat="server"></asp:Literal>
                                </span>
                            </div>
                            <div class="single-fun">
                                <i class="fa fa-users"></i>
                                <h5>Total Volunteers</h5>
                                <span class="counter">
									<asp:Literal ID="litTotalVolunteers" runat="server"></asp:Literal>
                                </span>
                            </div>
                            <div class="single-fun">
                                <i class="fa fa-money"></i>
                                <h5>Volunteer Financial Impact</h5>
                                <span class="">
									<asp:Literal ID="litVolunteerFinancialImpact" runat="server"></asp:Literal>
                                </span>
                            </div>
                            <div class="single-fun">
                                <i class="fa fa-street-view"></i>
                                <h5>Total Deployments</h5>
                                <span class="counter">
									<asp:Literal ID="litTotalDeployments" runat="server"></asp:Literal>
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
        <!-- PURE FUN AREA END -->
</asp:Content>



<asp:Content ID="content4" ContentPlaceHolderID="chpSpecificVolunteerOpenings" runat="server">
	<!-- SPEICIFIC VOLUNTEER OPENINGS AREA START -->
	<i id="VolunteerOpenings"></i>
    <div class="our-team grey-bg section-padding" id="divSpecificVolunteerOpenings" runat="server">
        <div class="container">
            <div class="row row-adjustment">
                <div class="col-md-12">
                    <div class="sectino-intro">
                        <h2 class="section-heading"><%=organizationName%> Openings</h2>
                        <p>Choose a role to see the dates, get trained and volunteer!</p>
                    </div>
                </div>
            </div>
			<div class="masonry-grid specific-volunteer-openings-grid">
				<asp:Repeater ID="rptSpecificVolunteerOpenings" runat="server" OnItemDataBound="rptSpecificVolunteerOpenings_ItemDataBound">
					<ItemTemplate>
						<!-- Team Member -->
						<asp:HyperLink ID="hypMasonryItem" runat="server" CssClass="masonry-item" Target="_blank">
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
    <!-- SPEICIFIC VOLUNTEER OPENINGS AREA END -->
</asp:Content>








<asp:Content ID="content2" ContentPlaceHolderID="cphVideoSlider" runat="server">
	<div id="divVideo" ClientIDMode="static" runat="server"></div>
	<!-- VIDEO SLIDER AREA START -->
			<div class="row" id="divVideoRow" runat="server" visible="false">
				<div class="col-md-12">
					<div class="sectino-intro">
						<h2 class="section-heading">OUR VIDEO</h2>
					</div>
				</div>
			</div>
			<div id="slider-area" class="owl-carousel owl-theme home-3">
			<asp:Repeater ID="rptVideoSlider" runat="server" OnItemDataBound="rptVideoSlider_ItemDataBound">
				<ItemTemplate>
					<div class="single-slide">
						<!-- Video -->
						<iframe id="iframeVideo" runat="server" width="100%" height="400" frameborder="0" allowfullscreen allowtransparency="true"></iframe>
            
						<!-- Static Caption -->
						<div class="slide-caption">
							<h2><asp:Literal ID="litTitle" runat="server"></asp:Literal></h2>
							<p><asp:Literal ID="litDescription" runat="server"></asp:Literal></p>
						</div>
					</div>
				</ItemTemplate>
			</asp:Repeater>
		</div>
    <!-- VIDEO SLIDER AREA END -->
	
</asp:Content>
<asp:Content ID="contentSlider" ContentPlaceHolderID="cphSlider" runat="server">
<%--        <!-- SLIDER AREA START -->
        <div id="slider-area" class="owl-carousel owl-theme home-3">
            <div class="single-slide home3-overly">
                <asp:Image ID="imgCover" runat="server" />
                <div class="slide-txt">
                    <h2><%=pageTitle%></h2>
                    <p><%=pageDescription%></p>
					<a href="<%=organizationDonationLink%>" Class="btn-filled">Donate</a>
					<a href="https://www.stability.org/join/<%=urlFriendlyName%>" Class="btn-filled">Join Us</a>
                </div>
            </div>
            <div class="single-slide home3-overly">
                <img src="https://www.stability.org/V1/Images/CausePhotos/dausa_rotary.png" alt="Disaster Aid USA and Rotary Florida">
                <div class="slide-txt">
                    <h2>Every Minute Matters</h2>
                    <h3 style="color:white;">Volunteer time can double the help communities receive!<br /><br />So we capture every donated minute and morsel.</h3>
                    <a href="#" class="btn-filled btndonate hidden">learn more</a>
					<a href="<%=organizationDonationLink%>" Class="btn-filled">Donate</a>
					<a href="https://www.stability.org/join/<%=urlFriendlyName%>" Class="btn-filled">Join Us</a>
                </div>
            </div>
            <asp:Repeater ID="rptCauseSlider" runat="server" OnItemDataBound="rptCauseSlider_ItemDataBound">
                <ItemTemplate>
                    <div class="single-slide home3-overly">
                        <asp:Image ID="imgSlider" runat="server" />
                        <div class="slide-txt">
                            <h2><asp:Literal ID="litCauseName" runat="server"></asp:Literal> </h2>
                            <p>
                                <asp:Literal ID="litCauseDescription" runat="server"></asp:Literal>
                            </p>
                            <asp:HyperLink ID="hypDonate" runat="server" CssClass="btn-filled" Text="Donate"></asp:HyperLink>
                            <asp:HyperLink ID="hypVolunteer" runat="server" CssClass="btn-filled" Text="Volunteer"></asp:HyperLink>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
        <!-- SLIDER AREA END -->--%>
</asp:Content>

<asp:Content ID="contentVolunteerOpportunities" runat="server" ContentPlaceHolderID="cphVolunteerOpportunities">
	<div class="row" id="VolunteerOpportunities">
		<div class="col-md-12">
			<div class="testimonial-area" style="background-color:white !important; padding:0px !important;">
        <!--  OUR CAUSES AREA START -->
        <div class="our-causes-area grey-bg section-padding" id="divCauses" ClientIDMode="static" runat="server">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
						<div class="sectino-intro">
							<h2 class="section-heading" style="color:#6f686c !important;"><%=organizationName%> Volunteer Opportunities</h2>
							<p>
								Disasters don’t wait — and neither should we. Click a deployment below to join your local team or fuel their work with a donation.
							</p>
						</div>
                    </div>
					<asp:Repeater ID="rptVolunteerOpportunities" runat="server" OnItemDataBound="rptVolunteerOpportunities_ItemDataBound">
						<ItemTemplate>
							<div class="col-md-3 col-sm-6">
								<div class="cause-single">
									<asp:Image ID="imgSlider" runat="server" />
									<div class="cause-details">
										<small><asp:Literal ID="litEventName" runat="server"></asp:Literal></small>
										<h4><asp:Literal ID="litVolunteerOpportunityName" runat="server"></asp:Literal></h4>
										<p><asp:Literal ID="litVolunteerOpportunityDescription" runat="server"></asp:Literal></p>
										<asp:HyperLink ID="hypDonate" runat="server" CssClass="btn-filled" Text="Donate"></asp:HyperLink>
										<asp:HyperLink ID="hypVolunteer" runat="server" CssClass="btn-filled" Text="Volunteer"></asp:HyperLink>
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
        <!--  OUR CAUSES AREA END -->
</asp:Content>

<asp:Content ID="contentDisasters" ContentPlaceHolderID="cphDeployments" runat="server">
	<div class="row" id="divActiveDeployments" runat="server">
		<div class="col-md-12">
			<div class="testimonial-area" id="divDeployments" runat="server">
				<!-- Google Map and Overlay -->
				<div id="google-map"></div>
				<div class="map-overlay"></div>
				<!-- Content -->
				<div class="container">
					<div class="row">
						<div class="col-md-12">
							<div class="sectino-intro">
								<h2 class="section-heading">Active Deployments</h2>
								<p style="color:white;">Follow, volunteer or donate to an ongoing event or deployment.</p>
							</div>
						</div>
						<div class="col-md-12">
							<div class="testimonial-wrap owl-carousel owl-theme">
								<asp:Repeater ID="rptDisasters" runat="server" OnItemDataBound="rptDisasters_ItemDataBound">
									<ItemTemplate>
										<div class="single-quote">
											<h1 style="color:white; font-weight:800;">
												<asp:Literal ID="litDeploymentName" runat="server"></asp:Literal>
											</h1>
											<div class="quote-thumb">
												<asp:Image ID="imgDisasterType" runat="server" />
											</div>
											<h2 style="color:white; font-weight:800;">
												<asp:Literal ID="litDisasterName" runat="server"></asp:Literal>
											</h2>
											<p>
												<asp:Literal ID="litDisasterDescription" runat="server"></asp:Literal>
											</p>
											<span>
												<asp:Literal ID="litDisasterDate" runat="server"></asp:Literal>
											</span>
											<!-- Buttons -->
											<div class="quote-buttons">
												<asp:HyperLink ID="hypVolunteer" runat="server" CssClass="btn-volunteer" Text="Volunteer"></asp:HyperLink>
												<a id="linkDonate" runat="server"></a>
											</div>
										</div>
									</ItemTemplate>
								</asp:Repeater>
							</div> <!-- Testimonial Wrap End -->
						</div>
					</div>
				</div>
			</div>
        </div>
    </div>
</asp:Content>

<asp:Content runat="server" ContentPlaceHolderID="cphJoin" ID="contentJoin">
        <!--  JOIN AREA START -->
        <div class="testimonial-area home3-about background-with-overlay" id="join">
            <div class="container" style="top:20px;">
                <div class="row">
                    <div id="divJoin" runat="server">
                        <div class="sectino-intro">
							<div class="form-group">
								<label for="<%=txtCountyState.ClientID%>" style="font-size: 3rem; line-height: 1.5;">Volunteer with <%=organizationName%></label>
							</div>
							<div class="text-center center-block justify-content-center">
								<div class="row" runat="server" id="divOneOrgJoinRow">
									<a class="btn btn-md btn-success font-bold" href="https://www.stability.org/join/<%=urlFriendlyName%>">Join <%=organizationName%></a>
								</div>
								<div class="row" runat="server" id="divMultipleOrgJoinRow">
									<div class="col-sm-12 col-md-7">
										<span style="color:white; font-size:15px;">Search for your Rotary District by entering your county name.</span>
										<asp:TextBox runat="server" id="txtCountyState" CssClass="form-control" required=""></asp:TextBox>
										<!-- Hidden fields to store selected IDs -->
										<asp:HiddenField ID="hfCountyName" runat="server" />
										<asp:HiddenField ID="hfStateName" runat="server" />
										<asp:HiddenField ID="hfReturnedOrganizationId" runat="server" />
										<div id="divReturnedOrganizationName"></div>
										<asp:Button 
											ID="btnSubmit"   
											runat="server"  
											OnClick="btnSubmit_Click"  
											Text="Join Organization" 
											CssClass="btn btn-md btn-success btn-block w-lg m-t-sm" 
											CausesValidation="false"/>
									</div>
									<div class="col-md-1" style="padding-top:30px;"><b>OR</b></div>
									<div class="col-sm-12 col-md-4 left-align">
										<button type="button" 
											id="btnModalMap" 
											 data-toggle="modal"
											data-target="#myModal"
											style="margin-top:20px; width: 120px; height: 90px; background-color: green; color: white; border: 1px solid #006400; font-size: 16px; cursor: pointer; border-radius: 12px; box-shadow: 2px 2px 4px rgba(0, 0, 0, 0.3);">Find my Rotary District on a Map</button>

									</div>
								</div>

								<div class="row">
									<div class="col-xs-3 col-sm-4"></div>
									<div class="col-xs-6 col-sm-4">
										<div style="margin-top:40px;">
											<div class="text-muted text-center m-t-lg" style="color:white;">Already have an account?</div>
											<a class="btn btn-block btn-md btn-info" href="https://www.stability.org/SignIn">Sign In</a>
										</div>
									</div>
									<div class="col-xs-3 col-sm-4"></div>
								</div>
							</div>
                        </div>
                    </div>
                    <div id="divGetHelp" runat="server" class="col-md-6" visible="false" style="border-left: 1px solid white;">
                        <div class="sectino-intro">
							<div class="form-group col-lg-12">
								<label style="font-size: 3rem; line-height: 1.5; color:white;">Request Help</label>
								<br />
								<asp:HyperLink ID="btnHelp" runat="server" CssClass="btn btn-lg btn-danger w-lg" style="border-radius:10px; margin-top:40px;"></asp:HyperLink>
							</div>
						</div>
                    </div>
				</div>
			</div>
        </div>
        <!-- JOIN AREA END -->
		<div runat="server" id="mapSearchLogic">
			<script>

				$(document).ready(function () {
					// Attach an event listener to the modal trigger button
					$('#btnModalMap').on('click', function () {
						// Check if the map has already been initialized
						if (!window.mapInitialized) {
							initCountyMap();
							window.mapInitialized = true; // Set a flag to prevent reinitialization
						}
					});
				});

				let map; // Global map variable

				function normalize(str) {
					return str
						.trim()
						.toLowerCase()
						.replace(/\bst\.?\b/g, 'saint') // Replace "St" or "St." with "Saint"
						.replace(/\bsaint\b/g, 'saint'); // Ensure "Saint" is consistent
				}

				function initCountyMap() {
					const loadingIndicator = document.getElementById('loading-indicator');
					loadingIndicator.style.display = 'block'; // Show loading indicator

					// Ensure the map container is properly reset
					const mapContainer = document.getElementById('map');
					if (mapContainer) {
						mapContainer.innerHTML = ''; // Clear any existing map content
					}

					// Clear the map if it already exists
					if (map) {
						map.remove(); // Remove the existing map instance
						map = null; // Reset the map variable
					}

					const fetchUrl = `/site/Default.aspx/GetAffiliatedCountyList?nocache=${new Date().getTime()}`;

					fetch(fetchUrl, {
						method: 'POST',
						headers: { 'Content-Type': 'application/json' },
						body: JSON.stringify({ organizationId: '<%=organizationId%>' }) // Pass the organizationId
					})
						.then(res => {
							if (!res.ok) {
								throw new Error('Network response was not ok');
							}
							return res.json();
						})
						.then(data => {
							const statesWithOrgs = JSON.parse(data.d);

							// Initialize the map
							map = L.map('map').setView([37.8, -96], 4);

							L.tileLayer('https://{s}.basemaps.cartocdn.com/light_all/{z}/{x}/{y}{r}.png', {
								attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors &copy; <a href="https://carto.com/">CARTO</a>',
								subdomains: 'abcd',
								maxZoom: 19
							}).addTo(map);

							let allLayers = [];

							const stateFetches = statesWithOrgs.map(state => {
								const geoPath = `/GeoJson/${state.StateName.replace(/ /g, "_")}.json`;

								return fetch(geoPath)
									.then(res => res.json())
									.then(geojson => {
										const countyMap = {};
										state.Counties.forEach(c => {
											const key = `${normalize(c.CountyName)},${normalize(state.StateName)}`;
											countyMap[key] = c;
										});

										const layer = L.geoJSON(geojson, {
											filter: f => {
												const key = `${normalize(f.properties.NAME)},${normalize(f.properties.STATE_NAME)}`;
												return countyMap.hasOwnProperty(key);
											},
											style: f => {
												const key = `${normalize(f.properties.NAME)},${normalize(f.properties.STATE_NAME)}`;
												return {
													color: countyMap[key].Color,
													fillColor: countyMap[key].Color,
													weight: 2,
													fillOpacity: 0.4
												};
											},
											onEachFeature: (feature, layer) => {
												const key = `${normalize(feature.properties.NAME)},${normalize(feature.properties.STATE_NAME)}`;
												const org = countyMap[key];
												const url = `/join/${org.URLFriendlyName}`;

												layer.bindTooltip(`${org.OrganizationName}<br>(${org.CountyName} County)`, {
													sticky: true,
													direction: 'center',
													offset: [0, -30], // Move the tooltip 10 pixels up
													className: 'leaflet-tooltip-org'
												});

												layer.on('click', () => window.location.href = url);
												layer.on('mouseover', () => {
													layer.setStyle({ fillOpacity: 0.7, weight: 3 });
													map.getContainer().style.cursor = 'pointer';
												});
												layer.on('mouseout', () => {
													layer.setStyle({ fillOpacity: 0.4, weight: 2 });
													map.getContainer().style.cursor = '';
												});
											}
										}).addTo(map);

										allLayers.push(layer);
									});
							});

							Promise.all(stateFetches).then(() => {
								const featureGroup = L.featureGroup(allLayers);
								map.fitBounds(featureGroup.getBounds());
								loadingIndicator.style.display = 'none'; // Hide loading indicator
							});
						})
						.catch(err => {
							console.error('Map loading failed:', err);
							loadingIndicator.style.display = 'none'; // Hide loading indicator
						});
				}

			</script>
			<style>
			  .modal {
				z-index: 99999999 !important;
				border-radius: 10px;
			  }
			  .modal-backdrop {
				z-index: 9998 !important;
			  }
			  .modal-lower {
				  margin-top: 40px !important;
				}
			  .modal-fullwidth-halfheight .modal-dialog {
				width: 96vw;
				max-width: 96vw;
				margin: auto; /* removes default centering margins */
			  }

			  .modal-fullwidth-halfheight .modal-content {
				height: 50vh;
				border-radius: 10px;
			  }
				#map {
				  height: 100%;
				  width: 100%;
				}

				.leaflet-tooltip-org {
					background-color: white;
					color: #333;
					font-weight: bold;
					font-size:17px;
					border: 1px solid #999;
					border-radius: 4px;
					padding: 4px 8px;
					box-shadow: 0 1px 4px rgba(0,0,0,0.2);
				}
				.modal-body {
				  padding: 0;
				  height: 100%;
				}
			</style>

			<!-- Modal content (initially hidden) -->
			<div class="modal fade modal-lower modal-fullwidth-halfheight" id="myModal" tabindex="-1" role="dialog" aria-hidden="true">
				<div class="modal-dialog">
					<div class="modal-content">
						<div class="color-line"></div>
						<div class="modal-header text-center">
							<h4 class="modal-title">Find Your Local <%=organizationName%> Disaster Relief Team</h4>
							<small class="font-bold">Use the interactive map below to select your county and register with <%=organizationName%> to discover volunteer opportunities near you.</small>
						</div>
						<div class="modal-body">
							<div id="loading-indicator" style="display: none;">Loading map...</div>
							<div id="map"></div>
						</div>
						<div class="modal-footer">
							<button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
						</div>
					</div>
				</div>
			</div>
		</div>
</asp:Content>

<asp:Content ID="contentGallery" ContentPlaceHolderID="cphGalleryView" Runat="Server">
        <!--  OUR GALLERY AREA END -->
        <div class="gallery-area section-padding" id="gallery" ClientIDMode="static" runat="server">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="sectino-intro">
                            <h2 class="section-heading">OUR Gallery</h2>
                            <p>Photos from our causes.</p>
                        </div>
                        <div class="gallery-menu">
                            <ul>
                                <li class="active" data-filter="*"><a href="#">All</a></li>
								<asp:Repeater ID="rptGalleryMenu" runat="server" OnItemDataBound="rptGalleryMenu_ItemDataBound">
									<ItemTemplate>
										<li data-filter=".cat1" runat="server" id="liControl">
										<asp:Literal ID="litIdControl" runat="server"></asp:Literal>
											<asp:HyperLink ID="hypGalleryMenu" runat="server" NavigateUrl="#"></asp:HyperLink>
										</li>
									</ItemTemplate>
								</asp:Repeater>
                            </ul>
                        </div>
                        <div class="gallery-grid">
                            <!-- Single Gallery -->
                            <li class="active" data-filter="*"><a href="#">All</a></li>
							<asp:Repeater ID="rptGalleryGrid" runat="server" OnItemDataBound="rptGalleryGrid_ItemDataBound">
								<ItemTemplate>
										<asp:Literal id="litGalleryGridCategory" runat="server"></asp:Literal>
										<asp:Image runat="server" ID="imgGalleryImage" />
										<div class="image-overly">
											<asp:HyperLink CssClass="pretty" runat="server" ID="hypGalleryModal"></asp:HyperLink>
										</div>
									</div>
								</ItemTemplate>
							</asp:Repeater>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <!--  OUR GALLERY AREA END -->
</asp:Content>




<asp:Content runat="server" ContentPlaceHolderID="cphPartners" ID="contentPartners">
                <!--  PARTNER AREA START --> 
        <div class="testimonial-area" id="divPartners" runat="server" ClientIDMode="static" visible="false">
            <div class="container">
                <div class="row">
                   <div class="col-md-12">
                       <div class="sectino-intro">
                            <h2 class="section-heading">Partners</h2>
                        </div>
                   </div>
                    <div class="col-md-12">
                        <div class="partner-wrap owl-carousel owl-theme">
								<asp:Repeater ID="rptPartners" runat="server" OnItemDataBound="rptPartners_ItemDataBound">
									<ItemTemplate>
										<!-- Single Quote -->
										<div class="single-quote">
											<h5 id="Name">
												<asp:Literal ID="litName" runat="server"></asp:Literal>
											</h5>
											<div class="quote-thumb">
												<asp:HyperLink ID="hypLogoSquare" runat="server"  style="all: unset; display: inline-block;"  class="quote-thumb">
													<asp:Image ID="imgLogoSquare" runat="server" />
												</asp:HyperLink>
											</div>
											<p id="Description">
												<asp:Literal ID="litDescription" runat="server"></asp:Literal>
											</p>
											<span id="resourceSharing">
												<asp:Literal ID="litResourceSharing" runat="server"></asp:Literal>
											</span>
											<span id="acceptedOn">
												<asp:Literal ID="litAcceptedOn" runat="server"></asp:Literal>
											</span>
										</div>
									</ItemTemplate>
								</asp:Repeater>
                        </div> <!-- partner Wrap End -->
                    </div>
                </div>
            </div>
        </div>
        <!--  TESTIMONIAL AREA END -->
</asp:Content>



<asp:Content ID="content3" ContentPlaceHolderID="cphChildOrganizations" Runat="Server">
	    <!-- OUR CHILD ORGANIZATIONS AREA START -->
    <div class="our-team grey-bg section-padding" id="divChildOrganizations" runat="server" visible="false">
        <div class="container">
            <div class="row row-adjustment">
                <div class="col-md-12">
                    <div class="sectino-intro">
                        <h2 class="section-heading"><%=organizationName%> Clubs</h2>
                        <p>Coming Together to Help Our Communities</p>
                    </div>
                </div>
            </div>
            <div class="masonry-grid">
                <asp:Repeater ID="rptChildOrganizations" runat="server" OnItemDataBound="rptChildOrganizations_ItemDataBound">
                    <ItemTemplate>
                        <!-- Team Member -->
                        <asp:Panel ID="divMasonryItem" runat="server" CssClass="masonry-item" Target="_blank">
                            <div class="team-member rounded-shadow">
                                <asp:Image ID="imgChildOrganization" runat="server" CssClass="circle-image" />
                                <div class="member-detail text-center">
                                    <h2 class="member-name member-name-large" style="margin:0px;"><asp:Literal ID="litChildOrganizationName" runat="server"></asp:Literal></h2>
									<asp:HyperLink ID="hypTeamPage" runat="server" CssClass="ladda-button ladda-button-demo btn btn-primary btn-md m-t-xs" data-style="zoom-in"><i class="fa fa-users"></i> VIEW TEAM</asp:HyperLink>
									<asp:HyperLink ID="hypJoin" runat="server" CssClass="ladda-button ladda-button-demo btn btn-success btn-sm m-t-sm" data-style="zoom-in"> JOIN</asp:HyperLink>
									<asp:HyperLink ID="hypDonate" runat="server" CssClass="ladda-button ladda-button-demo btn btn-success btn-sm m-t-sm" data-style="zoom-in" Visible="false"><i class="fa fa-dollar"></i> DONATE</asp:HyperLink>
                                </div>
                            </div>
                        </asp:Panel>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
    <!-- OUR CHILD ORGANIZATIONS AREA END -->
</asp:Content>







<asp:Content ID="contentTeam" runat="server" ContentPlaceHolderID="cphTeam">
    <!-- OUR TEAM AREA START -->
    <div class="our-team grey-bg section-padding" id="team">
        <div class="container">
            <div class="row row-adjustment">
                <div class="col-md-12">
                    <div class="sectino-intro">
                        <h2 class="section-heading"><%=organizationName%> ORGANIZERS</h2>
                        <p>Key team members and volunteer coordinators who have stepped up to help communities in times of need.</p>
                    </div>
                </div>
            </div>
			<div class="team-legend text-center">
				<div class="legend-item team-owner-legend">
						<strong class="legend-title"><h1><asp:Literal ID="litOwnerCount" runat="server"></asp:Literal></h1> Team Owner</strong>
						<p class="legend-description">Oversees all team operations and decisions.</p>
				</div>
				<div class="legend-item volunteer-coordinator-legend">
						<strong class="legend-title"><h1><asp:Literal ID="litVolunteerCoordinatorCount" runat="server"></asp:Literal></h1> Volunteer Coordinators</strong>
						<p class="legend-description">Manages volunteer activities and assignments.</p>
				</div>
				<div class="legend-item team-administrator-legend">
						<strong class="legend-title"><h1><asp:Literal ID="litTeamAdministratorCount" runat="server"></asp:Literal></h1> Team Administrators</strong>
						<p class="legend-description">Handles administrative tasks and team logistics.</p>
				</div>
			</div>
            <div class="masonry-grid">
                <asp:Repeater ID="rptTeam" runat="server" OnItemDataBound="rptTeam_ItemDataBound">
                    <ItemTemplate>
                        <!-- Team Member -->
                        <asp:HyperLink ID="hypMasonryItem" runat="server" CssClass="masonry-item" Target="_blank">
                            <div class="team-member rounded-shadow">
                                <asp:Image ID="imgTeamMember" runat="server" CssClass="circle-image" />
                                <div class="member-detail text-center">
                                    <h4 class="member-name" style="margin:0px;"><asp:Literal ID="litName" runat="server"></asp:Literal></h4>
                                    <p class="member-title"><asp:Literal ID="litTitle" runat="server"></asp:Literal></p>
                                </div>
                                <!-- Roles Section -->
                                <div class="member-roles text-muted">
                                    <asp:Literal ID="litRoles" runat="server"></asp:Literal>
                                </div>
                            </div>
                        </asp:HyperLink>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
    <!-- OUR TEAM AREA END -->
</asp:Content>

<asp:Content ID="contentTicker" ContentPlaceHolderID="cphTicker" Runat="Server">
    <ul style="top:-8px;">
        <asp:Repeater ID="rptTicker" runat="server" OnItemDataBound="rptTicker_ItemDataBound">
            <ItemTemplate>
                <li>
                    <asp:HyperLink ID="hypOrganizationName" runat="server"></asp:HyperLink>
                </li>
            </ItemTemplate>
        </asp:Repeater>
    </ul>
</asp:Content>

<asp:Content ID="contentTopContent" ContentPlaceHolderID="cphTopContent" runat="server">
    <div class="top-info pull-right">
        <div class="single-info hidden-sm">
            <asp:Literal ID="litEmail" runat="server"></asp:Literal>
        </div>
        <div class="single-info hidden-sm">
            <asp:Literal ID="litPhone" runat="server"></asp:Literal>
        </div>
        <div class="single-info">
            <asp:Literal ID="litHeaderLinks" runat="server"></asp:Literal>
        </div>
    </div>
</asp:Content>

<asp:Content runat="server" ContentPlaceHolderID="cphAbout" ID="contentAbout">
        <!--  ABOUT AREA START -->
	<div class="row" id="about">
		<div class="col-md-12">
			<div class="testimonial-area" style="background-color:white !important; color:#6f686c !important;">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="sectino-intro">
                            <h2 class="section-heading" style="background-color:white !important; color:#6f686c !important;">
								<asp:Literal ID="litOrgName" runat="server"></asp:Literal>
                            </h2>
                            <p>
								<asp:Literal ID="litDescription" runat="server"></asp:Literal>
                            </p>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <div class="about-wrap">
                            <ul>
                                <li class="ab-single clearfix">
                                    <div class="col-md-6 col-sm-6">
                                        <img src="https://www.stability.org/site/aid/images/about11.jpg" alt="">
                                    </div>
                                    <div class="col-md-6 col-sm-6">
                                        <div class="ab-content">
                                            <h4>Our Mission</h4>
                                            <p>
                                                <asp:Literal ID="litMission" runat="server"></asp:Literal>
                                            </p>
                                        </div>
                                    </div>
                                </li>
                                <li class="ab-single clearfix hidden">
                                    <div class="col-md-6 col-sm-6">
                                        <div class="ab-content">
                                            <h4>Our History</h4>
                                            <p>
                                                <asp:Literal ID="litHistory" runat="server"></asp:Literal>
                                            </p>
                                        </div>
                                    </div>
                                    <div class="col-md-6 col-sm-6">
                                        <img src="https://www.stability.org/site/aid/images/about2.jpg" alt="">
                                    </div>
                                </li>
                                <li class="ab-single clearfix hidden">
                                    <div class="col-md-6 col-sm-6">
                                        <img src="https://www.stability.org/site/aid/images/about3.jpg" alt="">
                                    </div>
                                    <div class="col-md-6 col-sm-6">
                                        <div class="ab-content">
                                            <h4>A Few Words About Us</h4>
                                            <p>
                                                <asp:Literal ID="litAboutUs" runat="server"></asp:Literal>
                                            </p>
                                        </div>
                                    </div>
                                </li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
                </div>
                </div>
            </div>
        <!--  ABOUT AREA END -->
</asp:Content>

<asp:Content runat="server" ContentPlaceHolderID="cphProgramOverview" ID="contentProgramOverview">
        <!--  OUR PROGRAM AREA START -->
        <div class="service-area" id="divProgram" ClientIDMode="static" runat="server">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="sectino-intro">
                            <h2 class="section-heading">Our Programs</h2>
                            <p>
								<asp:Literal ID="litProgramOverview" runat="server"></asp:Literal>
                            </p>
                        </div>
                    </div>
					<asp:Repeater ID="rptPrograms" runat="server" OnItemDataBound="rptPrograms_ItemDataBound">
						<ItemTemplate>
							<div class="col-md-4 col-sm-6">
								<div class="service-single">
									<span class="service-icon"><i class="fa fa-connectdevelop"></i></span>
									<div class="service-details">
										<h4><asp:Literal ID="litProgramName" runat="server"></asp:Literal></h4>
										<p><asp:Literal ID="litProgramDescription" runat="server"></asp:Literal></p>
										<hr />
										<table>
											<tr>
												<td><small><asp:Literal ID="litRemote" runat="server"></asp:Literal></small>
												</td>
												<td>|</td>
												<td>
													<small><asp:Literal ID="litTraining" runat="server"></asp:Literal></small>
												</td>
												<td>|</td>
												<td>
													<small><asp:Literal ID="litDeployment" runat="server"></asp:Literal></small>
												</td>
											</tr>
										</table>
									</div>
								</div>
							</div>
						</ItemTemplate>
					</asp:Repeater>
                </div>
            </div>
        </div>
        <!--  OUR SERVICE AREA END -->
</asp:Content>

<asp:Content runat="server" ContentPlaceHolderID="cphContact" ID="contentContact">
 <%--       <!--  CONTACT AREA START -->
        <div class="contact-area section-padding" id="contact">
            <div class="container">
                <div class="row">
                    <div class="col-md-12">
                        <div class="sectino-intro">
                            <h2 class="section-heading">get in touch</h2>
                            <p>Lorem ipsum dolor sit amet, consectetuer adipiscing elit. Aenean commodo ligula eget dolor. Aenean massa. Cum sociis natoque.</p>
                        </div>
                    </div>
                    <div class="col-md-12">
                        <!-- Contact Form Start-->
                        <div class="contact-form">
                            <div id="form-messages"></div>
                                <div class="form-group half-form">
                                    <label for="name"></label>
                                    <input type="text" id="name" name="name" placeholder="Name" required>
                                </div>

                                <div class="form-group half-form">
                                    <label for="email"></label>
                                    <input type="email" id="email" name="email" placeholder="Email" required>
                                </div>

                                <div class="form-group">
                                    <label for="message"></label>
                                    <textarea id="message" name="message" placeholder="Write your message here" required></textarea>
                                </div>
                                <div class="form-group">
                                    <button type="submit" class="btn-filled btndonate">Send Message</button>
                                </div>
                        </div>
                        <!-- Contact Form End-->
                    </div>
                </div>
            </div>
        </div>--%>
        <!--  CONTACT AREA END -->
</asp:Content>