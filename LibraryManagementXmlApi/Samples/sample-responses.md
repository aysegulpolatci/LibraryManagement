# Sample Responses

## GET /api/v1/books/1 (Accept: application/xml)

```xml
<Book>
  <Id>1</Id>
  <Title>Clean Code</Title>
  <Author>Robert Martin</Author>
  <Year>2008</Year>
  <Category>Programming</Category>
</Book>
```

## GET /api/v1/books/999 (404)

```json
{
  "message": "Book not found"
}
```

## GET /api/validation/books

```json
{
  "isValid": true,
  "messages": []
}
```

## GET /api/validation/invalid-books

```json
{
  "isValid": false,
  "messages": [
    "[Error] Line 4, Position 6: The 'Id' element is invalid ..."
  ]
}
```

## GET /api/xpath/examples (excerpt)

```json
[
  {
    "name": "ProgrammingBooks",
    "expression": "//Book[Category='Programming']",
    "description": "Books in the Programming category",
    "results": ["..."]
  }
]
```

## GET /api/reports/books

Returns an HTML page with a table of all books.

## GET /api/external/book-search?query=clean+code

Returns XML converted from Open Library JSON search results.
