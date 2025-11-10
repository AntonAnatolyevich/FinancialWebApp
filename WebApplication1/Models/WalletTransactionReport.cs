namespace FinancialApp.Models
{
    public class WalletTransactionReport
    {
        public Wallet Wallet { get; set; } = new Wallet();
        public DateTime Month { get; set; }
        public List<TransactionGroup> TransactionGroups { get; set; } = new List<TransactionGroup>();
        public List<WalletTransaction> TopExpenses { get; set; } = new List<WalletTransaction>();
    }
}