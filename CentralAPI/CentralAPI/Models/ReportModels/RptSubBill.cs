namespace CentralAPI.Models.ReportModels
{
    public class RptSubBill
    {
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceDt { get; set; }
        public decimal? Amount { get; set; }
        public string? Status { get; set; }
        public decimal? PaidAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string? PaymentType { get; set; }
        public DateTime? PaymentDt { get; set; }

        public string? ClientName { get; set; }
        public string? PackageType { get; set; }
        public int? GracePeriod { get; set; }
        public DateTime? SCExpireDt { get; set; }
    }
}
