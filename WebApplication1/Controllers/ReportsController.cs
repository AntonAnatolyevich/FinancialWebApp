using Microsoft.AspNetCore.Mvc;
using FinancialApp.Services;

namespace FinancialApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IFinancialService _financialService;

        public ReportsController(IFinancialService financialService)
        {
            _financialService = financialService;
        }

        [HttpGet("monthly/{walletId}")]
        public IActionResult GetMonthlyReport(Guid walletId, [FromQuery] DateTime month)
        {
            try
            {
                var groups = _financialService.GetMonthlyTransactionGroups(walletId, month);
                var topExpenses = _financialService.GetTop3Expenses(walletId, month);

                return Ok(new
                {
                    TransactionGroups = groups,
                    TopExpenses = topExpenses
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("all-wallets")]
        public IActionResult GetAllWalletsReport([FromQuery] DateTime month)
        {
            try
            {
                var reports = _financialService.GetWalletReports(month);
                return Ok(reports);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}