# Failure Handling

This document explains how failures are handled in the event-driven system, with a focus on:
- preventing message loss
- isolating failures
- enabling safe retries
- supporting operational debugging

---

## Failure Types

### 1) Transient Failures
Examples:
- temporary network issues
- downstream service timeout
- temporary database throttling
- dependency unavailable briefly

Strategy:
- Retry with backoff
- Preserve message for reprocessing

### 2) Persistent Failures (Poison Messages)
Examples:
- schema mismatch / invalid payload
- business rule violation that will never succeed
- missing required reference data

Strategy:
- Move to Dead-Letter Queue (DLQ)
- Alert and investigate

### 3) Partial Processing / Crash Mid-Work
Example:
- Processor crashes after writing to DB but before completing message

Strategy:
- Use idempotency or an outbox pattern so reprocessing does not duplicate effects

---

## At-Least-Once Delivery (Reality)

Most enterprise messaging systems provide:
- **at-least-once** delivery

This means duplicates can occur. Therefore:
- Consumers must be **idempotent**

---

## Idempotency Strategy

Goal:
- Ensure processing a message multiple times produces the same outcome.

Common approaches:
1) **Idempotency key table**
   - Store `messageId` and processing status
   - If messageId already processed → skip
2) **Upsert-based processing**
   - Use natural keys and upsert semantics
3) **Outbox pattern**
   - Persist “work to do” transactionally, then publish reliably

Minimum recommended:
- Maintain a processed-message store with TTL.

---

## Retry Strategy

### Principles
- Retry only if the failure is likely transient.
- Use exponential backoff to avoid thundering herd.
- Cap retries to avoid infinite loops.

### Practical approach
- For transient failures:
  - attempt retry N times
  - if exceeded → DLQ

---

## Dead-Letter Queue (DLQ)

### What goes to DLQ?
- Messages that fail validation
- Messages exceeding max delivery count
- Messages that cannot be processed due to non-transient errors

### Operational expectations
- DLQ is not “bad”; it is a **safety mechanism**.
- DLQ must trigger alerts and a workflow:
  1) Inspect message
  2) Determine root cause
  3) Fix issue
  4) Reprocess safely (if appropriate)

---

## Message Locking & Completion

Service Bus typically uses:
- Peek-lock semantics

Flow:
1) Receive message (locked)
2) Process
3) Complete message
If processing fails or lock expires:
- message becomes available again

Key risk:
- lock duration too short for processing time

Mitigation:
- Keep processing bounded
- Renew lock if required
- Split large work into smaller steps

---

## Validation & Schema Evolution

Common failure cause: schema changes.

Mitigation:
- Include `schemaVersion`
- Validate early
- Support backward-compatible changes where possible

---

## Observability for Failures

Minimum telemetry to include:
- correlationId
- messageId
- eventType
- processing latency
- retry count
- exception category

Alerts:
- DLQ count > threshold
- backlog depth increasing
- processor error rate spikes
- processing latency degradation

---

## Summary

Failure handling is designed around:
- at-least-once delivery
- idempotent consumers
- controlled retries
- DLQ for isolation
- operational workflows for recovery

The goal is not to avoid failures, but to ensure failures are contained and recoverable.