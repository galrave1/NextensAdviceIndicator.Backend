using NextensAdviceIndicator.Core.Models;

namespace NextensAdviceIndicator.Infrastructure
{
    public interface IBlobRepository
    {
        Task<IReadOnlyList<ClientYear>> GetAllAsync(CancellationToken ct = default);
    }
}
