using System;
using Online_Banking_System.Models;
using Online_Banking_System.Services;
using Online_Banking_System.Services.Interfaces;

namespace Online_Banking_System.UI
{
    public class AccountHolderUI
    {
        private readonly IAccountService _accountService;
        private readonly ILoanService _loanService = new LoanService();

        public AccountHolderUI(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public void Run()
        {
            Console.Write("Account Number: ");
            var acc = _accountService.GetAccount(Console.ReadLine());
            if (acc != null) ShowMenu(acc);
            else Console.WriteLine("Account not found.");
        }

        private void ShowMenu(Account account)
        {
            while (true)
            {
                DisplayMenu(account.AccountHolderName);
                if (!ProcessChoice(account, Console.ReadLine())) return;
            }
        }

        private void DisplayMenu(string name)
        {
            Console.WriteLine($"\n=== USER: {name} ===");
            Console.WriteLine("1. Details");
            Console.WriteLine("2. Balance");
            Console.WriteLine("3. History");
            Console.WriteLine("4. Checkbook");
            Console.WriteLine("5. Apply for Loan");
            Console.WriteLine("6. View Details of My Loans");
            Console.WriteLine("7. Exit");
            Console.Write("Option: ");
        }

        private bool ProcessChoice(Account acc, string choice)
        {
            switch (choice)
            {
                case "1": ShowDetails(acc); break;
                case "2": Console.WriteLine($"Balance: {acc.Balance:C}"); break;
                case "3": ShowHistory(acc); break;
                case "4": ShowCheckbook(acc); break;
                case "5": ApplyForLoan(acc); break;
                case "6": ViewMyLoans(acc); break;
                case "7": return false;
                default: Console.WriteLine("Invalid."); break;
            }
            return true;
        }

        private void ShowDetails(Account acc)
        {
            Console.WriteLine($"Name: {acc.AccountHolderName}");
            Console.WriteLine($"Acc#: {acc.AccountNumber}");
            Console.WriteLine($"Balance: {acc.Balance:C}");
        }

        private void ShowHistory(Account acc)
        {
            foreach (var t in acc.Transactions)
                Console.WriteLine(t);
        }

        private void ShowCheckbook(Account acc)
        {
             string status = acc.IsCheckBookAllocated ? "Allocated" : "Not Allocated";
             Console.WriteLine($"Checkbook: {status}");
        }

        private void ApplyForLoan(Account acc)
        {
            var request = GetLoanRequestDetails();
            try
            {
                _loanService.ApplyForLoan(request, acc.AccountNumber);
                Console.WriteLine("Loan Application Submitted.");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }

        private LoanRequest GetLoanRequestDetails()
        {
            Console.WriteLine("Applying for Loan...");
            Console.Write("Loan ID: ");
            string id = Console.ReadLine();
            Console.Write("Principal Amount: ");
            decimal principal = decimal.Parse(Console.ReadLine());
            Console.Write("Interest Rate (%): ");
            decimal rate = decimal.Parse(Console.ReadLine());
            Console.Write("Duration (months): ");
            int duration = int.Parse(Console.ReadLine());

            return new LoanRequest { LoanId = id, PrincipalAmount = principal, InterestRate = rate, DurationMonths = duration };
        }

        private void ViewMyLoans(Account acc)
        {
            var loans = _loanService.GetLoansForAccount(acc.AccountNumber);
            if (loans.Count == 0)
            {
                Console.WriteLine("No loans found.");
                return;
            }

            Console.WriteLine("\n--- My Loans ---");
            foreach (var loan in loans)
            {
                Console.WriteLine($"Loan ID: {loan.LoanId}");
                Console.WriteLine($"Principal: {loan.PrincipalAmount:C}");
                Console.WriteLine($"Repayment: {loan.CalculateTotalRepayment():C}");
                Console.WriteLine($"Status: {loan.Status}");
                Console.WriteLine("----------------");
            }
        }
    }
}
