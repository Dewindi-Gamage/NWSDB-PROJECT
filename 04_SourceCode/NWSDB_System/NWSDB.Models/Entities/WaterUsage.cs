using System.ComponentModel.DataAnnotations;

namespace NWSDB.Models.Entities
{
    public class WaterUsage
    {
        [Key]
        public int UsageId { get; set; }

        public int CustomerId { get; set; }

        public string Period { get; set; } = string.Empty;

        public decimal UsageValue { get; set; }

        public Customer? Customer { get; set; }
    }
}