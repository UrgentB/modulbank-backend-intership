using MediatR;
using ModulBankIntership.Features.Services.DbContext;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Transaction.CommandsAndQuaries.Commands.CreateTransaction
{
    public class CreateTransactionHandler(ITransactionDbContext transactionDbContext): IRequestHandler<CreateTransactionCommand, Guid>
    {
        public Task<Guid> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
        {
            transactionDbContext.Transactions.Add
            (
                new TransactionModel
                (
                    request.Id,
                    request.WalletId,
                    request.CounterpartyWalletId,
                    request.Amount,
                    request.Currency,
                    request.Type,
                    request.Description
                )
            );
            return Task.FromResult(request.Id);
        }
    }
}
