# ADR-002: Choose Kafka for Event Streaming

## Context
Business events must be available for analytics, replay, and multiple independent consumers.

## Decision
Use Kafka topics as immutable event streams.

## Rationale
- high-throughput ingestion and fan-out
- consumer groups track offsets independently
- replay/backfills are natural via offset reset
- strong ecosystem for analytics integration

## Trade-offs
- higher operational complexity
- DLQ patterns must be implemented at application level

## Status
Accepted