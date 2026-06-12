using System.Xml.Serialization;

namespace LibraryManagementXmlApi.Models;

[XmlRoot("Borrow")]
public class Borrow
{
  [XmlElement("Id")]
  public int Id { get; set; }

  [XmlElement("BookId")]
  public int BookId { get; set; }

  [XmlElement("MemberId")]
  public int MemberId { get; set; }

  [XmlElement("BorrowDate")]
  public DateTime BorrowDate { get; set; }
}

[XmlRoot("Borrows")]
public class BorrowList
{
  [XmlElement("Borrow")]
  public List<Borrow> Borrows { get; set; } = [];
}
