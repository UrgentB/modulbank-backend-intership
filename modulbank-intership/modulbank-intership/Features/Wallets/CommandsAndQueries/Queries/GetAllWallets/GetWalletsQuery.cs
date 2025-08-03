using MediatR;
using ModulBankIntership.Features.Wallets.Models;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetAllWallets
{
    public class GetWalletsQuery: IRequest<List<WalletModel>>
    {
        public List<Guid> Ids { get; set; } = null!;
    }
}
