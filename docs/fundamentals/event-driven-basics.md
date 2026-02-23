# Event-Driven Architecture (EDA) Basics

Event-Driven Architecture (EDA) is a design pattern where systems communicate
through events rather than direct request-response calls.

An event represents:
"A fact that something happened."

Example:
- OrderCreated
- PaymentFailed
- CustomerRegistered

---

## Core Properties

- Loose coupling
- Asynchronous processing
- Horizontal scalability
- Failure isolation

---

## Components

- Producer
- Event Broker
- Consumer

---

## Architectural Trade-Off

Optimizes for:
- Resilience
- Scalability
- Decoupling

Sacrifices:
- Simplicity
- Immediate consistency