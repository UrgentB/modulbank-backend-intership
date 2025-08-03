using MediatR;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.Models;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetWallet
{
    public class GetWalletHandler(IWalletDbContext walletDbContext): IRequestHandler<GetWalletQuary, WalletModel>
    {
        private IWalletDbContext WalletDbContext { get; } = walletDbContext;

        public Task<WalletModel> Handle(GetWalletQuary request, CancellationToken cancellationToken)
        {
            return Task.FromResult(walletDbContext.Wallets.First(x => x.Id == request.WalletId));
        }
    }
}
