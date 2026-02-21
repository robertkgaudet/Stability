<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LandingPage.aspx.cs" Inherits="V1_LandingPage" %>
<%@ Register Src="~/V1/UserControls/SpinningLogo.ascx" TagPrefix="uc1" TagName="SpinningLogo" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
	<meta name="viewport" content="width=device-width, initial-scale=1">

    <title>Stability for Teams Landing Page</title>
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://unicons.iconscout.com/release/v4.0.8/css/line.css">

    <style>
        html, body { height: 100%; margin: 0; font-family: "Segoe UI", Arial, sans-serif; }
        body {
            background-color: #000; /* fallback if no bg image/video */
            background-size: cover;
            background-position: center center;
            background-repeat: no-repeat;
            background-attachment: fixed;
        }

        .bg-video, .bg-image {
            position: fixed;
            top: 0; left: 0;
            width: 100vw; height: 100vh;
            z-index: 0;
        }
        .bg-video { object-fit: cover; }
        .bg-image { background-size: cover; background-position: center center; }

		/* Dark overlay for moody feel */
		.bg-darken {
			position: fixed;
			top: 0; left: 0;
			width: 100vw; height: 100vh;
			background: rgba(93, 46, 145, 0.4); /* 50% black for strong darkening */
			z-index: 1;
		}

        .landing-container {
            position: relative;
            z-index: 2; /* above dark overlay */
            max-width: 1000px;
            margin: 60px auto;
            text-align: center;
            color: #fff;
            min-height: calc(100vh - 120px);
        }

        .landing-header { margin-bottom: 30px; }
        .landing-header h1 { font-weight: bold; text-shadow: 0 2px 6px rgba(0,0,0,0.6); }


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
		.trackTime
		{
			background: #3b82f6;
		}

		/* Container (desktop) */
		.buttons {
			display: flex;
			flex-wrap: wrap;
			justify-content: center;
		}
		.buttons.dimmed { opacity: 0.45; }

		/* Mobile (<=768px): two columns, with first button spanning both */
		@media (max-width: 768px) {
		  .buttons {
			display: grid;
			grid-template-columns: repeat(2, minmax(0, 1fr));
			gap: 12px;
			padding: 0 12px;
		  }

		  .btn-stability {
			box-sizing: border-box;
			width: 100% !important;
			margin: 0 !important;      /* gap handles spacing */
			height: 160px;             /* a bit shorter on mobile */
			font-size: 18px;
		  }
		  .btn-stability i { font-size: 36px; }

		  /* First card spans both columns (full width hero) */
		  .buttons .btn-stability:first-child {
			grid-column: 1 / -1;
			height: 170px;             /* optional: make the hero a touch taller */
		  }
		}

		/* Tiny phones ONLY: single column, smaller type to avoid overflow
		   Lower the breakpoint so normal phones (≥360–390px wide) stay 2-up */
		@media (max-width: 350px) {
		  .buttons {
			grid-template-columns: 1fr;
			padding: 0 8px;            /* a little side breathing room */
			gap: 10px;
		  }
		  .btn-stability {
			height: 150px;
			font-size: 16px;
		  }
		  .btn-stability i { font-size: 32px; }
		}

        .auth-gate {
            position: fixed;
            top: 0; left: 0; width: 100vw; height: 100vh;
            z-index: 3;
            display: flex; align-items: center; justify-content: center;
            background: transparent;
        }
        .auth-card {
            background: rgba(255,255,255,0.98);
            color: #222;
            padding: 22px 26px;
            border-radius: 10px;
            box-shadow: 0 6px 18px rgba(0,0,0,0.25);
        }
        .auth-card a {
            font-size: 18px;
            margin: 0 12px;
            font-weight: bold;
            color: #5d2e91;
        }
        .auth-card a:hover { color: #4a2373; text-decoration: none; }

		.user-profile{
			position: static;      /* not fixed */
			align-items: center; /* Vertically center the content */
			justify-content: center; /* Horizontally center the content */
			margin-bottom: 12px;
			display:flex; align-items:center;
			font-size:14px; font-weight:500;
			color: rgba(255,255,255,0.85);
		}
		@media (max-width:768px){
		  .user-profile{ float:none; justify-content:center; }
		}


		.user-avatar {
			width: 32px;
			height: 32px;
			border-radius: 50%;
			object-fit: cover;
			margin-right: 8px;
			border: 2px solid rgba(255,255,255,0.6);
			box-shadow: 0 1px 4px rgba(0,0,0,0.4);
		}

		.user-welcome {
			margin-right: 6px;
		}

		.user-profile .signout-link {
			color: rgba(255,255,255,0.75);
			text-decoration: none;
			margin-left: 4px;
			transition: color .2s ease;
		}
		.user-profile .signout-link:hover {
			color: #fff;
			text-decoration: underline;
		}
		a{color:white;}
		 #splash-screen {
			position: fixed;
			inset: 0;
			background-color: rgba(67, 40, 116, 0.9); /* Stability purple at 50% opacity */
			display: flex;
			flex-direction: column;
			justify-content: center;
			align-items: center;
			z-index: 9999;
			color: white;
			text-align: center;
			font-family: "Segoe UI", sans-serif;
			transition: opacity 0.8s ease;
			}

			#splash-screen img {
			width: 100px;
			height: 100px;
			margin-bottom: 20px;
			animation: spin 2s linear infinite;
			}

			#splash-screen h1 {
			margin: 0;
			font-size: 1.8em;
			font-weight: bold;
			}

			#splash-screen p {
			font-size: 1em;
			margin-top: 5px;
			opacity: 0.9;
		}
    </style>

    <asp:PlaceHolder ID="BgMedia" runat="server" />
