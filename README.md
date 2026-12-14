# Book Management API

A REST API built with ASP.NET Core and Entity Framework Core for managing books, authors and suppliers. The project demonstrates relational database modelling, CRUD operations, safe schema evolution, reproducible data migrations and relationship management using SQLite.

## Features

- Full CRUD operations for books, authors and suppliers.
- Filter books by availability, author name or author ID.
- One-to-many relationship between authors and books.
- Many-to-many relationship between books and suppliers.
- Assign and remove supplier associations without deleting either entity.
- Prevent duplicate supplier assignments and validate foreign keys.
- Preserve existing data during database restructuring through EF Core migrations.
- Use tuple-based and enum-based service results to distinguish failure scenarios.
- Use eager and explicit loading to retrieve related entities.
- Return appropriate HTTP status codes and handle circular JSON references.

## Tech Stack

| Technology | Purpose |
| --- | --- |
| C# / .NET 10 | Language and runtime |
| ASP.NET Core Web API | REST API and controllers |
| Entity Framework Core 10 | Object-relational mapping and migrations |
| SQLite | Relational database |
| LINQ | Database queries and filtering |
| Rider HTTP Client | Manual endpoint testing |
| Git / GitHub | Version control |

## Architecture

The application uses a controller-service-data access structure with dependency injection and asynchronous EF Core operations.

```mermaid
flowchart TD
    Client[HTTP Client] --> Controllers[API Controllers]
    Controllers --> Services[Application Services]
    Services --> Context[AppDbContext]
    Context --> EF[Entity Framework Core]
    EF --> DB[(SQLite Database)]
```

Controllers handle HTTP requests, basic input validation and response status codes. Services implement CRUD operations, relationship validation and business logic. `AppDbContext` provides database access, entity tracking and mapping configuration. Services and the context use scoped dependency injection.

### Project Structure

```text
BookManagementApi/
├── Controllers/
│   ├── AuthorsController.cs
│   ├── BooksController.cs
│   └── SuppliersController.cs
├── Data/
│   └── AppDbContext.cs
├── Enums/
│   ├── SupplierAssignmentResult.cs
│   └── SupplierRemovalResult.cs
├── Migrations/
├── Models/
│   ├── Author.cs
│   ├── Book.cs
│   └── Supplier.cs
├── Services/
│   ├── AuthorService.cs
│   ├── BookService.cs
│   └── SupplierService.cs
├── appsettings.json
├── BookManagementApi.csproj
├── Program.cs
└── requests.http
```

## Database Design

```mermaid
erDiagram
    AUTHORS ||--o{ BOOKS : writes
    BOOKS ||--o{ BOOK_SUPPLIER : has
    SUPPLIERS ||--o{ BOOK_SUPPLIER : supplies

    AUTHORS {
        int Id PK
        string Name
    }
    BOOKS {
        int Id PK
        string Name
        decimal Price
        bool IsAvailable
        int AuthorId FK
    }
    SUPPLIERS {
        int Id PK
        string Name
        string Email
    }
    BOOK_SUPPLIER {
        int BooksId PK, FK
        int SuppliersId PK, FK
    }
```

### One-to-Many: Author and Book

Each book must reference one existing author through `AuthorId`. An author can have zero or more books. Author names are stored in the `Authors` table rather than duplicated across book records.

### Many-to-Many: Book and Supplier

A book can have multiple suppliers, and a supplier can supply multiple books. EF Core discovers this relationship through the collection navigation properties and generates the `BookSupplier` junction table automatically.

The composite primary key `(BooksId, SuppliersId)` ensures that each book-supplier pair is unique.

### Cascade Deletion

| Operation | Database behaviour |
| --- | --- |
| Delete an author | Deletes associated books and their supplier junction records. |
| Delete a book | Deletes its supplier junction records; the author and suppliers remain. |
| Delete a supplier | Deletes its junction records; associated books remain. |
| Remove a supplier association | Deletes only the corresponding junction record. |

Author cascade deletion is an intentional simplification for this learning project. A production bookstore may prefer to restrict author deletion or archive records instead.

## Database Migration Strategy

The project demonstrates evolving an existing database without discarding its records. Books initially stored an author's name in a string column. The schema was then normalized into separate `books` and `Authors` tables.

| Migration | Purpose |
| --- | --- |
| `AddAuthors` | Creates the Authors table and introduces a temporarily nullable `AuthorId`. |
| `PopulateAuthors` | Inserts distinct author names and backfills book foreign keys using SQL. |
| `MakeAuthorRequired` | Makes the author foreign key non-nullable and configures cascade deletion. |
| `RemoveAuthorColumn` | Removes the redundant author-name column after the data transfer is verified. |
| `AddSuppliers` | Creates the Suppliers and BookSupplier tables. |

The data backfill is version-controlled inside an EF Core migration using `migrationBuilder.Sql()`, rather than requiring manual SQL changes on every database.

The migration process was verified with SQL queries, joins and `PRAGMA foreign_key_check`. The backfill assumes identical author names refer to the same author and that the Authors table is initially empty. Automatic rollback through `PopulateAuthors` is intentionally unsupported; backups are important before destructive migrations.

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- EF Core CLI tools compatible with EF Core 10
- SQLite CLI (optional, for direct database inspection)
- An HTTP client such as JetBrains Rider, Postman or curl

### Installation and Running

```bash
git clone https://github.com/msayyid/BookManagementApi.git
cd BookManagementApi

dotnet restore
```

Install the EF Core CLI if it is not already installed:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

