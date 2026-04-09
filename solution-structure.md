# Darts Score App Initial Solution Structure

## Assumptions

- Phase 1 targets a single ongoing X01 leg per match, with 501 as the first supported starting score.
- A match can start with 1 to 4 players, but the initial implementation will support one leg and one winner flow before adding legs and sets.
- The desktop-first requirement means the main scoring screen should be optimized for laptop resolutions and mouse input.
- The SVG dartboard is an input component only. It maps clicks to board targets and does not evaluate rules.
- Persistence will store both active match state and completed match history so the app can resume interrupted games later.

## Open Questions

- Should the MVP support multiple concurrent active matches, or only a single resumable active match?
- Should player statistics be derived later from historical throws, or should some aggregates be stored directly from the beginning?
- Should undo of the last committed turn remain available after the match is closed and reloaded?
- Should the initial match aggregate be named `Match` even though Phase 1 only uses a single leg, or should the root be `GameSession` until legs and sets are added?

## 1. Proposed Solution And Project Structure

Recommended solution layout:

- `Darts.sln`
- `src/Darts.Domain`
- `src/Darts.Application`
- `src/Darts.Infrastructure`
- `src/Darts.Web`
- `tests/Darts.Domain.Tests`
- `tests/Darts.Application.Tests`
- `tests/Darts.Infrastructure.Tests` later when repository behavior becomes non-trivial

Project dependency direction:

- `Darts.Domain`: no project references
- `Darts.Application` -> `Darts.Domain`
- `Darts.Infrastructure` -> `Darts.Application`, `Darts.Domain`
- `Darts.Web` -> `Darts.Application`, `Darts.Infrastructure`
- `Darts.Domain.Tests` -> `Darts.Domain`
- `Darts.Application.Tests` -> `Darts.Application`, `Darts.Domain`

Why this structure:

- It keeps the rules engine isolated and highly testable.
- It allows Dapper and SQLite concerns to stay fully outside the business model.
- It keeps Blazor components thin and focused on interaction and rendering.
- It avoids unnecessary extra layers such as shared kernel packages or generic repository frameworks in Phase 1.

## 2. Most Important Domain Entities And Value Objects

### Entities

#### `PlayerProfile`
- Identity and reusable player data.
- Fields:
  - `PlayerProfileId Id`
  - `string DisplayName`
  - `DateTime CreatedUtc`
  - `bool IsArchived`

#### `Match`
- Root aggregate for a playable match.
- Holds players, rule configuration, current state, turn history, and winner state.
- Fields:
  - `MatchId Id`
  - `IReadOnlyList<MatchPlayer> Players`
  - `GameRules Rules`
  - `MatchStatus Status`
  - `PlayerOrder CurrentPlayerOrder`
  - `Leg CurrentLeg`
  - `IReadOnlyList<CommittedTurn> TurnHistory`
  - `PlayerPosition? Winner`
  - `DateTime StartedUtc`
  - `DateTime? FinishedUtc`

#### `Leg`
- Encapsulates current per-player scores and the active turn buffer.
- Fields:
  - `LegNumber Number`
  - `IReadOnlyList<PlayerLegState> PlayerStates`
  - `CurrentTurn CurrentTurn`

### Supporting Entities

#### `MatchPlayer`
- Immutable player slot inside a match.
- Fields:
  - `PlayerPosition Position`
  - `PlayerProfileId PlayerProfileId`
  - `string DisplayNameSnapshot`

#### `PlayerLegState`
- Mutable score state for one player within the current leg.
- Fields:
  - `PlayerPosition Position`
  - `Score RemainingScore`
  - `bool HasMetInRule`

#### `CurrentTurn`
- Uncommitted throws for the active player.
- Fields:
  - `PlayerPosition Player`
  - `Score StartingScore`
  - `IReadOnlyList<DartThrow> Throws`

#### `CommittedTurn`
- Immutable record of a resolved turn used for history and undo.
- Fields:
  - `TurnNumber Number`
  - `PlayerPosition Player`
  - `Score StartingScore`
  - `IReadOnlyList<DartThrow> Throws`
  - `TurnResolution Resolution`
  - `Score EndingScore`
  - `DateTime CommittedUtc`

### Value Objects

#### `DartThrow`
- One dart thrown at one board target.
- Fields:
  - `BoardTarget Target`
  - `ThrowScore Score`

#### `BoardTarget`
- Domain representation of the clicked field.
- Suggested shape:
  - `BoardArea Area`
  - `int? SegmentNumber`
