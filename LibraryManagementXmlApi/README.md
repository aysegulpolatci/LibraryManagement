# LibraryManagementXmlApi

ASP.NET Core 8 Web API final project for an **XML and Web Services** course. The application demonstrates XML dataset management, schema validation, XPath, XSLT, REST with XML support, Swagger documentation, external API integration, and structured error handling.

## Project Overview

This is not a production library system. It is an academic project that stores all data in XML files (no database) and exposes CRUD and query operations through a REST API. Key XML technologies used:

- **LINQ to XML (`XDocument`)** for parsing and CRUD
- **XSD** for schema validation
- **XPath** for querying XML data
- **XSLT** for HTML report generation
- **XML Serialization** for REST request/response bodies

## Installation

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the project

```bash
cd LibraryManagementXmlApi
dotnet restore
dotnet run
```

In Development mode:

- **Web UI (Dashboard):** `http://localhost:5142/` or `https://localhost:7254/`
- **Swagger API docs:** `http://localhost:5142/swagger`

HTTPS certificate trust may be required on first run:

```bash
dotnet dev-certs https --trust
```

## XML Dataset

| File | Description |
|------|-------------|
| `Data/books.xml` | 25 book records with varied categories and authors |
| `Data/members.xml` | 12 library members |
| `Data/borrows.xml` | 22 borrow records linking books and members |
| `Data/invalid-books.xml` | Intentionally invalid XML for validation demos |

All CRUD operations read and write directly to these XML files.

## XSD Validation

Schema file: `Schemas/library.xsd`

Validates:

- Required elements (`Id`, `Title`, `Author`, `Year`, `Category`)
- Integer types and positive `Id`
- Publication year range (1000–2100)

### Endpoints

```http
GET /api/validation/books
GET /api/validation/invalid-books
```

Service: `XmlValidationService.ValidateXml(xmlPath, schemaPath)`

## XPath Queries

Endpoint:

```http
GET /api/xpath/examples
```

| Query | XPath Expression | Description |
|-------|------------------|-------------|
| ProgrammingBooks | `//Book[Category='Programming']` | Programming category books |
| BooksAfter2015 | `//Book[Year > 2015]` | Books published after 2015 |
| BooksByRobertMartin | `//Book[Author='Robert Martin']` | Books by Robert Martin |
| BookCount | `count(//Book)` | Total book count |
| AllBookTitles | `//Book/Title` | All book titles |
| BorrowedBooks | `//Borrow` | All borrow records |

## XSLT Transformation

Stylesheet: `Xslt/books-report.xslt`

Transforms `books.xml` into an HTML table showing **Title**, **Author**, **Year**, and **Category**.

```http
GET /api/reports/books
```

Returns `text/html`.

## REST API

Base route for versioned resources: `/api/v1/`

### Books

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/books` | List books (`?category=Programming`, `?sort=year`) |
| GET | `/api/v1/books/{id}` | Get book by id |
| POST | `/api/v1/books` | Create book |
| PUT | `/api/v1/books/{id}` | Update book |
| DELETE | `/api/v1/books/{id}` | Delete book |

### Members

| Method | Endpoint |
|--------|----------|
| GET | `/api/v1/members` |
| GET | `/api/v1/members/{id}` |
| POST | `/api/v1/members` |
| PUT | `/api/v1/members/{id}` |
| DELETE | `/api/v1/members/{id}` |

### Borrows

| Method | Endpoint |
|--------|----------|
| GET | `/api/v1/borrows` |
| GET | `/api/v1/borrows/{id}` |
| POST | `/api/v1/borrows` |
| DELETE | `/api/v1/borrows/{id}` |

### XML request/response headers

```http
Accept: application/xml
Content-Type: application/xml
```

Example XML body for creating a book:

```xml
<Book>
  <Id>0</Id>
  <Title>Sample Book</Title>
  <Author>Sample Author</Author>
  <Year>2024</Year>
  <Category>Programming</Category>
</Book>
```

## External API Integration

### Google Books API (primary)

`GoogleBooksService` uses the Google Books API to fetch real book data, convert JSON to XML, and update `books.xml`.

```http
GET /api/external/google-books/search?query=programming&maxResults=20
POST /api/external/google-books/import?query=programming&count=50
```

API key is configured in `appsettings.json` under `GoogleBooks:ApiKey`.

The dataset `Data/books.xml` contains **50 books imported from Google Books**.

### Open Library API

```http
GET /api/external/book-search?query=clean+code
```

## Error Handling

| Scenario | Status | Example |
|----------|--------|---------|
| Resource not found | 404 | `GET /api/v1/books/999` → `{ "message": "Book not found" }` |
| Invalid request/XML | 400 | Malformed XML body |
| XSD validation failure | 200 with `isValid: false` | `GET /api/validation/invalid-books` |
| Unhandled exception | 500 | Global middleware returns JSON error |

## Bonus Features

- **API versioning**: `/api/v1/books`
- **Filtering**: `/api/v1/books?category=Programming`
- **Sorting**: `/api/v1/books?sort=year`
- **Logging**: ASP.NET Core built-in logging in services and middleware

## Sample Requests

See `Samples/requests.http` for ready-to-run examples (VS Code REST Client / similar tools).

## Screenshots Section

Add screenshots to your report:

1. **Swagger UI** – API documentation at project root in Development
2. **XML Validation Success** – `GET /api/validation/books`
3. **XML Validation Failure** – `GET /api/validation/invalid-books`
4. **XPath Results** – `GET /api/xpath/examples`
5. **XSLT HTML Report** – `GET /api/reports/books`
6. **External API Response** – `GET /api/external/book-search?query=clean+code`

## Project Structure

```text
LibraryManagementXmlApi
├── Controllers/
├── Data/
├── External/
├── Middleware/
├── Models/
├── Reports/
├── Samples/
├── Schemas/
├── Services/
└── Xslt/
```
