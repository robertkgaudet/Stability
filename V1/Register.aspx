<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/1-Column-Narrow.master" EnableEventValidation="false" AutoEventWireup="true" CodeFile="Register.aspx.cs" Inherits="V1_Register" %>

<%@ MasterType VirtualPath="~/V1/MasterPages/1-Column-Narrow.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <title>Register on Stability - Disaster-Ready Communities</title>
    <link rel="stylesheet" href="/Homer/vendor/awesome-bootstrap-checkbox/awesome-bootstrap-checkbox.css" />
    <link rel="stylesheet" href="/Homer/vendor/select2-3.5.2/select2.css" />
    <link rel="stylesheet" href="/Homer/vendor/select2-bootstrap/select2-bootstrap.css" />
    <script src="/Homer/vendor/select2-3.5.2/select2.min.js"></script>
	<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.16/jquery.mask.min.js"></script>
		<link rel="stylesheet" href="/Homer/fonts/pe-icon-7-stroke/css/pe-icon-7-stroke.css" />
		<link rel="stylesheet" href="/Homer/fonts/pe-icon-7-stroke/css/helper.css" />

    <script>

        $(document).ready(function () {

            $("#<%=btnSubmit.ClientID%>").attr("disabled", true);
			<%=preselectedNonProfitJQuery%>

			$("#nonProfit.dropdown-menu li a").click(function (e) {
				e.preventDefault();
				var $li = $(this).closest("li");
				$("#btn-NonProfitDropdown.nonProfit").html($(this).text());
				$("#<%=hidOrganizationId.ClientID%>").val($li.attr('id'));
			});


            $(".logo-name").click(function () {
                document.location.href = "/default.aspx";
			});

			$("#<%=txtCityState.ClientID%>").select2({
				placeholder: "Start typing a city...",
				minimumInputLength: 2,
				ajax: {
					url: "/V1/Handlers/CitySearchHandler.ashx",
					dataType: 'json',
					data: function (term) {
						return { q: term };
					},
					results: function (data) {
						return { results: data };
					}
				},
				formatResult: function (item) {
					return item.text;
				},
				formatSelection: function (item) {
					// Save city/state names to hidden fields
					$("#<%= hfCityName.ClientID %>").val(item.city);
					$("#<%= hfStateName.ClientID %>").val(item.state);

					if (item.city && item.state) {
						$("#<%= btnSubmit.ClientID %>").prop("disabled", false);
					}

					return item.text;
			}
			});

			$("#txtCityState").on("select2-removed", function () {
				$("#<%= btnSubmit.ClientID %>").prop("disabled", true);
			});

			$("#<%=txtPhoneNumber.ClientID %>").mask("(000) 000-0000");
        });

        function CheckDuplicate(controlName, sender) {
            if (sender.value) {
                $.ajax(
                    {
                        type: "GET",
                        url: "/V1/Handlers/GetDuplicateUserDetails.ashx?control=" + controlName + "&value=" + sender.value,
                        contentType: "text/plain; charset=utf-8",
                        dataType: "html",
                        success: function (data) {
                            if (data == "Yes") {
                                IsDuplicateClear = false;
                                if (controlName == "Email") {
                                    $(".error-message-email").show();
                                    $(".response-message-email").hide();
                                }
                                else {
                                    $(".error-message-username").show();
                                    $(".response-message-username").hide();
                                }
                                $("#<%=btnSubmit.ClientID%>").attr("disabled", true);
                            }
                            else {
                                IsDuplicateClear = true;
                                if (controlName == "Email") {
                                    $(".error-message-email").hide();
									$(".response-message-email").show();
									$("#<%= btnSubmit.ClientID %>").prop("disabled", false);
                                }
                                else {
                                    $(".error-message-username").hide();
									$(".response-message-username").show();
									$("#<%= btnSubmit.ClientID %>").prop("disabled", false);
                                }
                                if (lookupComplete) {
                                    $("#<%=btnSubmit.ClientID%>").attr("disabled", false);
                                }
                            }
                        },
                        error: function (request, status, error) {
                            if (controlName == "Email") {
                                $(".error-message-email").text("An error occurred. Please try again.").show();
                                $("#<%=btnSubmit.ClientID%>").attr("disabled", true);
                            }
                            else {
                                $(".error-message-username").text("An error occurred. Please try again.").show();
                                $("#<%=btnSubmit.ClientID%>").attr("disabled", true);
                            }
                        }
                    });
            }
            else {
                $(".error-message-username").hide();
                $(".response-message-username").hide();
                $(".error-message-email").hide();
                $(".response-message-email").hide();
                $("#<%=btnSubmit.ClientID%>").attr("disabled", true);
            }
        }

	</script>
    <style>
        .logo-name:hover {
            cursor: pointer;
        }

        .rotating-logo:hover .spin-label {
            color: #5a2ca0;
        }
        /* Base logo container */
        .rotating-logo {
            justify-content: center;
            align-items: center;
            margin: 10px auto;
            width: 100px;
            height: 100px;
            display: flex;
            flex-direction: column;
            align-items: center;
            text-align: center;
            cursor: pointer; /* 👈 This makes the pinwheel show the finger cursor on hover */
        }


        /* Already defined keyframes */
        @keyframes spin {
            from {
                transform: rotate(0deg);
            }

            to {
                transform: rotate(360deg);
            }
        }

        @keyframes spin-reverse {
            from {
                transform: rotate(0deg);
            }

            to {
                transform: rotate(-360deg);
            }
        }

        /* Base logo */
        .rotating-logo img {
            width: 100px;
            height: auto;
            animation: spin 5s linear infinite;
            transition: all 0.3s ease-in-out;
        }

        /* Behaviors */
        .rotating-logo.fast img {
            animation-duration: 0.8s;
        }

        .rotating-logo.slow img {
            animation-duration: 12s;
        }

        .rotating-logo.reverse img {
            animation-name: spin-reverse;
        }

        .rotating-logo.paused img {
            animation-play-state: paused;
        }

        .rotating-logo.burst img {
            animation-duration: 0.4s;
        }
    </style>
    <style>
        .dropdown-wrapper {
            position: relative;
            width: 100%;
        }

        .custom-dropdown {
            width: 100%;
            padding: 10px;
            font-size: 14px;
            border: 1px solid #ced4da;
            border-radius: 5px;
            background-color: #fff;
            color: #495057;
            box-shadow: 0px 2px 5px rgba(0, 0, 0, 0.1);
            outline: none;
            appearance: none;
            cursor: pointer;
        }

            .custom-dropdown:focus {
                border-color: #80bdff;
                box-shadow: 0 0 5px rgba(0, 123, 255, 0.5);
            }

        .dropdown-wrapper::after {
            content: "▼";
            position: absolute;
            top: 50%;
            right: 15px;
            transform: translateY(-50%);
            font-size: 12px;
            color: #495057;
            pointer-events: none;
        }

        .response-message {
            font-size: 20px;
            color: green;
            display: none;
        }

        .error-message {
            color: red;
            font-weight: bold;
            display: none;
        }

        #nonProfit {
            max-height: 350px;
            overflow-y: auto;
            overflow-x: hidden;
            font-size: 16px;
            padding: 12px 20px;
        }

            #nonProfit::-webkit-scrollbar {
                width: 16px; /* wider scrollbar */
            }

            #nonProfit::-webkit-scrollbar-thumb {
                background-color: #888; /* color of scrollbar handle */
                border-radius: 8px; /* rounded corners */
            }

                #nonProfit::-webkit-scrollbar-thumb:hover {
                    background-color: #555; /* color on hover */
                }

        img.img-responsive {
            max-width: 100%;
            height: auto;
            display: inline;
        }

        .m-t-sm.text-center {
            margin-right: 40px;
        }

        @media(min-width: 992px){
            .max-500-width{
                max-width: 500px;
            }
        }
        @media(max-width: 1200px){
            .container,
            .row{
                width: 100% !important;
                margin-left: 0 !important;
                margin-right: 0 !important;
            }
        }
        #btn-NonProfitDropdown
        {
            width: 100%;
    text-align: left;
        }
         #btn-NonProfitDropdown i{
            float:right;
         }
		.circular-mask {
		  width: 80px; /* Adjust as needed */
		  height: 80px;
		  border-radius: 50%;
		  overflow: hidden;
		  display: inline-block;
		}
		.circular-mask img {
		  width: 100%;
		  height: 100%;
		  object-fit: cover;
		}
		.rotate-180 {
  transform: rotate(180deg);
  display: inline-block; /* ensures transform applies correctly */
}
		.container
		{
			padding:0px !important;
		}