Build the project and apply the database migrations:

```bash
dotnet build
dotnet ef database update
```

Start the API:

```bash
dotnet run
```

The API was tested locally at `http://localhost:5084`. Check the terminal output for the actual listening address and adjust the HTTP requests if necessary.

The SQLite connection string is configured in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=books.db"
  }
}
```

A newly migrated database starts empty. Create an author before creating a book, and create a supplier before assigning it to a book. Local database files and backups are not required in version control because the schema can be recreated using migrations.

## API Endpoints

### Books

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/books` | Create a book with an existing author |
| GET | `/books` | Get all books with author and supplier details |
| GET | `/books/{id}` | Get a book by ID |
| GET | `/books/available` | Get available books |
| GET | `/books/by-author?authorName={name}` | Filter books by author name |
| GET | `/books/by-author-id/{authorId}` | Filter books by author ID |
| PUT | `/books/{id}` | Update a book and its author reference |
| DELETE | `/books/{id}` | Delete a book |

### Authors

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/authors` | Create an author |
| GET | `/authors` | Get all authors with their books |
| GET | `/authors/{id}` | Get an author with their books |
| PUT | `/authors/{id}` | Update an author's name |
| DELETE | `/authors/{id}` | Delete an author and associated books |

### Suppliers

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/suppliers` | Create a supplier |
| GET | `/suppliers` | Get all suppliers with their books |
| GET | `/suppliers/{id}` | Get a supplier with its books |
| PUT | `/suppliers/{id}` | Update a supplier's name and email |
| DELETE | `/suppliers/{id}` | Delete a supplier and its associations |

### Book-Supplier Relationships

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/books/{bookId}/suppliers/{supplierId}` | Assign an existing supplier to a book |
| DELETE | `/books/{bookId}/suppliers/{supplierId}` | Remove an existing supplier association |

## Example API Requests

The following requests demonstrate a complete workflow on a fresh database. Replace the example IDs with the actual IDs returned by the API.

```http
### Create an author
POST http://localhost:5084/authors
Content-Type: application/json

{
  "name": "George Orwell"
}

### Create a book
POST http://localhost:5084/books
Content-Type: application/json

{
  "name": "1984",
  "price": 19.99,
  "isAvailable": true,
  "authorId": 1
}

### Create a supplier
POST http://localhost:5084/suppliers
Content-Type: application/json

{
  "name": "Global Book Supplies",
  "email": "sales@globalbooks.example"
}

### Assign supplier to book
POST http://localhost:5084/books/1/suppliers/1

### Retrieve the book with related data
GET http://localhost:5084/books/1

### Filter by author name
GET http://localhost:5084/books/by-author?authorName=George%20Orwell

### Remove the supplier association
DELETE http://localhost:5084/books/1/suppliers/1
```

## Validation and Error Handling

Basic input validation rejects empty names, negative book prices and empty supplier emails. Services check that referenced entities exist and prevent duplicate supplier associations. Create operations discard client-supplied primary keys and nested navigation entities rather than inserting unwanted related records.

| Status | Meaning |
| --- | --- |
| `200 OK` | Successful retrieval or update |
| `201 Created` | Resource created, with a Location header |
| `204 No Content` | Successful deletion, assignment or association removal |
| `400 Bad Request` | Invalid input or invalid author reference during book creation or update |
| `404 Not Found` | Requested entity or supplier association does not exist |
| `409 Conflict` | Supplier is already assigned to the book |

Book updates use a tuple to distinguish a missing book from an invalid author. Supplier assignment and removal use enums (`SupplierAssignmentResult` and `SupplierRemovalResult`) to represent distinct outcomes, which controllers map to HTTP responses.

## Testing and Verification

The API was manually tested using Rider's HTTP client. The test requests are stored in `requests.http`.

Tested scenarios include:

- CRUD operations and filtering for books, authors and suppliers.
- Valid, invalid and missing author references.
- Missing entities and invalid request values.
- Prevention of duplicate supplier assignments.
- Assigning multiple suppliers to one book and multiple books to one supplier.
- Removing supplier associations and handling repeated removal requests.
- Ignoring nested book data and client-supplied IDs during supplier creation.
- Changing a book's author and restoring its original relationship.
- Updating a book without losing existing supplier associations.
- Cascade deletion and preservation of independent entities.
- Database integrity after schema and data migrations.

The final supplier and relationship test batches covered 32 requests, followed by 16 additional edge-case requests. The unexpected repeated-removal response was corrected and retested successfully.

To inspect the database directly:

```bash
sqlite3 books.db
```

```sql
.headers on
.mode column

SELECT * FROM Authors;
SELECT * FROM books;
SELECT * FROM Suppliers;
SELECT * FROM BookSupplier;

PRAGMA foreign_key_check;
```

The final local database verification returned no foreign key violations. Automated integration tests are not currently included.

## Current Limitations and Future Improvements

This is a backend learning and portfolio project, not a production-ready bookstore system.

- Introduce request and response DTOs to separate API contracts from EF Core entities and eliminate unnecessary nested JSON responses.
- Replace basic manual validation with more comprehensive validation, including email format checks.
- Introduce consistent structured error responses and global exception handling.
- Add authentication and authorization.
- Add pagination, sorting and more advanced search.
- Add automated unit and integration tests.
- Introduce Docker and production deployment configuration.
- Review production migration, rollback and concurrency handling.

## Author

Developed by [msayyid](https://github.com/msayyid) as part of a structured C# and .NET backend development learning roadmap, with a focus on EF Core, relational database design and REST API development.
