using System;
using System.Collections.Generic;

namespace Online_Banking_System.Models
{
    public class Account
    {
        public string AccountHolderName { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public bool IsCheckBookAllocated { get; private set; } = false;
        public List<TransactionDetails> Transactions { get; set; } = new List<TransactionDetails>();

        public void AllocateCheckBook()
        {
            if (IsCheckBookAllocated)
            {
                Console.WriteLine("Checkbook is already allocated.");
            }
            else
            {
                IsCheckBookAllocated = true;
                Console.WriteLine("Checkbook allocated successfully.");
            }
        }

        public void AddTransaction(TransactionDetails transaction)
        {
            Transactions.Add(transaction);
        }
    }
}
