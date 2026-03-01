Decouple backend processing from a frontend host, where backend processing needs to be asynchronous, but the frontend still needs a clear response.
Many factors can affect the response latency, including:

An application's hosting stack.
Security components.
The relative geographic location of the caller and the backend.
Network infrastructure.
Current load.
The size of the request payload.
Processing queue length.
The time for the backend to process the request.

A client sends a request, and the system returns a response immediately (synchronous).
The goal is fast response time while keeping the platform highly available and scalable.

Asynchronous Request-Reply pattern by implementing HTTP polling. 
This helps client side receive an acknowledgment that work is either in progress, or accepted.

Polling can be useful to client applications, as it's challenging to use long running connections or provide call-back endpoints. 
With polling, the client application will make a call to the API, which triggers long running operations in the backend.

The API will return a response as quickly as possible, acknowledging the request has been received. 
This is usually in the form of a HTTP 202 (Accepted) status code. 

The response holds a location reference pointing to an endpoint that the client can poll to check for the result of the long running operation.

The API offloads processing to another component, such as a message queue.

![Request Reply Pattern](../diagrams/request-reply-architecture.png)

