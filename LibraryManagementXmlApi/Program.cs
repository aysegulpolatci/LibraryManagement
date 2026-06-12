using System.Reflection;
using LibraryManagementXmlApi.External;
using LibraryManagementXmlApi.Middleware;
using LibraryManagementXmlApi.Reports;
using LibraryManagementXmlApi.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
  {
    options.RespectBrowserAcceptHeader = true;
    options.ReturnHttpNotAcceptable = true;
  })
  .AddXmlSerializerFormatters();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
  options.InvalidModelStateResponseFactory = context =>
  {
    var details = context.ModelState
      .Where(x => x.Value?.Errors.Count > 0)
      .SelectMany(x => x.Value!.Errors.Select(e => $"{x.Key}: {e.ErrorMessage}"))
      .ToList();

    var result = new BadRequestObjectResult(new LibraryManagementXmlApi.Models.ErrorResponse
    {
      Message = "Invalid request body. Ensure XML is well-formed and matches the expected schema.",
      Details = details
    });

    return result;
  };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
  options.SwaggerDoc("v1", new()
  {
    Title = "Library Management XML API",
    Version = "v1",
    Description = "University final project demonstrating XML technologies and REST web services."
  });

  var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
  var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
  if (File.Exists(xmlPath))
  {
    options.IncludeXmlComments(xmlPath);
  }
});

builder.Services.Configure<GoogleBooksOptions>(
  builder.Configuration.GetSection(GoogleBooksOptions.SectionName));

builder.Services.AddHttpClient<OpenLibraryService>(client =>
{
  client.BaseAddress = new Uri("https://openlibrary.org/");
  client.DefaultRequestHeaders.Add("User-Agent", "LibraryManagementXmlApi/1.0");
});

builder.Services.AddHttpClient<GoogleBooksService>(client =>
{
  client.BaseAddress = new Uri("https://www.googleapis.com/books/v1/");
});

builder.Services.AddSingleton<BookXmlService>();
builder.Services.AddSingleton<MemberXmlService>();
builder.Services.AddSingleton<BorrowXmlService>();
builder.Services.AddSingleton<XmlValidationService>();
builder.Services.AddSingleton<XsltReportService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI(options =>
  {
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Library Management XML API v1");
    options.RoutePrefix = "swagger";
  });
}

app.UseAuthorization();
app.MapControllers();
app.MapFallbackToFile("index.html");

app.Run();
