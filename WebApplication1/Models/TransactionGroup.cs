namespace FinancialApp.Models
{
    public class TransactionGroup
    {
        public TransactionType Type { get; set; }
        public decimal TotalAmount { get; set; }
        public List<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();
    }
}