using LibraryManagementXmlApi.Models;
using LibraryManagementXmlApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/xml", "application/json")]
public class MembersController : ControllerBase
{
  private readonly MemberXmlService _memberService;

  public MembersController(MemberXmlService memberService)
  {
    _memberService = memberService;
  }

  [HttpGet]
  [ProducesResponseType(typeof(MemberList), StatusCodes.Status200OK)]
  public ActionResult<MemberList> GetAll() => Ok(new MemberList { Members = _memberService.GetAll() });

  [HttpGet("{id:int}")]
  [ProducesResponseType(typeof(Member), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public ActionResult<Member> GetById(int id)
  {
    var member = _memberService.GetById(id);
    return member is null
      ? NotFound(new ErrorResponse { Message = "Member not found" })
      : Ok(member);
  }

  [HttpPost]
  [Consumes("application/xml", "application/json")]
  [ProducesResponseType(typeof(Member), StatusCodes.Status201Created)]
  public ActionResult<Member> Create([FromBody] Member member)
  {
    var created = _memberService.Add(member);
    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
  }

  [HttpPut("{id:int}")]
  [Consumes("application/xml", "application/json")]
  [ProducesResponseType(typeof(Member), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public ActionResult<Member> Update(int id, [FromBody] Member member)
  {
    var updated = _memberService.Update(id, member);
    return updated is null
      ? NotFound(new ErrorResponse { Message = "Member not found" })
      : Ok(updated);
  }

  [HttpDelete("{id:int}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public IActionResult Delete(int id)
  {
    return _memberService.Delete(id)
      ? NoContent()
      : NotFound(new ErrorResponse { Message = "Member not found" });
  }
}
