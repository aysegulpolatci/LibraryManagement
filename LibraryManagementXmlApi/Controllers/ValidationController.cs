using LibraryManagementXmlApi.Models;
using LibraryManagementXmlApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

[ApiController]
[Route("api/validation")]
[Produces("application/json")]
public class ValidationController : ControllerBase
{
  private readonly XmlValidationService _validationService;
  private readonly IWebHostEnvironment _env;

  public ValidationController(XmlValidationService validationService, IWebHostEnvironment env)
  {
    _validationService = validationService;
    _env = env;
  }

  /// <summary>Validates books.xml against schema.xsd.</summary>
  [HttpGet("books")]
  [ProducesResponseType(typeof(XmlValidationResult), StatusCodes.Status200OK)]
  public ActionResult<XmlValidationResult> ValidateBooks()
  {
    var xmlPath = Path.Combine(_env.ContentRootPath, "Data", "books.xml");
    var schemaPath = Path.Combine(_env.ContentRootPath, "Schemas", "schema.xsd");
    var result = _validationService.ValidateXml(xmlPath, schemaPath);
    return Ok(result);
  }

  /// <summary>Validates invalid-books.xml to demonstrate XSD validation failures.</summary>
  [HttpGet("invalid-books")]
  [ProducesResponseType(typeof(XmlValidationResult), StatusCodes.Status200OK)]
  public ActionResult<XmlValidationResult> ValidateInvalidBooks()
  {
    var xmlPath = Path.Combine(_env.ContentRootPath, "Data", "invalid-books.xml");
    var schemaPath = Path.Combine(_env.ContentRootPath, "Schemas", "schema.xsd");
    var result = _validationService.ValidateXml(xmlPath, schemaPath);
    return Ok(result);
  }

  /// <summary>Validates the latest Open Library external search XML snapshot against external-search.xsd.</summary>
  [HttpGet("external/openlibrary")]
  [ProducesResponseType(typeof(XmlValidationResult), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public ActionResult<XmlValidationResult> ValidateLatestOpenLibrarySnapshot()
  {
    var externalDir = Path.Combine(_env.ContentRootPath, "Data", "External");
    var latest = Directory.Exists(externalDir)
      ? Directory.GetFiles(externalDir, "search-*.xml")
        .OrderByDescending(f => System.IO.File.GetLastWriteTimeUtc(f))
        .FirstOrDefault()
      : null;

    if (latest is null)
    {
      return NotFound(new ErrorResponse
      {
        Message = "No Open Library XML snapshot found. Call GET /api/external/book-search?query=... first."
      });
    }

    var schemaPath = Path.Combine(_env.ContentRootPath, "Schemas", "external-search.xsd");
    var result = _validationService.ValidateXml(latest, schemaPath);
    result.Messages.Insert(0, $"Validated file: {Path.GetFileName(latest)}");
    return Ok(result);
  }
}
