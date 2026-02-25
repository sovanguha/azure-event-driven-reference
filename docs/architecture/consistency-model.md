Strong Consistency

Guarantees:
	Immediate correctness

Cost:
	Latency
	Availability reduction under partition

Eventual Consistency
Guarantees:
	System converges over time

Cost:
	Temporary stale reads

Example
Inventory decrement → strong consistency
Analytics dashboard → eventual consistency

Interview Framing
“I prefer eventual consistency unless business invariants require strong consistency.”