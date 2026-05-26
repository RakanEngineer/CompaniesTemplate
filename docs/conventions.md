# Coding Conventions

## General Rules

- Use Clean Architecture boundaries
- Keep controllers thin
- Put business logic in services
- Put database access in repositories
- Use DTOs for all API requests and responses
- Use async/await for I/O operations
- Prefer dependency injection over manual object creation

## Naming

Use clear and consistent names.

Examples:

- TemplateItemDto
- TemplateItemCreateDto
- TemplateItemUpdateDto
- ITemplateItemService
- TemplateItemService
- ITemplateItemRepository
- TemplateItemRepository

Avoid unclear abbreviations.

## Controllers

Controllers should:

- Receive HTTP requests
- Validate incoming models
- Call services
- Return HTTP responses

Controllers should not:

- Access DbContext directly
- Contain business logic
- Execute database queries
- Return EF entities directly

## Services

Services contain business logic.

Services may:

- Apply business rules
- Validate entities
- Call repositories
- Map entities to DTOs
- Throw meaningful exceptions

Services should not:

- Use IActionResult
- Access HttpContext directly
- Return HTTP-specific responses

## Repositories

Repositories handle database access only.

Repositories should:

- Use ApplicationDbContext
- Handle EF Core queries
- Return entities
- Support async operations

Repositories should not:

- Contain business logic
- Return DTOs
- Access controllers

## DTOs

Rules:

- Use DTOs for API input/output
- Never expose internal entities directly
- Never expose password hashes or refresh tokens
- Keep DTOs inside Template.Shared

## Entity Framework Core

Rules:

- Use migrations for schema changes
- Keep configurations inside Infrastructure
- Use AsNoTracking for read-only queries
- Use EnableRetryOnFailure for SQL Server
- Save changes through UnitOfWork

## Authentication and Authorization

Rules:

- Use JWT authentication
- Protect write endpoints with `[Authorize]`
- Use roles/policies for admin operations
- Keep reusable policy and role names in `Template.Shared.Authorization`
- Never hardcode secrets
- Store secrets in User Secrets or Environment Variables

## Validation

Rules:

- Validate DTOs before business logic
- Prefer FluentValidation for request DTO validation
- Keep reusable validators close to DTO contracts
- Return meaningful validation messages

## Logging

Rules:

- Use Serilog for structured logs
- Prefer message templates over interpolated strings
- Do not log secrets, passwords, refresh tokens, or access tokens

## Health Checks

Rules:

- Keep `/health/live` lightweight
- Include database readiness in `/health/ready`
- Add external dependency checks as the template is adapted

## Docker

Rules:

- Keep Docker configuration generic
- Use environment variables for secrets and connection strings
- Do not commit real passwords, API keys, or production connection strings

## Error Handling

Rules:

- Use global exception handling
- Throw meaningful exceptions
- Return proper HTTP status codes

## Testing

Before finishing work run:

```powershell
dotnet restore Companies.sln
dotnet build Companies.sln
dotnet test Companies.sln
```

Tests should cover:

- Controllers
- Services
- Authentication
- Authorization
- Validation
- Error scenarios

## Security

Never commit:

- JWT secrets
- Passwords
- API keys
- Production connection strings

Use:

- User Secrets for development
- Environment Variables for production

## Git Rules

Before commit run:

```powershell
dotnet build Companies.sln
dotnet test Companies.sln
```

Use clear commit messages.

Examples:

```text
Add Swagger UI
Fix JWT validation
Protect template item endpoints
Add validation rules
```
