<%@ Page Title="" Language="C#" ValidateRequest="false" MasterPageFile="~/V1/MasterPages/1-Column-Narrow.master" AutoEventWireup="true" CodeFile="NewTicket.aspx.cs" Inherits="V1_NewTicket" %>
<%@ MasterType VirtualPath="~/V1/MasterPages/1-Column-Narrow.master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
	<link rel="stylesheet" href="/Homer/vendor/bootstrap-datepicker-master/dist/css/bootstrap-datepicker3.min.css" />
	<link rel="stylesheet" href="/Homer/vendor/awesome-bootstrap-checkbox/awesome-bootstrap-checkbox.css" />
	<link rel="stylesheet" href="/Homer/vendor/select2-3.5.2/select2.css" />
	<link rel="stylesheet" href="/Homer/vendor/select2-bootstrap/select2-bootstrap.css" />
	<script src="/Homer/vendor/bootstrap-datepicker-master/dist/js/bootstrap-datepicker.min.js"></script>
	<script src="/Homer/vendor/select2-3.5.2/select2.min.js"></script>
	<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.16/jquery.mask.min.js"></script>	<script src="/Homer/vendor/jquery-validation/jquery.validate.min.js"></script>
    <link rel="stylesheet" href="/Homer/vendor/summernote/dist/summernote.css" />
    <link rel="stylesheet" href="/Homer/vendor/summernote/dist/summernote-bs3.css" />
	<script src="/Homer/vendor/iCheck/icheck.min.js"></script>
    <link rel="stylesheet" href="/Homer/vendor/awesome-bootstrap-checkbox/awesome-bootstrap-checkbox.css" />

	<script src="/Homer/vendor/jquery-validation/jquery.validate.min.js"></script>
	

<script type="text/javascript">
	$(document).ready(function () {
		// Cache selectors using actual rendered IDs from server controls
		var $checkbox = $('#<%= chkForAnotherPerson.ClientID %>');
		var $firstName = $('#<%= txtFirstname.ClientID %>');
		var $lastName = $('#<%= txtLastname.ClientID %>');
		var $phone = $('#<%= txtPhonenumber.ClientID %>');
		var $email = $('#<%= txtEmailAddress.ClientID %>');

		// Save the original values
		var originalValues = {
			firstName: $firstName.val(),
			lastName: $lastName.val(),
			phone: $phone.val(),
			email: $email.val()
		};

		// Bind directly to the ASP.NET checkbox change event
		$checkbox.on('ifChanged', function () {
			if (this.checked) {
				$firstName.val('');
				$lastName.val('');
				$phone.val('');
				$email.val('');
			} else {
				$firstName.val(originalValues.firstName);
				$lastName.val(originalValues.lastName);
				$phone.val(originalValues.phone);
				$email.val(originalValues.email);
			}
		});
	});
