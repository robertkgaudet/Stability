<%@ Page Title="" Language="C#" MasterPageFile="~/V1/MasterPages/Homer.master" AutoEventWireup="true"  CodeFile="LocationsMapping.aspx.cs" Inherits="V1_NonProfit_LocationsMapping" %>

<%@ Register Src="~/V1/UserControls/TeamHeader2.ascx" TagPrefix="uc1" TagName="TeamHeader" %>
<%@ Register Src="~/V1/UserControls/TeamFooter2.ascx" TagPrefix="uc1" TagName="TeamFooter" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/Homer.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
	<link rel="stylesheet" href="/Homer/vendor/select2-3.5.2/select2.css" />
	<link rel="stylesheet" href="/Homer/vendor/select2-bootstrap/select2-bootstrap.css" />

	<script src="/Homer/vendor/select2-3.5.2/select2.min.js"></script>
    <script src="/Homer/vendor/iCheck/icheck.min.js"></script>
	<link rel="stylesheet" href="/Homer/vendor/iCheck/skins/all.css" />

 <script type="text/javascript">
	 $(document).ready(function () {
		 // Check if the hidden field for updated states has a value
<%--		 var updatedStates = '<%= litUpdatedCounties.Text %>';
		 if (updatedStates) {
			 // Display the updated states in the UI
			 $("#selectedStates").show();
			 $("#stateList").text(updatedStates);
		 }--%>


		 // Pre-selected counties and states from the server
		 var preselectedCounties = [<%=preselectedCounties%>].map(function (id) {
            return id.replace(/'/g, ""); // Remove single quotes from preselectedCounty values
        });
        var preselectedStates = [<%=preselectedStates%>];

		// Initialize Select2 with pre-selected states
		$(".states-multiple").select2({
			width: '100%' // Set the width to 100% of the parent container
		}).val(preselectedStates).trigger('change'); // Pre-select states and trigger change event

		// Load counties when states are selected
		$(".states-multiple").on("change", function () {
			var selectedStates = $(this).val();
			if (selectedStates) {
				$.ajax({
					type: "POST",
					url: "LocationsMapping.aspx/LoadCounties",
					data: JSON.stringify({ stateIds: selectedStates }),
					contentType: "application/json; charset=utf-8",
					dataType: "json",
					success: function (response) {
						var counties = response.d;
						var countiesHtml = '<div class="row">'; // Start a new row
						counties.forEach(function (county, index) {
							var isChecked = preselectedCounties.includes(county.CountyId) ? "checked" : "";
							countiesHtml += `
                                <div class="col-sm-4">
                                    <div class="checkbox">
                                        <label>
                                            <input type="checkbox" class="i-checks" name="countyCheckbox" value="${county.CountyId}" ${isChecked} /> ${county.Name}
                                        </label>
                                    </div>
                                </div>`;
							// Close and start a new row every 3 columns
							if ((index + 1) % 3 === 0) {
								countiesHtml += '</div><div class="row">';
							}
						});
						countiesHtml += '</div>'; // Close the last row
						$("#countiesContainer").html(countiesHtml);

						// Reapply iCheck to dynamically added checkboxes
						$('input[type="checkbox"]').iCheck({
							checkboxClass: 'icheckbox_square-blue',
							radioClass: 'iradio_square-blue',
							increaseArea: '20%'
						});
					}
				});
			} else {
				$("#countiesContainer").html("");
			}
		});

		// Trigger the change event to load counties for pre-selected states
		$(".states-multiple").trigger("change");
	});
</script>
<style>
    .county-state-box {
        border: 1px solid #ddd; /* Light border */
        border-radius: 8px; /* Rounded corners */
        padding: 10px; /* Padding inside the box */
        margin: 5px; /* Space between boxes */
        background-color: #f9f9f9; /* Subtle background color */
        display: inline-block; /* Align boxes horizontally */
        font-size: 14px; /* Adjust font size */
        color: #333; /* Text color */
        box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1); /* Subtle shadow */
        transition: all 0.3s ease; /* Smooth transition for hover effects */
    }

    .county-state-box:hover {
        background-color: #f1f1f1; /* Slightly darker background on hover */
        border-color: #ccc; /* Slightly darker border on hover */
        box-shadow: 0 4px 8px rgba(0, 0, 0, 0.15); /* Slightly deeper shadow on hover */
        transform: translateY(-2px); /* Subtle lift effect */
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <uc1:TeamHeader runat="server" ID="ucTeamHeader" />
    <div class="panel-heading hbuilt">
        <div class="font-normal">
            <h3 class="m-b-none"><i class="fa fa-map-signs"></i> Location Mapping</h3>
            <small class="text-muted"><b>Select the states and counties where your team operates.</b><br />This helps local volunteers find and connect with you faster.</small>
        </div>
    </div>
    <div class="panel-body">

        <div class="form-group">

			<div id="selectedStates" runat="server" class="m-b-lg">
				<h5>Location Counties</h5>
				<asp:Literal ID="litUpdatedCounties" runat="server" />
			</div>

            <div id="divUpdateMessage" runat="server" class="alert alert-success text-center" visible="false">
                <i class="fa fa-2x fa-check-circle"></i>
                <hr />
                Update Complete
            </div>

			<div class="form-group">
				<label class="col-sm-4 control-label">Choose Organizations State Coverage</label>
				<div class="col-sm-8">
					<asp:ListBox ID="ddlStates" SelectionMode="Multiple" runat="server" CssClass="states-multiple"></asp:ListBox>
				</div>
			</div>
			<div class="form-group">
				<div class="col-sm-12">
					<hr />
				</div>
			</div>
			
			<div class="form-group">
				<div class="col-sm-12" id="countiesContainer">
					<label class="control-label">Select the Counties For Your Organization</label>
					<!-- Counties will be dynamically loaded here -->
				</div>
			</div>


            <div class="col-sm-12 m-t-lg">
                <asp:Button ID="btnSubmit" runat="server" Text="Update Settings" OnClick="btnSubmit_Click"
                    CssClass="btn btn-primary" />
            </div>

        </div>
    </div>
    <uc1:TeamFooter runat="server" ID="ucTeamFooter" />
</asp:Content>
