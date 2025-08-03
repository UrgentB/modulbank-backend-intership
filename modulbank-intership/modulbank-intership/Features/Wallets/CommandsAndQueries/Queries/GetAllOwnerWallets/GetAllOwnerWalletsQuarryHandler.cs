
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет

using MediatR;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.Models;

namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetAllOwnerWallets
{
    public class GetAllOwnerWalletsQuarryHandler(IWalletDbContext walletDbContext): IRequestHandler<GetAllOwnerWalletsQuarry, IEnumerable<WalletModel>>
    {
        public Task<IEnumerable<WalletModel>> Handle(GetAllOwnerWalletsQuarry request, CancellationToken cancellationToken)
        {
            return Task.FromResult(walletDbContext.Wallets.Where(x => x.OwnerId == request.OwnerId));
        }
    }
}
