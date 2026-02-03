namespace Online_Banking_System.Models
{
    public class TransactionDetails
    {
        public string SenderAccountNumber { get; set; }
        public decimal DebitedAmount { get; set; }
        public decimal CreditedAmount { get; set; }
        public decimal BalanceAfterTransaction { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.Now;

    }
}
