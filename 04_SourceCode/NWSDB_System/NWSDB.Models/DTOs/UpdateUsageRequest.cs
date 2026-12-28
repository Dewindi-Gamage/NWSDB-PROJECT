namespace NWSDB.Models.DTOs
{
    public class UpdateUsageRequest
    {
        public int CustomerId { get; set; }

        public string Period { get; set; } = string.Empty;

        public decimal UsageValue { get; set; }
    }
}