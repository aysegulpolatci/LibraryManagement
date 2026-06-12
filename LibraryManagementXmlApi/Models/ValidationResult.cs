namespace LibraryManagementXmlApi.Models;

public class XmlValidationResult
{
  public bool IsValid { get; set; }
  public List<string> Messages { get; set; } = [];
}