</script>



	<script>

		$(document).ready(function ()
		{
			$("#<%=txtPhonenumber.ClientID %>").mask("(000) 000-0000");

			<%=preselectedDisasterJQuery%>

			$("#disasterEvent.dropdown-menu li a").click(function (e) {
				e.preventDefault();
				var $li = $(this).closest("li");
				$("#btn-dropdown.disasterEvent").html($(this).text());
				$("#<%=hidEventId.ClientID%>").val($li.attr('id'));
			});

			$("#disasterHousing.dropdown-menu li a").click(function (e) {
				e.preventDefault();
				var $li = $(this).closest("li");
				$("#btn-dropdown.disasterHousing").html($(this).text());
				$("#<%=hidHousingId.ClientID%>").val($li.attr('id'));
			});

			$("#recoveryStage.dropdown-menu li a").click(function (e) {
				e.preventDefault();
				var $li = $(this).closest("li");
				$("#btn-dropdown.recoveryStage").html($(this).text());
				$("#<%=hidRecoveryStage.ClientID%>").val($li.attr('id'));
			});

			
			$(".js-source-states-1").select2();


			$('#<%=txtDescription.ClientID%>').summernote({
				toolbar: [
					['style', ['bold', 'italic', 'underline']],
					['alignment', ['ul', 'ol', 'paragraph']]
				],
				height: 125
			});
		});

	</script>
	<style>
		

		#disaster {
			background: #555555;
			display: inline-block;
			height: 5px;
			margin-left: 5px;
			margin-top: 10px;
			position: relative;
			width: 10px;
		}
		#disaster:before {
		  border-bottom: 4px solid #555555;
		  border-left: 5px solid transparent;
		  border-right: 5px solid transparent;
		  content: "";
		  height: 0;
		  left: 0;
		  position: absolute;
		  top: -4px;
		  width: 0;
		}


		
		#housing {
			background: #555555;
			display: inline-block;
			height: 5px;
			margin-left: 5px;
			margin-top: 10px;
			position: relative;
			width: 10px;
		}
		#housing:before {
		  border-bottom: 4px solid #555555;
		  border-left: 5px solid transparent;
		  border-right: 5px solid transparent;
		  content: "";
		  height: 0;
		  left: 0;
		  position: absolute;
		  top: -4px;
		  width: 0;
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
</style>
	

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
	<div class="hpanel">
		<div class="panel-body">

			<div class="well" style="font-size:18px; line-height:1.6; padding:20px; background-color:#f9f9f9;">
				<h3 style="margin-top:0;">Need Help After a Disaster?</h3>
				<p>
				If you or someone you care about is in need of help after a storm, flood, fire, or other disaster, please fill out this form. 
				Our volunteer teams will do their best to assist if they are active in your area.
				</p>
				<p>
				This request will be entered into the <strong>Stability.org</strong> system and made visible to trusted disaster response teams. 
				If a team is nearby and able to assist, they may contact you directly.
				</p>
				<p>
				<strong>Important:</strong> If this is a life-threatening emergency, please call <strong>911</strong> immediately.
				</p>
				<p>
				After submitting this form, you will receive an email with your login information and a link to check on your request.
				</p>
			</div>
		</div>
			<h2 class="font-light m-b-xs">
				<asp:Literal ID="litEventName" runat="server"></asp:Literal>
			</h2>

			<div class="hr-line-dashed color-line"></div>
			<div class="form-group" runat="server" id="divTeamName" visible="false">
				<label class="col-sm-2 control-label"></label>
				<div class="col-sm-10">
					<asp:Image ID="imgLogo" CssClass="m-r-md circular-mask pull-left" runat="server" />
					<h3>
						<asp:Literal ID="litTeamName" runat="server"></asp:Literal>
						<br />
						<small>
							<asp:Literal ID="litTeamDescription" runat="server"></asp:Literal>
						</small>
					</h3>
				</div>
			</div>
			<div class="form-group"><label class="col-sm-2 control-label">Choose Disaster</label>
				<div class="col-sm-10">
					<div class="hr-line-dashed color-line"></div>
					Which Disaster Affected You?
					<div id="div1" class="dropdown m-b-md" runat="server">
						<button id="btn-dropdown" class="btn btn-outline btn-default disasterEvent dropdown-toggle dropdown-volunteer" type="button" data-toggle="dropdown">Choose The Disaster <i class="fa fa-sort-down"></i></button>
						<ul id="disasterEvent" class="dropdown-menu text-center dropdown-volunteer required">
							<%=disasterDropDown%>
						</ul>
					</div>
					<input type="hidden" id="hidEventId" runat="server" />
					<div class="hr-line-dashed color-line"></div>
				</div>
			</div>
			<div class="form-group" runat="server" id="divPersonalInformation"><label class="col-sm-2 control-label">Contact Information</label>

				<div class="col-sm-10">
					<asp:Label runat="server" ID="lblPersonalInformtion" class="help-block m-b-none" Text="If you are the person needing help, please provide the best phone number or email where we can contact the person needing help."></asp:Label>
                    <div class="form-group col-lg-12" style="display: flex; align-items: center;">
						<div class="icheckbox_square-green">
							<asp:CheckBox CssClass="i-checks m-r-md" Checked="false" ID="chkForAnotherPerson" runat="server" />
						</div>
						<span class="m-l-sm"> I am submitting this request on behalf of someone else, will clear default entries below.</span>
                    </div>
					<asp:Label ID="lblErrorMessage" runat="server" ForeColor="Red"></asp:Label>
					<div class="input-group m-b"><span class="input-group-addon w-m">Firstname</span> <input type="text" runat="server" id="txtFirstname" placeholder="Firstname" class="form-control" required></div>
					<div class="input-group m-b"><span class="input-group-addon w-m">Lastname</span> <input type="text" runat="server" id="txtLastname" placeholder="Lastname" class="form-control" required></div>
					<div class="input-group m-b"><span class="input-group-addon w-m">Phone Number</span> <input type="text" runat="server" id="txtPhonenumber" required="" placeholder="(333) 333-3333" class="form-control" maxlength="10" name="tel"></div>
					
					<div class="input-group m-b"><span class="input-group-addon w-m">Email Address</span> <input name="email" type="email" runat="server" id="txtEmailAddress" placeholder="Email Address" class="form-control" required></div>
					<div class="hr-line-dashed color-line"></div>
				</div>
			</div>





			<div class="form-group">
				<div class="col-sm-2"></div>
				<div class="col-sm-10">
					<B>Please describe what you need help with in your own words.</B>
						<br />
					Include any important details like your current situation, specific needs, or concerns. This helps our team understand how we might assist you.
					<asp:TextBox id="txtDescription" runat="server" class="form-control" placeholder="Organization Description" TextMode="MultiLine" Rows="13" ClientIDMode="Static"></asp:TextBox>
				</div>
			</div>

			
			<div class="form-group"><label class="col-sm-2 control-label">Recovery Stage</label>
				<div class="col-sm-10">
					Which recovery stage are you in?
					<div id="div3" class="dropdown m-b-md" runat="server">
						<button id="btn-dropdown" class="btn btn-outline btn-default recoveryStage dropdown-toggle dropdown-volunteer" type="button" data-toggle="dropdown">Choose Recovery Stage <i class="fa fa-sort-down"></i></button>
						<ul id="recoveryStage" class="dropdown-menu text-center dropdown-volunteer required">
							<%=recoveryDropDown%>
						</ul>
					</div>
					<input type="hidden" id="hidRecoveryStage" runat="server" />
					<div class="hr-line-dashed color-line"></div>
				</div>
			</div>

			<div class="form-group"><label class="col-sm-2 control-label">Housing Situation</label>
				<div class="col-sm-10">
					What is your housing situation?
					<div id="div2" class="dropdown m-b-md" runat="server">
						<button id="btn-dropdown" class="btn btn-outline btn-default disasterHousing dropdown-toggle dropdown-volunteer" type="button" data-toggle="dropdown">Choose Housing <i class="fa fa-sort-down"></i></button>
						<ul id="disasterHousing" class="dropdown-menu text-center dropdown-volunteer required">
							<%=housingDropDown%>
						</ul>
					</div>
					<input type="hidden" id="hidHousingId" runat="server" />
					<div class="hr-line-dashed color-line"></div>
				</div>
			</div>


			<div class="form-group"><label class="col-sm-2 control-label">Vulnerabilities</label>
				<div class="col-sm-10">
					Choose Vulnerabilities (All that apply)
					<div class="dropdown m-t-sm m-b-md">
						<asp:ListBox ID="ddlQualifiers" SelectionMode="Multiple" DataValueField="RebuildStatusId" DataTextField="Status" runat="server" CssClass="js-source-states-1"></asp:ListBox>
					</div>
					<div class="hr-line-dashed color-line"></div>
				</div>
			</div>
			
			<div class="form-group"><label class="col-sm-2 control-label">Basic Needs</label>
				<div class="col-sm-10">
					Choose Basic Needs (All that apply)
					<div class="dropdown m-t-sm m-b-md">
						<asp:ListBox ID="ddlBasicNeeds" SelectionMode="Multiple" DataValueField="RebuildStatusId" DataTextField="Status" runat="server" CssClass="js-source-states-1"></asp:ListBox>
					</div>
				</div>
			</div>
		
			<div class="form-group pull-right	">
				<div>
					<asp:Button ID="btnSubmit" runat="server" CssClass="btn btn-primary" Text="Let Someone Know I Need Help" OnClick="btnSubmit_Click" />
				</div>
			</div>
		</div>
    <script src="/Homer/vendor/summernote/dist/summernote.min.js"></script>
</asp:Content>