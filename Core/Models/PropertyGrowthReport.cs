namespace NextensAdviceIndicator.Core.Models
{
    /// <summary>
    /// a class representing a property growth report
    /// </summary>
    public sealed class PropertyGrowthReport
    {
        public Guid ClientId { get; set; }
        public int MostRecentYear { get; set; }
        public List<PropertyGrowth> Growth { get; set; } = new();
        public decimal Score => Growth.Sum(g => g.PercentGain);
    }
}
