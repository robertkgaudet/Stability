<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TeamHeader2.ascx.cs" Inherits="V1_UserControls_TeamHeader2" %>
<%@ Register Src="~/V1/UserControls/TeamNavigation.ascx" TagPrefix="uc1" TagName="TeamNavigation" %>

<script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
<%--SECTION: Begin Header Styles--%>
<style>
    .divCover {
        width: 100%;
        background-image: url('<%=_coverImage%>'); /* Path to your image */
        background-size: cover; /* Scale the image to cover the entire div */
        background-position: center; /* Center the image */
        background-repeat: no-repeat; /* Prevent the image from repeating */
        height: 200px;
        border-top-left-radius: 10px !important;
        border-top-right-radius: 10px !important;
    }

    .memberImageContainer {
        overflow: hidden;
        display: flex;
        margin-top: -125px; /* Default margin */
        z-index: 1;
        position: relative
    }

    @media (max-width: 767px) {
        .memberImageContainer {
            justify-content: center;
            margin-top: -145px; /* Default margin */
            width: 50%;
            position: relative
        }
    }

    .memberPhoto {
        width: 150px;
        height: 150px;
        border-radius: 50%;
        object-fit: cover; /* Ensures the image covers the entire area */
        border: 2px solid white; /* Adds the white border */
        position: relative;
        background-color: white;
    }

    .memberDetail {
        z-index: 0;
        text-align: left;
    }
    .connection {
  font-size: 1.2rem;
  color: #555;
}

.connection a {
  color: #888;
  text-decoration: underline;
}

    .content {
        padding: 0px 0px 0px 0px !important;
    }

    .member-panel-body {
        border-bottom-left-radius: 10px !important;
        border-bottom-right-radius: 10px !important;
    }

    .camera-icon {
        position: absolute;
        bottom: 10px;
        right: 120px;
        background-color: rgba(0, 0, 0, 0.3); /* Optional background for better visibility */
        color: white;
        padding: 4px;
        border-radius: 40%;
        cursor: pointer;
        font-size: 15px;
    }

        .camera-icon:hover {
            background-color: rgba(0, 0, 0, 0.8); /* Darker background on hover */
        }

    .hpanel {
        margin-bottom: 5px !important;
    }

.member-panel-body {
    border-top-left-radius: 0px !important;
    border-top-right-radius: 0px !important;
    border-bottom-left-radius: 10px !important;
    border-bottom-right-radius: 10px !important;
    margin-bottom: 0px !important;
}
    /* Custom gutter class for rows */
    .row.no-gutter {
        margin-left: 0;
        margin-right: 0;
    }

    .row.no-gutter [class*="col-"] {
        padding-left: 1px; /* Reduced gutter padding */
        padding-right: 1px;
    }

    #desktopNavigation {
        display: block;
    }

    #mobileNavigation {
        display: none;
    }
    /* Media query for mobile devices */
    @media screen and (max-width: 768px) {
        #desktopNavigation {
            display: none;
        }

        #mobileNavigation {
            display: block;
        }
    }

    .stream {
        background-color: #F1F3F6 !important;
    }

    .card-container {
        display: flex;
        flex-wrap: wrap;
        gap: 20px;
    }

    .card {
        position: relative;
        display: flex;
        align-items: center;
        width: 255px;
        padding: 15px;
        border: 2px solid #ddd;
        border-radius: 20px;
        box-shadow: 0 0 5px rgba(0,0,0,0.1);
        background-color: #fff;
    }

    .avatar {
        width: 80px;
        height: 80px;
        border-radius: 50%;
        object-fit: cover;
        margin-right: 15px;
    }

    .info {
        flex: 1;
    }

    .name-row {
        display: flex;
        align-items: center;
        gap: 6px;
    }

        .name-row h2 {
            font-size: 1.2rem;
            margin: 0;
        }
       
    .location {
        color: #666;
        margin: 4px 0;
    }

	.adminCardName{
		font-size:13px;
		color:darkslategrey;
		font-weight:600;
	}
.logo-container {
    width: 60px; /* Match the image width */
    height: 60px; /* Match the image height */
    padding: 0; /* Remove padding */
    margin: 7px; /* Remove margin */
    border: 1px solid #ddd; /* Optional: Keep the border */
    border-radius: 12px; /* Optional: Keep the rounded corners */
    background-color: #fff;
    display: inline-flex;
    align-items: center;
    justify-content: center;
    box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
    transition: box-shadow 0.3s ease;
    overflow: hidden; /* Ensure the image does not overflow */
}

