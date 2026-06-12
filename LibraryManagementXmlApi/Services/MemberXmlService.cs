using System.Xml;
using System.Xml.Linq;
using LibraryManagementXmlApi.Models;

namespace LibraryManagementXmlApi.Services;

public class MemberXmlService
{
  private readonly string _filePath;
  private readonly ILogger<MemberXmlService> _logger;

  public MemberXmlService(IWebHostEnvironment env, ILogger<MemberXmlService> logger)
  {
    _filePath = Path.Combine(env.ContentRootPath, "Data", "members.xml");
    _logger = logger;
  }

  public List<Member> GetAll()
  {
    var document = LoadDocument();
    return document.Root?
      .Elements("Member")
      .Select(ParseMember)
      .ToList() ?? [];
  }

  public Member? GetById(int id)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Member")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    return element is null ? null : ParseMember(element);
  }

  public Member Add(Member member)
  {
    var document = LoadDocument();
    var root = document.Root ?? throw new InvalidOperationException("members.xml root element is missing.");

    var nextId = root.Elements("Member")
      .Select(e => (int?)e.Element("Id") ?? 0)
      .DefaultIfEmpty(0)
      .Max() + 1;

    member.Id = nextId;
    root.Add(ToXElement(member));
    SaveDocument(document);
    _logger.LogInformation("Added member {MemberId}: {Name}", member.Id, member.Name);
    return member;
  }

  public Member? Update(int id, Member member)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Member")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    if (element is null)
    {
      return null;
    }

    member.Id = id;
    element.ReplaceWith(ToXElement(member));
    SaveDocument(document);
    _logger.LogInformation("Updated member {MemberId}", id);
    return member;
  }

  public bool Delete(int id)
  {
    var document = LoadDocument();
    var element = document.Root?
      .Elements("Member")
      .FirstOrDefault(e => (int?)e.Element("Id") == id);

    if (element is null)
    {
      return false;
    }

    element.Remove();
    SaveDocument(document);
    _logger.LogInformation("Deleted member {MemberId}", id);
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
      throw new InvalidOperationException($"Malformed XML in members.xml: {ex.Message}", ex);
    }
  }

  private void SaveDocument(XDocument document) => document.Save(_filePath);

  private static Member ParseMember(XElement element) => new()
  {
    Id = (int?)element.Element("Id") ?? 0,
    Name = (string?)element.Element("Name") ?? string.Empty,
    Email = (string?)element.Element("Email") ?? string.Empty
  };

  private static XElement ToXElement(Member member) => new("Member",
    new XElement("Id", member.Id),
    new XElement("Name", member.Name),
    new XElement("Email", member.Email));
}
