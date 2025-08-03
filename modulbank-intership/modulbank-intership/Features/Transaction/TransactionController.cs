using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ModulBankIntership.Features.Transaction.CommandsAndQuaries.Commands.CreateTransaction;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Transaction
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;
        // POST api/<TransactionController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateTransactionCommand command)
        {
            try
            {
                var result = _mediator.Send(command);
                return Ok(result);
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
