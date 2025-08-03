using MediatR;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.DeleteWallet
{
    public class DeleteWalletCommand: IRequest, INeedWalletId
    {
        public Guid WalletId { get; set; }
        public DateTime CloseDateTime { get; set; }
    }
}
