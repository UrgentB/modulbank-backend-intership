using FluentValidation;
using ModulBankIntership.Features.Services;
using ModulBankIntership.Features.Wallets.Models;


// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.CreateWallet
{
    public class CreateWalletCommandValidator : AbstractValidator<CreateWalletCommand>
    {
        public CreateWalletCommandValidator(IOwnerValidatioService ownerValidatioService, ICurrencyValidationService currencyValidation)
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("Не может быть пустым");
            RuleFor(x => x.OwnerId)
                .NotEmpty()
                .WithMessage("Не может быть пустым");
            RuleFor(x => x.OwnerId)
                .Must(ownerValidatioService.CheckOwner)
                .WithMessage("Такого владельца нет");
            RuleFor(x => x.CurrencyCode)
                .NotEmpty()
                .WithMessage("Не может быть пустым");
            RuleFor(x => x.CurrencyCode)
                .Must(currencyValidation.CheckCurrency)
                .WithMessage("Предложенная валюта не найдена");
            RuleFor(x => x.Type)
                .IsInEnum()
                .WithMessage("Такого типа кошелька нет");
            RuleFor(x => x.InterestRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Процентная ставка не должна быть меньше нуля");
            RuleFor(x => x)
                .Must(x => x.Type == WalletType.Checking && x.InterestRate == 0)
                .WithMessage("Для типа Checking не предусмотрена процентная ставка");
            //RuleFor(x => x.OpenDate)
            //    .Must(x => x < DateTime.Now)
            //    .WithMessage("Счета из будущего! временной континиум наруешен!!!");
        }
    }
}
