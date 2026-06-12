using System.Xml;
using System.Xml.Xsl;

namespace LibraryManagementXmlApi.Reports;

public class XsltReportService
{
  private readonly string _booksPath;
  private readonly string _xsltPath;
  private readonly ILogger<XsltReportService> _logger;

  public XsltReportService(IWebHostEnvironment env, ILogger<XsltReportService> logger)
  {
    _booksPath = Path.Combine(env.ContentRootPath, "Data", "books.xml");
    _xsltPath = Path.Combine(env.ContentRootPath, "Xslt", "books-report.xslt");
    _logger = logger;
  }

  public string GenerateBooksReport()
  {
    if (!File.Exists(_booksPath))
    {
      throw new FileNotFoundException("books.xml not found.", _booksPath);
    }

    if (!File.Exists(_xsltPath))
    {
      throw new FileNotFoundException("books-report.xslt not found.", _xsltPath);
    }

    var transform = new XslCompiledTransform();
    transform.Load(_xsltPath);

    using var xmlReader = XmlReader.Create(_booksPath);
    using var stringWriter = new StringWriter();
    using var xmlWriter = XmlWriter.Create(stringWriter, transform.OutputSettings);

    transform.Transform(xmlReader, xmlWriter);
    _logger.LogInformation("Generated books HTML report via XSLT");
    return stringWriter.ToString();
  }
}
