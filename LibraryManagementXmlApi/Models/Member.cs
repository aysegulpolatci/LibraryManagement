using System.Xml.Serialization;

namespace LibraryManagementXmlApi.Models;

[XmlRoot("Member")]
public class Member
{
  [XmlElement("Id")]
  public int Id { get; set; }

  [XmlElement("Name")]
  public string Name { get; set; } = string.Empty;

  [XmlElement("Email")]
  public string Email { get; set; } = string.Empty;
}

[XmlRoot("Members")]
public class MemberList
{
  [XmlElement("Member")]
  public List<Member> Members { get; set; } = [];
}
