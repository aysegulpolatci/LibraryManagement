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

  /// <summary>Validates books.xml against library.xsd.</summary>
  [HttpGet("books")]
  [ProducesResponseType(typeof(XmlValidationResult), StatusCodes.Status200OK)]
  public ActionResult<XmlValidationResult> ValidateBooks()
  {
    var xmlPath = Path.Combine(_env.ContentRootPath, "Data", "books.xml");
    var schemaPath = Path.Combine(_env.ContentRootPath, "Schemas", "library.xsd");
    var result = _validationService.ValidateXml(xmlPath, schemaPath);
    return Ok(result);
  }

  /// <summary>Validates invalid-books.xml to demonstrate XSD validation failures.</summary>
  [HttpGet("invalid-books")]
  [ProducesResponseType(typeof(XmlValidationResult), StatusCodes.Status200OK)]
  public ActionResult<XmlValidationResult> ValidateInvalidBooks()
  {
    var xmlPath = Path.Combine(_env.ContentRootPath, "Data", "invalid-books.xml");
    var schemaPath = Path.Combine(_env.ContentRootPath, "Schemas", "library.xsd");
    var result = _validationService.ValidateXml(xmlPath, schemaPath);
    return Ok(result);
  }
}
