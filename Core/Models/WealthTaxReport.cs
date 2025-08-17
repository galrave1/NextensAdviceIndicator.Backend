namespace NextensAdviceIndicator.Core.Models
{
    /// <summary>
    /// a class representing a wealth tax report
    /// </summary>
    public sealed class WealthTaxReport
    {
        public Guid ClientId { get; set; }
        public int Year { get; set; }
        public decimal TotalCapital { get; set; }
    }
}
