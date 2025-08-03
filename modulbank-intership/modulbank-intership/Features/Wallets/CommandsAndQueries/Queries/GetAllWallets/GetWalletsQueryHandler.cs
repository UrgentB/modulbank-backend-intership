using MediatR;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.Models;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetAllWallets
{
    public class GetWalletsQueryHandler(IWalletDbContext walletDb) : IRequestHandler<GetWalletsQuery, List<WalletModel>>
    {
        public Task<List<WalletModel>> Handle(GetWalletsQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(walletDb.Wallets);
        }
    }
}
