using Online_Banking_System.Models;
using Online_Banking_System.Repositories.Interfaces;
using Online_Banking_System.Repositories;
using Online_Banking_System.Services.Interfaces;

namespace Online_Banking_System.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _repository;

        public LoanService()
        {
            _repository = new LoanRepository();
        }

        public void ApplyForLoan(LoanRequest request, string accountNumber)
        {
            var loan = CreateLoan(request, accountNumber);
            _repository.Add(loan);
        }

        private Loan CreateLoan(LoanRequest request, string accountNumber)
        {
            return new Loan
            {
                LoanId = request.LoanId,
                AccountNumber = accountNumber,
                PrincipalAmount = request.PrincipalAmount,
                InterestRate = request.InterestRate,
                DurationMonths = request.DurationMonths
            };
        }

        public Loan GetLoan(string loanId)
        {
            return _repository.GetById(loanId);
        }

        public void ApproveLoan(string loanId)
        {
            var loan = _repository.GetById(loanId);
            if (loan != null)
            {
                loan.Status = "Approved";
                _repository.Save();
            }
        }

        public System.Collections.Generic.List<Loan> GetLoansForAccount(string accountNumber)
        {
             return _repository.GetAll().Where(l => l.AccountNumber == accountNumber).ToList();
        }
    }
}
