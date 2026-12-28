namespace NWSDB.Models.DTOs
{
    public class CreateBillRequest
    {
        public int CustomerId { get; set; }

        public string BillingPeriod { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime DueDate { get; set; }

        public string Status { get; set; } = "Unpaid";
    }
}