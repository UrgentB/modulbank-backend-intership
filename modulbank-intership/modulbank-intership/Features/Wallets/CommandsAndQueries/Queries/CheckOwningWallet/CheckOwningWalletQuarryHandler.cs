using MediatR;
using ModulBankIntership.Features.Services.DbContext;


// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.CheckOwningWallet
{
    public class CheckOwningWalletQuarryHandler(IWalletDbContext walletDbContext): IRequestHandler<CheckOwningWalletQuarry, bool>
    {
        private readonly IWalletDbContext _walletDbContext = walletDbContext;

        public async Task<bool> Handle(CheckOwningWalletQuarry request, CancellationToken cancellationToken)
        {
            return _walletDbContext.Wallets
                .Any(x => x.Id == request.WalletId && x.OwnerId == request.OwnerId);
        }
    }
}
