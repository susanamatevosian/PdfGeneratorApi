using Microsoft.AspNetCore.Mvc;
using EvoPdf;

namespace PdfGeneratorApi.Controllers
{
    [ApiController]
    [Route("PdfGeneratorApi/[controller]")]
    public class PdfController : ControllerBase
    {
        [HttpPost("from-html")]
        public IActionResult CreatePdf([FromBody] PdfRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Html))
                return BadRequest("Error");

            try
            {
                var htmlToPdfConverter = new HtmlToPdfConverter();

                //htmlToPdfConverter.LicenseKey = "GpSHlYaGlYKVgZuFlYaEm4SHm4yMjIw=";

                htmlToPdfConverter.PdfDocumentOptions.PdfPageSize = PdfPageSize.A4;
                htmlToPdfConverter.PdfDocumentOptions.PdfPageOrientation = PdfPageOrientation.Portrait;
                htmlToPdfConverter.PdfDocumentOptions.ShowHeader = false;
                htmlToPdfConverter.PdfDocumentOptions.ShowFooter = false;
                htmlToPdfConverter.PdfDocumentOptions.LeftMargin = 20;
                htmlToPdfConverter.PdfDocumentOptions.TopMargin = 10;


                byte[] pdfBytes = htmlToPdfConverter.ConvertHtml(request.Html, "");

                string defaultFileName = "document.pdf";

                return File(pdfBytes, "application/pdf", defaultFileName);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
    }

    public class PdfRequest
    {
        public string Html { get; set; }
    }
}
