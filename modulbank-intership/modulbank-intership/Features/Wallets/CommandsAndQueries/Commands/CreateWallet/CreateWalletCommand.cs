using MediatR;
using ModulBankIntership.Features.Wallets.Models;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries.Commands.CreateWallet
{
    public class CreateWalletCommand: IRequest<Guid>
    {
        public Guid Id { get; set; }
        public Guid OwnerId { get; set; }
        public string CurrencyCode { get; set; } = null!;
        public DateTime OpenDate { get; set; }
        public WalletType Type { get; set; }
        public double InterestRate { get; set; }
    }
}
