using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using LibraryManagementXmlApi.Models;

namespace LibraryManagementXmlApi.Services;

public class BookXmlService
{
  private readonly string _filePath;
  private readonly string _schemaPath;
  private readonly XmlValidationService _validationService;
  private readonly ILogger<BookXmlService> _logger;

  public BookXmlService(
    IWebHostEnvironment env,
    XmlValidationService validationService,
    ILogger<BookXmlService> logger)
  {
    _filePath = Path.Combine(env.ContentRootPath, "Data", "books.xml");
    _schemaPath = validationService.SchemaPath(env);
    _validationService = validationService;
    _logger = logger;
  }

  public string FilePath => _filePath;

  public List<Book> GetAll(string? category = null, string? sort = null)
  {
    var document = LoadDocument();
    var books = document.Root?
      .Elements("Book")
      .Select(ParseBook)
      .ToList() ?? [];

    if (!string.IsNullOrWhiteSpace(category))
    {
      books = books
        .Where(b => b.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
        .ToList();
    }

    books = sort?.ToLowerInvariant() switch
    {
      "year" => books.OrderBy(b => b.Year).ToList(),
      "title" => books.OrderBy(b => b.Title).ToList(),
      "author" => books.OrderBy(b => b.Author).ToList(),
      _ => books
    };

    return books;
  }

  public Book? GetById(int id)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Book")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    return element is null ? null : ParseBook(element);
  }

  public Book Add(Book book)
  {
    var document = LoadDocument();
    var root = document.Root ?? throw new InvalidOperationException("books.xml root element is missing.");

    var nextId = root.Elements("Book")
      .Select(e => (int?)e.Element("Id") ?? 0)
      .DefaultIfEmpty(0)
      .Max() + 1;

    book.Id = nextId;
    root.Add(ToXElement(book));
    SaveDocument(document);
    _logger.LogInformation("Added book {BookId}: {Title}", book.Id, book.Title);
    return book;
  }

  public Book? Update(int id, Book book)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Book")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    if (element is null)
    {
      return null;
    }

    book.Id = id;
    element.ReplaceWith(ToXElement(book));
    SaveDocument(document);
    _logger.LogInformation("Updated book {BookId}", id);
    return book;
  }

  public bool Delete(int id)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Book")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    if (element is null)
    {
      return false;
    }

    element.Remove();
    SaveDocument(document);
    _logger.LogInformation("Deleted book {BookId}", id);
    return true;
  }

  public List<XPathQueryResult> GetXPathExamples()
  {
    var document = LoadDocument();
    var navigator = document.CreateNavigator();
    if (navigator is null)
    {
      return [];
    }

    var queries = new (string Name, string Expression, string Description)[]
    {
      ("ProgrammingBooks", "//Book[Category='Programming']", "Books in the Programming category"),
      ("BooksAfter2015", "//Book[Year > 2015]", "Books published after 2015"),
      ("BooksByRobertMartin", "//Book[Author='Robert Martin']", "Books written by Robert Martin"),
      ("BookCount", "count(//Book)", "Total number of books"),
      ("AllBookTitles", "//Book/Title", "Titles of all books")
    };

    var results = new List<XPathQueryResult>();

    foreach (var (name, expression, description) in queries)
    {
      var result = new XPathQueryResult
      {
        Name = name,
        Expression = expression,
        Description = description
      };

      var evaluation = navigator.Evaluate(expression);
      if (evaluation is XPathNodeIterator iterator)
      {
        while (iterator.MoveNext())
        {
          result.Results.Add(iterator.Current?.Value ?? string.Empty);
        }
      }
      else
      {
        result.Results.Add(evaluation?.ToString() ?? string.Empty);
      }

      results.Add(result);
    }

    return results;
  }

  private XDocument LoadDocument()
  {
    try
    {
      return XDocument.Load(_filePath);
    }
    catch (XmlException ex)
    {
      _logger.LogError(ex, "Malformed XML in {FilePath}", _filePath);
      throw new InvalidOperationException($"Malformed XML in books.xml: {ex.Message}", ex);
    }
  }

  private void SaveDocument(XDocument document)
  {
    _validationService.EnsureValidOrThrow(document.ToString(), _schemaPath);
    document.Save(_filePath);
  }

  private static Book ParseBook(XElement element) => new()
  {
    Id = (int?)element.Element("Id") ?? 0,
    Title = (string?)element.Element("Title") ?? string.Empty,
    Author = (string?)element.Element("Author") ?? string.Empty,
    Year = (int?)element.Element("Year") ?? 0,
    Category = (string?)element.Element("Category") ?? string.Empty
  };

  private static XElement ToXElement(Book book) => new("Book",
    new XElement("Id", book.Id),
    new XElement("Title", book.Title),
    new XElement("Author", book.Author),
    new XElement("Year", book.Year),
    new XElement("Category", book.Category));
}
