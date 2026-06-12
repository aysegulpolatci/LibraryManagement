using LibraryManagementXmlApi.Reports;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
  private readonly XsltReportService _reportService;

  public ReportsController(XsltReportService reportService)
  {
    _reportService = reportService;
  }

  /// <summary>Transforms books.xml into an HTML report using XSLT.</summary>
  [HttpGet("books")]
  [Produces("text/html")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  public ContentResult GetBooksReport()
  {
    var html = _reportService.GenerateBooksReport();
    return Content(html, "text/html");
  }
}
