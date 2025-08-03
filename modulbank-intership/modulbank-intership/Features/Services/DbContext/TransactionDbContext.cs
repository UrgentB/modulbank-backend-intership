using ModulBankIntership.Features.Transaction;


// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Services.DbContext;

public class TransactionDbContext : ITransactionDbContext
{
    public List<TransactionModel> Transactions { get; set; } = [];
}