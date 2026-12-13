using CentralAPI.BusinessLayer.Interface;
using CentralAPI.Models.ReportModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CentralAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupController : ControllerBase
    {
        private readonly ISupBill _ServiceManager;
        public SupController(ISupBill SubBIll)
        {
            _ServiceManager = SubBIll;
        }


        [HttpGet("GetSubBill")]
        public ActionResult<List<RptSubBill>> GetSubBill([FromQuery] string projectName, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate)
        {
            if (fromDate > toDate) return BadRequest("From date cannot be after To date");
            return Ok(_ServiceManager.GetSubBill(projectName, fromDate, toDate));
        }

        [HttpGet("GetInvoiceByInvoiceNo")]
        public ActionResult<List<RptInvoiceDetails>> GetInvoiceByInvoiceNo([FromQuery] string invoiceNo)
        {
            if (string.IsNullOrWhiteSpace(invoiceNo)) return BadRequest("InvoiceNo is required");
            return Ok(_ServiceManager.GetInvoiceByInvoiceNo(invoiceNo));
        }
    }
}
