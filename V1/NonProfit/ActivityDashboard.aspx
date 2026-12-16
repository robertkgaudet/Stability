<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true" CodeFile="ActivityDashboard.aspx.cs" Inherits="V1_NonProfit_ActivityDashboard" %>
<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ Register Src="~/V1/UserControls/ActivityDashboard.ascx" TagPrefix="uc1" TagName="ActivityDashboard" %>
<%@ Register Src="~/V1/UserControls/SpinningLogo.ascx" TagPrefix="uc1" TagName="SpinningLogo" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">	<meta name="viewport" content="width=device-width, initial-scale=1">
	<link rel="stylesheet" href="/homer/vendor/fooTable/css/footable.core.min.css" />	<script type="text/javascript">

		$(document).ready(function () {
			$('.table').footable({
				columns: [
					{ name: "BeginDate", type: "date" },
					{ name: "EndDate", type: "date" }
				]
			});

		});	
</script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	
				<uc1:TeamHeader runat="server" ID="ucTeamHeader" />
				<uc1:ActivityDashboard runat="server" ID="ucActivityDashboard" />

					<div class="m-t-md">
						<div class="animate-panel">
							<div class="row">
								<div class="col-xs-12 col-sm-6">
									<div class="panel-header hbuilt" style="background-color:#ededed;">
										<asp:Image ID="imgCard" runat="server" Width="20" /> <%=_teamName%>
									</div>
									<br />
									<div class="row">
										<div class="col-xs-6 col-md-6">
											<div class="hpanel">
												<div class="panel-body">
													<div class="stats-title pull-left">
														<h4>Active Deployments</h4>
													</div>
													<div class="stats-icon pull-right">
														<i class="fa fa-street-view fa-4x text-success"></i>
													</div>
													<div class="m-t-xl">
														<h1 class="text-success"><asp:Label id="lblCauseCount" runat="server"></asp:Label></h1>
														<small>
															Deployments are the first step to helping your community. <strong>Team members engage</strong> and all activity happen when you are deployed.
														</small>
														<asp:HyperLink ID="hypNewDeployment" CssClass="btn btn-block btn-success m-t-lg btn-sm" Visible="false" runat="server" Text="Add A Deployment"></asp:HyperLink>
													</div>
												</div>
											</div>
										</div>
										<div class="col-xs-6 col-md-6">
											<div class="hpanel stats">
												<div class="panel-body h-200">
													<div class="stats-title pull-left">
														<h4>Team Members</h4>
													</div>
													<div class="stats-icon pull-right">
														<i class="fa fa-id-badge text-success fa-4x"></i>
													</div>
													<div class="clearfix"></div>
													<div class="flot-chart">
														<div class="flot-chart-content" id="flot-team-chart"></div>
													</div>
													<div class="m-t-xs">
														<div class="row">
															<div class="col-xs-12">
																<small class="stat-label">Team Member Count</small>
																<h4><asp:Label id="lblTeamCount" runat="server"></asp:Label></h4>
															</div>
														</div>
													</div>
												</div>
											</div>
										</div>
									</div>
									<div class="col-xs-12 text-right no-padding">
										<small class="muted">
											Impact tracked by Stability.org <uc1:SpinningLogo ID="SpinningLogo4" runat="server" LogoSizeCssClass="logo-30" /><asp:Literal ID="Literal3" runat="server"></asp:Literal>
										</small>
									</div>
								</div>
								<div class="col-xs-12 col-sm-6">
									<div class="hpanel stats">
										<div class="panel-header hbuilt" style="background-color:#ededed;">
											<asp:Image ID="imgLogo" runat="server" Width="20" /> <%=_teamName%>
										</div>
										<div class="panel-body p-sm">
											<h3 class="m-0">Lifetime Team Impact</h3>
											<div>
												<div class="stats-icon pull-right">
													<i class="fa fa-bolt text-success fa-4x"></i>
												</div>
												<span class="font-bold no-margins">
													Why Track Time and Impact?
												</span>
												<small>
													It's important to track every minute of donated time because your time can help your local community to be reimbursed for public projects by FEMA.
													<b>The more qualified time you donate, the more your community can earn.</b>
												</small>
											</div>
											<div class="row m-t-sm">
												<div class="row m-t-sm">
													<div class="col-xs-6 m-b-lg">
														<h3 class="no-margins font-extra-bold text-success">
															<asp:Label ID="lblContributingMembers" runat="server" />
															<small class="text-success font-bold">MEMBERS</small>
														</h3>
														<div class="font-bold"><i class="fa fa-level-up text-success"></i> CONTRIBUTED TIME</div>
													</div>
													<div class="col-xs-6 m-b-lg">
														<h3 class="no-margins font-extra-bold text-success">
															<asp:Label ID="lblTotalDeployments" runat="server" />
															<small class="text-success font-bold">DEPLOYMENTS</small>
														</h3>
														<div class="font-bold"><i class="fa fa-level-up text-success"></i> PARTICIPATED IN</div>
													</div>
													<div class="col-xs-6 m-b-lg">
														<h3 class="no-margins font-extra-bold text-success">
															<asp:Label ID="lblTotalDays" runat="server" />
															<small class="text-success font-bold">DAYS</small>
														</h3>
														<div class="font-bold"><i class="fa fa-level-up text-success"></i> VOLUNTEERED</div>
													</div>
													<div class="col-xs-6 m-b-lg">
														<h3 class="no-margins font-extra-bold text-success">
															<asp:Label ID="lblHours" runat="server" />
															<small class="text-success font-bold">HOURS</small>
														</h3>
														<div class="font-bold"><i class="fa fa-level-up text-success"></i> WORKED</div>
													</div>
													<div class="col-xs-12 m-b-lg">
														<h3 class="no-margins font-extra-bold text-success">
															<asp:Label ID="lblOffset" runat="server" />
														</h3>
														<div class="font-bold"><i class="fa fa-level-up text-success"></i> POTENTIAL OFFSET</div>
													</div>
												</div>
												 <div class="col-xs-12 text-right no-padding">
													<small class="muted">
														Impact tracked by Stability.org <uc1:SpinningLogo ID="SpinningLogo1" runat="server" LogoSizeCssClass="logo-30" /><asp:Literal ID="litNewCount" runat="server"></asp:Literal>
													</small>
												</div>
											</div>
										</div>
									</div>
								</div>
							</div>
							<div class="row">
								<div class="col-xs-12 col-sm-12 col-md-12 col-lg-12">
									<div class="hpanel stats">
										<div class="panel-body h-200 list">
											<div class="stats-title pull-left">
												<h4>Future Scheduling</h4>
											</div>
											<div class="stats-icon pull-right">
												<i class="fa fa-calendar-check-o text-success fa-4x"></i>
											</div>
											<div class="m-t-xl">
												<span class="font-bold no-margins">
													Team Members Available Over Next 6 Weeks
												</span>
												<br/>
												<div class="hpanel">
													<div class="panel-body">
														<div>
															<canvas id="lineOptions" height="140"></canvas>
														</div>
													</div>
												</div>
											</div>
										</div>
									</div>
								</div>
							</div>
							<div class="row">
								<div class="col-xs-12 col-sm-12 col-md-12 col-lg-12">
									<div class="panel-header hbuilt" style="background-color:#ededed;">
										<asp:Image ID="imgDeployedCommunities" runat="server" Width="20" /> <%=_teamName%>
									</div>
									<div class="hpanel stats">
										<div class="panel-body h-200 list">
											<div class="stats-title pull-left">
												<h4>Deployed Communities</h4>
											</div>
											<div class="stats-icon pull-right">
												<i class="fa fa-dot-circle-o text-success fa-4x"></i>
											</div>
											<div class="m-t-xl">
												<span class="font-bold no-margins">
													States and Counties
												</span>
												<br/>
												<small>
													<asp:Literal ID="litStatesCounties" runat="server"></asp:Literal>
												</small>
											</div>
											<div class="col-xs-12 text-right no-padding">
												<small class="muted">
													Impact tracked by Stability.org <uc1:SpinningLogo ID="SpinningLogo2" runat="server" LogoSizeCssClass="logo-30" /><asp:Literal ID="Literal1" runat="server"></asp:Literal>
												</small>
											</div>
										</div>
									</div>
								</div>
							</div>
							<div class="row">
								<div class="col-xs-12">
									<div class="panel-header hbuilt" style="background-color:#ededed;">
										<asp:Image ID="imgDeploymentsLogo" runat="server" Width="20" /> <%=_teamName%>
									</div>
									<div class="hpanel">
										<div class="panel-body no-padding">
											<div class="table-responsive">
												<input type="text" class="form-control input-sm m-b-md" id="filter" placeholder="Search in table">
												<table class="footable table table-striped toggle-arrow-tiny" data-filter=#filter>
													<thead>
														<tr>
															<th data-toggle="true">Hours</th>
															<th>$ Offset</th>
															<th>Deployment</th>
															<th data-hide="phone,tablet">Team Members With Recorded Time</th>
															<th data-hide="phone,tablet">Days With Recorded Time</th>
															<th data-hide="phone,tablet">Days Deployed</th>
															<th data-hide="phone,tablet" data-name="BeginDate">Begin</th>
															<th data-hide="phone,tablet" data-name="EndDate">End</th>
														</tr>
													</thead>
													<tbody>
														<asp:Repeater ID="rptActiveCampaigns" runat="server" OnItemDataBound="rptActiveCampaigns_ItemDataBound">
															<ItemTemplate>
																<tr>
																	<td runat="server" id="td1"><asp:label CssClass="text-muted" ID="lblHours" runat="server"></asp:label></td>
																	<td runat="server" id="td3"><asp:label CssClass="text-muted" ID="lblOffset" runat="server"></asp:label></td>
																	<td><span class="text-success"><asp:HyperLink CssClass="text-muted" ID="hypCauseName" runat="server"></asp:HyperLink></span></td>
																	<td runat="server" id="td2"><asp:label CssClass="text-muted" ID="lblNumbers" runat="server"></asp:label></td>
																	<td runat="server" id="td4"><asp:label CssClass="text-muted" ID="lblDays" runat="server"></asp:label></td>
																	<td><asp:label CssClass="text-muted" ID="lblDeploymentLength" runat="server"></asp:label></td>
																	<td runat="server" id="tdBeginDate"><asp:label CssClass="text-muted" ID="lblBeginDate" runat="server"></asp:label></td>
																	<td runat="server" id="tdEndDate"><asp:label CssClass="text-muted" ID="lblEndDate" runat="server"></asp:label></td>
																</tr>
															</ItemTemplate>
														</asp:Repeater>
													</tbody>
												</table>
											</div>
											<div class="col-xs-12 text-right no-padding">
												<small class="muted">
													Impact tracked by Stability.org <uc1:SpinningLogo ID="SpinningLogo3" runat="server" LogoSizeCssClass="logo-30" /><asp:Literal ID="Literal2" runat="server"></asp:Literal>
												</small>
											</div>
										</div>
									</div>
								</div>
							</div>
							<div class="row">
							</div>
						</div>
					</div>
	
	<script src="/Homer/vendor/jquery-ui/jquery-ui.min.js"></script>
	<script src="/Homer/vendor/jquery-flot/jquery.flot.js"></script>
	<script src="/Homer/vendor/jquery-flot/jquery.flot.resize.js"></script>
	<script src="/Homer/vendor/jquery-flot/jquery.flot.pie.js"></script>
	<script src="/Homer/scripts/charts.js"></script>
	<script src="/Homer/vendor/chartjs/Chart.min.js"></script>
	<script src="/Homer/vendor/sparkline/index.js"></script>
	<script src="/Homer/vendor/fooTable/dist/footable.all.min.js"></script>

	<script>
		$(document).ready(function () {

			/**
			 * Flot charts line data and options
			 */
			var chartIncomeData = [
				{
					label: "line",
					data: [[1, 10], [2, 26], [3, 16], [4, 36], [5, 32], [6, 51]]
				}
			];

			var chartIncomeOptions = {
				series: {
					lines: {
						show: true,
						lineWidth: 0,
						fill: true,
						fillColor: "#64cc34"

					}
				},
				colors: ["#62cb31"],
				grid: {
					show: false
				},
				legend: {
					show: false
				}
			};

			$.plot($("#flot-team-chart"), chartIncomeData, chartIncomeOptions);



			var lineData = {
				labels: [<%=availableDates%>],
				datasets: [

					{
						label: "Team Member Count",
						backgroundColor: 'rgba(98,203,49, 0.5)',
						pointBorderWidth: 1,
						pointBackgroundColor: "rgba(98,203,49,1)",
						pointRadius: 3,
						pointBorderColor: '#ffffff',
						borderWidth: 1,
						data: [<%=teamCounts%>]
					},
					{
						label: "Deplyment Members Needed",
						backgroundColor: 'rgba(220,220,220,0.5)',
						pointBorderWidth: 1,
						pointBackgroundColor: "rgba(98,203,49,1)",
						pointRadius: 3,
						pointBorderColor: '#ffffff',
						borderWidth: 1,
						data: [22, 44, 67, 43, 76, 45]
					}
					//,
					//{
					//	label: "Dt 2",
					//	backgroundColor: 'rgba(220,220,220,0.5)',
					//	borderColor: "rgba(220,220,220,0.7)",
					//	pointBorderWidth: 1,
					//	pointBackgroundColor: "rgba(220,220,220,1)",
					//	pointRadius: 3,
					//	pointBorderColor: '#ffffff',
					//	borderWidth: 1,
					//	data: [22, 44, 67, 43, 76, 45, 12]
					//}
				]
			};

			var lineOptions = {
				responsive: true
			};

			var ctx = document.getElementById("lineOptions").getContext("2d");
			new Chart(ctx, { type: 'line', data: lineData, options: lineOptions });
		});
	</script>









				<uc1:TeamFooter runat="server" ID="ucTeamFooter" />


</asp:Content>