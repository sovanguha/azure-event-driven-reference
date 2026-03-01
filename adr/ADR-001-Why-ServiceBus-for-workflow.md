# ADR-001: Choose Azure Service Bus for Workflow Messaging

## Context
Order processing requires reliable workflow execution with retries, DLQ, and ordering options.

## Options
1. Kafka for workflow
2. Azure Service Bus for workflow

## Decision
Use Azure Service Bus Topics + Subscriptions.

## Rationale
- broker-managed retries and DLQ
- operational clarity for workflow failures
- sessions for ordering when needed
- lower operational burden for workflow patterns

## Trade-offs
- not optimized for high-volume streaming analytics
- replay/backfill is not as natural as Kafka

## Status
Accepted