# Practical35 - Student Management Console App

## Overview
This is a student management console application built with .NET 10.0 and C# 12, following SOLID principles and clean architecture.

## Solution Structure
- **Practical35.Domain**: Contains entities (BaseEntity, Student)
- **Practical35.DAL**: Data Access Layer with repositories and unit of work pattern
- **Practical35.BAL**: Business Access Layer with service interfaces and implementations
- **Practical35.App**: Console application with menu-driven UI
- **Practical35.Tests**: xUnit test project for the business layer

## Key Features
- Global using files in each project
- File-scoped namespaces
- Primary constructors (used in service classes)
- Unit of work with lazy-loaded repositories
- In-memory storage for simplicity (easily replaceable with a real database)
- Interface-based dependencies for easy mocking in tests
- Menu-driven console interface for CRUD operations on students

## Design Decisions
1. **Architecture**: Clean architecture with separation of concerns:
   - Domain layer: Enterprise business logic (entities)
   - DAL layer: Data access abstractions and implementations
   - BAL layer: Business logic and use cases
   - App layer: Entry point and UI
   - Tests layer: Automated tests

2. **Dependencies**: 
   - App → BAL → DAL → Domain
   - Tests → BAL, DAL, Domain

3. **Data Access**: 
   - Generic repository pattern with base repository
   - Unit of work to coordinate multiple repositories
   - Lazy initialization of repositories for efficiency
   - In-memory lists for storage (can be swapped with EF Core or other ORM)

4. **Business Logic**:
   - StudentService implements all student-related operations
   - Uses dependency injection (constructor injection) for IUnitOfWork
   - Methods are async where appropriate

5. **Testing**:
   - xUnit with Moq for mocking dependencies
   - Tests cover all major service methods
   - At least 5 test cases as required

## How to Run
1. Build the solution: `dotnet build`
2. Run the console app: `dotnet run --project Practical35.App`
3. Run the tests: `dotnet test`

## Future Improvements
- Replace in-memory storage with a real database (e.g., SQLite, SQL Server)
- Add validation (e.g., email format, required fields)
- Implement logging (e.g., using Serilog or Microsoft.Extensions.Logging)
- Add exception handling and error reporting
- Implement authentication and authorization (if needed)
- Add more DTOs to separate domain entities from API contracts
- Add paging and filtering to GetAll methods