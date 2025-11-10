using FinancialApp.Models;
using FinancialApp.Repositories;

namespace FinancialApp.Services
{
    public class FinancialService : IFinancialService
    {
        private readonly IBaseModelRepo<Wallet> _walletRepo;
        private readonly IBaseModelRepo<WalletTransaction> _transactionRepo;

        public FinancialService(
            IBaseModelRepo<Wallet> walletRepo,
            IBaseModelRepo<WalletTransaction> transactionRepo)
        {
            _walletRepo = walletRepo;
            _transactionRepo = transactionRepo;
        }

        public List<TransactionGroup> GetMonthlyTransactionGroups(Guid walletId, DateTime month)
        {
            var wallet = _walletRepo.Get(walletId);
            if (wallet == null) return new List<TransactionGroup>();

            var transactions = wallet.Transactions
                .Where(t => t.Date.Year == month.Year && t.Date.Month == month.Month)
                .ToList();

            var groups = transactions
                .GroupBy(t => t.Type)
                .Select(g => new TransactionGroup
                {
                    Type = g.Key,
                    TotalAmount = g.Sum(t => t.Amount),
                    Transactions = g.OrderBy(t => t.Date).ToList()
                })
                .OrderByDescending(g => g.TotalAmount)
                .ToList();

            return groups;
        }

        public List<WalletTransaction> GetTop3Expenses(Guid walletId, DateTime month)
        {
            var wallet = _walletRepo.Get(walletId);
            if (wallet == null) return new List<WalletTransaction>();

            return wallet.Transactions
                .Where(t => t.Type == TransactionType.Expense &&
                           t.Date.Year == month.Year &&
                           t.Date.Month == month.Month)
                .OrderByDescending(t => t.Amount)
                .Take(3)
                .ToList();
        }

        public List<WalletTransactionReport> GetWalletReports(DateTime month)
        {
            var wallets = _walletRepo.GetAll();
            var reports = new List<WalletTransactionReport>();

            foreach (var wallet in wallets)
            {
                var groups = GetMonthlyTransactionGroups(wallet.Id, month);
                var topExpenses = GetTop3Expenses(wallet.Id, month);

                reports.Add(new WalletTransactionReport
                {
                    Wallet = wallet,
                    Month = month,
                    TransactionGroups = groups,
                    TopExpenses = topExpenses
                });
            }

            return reports;
        }
    }
}