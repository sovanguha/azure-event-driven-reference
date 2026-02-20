# Architecture Overview

This document describes a production-oriented **Azure event-driven reference architecture** and the reasoning behind key design choices.

The primary goal is to build a system that is:
- **Resilient** to partial failures
- **Scalable** under variable load
- **Secure** by default
- **Observable** in production
- **Cost-aware** and operationally manageable

---

## Problem Context

We need to support a workflow where:
1. A client/API submits a request.
2. The system publishes an event (or command) for asynchronous processing.
3. Background processors consume messages and execute business logic.
4. Failures are handled without losing messages.
5. The system scales based on demand.

---

## High-Level Components

### 1) API Layer (Publisher)
Responsibilities:
- Validates incoming requests.
- Applies authorization.
- Generates an event/command message.
- Publishes to Azure Service Bus.

Key principle:
- The API should remain **fast and reliable** by offloading heavy work to async processing.

### 2) Message Backbone (Azure Service Bus)
Responsibilities:
- Buffers workload spikes.
- Decouples producer and consumer.
- Enables retry and dead-lettering.
- Provides ordering guarantees when required (with sessions).

Choice rationale:
- Service Bus is well-suited for **enterprise workflows** that require reliability, DLQ, and control.

### 3) Processor / Worker (Consumer)
Responsibilities:
- Consumes messages from Service Bus.
- Applies business logic.
- Ensures **idempotency**.
- Emits telemetry (logs/metrics/traces).
- Handles errors with retry and DLQ behavior.

### 4) Storage (Optional, depending on scenario)
Used for:
- Idempotency records / deduplication keys
- Outbox records
- Processing state

A database is not required for “hello world” but is required for real reliability patterns.

### 5) Observability & Monitoring
- Application Insights for tracing and dependency calls
- Structured logging with correlation IDs
- Alerts on DLQ, backlog, processing failures, latency

---

## Core Message Flow

1. Client calls API.
2. API creates a message with:
   - `messageId` (for idempotency)
   - `correlationId` (for end-to-end tracing)
   - `eventType`
   - `payload`
3. API publishes to Service Bus queue/topic.
4. Processor consumes message.
5. Processor:
   - validates schema/version
   - checks idempotency
   - processes business logic
   - completes message
6. On failure:
   - transient errors → retry
   - repeated failures → DLQ

---

## Message Design Guidelines

A message should include:
- `messageId`: stable unique identifier (idempotency key)
- `correlationId`: trace across API → Service Bus → Processor
- `createdAtUtc`: for SLA/latency checks
- `schemaVersion`: for safe evolution
- `eventType`: for routing and handling

Avoid:
- Very large payloads (store in Blob + use reference if needed)
- Implicit contracts without versioning

---

## Security Model

- Use **Managed Identity** for service-to-service access where possible.
- Apply least-privilege RBAC for Service Bus permissions:
  - API needs `Send`
  - Processor needs `Listen`
- Protect secrets (if any) in **Key Vault**.
- Ensure network controls as required (private endpoints / VNet integration depending on environment).

---

## Reliability Principles

- Assume processors will crash mid-work.
- Assume duplicate deliveries can happen.
- Ensure processing is **idempotent**.
- Prefer **at-least-once** delivery + idempotency over fragile exactly-once expectations.

---

## When to Use Queue vs Topic

### Queue
- Single consumer group (competing consumers)
- Simple workflow

### Topic + Subscriptions
- Multiple independent consumers
- Different downstream services need the same event

---

## Summary

This architecture intentionally prioritizes:
- Decoupling (async boundaries)
- Failure isolation (DLQ, retries)
- Operational clarity (observability)
- Security (identity-first)
- Scalability (horizontal processors)

It is designed to reflect how event-driven systems behave in production under stress.