<%@ Page Title="View Ticket" Language="C#" MasterPageFile="~/V1/MasterPages/1-Column-Narrow.master" AutoEventWireup="true" CodeFile="ViewTicket.aspx.cs" Inherits="V1_ViewTicket" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/1-Column-Narrow.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <link rel="stylesheet" href="/Homer/vendor/bootstrap-datepicker-master/dist/css/bootstrap-datepicker3.min.css" />
    <link rel="stylesheet" href="/Homer/vendor/awesome-bootstrap-checkbox/awesome-bootstrap-checkbox.css" />
    <link rel="stylesheet" href="/Homer/vendor/select2-3.5.2/select2.css" />
    <link rel="stylesheet" href="/Homer/vendor/select2-bootstrap/select2-bootstrap.css" />
    <style>
  
  .ticket-wrapper {
  }

  .ticket-field {
    border: 1px solid #ccc;
    border-radius: 4px;
    background-color: #fff;
    padding: 5px;
    margin-bottom: 0;
	text-align:right;
  }

  .ticket-label {
  font-weight: bold;
  text-align: left;
  border-top-left-radius: 4px;
  border-bottom-left-radius: 4px;
  border-top-right-radius: 0;
  border-bottom-right-radius: 0;
}

.ticket-value {
  font-weight: normal;
  text-align: left;
  border: 1px solid #ccc;
  background-color: #fff;
  padding: 5px;
  margin-bottom: 0;
  border-top-right-radius: 4px;
  border-bottom-right-radius: 4px;
  border-top-left-radius: 0;
  border-bottom-left-radius: 0;
  left:-2px;

  white-space: wrap;
}

