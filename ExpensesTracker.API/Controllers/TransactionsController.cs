using ExpensesTracker.API.Data;
using ExpensesTracker.API.Data.Services;
using ExpensesTracker.API.Dtos;
using ExpensesTracker.API.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExpensesTracker.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors("AllowAll")]
    public class TransactionsController(ITransactionsService transactionsService) : ControllerBase
    {

        [HttpGet("All")]
        public ActionResult GetAll()
        {
            var nameIdentifierClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(nameIdentifierClaim))
                return BadRequest("Could not get the user id");

            if (!int.TryParse(nameIdentifierClaim, out var userId))
                return BadRequest();

            var allTransactions = transactionsService.GetAll(userId);
            return Ok(allTransactions);
        }


        [HttpGet("Details/{id}")]
        public IActionResult Get(int id)
        {
            var transactionDb = transactionsService.GetById(id);
            if(transactionDb== null)
            {
                return NotFound();
            }
            return Ok(transactionDb);
        }

        [HttpPost("Create")]
        public IActionResult CreateTransaction([FromBody]PostTransactionDto payload)
        {

            var nameIdentifierClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(nameIdentifierClaim))
                return BadRequest("Could not get the user id");

            if (!int.TryParse(nameIdentifierClaim, out var userId))
                return BadRequest();

            var newTransaction = transactionsService.Add(payload, userId);
            return Ok(newTransaction);
        }


        [HttpPut("Update/{id}")]
        public IActionResult UpdateTransaction(int id, [FromBody]PutTransactionDto payload)
        {
            var updatedTransaction = transactionsService.Update(id, payload);
            if(updatedTransaction==null)
                return NotFound();

            return Ok(updatedTransaction);

        }


        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteTransaction(int id)
        {
            transactionsService.Delete(id);
            return Ok();
        }
    }
}
