using System.Xml.Schema;
using LibraryManagementXmlApi.Models;
using LibraryManagementXmlApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementXmlApi.Controllers;

/// <summary>
/// CRUD operations for books stored in books.xml.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/xml", "application/json")]
public class BooksController : ControllerBase
{
  private readonly BookXmlService _bookService;

  public BooksController(BookXmlService bookService)
  {
    _bookService = bookService;
  }

  /// <summary>Returns all books. Supports optional category filter and year/title/author sorting.</summary>
  [HttpGet]
  [ProducesResponseType(typeof(BookList), StatusCodes.Status200OK)]
  public ActionResult<BookList> GetAll([FromQuery] string? category, [FromQuery] string? sort)
  {
    return Ok(new BookList { Books = _bookService.GetAll(category, sort) });
  }

  /// <summary>Returns a single book by id.</summary>
  [HttpGet("{id:int}")]
  [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public ActionResult<Book> GetById(int id)
  {
    var book = _bookService.GetById(id);
    if (book is null)
    {
      return NotFound(new ErrorResponse { Message = "Book not found" });
    }

    return Ok(book);
  }

  /// <summary>Creates a new book in books.xml.</summary>
  [HttpPost]
  [Consumes("application/xml", "application/json")]
  [ProducesResponseType(typeof(Book), StatusCodes.Status201Created)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
  public ActionResult<Book> Create([FromBody] Book book)
  {
    if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
    {
      return BadRequest(new ErrorResponse { Message = "Title and Author are required." });
    }

    if (book.Year < 1000 || book.Year > 2100)
    {
      return BadRequest(new ErrorResponse
      {
        Message = "Year must be between 1000 and 2100.",
        Details = ["Schema validation would fail for PublicationYear constraint."]
      });
    }

    if (string.IsNullOrWhiteSpace(book.Category))
    {
      return BadRequest(new ErrorResponse { Message = "Category is required." });
    }

    try
    {
      var created = _bookService.Add(book);
      return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
    catch (XmlSchemaValidationException ex)
    {
      return BadRequest(new ErrorResponse
      {
        Message = "Book XML failed schema validation.",
        Details = [ex.Message]
      });
    }
  }

  /// <summary>Updates an existing book.</summary>
  [HttpPut("{id:int}")]
  [Consumes("application/xml", "application/json")]
  [ProducesResponseType(typeof(Book), StatusCodes.Status200OK)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public ActionResult<Book> Update(int id, [FromBody] Book book)
  {
    try
    {
      var updated = _bookService.Update(id, book);
      if (updated is null)
      {
        return NotFound(new ErrorResponse { Message = "Book not found" });
      }

      return Ok(updated);
    }
    catch (XmlSchemaValidationException ex)
    {
      return BadRequest(new ErrorResponse
      {
        Message = "Book XML failed schema validation.",
        Details = [ex.Message]
      });
    }
  }

  /// <summary>Deletes a book by id.</summary>
  [HttpDelete("{id:int}")]
  [ProducesResponseType(StatusCodes.Status204NoContent)]
  [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
  public IActionResult Delete(int id)
  {
    if (!_bookService.Delete(id))
    {
      return NotFound(new ErrorResponse { Message = "Book not found" });
    }

    return NoContent();
  }
}
