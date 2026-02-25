# Scaling Strategy

This document explains how the system scales under load while maintaining reliability and cost control.

The architecture assumes:
- traffic is bursty
- processing times vary
- downstream dependencies may throttle

---

## Scaling Goals

- Maintain throughput under spikes
- Keep processing latency within acceptable bounds
- Avoid overwhelming downstream services
- Keep cost proportional to demand

---

## Scaling Dimensions

### 1) Producer Scaling (API Layer)
- Typically scales using App Service / AKS horizontal scaling
- Must remain fast by offloading heavy work to async processing

Key metric:
- publish latency + API response time

---

### 2) Queue/Topic Scaling (Service Bus)
Service Bus provides buffering. Scaling focus is:
- throughput units / SKU sizing
- partitioning strategy (if applicable)
- topics/subscriptions if multiple consumers

Key metrics:
- queue depth
- incoming vs outgoing rate
- DLQ count

---

### 3) Consumer Scaling (Processor Layer)

This is where scaling usually matters most.

Approach:
- Multiple processor instances act as **competing consumers**
- Each instance pulls messages and processes independently

Scaling methods:
- Horizontal scaling by increasing replica count
- Event-driven autoscaling based on queue length (if running on AKS/KEDA)

Key metrics:
- backlog depth
- processing rate (messages/sec)
- average processing time
- failure rate

---

## Back-Pressure and Downstream Protection

If consumers scale too aggressively, downstream systems can be overwhelmed.

Mitigation options:
- limit max concurrency
- rate limit at consumer side
- circuit breaker for downstream dependencies
- use bulkheads to isolate failures

Principle:
> Scale consumption based on sustainable downstream capacity, not just queue depth.

---

## Ordering Requirements

If strict ordering is required:
- use sessions or partition keys
- process messages for a given key sequentially

Trade-off:
- ordering reduces parallelism

---

## Workload Characteristics (Guidance)

### CPU-bound processing
- scale based on CPU + queue depth

### IO-bound processing
- scale based on concurrency limits + dependency latency

### Long-running processing
- break into steps
- avoid long locks

---

## Cost vs Performance

Scaling increases cost.

Guidelines:
- set sensible min/max replicas
- scale gradually
- prefer “good enough” latency over expensive over-provisioning

---

## Summary

The scaling strategy is designed around:
- buffering spikes in Service Bus
- horizontally scaling consumers
- protecting downstream dependencies
- balancing cost with throughput

Scaling is successful when the system remains stable under load, not just fast in a benchmark.


Anti-Pattern
Scaling blindly without protecting downstream systems.

Interview Framing
“I scale based on sustainable downstream capacity, not just backlog.”