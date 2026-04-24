# Coffee API

## Overview

This is a simple .NET 8 Web API that simulates a coffee brewing service based on specific rules.

---

## Endpoint

```http
GET /brew-coffee
```

---

## Behavior

* Returns **200 OK** with a message and timestamp under normal conditions
* Returns **503 Service Unavailable** on every 5th request
* Returns **418 I'm a teapot** on April 1 (overrides all conditions)

---

## Tech Stack

* .NET 8 Web API
* xUnit for testing

---

## Run Instructions

```bash
dotnet run
```

---

## Testing

```bash
dotnet test
```

---

## Notes

* The request counter is handled using a singleton service
* No external dependencies required
