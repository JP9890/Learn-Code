using System;
using Online_Banking_System.Services;
using Online_Banking_System.Services.Interfaces;

namespace Online_Banking_System.UI
{
    public class MainUI
    {
        private readonly ManagerUI _managerUI;
        private readonly AccountHolderUI _accountHolderUI;

        public MainUI()
        {
            IAccountService accountService = new AccountService();

            _managerUI = new ManagerUI(accountService);
            _accountHolderUI = new AccountHolderUI(accountService);
        }

        public void Run()
        {
            while (true)
            {
                DisplayMenu();
                if (!ProcessChoice(Console.ReadLine())) break;
            }
        }

        private void DisplayMenu()
        {
            Console.WriteLine("\nONLINE BANKING SYSTEM");
            Console.WriteLine("1. Account Holder");
            Console.WriteLine("2. Manager");
            Console.WriteLine("3. Exit");
            Console.Write("Select option: ");
        }

        private bool ProcessChoice(string choice)
        {
            switch (choice)
            {
                case "1": _accountHolderUI.Run(); break;
                case "2": _managerUI.Run(); break;
                case "3": return false;
                default: Console.WriteLine("Invalid option."); break;
            }
            return true;
        }
    }
}
