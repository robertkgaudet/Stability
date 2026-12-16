using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

public class TeamImpactResult
{
    public int TotalVolunteers { get; set; }
    public int TotalDeployments { get; set; }
    public int TotalDays { get; set; }
    public double TotalHours { get; set; }
    public decimal TotalImpact { get; set; }
}

public static class TeamImpactCalculator
{
public static TeamImpactResult Calculate(string organizationId, List<string> orgIds = null)
{
    CrowdReliefDBDataContext dc = new CrowdReliefDBDataContext();
    decimal defaultRate = 31.80m;

    // If no orgIds passed, just use the single org
    if (orgIds == null || !orgIds.Any())
        orgIds = new List<string> { organizationId };

    var orgGuids = orgIds.Select(id => (Guid?)new Guid(id)).ToList();

    // ↓ was: where cp.OrganizationId == new Guid(organizationId)
    var userDeploymentRates = (from cp in dc.ClaimedPositions
                               join op in dc.OpenPositions on cp.OrganizationEventPositionId equals op.OrganizationEventPositionId
                               join oe in dc.OrganizationEvents on op.OrganizationEventId equals oe.OrganizationEventId
                               where orgGuids.Contains(cp.OrganizationId)
                               select new
                               {
                                   cp.UserId,
                                   OrganizationEventId = (Guid?)oe.OrganizationEventId,
                                   Rate = op.VolunteerHourlyRate ?? oe.VolunteerHourlyRate
                               }).ToList();

    var rateLookup = userDeploymentRates
        .Where(r => r.OrganizationEventId.HasValue)
        .GroupBy(r => Tuple.Create(r.UserId, r.OrganizationEventId.Value))
        .ToDictionary(g => g.Key, g => g.Max(r => r.Rate));

    // ↓ was: where oe.OrganizationId == new Guid(organizationId)
    var deploymentRates = (from oe in dc.OrganizationEvents
                           where orgGuids.Contains(oe.OrganizationId)
                           select new { oe.OrganizationEventId, oe.VolunteerHourlyRate })
                          .ToDictionary(x => x.OrganizationEventId, x => x.VolunteerHourlyRate);

    // ↓ was: where t.OrganizationId == new Guid(organizationId)
    var punches = (from t in dc.Timesheets
                   where orgGuids.Contains(t.OrganizationId) && t.TimePunch.HasValue
                   select new
                   {
                       t.UserId,
                       t.OrganizationEventId,
                       PunchDate = t.TimePunch.Value.Date,
                       TimePunch = t.TimePunch.Value
                   })
                   .ToList()
                   .GroupBy(x => new { x.UserId, x.TimePunch, x.OrganizationEventId })
                   .Select(g => g.First())
                   .ToList();

    var users = punches
        .GroupBy(p => p.UserId)
        .Select(g =>
        {
            var deploymentGroups = g.GroupBy(x => x.PunchDate).ToList();
            double totalHours = 0;
            decimal totalImpact = 0;

            foreach (var dayGroup in deploymentGroups)
            {
                var sorted = dayGroup.OrderBy(x => x.TimePunch).ToList();
                double dayHours = 0;

                for (int i = 0; i < sorted.Count; i += 2)
                {
                    var punchIn = sorted[i].TimePunch;
                    if (i + 1 < sorted.Count)
                    {
                        var punchOut = sorted[i + 1].TimePunch;
                        var duration = (punchOut - punchIn).TotalHours;
                        if (duration > 0 && duration <= 24)
                            dayHours += duration;
                    }
                    else
                    {
                        var defaultPunchOut = punchIn.AddHours(8);
                        var midnight = punchIn.Date.AddDays(1);
                        if (defaultPunchOut > midnight)
                            defaultPunchOut = midnight;
                        dayHours += (defaultPunchOut - punchIn).TotalHours;
                    }
                }

                totalHours += dayHours;

                var orgEventId = dayGroup
                    .Select(x => x.OrganizationEventId)
                    .FirstOrDefault(x => x.HasValue);

                if (orgEventId.HasValue)
                {
                    var key = Tuple.Create(g.Key, orgEventId.Value);
                    decimal? positionRate = rateLookup.ContainsKey(key) ? rateLookup[key] : (decimal?)null;
                    decimal? deploymentRate = deploymentRates.ContainsKey(orgEventId.Value) ? deploymentRates[orgEventId.Value] : (decimal?)null;
                    decimal effectiveRate = positionRate ?? deploymentRate ?? defaultRate;
                    totalImpact += (decimal)dayHours * effectiveRate;
                }
                else
                {
                    totalImpact += (decimal)dayHours * defaultRate;
                }
            }

            return new
            {
                UserId = g.Key,
                TotalDeployments = g.Select(x => x.OrganizationEventId).Distinct().Count(),
                TotalDays = g.Select(x => x.PunchDate).Distinct().Count(),
                TotalHours = Math.Round(totalHours, 2),
                TotalImpact = Math.Round(totalImpact, 2)
            };
        })
        .ToList();

    return new TeamImpactResult
    {
        TotalVolunteers = users.Count,
        TotalDeployments = punches.Select(x => x.OrganizationEventId).Distinct().Count(),
        TotalDays = users.Sum(x => x.TotalDays),
        TotalHours = users.Sum(x => x.TotalHours),
        TotalImpact = users.Sum(x => x.TotalImpact)
    };
}
}