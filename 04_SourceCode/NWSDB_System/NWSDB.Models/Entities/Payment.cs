using System.ComponentModel.DataAnnotations;

namespace NWSDB.Models.Entities
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        public int CustomerId { get; set; }

        public int BillId { get; set; }

        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }

        public string ReferenceNumber { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public Customer? Customer { get; set; }

        public Bill? Bill { get; set; }
    }
}