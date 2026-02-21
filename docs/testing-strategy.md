# Testing Strategy

This document describes a testing strategy for an Azure Service Bus based
event-driven system, focusing on the areas that most commonly fail in production:

- retries and transient failures
- dead-letter handling
- idempotency and duplicates
- message contract evolution
- scaling behavior and back-pressure
- observability correctness

---

## 1) Testing Goals

- Verify correctness under normal conditions
- Validate behavior under failure and retries
- Ensure safety under duplicate delivery
- Confirm schema changes do not break consumers
- Ensure metrics/logging allow fast diagnosis

---

## 2) Unit Tests (Fast, High Volume)

### What to unit test
- message validation logic
- handler behavior for different message types
- retry decision logic (transient vs non-transient classification)
- idempotency checks (already processed vs new)
- mapping and transformation logic
- error categorization (DLQ vs retry)

Guideline:
> If a failure decision is made in code, it must be unit-tested.

---

## 3) Integration Tests (Real Dependencies)

### What to test
- publishing messages to Service Bus
- consuming messages with peek-lock behavior
- completing messages after successful processing
- lock renewal (if applicable)
- idempotency store behavior (if DB is involved)

Approach:
- use a dedicated test namespace/queue
- keep tests deterministic and isolated
- clean up queues between runs where feasible

---

## 4) Contract Tests (Message Schema Governance)

Contract tests are critical in event-driven systems.

### What to test
- consumer can process N-1 version messages (backward compatibility)
- consumer rejects invalid schema and sends to DLQ
- producer publishes with required envelope fields
- schemaVersion rules enforced

Recommended:
- maintain schema files in `/contracts`
- validate schema changes in CI pipeline

---

## 5) Failure Injection Tests (Most Valuable)

### Simulate transient failures
Examples:
- force dependency timeouts
- simulate DB throttling
- simulate external API 5xx responses

Expected outcome:
- consumer retries with backoff
- message is not lost
- system recovers automatically

### Simulate persistent failures
Examples:
- invalid payload
- unsupported schemaVersion
- business rule failure

Expected outcome:
- message is sent to DLQ
- alert triggers
- logs include messageId and correlationId

---

## 6) Idempotency Tests (Duplicate Delivery)

Design assumption: at-least-once delivery

Test cases:
- same message delivered twice
- consumer crash mid-processing, message redelivered
- retries cause reprocessing attempt

Expected outcome:
- final state is correct
- no duplicate side effects
- processing is safe to replay

---

## 7) Load & Scaling Tests (Controlled)

### What to validate
- consumers scale horizontally (manual or autoscaling)
- backlog drains within SLA
- downstream systems not overwhelmed
- system remains stable (no cascading failures)

Metrics to observe during load:
- backlog depth
- p95 processing latency
- failure rate
- CPU/memory per consumer
- DLQ growth

---

## 8) Observability Tests (Often Forgotten)

Validate observability correctness:
- correlationId propagates end-to-end
- messageId appears in logs
- traces show dependencies
- metrics dashboards show expected signals

Run a test scenario and verify:
- you can answer “what happened and why” from logs/metrics alone

---

## 9) CI/CD Test Stages (Practical Pipeline)

Recommended pipeline structure:
1. Lint / build
2. Unit tests
3. Contract/schema validation
4. Integration tests (optional on PR; required on merge)
5. Security checks (secrets scanning, dependency scanning)
6. Deploy to test environment
7. Smoke tests (publish + consume flow)

---

## 10) Release Readiness Checklist

Before releasing changes:
- schema changes are backward compatible
- DLQ alerts configured
- idempotency tested
- replay/runbook updated
- rollback path defined

---

## Summary

Event-driven systems fail in predictable ways:
- retries
- duplicates
- schema evolution
- operational visibility

A strong testing strategy focuses on these failure modes,
not just on happy-path correctness.