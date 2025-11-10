using Microsoft.AspNetCore.Mvc;
using FinancialApp.Models;
using FinancialApp.Repositories;

namespace FinancialApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly IBaseModelRepo<WalletTransaction> _repository;

        public TransactionsController(IBaseModelRepo<WalletTransaction> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var transactions = _repository.GetAll();
                return Ok(transactions);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            try
            {
                var transaction = _repository.Get(id);
                if (transaction == null) return NotFound();
                return Ok(transaction);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] WalletTransaction transaction)
        {
            try
            {
                if (transaction == null) return BadRequest("Transaction object is null");
                
                if (transaction.Type == TransactionType.Expense)
                {
                    var walletRepo = HttpContext.RequestServices.GetService<IBaseModelRepo<Wallet>>();
                    var wallet = walletRepo.Get(transaction.WalletId);
                        
                    if (wallet == null) 
                        return BadRequest("Кошелек не найден");
                        
                    if (!wallet.CanMakeExpense(transaction.Amount))
                    {
                        return BadRequest($"Недостаточно средств. Доступно: {wallet.CurrentBalance:C}, требуется: {transaction.Amount:C}");
                    }
                }
                
                transaction.Id = Guid.NewGuid();
                if (transaction.Date == default)
                    transaction.Date = DateTime.UtcNow;
                    
                var created = _repository.Create(transaction);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] WalletTransaction transaction)
        {
            try
            {
                if (id != transaction.Id) return BadRequest("ID mismatch");
                
                var existing = _repository.Get(id);
                if (existing == null) return NotFound();
                
                var updated = _repository.Update(transaction);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            try
            {
                var existing = _repository.Get(id);
                if (existing == null) return NotFound();
                
                _repository.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}