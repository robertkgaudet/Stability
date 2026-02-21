using System;
using System.Collections.Generic;

public class TimeZoneHelper
{
	private static readonly Dictionary<string, Tuple<string, string>> TimeZones = new Dictionary<string, Tuple<string, string>>()
	{
		{ "America/New_York", Tuple.Create("Eastern Standard Time", "EST") },
		{ "America/Chicago", Tuple.Create("Central Standard Time", "CST") },
		{ "America/Denver", Tuple.Create("Mountain Standard Time", "MST") },
		{ "America/Phoenix", Tuple.Create("Mountain Standard Time (No DST)", "MST") },
		{ "America/Los_Angeles", Tuple.Create("Pacific Standard Time", "PST") },
		{ "America/Anchorage", Tuple.Create("Alaska Standard Time", "AKST") },
		{ "Pacific/Honolulu", Tuple.Create("Hawaii-Aleutian Standard Time", "HST") },
		{ "America/Puerto_Rico", Tuple.Create("Atlantic Standard Time", "AST") }
	};

	public static string GetTimeZoneDisplay(string timeZoneId)
	{
		if (string.IsNullOrEmpty(timeZoneId))
		{
			return "Unknown Time Zone"; // Return a default value for null or empty keys
		}

		Tuple<string, string> timeZoneInfo;
		if (TimeZones.TryGetValue(timeZoneId, out timeZoneInfo))
		{
			return string.Format("{0}", timeZoneInfo.Item2);
		}
		return "Unknown Time Zone";
	}


	// Method to map IANA time zone IDs to Windows time zone IDs
	public static string GetWindowsTimeZoneId(string ianaTimeZoneId)
	{
		string windowsTimeZoneId;
		if (IanaToWindowsTimeZones.TryGetValue(ianaTimeZoneId, out windowsTimeZoneId))
		{
			return windowsTimeZoneId;
		}
		return null; // Return null if the IANA time zone ID is not found
	}
	private static readonly Dictionary<string, string> IanaToWindowsTimeZones = new Dictionary<string, string>
	{
		{ "America/New_York", "Eastern Standard Time" },
		{ "America/Chicago", "Central Standard Time" },
		{ "America/Denver", "Mountain Standard Time" },
		{ "America/Phoenix", "US Mountain Standard Time" },
		{ "America/Los_Angeles", "Pacific Standard Time" },
		{ "America/Anchorage", "Alaskan Standard Time" },
		{ "Pacific/Honolulu", "Hawaiian Standard Time" },
		{ "America/Puerto_Rico", "Atlantic Standard Time" }
	};
}