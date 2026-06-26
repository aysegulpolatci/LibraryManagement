using System.Xml;
using System.Xml.Schema;
using LibraryManagementXmlApi.Models;

namespace LibraryManagementXmlApi.Services;

public class XmlValidationService
{
  private readonly ILogger<XmlValidationService> _logger;

  public XmlValidationService(ILogger<XmlValidationService> logger)
  {
    _logger = logger;
  }

  public string SchemaPath(IWebHostEnvironment env) =>
    Path.Combine(env.ContentRootPath, "Schemas", "schema.xsd");

  public string ExternalSearchSchemaPath(IWebHostEnvironment env) =>
    Path.Combine(env.ContentRootPath, "Schemas", "external-search.xsd");

  public XmlValidationResult ValidateXml(string xmlPath, string schemaPath)
  {
    var messages = new List<string>();

    if (!File.Exists(xmlPath))
    {
      messages.Add($"XML file not found: {xmlPath}");
      return new XmlValidationResult { IsValid = false, Messages = messages };
    }

    if (!File.Exists(schemaPath))
    {
      messages.Add($"Schema file not found: {schemaPath}");
      return new XmlValidationResult { IsValid = false, Messages = messages };
    }

    var schemaSet = new XmlSchemaSet();
    schemaSet.Add(null, schemaPath);

    var settings = new XmlReaderSettings
    {
      ValidationType = ValidationType.Schema,
      Schemas = schemaSet
    };

    settings.ValidationEventHandler += (_, e) =>
    {
      var severity = e.Severity == XmlSeverityType.Error ? "Error" : "Warning";
      messages.Add($"[{severity}] Line {e.Exception?.LineNumber}, Position {e.Exception?.LinePosition}: {e.Message}");
      _logger.LogWarning("XSD validation {Severity}: {Message}", severity, e.Message);
    };

    try
    {
      using var reader = XmlReader.Create(xmlPath, settings);
      while (reader.Read())
      {
        // Validate by reading entire document.
      }
    }
    catch (XmlException ex)
    {
      messages.Add($"Malformed XML: {ex.Message}");
      _logger.LogError(ex, "Malformed XML during validation");
    }
    catch (Exception ex)
    {
      messages.Add($"Validation failed: {ex.Message}");
      _logger.LogError(ex, "Unexpected validation error");
    }

    return new XmlValidationResult
    {
      IsValid = messages.Count == 0,
      Messages = messages
    };
  }

  public XmlValidationResult ValidateXmlString(string xmlContent, string schemaPath, string? rootElementName = null)
  {
    var messages = new List<string>();

    if (!File.Exists(schemaPath))
    {
      messages.Add($"Schema file not found: {schemaPath}");
      return new XmlValidationResult { IsValid = false, Messages = messages };
    }

    var schemaSet = new XmlSchemaSet();
    schemaSet.Add(null, schemaPath);

    var settings = new XmlReaderSettings
    {
      ValidationType = ValidationType.Schema,
      Schemas = schemaSet
    };

    settings.ValidationEventHandler += (_, e) =>
    {
      var severity = e.Severity == XmlSeverityType.Error ? "Error" : "Warning";
      messages.Add($"[{severity}] Line {e.Exception?.LineNumber}, Position {e.Exception?.LinePosition}: {e.Message}");
      _logger.LogWarning("XSD validation {Severity}: {Message}", severity, e.Message);
    };

    try
    {
      using var reader = XmlReader.Create(new StringReader(xmlContent), settings);
      while (reader.Read())
      {
        // Validate by reading entire document.
      }
    }
    catch (XmlException ex)
    {
      messages.Add($"Malformed XML: {ex.Message}");
      _logger.LogError(ex, "Malformed XML during string validation");
    }
    catch (Exception ex)
    {
      messages.Add($"Validation failed: {ex.Message}");
      _logger.LogError(ex, "Unexpected string validation error");
    }

    return new XmlValidationResult
    {
      IsValid = messages.Count == 0,
      Messages = messages
    };
  }

  public void EnsureValidOrThrow(string xmlContent, string schemaPath)
  {
    var result = ValidateXmlString(xmlContent, schemaPath);
    if (!result.IsValid)
    {
      throw new XmlSchemaValidationException(
        "XML does not conform to the schema.",
        new InvalidOperationException(string.Join(" ", result.Messages)));
    }
  }
}
