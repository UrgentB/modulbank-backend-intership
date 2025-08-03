using ISO._4217;
using ISO._4217.Models;
using ModulBankIntership.Features.Transaction;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.Models
{
    public enum WalletType
    {
        Checking,
        Deposit,
        Credit
    }

    public class WalletModel(
        Guid id,
        Guid ownerId,
        string currencyCode,
        DateTime openDate,
        WalletType type,
        double interestRate = 0)
    {
        public Guid Id { get; set; } = id;

        public Guid OwnerId { get; set; } = ownerId;
        public string CurrencyCode { get; set; } = currencyCode ?? throw new ArgumentNullException(nameof(currencyCode));
        public WalletType Type { get; set; } = type;
        public decimal Balance { get; set; } = 0;
        public DateTime OpenDate { get; set; } = openDate;
        public DateTime CloseDate { get; set; } = default(DateTime);
        public double InterestRate { get; set; } = interestRate;
        public List<TransactionModel> Transactions { get; set; } = [];


    }
}
