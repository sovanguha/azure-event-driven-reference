
The CAP theorem, also known as Brewer’s theorem, is a fundamental principle in distributed systems. 
It states that a distributed system cannot simultaneously provide consistency, availability, and partition tolerance all at once.
Consistency: All reads receive the most recent write or an error.
Availability: All reads contain data, but it might not be the most recent.
Partition tolerance: The system continues to operate despite network failures (ie; dropped partitions, slow network connections, 
or unavailable network connections between nodes.)

If a system opts for availability and partition tolerance (AP), it continues to function despite the partition but may sacrifice
consistency, meaning all nodes might not have the same data at the same time. On the other hand, prioritizing consistency and partition tolerance 
(CP) ensures all nodes have the same data, but this might come at the cost of the system’s availability, 
potentially leading to downtimes or reduced functionality during partitions.


![CAP theorem](./diagrams/CAP-theorem.png)