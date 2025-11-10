namespace FinancialApp.Models
{
    public class Wallet : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public string Currency { get; set; } = "RUB";
        public decimal InitialBalance { get; set; }
        public List<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();

        public decimal CurrentBalance => 
            InitialBalance + 
            Transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Amount) -
            Transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Amount);

        public decimal GetMonthlyIncome(DateTime date) =>
            Transactions
                .Where(t => t.Type == TransactionType.Income && 
                           t.Date.Year == date.Year && 
                           t.Date.Month == date.Month)
                .Sum(t => t.Amount);

        public decimal GetMonthlyExpense(DateTime date) =>
            Transactions
                .Where(t => t.Type == TransactionType.Expense && 
                           t.Date.Year == date.Year && 
                           t.Date.Month == date.Month)
                .Sum(t => t.Amount);

        public bool CanMakeExpense(decimal amount) => CurrentBalance >= amount;
    }
}