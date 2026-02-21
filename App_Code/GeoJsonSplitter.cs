using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class GeoJsonSplitter
{
	public static void SplitByState(string sourcePath, string outputDir)
	{
		string geoJsonText = File.ReadAllText(sourcePath);
		JObject root = JObject.Parse(geoJsonText);
		JArray features = (JArray)root["features"];

		// Use dictionary to group by state manually
		Dictionary<string, JArray> stateGroups = new Dictionary<string, JArray>();

		foreach (JToken feature in features)
		{
			string stateName = (string)feature["properties"]["STATE_NAME"];
			if (!stateGroups.ContainsKey(stateName))
			{
				stateGroups[stateName] = new JArray();
			}

			stateGroups[stateName].Add(feature);
		}

		if (!Directory.Exists(outputDir))
		{
			Directory.CreateDirectory(outputDir);
		}

		foreach (KeyValuePair<string, JArray> entry in stateGroups)
		{
			string safeStateName = entry.Key.Replace(" ", "_");
			JObject newCollection = new JObject();
			newCollection["type"] = "FeatureCollection";
			newCollection["features"] = entry.Value;

			string fullPath = Path.Combine(outputDir, safeStateName + ".json");
			File.WriteAllText(fullPath, JsonConvert.SerializeObject(newCollection, Formatting.Indented));

			Console.WriteLine("Wrote: " + fullPath);
		}

		Console.WriteLine("✅ Done splitting GeoJSON by state.");
	}
}
