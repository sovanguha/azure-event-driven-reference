In the publisher/subscriber (pub/sub) model, when an event is published, a notification is sent to 
all subscribers, and each subscriber can take the necessary action as per their requirements for data 
processing.

1) What is Pub/Sub?
Publish–Subscribe (Pub/Sub) is a messaging pattern where:
-   Publishers send messages/events to a topic
-   Subscribers receive events from the topic via subscriptions
-   Publishers and subscribers are decoupled (they don’t know each other)

2) Why Pub/Sub is used in Event-Driven Architecture
Pub/Sub enables:

-   Loose coupling
-   Parallel and independent processing
-   Easy extensibility (add new subscribers without changing publisher)
-   Better resilience (subscriber failures don’t break publisher)

Let’s look at an example of a photo studio application, which enriches a photo with different filters 
and sends a notification to the user.

![Publisher Subscriber Pattern](../diagrams/pub-sub-pattern.png)

## Overview

This architecture demonstrates a **Publish/Subscribe (Pub/Sub)**
event-driven model implemented using Microsoft Azure services. It is
designed for a customer photo upload application that processes uploaded
images asynchronously using loosely coupled components.

------------------------------------------------------------------------

## Pub/Sub Model Explained

The **Publish/Subscribe (Pub/Sub)** pattern is a messaging architecture
where:

-   **Publishers** send events/messages without knowing who will process
    them.
-   **Subscribers** listen for specific events and react independently.
-   Components are **loosely coupled**, improving scalability and
    flexibility.
-   Multiple subscribers can react to the same event.

In this architecture, Azure Event Grid and Azure Queue Storage help
decouple the services.

------------------------------------------------------------------------

## End-to-End Flow

### 1. Customer Uploads Photo

-   Users upload images from web or mobile devices.
-   Requests are sent to **Azure API Management**.

### 2. API Layer -- Azure API Management

-   Acts as the front door for the application.
-   Handles authentication, throttling, and routing.
-   Forwards the uploaded image to Azure Blob Storage.

### 3. Storage Layer -- Azure Blob Storage

-   Stores the uploaded photos securely.
-   Generates an event when a new blob is created.

### 4. Event Publishing -- Azure Event Grid

-   Blob creation triggers an event.
-   Azure Event Grid publishes this event.
-   Multiple subscribers can consume the event.

### 5. Message Queuing -- Azure Queue Storage

-   Events are pushed into a queue for reliable processing.
-   Ensures durability and decouples producers from consumers.

------------------------------------------------------------------------

## Event Subscribers (Azure Functions)

### A. Apply Filters Function

-   Triggered by queue messages.
-   Applies image filters.
-   Processes images independently of other functions.

### B. Create Thumbnail Function

-   Also triggered by queue messages.
-   Generates thumbnail versions of images.
-   Runs in parallel with other subscribers.

------------------------------------------------------------------------

## Email Notification

-   A function or process sends an email notification after processing.
-   Could use Azure Communication Services or SendGrid.
-   Informs users that their photo is processed.

------------------------------------------------------------------------

## Key Benefits of This Pub/Sub Architecture

-   ✔ Loose coupling between components\
-   ✔ Scalable processing with serverless Azure Functions\
-   ✔ Reliable message delivery with queues\
-   ✔ Parallel processing of multiple image workflows\
-   ✔ Independent deployment of subscribers

------------------------------------------------------------------------

## Architecture Summary (Logical Flow)

Customer Device\
→ Azure API Management\
→ Azure Blob Storage\
→ Azure Event Grid (Publisher)\
→ Azure Queue Storage\
→ Azure Functions (Subscribers: Filter + Thumbnail)\
→ Email Notification

------------------------------------------------------------------------

## Conclusion

This Azure-based Pub/Sub architecture enables scalable, event-driven
photo processing. By separating publishers and subscribers through Event
Grid and Queue Storage, the system achieves high reliability,
flexibility, and independent scalability of services.
