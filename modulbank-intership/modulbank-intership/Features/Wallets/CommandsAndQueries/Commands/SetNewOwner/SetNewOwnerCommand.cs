
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет

using MediatR;

namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.SetNewOwner
{
    public class SetNewOwnerCommand: IRequest, INeedWalletId
    {
        public Guid WalletId { get; set; }
        public Guid NewOwnerId { get; set; }
    }
}
