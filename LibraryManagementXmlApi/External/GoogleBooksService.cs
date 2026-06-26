using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using LibraryManagementXmlApi.Models;
using LibraryManagementXmlApi.Services;
using Microsoft.Extensions.Options;

namespace LibraryManagementXmlApi.External;

public class GoogleBooksService
{
  private readonly HttpClient _httpClient;
  private readonly GoogleBooksOptions _options;
  private readonly string _booksPath;
  private readonly string _outputDirectory;
  private readonly string _schemaPath;
  private readonly XmlValidationService _validationService;
  private readonly ILogger<GoogleBooksService> _logger;

  public GoogleBooksService(
    HttpClient httpClient,
    IOptions<GoogleBooksOptions> options,
    IWebHostEnvironment env,
    XmlValidationService validationService,
    ILogger<GoogleBooksService> logger)
  {
    _httpClient = httpClient;
    _options = options.Value;
    _booksPath = Path.Combine(env.ContentRootPath, "Data", "books.xml");
    _outputDirectory = Path.Combine(env.ContentRootPath, "Data", "External");
    _schemaPath = validationService.SchemaPath(env);
    _validationService = validationService;
    _logger = logger;

    Directory.CreateDirectory(_outputDirectory);
  }

  public async Task<string> SearchAndSaveAsXmlAsync(string query, int maxResults = 20)
  {
    var json = await FetchVolumesJsonAsync(query, Math.Min(maxResults, 40), 0);
    var xml = ConvertGoogleBooksJsonToXml(json);
    var xmlString = xml.ToString();
    var validation = _validationService.ValidateXmlString(xmlString, Path.Combine(
      Path.GetDirectoryName(_schemaPath)!,
      "external-search.xsd"));

    if (!validation.IsValid)
    {
      _logger.LogWarning("Google Books search XML failed schema validation: {Messages}", string.Join("; ", validation.Messages));
    }

    var fileName = $"google-search-{SanitizeFileName(query)}-{DateTime.UtcNow:yyyyMMddHHmmss}.xml";
    var filePath = Path.Combine(_outputDirectory, fileName);
    xml.Save(filePath);

    _logger.LogInformation("Saved Google Books XML to {FilePath}", filePath);
    return xmlString;
  }

  public async Task<GoogleBooksImportResult> ImportBooksToXmlAsync(int count = 50, string? query = null)
  {
    if (string.IsNullOrWhiteSpace(_options.ApiKey))
    {
      throw new InvalidOperationException("Google Books API key is not configured.");
    }

    var queries = new List<string> { query ?? _options.DefaultQuery, "computer science", "software engineering" };
    var books = new List<Book>();
    var seenTitles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    foreach (var searchQuery in queries)
    {
      var startIndex = 0;

      while (books.Count < count)
      {
        var batchSize = Math.Min(40, count - books.Count);
        using var json = await FetchVolumesJsonAsync(searchQuery, batchSize, startIndex);
        var batch = ParseBooksFromJson(json, books.Count + 1)
          .Where(book => seenTitles.Add(book.Title))
          .ToList();

        if (batch.Count == 0)
        {
          break;
        }

        books.AddRange(batch);
        startIndex += batchSize;

        if (batch.Count < batchSize)
        {
          break;
        }
      }

      if (books.Count >= count)
      {
        break;
      }
    }

    books = books.Take(count).Select((book, index) =>
    {
      book.Id = index + 1;
      return book;
    }).ToList();

    var document = BuildBooksDocument(books);
    SaveBooksDocument(document, _booksPath);

    var snapshotPath = Path.Combine(_outputDirectory, $"google-books-import-{DateTime.UtcNow:yyyyMMddHHmmss}.xml");
    SaveBooksDocument(document, snapshotPath);

    var validation = _validationService.ValidateXml(_booksPath, _schemaPath);
    if (!validation.IsValid)
    {
      _logger.LogWarning("Imported books.xml failed schema validation: {Messages}", string.Join("; ", validation.Messages));
    }

    _logger.LogInformation("Imported {Count} books from Google Books into {Path}", books.Count, _booksPath);

    return new GoogleBooksImportResult
    {
      ImportedCount = books.Count,
      BooksPath = _booksPath,
      SnapshotPath = snapshotPath,
      Xml = document.ToString(),
      Validation = validation
    };
  }

