using System.Collections.Generic;
using Online_Banking_System.Models;

namespace Online_Banking_System.Repositories.Interfaces
{
    public interface IAccountRepository
    {
        Account GetByNumber(string number);
        void Add(Account account);
        void Save();
    }
}
