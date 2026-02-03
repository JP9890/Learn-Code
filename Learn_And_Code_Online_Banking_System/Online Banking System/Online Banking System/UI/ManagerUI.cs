using System;
using Online_Banking_System.Models;
using Online_Banking_System.Services;
using Online_Banking_System.Services.Interfaces;

namespace Online_Banking_System.UI
{
    public class ManagerUI
    {
        private readonly IAccountService _accountService;
        private readonly ILoanService _loanService = new LoanService();

        public ManagerUI(IAccountService accountService)
        {
            _accountService = accountService;
        }

        private void ApproveLoan()
        {
            Console.Write("Enter Loan ID to Approve: ");
            string id = Console.ReadLine();
            try {
                _loanService.ApproveLoan(id);
                Console.WriteLine("Loan Approved.");
            } catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
        }

        public void Run()
        {
            while (true)
            {
                DisplayMenu();
                string choice = Console.ReadLine();
                if (choice == "7") return;
                ProcessChoice(choice);
            }
        }

        private void DisplayMenu()
        {
            Console.WriteLine("\n=== MANAGER MENU ===");
            Console.WriteLine("1. Create New Account");
            Console.WriteLine("2. Search Account");
            Console.WriteLine("3. Transfer Balance");
            Console.WriteLine("4. Allocate Checkbook");
            Console.WriteLine("5. Transaction History");
            Console.WriteLine("6. Approve Loan");
            Console.WriteLine("7. Back");
            Console.Write("Choose an option: ");
        }

        private void ProcessChoice(string choice)
        {
            switch (choice)
            {
                case "1": CreateAccount(); break;
                case "2": SearchAccount(); break;
                case "3": TransferBalance(); break;
                case "4": AllocateCheckBook(); break;
                case "5": ViewTransactionHistory(); break;
                case "6": ApproveLoan(); break;
                case "7": return;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }

        private void CreateAccount()
        {
            var request = GetCreationDetails();
            TryCreateAccount(request);
        }

        private NewAccountRequestDTO GetCreationDetails()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Account Number: ");
            string num = Console.ReadLine();
            decimal bal = GetDecimal("Initial Balance: ");
            
            return new NewAccountRequestDTO { Name = name, AccountNumber = num, InitialBalance = bal };
        }

        private decimal GetDecimal(string prompt)
        {
            Console.Write(prompt);
            return decimal.TryParse(Console.ReadLine(), out decimal val) ? val : 0;
        }

        private void TryCreateAccount(NewAccountRequestDTO request)
        {
            try
            {
                _accountService.CreateAccount(request);
                Console.WriteLine("Account created!");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }

        private void SearchAccount()
        {
            string num = GetInput("Account Number: ");
            var acc = _accountService.GetAccount(num);
            DisplayAccount(acc);
        }
        
        private string GetInput(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine();
        }

        private void DisplayAccount(Account acc)
        {
            if (acc == null) { Console.WriteLine("Not found."); return; }
            Console.WriteLine($"Name: {acc.AccountHolderName}");
            Console.WriteLine($"Balance: {acc.Balance:C}");
        }

        private void TransferBalance()
        {
            var request = GetTransferDetails();
            TryTransfer(request);
        }

        private TransferRequest GetTransferDetails()
        {
            string sender = GetInput("Sender Acc#: ");
            string receiver = GetInput("Receiver Acc#: ");
            decimal amount = GetDecimal("Amount: ");
            
            return new TransferRequest { SenderAccountNumber = sender, ReceiverAccountNumber = receiver, Amount = amount };
        }

        private void TryTransfer(TransferRequest request)
        {
            try
            {
                _accountService.Transfer(request);
                Console.WriteLine("Success.");
            }
            catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
        }

        private void AllocateCheckBook()
        {
            string num = GetInput("Account Number: ");
            var acc = _accountService.GetAccount(num);
            if(acc != null) acc.AllocateCheckBook();
            else Console.WriteLine("Not found.");
        }

        private void ViewTransactionHistory()
        {
            string num = GetInput("Account Number: ");
            var acc = _accountService.GetAccount(num);
            if (acc != null) ShowHistory(acc);
            else Console.WriteLine("Not found.");
        }

        private void ShowHistory(Account acc)
        {
            Console.WriteLine("Transaction History:");
            foreach (var t in acc.Transactions) Console.WriteLine(t);
        }
    }
}
