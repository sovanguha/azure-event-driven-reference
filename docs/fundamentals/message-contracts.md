# Message Contracts

This document defines the message contract standards used in this event-driven reference architecture.

The objective is to ensure:
- stable integration boundaries
- safe evolution over time
- predictable processing behavior
- reduced production incidents from breaking changes

---

## 1) Message Types: Event vs Command

### Event
- Represents something that **already happened**
- Past-tense naming is recommended
- Multiple consumers may subscribe

Examples:
- `OrderCreated`
- `PaymentCaptured`
- `ShipmentDispatched`

### Command
- Represents a request to **do something**
- Imperative naming is recommended
- Typically a single consumer handles it

Examples:
- `CreateOrder`
- `CapturePayment`
- `GenerateInvoice`

Guideline:
> Use **commands** for workflow initiation and **events** for state publication.

---

## 2) Envelope Structure (Recommended)

Messages should include an envelope with metadata for routing, tracing, and versioning.

Minimum recommended fields:

- `messageId` (string)  
  Unique stable identifier. Used for idempotency/dedup.
- `correlationId` (string)  
  End-to-end trace across services.
- `causationId` (string, optional)  
  Links a message to the message that triggered it.
- `messageType` (string)  
  Event/command name (e.g., `OrderCreated`).
- `schemaVersion` (int or string)  
  For backward compatibility.
- `createdAtUtc` (datetime)  
  Supports SLA/latency monitoring.
- `producer` (string)  
  Service that emitted the message.
- `tenantId` / `partitionKey` (optional)  
  Supports multi-tenant processing and ordering constraints.

---

## 3) Payload Guidelines

### Keep Payloads Small
- Avoid very large payloads in Service Bus messages.
- If payload is large:
  - store in Blob Storage
  - include a secure reference (URL + token pattern)

### Prefer Explicit Fields Over Ambiguity
- Use strongly named fields
- Avoid overloading “data” fields without schema

---

## 4) Versioning Strategy

Versioning is mandatory for safe evolution.

### Backward-compatible changes (safe)
- Adding optional fields
- Adding new event types
- Increasing validation tolerance

### Breaking changes (avoid)
- Renaming or removing fields
- Changing field meaning
- Changing data type

If breaking change is unavoidable:
- publish new message type (preferred), or
- increment major version and support both versions temporarily

Guideline:
> Consumers should be tolerant. Producers should be conservative.

---

## 5) Naming Conventions

- Use PascalCase for `messageType` names (`OrderCreated`)
- Avoid environment-specific naming
- Keep names domain-focused, not technical

Good:
- `PaymentFailed`

Avoid:
- `PaymentServiceFailureEventV2`

---

## 6) Ordering & Partitioning

If message ordering is required:
- Define a stable key (e.g., `orderId`)
- Use Service Bus sessions or partitioning logic

Trade-off:
- strict ordering reduces parallelism

Guideline:
> Only enforce ordering when it is truly required by business correctness.

---

## 7) Idempotency Contract

Idempotency is required because delivery is typically **at-least-once**.

Rules:
- `messageId` must be unique and stable
- Consumers must store processed messageIds (TTL-based)
- Processing should be safe to replay

---

## 8) Schema Validation

Consumers should validate:
- required envelope fields
- schemaVersion compatibility
- payload constraints (basic checks)

Errors:
- invalid schema → DLQ (not retry)
- transient dependency failure → retry

---

## 9) Contract Governance (Practical)

Recommended approach:
- maintain message schemas in `/contracts`
- document expected fields and versions
- review changes during design reviews
- treat message contracts as API contracts

---

## Summary

Message contracts are the backbone of event-driven reliability.
A stable contract prevents integration failures, reduces incident rates, and enables systems to evolve safely over time.