</head>
<body>
    <!-- darken overlay sits above background but below everything else -->
    <div class="bg-darken"></div>

    <form runat="server">
        <div class="landing-container">
            <div class="landing-header">
                <h1>Control Panel</h1>
				<h4 style="margin-bottom:0px;">Welcome to Stability for Teams</h4>
            </div>
			<!-- User profile bar (only when logged in) -->

			<asp:LoginView runat="server" ID="loginView">
				<LoggedInTemplate>
					<div class="user-profile">
						<asp:Image ID="UserAvatar" runat="server" CssClass="user-avatar" />
						<span class="user-welcome">
							Welcome, <asp:HyperLink ID="hypUsername" runat="server"></asp:HyperLink>
						</span>
						· <a href="/V1/SignOut.aspx" class="signout-link">Sign Out</a>
					</div>
				</LoggedInTemplate>
			</asp:LoginView>

            <div id="Buttons" runat="server" class="buttons">
                <asp:HyperLink ID="hypTrackTime" CssClass="btn-stability trackTime" runat="server"><i class="uil uil-clock"></i>Track Time</asp:HyperLink>
                <asp:HyperLink ID="hypMyTeam" CssClass="btn-stability" runat="server"><i class="uil uil-shield-check"></i>View My Team</asp:HyperLink>
                <asp:HyperLink ID="hypVolunteerOpenings" CssClass="btn-stability" runat="server"><i class="uil uil-briefcase-alt"></i>Volunteer Openings</asp:HyperLink>
				<asp:HyperLink ID="hypTeamBoard" CssClass="btn-stability" runat="server"><i class="uil uil-user-square"></i>Team Board</asp:HyperLink>
                <asp:HyperLink ID="hypTodaysBrief" CssClass="btn-stability" runat="server"><i class="uil uil-newspaper"></i>Today's Brief</asp:HyperLink>
				<asp:HyperLink ID="hypCommunityVolunterability" CssClass="btn-stability" runat="server"><i class="uil uil-heart-medical"></i>Vulnerability Brief</asp:HyperLink>
				<asp:HyperLink ID="hypDonate" CssClass="btn-stability" runat="server"><i class="uil uil-heart-sign"></i>Donate</asp:HyperLink>
                <asp:HyperLink ID="hypGetHelp" CssClass="btn-stability" runat="server"><i class="uil uil-life-ring"></i>Ask for Help</asp:HyperLink>
            </div>

            <asp:LoginView runat="server">
                <AnonymousTemplate>
                    <div class="auth-gate">
                        <div class="auth-card">
                            <div style="margin-bottom:8px; font-weight:600;">Please sign in to access team tools</div>
                            <div>
                                <a href="/SignIn?returnUrl=V1/LandingPage.aspx">Sign In</a> |
                                <a href="/Register">Register</a>
                            </div>
                        </div>
                    </div>
                </AnonymousTemplate>
            </asp:LoginView>
				<uc1:SpinningLogo ID="SpinningLogo1" runat="server" LogoSizeCssClass="logo-100" /><asp:Literal ID="litNewCount" runat="server"></asp:Literal>
        </div>
		<div id="splash-screen" style="display:none;">
			<img src="/V1/Images/pinwheel.png" alt="Loading..." />
			<h1>Loading...</h1>
			<p>Please wait while we prepare your team dashboard</p>
		</div>
    </form>
	<script>
		document.addEventListener("DOMContentLoaded", function () {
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

			// Attach click handler to show splash when buttons are clicked
			var buttons = document.querySelectorAll(".btn-stability");
			for (var i = 0; i < buttons.length; i++) {
				buttons[i].addEventListener("click", function () {
					if (splash) {
						splash.style.display = "flex";
						splash.style.opacity = "1";
					}
				});
			}

			var video = document.querySelector(".bg-video");
			if (video) {
				video.playbackRate = 0.5; // 0.5x speed (slow motion)
			}

			var v = document.querySelector(".bg-video");
			if (!v) return;
			v.playbackRate = 0.5; // optional slow motion
			var tryPlay = function () { v.play().catch(function () { }); };
			v.addEventListener("canplay", tryPlay);
			v.addEventListener("loadedmetadata", tryPlay);
			tryPlay();
		});
	</script>

</body>
</html>
