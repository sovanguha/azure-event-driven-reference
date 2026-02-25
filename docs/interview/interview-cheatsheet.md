## When to Choose Async over Sync

- High traffic
- Decoupling required
- Long-running processes
- Failure isolation needed

---

## Kafka vs Service Bus Answer

Kafka:
- High throughput streaming
- Event log
- Replay capability

Service Bus:
- Enterprise workflow
- Built-in DLQ
- Strong ordering

---

## Trade-Off Template (Use in Interview)

When choosing X over Y:

- It optimizes for:
- It sacrifices:
- It increases complexity in:
- It improves reliability by:
- I would choose it when:

---

## Failure Modeling Answer Pattern

"I assume duplicate delivery and design idempotent consumers."

"I isolate failures using dead-letter queues."

"I monitor backlog growth to trigger scaling decisions."

---

## Scaling Answer Pattern

"I scale consumers horizontally using partitioning or competing consumers."

"I ensure downstream systems are protected via rate limiting."

---

## Consistency Answer Pattern

"I prefer eventual consistency unless business invariants require strong consistency."