- Examples:
  - `Single(20)`
  - `Double(16)`
  - `Triple(19)`
  - `OuterBull`
  - `Bull`
  - `Miss`

#### `ThrowScore`
- Numeric score of a single throw.
- Fields:
  - `int Value`
- Derived from `BoardTarget`, not entered directly by the UI.

#### `Score`
- Strong value object around remaining or starting score.
- Fields:
  - `int Value`
- Validation:
  - non-negative

#### `GameRules`
- Immutable rules configuration.
- Fields:
  - `StartingScore StartingScore`
  - `InRule InRule`
  - `OutRule OutRule`

#### `StartingScore`
- Initially supports `301`, `501`, `701`, but Phase 1 can validate to `501` only at the application level.

#### `InRule`
- Enum or small value object.
- Values:
  - `SingleIn`
  - `DoubleIn`
  - `MasterIn`

#### `OutRule`
- Enum or small value object.
- Values:
  - `StraightOut`
  - `DoubleOut`
  - `MasterOut`

#### `TurnResolution`
- Result of committed turn evaluation.
- Values:
  - `Completed`
  - `Bust`
  - `WonLeg`

#### `PlayerPosition`
- Value object or enum for seat order `One` to `Four`.

#### Identifier Value Objects
- `PlayerProfileId`
- `MatchId`

Using typed identifiers is worthwhile here because they make Dapper mapping explicit and prevent accidental mixing of IDs.

## 3. Main Application Services

Keep these as focused use-case services, not a large god service.

### `PlayerProfileService`
- Create player profile
- Rename player profile
- Archive player profile
- List selectable player profiles

### `MatchSetupService`
- Create a new match from selected players and rules
- Validate supported player count
- Validate supported Phase 1 rule combination
- Persist initial active match

### `MatchPlayService`
- Load active match
- Register one throw into the current turn
- Remove the last uncommitted throw
- Commit current turn
- Undo last committed turn
- Return a UI-friendly match state DTO after each action

### `MatchQueryService`
- Get active match details
- Get completed match summaries
- Get completed match detail by id

### `AppSettingsService`
- Load and save simple application settings
- Examples:
  - preferred starting score
  - preferred out rule
  - last selected players

### Optional Later `CheckoutSuggestionService`
- This belongs in Application because it is a use case over domain rules, but it is not required for Phase 1.

## 4. Layer Responsibilities

### Domain
- Model dart throws, turns, leg state, match state, and rules.
- Validate board targets and derive throw scores.
- Enforce in-rule and out-rule behavior.
- Evaluate busts.
- Determine winner state.
- Rotate turn order.
- Provide explicit domain methods such as:
  - `AddThrow`
  - `RemoveLastThrow`
  - `CommitTurn`
  - `UndoLastCommittedTurn`

Domain must not know:

- Blazor
- SVG details
- Dapper
- SQLite
- SQL
- persistence DTOs

### Application
- Define use cases and transaction boundaries.
- Load aggregates through repository interfaces.
- Call domain methods.
- Persist changed aggregates.
- Map domain state to response models used by the UI.
- Validate use-case level constraints not owned by the domain, such as unsupported Phase 1 options.

Application should own:

- service interfaces
- repository interfaces
- request and response DTOs
- orchestration

### Infrastructure
- SQLite database setup and migrations strategy
- Dapper connection factory
- repository implementations
- SQL commands and queries
- serialization strategy for active match state if needed
- settings storage

Infrastructure should stay simple:

- explicit SQL per repository
- concrete repositories
- no generic repository base needed unless repetition becomes real

### Web
- Render pages and components
- Capture user interactions
- Map dartboard clicks to application requests
- Show validation and match state
- Manage short-lived UI state such as selection, hover, dialogs, and confirmation prompts

Web must not:

- calculate bust logic
- calculate scores
- manipulate SQL
- reconstruct domain rules manually

## 5. Initial Folder Structure Inside Each Project

### `src/Darts.Domain`

```text
Darts.Domain/
  Players/
    PlayerProfile.cs
    PlayerProfileId.cs
  Matches/
    Match.cs
    MatchId.cs
    MatchPlayer.cs
    MatchStatus.cs
  Legs/
    Leg.cs
    PlayerLegState.cs
  Turns/
    CurrentTurn.cs
    CommittedTurn.cs
    TurnNumber.cs
    TurnResolution.cs
  Throws/
    DartThrow.cs
    BoardTarget.cs
    BoardArea.cs
    ThrowScore.cs
  Rules/
    GameRules.cs
    StartingScore.cs
    InRule.cs
    OutRule.cs
  Common/
    Score.cs
    PlayerPosition.cs
    DomainException.cs
```

