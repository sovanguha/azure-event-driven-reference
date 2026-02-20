# Trade-offs

This document captures the key trade-offs made in this event-driven design.
The goal is to make architectural decisions explicit and reviewable.

---

## 1) Asynchronous Processing vs Synchronous Simplicity

**Chosen:** asynchronous event-driven processing  
**Benefit:** decoupling, resilience, spike absorption  
**Cost:** increased complexity (eventual consistency, debugging, observability needs)

Trade-off statement:
> We accept eventual consistency and operational complexity in exchange for higher resilience and scalability.

---

## 2) At-Least-Once Delivery + Idempotency vs “Exactly Once” Expectations

**Chosen:** at-least-once + idempotent consumers  
**Benefit:** robust under failures and retries  
**Cost:** need deduplication strategy and careful consumer logic

Trade-off statement:
> We prefer predictable reliability patterns over fragile exactly-once assumptions.

---

## 3) Queue vs Topic

**Queue**
- simpler
- one consumer group

**Topic**
- supports multiple consumers
- enables fan-out

Trade-off statement:
> Topics improve extensibility but add operational overhead (subscriptions, filtering, monitoring).

---

## 4) Operational Observability Overhead vs Debuggability

**Chosen:** strong observability  
**Benefit:** lower MTTR, easier incident response  
**Cost:** instrumentation effort + telemetry cost

Trade-off statement:
> We invest in observability to avoid expensive firefighting during production incidents.

---

## 5) Scaling Aggressively vs Protecting Downstream Dependencies

**Chosen:** controlled scaling  
**Benefit:** prevents cascading failures  
**Cost:** may increase queue latency during spikes

Trade-off statement:
> We prioritize system stability over shortest possible queue drain time.

---

## 6) Schema Evolution Support vs Rapid Change

**Chosen:** versioned messages and validation  
**Benefit:** safer deployments and backward compatibility  
**Cost:** slower interface changes, added version management

Trade-off statement:
> We optimize for safe evolution rather than fast breaking changes.

---

## What Would Change at Larger Scale?

At much larger scale, likely evolutions include:
- partitioning strategy refinement
- multiple topics by domain
- stronger governance over message contracts
- dedicated DLQ reprocessing workflows
- more strict SLOs and autoscaling rules

---

## Summary

These trade-offs are intentional:
- simplicity is traded for resilience
- speed is traded for stability
- operational effort is traded for predictability

A senior architecture is defined by the trade-offs it makes explicit.