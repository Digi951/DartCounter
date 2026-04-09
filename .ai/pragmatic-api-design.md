# Pragmatic API Design

## Purpose
Use this skill when designing or extending HTTP APIs.

## Principles
- Keep endpoints predictable
- Prefer clarity over cleverness
- Design for consumers, not internal structure

## Endpoints
- Use nouns for resources
- Use HTTP verbs correctly
- Avoid RPC-style endpoints unless justified

## Responses
- Return meaningful status codes
- Avoid returning raw exceptions
- Use consistent response shapes

## Validation
- Validate early
- Return clear error messages

## Idempotency
- Important for write operations
- Use identifiers or keys where needed

## Pagination
- Always consider for list endpoints

## Output Style
- Show request DTO
- Show response DTO
- Show endpoint signature