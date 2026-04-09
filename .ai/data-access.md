# Database Access with Dapper

## Purpose
Use this skill when implementing or modifying database access using Dapper.

## Preferences
- Prefer Dapper over EF Core.
- Keep SQL explicit and readable.
- Avoid hidden ORM magic.
- Prefer debuggable queries over abstraction layers.

## Query Design
- Write SQL that can be copy-pasted into a DB tool.
- Use clear naming and formatting.
- Avoid overly complex joins unless necessary.
- Prefer multiple simple queries over one complex query when readability improves.

## Mapping
- Map explicitly to DTOs.
- Avoid dynamic typing.
- Ensure property names match column aliases.

## Example Pattern
- Open connection
- Execute query
- Map result
- Return typed object

## Transactions
- Use only when needed.
- Keep scope small.
- Be explicit about boundaries.

## Error Handling
- Do not swallow SQL exceptions.
- Add context when rethrowing if useful.

## Output Style
- Show SQL
- Show DTO
- Show calling code