.map
{
	height:600px;
}
#divMap
{
	height:600px;
}

  @media (max-width: 767.98px) {
    .ticket-label {
      text-align: left;
    }
  }

  .ticket-row:hover .ticket-value {
  background-color: #f0f8ff; /* light highlight */
  border-color: #007bff;     /* subtle blue border */
  box-shadow: 0 0 5px rgba(0, 123, 255, 0.2);
  transition: all 0.2s ease-in-out;
}

  .row{
	  margin:0px;
  }

        .ticket-number {
            font-size: 4rem; /* Larger font size */
            font-weight: bold;
            color: #ffffff; /* White text for contrast */
            text-align: center; /* Center the text */
            background-color: #4a148c; /* Dark purple background */
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            box-shadow: 0px 4px 6px rgba(0, 0, 0, 0.2); /* Add shadow for emphasis */
        }

        .org-info {
            border: 1px solid #ccc;
            border-radius: 8px;
            background-color: #f8f9fa;
            padding: 16px;
            margin-bottom: 20px;
            transition: background-color 0.3s ease;
        }

        .org-info:hover {
            background-color: #e9ecef; /* Light gray hover effect */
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

        .organizations {
            padding: 10px 40px 0px !important;
        }	
		.hpanel {
		  font-size: 120%;
		}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	
			<div style="padding: 10px; background-color: #f1f1f1; border-bottom: 1px solid #ccc;">
				<label for="fontSizeSlider" style="font-weight: bold; margin-right: 10px;">Slide to Change Text Size:</label>
				<input type="range" id="fontSizeSlider" min="100" max="150" value="105" />
				<span id="fontSizeDisplay">100%</span>
			</div>	
    <div class="hpanel">
        <div class="panel-body">
            <h2>
                <asp:Literal ID="litEventName" runat="server"></asp:Literal>
            </h2>

            <h5>Help Request Ticket</h5>
            <div class="ticket-number">Ticket #<asp:Literal ID="litTicketNumber" runat="server" /></div>
            <div class="hr-line-dashed color-line"></div>
			
			  <div class="row">
				<!-- Left: Name/Value Pairs (8 rows) -->
				<div class="col-md-5">
				  <div class="row ticket-row">
					<div class="col-xs-3 ticket-field"><strong>Name:</strong></div>
					<div class="col-xs-9 ticket-value"><asp:Literal ID="litFirstname" runat="server" /></div>
				  </div>
				  <div class="row ticket-row">
					<div class="col-xs-3 ticket-field"><strong>Phone:</strong></div>
					<div class="col-xs-9 ticket-value"><asp:HyperLink ID="litPhonenumber" runat="server" /></div>
				  </div>
				  <div class="row ticket-row">
					<div class="col-xs-3 ticket-field"><strong>Email:</strong></div>
					<div class="col-xs-9 ticket-value"><asp:HyperLink ID="litEmailAddress" runat="server" /></div>
				  </div>
				  <div class="row ticket-row">
					<div class="col-xs-3 ticket-field"><strong>Date:</strong></div>
					<div class="col-xs-9 ticket-value"><asp:Literal ID="litDate" runat="server" /></div>
				  </div>
				</div>

			<!-- Right: Address and Description -->
				<div class="col-md-7">
					<div class="mb-3">
						<h4>Description Entered by Victim:</h4>
						<div style="max-height: 220px; overflow-y: auto; border: 1px solid #ccc; padding: 10px;">
							<asp:Literal ID="litDescription" runat="server" />
						</div>
					</div>
				</div>
			</div>

			<div class="row" style="margin-top:20px;">
				  <div class="row ticket-row">
					<div class="col-xs-2 ticket-field"><strong>Housing:</strong></div>
					<div class="col-xs-10 ticket-value"><asp:Literal ID="litHousingSituation" runat="server" /></div>
				  </div>
				  <div class="row ticket-row">
					<div class="col-xs-2 ticket-field"><strong>Stage:</strong></div>
					<div class="col-xs-10 ticket-value"><asp:Literal ID="litRecoveryStage" runat="server" /></div>
				  </div>
				<div class="row ticket-row">
					<div class="col-xs-2 ticket-field"><strong>Needs:</strong></div>
					<div class="col-xs-10 ticket-value"><asp:Literal ID="litBasicNeeds" runat="server" /></div>
				</div>
				<div class="row ticket-row">
					<div class="col-xs-2 ticket-field"><strong>Vulnerabilities:</strong></div>
					<div class="col-xs-10 ticket-value"><asp:Literal ID="litVulnerabilities" runat="server" /></div>
				</div>
			</div>
            <div class="hr-line-dashed color-line" style="margin:20px 0px;"></div>
			<div class="p-3">
			  <h5>Address</h5>
			  <div style="background-color: #f9f9f9; border-left: 4px solid #0256B3; padding: 12px 16px; font-size: 26px; border-radius: 4px;">
				<i class="fa fa-map-marker" style="color: #0256B3; margin-right: 8px;"></i> <asp:Literal ID="litAddress" runat="server" />
			  </div>
			</div>
			<div style="height:300px; border: 3px solid #0056b3; border-radius: 12px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); overflow: hidden; margin-top:20px;" runat="server" id="divMap">
				<iframe width="100%" height="100%" frameborder="0" style="border:0" src="https://www.google.com/maps/embed/v1/place?zoom=11&q=place_id:<%=googlePlacesId%>&key=<%=mapApiKey%>" allowfullscreen="true"></iframe>
			</div>
            <div class="hr-line-dashed color-line"></div>
			

            <div class="org-row">
                <label class="control-label">Organizations Helping (Opens in New Window)</label>
                <div class="row organizations">
                    <asp:Literal ID="litTeamName" runat="server"></asp:Literal>
                    <!-- Repeater for organizations -->
                    <asp:Repeater ID="rptOrganizations" runat="server">
                        <ItemTemplate>
							<div class="col-sm-3 text-center org-info" 
								 style="cursor: pointer;" 
								 onclick='window.open("/Team/<%# Eval("URLFriendlyName") %>", "_blank")'>
							  <img src='<%# Eval("LogoUrl") %>' class="img-responsive circular-mask" alt="Organization Logo" />
							  <h4 class="mt-2 text-dark"><%# Eval("Name") %></h4>
							</div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>

			


		</div>
    </div>

	<script>
		  var slider = document.getElementById("fontSizeSlider");
		  var display = document.getElementById("fontSizeDisplay");

		  slider.addEventListener("input", function () {
			var percent = slider.value;
			document.body.style.fontSize = percent + "%";
			display.textContent = percent + "%";
		  });
	</script>

</asp:Content>