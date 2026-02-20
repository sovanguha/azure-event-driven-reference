# Observability

This document describes observability practices for the event-driven architecture.

The goal is to ensure:
- fast detection of issues
- low MTTR (mean time to recovery)
- confidence in deployments
- clear visibility into system behavior under load

Observability is treated as a first-class architectural concern.

---

## 1) What We Observe

### Signals
- Logs (contextual events)
- Metrics (numerical health indicators)
- Traces (end-to-end request and message flow)

A system is observable when:
> you can explain “what happened” and “why” during incidents.

---

## 2) Correlation Strategy

Every message should carry:
- `correlationId`
- `messageId`
- `messageType`

API requests should:
- generate or accept a correlationId
- propagate it to Service Bus messages

This enables:
- tracing from API → Service Bus → Processor → dependencies

---

## 3) Logging Guidelines

### Use Structured Logging
Log fields, not just strings.

Minimum log fields:
- correlationId
- messageId
- messageType
- consumer name
- processing status (started/succeeded/failed)
- latency
- retryCount (if available)

Avoid:
- logging sensitive payload data
- excessive verbose logs in hot paths

---

## 4) Metrics to Track

### Messaging Metrics
- Queue/Subscription backlog depth
- Incoming message rate
- Processed message rate
- DLQ count
- Retry counts (if tracked)

### Consumer Metrics
- Processing latency (p50/p95/p99)
- Failure rate
- Throughput per instance
- CPU/memory saturation
- Concurrency level

### Dependency Metrics
- Downstream latency
- Throttling rate (e.g., DB 429s)
- Timeout frequency

---

## 5) Alerts (Suggested)

Alerts should be actionable. Avoid noise.

Recommended alerts:
- DLQ count > threshold (e.g., >0 for critical flows)
- Backlog depth increasing for sustained period
- Processing latency above SLA
- Consumer failure rate spike
- Dependency throttling spikes

Example alert interpretation:
- DLQ increase = investigate message validity or code bug
- Backlog growth = scale consumers or reduce downstream bottlenecks

---

## 6) Dashboards (Practical)

A useful dashboard answers:
- Is the system healthy right now?
- Is it getting worse?
- Where is the bottleneck?

Recommended dashboard sections:
1. Ingestion rate vs processing rate
2. Backlog depth trend
3. DLQ trend
4. Consumer latency percentiles
5. Dependency health

---

## 7) Deployment Observability

During deployments track:
- error rate changes
- latency shifts
- DLQ spikes
- backlog increase

If metrics degrade:
- rollback quickly (avoid debate)
- investigate offline

---

## 8) Incident Response Workflow

When an alert triggers:
1. Identify scope (which queue/subscription)
2. Check DLQ first
3. Check processing latency & backlog trend
4. Check recent deployments
5. Identify dependency issues (DB, external API)
6. Apply mitigation:
   - scale consumers
   - pause ingestion (if possible)
   - reroute traffic
   - rollback

---

## 9) Reducing MTTR

To reduce recovery time:
- keep logs structured and searchable
- ensure correlation IDs exist everywhere
- document DLQ reprocessing steps
- run failure drills periodically

---

## Summary

Observability is the difference between a system that works in dev
and a system that can be trusted in production.

This architecture prioritizes correlation, actionable metrics, and clear operational workflows to keep MTTR low and confidence high.