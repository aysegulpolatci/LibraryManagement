using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

[ApiExplorerSettings(IgnoreApi = true)]
public class HomeController : Controller
{
  private readonly IWebHostEnvironment _env;

  public HomeController(IWebHostEnvironment env)
  {
    _env = env;
  }

  [HttpGet("/")]
  [Produces("text/html")]
  public IActionResult Index()
  {
    var path = Path.Combine(_env.WebRootPath, "index.html");
    return PhysicalFile(path, "text/html");
  }
}
