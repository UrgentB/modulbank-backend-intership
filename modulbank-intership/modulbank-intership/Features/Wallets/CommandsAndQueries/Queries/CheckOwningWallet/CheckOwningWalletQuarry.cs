using MediatR;
using System;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.CheckOwningWallet
{
    public class CheckOwningWalletQuarry: IRequest<bool>, INeedWalletId
    {
        public Guid WalletId { get; set; }
        public Guid OwnerId { get; set; }
    }
}