.logo-container img {
    width: 100%; /* Ensure the image fills the container */
    height: 100%; /* Ensure the image fills the container */
    object-fit: cover; /* Maintain aspect ratio and cover the container */
    transition: transform 0.3s ease, filter 0.3s ease;
}

.logo-container img:hover {
    filter: grayscale(0%) brightness(1.1);
}
	.logo-container:hover {
		box-shadow: 0 4px 12px rgba(0, 0, 0, 0.25);
	}

	/* Middle image larger and overlapping */
	.logo-container img.middle-logo {
		transform: scale(2.25);
		z-index: 1;
		position: relative;
	}
	.vcenter-wrapper {
		display: table;
		height: 100%;
		width: 100%;
	}

.vcenter-cell {
  display: table-cell;
  vertical-align: middle;
  text-align: center; /* For horizontal centering */
}

	.alertActionPanel:hover {
    background-color: darkseagreen;
    cursor: pointer;
	color:white;
}
</style>
<%--SECTION: End Header Styles--%>

<script>
	// Global scope - called from OnClientClick attributes
	function confirmLeave() {
		var btn = document.getElementById('<%= lbleave.ClientID %>');
		if (btn && btn.getAttribute("data-disabled") === "true") {
			return false;
		}
		event.preventDefault();

		Swal.fire({
			title: "Are you sure?",
			text: "You will leave this team!",
			icon: "warning",
			showCancelButton: true,
			confirmButtonText: "Yes, Leave",
			cancelButtonText: "No, Stay",
			confirmButtonColor: "#d33",
		}).then((result) => {
			if (result.isConfirmed) {
				__doPostBack('<%= lbleave.UniqueID %>', '');
			}
		});
		return false;
	}

	function setprimary() {
		event.preventDefault();

		Swal.fire({
			title: "Are you sure?",
			text: "You will set this team as your primary team!",
			icon: "success",
			showCancelButton: true,
			confirmButtonText: "Yes, Set Primary",
			cancelButtonText: "No",
			}).then((result) => {
				if (result.isConfirmed) {
					__doPostBack('<%= lbprimary.UniqueID %>', '');
			}
		});
		return false;
	}

	$(document).ready(function () {

		$(document).on('click', '#lbCreateChapter', function (e) {
			e.preventDefault();
			window.location.href = '<%=createChapterLink%>';
		});

		$('.partnerApproval').click(function () {
			window.location.href = "/V1/NonProfit/TeamPartners.aspx?organizationId=<%=_organizationId%>";
		});

		$('.faIdBadgeClick').click(function () {
			window.location.href = "/IDCard";
			return false;
		});

		$("body").tooltip({ selector: '[data-toggle=tooltip]' });

		var totalAdmins = parseInt($('#<%= hfTeamAdminCount.ClientID %>').val()) || 0;
		if (totalAdmins === 0) {
			$('#teamAdminTitle').hide();
		} else if (totalAdmins === 1) {
			$('#teamAdminTitle').text('Team Administrator').show();
		} else {
			$('#teamAdminTitle').text('Team Administrators').show();
		}

		// toggle-admin-btn moved inside document.ready
		$(".toggle-admin-btn").click(function () {
			var icon = $(this).find("i");
			var adminPanel = $("#adminPanels");
			icon.toggleClass("fa-chevron-down fa-chevron-up");
			adminPanel.collapse("toggle");
		});

		$(document).on("click", "#btnSendRequest", function (e) {
			e.preventDefault();
			var receiverUserIdString = $(this).data("userid");
			var requestorUserIdString = $(this).data("senderid");
			var $button = $(this);

			$.ajax({
				type: "POST",
				url: '/V1/Member/Default.aspx/RequestConnection',
				data: JSON.stringify({
					receiverUserIdString: receiverUserIdString,
					requestorUserIdString: requestorUserIdString
				}),
				contentType: "application/json; charset=utf-8",
				dataType: "json",
				success: function () {
					$button.replaceWith("<span class='sent-status font-trans'>Connection Pending</span>");
				},
				error: function () {
					alert("Request failed.");
				}
			});
		});
	});

