using CQRS.Commands;
using CQRS.Models;
using CQRS.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WalletsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<WalletModel>> GetWallet(int id)
        {
            var query = new GetWalletBalanceQuery(id);
            var wallet = await _mediator.Send(query);
            if (wallet == null) return NotFound("Wallet not found.");
            return Ok(wallet);
        }

        [HttpPost]
        public async Task<ActionResult<WalletModel>> CreateWallet([FromQuery] int userId, [FromQuery] string currency = "USD")
        {
            var command = new CreateWalletCommand(userId, currency);
            var wallet = await _mediator.Send(command);
            return Ok(wallet);
        }

        [HttpPost("{id:int}/deposit")]
        public async Task<ActionResult<WalletModel>> Deposit(int id, [FromQuery] decimal amount)
        {
            var command = new DepositMoneyCommand(id, amount);
            var wallet = await _mediator.Send(command);
            if (wallet == null) return NotFound("Wallet not found.");
            return Ok(wallet);
        }

        [HttpPost("{id:int}/withdraw")]
        public async Task<ActionResult<WalletModel>> Withdraw(int id, [FromQuery] decimal amount)
        {
            var command = new WithdrawMoneyCommand(id, amount);
            var wallet = await _mediator.Send(command);
            if (wallet == null) return NotFound("Wallet not found or insufficient funds.");
            return Ok(wallet);
        }
    }
}
