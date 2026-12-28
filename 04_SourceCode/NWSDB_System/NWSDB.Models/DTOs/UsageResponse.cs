namespace NWSDB.Models.DTOs
{
    public class UsageResponse
    {
        public int UsageId { get; set; }

        public int CustomerId { get; set; }

        public string Period { get; set; } = string.Empty;

        public decimal UsageValue { get; set; }
    }
}