# Testing with xUnit Skill

## Purpose
Use this skill when adding or improving automated tests for C# code.

## Project Preferences
- Use xUnit.
- Prefer deterministic tests.
- Avoid flaky timing-based tests.
- Prefer explicit arrangement over clever test helpers.
- Comments in tests should be in English if used at all.

## Testing Principles
- Focus test effort on risky logic.
- Prefer many cheap unit tests and fewer targeted integration tests.
- Test behavior, not implementation details.
- Keep tests readable enough that failures are easy to diagnose.

## Test Structure
Preferred structure:
- Arrange
- Act
- Assert

Use descriptive test names, for example:
- `CalculateTotal_ShouldReturnZero_WhenBasketIsEmpty`
- `CreateOrder_ShouldThrow_WhenCustomerIdIsMissing`

## Unit Test Guidance
A unit test should usually:
- isolate the relevant behavior
- control external dependencies with fakes/mocks/stubs where necessary
- assert one clear outcome

Prefer unit tests for:
- domain rules
- pure calculations
- validation logic
- mapping logic with meaningful behavior
- branching logic

## Integration Test Guidance
Use integration tests when verifying:
- database interaction
- HTTP pipeline behavior
- serialization
- dependency wiring
- repository/query correctness

Keep integration tests:
- scoped
- stable
- parallelizable where possible

## Mocking Guidance
- Mock only where the dependency is not part of the behavior under test.
- Avoid excessive mocking that makes tests brittle.
- Prefer simple fakes when that improves readability.

## Assertions
- Assert the most important behavior first.
- Avoid over-asserting unrelated details.
- For collections, verify meaningful outcomes rather than entire object graphs unless necessary.

## Edge Cases to Consider
When generating tests, look for:
- null / empty input
- boundary values
- duplicate processing
- idempotency
- error propagation
- cancellation behavior
- invalid state transitions

## Output Style for AI Assistance
When generating tests:
- include realistic test names
- keep setup compact
- avoid magic values without meaning
- prefer explicit types where it improves clarity
- mention gaps if behavior is ambiguous
