using Microsoft.AspNetCore.Mvc;
using FinancialApp.Repositories;
using FinancialApp.Models;
using FinancialApp.Services;

namespace FinancialApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFinancialService _financialService;
        private readonly IBaseModelRepo<Wallet> _walletRepo;

        public HomeController(
            IFinancialService financialService,
            IBaseModelRepo<Wallet> walletRepo)
        {
            _financialService = financialService;
            _walletRepo = walletRepo;
        }

        public IActionResult Index()
        {
            var wallets = _walletRepo.GetAll();
            return View(wallets);
        }

        [HttpGet]
        public IActionResult MonthlyReport(Guid walletId, DateTime? month = null)
        {
            month ??= DateTime.Now;

            var wallet = _walletRepo.Get(walletId);
            if (wallet == null)
                return NotFound();

            var groups = _financialService.GetMonthlyTransactionGroups(walletId, month.Value);
            var topExpenses = _financialService.GetTop3Expenses(walletId, month.Value);

            ViewBag.Wallet = wallet;
            ViewBag.Month = month.Value;
            ViewBag.TransactionGroups = groups;
            ViewBag.TopExpenses = topExpenses;
            ViewBag.Wallets = _walletRepo.GetAll();

            return View();
        }

        [HttpPost]
        public IActionResult MonthlyReport(Guid walletId, DateTime month)
        {
            return RedirectToAction("MonthlyReport", new { walletId, month });
        }

        public IActionResult AllWalletsReport(DateTime? month = null)
        {
            month ??= DateTime.Now;

            var reports = _financialService.GetWalletReports(month.Value);
            ViewBag.Month = month.Value;
            ViewBag.Reports = reports;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}