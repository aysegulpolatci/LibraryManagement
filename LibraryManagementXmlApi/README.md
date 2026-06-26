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

Schema file: `Schemas/schema.xsd` (same rules as `Schemas/library.xsd`)

Validates:

- Required elements (`Id`, `Title`, `Author`, `Year`, `Category`)
- Integer types and positive `Id`
- Publication year range (1000–2100)

Invalid example: `Data/invalid-books.xml` — see `Data/invalid-books.EXPLANATION.md` for why validation fails.

### Endpoints

```http
GET /api/validation/books
GET /api/validation/invalid-books
GET /api/validation/external/openlibrary
```

Service: `XmlValidationService.ValidateXml(xmlPath, schemaPath)`

POST/PUT book operations validate against `schema.xsd` before writing to `books.xml`.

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

JSON response is converted to XML, saved under `Data/External/`, and validated against `Schemas/external-search.xsd`. Response header `X-Schema-Valid` indicates validation result.

## Error Handling

| Scenario | Status | Example |
|----------|--------|---------|
| Resource not found | 404 | `GET /api/v1/books/999` → `{ "message": "Book not found" }` |
| Invalid request/XML | 400 | Malformed XML body or missing required fields |
| Schema validation on create/update | 400 | Book with invalid `Year` or missing `Category` |
| XSD validation failure (demo file) | 200 with `isValid: false` | `GET /api/validation/invalid-books` |
| Unhandled exception | 500 | Global middleware returns JSON error |

## Reproducibility and Expected Output

After `dotnet run`, verify with these calls:

| Step | Endpoint | Expected result |
|------|----------|-----------------|
| 1 | `GET /api/validation/books` | `{ "isValid": true, "messages": [] }` |
| 2 | `GET /api/validation/invalid-books` | `{ "isValid": false, "messages": ["[Error] ..."] }` |
| 3 | `GET /api/xpath/examples` | JSON array with 6 XPath query results |
| 4 | `GET /api/reports/books` | HTML table with Title, Author, Year, Category |
| 5 | `GET /api/v1/books/1` + `Accept: application/xml` | Single `<Book>` XML element |
| 6 | `GET /api/external/book-search?query=programming` | XML from Open Library; `X-Schema-Valid: True` |

See `Samples/sample-responses.md` and `Samples/requests.http` for copy-paste examples.

## Mandatory Requirements Checklist (Zorunlu)

| Requirement | Status | Evidence in project |
|-------------|--------|---------------------|
| XML dataset (25+ records, nested structure) | Yes | `Data/books.xml` (49 books), `members.xml`, `borrows.xml` |
| XSD validation (`schema.xsd`) | Yes | `Schemas/schema.xsd`, `GET /api/validation/books` |
| Invalid XML example + explanation | Yes | `Data/invalid-books.xml`, `invalid-books.EXPLANATION.md` |
| 5+ meaningful XPath queries | Yes | 6 queries at `GET /api/xpath/examples` |
| XSLT transformation (HTML/XML) | Yes | `Xslt/books-report.xslt`, `GET /api/reports/books` |
| XML parsing in code (read/modify/write) | Yes | `BookXmlService`, `MemberXmlService`, `BorrowXmlService` |
| REST API with XML (4+ endpoints) | Yes | Books/Members/Borrows CRUD with `application/xml` |
| API documentation | Yes | Swagger at `/swagger`, this README |
| External service integration | Yes | Open Library + Google Books (JSON→XML + validation) |
| Error handling (invalid XML, schema, 404/400/500) | Yes | Middleware, validation endpoints, controller checks |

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
