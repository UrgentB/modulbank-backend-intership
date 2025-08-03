using MediatR;
using ModulBankIntership.Features.Wallets.Models;
using System.Collections.Generic;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Queries.GetAllOwnerWallets
{
    public class GetAllOwnerWalletsQuarry : IRequest<IEnumerable<WalletModel>>
    {
        public Guid OwnerId { get; set; }
    }
}