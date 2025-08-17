using NextensAdviceIndicator.Core.Models;

namespace NextensAdviceIndicator.Core.Services
{
    /// <summary>
    /// interface for the property growth report service
    /// </summary>
    public interface IPropertyGrowthReportService
    {
        IEnumerable<PropertyGrowthReport> Build(IEnumerable<ClientYear> blobs);
    }
}
