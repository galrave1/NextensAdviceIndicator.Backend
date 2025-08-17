using NextensAdviceIndicator.Core.Models;

namespace NextensAdviceIndicator.Core.Services
{
    public sealed class IncomeVolatilityReportService : IIncomeVolatilityReportService
    {
        public IEnumerable<IncomeVolatilityReport> Build(IEnumerable<ClientYear> dataBlobs)
        {
            // TODO: Implement methods to generate income volatility reports.
            throw new NotImplementedException("Income volatility report generation is not yet implemented.");
        }
    }
}
