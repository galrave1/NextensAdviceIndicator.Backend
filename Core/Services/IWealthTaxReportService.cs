using NextensAdviceIndicator.Core.Models;

namespace NextensAdviceIndicator.Core.Services
{
    /// <summary>
    /// interface for the wealth tax report service
    /// </summary>
    public interface IWealthTaxReportService
    {
        IEnumerable<WealthTaxReport> Build(IEnumerable<ClientYear> blobs);
    }
}