Notes:

- Keep folders feature-oriented but still cleanly separated by concept.
- Do not create a separate `Interfaces` folder in Domain unless a true domain service emerges.

### `src/Darts.Application`

```text
Darts.Application/
  Abstractions/
    Persistence/
      IPlayerProfileRepository.cs
      IMatchRepository.cs
      IMatchHistoryRepository.cs
      IAppSettingsRepository.cs
    Time/
      IClock.cs
  Players/
    CreatePlayerProfile/
      CreatePlayerProfileCommand.cs
      CreatePlayerProfileResult.cs
      PlayerProfileService.cs
    GetPlayerProfiles/
      PlayerProfileListItem.cs
  Matches/
    StartMatch/
      StartMatchCommand.cs
      StartMatchResult.cs
      MatchSetupService.cs
    GetActiveMatch/
      ActiveMatchDto.cs
      MatchQueryService.cs
    RegisterThrow/
      RegisterThrowCommand.cs
    RemoveLastThrow/
      RemoveLastThrowCommand.cs
    CommitTurn/
      CommitTurnCommand.cs
    UndoLastTurn/
      UndoLastTurnCommand.cs
    MatchPlayService.cs
    MatchStateMapper.cs
  Settings/
    AppSettingsService.cs
    AppSettingsDto.cs
```

Notes:

- Keep commands and DTOs close to their use case.
- Avoid MediatR-style indirection unless the codebase later truly benefits from it.

### `src/Darts.Infrastructure`

```text
Darts.Infrastructure/
  Persistence/
    Sqlite/
      SqliteConnectionFactory.cs
      SqliteDatabaseInitializer.cs
      SqliteTypeHandlers.cs
    Repositories/
      PlayerProfileRepository.cs
      MatchRepository.cs
      MatchHistoryRepository.cs
      AppSettingsRepository.cs
    Queries/
      PlayerProfileSql.cs
      MatchSql.cs
      MatchHistorySql.cs
      AppSettingsSql.cs
    Mapping/
      PlayerProfileRecord.cs
      MatchHeaderRecord.cs
      MatchThrowRecord.cs
      MatchPlayerRecord.cs
  Time/
    SystemClock.cs
  DependencyInjection/
    ServiceCollectionExtensions.cs
```

Notes:

- For active match persistence, using normalized tables for match, players, turns, and throws is cleaner than storing the aggregate as one JSON blob.
- If that mapping proves too heavy for Phase 1 active state, a temporary JSON snapshot table is acceptable only for active matches, while completed history should still remain queryable.

### `src/Darts.Web`

```text
Darts.Web/
  Components/
    Layout/
    Dartboard/
      Dartboard.razor
      Dartboard.razor.css
      DartboardSegmentMap.cs
  Pages/
    Players/
      PlayerList.razor
    MatchSetup/
      MatchSetup.razor
    MatchPlay/
      MatchPlay.razor
      CurrentTurnPanel.razor
      ScoreboardPanel.razor
      MatchActionsPanel.razor
    History/
      MatchHistory.razor
  ViewModels/
    MatchPlayViewModel.cs
    MatchPlayerViewModel.cs
  Services/
    UiNotificationService.cs
  Program.cs
  appsettings.json
```

Notes:

- The dartboard component should emit a `BoardTarget`-like request model or a small web DTO, not raw coordinates.
- Keep the scoring page assembled from small components, but let a single page coordinate the flow.

### `tests/Darts.Domain.Tests`

```text
Darts.Domain.Tests/
  Throws/
    BoardTargetTests.cs
    DartThrowTests.cs
  Turns/
    CurrentTurnTests.cs
    MatchTurnCommitTests.cs
    MatchUndoTests.cs
  Rules/
    DoubleOutTests.cs
    BustRuleTests.cs
    WinnerDetectionTests.cs
```

### `tests/Darts.Application.Tests`

```text
Darts.Application.Tests/
  Matches/
    StartMatchTests.cs
    RegisterThrowTests.cs
    CommitTurnTests.cs
    UndoLastTurnTests.cs
  Players/
    CreatePlayerProfileTests.cs
```

## 6. First Implementation Steps In Correct Order

1. Create the solution and the four main projects plus the two initial test projects.
2. Add project references so dependencies only point inward toward Domain.
3. Implement the core value objects first:
   - `Score`
   - `BoardArea`
   - `BoardTarget`
   - `ThrowScore`
   - `DartThrow`
   - `StartingScore`
   - `InRule`
   - `OutRule`
