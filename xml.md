

# Project Purpose

Build a Library Management System that demonstrates:

1. XML Dataset Creation
2. XML Schema Validation (XSD)
3. XPath Queries
4. XSLT Transformation
5. XML Parsing and Processing
6. REST API with XML Support
7. Swagger API Documentation
8. External API Integration
9. Error Handling

---

# Technology Stack

Use:

- ASP.NET Core 8 Web API
- C#
- Swagger / OpenAPI
- LINQ to XML (XDocument)
- XML Serialization
- XSD Validation
- XPath
- XSLT

### Restrictions

- No database.
- Store all data inside XML files.
- All CRUD operations must work directly on XML files.
- Project should be suitable for a university final project.

---

# Project Structure

Create the following structure:

```text
LibraryManagementXmlApi

/Data
    books.xml
    members.xml
    borrows.xml
    invalid-books.xml

/Schemas
    library.xsd

/Xslt
    books-report.xslt

/Models

/Services

/Controllers

/External

/Reports

README.md
```

---

# Data Models

Create the following entities.

## Book

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public string Category { get; set; }
}
```

## Member

```csharp
public class Member
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
```

## Borrow

```csharp
public class Borrow
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int MemberId { get; set; }
    public DateTime BorrowDate { get; set; }
}
```

---

# XML Dataset Requirements

Create XML files.

## books.xml

Requirements:

- Minimum 25 book records.
- Different categories.
- Different authors.
- Proper XML structure.

Example:

```xml
<Books>
  <Book>
    <Id>1</Id>
    <Title>Clean Code</Title>
    <Author>Robert Martin</Author>
    <Year>2008</Year>
    <Category>Programming</Category>
  </Book>
</Books>
```

## members.xml

Requirements:

- Minimum 10 members.

## borrows.xml

Requirements:

- Minimum 20 borrow records.

---

# XML Schema Validation (XSD)

Create:

```text
Schemas/library.xsd
```

Requirements:

- Validate Book XML structure.
- Validate data types.
- Validate required fields.
- Validate integer values.
- Validate year field.

Create:

```csharp
XmlValidationService
```

Methods:

```csharp
ValidateXml(string xmlPath, string schemaPath)
```

Return detailed validation messages.

---

# Invalid XML Example

Create:

```text
Data/invalid-books.xml
```

Example:

```xml
<Book>
  <Id>ABC</Id>
  <Title>Invalid Book</Title>
</Book>
```

Purpose:

- Demonstrate validation failure.
- Show error handling.
- Use screenshots for report.

---

# XML Parsing and Processing

Use:

```csharp
XDocument
```

Requirements:

- Read XML.
- Add records.
- Update records.
- Delete records.
- Save XML.
- Handle malformed XML.

Create:

```csharp
BookXmlService
MemberXmlService
BorrowXmlService
```

---

# XPath Requirements

Implement at least 5 meaningful XPath queries.

Examples:

### Query 1

Programming books:

```xpath
//Book[Category='Programming']
```

### Query 2

Books after 2015:

```xpath
//Book[Year > 2015]
```

### Query 3

Books by Robert Martin:

```xpath
//Book[Author='Robert Martin']
```

### Query 4

Count all books:

```xpath
count(//Book)
```

### Query 5

Borrowed books:

```xpath
//Borrow
```

Create endpoint:

```http
GET /api/xpath/examples
```

Return query results.

---

# XSLT Requirements

Create:

```text
Xslt/books-report.xslt
```

Transform:

```text
books.xml
```

Into:

```html
HTML report
```

The report must display:

- Title
- Author
- Year
- Category

Create endpoint:

```http
GET /api/reports/books
```

Return generated HTML.

---

# REST API Requirements

Create complete CRUD for Books.

Endpoints:

```http
GET /api/books

GET /api/books/{id}

POST /api/books

PUT /api/books/{id}

DELETE /api/books/{id}
```

Requirements:

- Read and write XML data.
- Return XML responses.
- Accept XML requests.

Configure:

```http
Accept: application/xml
Content-Type: application/xml
```

---

# Member Endpoints

Create:

```http
GET /api/members

GET /api/members/{id}

POST /api/members

PUT /api/members/{id}

DELETE /api/members/{id}
```

---

# Borrow Endpoints

Create:

```http
GET /api/borrows

GET /api/borrows/{id}

POST /api/borrows

DELETE /api/borrows/{id}
```

---

# XML Response Configuration

Configure ASP.NET Core XML serialization.

Program.cs must include XML formatter configuration.

When client sends:

```http
Accept: application/xml
```

API should return:

```xml
<Book>
  <Id>1</Id>
  <Title>Clean Code</Title>
</Book>
```

---

# Swagger Documentation

Enable Swagger.

Requirements:

- API documentation visible.
- XML endpoints documented.
- Sample requests shown.
- Sample responses shown.

Swagger should automatically start in development mode.

---

# External API Integration

Create:

```csharp
OpenLibraryService
```

Use Open Library API:

```http
https://openlibrary.org/search.json?q=clean+code
```

Requirements:

1. Call external API.
2. Receive JSON.
3. Convert JSON to XML.
4. Save XML result.
5. Return XML response.

Create endpoint:

```http
GET /api/external/book-search?query=clean+code
```

Response should be XML.

---

# Error Handling

Implement:

## 404

Example:

```http
GET /api/books/999
```

Response:

```json
{
  "message": "Book not found"
}
```

## 400

Invalid XML request.

## 500

Unhandled exception.

## XML Validation Failure

Return meaningful validation messages.

---

# Bonus Features

Implement the following optional features.

## API Versioning

```http
/api/v1/books
```

## Filtering

```http
/api/books?category=Programming
```

## Sorting

```http
/api/books?sort=year
```

## Logging

Use built-in ASP.NET Core logging.

---

# Required Output Files

Generate:

- Complete ASP.NET Core 8 solution
- Controllers
- Services
- Models
- XML datasets
- XSD schema
- XSLT file
- Swagger configuration
- Sample requests
- Sample responses
- README.md

---

# README Requirements

README.md must contain:

## Project Overview

Explain project purpose.

## Installation

Explain how to run project.

## XML Dataset

Describe XML files.

## XSD Validation

Explain validation process.

## XPath Queries

List all XPath examples.

## XSLT Transformation

Explain report generation.

## REST API

Document all endpoints.

## External API Integration

Explain Open Library integration.

## Error Handling

Document error scenarios.

## Screenshots Section

Add placeholders for:

- Swagger UI
- XML Validation Success
- XML Validation Failure
- XPath Results
- XSLT HTML Report
- External API Response

---

# Final Goal

The generated project should fully satisfy an XML and Web Services final project with:

- XML Dataset
- XSD Validation
- Invalid XML Example
- XPath Queries
- XSLT Transformation
- XML Parsing
- XML CRUD Operations
- XML REST API
- Swagger Documentation
- External API Integration
- Error Handling
- University-Level Report Support

Generate clean, maintainable, production-quality code and provide complete implementation.