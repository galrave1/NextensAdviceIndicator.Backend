namespace NextensAdviceIndicator.Core.Models
{
    /// <summary>
    /// class representing the growth of a property over a specified year.
    /// </summary>
    public sealed class PropertyGrowth
    {
        public int CompareYear { get; set; }
        public decimal FromValue { get; set; }
        public decimal ToValue { get; set; }
        public decimal PercentGain { get; set; }
    }
}
