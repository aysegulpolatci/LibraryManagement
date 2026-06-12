namespace LibraryManagementXmlApi.External;

public class GoogleBooksOptions
{
  public const string SectionName = "GoogleBooks";

  public string ApiKey { get; set; } = string.Empty;
  public string DefaultQuery { get; set; } = "programming";
  public int ImportCount { get; set; } = 50;
}
