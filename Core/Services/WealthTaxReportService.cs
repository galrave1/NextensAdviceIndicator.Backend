using NextensAdviceIndicator.Core.Models;

namespace NextensAdviceIndicator.Core.Services
{
    /// <summary>
    /// calculate wealth tax reports based on client data
    /// •	A Wealth Tax Indicator: If the Total Capital is larger than (200 000). Calculation: Total Capital = BankBalanceNational + BankbalanceInternational + StockInvestments. Check this indicator only for a customer’s most recent year.
    /// the 'TotalCapital' is a calculated value based on the formula
    /// </summary>
    public sealed class WealthTaxReportService : IWealthTaxReportService
    {
        private const decimal WealthTaxThreshold = 200_000m;

        public IEnumerable<WealthTaxReport> Build(IEnumerable<ClientYear> dataBlobs)
        {
            return dataBlobs
                ///group by ClientId
                .GroupBy(b => b.ClientId)
                .Select(g =>
                {
                    ///get the most recent year for each client
                    ClientYear? mostRecent = g.MaxBy(b => b.Year)!;
                    ///check if the TotalCapital exceeds the WealthTaxThreshold and return a WealthTaxReport if it does
                    return (mostRecent.TotalCapital > WealthTaxThreshold)
                        ? new WealthTaxReport
                        {
                            ClientId = g.Key,
                            Year = mostRecent.Year,
                            TotalCapital = mostRecent.TotalCapital
                        }
                        : null;
                })
                /// filter out null reports
                .Where(x => x != null)!
                /// order by TotalCapital descending
                .OrderByDescending(x => x!.TotalCapital)!;
        }
    }
}
