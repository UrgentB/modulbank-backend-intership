using MediatR;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.UpdateWallet.CarryOutTransactionWallet
{
    public class CarryOutTransactionWalletCommand: IRequest, INeedWalletId
    {
        public Guid WalletId { get; set; }
        public Guid TransactionId { get; set; }
    }
}
