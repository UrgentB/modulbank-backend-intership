using FluentValidation;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.ValidationExtensionsRules;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.DeleteWallet
{
    public class DeleteWalletCommandValidation: AbstractValidator<DeleteWalletCommand>
    {
        public DeleteWalletCommandValidation(IWalletDbContext walletDbContext)
        {
            RuleFor(x => x.WalletId).WalletExists(walletDbContext);
            RuleFor(x => x)
                .Must(x =>
                {
                    var walletCloseDate =  walletDbContext.Wallets.Find(wallet => wallet.Id == x.WalletId)!.CloseDate;
                    return walletCloseDate < DateTime.Now && walletCloseDate != default(DateTime);
                })
                .WithMessage("Счёт уже закрыт");
            RuleFor(x => x.CloseDateTime)
                .NotEmpty();

            RuleFor(x => x)
                .Must(x =>
                {
                    return walletDbContext.Wallets
                        .Find(wallet => wallet.Id == x.WalletId)!
                        .OpenDate < x.CloseDateTime;
                })
                .WithMessage("Нельзя закрыть счёт до открытия");
        }
    }
}
