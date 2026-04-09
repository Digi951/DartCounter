# Project: Darts Score App

## Goal
Build a maintainable desktop-first darts scoring app for laptop usage.

The app shall allow users to create reusable player profiles, select 1 to 4 players, and play X01 darts games with different rule variants.

The application must be designed for long-term extensibility, predictable behavior, and strong testability.

## Primary tech decisions
- Frontend: Blazor Web App
- Runtime style: interactive UI with thin Razor components
- Language: C#
- Persistence: SQLite
- Data access: Dapper or explicit SQL with ADO.NET-style control
- Tests: XUnit

## Explicit non-decisions
- Do not use EF Core
- Do not use heavy ORM abstractions
- Do not place business rules inside UI components
- Do not optimize for mobile first
- Do not add cloud sync, authentication, or multiplayer in the MVP

## Product scope

### Phase 1
- Reusable player profiles
- Select 1 to 4 players for a match
- Start a 501 game
- Support optional Double Out
- Enter throws via a graphical dartboard
- A turn consists of up to 3 throws
- Evaluate turn score correctly
- Detect bust correctly
- Detect winner correctly
- Undo the last throw
- Undo the last committed turn
- Save match state and match history locally

### Phase 2
- Add 301 and 701
- Add Double In and Master Out
- Add legs and sets
- Add basic player statistics
- Add checkout suggestions
- Add match history views
- Add player statistics views

## MVP non-goals
Do not implement these in the first version:
- online multiplayer
- user authentication
- cloud sync
- mobile-first responsiveness
- voice input
- camera-based throw detection
- advanced analytics
- team mode
- live synchronization across devices

## Functional rules
The app is centered around X01 darts rules.

The system must support:
- 1 to 4 players
- X01 starting scores such as 501 first
- per-throw input
- a turn with up to 3 throws
- score reduction based on valid throws
- optional out rules such as Double Out
- bust behavior
- winner detection
- turn rotation
- match persistence

## Input model
The user does not enter a numeric turn total manually in the main gameplay flow.

The primary input method is a graphical dartboard:
- the board must allow clicking dart fields
- each click represents one throw
- the current turn stores up to 3 throws
- after up to 3 throws, the turn can be committed
- the user must be able to remove the last throw before committing
- the user must be able to undo the last committed turn

## Dartboard requirements
The dartboard should be implemented as an SVG-based component.

Requirements:
- clickable fields for singles, doubles, triples, outer bull, and bull
- clear mapping from clicked segment to domain value
- visual hover and selected-state feedback where useful
- stable and simple interaction model
- no game rules inside the dartboard component
- the dartboard is an input surface only

Do not over-engineer the board:
- no physics simulation
- no coordinate-based hit accuracy model
- no animation-heavy implementation for MVP

## Architecture requirements
Use a strict layered architecture.

Recommended projects:
- Darts.Domain
- Darts.Application
- Darts.Infrastructure
- Darts.Web
- Darts.Domain.Tests
- Darts.Application.Tests

### Darts.Domain
Contains the business model and business rules only.

Examples:
- PlayerProfile
- Match
- Leg
- Turn
- Throw
- ThrowMultiplier
- BoardTarget
- GameVariant
- InRule
- OutRule
- TurnEvaluationResult
- BustResult

Responsibilities:
- validate throws
- calculate score impact
- enforce bust rules
- enforce in/out rules
- determine leg or match completion

The Domain layer must not depend on UI, Dapper, SQLite, or Blazor.

### Darts.Application
Contains use cases and orchestration.

Examples:
- create player profile
- start match
- register throw
- remove last throw
- commit turn
- undo turn
- load history
- compute checkout suggestions

Responsibilities:
- orchestrate domain objects
- coordinate persistence via interfaces
- expose clear methods for UI usage
- keep state transitions explicit

The Application layer may depend on Domain, but not on Blazor or direct SQL.

### Darts.Infrastructure
Contains technical persistence and external concerns.

Responsibilities:
- SQLite connection handling
- Dapper-based repositories
- SQL statements
- data mapping
- settings storage
- match history storage

Constraints:
- keep SQL explicit and debuggable
- prefer simple repository classes over generic abstraction frameworks
- no hidden ORM behavior
- no EF Core

### Darts.Web
Contains the Blazor UI.

Responsibilities:
- player management views
- match setup views
- active match scoring screen
- match summary screen
- history and statistics views later

Constraints:
- keep Razor components thin
- no business rules in components
- no SQL access in components
- delegate to Application services

## Suggested domain model
The design should support throw-based scoring from the start.

Suggested concepts:
- Throw: one dart thrown at a board target
- Turn: up to 3 throws by one player
- Leg: current score state and turn sequence
- Match: players, rules, current leg, completed legs, summary
- Rule configuration: starting score, in rule, out rule, legs/sets later

Important:
The model should be extensible for future rule variants without introducing unnecessary complexity in Phase 1.

## Persistence requirements
Use local persistence only.

Persist at least:
- player profiles
- active match state if needed
- completed match history
- app settings

Use:
- SQLite
- Dapper
- explicit SQL statements

Prefer:
- small repository classes with focused methods
- clear DTOs for persistence
- explicit mapping between persistence models and domain/application models

Avoid:
- generic repositories
- hidden change tracking
- overly abstract data layers

## UI/UX requirements
This is a laptop-first application.

Important UX principles:
- current player must be highly visible
- remaining score must be highly visible
- the current turn must show up to 3 selected throws clearly
- score entry must be fast and require little thinking
- undo actions must be obvious
- match setup should be simple and quick
- visual clutter should be avoided

The dartboard interaction should feel practical, not decorative.

## Coding guidelines
- Use C#
- Avoid `var` where the type is not obvious
- Prefer explicit and readable code
- Keep classes focused
- Keep methods small where reasonable
- Favor clarity over cleverness
- Use English for comments
- Use English for logs
- Do not invent unsupported behavior
- State assumptions explicitly when something is uncertain

## Testing guidelines
Use XUnit for Domain and Application tests.

Highest test priority:
1. Throw scoring
2. Turn total calculation
3. Bust behavior
4. Win detection
5. In/Out rule validation
6. Turn rotation
7. Undo behavior
8. Match transitions

Testing philosophy:
- Most rule tests belong in Domain tests
- Application tests verify orchestration and persistence interaction
- UI tests should be minimal and only cover critical interaction paths

## Output expectations for generated code
When generating code:
- provide production-like structure
- do not keep everything in a single file
- include the most important types fully
- include tests for critical business rules
- keep the UI thin
- keep SQL explicit
- explain assumptions briefly
- flag uncertainty instead of inventing missing rules