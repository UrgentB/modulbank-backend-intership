
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет

using FluentValidation;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.ValidationExtensionsRules;

namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.UpdateWallet.CarryOutTransactionWallet
{
    public class CarryOutTransactionWalletValidator: AbstractValidator<CarryOutTransactionWalletCommand>
    {
        public CarryOutTransactionWalletValidator(IWalletDbContext walletDbContext, ITransactionDbContext transactionDbContext)
        {
            RuleFor(x => x.WalletId)
                .WalletExists(walletDbContext);
            RuleFor(x => x.TransactionId)
                .Must(transactionId => transactionDbContext.Transactions.Any(t => t.Id == transactionId))
                .WithMessage("Такой транзакции не существует")
                .Must(t =>
                {
                    var transaction = transactionDbContext.Transactions.Find(x => x.Id == t);
                    return transaction!.DateTime == default;
                })
                .WithMessage("Транзакция уже была проведена");
        }
    }
}
