using System.Net;
using System.Text.Json;
using System.Xml;
using System.Xml.Schema;
using LibraryManagementXmlApi.Models;

namespace LibraryManagementXmlApi.Middleware;

public class ExceptionHandlingMiddleware
{
  private readonly RequestDelegate _next;
  private readonly ILogger<ExceptionHandlingMiddleware> _logger;

  public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
  {
    _next = next;
    _logger = logger;
  }

  public async Task InvokeAsync(HttpContext context)
  {
    try
    {
      await _next(context);
    }
    catch (XmlException ex)
    {
      _logger.LogWarning(ex, "Malformed XML in request");
      await WriteErrorAsync(context, HttpStatusCode.BadRequest, "Malformed XML input.", [ex.Message]);
    }
    catch (XmlSchemaValidationException ex)
    {
      _logger.LogWarning(ex, "Schema validation failed");
      await WriteErrorAsync(context, HttpStatusCode.BadRequest, "XML schema validation failed.", [ex.Message]);
    }
    catch (InvalidOperationException ex) when (ex.Message.Contains("Malformed XML", StringComparison.OrdinalIgnoreCase))
    {
      _logger.LogWarning(ex, "Malformed XML in data file");
      await WriteErrorAsync(context, HttpStatusCode.BadRequest, ex.Message);
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Unhandled exception");
      await WriteErrorAsync(context, HttpStatusCode.InternalServerError, "An unexpected error occurred.");
    }
  }

  public static async Task WriteErrorAsync(HttpContext context, HttpStatusCode statusCode, string message, List<string>? details = null)
  {
    context.Response.StatusCode = (int)statusCode;
    context.Response.ContentType = "application/json";

    var payload = new ErrorResponse
    {
      Message = message,
      Details = details
    };

    await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
  }
}