/*		.col-12, .col-sm-12, .col-md-8, .col-lg-6
		{
			padding:0px !important;
		}*/
		.panel-body, .member-panel-body
		{
			padding:10px !important;
		}
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="row">
        <div class="col-xs-1 col-sm-2 col-md-3 col-lg-3"></div>
        <div class="container">
            <div class="row justify-content-center">
                <div class="col-12 col-sm-12 col-md-8 col-lg-6">
                    <div id="divStabilityBrand" runat="server" class="middle-box text-center loginscreen animated fadeInDown">
                        <h1 class="loginLogo">
                            <div class="rotating-logo" id="rotatingLogo">
                                <img src="/V1/Images/Logo-Placeholder.png" alt="Stability Logo" />
                            </div>
                            <img class="img-responsive" src="/V1/Images/Logo-Horizontal-cs.png" />
                        </h1>
                        <div class="m-t-sm text-center">
                            <h4>Disaster-Ready Communities</h4>
                            <p>Be the lifeline your community needs.</p>
                        </div>
                    </div>
                    <div class="m-t" role="form">
						<div id="divStabilityRegisterHeader" runat="server">
							<h3>Create an Account</h3>
							Employees, churches or civic organizations can instantly help after a disaster.
						</div>
						<hr />
                        <div runat="server" id="divError" visible="false">
                            <div class="alert alert-danger">
                                <a class="alert-link" href="#">REGISTRATION ERROR!!</a>
                                <p>
                                    <asp:Literal ID="litError" runat="server"></asp:Literal>
                                </p>
                            </div>
                        </div>
                        <div class="row">
                            <div class="form-group col-lg-12 line-s" runat="server" id="divSelectedOrganization">
								<h3>
									<asp:Literal ID="litTeamName" runat="server"></asp:Literal>
								<asp:Image ID="imgLogo" CssClass="m-r-md circular-mask pull-left" runat="server" />
									<br />
									<small>
										<asp:Literal ID="litTeamDescription" runat="server"></asp:Literal>
									</small>
								</h3>
                            </div>
                            <div class="form-group col-lg-12 line-s" runat="server" id="divChooseNonprofit">
                                <label>Find Your Team, Club or Group</label>
                                <br />
                                <small>Leave empty to create your own.</small>
                                <div id="divTeamSelector" class="dropdown m-b-md" runat="server">
                                    <button id="btn-NonProfitDropdown" class="btn btn-outline btn-default nonProfit dropdown-toggle dropdown-volunteer" type="button" data-toggle="dropdown">Select A Team, Club or Group (Optional) <i class="fa fa-sort-down"></i></button>
                                    <ul id="nonProfit" class="dropdown-menu text-center dropdown-volunteer required">
                                        <%=nonProfitDropDown%>
                                    </ul>
                                </div>
                            </div>
                            <input type="hidden" id="hidOrganizationId" runat="server" />
                            <div class="form-group col-lg-12">
                                <label>First Name  <span class="text-danger" style="font-size: 2rem; line-height: 1;">*</span></label>
                                <asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" required="" placeholder="First Name"></asp:TextBox>
                            </div>
                            <div class="form-group col-lg-12">
                                <label>Last Name  <span class="text-danger" style="font-size: 2rem; line-height: 1;">*</span></label>
                                <asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" required="" placeholder="Last Name"></asp:TextBox>
                            </div>
                            <div class="form-group col-lg-12">
								<label for="<%=txtCityState.ClientID%>">City, State <span class="text-danger" style="font-size: 2rem; line-height: 1;">*</span></label>
								<asp:TextBox runat="server" id="txtCityState" CssClass="form-control" required="" ></asp:TextBox>
								<!-- Hidden fields to store selected IDs -->
								<asp:HiddenField ID="hfCityName" runat="server" />
								<asp:HiddenField ID="hfStateName" runat="server" />
                            </div>

                            <div class="form-group col-lg-12">
                                <label>Email Address  <span class="text-danger" style="font-size: 2rem; line-height: 1;">*</span></label>
                                <asp:TextBox type="email" ID="txtEmail" runat="server" onblur="CheckDuplicate('Email', this)" CssClass="form-control" required="" placeholder="Email"></asp:TextBox>
                                <span class="error-message error-message-email">This email address already exists. Do you want to <a href="/SignIn">Sign In</a>?</span>
                                <span class="response-message response-message-email">
                                    <i class="fa fa-check" aria-hidden="true"></i>
                                </span>
                            </div>
                            <div class="form-group col-lg-12">
								<label>Phone Number  
									<span class="text-danger" style="font-size: 2rem; line-height: 1;">*</span>
								</label>
								<asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control" required="" placeholder="(333) 333-3333"></asp:TextBox>
							</div>
                            <div class="form-group col-lg-12">
                                <label>Username  <span class="text-danger" style="font-size: 2rem; line-height: 1;">*</span></label>
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" onblur="CheckDuplicate('Username', this)" required="" placeholder="Username"></asp:TextBox>
                                <span class="error-message error-message-username">This user is already in use.</span>
                                <span class="response-message response-message-username">
                                    <i class="fa fa-check" aria-hidden="true"></i>
                                </span>
                            </div>
                            <div class="form-group col-lg-12">
                                <label>Password  <span class="text-danger" style="font-size: 2rem; line-height: 1;">*</span></label>
                                <asp:TextBox type="password" ID="txtPassword" runat="server" CssClass="form-control" required="" placeholder="Password"></asp:TextBox>
                            </div>
                            <div class="form-group col-lg-12" style="display: flex; align-items: center;">
								<div class="icheckbox_square-green">
									<asp:CheckBox CssClass="i-checks m-r-md" Checked="true" ID="chkMessageOptIn" runat="server" />
								</div>
								<span class="m-l-sm"> Opt to receive SMS messages for new volunteer opportunities
									<small>
										<br />
										By submitting this form and signing up for texts, you consent to receive text messages (e.g. alerts, updates) from Twilio autodialer. Msg & data rates may apply. Msg frequency varies. Unsubscribe at any time by replying STOP or clicking the unsubscribe link (where available). 
										<a href="/PrivacyPolicy.aspx" target="_blank">Privacy Policy & Terms</a>.
									</small>
								</span>
                            </div>
                        </div>
                        <div class="text-center center-block justify-content-center">
                            <div class="row">
                                <div class="col-sm-2"></div>
                                <div class="col-sm-8">
                                    <asp:Button CssClass="btn btn-success btn-block w-lg" runat="server" ID="btnSubmit" OnClick="btnSubmit_Click" Text="Create My Account" OnClientClick="return showSpinner();" />
                                    <button
                                        id="btnLoading"
                                        type="button"
                                        class="btn btn-success btn-block m-b"
                                        disabled
                                        style="display: none;">
                                        <img src="/V1/Images/logo-icon-70x70-white-transparent.png" alt="Loading..." style="width: 24px; height: 24px; animation: spin 1s linear infinite;" />
                                    </button>
                                    <div class="text-muted text-center m-t-lg"><small>Already have an account?</small></div>
                                    <a class="btn btn-sm btn-block btn-info w-lg" href="/SignIn">Sign In</a>
                                </div>
                                <div class="col-sm-2"></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-xs-1 col-sm-2 col-md-3 col-lg-3"></div>
    </div>
    <!-- Meta Pixel Code -->
    <script>
        !function (f, b, e, v, n, t, s) {
            if (f.fbq) return; n = f.fbq = function () {
                n.callMethod ?
                    n.callMethod.apply(n, arguments) : n.queue.push(arguments)
            };
            if (!f._fbq) f._fbq = n; n.push = n; n.loaded = !0; n.version = '2.0';
            n.queue = []; t = b.createElement(e); t.async = !0;
            t.src = v; s = b.getElementsByTagName(e)[0];
            s.parentNode.insertBefore(t, s)
        }(window, document, 'script',
            'https://connect.facebook.net/en_US/fbevents.js');
        fbq('init', '836626721309055');
        fbq('track', 'PageView');
    </script>
    <noscript>
        <img height="1" width="1" style="display: none"
            src="https://www.facebook.com/tr?id=836626721309055&ev=PageView&noscript=1" />
    </noscript>
    <!-- End Meta Pixel Code -->
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const logo = document.getElementById('rotatingLogo');
            const behaviors = ['fast', 'slow', 'paused', 'burst', '']; // random fun
            let isReverse = false; // toggle tracker

            function spinLogo(event) {
                event.stopPropagation(); // 🚫 Prevent redirect via parent click

                // Remove previous classes
                logo.classList.remove('fast', 'slow', 'paused', 'burst', 'reverse');

                // Toggle direction
                isReverse = !isReverse;
                if (isReverse) {
                    logo.classList.add('reverse');
                }

                // Apply one random spin behavior
                const behavior = behaviors[Math.floor(Math.random() * behaviors.length)];
                if (behavior) {
                    logo.classList.add(behavior);
                }
            }

            // Trigger the spin on both events
            logo.addEventListener('click', spinLogo);
            logo.addEventListener('mouseenter', spinLogo);
        });
        function showSpinner() {
            var btn = document.getElementById('<%= btnSubmit.ClientID %>');
            var loadingBtn = document.getElementById('btnLoading');

            // Hide the real ASP.NET button
            btn.style.display = 'none';

            // Show the spinner button
            loadingBtn.style.display = 'inline-block';

            // Trigger ASP.NET postback manually
            __doPostBack('<%= btnSubmit.UniqueID %>', '');

            return false; // Prevent default postback
        }
    </script>
</asp:Content>
