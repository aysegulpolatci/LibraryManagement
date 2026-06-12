using System.Text.Json;
using System.Xml.Linq;

namespace LibraryManagementXmlApi.External;

public class OpenLibraryService
{
  private readonly HttpClient _httpClient;
  private readonly string _outputDirectory;
  private readonly ILogger<OpenLibraryService> _logger;

  public OpenLibraryService(HttpClient httpClient, IWebHostEnvironment env, ILogger<OpenLibraryService> logger)
  {
    _httpClient = httpClient;
    _outputDirectory = Path.Combine(env.ContentRootPath, "Data", "External");
    _logger = logger;

    Directory.CreateDirectory(_outputDirectory);
  }

  public async Task<string> SearchAndSaveAsXmlAsync(string query)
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

    _logger.LogInformation("Saved Open Library XML result to {FilePath}", filePath);
    return xml.ToString();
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
