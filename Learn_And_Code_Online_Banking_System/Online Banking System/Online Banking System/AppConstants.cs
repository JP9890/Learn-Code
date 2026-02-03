using System;

namespace Online_Banking_System
{
    public static class AppConstants
    {
        public static class Files
        {
            public const string AccountsFile = "Data/accounts.json";
            public const string LoansFile = "Data/loans.json";
        }

        public static class LoanStatus
        {
            public const string Pending = "Pending";
            public const string Approved = "Approved";
        }

        public static class Messages
        {
            public const string AccountExists = "Account with this number already exists.";
            public const string AccountNotFound = "Account not found.";
            public const string SenderNotFound = "Sender account not found.";
            public const string ReceiverNotFound = "Receiver account not found.";
            public const string InsufficientBalance = "Insufficient balance.";
            public const string LoanApproved = "Loan Approved.";
            public const string LoanApplicationSubmitted = "Loan Application Submitted.";
            public const string InvalidInput = "Invalid input.";
            public const string Success = "Success.";
        }
    }
}
