using MediatR;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.Models;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.CreateWallet
{
    public class CreateWalletCommandHandler(IWalletDbContext wallets) : IRequestHandler<CreateWalletCommand, Guid>
    {
        public Task<Guid> Handle(CreateWalletCommand request, CancellationToken cancellationToken)
        {
            wallets.Wallets.Add
                (
                    new WalletModel
                        (
                            request.Id,
                            request.OwnerId,
                            request.CurrencyCode,
                            request.OpenDate,
                            request.Type,
                            request.InterestRate
                        )
                );
            return Task.FromResult(wallets.Wallets.Last().Id);
        }
    }
}
