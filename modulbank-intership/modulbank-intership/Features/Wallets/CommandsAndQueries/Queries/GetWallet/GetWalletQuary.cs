
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет

using MediatR;
using ModulBankIntership.Features.Wallets.Models;

namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetWallet
{
    public class GetWalletQuary: IRequest<WalletModel>, INeedWalletId
    {
        public Guid WalletId { get; set; }
    }
}
