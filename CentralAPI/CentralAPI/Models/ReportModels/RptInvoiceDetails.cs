namespace CentralAPI.Models.ReportModels
{
    public class RptInvoiceDetails
    {
        public int? ClientId { get; set; }
        public string? InvoiceNo { get; set; }
        public DateTime? InvoiceDt { get; set; }
        public decimal? Amount { get; set; }
        public decimal? PaidAmount { get; set; }
        public DateTime? ExpireDt { get; set; }
        public string? Remarks { get; set; }
        public string? Status { get; set; }
        public decimal? DetailsAmount { get; set; }
        public DateTime? RegFromDt { get; set; }
        public DateTime? RegToDt { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? MobileNo { get; set; }
        public string? ProductName { get; set; }
    }
}
