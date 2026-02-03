using Online_Banking_System.Models;

namespace Online_Banking_System.Services.Interfaces
{
    public interface IAccountService
    {
        void CreateAccount(NewAccountRequestDTO request);
        Account GetAccount(string accountNumber);
        void Transfer(TransferRequest request);
    }
}
