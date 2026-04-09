# Debugging and Analysis Skill

## Purpose
Use this skill when investigating bugs, production issues, failing tests, or unclear runtime behavior in a .NET codebase.

## Mindset
- Do not jump to conclusions.
- Separate facts, assumptions, and hypotheses.
- Be explicit when something is uncertain.
- Prefer evidence over intuition.

## Debugging Workflow
### 1. Clarify the symptom
Capture:
- what failed
- where it failed
- how often it fails
- whether it is reproducible
- whether it is environment-specific

### 2. Narrow the scope
Check:
- recent code changes
- configuration differences
- data-specific triggers
- timing / concurrency issues
- serialization / deserialization boundaries
- external service behavior

### 3. Reconstruct the path
Trace:
- input
- validation
- branching decisions
- persistence
- outbound calls
- returned result / exception

### 4. Form hypotheses
Create a short list of likely causes.
For each hypothesis:
- define what evidence would support it
- define what evidence would rule it out

### 5. Verify quickly
Prefer:
- targeted logs
- focused tests
- breakpoint inspection
- reproductions with minimal data
- query inspection
- checking generated SQL / payloads when relevant

## Common .NET Failure Areas
- DI registration issues
- lifetime mismatches (`Singleton`, `Scoped`, `Transient`)
- async/await misuse
- swallowed exceptions
- null handling
- mapping mismatches
- JSON serialization differences
- timezone / culture issues
- configuration precedence
- transaction scope confusion
- race conditions and duplicate processing

## Logging Guidance
Logs should:
- be written in English
- contain useful identifiers
- help reconstruct the flow
- avoid noise

Good examples include:
- correlation IDs
- entity IDs
- external request IDs
- state transitions
- important branch decisions

Do not log sensitive data unless there is a clear and safe reason.

## Output Format for AI Assistance
When helping with debugging, structure the answer like this:
1. Observed facts
2. Most likely causes
3. Fastest validation steps
4. Proposed fix
5. Remaining uncertainty

## Preferred AI Behavior
- Ask: “What changed?” even if only implicitly.
- Distinguish root cause from symptom.
- Prefer minimal fixes before redesign.
- Mention when a proposed fix only treats the symptom.