4. Implement the smallest viable match model:
   - `PlayerProfileId`
   - `MatchId`
   - `MatchPlayer`
   - `PlayerLegState`
   - `CurrentTurn`
   - `CommittedTurn`
   - `GameRules`
   - `Match`
5. Add domain behavior for:
   - add throw to current turn
   - remove last throw
   - commit turn
   - bust evaluation
   - winner detection
   - turn rotation
   - undo last committed turn
6. Write and pass the core domain tests before adding application services.
7. Introduce application repository interfaces and the first use cases:
   - create player profile
   - start match
   - get active match
   - register throw
   - remove last throw
   - commit turn
   - undo last committed turn
8. Write application tests using in-memory test doubles for repositories.
9. Add Infrastructure:
   - SQLite connection factory
   - database initializer
   - concrete Dapper repositories
   - schema for players, matches, turns, throws, and settings
10. Wire dependency injection in `Darts.Web`.
11. Build the first thin UI flow:
   - player management page
   - match setup page
   - match play page without SVG board
12. Add the SVG dartboard component and map each clickable field to a board target request.
13. Replace any temporary throw entry UI with the dartboard as the main input path.
14. Add local resume/history screens once the active match loop is stable.

## 7. First XUnit Test Cases To Write

### Domain Tests

1. `BoardTarget_CreateDouble20_ReturnsScore40`
2. `BoardTarget_CreateOuterBull_ReturnsScore25`
3. `CurrentTurn_AddThrow_WhenLessThanThreeThrows_AddsThrow`
4. `CurrentTurn_AddThrow_WhenThreeThrowsAlreadyExist_ThrowsDomainException`
5. `CurrentTurn_RemoveLastThrow_WhenTurnHasThrows_RemovesMostRecentThrow`
6. `Match_CommitTurn_WhenScoreRemainsAboveZero_ReducesRemainingScore`
7. `Match_CommitTurn_WhenTurnWouldGoBelowZero_ResolvesAsBustAndRestoresStartingScore`
8. `Match_CommitTurn_WhenDoubleOutRequiredAndPlayerReachesZeroWithoutDouble_ResolvesAsBust`
9. `Match_CommitTurn_WhenDoubleOutRequiredAndPlayerFinishesOnDouble_WinsMatch`
10. `Match_CommitTurn_RotatesToNextPlayerAfterNonWinningValidTurn`
11. `Match_UndoLastCommittedTurn_RestoresPreviousScoresAndCurrentPlayer`
12. `Match_RegisterThrow_DoesNotApplyScoreUntilTurnIsCommitted`

### Application Tests

1. `StartMatch_WithTwoPlayers_CreatesActiveMatchWithStartingScore501`
2. `StartMatch_WithZeroPlayers_ReturnsValidationError`
3. `RegisterThrow_LoadsMatch_AddsThrow_PersistsMatch`
4. `RemoveLastThrow_WhenTurnHasThrows_PersistsUpdatedMatch`
5. `CommitTurn_WhenPlayerWins_PersistsFinishedMatchAndHistory`
6. `UndoLastTurn_WhenHistoryExists_PersistsRestoredMatch`
7. `CreatePlayerProfile_WithValidName_PersistsProfile`
8. `GetActiveMatch_WhenNoMatchExists_ReturnsEmptyResult`

## Recommended Simplicity Choices

- Keep `Match` as the aggregate root for Phase 1 even if there is only one active leg. This avoids renaming pain later.
- Keep enums for `InRule`, `OutRule`, `BoardArea`, and `MatchStatus` unless real polymorphism becomes necessary.
- Keep repositories concrete and scenario-specific.
- Prefer explicit result DTOs over generic result wrappers unless repeated patterns become obvious.
- Keep the SVG dartboard mapping table in the Web project.

## Suggested Initial Persistence Shape

Minimal schema direction:

- `player_profiles`
- `matches`
- `match_players`
- `match_turns`
- `match_throws`
- `app_settings`

Important persistence rule:

- Domain entities should not mirror database row classes directly.
- Infrastructure record types should map into domain objects explicitly.

## Final Recommendation

Start with a single strong aggregate around `Match`, backed by simple value objects for throws, scores, and rules. Build and test the rules engine first, then wrap it in small application services, then add SQLite repositories, and only then put the Blazor scoring UI on top. That sequence fits the notes exactly and gives the best chance of keeping gameplay behavior correct as the app grows.
