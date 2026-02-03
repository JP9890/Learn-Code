namespace Online_Banking_System.Models
{
    public class NewAccountRequestDTO
    {
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        public decimal InitialBalance { get; set; }
    }

    public class TransferRequest
    {
        public string SenderAccountNumber { get; set; }
        public string ReceiverAccountNumber { get; set; }
        public decimal Amount { get; set; }
    }

    public class LoanRequest
    {
        public string LoanId { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestRate { get; set; }
        public int DurationMonths { get; set; }
    }
}
