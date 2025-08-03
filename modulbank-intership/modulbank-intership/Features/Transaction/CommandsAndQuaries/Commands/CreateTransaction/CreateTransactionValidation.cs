
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет

using FluentValidation;
using ModulBankIntership.Features.Services;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.CommandsAndQueries.ValidationExtensionsRules;

namespace ModulBankIntership.Features.Transaction.CommandsAndQuaries.Commands.CreateTransaction
{
    public class CreateTransactionValidation: AbstractValidator<CreateTransactionCommand>
    {
        public CreateTransactionValidation(IWalletDbContext walletDbContext, ICurrencyValidationService currencyValidation)
        {
            const string notEmpty = "Не должен быть пустым";
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage(notEmpty);
            RuleFor(x => x.WalletId)
                .NotEmpty()
                .WithMessage(notEmpty)
                .WalletExists(walletDbContext);
            RuleFor(x => x.CounterpartyWalletId)
                .Must(x => !x.HasValue || walletDbContext.Wallets.Any(wallet => wallet.Id == x))
                .WithMessage("Кошелька с таким id нет");
            RuleFor(x => x)
                .Must(x => x.Id != x.CounterpartyWalletId)
                .WithMessage("Счёт не может быть своим же контрагентом");
            RuleFor(x => x.Amount)
                .NotEmpty()
                .WithMessage(notEmpty)
                .GreaterThan(0)
                .WithMessage("Кол-во не должно быть отрицательным");
            RuleFor(x => x.Currency)
                .Must(currencyValidation.CheckCurrency)
                .WithMessage("Неверый код валюты");
            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Нет такого типа транзакций");
        }
    }
}
