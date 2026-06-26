using LibraryManagementXmlApi.External;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

[ApiController]
[Route("api/external")]
public class ExternalController : ControllerBase
{
  private readonly OpenLibraryService _openLibraryService;
  private readonly GoogleBooksService _googleBooksService;

  public ExternalController(OpenLibraryService openLibraryService, GoogleBooksService googleBooksService)
  {
    _openLibraryService = openLibraryService;
    _googleBooksService = googleBooksService;
  }

  /// <summary>Searches Open Library, converts JSON to XML, saves result, and returns XML.</summary>
  [HttpGet("book-search")]
  [Produces("application/xml")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<ContentResult> SearchOpenLibrary([FromQuery] string query)
  {
    if (string.IsNullOrWhiteSpace(query))
    {
      Response.StatusCode = StatusCodes.Status400BadRequest;
      return Content("<Error><Message>Query parameter is required.</Message></Error>", "application/xml");
    }

    var result = await _openLibraryService.SearchAndSaveAsXmlAsync(query);
    Response.Headers.Append("X-Schema-Valid", result.Validation.IsValid.ToString());
    return Content(result.Xml, "application/xml");
  }

  /// <summary>Searches Google Books API, converts JSON to XML, saves result, and returns XML.</summary>
  [HttpGet("google-books/search")]
  [Produces("application/xml")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  [ProducesResponseType(StatusCodes.Status400BadRequest)]
  public async Task<ContentResult> SearchGoogleBooks([FromQuery] string query, [FromQuery] int maxResults = 20)
  {
    if (string.IsNullOrWhiteSpace(query))
    {
      Response.StatusCode = StatusCodes.Status400BadRequest;
      return Content("<Error><Message>Query parameter is required.</Message></Error>", "application/xml");
    }

    var xml = await _googleBooksService.SearchAndSaveAsXmlAsync(query, maxResults);
    return Content(xml, "application/xml");
  }

  /// <summary>Fetches books from Google Books API and writes them to books.xml as XML.</summary>
  [HttpPost("google-books/import")]
  [Produces("application/xml", "application/json")]
  [ProducesResponseType(StatusCodes.Status200OK)]
  public async Task<ContentResult> ImportGoogleBooks([FromQuery] string? query = null, [FromQuery] int count = 50)
  {
    var result = await _googleBooksService.ImportBooksToXmlAsync(count, query);
    Response.Headers.Append("X-Imported-Count", result.ImportedCount.ToString());
    Response.Headers.Append("X-Schema-Valid", result.Validation.IsValid.ToString());

    if (Request.Headers.Accept.Any(h => h?.Contains("application/xml") == true))
    {
      return Content(result.Xml, "application/xml");
    }

    return Content(result.Xml, "application/xml");
  }
}
