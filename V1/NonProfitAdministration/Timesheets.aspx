<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true"  CodeFile="Timesheets.aspx.cs" Inherits="V1_NonProfitAdministration_Timesheets" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>
	
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
	<link rel="stylesheet" href="/Homer/vendor/fooTable/css/footable.core.min.css" />
	<style>
		.user-detail {
			border: 1px solid #ddd; /* Light gray border */
			background-color: #f9f9f9; /* Subtle light gray background */
			padding: 10px; /* Add some padding inside the div */
			margin-bottom: 10px; /* Add spacing between user-detail divs */
			border-radius: 5px; /* Rounded corners for a softer look */
			font-style: normal;
			font-weight: normal; /* Override inherited bold styles */
		}

		.ui-autocomplete {
			z-index: 1060 !important; /* Ensure it is higher than the Bootstrap modal (z-index: 1050) */
			position: absolute; /* Ensure proper positioning */
			background-color: #fff; /* Ensure visibility */
			border: 1px solid #ccc; /* Add a border for clarity */
			max-height: 200px; /* Limit the height */
			overflow-y: auto; /* Add scroll for long lists */
		}
		.modal {
			z-index: 1050; /* Ensure the modal has the correct z-index */
		}
		.modal-backdrop {
			z-index: 1040; /* Ensure the backdrop is behind the modal */
		}
	</style>
	<link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
	<script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
           <h2 class="no-margins"><i class="fa fa-clock-o"></i> Team Time Summary</h2>
			<small>A lifetime summary of recorded time for all team members in this organization.</small>

			<br /><br />

			<h4><strong>How to read this report.</strong></h4>
			<ol>
				<li>Each row represents a unique team member who has recorded time within this organization.</li>
				<li><strong>Deployments</strong> reflects the total number of unique events or deployments the member has participated in.</li>
				<li><strong>Total Days</strong> reflects the total number of unique days the member has recorded time.</li>
				<li><strong>Total Hours</strong> reflects the lifetime hours worked. If a punch-out record is missing, a default of 8 hours is applied, capped at midnight for that day.</li>
			</ol>
        </div>
    </div>


		<div class="panel-body">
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
			<div class="row">
				<div class="col-xs-12">
					<!-- Search Box -->
					<div class="footable-filter-control input-group" style="margin-bottom:10px;">

						<%-- Child org links (only shown if children exist) --%>
						<asp:Panel ID="pnlChildOrgs" runat="server" Visible="false" CssClass="m-b-md">
							<h5><i class="fa fa-sitemap"></i> Child Organizations</h5>
							<asp:Repeater ID="rptChildOrgs" runat="server">
								<ItemTemplate>
									<a href='/V1/NonProfitAdministration/TimeSheets.aspx?userActionModal=false&organizationId=<%# Eval("OrganizationId") %>' 
									   class="btn btn-xs btn-default m-r-xs m-b-xs">
										<i class="fa fa-users"></i> <%# Eval("Name") %>
									</a>
								</ItemTemplate>
							</asp:Repeater>
						</asp:Panel>

						<%-- Filter dropdown --%>
						<asp:Panel ID="pnlOrgFilter" runat="server" Visible="false" CssClass="form-horizontal m-b-md">
							<div class="form-group">
								<label class="col-sm-2 control-label">Filter By</label>
								<div class="col-sm-4">
									<asp:DropDownList ID="ddlOrgFilter" runat="server" 
										CssClass="form-control m-b"
										AutoPostBack="true"
										OnSelectedIndexChanged="ddlOrgFilter_SelectedIndexChanged">
									</asp:DropDownList>
								</div>
							</div>
						</asp:Panel>

						<input type="text" class="form-control" id="gvTeamTimeListSearch" placeholder="Search team members..." />
						<span class="input-group-btn">
							<button class="btn btn-default" type="button" id="btnClearSearch">
								<i class="fa fa-times"></i>
							</button>
						</span>
					</div>

					<span class="pull-right"><i class="glyphicon glyphicon-time"style='color: #d9534f'></i> = Missing Time Entries</span>

					<asp:GridView ID="gvTeamTimeList" runat="server" AutoGenerateColumns="false"
						CssClass="footable table table-striped"
						UseAccessibleHeader="true"
						data-paging="true"
						data-filtering="true"
						data-sorting="true"
						data-filter="#gvTeamTimeListSearch">
						<HeaderStyle CssClass="footable-header" />
						<Columns>	
							<asp:TemplateField HeaderText="" ItemStyle-CssClass="col-xs-1" HeaderStyle-CssClass="col-xs-1">
								<ItemTemplate>
									<a href='/V1/Profile/Time.aspx?userid=<%# Eval("UserId") %>' target="_blank" title='<%# (bool)Eval("HasClockingIssue") ? "Clock-out missing" : "View Time" %>'>
										<span class="glyphicon glyphicon-time" style='color: <%# (bool)Eval("HasClockingIssue") ? "#d9534f" : "#5cb85c" %>'></span>
									</a>
								</ItemTemplate>
							</asp:TemplateField>
							<asp:BoundField DataField="Lastname" HeaderText="Last Name"
								ItemStyle-CssClass="col-xs-3"
								HeaderStyle-CssClass="col-xs-3"
								SortExpression="Lastname" />
							<asp:BoundField DataField="Firstname" HeaderText="First Name"
								ItemStyle-CssClass="col-xs-3"
								HeaderStyle-CssClass="col-xs-3"
								SortExpression="Firstname" />
							<asp:BoundField DataField="TotalDeployments" HeaderText="Deployments"
								ItemStyle-CssClass="col-xs-2"
								HeaderStyle-CssClass="col-xs-2"
								SortExpression="TotalDeployments" />
							<asp:BoundField DataField="TotalDays" HeaderText="Total Days"
								ItemStyle-CssClass="col-xs-2"
								HeaderStyle-CssClass="col-xs-2"
								SortExpression="TotalDays" />
							<asp:BoundField DataField="TotalHours" HeaderText="Total Hours"
								DataFormatString="{0:N2}"
								ItemStyle-CssClass="col-xs-2"
								HeaderStyle-CssClass="col-xs-2"
								SortExpression="TotalHours" />
							<asp:BoundField DataField="TotalImpact" HeaderText="Impact"
								DataFormatString="{0:C}"
								ItemStyle-CssClass="col-xs-2"
								HeaderStyle-CssClass="col-xs-2"
								SortExpression="TotalImpact" />
						</Columns>
					</asp:GridView>
				</div>
			</div>
		</div>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
	
	<script src="/Homer/vendor/iCheck/icheck.min.js"></script>
	<script src="/Homer/vendor/sparkline/index.js"></script>
	<script src="/Homer/vendor/fooTable/dist/footable.all.min.js"></script>
	<script>
		$(document).ready(function () {
			try {
				var table = $('#ContentPlaceHolder1_gvTeamTimeList');

				// Add average columns to header
				table.find('thead tr').append('<th class="col-xs-2">Avg Hours/Day</th>');
				table.find('thead tr').append('<th class="col-xs-2">Avg Hours/Deployment</th>');

				// Calculate and append averages BEFORE prepending the # column
				table.find('tbody tr').each(function () {
					var $cells = $(this).find('td');
					var deployments = parseFloat($cells.eq(2).text().replace(/,/g, '')) || 0;
					var totalDays = parseFloat($cells.eq(3).text().replace(/,/g, '')) || 0;
					var totalHours = parseFloat($cells.eq(4).text().replace(/,/g, '')) || 0;

					var avgPerDay = totalDays > 0 ? (totalHours / totalDays).toFixed(2) : '0.00';
					var avgPerDeployment = deployments > 0 ? (totalHours / deployments).toFixed(2) : '0.00';

					$(this).append('<td class="col-xs-2">' + avgPerDay + '</td>');
					$(this).append('<td class="col-xs-2">' + avgPerDeployment + '</td>');
				});

				// Now prepend the # column
				table.find('thead tr').prepend('<th class="col-xs-1">#</th>');
				table.find('tbody tr').each(function (index) {
					$(this).prepend('<td class="col-xs-1">' + (index + 1) + '</td>');
				});


				table.find('thead th:eq(0)').attr('data-type', 'numeric');
				table.find('thead th:eq(1)').attr('data-type', 'alpha').attr('data-sort-initial', 'ascending');
				table.find('thead th:eq(2)').attr('data-type', 'alpha');
				table.find('thead th:eq(3)').attr('data-type', 'numeric').attr('data-hide', 'phone');
				table.find('thead th:eq(4)').attr('data-type', 'numeric');
				table.find('thead th:eq(5)').attr('data-type', 'numeric');
				table.find('thead th:eq(6)').attr('data-type', 'numeric').attr('data-hide', 'phone');
				table.find('thead th:eq(7)').attr('data-type', 'numeric').attr('data-hide', 'phone');
				table.find('thead th:eq(8)').attr('data-type', 'numeric').attr('data-hide', 'phone');

				table.footable({
					sort: true,
					filter: {
						enabled: true,
						input: '#gvTeamTimeListSearch',
						timeout: 300,
						minimum: 1
					},
					paginate: true,
					pageSize: 3000
				});

				$('#btnClearSearch').on('click', function () {
					$('#gvTeamTimeListSearch').val('');
					table.trigger('footable_filter', { filter: '' });
				});
			} catch (e) {
				console.log('FooTable init error: ' + e);
			}
		});
		</script>
</asp:Content>
