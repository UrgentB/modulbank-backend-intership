using MediatR;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Transaction;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.UpdateWallet.CarryOutTransactionWallet
{
    public class CarryOutTransactionWalletCommandHandler(IWalletDbContext walletDbContext, ITransactionDbContext transactionDbContext) : IRequestHandler<CarryOutTransactionWalletCommand>
    {
        public Task Handle(CarryOutTransactionWalletCommand request, CancellationToken cancellationToken)
        {
            var wallet = walletDbContext.Wallets.Find(w => w.Id == request.WalletId);
            var transaction = transactionDbContext.Transactions.Find(t => t.Id == request.TransactionId);

            decimal k = transaction!.Type == TransactionType.Debit ? 1 : -1;
            wallet!.Balance += k * transaction.Amount;
            if (transaction.CounterpartyWalletId.HasValue)
            {
                walletDbContext.Wallets.Find(w => w.Id == transaction.CounterpartyWalletId)!.Balance += k * -1 * transaction.Amount;
                //стоит ли добавлять для контрагента собсвтенную транзакцию?
            }

            transaction.DateTime = DateTime.Now;
            wallet.Transactions.Add(transaction);
            return Task.CompletedTask;
        }

    }
}
