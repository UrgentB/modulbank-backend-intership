
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет

using MediatR;
using ModulBankIntership.Features.Wallets.CommandsAndQueries;

namespace ModulBankIntership.Features.Transaction.CommandsAndQuaries.Commands.CreateTransaction
{
    public class CreateTransactionCommand: IRequest<Guid>, INeedWalletId
    {
        public Guid Id { get; set; }
        public Guid WalletId { get; set; }
        public Guid? CounterpartyWalletId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = null!;
        public TransactionType Type { get; set; }
        public string Description { get; set; } = null!;
    }
}
