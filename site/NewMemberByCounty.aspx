<%@ Page Language="C#" AutoEventWireup="true" CodeFile="NewMemberByCounty.aspx.cs" Inherits="www_NewMemberByCounty" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>New Member By County</title>

    <!-- Leaflet CSS and JS -->
    <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
    <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>

	<script>
		let map;

		function normalize(str) {
			return str.trim().toLowerCase();
		}

		function initMap() {
			fetch('/site/NewMemberByCounty.aspx/GetAffiliatedCountyList', {
				method: 'POST',
				headers: { 'Content-Type': 'application/json' }
			})
				.then(res => res.json())
				.then(data => {
					const statesWithOrgs = JSON.parse(data.d);
					map = L.map('map').setView([37.8, -96], 4);

					L.tileLayer('https://{s}.basemaps.cartocdn.com/light_all/{z}/{x}/{y}{r}.png', {
						attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors &copy; <a href="https://carto.com/">CARTO</a>',
						subdomains: 'abcd',
						maxZoom: 19
					}).addTo(map);

					//L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
					//	attribution: '© OpenStreetMap contributors'
					//}).addTo(map);

					let allLayers = [];

					const stateFetches = statesWithOrgs.map(state => {
						const geoPath = `/GeoJson/${state.StateName.replace(/ /g, "_")}.json`;

						return fetch(geoPath)
							.then(res => res.json())
							.then(geojson => {
								const countyMap = {};
								state.Counties.forEach(c => {
									const key = `${normalize(c.CountyName)},${normalize(state.StateName)}`;
									countyMap[key] = c;
								});

								const layer = L.geoJSON(geojson, {
									filter: f => {
										const key = `${normalize(f.properties.NAME)},${normalize(f.properties.STATE_NAME)}`;
										return countyMap.hasOwnProperty(key);
									},
									style: f => {
										const key = `${normalize(f.properties.NAME)},${normalize(f.properties.STATE_NAME)}`;
										return {
											color: countyMap[key].Color,
											fillColor: countyMap[key].Color,
											weight: 2,
											fillOpacity: 0.4
										};
									},
									onEachFeature: (feature, layer) => {
										const key = `${normalize(feature.properties.NAME)},${normalize(feature.properties.STATE_NAME)}`;
										const org = countyMap[key];
										const url = `/join/${org.URLFriendlyName}`;

										layer.bindTooltip(`${org.OrganizationName}<br>(${org.CountyName} County)`, {
											sticky: true,
											direction: 'center',
											offset: [0, -30], // Move the tooltip 10 pixels up
											className: 'leaflet-tooltip-org'
										});

										layer.on('click', () => window.location.href = url);
										layer.on('mouseover', () => {
											layer.setStyle({ fillOpacity: 0.7, weight: 3 });
											map.getContainer().style.cursor = 'pointer';
										});
										layer.on('mouseout', () => {
											layer.setStyle({ fillOpacity: 0.4, weight: 2 });
											map.getContainer().style.cursor = '';
										});
									}
								}).addTo(map);

								allLayers.push(layer);
							});
					});

					Promise.all(stateFetches).then(() => {
						const featureGroup = L.featureGroup(allLayers);
						map.fitBounds(featureGroup.getBounds());
					});
				})
				.catch(err => console.error('Map loading failed:', err));
		}



		window.onload = initMap;
	</script>

    <style>
        #map { height: 600px; width: 100%; }

		.leaflet-tooltip-org {
			background-color: white;
			color: #333;
			font-weight: bold;
			font-size:17px;
			border: 1px solid #999;
			border-radius: 4px;
			padding: 4px 8px;
			box-shadow: 0 1px 4px rgba(0,0,0,0.2);
		}
	</style>

</head>
<body onload="initMap()">
    <form id="form1" runat="server">
        <h1>New Member By County</h1>
        <div id="map"></div>
    </form>
</body>
</html>
