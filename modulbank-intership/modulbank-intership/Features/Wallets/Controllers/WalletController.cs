using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.CreateWallet;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.DeleteWallet;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.SetNewOwner;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.UpdateWallet.CarryOutTransactionWallet;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.CheckOwningWallet;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetAllOwnerWallets;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetAllWallets;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetWallet;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await mediator.Send(new GetWalletsQuery());
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            try
            {
                var result = await mediator.Send(new GetWalletQuary(){WalletId = id});
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(FormatErrors(ex.Errors));
            }
        }

        [HttpGet("owner/{id:guid}/{ownerId:guid}")]
        public async Task<IActionResult> CheckOwningWallet([FromRoute] Guid id, [FromRoute] Guid ownerId)
        {
            try
            {
                var result = await mediator.Send(new CheckOwningWalletQuarry() { WalletId = id, OwnerId = ownerId });
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(FormatErrors(ex.Errors));
            }
        }

        [HttpGet("owner/{ownerId:guid}")]
        public async Task<IActionResult> GetAllOwnerWallets([FromRoute] Guid ownerId)
        {
            try
            {
                var result = await mediator.Send(new GetAllOwnerWalletsQuarry() { OwnerId = ownerId });
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(FormatErrors(ex.Errors));
            }
        }

        [HttpPatch("{id:guid}/{newOwnerId:guid}")]
        public Task<IActionResult> SetNewOwnerWallet([FromRoute] SetNewOwnerCommand command)
        {
            try
            {
                var result =  mediator.Send(command);
                return Task.FromResult<IActionResult>(Ok(result));
            }
            catch (ValidationException ex)
            {
                return Task.FromResult<IActionResult>(BadRequest(FormatErrors(ex.Errors)));
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateWallet([FromBody] CreateWalletCommand command)
        {
            try
            {
                var result = await mediator.Send(command);
                return Ok(result);
            }
            catch (ValidationException ex)
            {
                return BadRequest(FormatErrors(ex.Errors));
            }
        }

        [HttpPatch("{id}/{transactionId}")]
        public async Task<IActionResult> Put(CarryOutTransactionWalletCommand command)
        {
            try
            {
                await mediator.Send(command);
                return Ok();
            }
            catch (ValidationException ex)
            {
                return BadRequest(FormatErrors(ex.Errors));
            }
        }
        
        [HttpDelete("{id:guid}/{closeDate:datetime}")]
        public async Task<IActionResult> Delete([FromBody] DeleteWalletCommand command)
        {
            try
            {
                await mediator.Send(command);
                return Ok();
            }
            catch (ValidationException ex)
            {
                return BadRequest(FormatErrors(ex.Errors));
            }
        }

        private static Dictionary<string, string[]> FormatErrors(IEnumerable<ValidationFailure> errors)
        {
            return errors
                .GroupBy(x => x.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ErrorMessage).ToArray()
                );
        }
    }
}
