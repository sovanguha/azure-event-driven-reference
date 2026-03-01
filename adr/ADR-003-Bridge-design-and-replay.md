# ADR-003: Introduce a Bridge (Service Bus -> Kafka)

## Context
Workflow services should not directly publish to Kafka to avoid coupling and duplicate governance paths.

## Decision
Create a dedicated Bridge service that:
- consumes selected workflow events from Service Bus
- validates schemaVersion
- publishes to Kafka topics
- implements its own retry and DLQ policy

## Rationale
- centralized streaming contract governance
- isolates workflow domain from streaming concerns
- enables controlled replay to Kafka without impacting workflow

## Trade-offs
- additional component to run and monitor
- bridge must be highly reliable and observable

## Status
Accepted