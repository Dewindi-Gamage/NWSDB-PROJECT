namespace NWSDB.Models.DTOs
{
    public class CreatePaymentRequest
    {
        public int CustomerId { get; set; }

        public int BillId { get; set; }

        public decimal Amount { get; set; }
    }
}