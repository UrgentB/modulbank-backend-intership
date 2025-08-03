using FluentValidation;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.ValidationExtensionsRules;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetWallet
{
    public class GetWalletValidation: AbstractValidator<GetWalletQuary>
    {
        public GetWalletValidation(IWalletDbContext walletDbContext)
        {
            RuleFor(x => x.WalletId).WalletExists(walletDbContext);
        }
    }
}
