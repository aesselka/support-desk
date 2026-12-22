# Support Desk API

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-5C2D91)
![EF Core](https://img.shields.io/badge/EF%20Core-10-6DB33F)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED)

REST API for handling customer support requests: clients, tickets with a controlled status workflow, comments and a summary report.

I worked in first-line support and saw how tickets move between statuses. This project models that process in C#.

![Swagger UI](docs/swagger.png)

## Features

- **Clients:** create, view, search by name, update, delete
- **Tickets:** create, view, filter by status
- **Status workflow:** invalid transitions are rejected with `409 Conflict`
- **Comments** on every ticket
- **Report:** total and open tickets per client, written in raw SQL
- **Data protection:** a client with tickets cannot be deleted

## Ticket workflow

```mermaid
stateDiagram-v2
    [*] --> New
    New --> InProgress
    InProgress --> Escalated
    InProgress --> Closed
    Escalated --> InProgress
    Escalated --> Closed
    Closed --> [*]
```

The rules live in `Ticket.ChangeStatus`, and `Status` has a private setter, so the status cannot be changed without this check.

## Data model

```mermaid
erDiagram
    CLIENT ||--o{ TICKET : has
    TICKET ||--o{ COMMENT : has
    CLIENT {
        int Id PK
        string Name
        string Phone "nullable"
    }
    TICKET {
        int Id PK
        string Title
        string Status
        datetime CreatedAt
        int ClientId FK
    }
    COMMENT {
        int Id PK
        string Text
        datetime CreatedAt
        int TicketId FK
    }
```

## Run locally

You need [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Docker.

```bash
git clone https://github.com/YOUR_LOGIN/support-desk.git
cd support-desk

dotnet tool install --global dotnet-ef --version "10.*"
docker compose up -d
dotnet ef database update
dotnet run --urls http://localhost:5080
```

Open http://localhost:5080/swagger.

PostgreSQL runs on port `55432`. The password in `appsettings.Development.json` is for local development only.

## API

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/clients?search=` | List or search clients |
| GET | `/api/clients/{id}` | Get a client |
| POST | `/api/clients` | Create a client |
| PUT | `/api/clients/{id}` | Update a client |
| DELETE | `/api/clients/{id}` | Delete a client without tickets |
| GET | `/api/tickets?status=` | List tickets, optionally by status |
| GET | `/api/tickets/{id}` | Get a ticket with its comments |
| POST | `/api/tickets` | Create a ticket |
| PATCH | `/api/tickets/{id}/status` | Change ticket status |
| POST | `/api/tickets/{id}/comments` | Add a comment |
| GET | `/api/reports/clients?minTotal=` | Ticket totals per client |

### Example

```http
PATCH /api/tickets/1/status
Content-Type: application/json

{ "status": "InProgress" }
```

Returns `204 No Content`, or `409 Conflict` if the transition is not allowed.

## Project structure

```text
Controllers/   HTTP endpoints
Models/        Entities and status rules
Dtos/          Request and response shapes
Data/          EF Core DbContext
Migrations/    Database schema history
```

## Next steps

- Unit tests for status transitions
- Authentication and roles
