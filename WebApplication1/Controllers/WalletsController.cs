using Microsoft.AspNetCore.Mvc;
using FinancialApp.Models;
using FinancialApp.Repositories;

namespace FinancialApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletsController : ControllerBase
    {
        private readonly IBaseModelRepo<Wallet> _repository;

        public WalletsController(IBaseModelRepo<Wallet> repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var wallets = _repository.GetAll();
                return Ok(wallets);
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
                var wallet = _repository.Get(id);
                if (wallet == null) return NotFound();
                return Ok(wallet);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public IActionResult Create([FromBody] Wallet wallet)
        {
            try
            {
                if (wallet == null) return BadRequest("Wallet object is null");
                
                wallet.Id = Guid.NewGuid();
                var created = _repository.Create(wallet);
                return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, [FromBody] Wallet wallet)
        {
            try
            {
                if (id != wallet.Id) return BadRequest("ID mismatch");
                
                var existing = _repository.Get(id);
                if (existing == null) return NotFound();
                
                var updated = _repository.Update(wallet);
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