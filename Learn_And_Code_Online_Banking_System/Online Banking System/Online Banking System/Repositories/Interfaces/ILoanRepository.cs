using Online_Banking_System.Models;
using System.Collections.Generic;

namespace Online_Banking_System.Repositories.Interfaces
{
    public interface ILoanRepository
    {
        void Add(Loan loan);
        Loan GetById(string id);
        List<Loan> GetAll();
        void Save();
    }
}
