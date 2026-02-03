using Online_Banking_System.Models;
using Online_Banking_System.Repositories.Interfaces;
using Online_Banking_System.Repositories;
using Online_Banking_System.Services.Interfaces;
using System;

namespace Online_Banking_System.Services
{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;

        public AccountService()
        {
            _repository = new AccountRepository();
        }

        public void CreateAccount(NewAccountRequestDTO request)
        {
            if (_repository.GetByNumber(request.AccountNumber) != null)
                throw new Exception(AppConstants.Messages.AccountExists);

            Account account = CreateAccountFromRequest(request);
            _repository.Add(account);
        }

        private Account CreateAccountFromRequest(NewAccountRequestDTO request)
        {
            return new Account
            {
                AccountHolderName = request.Name,
                AccountNumber = request.AccountNumber,
                Balance = request.InitialBalance
            };
        }

        public Account GetAccount(string accountNumber)
        {
            return _repository.GetByNumber(accountNumber);
        }

        public void Transfer(TransferRequest request)
        {
            var sender = GetAccount(request.SenderAccountNumber);
            var receiver = GetAccount(request.ReceiverAccountNumber);

            ValidateTransfer(sender, receiver, request.Amount);
            ExecuteTransfer(sender, receiver, request.Amount);
            _repository.Save();
        }

        private void ValidateTransfer(Account sender, Account receiver, decimal amount)
        {
            if (sender == null) throw new Exception(AppConstants.Messages.SenderNotFound);
            if (receiver == null) throw new Exception(AppConstants.Messages.ReceiverNotFound);
            if (sender.Balance < amount) throw new Exception(AppConstants.Messages.InsufficientBalance);
        }

        private void ExecuteTransfer(Account sender, Account receiver, decimal amount)
        {
            sender.Balance -= amount;
            receiver.Balance += amount;
            RecordTransaction(sender, receiver, amount);
        }

        private void RecordTransaction(Account sender, Account receiver, decimal amount)
        {
            var senderTransaction = new TransactionDetails
            {
                SenderAccountNumber = sender.AccountNumber,
                DebitedAmount = amount,
                CreditedAmount = 0,
                BalanceAfterTransaction = sender.Balance
            };
            sender.AddTransaction(senderTransaction);

            var receiverTransaction = new TransactionDetails
            {
                SenderAccountNumber = sender.AccountNumber,
                DebitedAmount = 0,
                CreditedAmount = amount,
                BalanceAfterTransaction = receiver.Balance
            };
            receiver.AddTransaction(receiverTransaction);
        }
    }
}
