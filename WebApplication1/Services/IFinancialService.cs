using FinancialApp.Models;

namespace FinancialApp.Services
{
    public interface IFinancialService
    {
        List<TransactionGroup> GetMonthlyTransactionGroups(Guid walletId, DateTime month);
        List<WalletTransaction> GetTop3Expenses(Guid walletId, DateTime month);
        List<WalletTransactionReport> GetWalletReports(DateTime month);
    }
}