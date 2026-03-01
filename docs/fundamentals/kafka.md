## Overview
Kafka® is used for building real-time data pipelines and streaming apps. It is horizontally scalable, fault-tolerant,
wicked fast, and runs in production in thousands of companies.

## Streaming Platform
Publish and subscribe to streams of records, similar to a message queue or enterprise messaging system.

## Messaging System
As with publish-subscribe, Kafka allows you to broadcast messages to multiple consumer groups. The advantage of Kafka's
model is that every topic has both these properties- it can scale processing and is also multi-subscriber- there is no
need to choose one or the other.

## Kafka Internals
--> A Cluster has one or more broker								--> A producer sends messages to a topic
--> A topic is replicated to one or more partitions					--> A Topic has zero or more consumers 
--> A Partition has one or more replicas							--> Each Record consists of a KEY, a VALUE and a TIMESTAMP
--> A Broker has zero or one replica per partition					--> A Consumer Subscribes to a topic
--> A consumer is a member of a CONSUMER GROUP						--> A Partition has one consumer per group
--> An OFFSET is the number assigned to a record in a partition		--> A kafka Cluster maintains a PARTITIONED LOG

## Kafka Core APIs
Producer API:
	Allows applications to send streams of data to topics in the kafka cluster
Consumer API:
    Allows Applications to read streams of data from topics in Kafka Cluster
Stream API:
	Allows Transforming streams of data from Input topics to output topics
Connect API:
	Allows implementing connectors that continually pull from some source data system into kafka or push from kafka into some sink data system.



![Kafka Architecture](../diagrams/kafka-Architecture.png)