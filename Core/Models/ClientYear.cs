namespace NextensAdviceIndicator.Core.Models
{
    /// <summary>
    /// a class representing a client's financial data for a specific year.
    /// this is the base data model for all reports
    /// for ease of use I added the 'TotalCapital' property which is the sum of all capital assets
    /// </summary>
    public sealed class ClientYear
    {
        public Guid Id { get; set; }
        public Guid ClientId { get; set; }
        public int Year { get; set; }
        public decimal Income { get; set; }
        public decimal RealEstatePropertyValue { get; set; }
        public decimal BankBalanceNational { get; set; }
        public decimal BankbalanceInternational { get; set; }
        public decimal StockInvestments { get; set; }

        public decimal TotalCapital =>
            BankBalanceNational + BankbalanceInternational + StockInvestments;
    }
}
