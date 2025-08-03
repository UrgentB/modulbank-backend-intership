// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Transaction
{
    public class TransactionModel(
        Guid id,
        Guid accountId,
        Guid? counterpartyAccountId,
        decimal amount,
        string currency,
        TransactionType type,
        string description)
    {
        public Guid Id { get; set; } = id;
        public Guid WalletId { get; set; } = accountId;
        public Guid? CounterpartyWalletId { get; set; } = counterpartyAccountId;
        public decimal Amount { get; set; } = amount;
        public string Currency { get; set; } = currency ?? throw new ArgumentNullException(nameof(currency));
        public TransactionType Type { get; set; } = type;
        public string Description { get; set; } = description ?? throw new ArgumentNullException(nameof(description));
        public DateTime DateTime { get; set; } = default;
    }

    public enum TransactionType
    {
        Credit,
        Debit
    }
}
