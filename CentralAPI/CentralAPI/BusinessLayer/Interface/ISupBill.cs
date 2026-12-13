using CentralAPI.Models.ReportModels;

namespace CentralAPI.BusinessLayer.Interface
{
    public interface ISupBill
    {
        //List<RptSubBill> GetSubBill(string projectName, DateTime invoiceDt);
        List<RptSubBill> GetSubBill(string projectName, DateTime fromDate, DateTime toDate);

        List<RptInvoiceDetails> GetInvoiceByInvoiceNo(string invoiceNo);
    }
}
