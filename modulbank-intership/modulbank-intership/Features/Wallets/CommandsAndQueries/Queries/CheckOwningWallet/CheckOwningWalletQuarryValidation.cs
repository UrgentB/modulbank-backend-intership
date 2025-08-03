using FluentValidation;
using ModulBankIntership.Features.Services;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.ValidationExtensionsRules;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.CheckOwningWallet
{
    public class CheckOwningWalletQuarryValidation: AbstractValidator<CheckOwningWalletQuarry>
    {
        public CheckOwningWalletQuarryValidation(IWalletDbContext walletDbContext, IOwnerValidatioService ownerValidationService)
        {
            RuleFor(x => x.WalletId)
                .WalletExists(walletDbContext);
            RuleFor(x => x.OwnerId)
                .Must(ownerValidationService.CheckOwner);
        }
    }
}
