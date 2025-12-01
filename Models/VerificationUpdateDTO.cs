namespace LoanManagement.DTOs
{
    public class VerificationUpdateDTO
    {
        public string CreditScoreResult { get; set; }
        public string EmploymentVerification { get; set; }
        public string CriminalRecordCheck { get; set; }
        public string FinancialHistory { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
    }
}