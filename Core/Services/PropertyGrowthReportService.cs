using NextensAdviceIndicator.Core.Models;

namespace NextensAdviceIndicator.Core.Services
{
    /// <summary>
    /// calculate property growth reports based on client data
    /// •	Real estate / property value growth indicator: If the RealEstatePropertyValue of the customer’s most recent year has increased by at least 15% compared to any of 3 previous years. Display total percentage gain compared to each of the 3 years and the total values.
    /// </summary>
    public sealed class PropertyGrowthReportService : IPropertyGrowthReportService
    {
        private decimal percentage = 15m;
        public IEnumerable<PropertyGrowthReport> Build(IEnumerable<ClientYear> dataBlobs)
        {
            List<PropertyGrowthReport> results = new List<PropertyGrowthReport>();

            // Group the data by ClientId
            foreach (var group in dataBlobs.GroupBy(b => b.ClientId))
            {
                // Order the years for each client and find the most recent year
                List<ClientYear> clientYears = group.OrderBy(b => b.Year).ToList();
                
                // for this you must hace at list 2 years of data
                if (clientYears.Count < 2) continue;

                // get the last item in the list, most recent year
                ClientYear mostRecentYear = clientYears[^1];

                // get the previous 3 years, if there are not enough years, skip this client
                List<ClientYear> clientPrevYears = clientYears.Where(y => y.Year < mostRecentYear.Year)
                    .OrderByDescending(y => y.Year).Take(3).ToList();

                if (!clientPrevYears.Any()) continue;
                
                // check if the most recent year has 15% growth compared to last 3 years
                if (cleateHasGrowth(mostRecentYear, clientPrevYears)) continue;

                PropertyGrowthReport report = new PropertyGrowthReport
                {
                    ClientId = group.Key,
                    MostRecentYear = mostRecentYear.Year
                };

                // iterate on the previous 3 years to check growth percentage
                foreach (ClientYear prev in clientPrevYears)
                {
                    var pct = (mostRecentYear.RealEstatePropertyValue - prev.RealEstatePropertyValue)
                            / prev.RealEstatePropertyValue * 100m;

                    report.Growth.Add(new PropertyGrowth
                    {
                        CompareYear = prev.Year,
                        FromValue = prev.RealEstatePropertyValue,
                        ToValue = mostRecentYear.RealEstatePropertyValue,
                        PercentGain = Math.Round(pct, 2)
                    });
                }

                if (report.Growth.Any())
                    results.Add(report);
            }

            return results.OrderByDescending(r => r.Score);
        }

        /// <summary>
        /// checks is the most recent year has 15% growth compared to any of the previous years
        /// if yes, returns false, otherwise true
        /// </summary>
        /// <param name="mostRecentYear"></param>
        /// <param name="clientYears"></param>
        /// <returns></returns>
        private bool cleateHasGrowth(ClientYear mostRecentYear, List<ClientYear> clientYears)
        {
            foreach (ClientYear prevYear in clientYears)
            {
                if (prevYear.RealEstatePropertyValue <= 0) continue;
                var pct = (mostRecentYear.RealEstatePropertyValue - prevYear.RealEstatePropertyValue)
                    / prevYear.RealEstatePropertyValue * 100m;
                if (pct >= percentage) return false;
            }
            return true;
        }
    }
}
