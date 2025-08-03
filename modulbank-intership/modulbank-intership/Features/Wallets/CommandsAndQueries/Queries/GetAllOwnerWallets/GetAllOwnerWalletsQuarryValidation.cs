using FluentValidation;
using ModulBankIntership.Features.Services;


// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetAllOwnerWallets
{
    public class GetAllOwnerWalletsQuarryValidation: AbstractValidator<GetAllOwnerWalletsQuarry>
    {
        public GetAllOwnerWalletsQuarryValidation(IOwnerValidatioService ownerValidatioService)
        {
            RuleFor(x => x.OwnerId)
                .Must(ownerValidatioService.CheckOwner)
                .WithMessage("Такого пользователя не существует");
        }
    }
}
