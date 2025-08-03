using MediatR;
using ModulBankIntership.Features.Services.DbContext;
using ModulBankIntership.Features.Wallets.Models;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.DeleteWallet
{
    public class DeleteWalletCommandHandler(IWalletDbContext wallets) : IRequestHandler<DeleteWalletCommand>
    {
        private readonly IWalletDbContext _walletsDb = wallets;

        public Task Handle(DeleteWalletCommand request, CancellationToken cancellationToken)
        {
            _walletsDb.Wallets.First(x => x.Id == request.WalletId).CloseDate = request.CloseDateTime;
            return Task.CompletedTask;
        }
    }
}
