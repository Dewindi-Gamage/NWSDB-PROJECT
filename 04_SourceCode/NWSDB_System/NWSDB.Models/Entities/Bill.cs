using System.ComponentModel.DataAnnotations;

namespace NWSDB.Models.Entities
{
    public class Bill
    {
        [Key]
        public int BillId { get; set; }

        public int CustomerId { get; set; }

        public string BillingPeriod { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime DueDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public Customer? Customer { get; set; }
    }
}