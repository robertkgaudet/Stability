<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ActivityDashboard.ascx.cs" Inherits="V1_UserControls_ActivityDashboard" %>
	<asp:Panel ID="pnlReports" runat="server" Visible="true">
	<style>

	.chart {
	  display: grid;
	  grid-template-rows: repeat(7, 1fr);
	  grid-auto-flow: column;
	  grid-auto-columns: minmax(0, 1fr); /* Ensure columns resize to fit */
	  gap: 2px;
	  width: 100%;
	  max-width: 100%;
	}

	@media (max-width: 768px) and (pointer: coarse) {
	  .chart {
		display: grid;
		grid-template-rows: repeat(7, 1fr);
		grid-auto-flow: column;
		grid-auto-columns: minmax(0, 1fr);  /* Resize columns to fit */
		gap: 2px;
		width: 100%;
		max-width: 100%;
	  }

	  .day {
		width: 100%;
		aspect-ratio: 1 / 1;
	  }
	}


	.day {
	  background-color: #eee;
	  position: relative;
	  aspect-ratio: 1 / 1;
	  cursor: pointer;
	  transition: background 0.2s ease;
	  border-radius: 3px; /* Slightly round the edges */
	}

	.day:hover {
	  background-color: #9370DB !important;
	}

	.level-1 { background-color: #c6e48b; }
	.level-2 { background-color: #7bc96f; }
	.level-3 { background-color: #239a3b; }
	.level-4 { background-color: #196127; }

	.past-day {
	  background-image: repeating-linear-gradient(
		45deg,
		rgba(60, 60, 60, 0.3),
		rgba(60, 60, 60, 0.3) 2px,
		transparent 2px,
		transparent 4px
	  ) !important;
	}

	.today {
	  background-color: #fff !important;
	  position: relative;
	}

	.today-pinwheel {
		width: 16px;
		height: 16px;
		z-index: 1000;
		position: absolute;
		top: 50%;
		left: 50%;
		transform: translate(-50%, -50%);
		pointer-events: none;
		animation: spin-reverse 5s linear infinite; /* Slow spin: 12 seconds per rotation */
	}

	@keyframes spin-reverse {
	  from { transform: translate(-50%, -50%) rotate(0deg); }
	  to { transform: translate(-50%, -50%) rotate(-360deg); }
	}

	.availability-count {
	  color: #fff;
	  font-size: 12px;
	  font-weight: bold;
	  position: absolute;
	  top: 50%;
	  left: 50%;
	  transform: translate(-50%, -50%);
	  pointer-events: none;
	}


	.months {
	  display: flex;
	  gap: 10px;
	  font-size: 12px;
	  margin: 10px 0;
	}

	.months span {
	  width: 48px;
	  text-align: center;
	}

	.weekdays div {
	  font-size: 10px;
	}

	.chart-wrapper-outer {
	  width: 100%;
	  overflow: hidden; /* Prevents content from overflowing */
	  position: relative; /* Ensures proper stacking context */
	}

	.chart-labels-row {
	  display: flex;
	  justify-content: space-between;
	  margin:30px 0px 0px 0px;
	  font-size: 20px;
	}

	.chart-label-start {
	  text-align: left;
	  color: #777;
	}

	.chart-label-end {
	  text-align: right;
	  color: #777;
	}
	.first-item, .last-item {
	  border: 1px solid #000; /* Dark border */
	  box-sizing: border-box; /* Ensure the border doesn't affect the size */
	}
	.block-container {
		display: flex; /* Use flexbox for horizontal alignment */
		gap: 10px; /* Add spacing between the divs */
		flex-wrap: wrap; /* Allow wrapping if the container is too narrow */
	}

	.block {
		flex: 1; /* Allow the divs to take equal space */
	   width:100%; /* Set a minimum width for each div */
	}

	.m-t-sm {
		margin-top: 10px; /* Add top margin for spacing */
	}

	.day-chart-simple {
		/* grid-template-rows: repeat(7, 1fr)*/
		/*grid-auto-columns: minmax(0, 1fr); Ensure columns resize to fit */
		/*grid-auto-flow: row;
		grid-auto-rows: minmax(0, 1fr);*//* Ensure columns resize to fit */
		/*gap: 2px;
		display: grid;*/
		display:flex;
		flex-wrap:nowrap;
		overflow-x:auto;
		overflow-y:hidden;
		width: 100%;
		max-width: 100%;
	}

	.day-simple {
	/*	float:left;*/
		display:inline-block;
		background-color: #eee;
		color:#9a59b5;
		position: relative;
		aspect-ratio: 1 / 1.2;
		cursor: pointer;
		transition: background 0.2s ease;
		border-radius: 3px; /* Slightly round the edges */
		width:100px;
		height:120px;
	}	

	.day-simple:hover
	{
		background-color: #9370DB !important;
		color:#e9d2fe;
	}

	.day-simple-chart-wrapper-outer {
		  width: 100%;
		  overflow: hidden; /* Prevents content from overflowing */
		  position: relative; /* Ensures proper stacking context */
	}

	.month-label-simple
	{
		font-size:12px;
		text-align:center;
		z-index:9999;
	}
	.day-label-simple
	{
		font-size:30px;
		font-weight:900;
		text-align:center;
		z-index:9999;
	}
	.weekday-label-simple
	{
		font-size:12px;
		text-align:center;
		z-index:9999;
	}
	.past-day-simple {
	  background-image: repeating-linear-gradient(
		35deg,
		rgba(60, 60, 60, 0.2),
		rgba(60, 60, 60, 0.2) 1px,
		transparent 2px,
		transparent 7px
	  ) !important;
	}

	.today-simple {
		background-color: #fff !important;
		color:#9a59b5;
		position: relative;
	}

	.today-pinwheel-simple {
		width: 25px;
		height: 25px;
		z-index: 1000;
		position: absolute;
		top: 85%;
		left: 50%;
		transform: translate(-50%, -50%);
		pointer-events: none;
		animation: spin-reverse 2s linear infinite; /* Slow spin: 12 seconds per rotation */
	}

	.availability-count-simple {
		font-size: 13px;
		font-weight: bold;
		text-align:center;
	}
    </style>
	<h2>Daily Impact Report <%=formattedDate%>
		<br /><small style="font-size:14px;">Choose a cell for the date of the report you want to view.</small>
	</h2>
	<div class="block day-simple-chart-wrapper-outer">
		<div class="right-align">
			<div class="chart-labels-row pull-left">
				📅 <div class="chart-label-start" id="day-chart-start-date"></div> <div class="chart-label-end" id="day-chart-end-date"></div>
			</div>
		</div>
		<div class="day-chart-simple" id="day-activity-chart"></div>
		<div class="row">
			<div class="col-xs-12 col-sm-12 m-t-sm">
				<button id="btn-previous-week" type="button" class="btn btn-sm btn-warning pull-left m-l-xs" style="margin-bottom: 10px;">
					Previous 7 Days
				</button>
				<button id="btn-next-week" type="button" class="btn btn-sm btn-success pull-left m-l-xs" style="margin-bottom: 10px;">
					Next 7 Days
				</button>
			</div>
		</div>
	</div>
	<div class="block chart-wrapper-outer">
		<div class="block right-align">
			<div class="chart-labels-row pull-left">
				📅 <div class="chart-label-start" id="chart-start-date"></div> <div class="chart-label-end" id="chart-end-date"></div>
			</div>
		</div>
		<div class="chart" id="activity-chart"></div>
		<div class="row">
			<div class="col-xs-12 col-sm-12 m-t-sm">
				<div runat="server" id="divDeploymentDate" visible="false" class="pull-left text-muted m-r-lg" style="font-size:11px; margin-bottom: 12px; background-color: lavender; border:solid 2px #9a59b5; padding:3px; border-radius:4px; color:#9a59b5;">  
				</div>
				<button id="back-to-current" type="button" class="btn btn-sm btn-secondary pull-left m-l-xs m-r-xs" style="margin-bottom: 10px; display: none;">
					🔄
				</button>
				<button id="load-previous" type="button" class="btn btn-sm btn-secondary pull-left" style="margin-bottom: 10px;">
					⬅️ Prior Year
				</button>
				<button id="btn-today" type="button" class="btn btn-sm btn-primary pull-left m-l-xs" style="margin-bottom: 10px;">
					Today
				</button>
				<button id="btn-previous-day" type="button" class="btn btn-sm btn-warning pull-left m-l-xs" style="margin-bottom: 10px;">
					Previous Day
				</button>
				<button id="btn-next-day" type="button" class="btn btn-sm btn-success pull-left m-l-xs" style="margin-bottom: 10px;">
					Next Day
				</button>
			</div>
		</div>
	</div>

<script type="text/javascript">
	const dayChart = document.getElementById('day-activity-chart');

	const pathParts = window.location.pathname.split('/');
	const selectedDateParam = pathParts[3] || null; // Selcted date, default to null if not present


	const today = new Date();
	today.setHours(0, 0, 0, 0);
	let dayChartStartDate = new Date(today);

	if (selectedDateParam) {
		dayChartStartDate = new Date(selectedDateParam);
		dayChartStartDate.setDate(dayChartStartDate.getDate() - 2); // Start 7 days before today
	}
	else {
		dayChartStartDate.setDate(today.getDate() - 2); // Start 7 days before today
	}

	const dayChartTotalDays = 14; // Total days in the chart
	const daysPerPage = 10; // Number of days to show at a time
	var availability = <%= AvailabilityByDateJson %>; // JSON from server
	const chart = document.getElementById('activity-chart');

	const urlParams = new URLSearchParams(window.location.search);
	const startParam = urlParams.get('start');

	let startDate;
	let totalDays;

	if (window.innerWidth < 768) {
		if (startParam) {
			startDate = new Date(startParam);
		} else {
			startDate = new Date(today);
			startDate.setDate(today.getDate() - 120);
		}
		totalDays = 161;
	} else {
		if (startParam) {
			startDate = new Date(startParam);
		} else {
			startDate = new Date(today);
			startDate = new Date(today.getFullYear(), 0, 1); // January 1st of the current year
			//startDate.setMonth(today.getMonth() - 1);
		}
		totalDays = 371;
	}

	//const dateRanges = [
	//	{ start: new Date('2025-01-01'), end: new Date('2025-03-31') },
	//	{ start: new Date('2025-06-01'), end: new Date('2025-06-30') }
	//];
	<%=deploymentBeginEndDates%>

	function renderDayChart(dateRanges) {
		dayChart.innerHTML = '';

		for (let i = 0; i < dayChartTotalDays; i++) {
			const date = new Date(dayChartStartDate);
			date.setDate(dayChartStartDate.getDate() + i);

			const iso = date.toLocaleDateString("fr-CA", { year: "numeric", month: "2-digit", day: "2-digit" });
			const count = availability[iso] || 0;

			const day = document.createElement('div');
			day.className = 'day-simple';
			day.setAttribute('data-date', iso);

			// Highlight the cell if it matches the date in the route path
			if (selectedDateParam && iso === selectedDateParam) {
				day.style.backgroundColor = '#9370DB'; // Highlight the cell with a specific color
				day.style.border = '3px solid #5d2e91'; // Optional: Add a border for emphasis
				day.style.color = '#e9d2fe';
			}



			// Add month and day labels
			const monthLabel = document.createElement('div');
			monthLabel.className = 'month-label-simple';
			monthLabel.textContent = date.toLocaleDateString(undefined, { month: 'short' }).toUpperCase();

			const dayLabel = document.createElement('div');
			dayLabel.className = 'day-label-simple';
			dayLabel.textContent = date.getDate();

			const dayNameLabel = document.createElement('div');
			dayNameLabel.className = 'weekday-label-simple';
			dayNameLabel.textContent = date.toLocaleDateString(undefined, { weekday: 'short' }).toUpperCase();

			day.appendChild(monthLabel);
			day.appendChild(dayLabel);
			day.appendChild(dayNameLabel);

			date.setHours(0, 0, 0, 0);
			if (date.getTime() === today.getTime()) {
				//Today
				day.classList.add('today-simple');
				const img = document.createElement('img');
				img.src = '/V1/Images/pinwheel.png';
				img.alt = 'Today';
				img.className = 'today-pinwheel-simple';
				day.appendChild(img);
			} else if (date < today) {
				//Older than today
				day.classList.add('past-day-simple');
			}
			if (count > 0) {
				const countLabel = document.createElement('div');
				countLabel.className = 'availability-count-simple';
				countLabel.textContent = count + " Volunteers";
				day.appendChild(countLabel);
			}
			if (count > 0) {
				let levelClass = '';
				if (count <= 2) levelClass = 'level-1';
				else if (count <= 7) levelClass = 'level-2';
				else if (count <= 11) levelClass = 'level-3';
				else levelClass = 'level-4';
				day.classList.add(levelClass);
			}

			// Check if the current date falls within any of the provided deployment date ranges
			if (dateRanges){
				const isInRange = dateRanges.some(range => date >= range.start && date <= range.end);
				if (isInRange) {
					day.style.borderBottom = '3px solid #ea0d9a'; // Adjust color if needed
				}
			}

			day.addEventListener('click', () => {
				const baseUrl = `/SituationReport/${encodeURIComponent(urlFriendlyName)}/${iso}`;
				const urlParams = new URLSearchParams(window.location.search);

				// If neither parameter exists, return the original URL
				if (!urlParams.has('organizationEventId') && !urlParams.has('start')) {
					window.location.href = baseUrl;
				}

				const finalUrl = appendQueryParams(baseUrl); // Use appendQueryParams to append both organizationEventId and startDate
				window.location.href = finalUrl;
			});

			dayChart.appendChild(day);
		}

		// Update start/end labels
		const formatLabel = date => date.toLocaleDateString(undefined, {
			month: 'short', day: 'numeric', year: 'numeric'
		});

		document.getElementById('day-chart-start-date').innerHTML = '<b>' + formatLabel(dayChartStartDate) + '</b>';

		const dayChartEndDate = new Date(dayChartStartDate);
		dayChartEndDate.setDate(dayChartStartDate.getDate() + dayChartTotalDays - 1);
		document.getElementById('day-chart-end-date').innerHTML = '&nbsp;to <b>' + formatLabel(dayChartEndDate) + '</b>';
	}

	document.getElementById('btn-previous-week').addEventListener('click', () => {
		dayChartStartDate.setDate(dayChartStartDate.getDate() - daysPerPage);
		renderDayChart(dateRanges);
	});

	document.getElementById('btn-next-week').addEventListener('click', () => {
		dayChartStartDate.setDate(dayChartStartDate.getDate() + daysPerPage);
		renderDayChart(dateRanges);
	});

	document.addEventListener("DOMContentLoaded", function () {
		renderDayChart(dateRanges);
	});


	const urlFriendlyName = (() => {
		const pathParts = window.location.pathname.split('/');

		// Ensure the URL has at least 3 parts (e.g., "/SituationReport/TeamRoleTesting/2025-04-20")
		if (pathParts.length > 2) {
			return pathParts[2]; // Return the second part of the path (e.g., "TeamRoleTesting")
		}

		return 'GroundForceHumanitarianAid'; // Fallback default
	})();


	document.addEventListener("DOMContentLoaded", function () {
		const backToCurrentBtn = document.getElementById('back-to-current');
		const loadPrevBtn = document.getElementById('load-previous');

		// Always pull the latest start param here
		const urlParams = new URLSearchParams(window.location.search);
		const startParam = urlParams.get('start');

		if (startParam) {
			backToCurrentBtn.style.display = 'inline-block';
		}

		// Check window width and adjust the number of days to go back
		const daysToGoBack = window.innerWidth < 768 ? 180 : 365;

		// Calculate the number of months to go back (rounded)
		const monthsToGoBack = Math.round(daysToGoBack / 30);

		// Update the button text to show the number of months
		loadPrevBtn.textContent = `⬅️ Back ${monthsToGoBack} Months`;

		loadPrevBtn.addEventListener('click', () => {
			const urlParams = new URLSearchParams(window.location.search);
			const startParam = urlParams.get('start');
			let baseDate = startParam ? new Date(startParam) : new Date();
			baseDate.setHours(0, 0, 0, 0);

			baseDate.setDate(baseDate.getDate() - daysToGoBack);
			const iso = baseDate.toISOString().split('T')[0];

			// Construct the current page URL with updated parameters
			urlParams.set('start', iso);
			const newUrl = `${window.location.pathname}?${urlParams.toString()}`;

			// Force full reload to avoid caching issues on mobile
			window.location.replace(newUrl);
		});

		backToCurrentBtn.addEventListener('click', () => {
			window.location.href = `${window.location.pathname}`;
		});
	});

	document.addEventListener("DOMContentLoaded", function () {
		const btnPreviousDay = document.getElementById('btn-previous-day');
		const btnNextDay = document.getElementById('btn-next-day');
		const btnToday = document.getElementById('btn-today');

		const urlFriendlyName = (() => {
			const pathParts = window.location.pathname.split('/');
			if (pathParts.length > 2) {
				return pathParts[2]; // Return the second part of the path (e.g., "GroundForceHumanitarianAid")
			}
			return 'GroundForceHumanitarianAid'; // Fallback default
		})();

		const getCurrentDateFromUrl = () => {
			const pathParts = window.location.pathname.split('/');
			return pathParts[3] || null; // Extract the date part from the URL
		};

		// Event listener for "Previous Day" button
		btnPreviousDay.addEventListener('click', () => {
			const currentDate = getCurrentDateFromUrl() ? new Date(getCurrentDateFromUrl()) : new Date();
			currentDate.setDate(currentDate.getDate() - 1); // Subtract 1 day
			const isoDate = currentDate.toISOString().split('T')[0]; // Format as YYYY-MM-DD
			let newUrl = `/SituationReport/${encodeURIComponent(urlFriendlyName)}/${isoDate}`;
			newUrl = appendQueryParams(newUrl); // Append organizationEventId and startDate if they exist
			window.location.href = newUrl;
		});

		// Event listener for "Next Day" button
		btnNextDay.addEventListener('click', () => {
			const currentDate = getCurrentDateFromUrl() ? new Date(getCurrentDateFromUrl()) : new Date();
			currentDate.setDate(currentDate.getDate() + 1); // Add 1 day
			const isoDate = currentDate.toISOString().split('T')[0]; // Format as YYYY-MM-DD
			let newUrl = `/SituationReport/${encodeURIComponent(urlFriendlyName)}/${isoDate}`;
			newUrl = appendQueryParams(newUrl); // Append organizationEventId and startDate if they exist
			window.location.href = newUrl;
		});

		// Event listener for "Today" button
		btnToday.addEventListener('click', () => {
			const today = new Date();
			const isoDate = today.toISOString().split('T')[0]; // Format as YYYY-MM-DD
			let newUrl = `/SituationReport/${encodeURIComponent(urlFriendlyName)}/${isoDate}`;
			newUrl = appendQueryParams(newUrl); // Append organizationEventId and startDate if they exist
			window.location.href = newUrl;
		});
	});


	renderChart(dateRanges);

	// Add start/end labels
	const formatLabel = date => date.toLocaleDateString(undefined, {
		month: 'short', day: 'numeric', year: 'numeric'
	});

	document.getElementById('chart-start-date').innerHTML = '<b>' + formatLabel(startDate) + '</b>';

	const endDate = new Date(startDate);
	endDate.setDate(startDate.getDate() + totalDays - 1);
	document.getElementById('chart-end-date').innerHTML = '&nbsp;to <b>' + formatLabel(endDate) + '</b>';

	$(document).ready(() => {
		
		$('[data-toggle="tooltip"]').tooltip();
	});


	function renderChart(dateRanges) {
		chart.innerHTML = '';

		// Example of dateRanges: [{ start: new Date('2025-01-01'), end: new Date('2025-03-31') }, { start: new Date('2025-06-01'), end: new Date('2025-06-30') }]
		for (let i = 0; i < totalDays; i++) {
			const date = new Date(startDate);
			date.setDate(startDate.getDate() + i);

			const iso = date.toISOString().split('T')[0];
			const count = availability[iso] || 0;

			const day = document.createElement('div');
			day.className = 'day';
			day.setAttribute('data-date', iso);

			if (dateRanges) {
				// Check if the current date falls within any of the provided date ranges
				const isInRange = dateRanges.some(range => date >= range.start && date <= range.end);
				if (isInRange) {
					day.style.borderBottom = '3px solid #ea0d9a'; // Adjust color if needed
				}
			}

			// Highlight the cell if it matches the date in the route path
			if (selectedDateParam && iso === selectedDateParam) {
				day.style.backgroundColor = '#9370DB'; // Highlight the cell with a specific color
				day.style.border = '1px solid #000'; // Optional: Add a border for emphasis
			}

			if (count > 0) {
				let levelClass = '';
				if (count <= 2) levelClass = 'level-1';
				else if (count <= 7) levelClass = 'level-2';
				else if (count <= 11) levelClass = 'level-3';
				else levelClass = 'level-4';
				day.classList.add(levelClass);
			}

			const cellDate = new Date(date);
			cellDate.setHours(0, 0, 0, 0);

			if (cellDate.getTime() === today.getTime()) {
				day.classList.add('today');

				const img = document.createElement('img');
				img.src = '/V1/Images/pinwheel.png';
				img.alt = 'Today';
				img.className = 'today-pinwheel';
				day.appendChild(img);
			} else if (cellDate < today) {
				day.classList.add('past-day');
			}

			if (count > 0) {
				const countLabel = document.createElement('span');
				countLabel.className = 'availability-count';
				countLabel.textContent = count;
				day.appendChild(countLabel);
			}

			const formattedDate = date.toLocaleDateString(undefined, {
				year: 'numeric', month: 'long', day: 'numeric'
			});

			const tooltipText = (count > 0)
				? `${formattedDate} – ${count} team members available`
				: `${formattedDate} – no availability data`;

			day.setAttribute('title', tooltipText);
			day.setAttribute('data-toggle', 'tooltip');

			day.addEventListener('click', () => {
				const baseUrl = `/SituationReport/${encodeURIComponent(urlFriendlyName)}/${iso}`;

				const urlParams = new URLSearchParams(window.location.search);

				// If neither parameter exists, return the original URL
				if (!urlParams.has('organizationEventId') && !urlParams.has('start')) {
					window.location.href = baseUrl;
				}

				const finalUrl = appendQueryParams(baseUrl); // Use appendQueryParams to append both organizationEventId and startDate
				window.location.href = finalUrl;
			});

			chart.appendChild(day);
		}

		// Add dark square to the first and last grid items
		const allDays = chart.querySelectorAll('.day');
		if (allDays.length > 0) {
			allDays[0].classList.add('first-item'); // First grid item
			allDays[allDays.length - 1].classList.add('last-item'); // Last grid item
		}

		// Update start/end labels
		const formatLabel = date => {
			const month = date.getMonth() + 1; // Add 1 to getMonth() since it is zero-based
			const day = date.getDate(); // No padding for single-digit days
			const year = date.getFullYear();
			return `${month}/${day}/${year}`;
		};

		document.getElementById('chart-start-date').innerHTML = '<b>' + formatLabel(startDate) + '</b>';

		const endDate = new Date(startDate);
		endDate.setDate(startDate.getDate() + totalDays - 1);
		document.getElementById('chart-end-date').innerHTML = '&nbsp;to <b>' + formatLabel(endDate) + '</b>';

		$('[data-toggle="tooltip"]').tooltip(); // reinit tooltips
	}

	const appendQueryParams = (url) => {
		const urlParams = new URLSearchParams(window.location.search);

		// Check if the parameters exist in the current URL
		const organizationEventIdExists = urlParams.has('organizationEventId');
		const startDateExists = urlParams.has('start');

		// If neither parameter exists, return the original URL
		if (!organizationEventIdExists && !startDateExists) {
			return url;
		}

		// Append organizationEventId if it exists
		if (organizationEventIdExists) {
			const organizationEventId = urlParams.get('organizationEventId');
			url += `${url.includes('?') ? '&' : '?'}organizationEventId=${organizationEventId}`;
		}

		// Append startDate if it exists
		if (startDateExists) {
			const startDate = urlParams.get('start');
			url += `${url.includes('?') ? '&' : '?'}start=${startDate}`;
		}

		return url;
	};
</script>
</asp:Panel>