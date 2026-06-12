using LibraryManagementXmlApi.Models;
using LibraryManagementXmlApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/xml", "application/json")]
public class BorrowsController : ControllerBase
{
  private readonly BorrowXmlService _borrowService;

  public BorrowsController(BorrowXmlService borrowService)
  {
    _borrowService = borrowService;
  }

  [HttpGet]
  [ProducesResponseType(typeof(BorrowList), StatusCodes.Status200OK)]
  public ActionResult<BorrowList> GetAll() => Ok(new BorrowList { Borrows = _borrowService.GetAll() });

  [HttpGet("{id:int}")]
  [ProducesResponseType(typeof(Borrow), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public ActionResult<Borrow> GetById(int id)
  {
    var borrow = _borrowService.GetById(id);
    return borrow is null
      ? NotFound(new ErrorResponse { Message = "Borrow not found" })
      : Ok(borrow);
  }

  [HttpPost]
  [Consumes("application/xml", "application/json")]
  [ProducesResponseType(typeof(Borrow), StatusCodes.Status201Created)]
  public ActionResult<Borrow> Create([FromBody] Borrow borrow)
  {
    var created = _borrowService.Add(borrow);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
  }

  [HttpDelete("{id:int}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public IActionResult Delete(int id)
  {
    return _borrowService.Delete(id)
      ? NoContent()
      : NotFound(new ErrorResponse { Message = "Borrow not found" });
  }
}
