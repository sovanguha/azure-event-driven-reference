# Case Study: Order Processing (Workflow + Streaming)

## Requirements
- API accepts orders with low latency
- payment, inventory, notification processed asynchronously
- reliability: retries, DLQ, idempotency
- analytics must consume immutable events
- ability to replay analytics pipelines

## Proposed Architecture
- Service Bus Topic drives workflow steps
- Workers handle each step independently
- Bridge publishes events to Kafka for analytics

## Failure Scenarios
1) Payment service timeout → retry → DLQ after max attempts
2) Consumer crash mid-processing → message redelivery → idempotency prevents duplicates
3) Contract mismatch → immediate DLQ → fix-forward consumer or schema update