using ModulBankIntership.Features.Wallets.Models;

// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Services.DbContext;

public class WalletDbContext : IWalletDbContext
{
    public List<WalletModel> Wallets { get; set; } = [];
}