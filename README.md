Mirror Test Work

A small Unity project demonstrating a subscription-based messaging system implemented with the Mirror networking framework.

The client can subscribe to a specific network message type. The server tracks subscribed clients and sends the HelloMessage containing "Hello Client!" only to those clients. Clients that have not subscribed remain connected but do not receive the message.

The project demonstrates:

* Custom Mirror network messages
* Client-to-server subscription requests
* Server-side subscriber tracking
* Targeted server-to-client message delivery
* Safe handling of clients without a registered message handler
