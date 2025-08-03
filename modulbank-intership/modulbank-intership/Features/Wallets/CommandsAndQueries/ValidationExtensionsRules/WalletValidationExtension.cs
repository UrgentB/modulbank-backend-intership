
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет

using FluentValidation;
using ModulBankIntership.Features.Services.DbContext;

namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.ValidationExtensionsRules
{
    public static class WalletValidationExtensionRules
    {
        public static IRuleBuilder<T, Guid> WalletExists<T>(this IRuleBuilder<T, Guid> ruleBuilder,IWalletDbContext walletDbContext ) where T : INeedWalletId
        {
            return ruleBuilder
                .NotEmpty()
                .Must(idFromCommand => walletDbContext.Wallets.Any(x => x.Id.Equals(idFromCommand)))
                .WithMessage("Такого счёта нет");
        }
    }
}
