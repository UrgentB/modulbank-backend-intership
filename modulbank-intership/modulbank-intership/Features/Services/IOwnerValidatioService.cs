// ReSharper disable IdentifierTypo Решарпер видит опечатку, хотя её нет
namespace ModulBankIntership.Features.Services
{
    public interface IOwnerValidatioService
    {
        public bool CheckOwner(Guid id);
    }
}