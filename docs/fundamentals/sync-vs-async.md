# Synchronous vs Asynchronous Communication

## Synchronous

Caller waits for response.

Pros:
- Simpler
- Immediate validation
- Strong consistency easier

Cons:
- Tight coupling
- Cascading failure risk
- Latency accumulation

Used when:
- Real-time response needed

---

## Asynchronous

Caller sends message and continues.

Pros:
- Resilience
- Scalability
- Loose coupling

Cons:
- Complexity
- Eventual consistency

Used when:
- Background workflows
- Cross-service communication