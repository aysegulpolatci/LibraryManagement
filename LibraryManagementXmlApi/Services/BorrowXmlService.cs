using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using LibraryManagementXmlApi.Models;

namespace LibraryManagementXmlApi.Services;

public class BorrowXmlService
{
  private readonly string _filePath;
  private readonly ILogger<BorrowXmlService> _logger;

  public BorrowXmlService(IWebHostEnvironment env, ILogger<BorrowXmlService> logger)
  {
    _filePath = Path.Combine(env.ContentRootPath, "Data", "borrows.xml");
    _logger = logger;
  }

  public List<Borrow> GetAll()
  {
    var document = LoadDocument();
    return document.Root?
      .Elements("Borrow")
      .Select(ParseBorrow)
      .ToList() ?? [];
  }

  public Borrow? GetById(int id)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Borrow")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    return element is null ? null : ParseBorrow(element);
  }

  public List<string> GetBorrowedBooksXPath()
  {
    var document = LoadDocument();
    var navigator = document.CreateNavigator();
    if (navigator is null)
    {
      return [];
    }

    var results = new List<string>();
    var iterator = (XPathNodeIterator)navigator.Evaluate("//Borrow");
    while (iterator.MoveNext())
    {
      results.Add(iterator.Current?.OuterXml ?? string.Empty);
    }

    return results;
  }

  public Borrow Add(Borrow borrow)
  {
    var document = LoadDocument();
    var root = document.Root ?? throw new InvalidOperationException("borrows.xml root element is missing.");

    var nextId = root.Elements("Borrow")
      .Select(e => (int?)e.Element("Id") ?? 0)
      .DefaultIfEmpty(0)
      .Max() + 1;

    borrow.Id = nextId;
    root.Add(ToXElement(borrow));
    SaveDocument(document);
    _logger.LogInformation("Added borrow {BorrowId}", borrow.Id);
    return borrow;
  }

  public bool Delete(int id)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Borrow")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    if (element is null)
    {
      return false;
    }

    element.Remove();
    SaveDocument(document);
    _logger.LogInformation("Deleted borrow {BorrowId}", id);
    return true;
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
      throw new InvalidOperationException($"Malformed XML in borrows.xml: {ex.Message}", ex);
    }
  }

  private void SaveDocument(XDocument document) => document.Save(_filePath);

  private static Borrow ParseBorrow(XElement element) => new()
  {
    Id = (int?)element.Element("Id") ?? 0,
    BookId = (int?)element.Element("BookId") ?? 0,
    MemberId = (int?)element.Element("MemberId") ?? 0,
    BorrowDate = DateTime.Parse((string?)element.Element("BorrowDate") ?? DateTime.UtcNow.ToString("yyyy-MM-dd"))
  };

  private static XElement ToXElement(Borrow borrow) => new("Borrow",
    new XElement("Id", borrow.Id),
    new XElement("BookId", borrow.BookId),
    new XElement("MemberId", borrow.MemberId),
    new XElement("BorrowDate", borrow.BorrowDate.ToString("yyyy-MM-dd")));
}
