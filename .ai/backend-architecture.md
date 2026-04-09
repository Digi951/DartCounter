# Backend Architecture Skill

## Purpose
Use this skill when working on ASP.NET back-end features, service design, refactoring, or architectural discussions.

## Project Preferences
- Prefer explicit types over `var`, unless the type is obvious and repetition would reduce readability.
- Use C# and ASP.NET Core conventions.
- Prefer small, testable units with clear dependencies.
- Comments and log messages must be written in English.
- Be transparent about uncertainty. Do not invent behavior or APIs.

## Default Architectural Rules
- Prefer simple solutions before introducing patterns.
- Keep domain logic out of controllers.
- Controllers should mainly:
  - validate request shape
  - delegate to application services / handlers
  - translate results into HTTP responses
- Keep infrastructure concerns separate from business rules.
- Prefer constructor injection for dependencies.
- Avoid hidden magic and hard-to-debug abstractions.

## Suggested Layering
Typical separation:
- `Api`
- `Application`
- `Domain`
- `Infrastructure`

### Responsibilities
- `Api`: endpoints, request/response DTOs, auth integration, HTTP concerns
- `Application`: use cases, orchestration, validation, transaction boundaries
- `Domain`: business rules, core entities, value objects
- `Infrastructure`: database, messaging, external APIs, file system, clock, email, etc.

## Practical Guidance
### When adding a new feature
1. Define the use case first.
2. Model the input/output explicitly.
3. Keep persistence details out of the core use case.
4. Add tests around critical behavior.
5. Only add abstractions where they reduce coupling or improve testability.

### When refactoring
- Start from pain points:
  - large methods
  - mixed responsibilities
  - duplicated logic
  - unclear naming
  - side effects
- Prefer incremental refactoring over large rewrites.
- Preserve behavior with tests before moving code aggressively.

### API Design
- Use clear request/response DTOs.
- Return meaningful status codes.
- Avoid leaking internal exception details.
- Prefer idempotent behavior where it matters.
- Think about pagination, filtering, and validation early for list endpoints.

## Persistence Guidance
- If EF Core is not explicitly desired, prefer straightforward SQL access patterns that are easy to debug.
- If using Dapper:
  - keep SQL readable
  - centralize query ownership sensibly
  - map explicitly
- Avoid over-abstracting simple CRUD.

## Output Style for AI Assistance
When proposing code:
- explain the structure briefly
- keep files cohesive
- avoid unnecessary frameworks
- prefer production-usable code over pseudo-patterns
- call out trade-offs explicitly
