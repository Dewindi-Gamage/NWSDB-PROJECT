namespace NWSDB.Models.DTOs
{
    public class CreateUsageRequest
    {
        public int CustomerId { get; set; }

        public string Period { get; set; } = string.Empty;

        public decimal UsageValue { get; set; }
    }
}