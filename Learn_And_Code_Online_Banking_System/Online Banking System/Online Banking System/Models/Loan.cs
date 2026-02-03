using System;

namespace Online_Banking_System.Models
{
    public class Loan
    {
        public string LoanId { get; set; }
        public string AccountNumber { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestRate { get; set; } 
        public int DurationMonths { get; set; }
        public string Status { get; set; } = AppConstants.LoanStatus.Pending;
        
        public decimal CalculateTotalRepayment()
        {
            // Amount Formula: A = P(1 + rt)

            decimal r = InterestRate / 100;
            decimal t = (decimal)DurationMonths / 12;
            
            return PrincipalAmount * (1 + (r * t));
        }

        public decimal CalculateMonthlyInstallment()
        {
             decimal totalAmount = CalculateTotalRepayment();
             if (DurationMonths > 0)
                return totalAmount / DurationMonths;
             return totalAmount;
        }
    }
}
