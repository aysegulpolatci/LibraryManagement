using System.Xml.Serialization;

namespace LibraryManagementXmlApi.Models;

[XmlRoot("Book")]
public class Book
{
  [XmlElement("Id")]
  public int Id { get; set; }

  [XmlElement("Title")]
  public string Title { get; set; } = string.Empty;

  [XmlElement("Author")]
  public string Author { get; set; } = string.Empty;

  [XmlElement("Year")]
  public int Year { get; set; }

  [XmlElement("Category")]
  public string Category { get; set; } = string.Empty;
}

[XmlRoot("Books")]
public class BookList
{
  [XmlElement("Book")]
  public List<Book> Books { get; set; } = [];
}
