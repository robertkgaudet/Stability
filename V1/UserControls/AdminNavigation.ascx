<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AdminNavigation.ascx.cs" Inherits="V1_UserControls_AdminNavigation" %>

<!-- ── Sub-menu styles ───────────────────────────────────────────── -->
<!-- Bootstrap 3 has dropdowns built in but NOT nested sub-menus.    -->
<!-- These ~20 lines add that, matching Homer's existing font/border  -->
<!-- conventions without introducing any color.                       -->

<style>
    /* ── Positioning & base ─────────────────────────────────── */
    #AdminNav {
        position: fixed;
        top: 58px;
        left: 0;
        right: 0;
        z-index: 999;
        margin: 0;
        background-color: #fff;
		text-align:center;
		height:35px !important;
    }

    /* ── Kill Bootstrap 3 navbar height/padding ─────────────── */
    #AdminNav.navbar {
        min-height: 0 !important;
        padding-top: 0 !important;
        padding-bottom: 0 !important;
        margin-bottom: 0 !important;
		height:35px !important;
    }

    #AdminNav .navbar-header {
        min-height: 0 !important;
		height:35px !important;
    }

    #AdminNav .navbar-collapse.navbar-collapse {
        min-height: 0 !important;
        height: auto !important;
        padding-top: 0 !important;
        padding-bottom: 0 !important;
		height:35px !important;
    }

    /* ── Nav items ──────────────────────────────────────────── */
    #AdminNav .navbar-nav {
        float: none;
        display: inline-block;
        font-size: 16px !important;
        color: #2f3536;
    }

	#AdminNav .navbar-nav > li > a,
	#AdminNav .navbar-nav > li > a:hover,
	#AdminNav .navbar-nav > li > a:active {
		font-size: 16px !important;
		color: #2f3536;
		padding: 5px 10px 5px 0px !important;
		line-height: 1.2 !important;
		height:35px !important;
	}

    /* ── Dropdown menus ─────────────────────────────────────── */
    #AdminNav .dropdown-menu {
        top: 50px;
        margin-top: 0;
        font-size: 16px !important;
        color: #2f3536;
    }

    #AdminNav .dropdown-submenu > .dropdown-menu {
        top: 0;
        margin-bottom: 10px;
    }

    /* ── Container / collapse padding ──────────────────────── */
    #AdminNav .container-fluid,
    #AdminNav #main-nav-collapse {
        padding-left: 0 !important;
        padding-right: 0 !important;
    }

    /* ── Hamburger toggle ───────────────────────────────────── */
    #AdminNav .navbar-toggle {
        border-color: #ccc;
    }

    #AdminNav .navbar-toggle .icon-bar {
        background-color: #333;
    }

	@media (min-width: 768px) {
		#wrapper {
			padding-top: 40px;
		}
	}

    /* ── Nested sub-menu (fly out right) ────────────────────── */
    .dropdown-submenu { position: relative; }

    .dropdown-submenu > .dropdown-menu {
        top: 0;
        left: 100%;
        margin-top: -1px;
        border-radius: 0 4px 4px 4px;
    }

    .dropdown-submenu.pull-left > .dropdown-menu {
        left: -100%;
        border-radius: 4px 0 4px 4px;
    }

    .dropdown-submenu > a .caret {
        border-top: 4px solid transparent;
        border-bottom: 4px solid transparent;
        border-left: 4px solid;
        border-right: none;
        margin-top: 5px;
        margin-left: 5px;
    }

    .dropdown-submenu:hover > .dropdown-menu,
    .dropdown-submenu.open > .dropdown-menu { display: block; }
	@media (max-width: 767px) {
    #AdminNav {
        display: none !important;
    }
}

