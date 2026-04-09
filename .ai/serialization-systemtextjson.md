# System.Text.Json Guidelines

## Purpose
Use this skill when working with JSON serialization/deserialization.

## Preferences
- Use System.Text.Json (not Newtonsoft.Json unless explicitly required).
- Be explicit about naming policies.
- Avoid magic converters unless necessary.

## Configuration
- Prefer explicit options setup:
  - PropertyNamingPolicy
  - DefaultIgnoreCondition
  - Converters if needed

## DTO Design
- Keep DTOs simple.
- Avoid behavior in DTOs.
- Use clear property names.

## Common Pitfalls
- Case sensitivity issues
- Missing constructors
- Nullable handling
- Enum serialization

## Debugging
- Log raw JSON when debugging issues
- Validate against expected schema