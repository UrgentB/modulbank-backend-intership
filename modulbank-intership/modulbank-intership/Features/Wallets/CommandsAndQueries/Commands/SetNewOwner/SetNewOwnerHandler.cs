using MediatR;
using ModulBankIntership.Features.Services.DbContext;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.SetNewOwner
{
    public class SetNewOwnerHandler(IWalletDbContext walletDbContext) : IRequestHandler<SetNewOwnerCommand>
    {
        public Task Handle(SetNewOwnerCommand request, CancellationToken cancellationToken)
        {
            walletDbContext.Wallets.Find(x => request.WalletId == x.Id)!.OwnerId = request.NewOwnerId;
            return Task.CompletedTask;
        }
    }
}