</style>
<nav class="navbar navbar-default-admin-nave" id="AdminNav" role="navigation" style="margin-bottom:10px; padding-bottom:0px !important;">
  <div class="container-fluid">

    <!-- Hamburger toggle for mobile -->
    <div class="navbar-header" style="padding-bottom:0px !important;">
      <button type="button" class="navbar-toggle collapsed" style="padding-bottom:0px !important;"
              data-toggle="collapse" 
              data-target="#main-nav-collapse" 
              aria-expanded="false">
        <span class="sr-only">Toggle navigation</span>
        <span class="icon-bar"></span>
        <span class="icon-bar"></span>
        <span class="icon-bar"></span>
      </button>
    </div>

    <!-- Collapsible nav links -->
    <div class="collapse navbar-collapse" id="main-nav-collapse" style="padding-bottom:0px !important;">
      <ul class="nav navbar-nav" style="padding-bottom:0px !important;">
		
        <!-- Plain link -->
        <li class="dropdown">
			<a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button"
				aria-haspopup="true" aria-expanded="false">Team Settings <span class="caret"></span></a>
			<ul class="dropdown-menu">
				<li>
					<asp:HyperLink ID="hypTeamSettings" CssClass="dropdown-toggle" data-toggle="dropdown" role="button" aria-haspopup="true" aria-expanded="false" runat="server" Text="Team Settings"></asp:HyperLink>
				</li>
				<li>
					<asp:HyperLink ID="hypTeamTimeSummary" runat="server" Text="Team Time Summary"></asp:HyperLink>
				</li>
			</ul>
		</li>

        <!-- Dropdown with a nested sub-menu -->
        <li class="dropdown">
          <a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button"
             aria-haspopup="true" aria-expanded="false">
            Deployments <span class="caret"></span>
          </a>
          <ul class="dropdown-menu">
            <li>
				<asp:HyperLink ID="hypAddDeployment" runat="server">Create Deployment +</asp:HyperLink>
            </li>
            <li>
				<asp:HyperLink ID="hypViewDeployments" runat="server">View Deployments</asp:HyperLink>
            </li>
           <%-- <li class="dropdown-submenu">
              <a href="#" tabindex="-1">Software <span class="caret"></span></a>
              <ul class="dropdown-menu">
                <li><a href="#">Web Apps</a></li>
                <li><a href="#">Mobile Apps</a></li>
                <li class="dropdown-submenu">
                  <a href="#" tabindex="-1">Platforms <span class="caret"></span></a>
                  <ul class="dropdown-menu">
                    <li><a href="#">Cloud</a></li>
                    <li><a href="#">On-Premise</a></li>
                  </ul>
                </li>
              </ul>
            </li>--%>
          </ul>
        </li>
		<li class="dropdown">
			<a href="#" class="dropdown-toggle" data-toggle="dropdown" role="button"
			aria-haspopup="true" aria-expanded="false">
			Impact Reports<span class="caret"></span>
			</a>
			<ul class="dropdown-menu">
				<li>
					<asp:HyperLink ID="hypTodaysImpact" runat="server">Todays Impact</asp:HyperLink>
				</li>
				<li>
					<asp:HyperLink ID="hypOverallImpact" runat="server">Overall Impact</asp:HyperLink>
				</li>
			</ul>
		</li>
		<li class="m-l-sm"><small><a href="#"> Admin Toolbar <i class="fa fa-lock"></i> </a></small></li>
      </ul>
    </div><!-- /.navbar-collapse -->
  </div><!-- /.container-fluid -->
</nav>


<!-- ── Sub-menu click support (touch / keyboard) ─────────────────── -->
<!-- jQuery is already loaded by Homer — this just adds tap-to-open   -->
<!-- on mobile where hover doesn't fire.                              -->
<script>
  $(function () {
    // Open sub-menus on click (touch-friendly), stop event bubbling
    // so the parent dropdown doesn't close.
    $(document).on('click', '.dropdown-submenu > a', function (e) {
      var $sub = $(this).next('.dropdown-menu');
      // Close any sibling open sub-menus first
      $(this).closest('.dropdown-menu')
             .find('.dropdown-submenu.open')
             .not($(this).parent())
             .removeClass('open');
      $(this).parent().toggleClass('open');
      e.stopPropagation();
      e.preventDefault();
    });
  });
</script>