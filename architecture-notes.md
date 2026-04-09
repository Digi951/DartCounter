# Architecture Notes

## Guiding principle
The darts rules engine is the heart of the application.
The UI is only a client of the rules engine.

## Preferred implementation order
1. Domain model
2. Domain tests
3. Application services
4. Application tests
5. Persistence with SQLite + Dapper
6. Basic Blazor UI
7. SVG dartboard component
8. History and statistics
9. Phase 2 rules

## Important design decisions
- Throw-based scoring from the beginning
- Turn contains up to 3 throws
- UI does not calculate scores
- SVG dartboard maps user clicks to board targets
- SQL remains explicit and debuggable
- Repositories stay small and concrete

## Avoid these mistakes
- putting bust logic into Razor components
- using database DTOs as domain entities
- introducing EF Core
- over-abstracting repositories
- implementing statistics before core rules are stable
- mixing throw entry with turn evaluation logic in the UI
- building a visually complex dartboard before the click mapping is stable