  private async Task<JsonDocument> FetchVolumesJsonAsync(string query, int maxResults, int startIndex)
  {
    var url = $"volumes?q={Uri.EscapeDataString(query)}&maxResults={maxResults}&startIndex={startIndex}&key={_options.ApiKey}";
    _logger.LogInformation("Calling Google Books API: {Query}, maxResults={Max}, startIndex={Start}", query, maxResults, startIndex);

    var response = await _httpClient.GetAsync(url);
    response.EnsureSuccessStatusCode();

    await using var stream = await response.Content.ReadAsStreamAsync();
    return await JsonDocument.ParseAsync(stream);
  }

  private static List<Book> ParseBooksFromJson(JsonDocument document, int startId)
  {
    var books = new List<Book>();

    if (!document.RootElement.TryGetProperty("items", out var items))
    {
      return books;
    }

    var id = startId;
    foreach (var item in items.EnumerateArray())
    {
      if (!item.TryGetProperty("volumeInfo", out var info))
      {
        continue;
      }

      var title = info.TryGetProperty("title", out var titleEl) ? titleEl.GetString() : null;
      if (string.IsNullOrWhiteSpace(title))
      {
        continue;
      }

      var author = "Unknown";
      if (info.TryGetProperty("authors", out var authors) && authors.GetArrayLength() > 0)
      {
        author = authors[0].GetString() ?? author;
      }

      var year = 2000;
      if (info.TryGetProperty("publishedDate", out var dateEl))
      {
        var dateText = dateEl.GetString() ?? string.Empty;
        var yearText = new string(dateText.TakeWhile(char.IsDigit).Take(4).ToArray());
        if (int.TryParse(yearText, out var parsedYear) && parsedYear >= 1000 && parsedYear <= 2100)
        {
          year = parsedYear;
        }
      }

      var category = "General";
      if (info.TryGetProperty("categories", out var categories) && categories.GetArrayLength() > 0)
      {
        category = categories[0].GetString() ?? category;
        if (category.Contains('/'))
        {
          category = category.Split('/')[0].Trim();
        }
      }

      books.Add(new Book
      {
        Id = id++,
        Title = title!,
        Author = author,
        Year = year,
        Category = category
      });
    }

    return books;
  }

  private static XDocument BuildBooksDocument(IEnumerable<Book> books)
  {
    return new XDocument(
      new XDeclaration("1.0", "UTF-8", null),
      new XElement("Books",
        books.Select(b => new XElement("Book",
          new XElement("Id", b.Id),
          new XElement("Title", b.Title),
          new XElement("Author", b.Author),
          new XElement("Year", b.Year),
          new XElement("Category", b.Category)))));
  }

  private static void SaveBooksDocument(XDocument document, string path)
  {
    var settings = new XmlWriterSettings
    {
      Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true),
      Indent = true,
      OmitXmlDeclaration = false
    };

    using var writer = XmlWriter.Create(path, settings);
    document.Save(writer);
  }

  private static XElement ConvertGoogleBooksJsonToXml(JsonDocument document)
  {
    var root = new XElement("GoogleBooksSearch",
      new XElement("QueryInfo"));

    if (document.RootElement.TryGetProperty("totalItems", out var total))
    {
      root.Element("QueryInfo")!.Add(new XElement("TotalItems", total.GetInt32()));
    }

    if (document.RootElement.TryGetProperty("items", out var items))
    {
      var volumes = new XElement("Volumes");
      foreach (var item in items.EnumerateArray())
      {
        volumes.Add(ConvertJsonElementToXml(item, "Volume"));
      }

      root.Add(volumes);
    }

    return root;
  }

  private static XElement ConvertJsonElementToXml(JsonElement element, string name)
  {
    return element.ValueKind switch
    {
      JsonValueKind.Object => new XElement(name,
        element.EnumerateObject().Select(p => ConvertJsonElementToXml(p.Value, p.Name))),
      JsonValueKind.Array => new XElement(name,
        element.EnumerateArray().Select(item => ConvertJsonElementToXml(item, "Item"))),
      JsonValueKind.String => new XElement(name, element.GetString()),
      JsonValueKind.Number => new XElement(name, element.ToString()),
      JsonValueKind.True or JsonValueKind.False => new XElement(name, element.GetBoolean()),
      JsonValueKind.Null => new XElement(name),
      _ => new XElement(name, element.ToString())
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

public class GoogleBooksImportResult
{
  public int ImportedCount { get; set; }
  public string BooksPath { get; set; } = string.Empty;
  public string SnapshotPath { get; set; } = string.Empty;
  public string Xml { get; set; } = string.Empty;
  public XmlValidationResult Validation { get; set; } = new();
}
