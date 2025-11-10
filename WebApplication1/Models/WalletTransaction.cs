namespace FinancialApp.Models
{
    public class WalletTransaction : BaseModel
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public string Description { get; set; } = string.Empty;
        public Guid WalletId { get; set; }
    }
}