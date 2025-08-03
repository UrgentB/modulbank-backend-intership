
// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Wallets.CommandsAndQueries
{
    public interface INeedWalletId
    {
        public Guid WalletId { get; set; }
    }
}