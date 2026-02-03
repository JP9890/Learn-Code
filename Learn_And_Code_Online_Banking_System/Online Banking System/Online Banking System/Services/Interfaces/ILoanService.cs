using Online_Banking_System.Models;
using System.Collections.Generic;

namespace Online_Banking_System.Services.Interfaces
{
    public interface ILoanService
    {
        void ApplyForLoan(LoanRequest request, string accountNumber);
        Loan GetLoan(string loanId);
        void ApproveLoan(string loanId);
        List<Loan> GetLoansForAccount(string accountNumber);
    }
}
