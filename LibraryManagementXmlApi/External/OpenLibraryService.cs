using System.Text.Json;
using System.Xml.Linq;
using LibraryManagementXmlApi.Services;

namespace LibraryManagementXmlApi.External;

public class OpenLibraryService
{
  private readonly HttpClient _httpClient;
  private readonly string _outputDirectory;
  private readonly XmlValidationService _validationService;
  private readonly string _externalSchemaPath;
  private readonly ILogger<OpenLibraryService> _logger;

  public OpenLibraryService(
    HttpClient httpClient,
    IWebHostEnvironment env,
    XmlValidationService validationService,
    ILogger<OpenLibraryService> logger)
  {
    _httpClient = httpClient;
    _outputDirectory = Path.Combine(env.ContentRootPath, "Data", "External");
    _validationService = validationService;
    _externalSchemaPath = _validationService.ExternalSearchSchemaPath(env);
    _logger = logger;

    Directory.CreateDirectory(_outputDirectory);
  }

  public async Task<ExternalSearchResult> SearchAndSaveAsXmlAsync(string query)
  {
    var encodedQuery = Uri.EscapeDataString(query);
    var url = $"https://openlibrary.org/search.json?q={encodedQuery}";

    _logger.LogInformation("Calling Open Library API: {Url}", url);

    var response = await _httpClient.GetAsync(url);
    response.EnsureSuccessStatusCode();

    await using var stream = await response.Content.ReadAsStreamAsync();
    using var document = await JsonDocument.ParseAsync(stream);

    var xml = ConvertJsonToXml(document.RootElement, "OpenLibrarySearch");
    var fileName = $"search-{SanitizeFileName(query)}-{DateTime.UtcNow:yyyyMMddHHmmss}.xml";
    var filePath = Path.Combine(_outputDirectory, fileName);
    xml.Save(filePath);

    var validation = _validationService.ValidateXmlString(xml.ToString(), _externalSchemaPath);
    if (!validation.IsValid)
    {
      _logger.LogWarning("Open Library XML failed schema validation: {Messages}", string.Join("; ", validation.Messages));
    }
    else
    {
      _logger.LogInformation("Open Library XML passed external-search.xsd validation");
    }

    _logger.LogInformation("Saved Open Library XML result to {FilePath}", filePath);
    return new ExternalSearchResult
    {
      Xml = xml.ToString(),
      SavedPath = filePath,
      Validation = validation
    };
  }

  private static XElement ConvertJsonToXml(JsonElement element, string rootName)
  {
    return element.ValueKind switch
    {
      JsonValueKind.Object => new XElement(rootName,
        element.EnumerateObject().Select(p => ConvertJsonToXml(p.Value, p.Name))),
      JsonValueKind.Array => new XElement(rootName,
        element.EnumerateArray().Select((item, index) => ConvertJsonToXml(item, "Item"))),
      JsonValueKind.String => new XElement(rootName, element.GetString()),
      JsonValueKind.Number => new XElement(rootName, element.ToString()),
      JsonValueKind.True or JsonValueKind.False => new XElement(rootName, element.GetBoolean()),
      JsonValueKind.Null => new XElement(rootName),
      _ => new XElement(rootName, element.ToString())
    };
  }

  private static string SanitizeFileName(string value)
  {
    foreach (var invalid in Path.GetInvalidFileNameChars())
    {
      value = value.Replace(invalid, '_');
    }

    return value.Length > 40 ? value[..40] : value;
  }
}

public class ExternalSearchResult
{
  public string Xml { get; set; } = string.Empty;
  public string SavedPath { get; set; } = string.Empty;
  public LibraryManagementXmlApi.Models.XmlValidationResult Validation { get; set; } = new();
}
