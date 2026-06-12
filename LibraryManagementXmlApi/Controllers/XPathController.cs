using LibraryManagementXmlApi.Models;
using LibraryManagementXmlApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

[ApiController]
[Route("api/xpath")]
[Produces("application/json", "application/xml")]
public class XPathController : ControllerBase
{
  private readonly BookXmlService _bookService;
  private readonly BorrowXmlService _borrowService;

  public XPathController(BookXmlService bookService, BorrowXmlService borrowService)
  {
    _bookService = bookService;
    _borrowService = borrowService;
  }

  /// <summary>Demonstrates meaningful XPath queries against library XML datasets.</summary>
  [HttpGet("examples")]
  [ProducesResponseType(typeof(List<XPathQueryResult>), StatusCodes.Status200OK)]
  public ActionResult<List<XPathQueryResult>> GetExamples()
  {
    var results = _bookService.GetXPathExamples();

    results.Add(new XPathQueryResult
    {
      Name = "BorrowedBooks",
      Expression = "//Borrow",
      Description = "All borrow records from borrows.xml",
      Results = _borrowService.GetBorrowedBooksXPath()
    });

    return Ok(results);
  }
}