</script>
<asp:HiddenField ID="hfTeamAdminCount" runat="server" />
<div class="container" style="padding-bottom: 100px !important;">
    <div class="row justify-content-center" style="margin-top: 40px;">
        <!--MAIN CONTENT CONTAINER-->
        <div class="col-sm-8 col-lg-9">
            <div class="content text-center">
                <div id="divCover" class="divCover"></div>
                <div class="hpanel">
                    <div class="panel-body member-panel-body">
                        <div class="memberImageContainer">
                            <asp:Image runat="server" ID="imgTeamLogo" class="memberPhoto" />
                            <a href="/V1/Profile/ProfilePhotoUpload.aspx?userId=" class="camera-icon" title="Edit" runat="server" id="linkCamera" visible="false"><i class="fa fa-camera"></i></a>
                        </div>
                        <div class="row memberDetail">
                            <div class="col-xs-12 col-lg-12">
								<div class="row">
									<div class="col-lg-6">
										<div style="color:darkslategrey; font-size: 20px; font-weight: 800; margin-right: 10px;"><asp:Literal ID="litTitle" runat="server"></asp:Literal> <span class="badge badge-primary" id="isprimaryteam" runat="server" visible="false">Your Primary Team</span></div>
										<asp:HyperLink ID="hypParentOrganization" runat="server" Visible="false"></asp:HyperLink>
									</div>
									<div class="col-lg-6">
										<div class="row">
											<div class="col-xs-12">
												<asp:LinkButton 
													Type="Button"
													ID="lbCreateChapter" ClientIDMode="Static" runat="server" 
													CssClass="btn btn-success btn-large createChapterButton pull-right m-l-md" 
													Text="Create Chapter" 
													Visible="false"></asp:LinkButton>
												<asp:LinkButton 
													ID="lbVolunteer" runat="server" 
													OnClick="lbVolunteer_Click" 
													CssClass="btn btn-success btn-large volunteerButton pull-right m-l-md" 
													Text="Join This Team" 
													Visible="false"></asp:LinkButton>
												<asp:Button 
													ID="btnActiveVolunteer" runat="server" 
													CssClass="btn btn-light btn-large pull-right m-l-md" 
													Visible="false" />
												<asp:LinkButton 
													ID="lbleave" runat="server" 
													Text="Leave This Team" 
													CssClass="btn btn-danger btn-large pull-right m-l-md"
													OnClick="lbleave_Click" 
													OnClientClick="return confirmLeave();" 
													CausesValidation="false" 
													Visible="false"></asp:LinkButton>
												<asp:LinkButton 
													ID="lbprimary" runat="server" 
													Text="Set Primary Team" 
													CssClass="btn btn-success btn-large pull-right m-l-md"
													OnClick="lbprimary_Click" 
													OnClientClick="return setprimary();" 
													CausesValidation="false" 
													Visible="false"></asp:LinkButton>
											</div>
										</div>
									</div>
								</div>
                                <p style="font-size: 16px;">
                                    <asp:Literal ID="litMemberDescription" runat="server"></asp:Literal>
                                </p>
								<div class="row">
									<div class="col-sm-12 col-lg-8">
										<div>
											<b runat="server" id="lblPartners" visible="false">Partners</b>
											<div class="row no-gutter">
												<asp:Repeater ID="PartnerLogosRepeater" runat="server">
													<ItemTemplate>
														<div class="col-2 col-sm-1 text-center logo-container">
															<a data-toggle="tooltip" 
																title="<%# DataBinder.Eval(Container.DataItem, "Name") %>" 
																href="/team/<%# DataBinder.Eval(Container.DataItem, "URLFriendlyName") %>">
																<img src='<%# DataBinder.Eval(Container.DataItem, "LogoSquare") %>' alt="Partner Logo"/>
															</a>
														</div>
													</ItemTemplate>
												</asp:Repeater>
											</div>
										</div>
									</div>
									<div class="col-sm-12 col-lg-4" style="height: 80px;"> <!-- Set a height -->
									  <div class="vcenter-wrapper">
										<div class="vcenter-cell">
										  <button 
											class="btn toggle-admin-btn" 
											type="button" 
											data-toggle="collapse" 
											data-target="#adminPanels" 
											aria-expanded="false" 
											aria-controls="adminPanels">
											<i class="fa fa-chevron-down"></i> View Team Administrators
										  </button>
										</div>
									  </div>
									</div>
								</div>
								<div id="adminPanels" class="collapse m-t-lg">
									<asp:Literal ID="ltTeamAdministrators" runat="server"></asp:Literal>
								</div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
			<div id="divPartnerAlert" visible="false" runat="server" class="alert alert-success text-center alertActionPanel partnerApproval m-md">
				<h5><b>
					<asp:Literal ID="litPartnerApprovalMessage" runat="server"></asp:Literal>
				    </b></h5>
			</div>
            <div id="mobileNavigation">
                <uc1:TeamNavigation runat="server" ID="ucTeamNavigation" />
            </div>
            <div class="hpanel">
                <div class="panel-body member-panel-body <%=_streamClass%>">


        