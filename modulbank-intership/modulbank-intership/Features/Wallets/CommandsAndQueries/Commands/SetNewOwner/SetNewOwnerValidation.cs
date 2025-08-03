using FluentValidation;
using ModulBankIntership.Features.Services;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.ValidationExtensionsRules;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.SetNewOwner
{
    public class SetNewOwnerValidation: AbstractValidator<SetNewOwnerCommand>
    {
        public SetNewOwnerValidation(IWalletDbContext walletDbContext, IOwnerValidatioService ownerValidatioService)
        {
            RuleFor(x => x.WalletId)
                .WalletExists(walletDbContext);
            RuleFor(x => x.NewOwnerId)
                .Must(ownerValidatioService.CheckOwner);
        }
    }
}
