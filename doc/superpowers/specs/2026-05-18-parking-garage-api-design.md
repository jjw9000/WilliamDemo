# Parking Garage Management Web API — Design Spec

**Date:** 2026/05/18
**Status:** Approved

## Overview

Build a RESTful Web API for managing a parking garage — tracking parking spots, floors, bays, and cars entering/exiting.

## Project Structure

```
ParkingGarage.sln
├── src/
│   ├── ParkingGarage.Api/           # Controllers, middleware, logging, Program.cs
│   ├── ParkingGarage.Application/   # Services, DTOs, Interfaces
│   └── ParkingGarage.Infrastructure/# EF Core DbContext, Repositories, MySQL config
└── tests/
    └── ParkingGarage.Tests/          # Unit tests (if time permits)
```

## Domain Entities

### ParkingSpot
| Field     | Type   | Description                      |
|-----------|--------|----------------------------------|
| SpotId    | int    | Primary key, auto-increment     |
| Floor     | int    | Floor number                     |
| Bay       | string | Bay identifier (e.g., "A", "B") |
| SpotNumber| string | Spot identifier within bay       |
| Status    | enum   | Available, Occupied               |
| SpotType  | enum   | Compact, Standard, Oversized, EV |

### Car
| Field            | Type     | Description                  |
|------------------|----------|------------------------------|
| CarId            | int      | Primary key, auto-increment  |
| LicensePlate     | string   | Unique, required             |
| AssignedSpotId   | int?     | FK to ParkingSpot, nullable  |
| CheckInTimestamp | DateTime | When car entered             |
| CheckOutTimestamp| DateTime?| When car exited, nullable    |

## API Endpoints

### Floors
- `GET /api/floors` — List all distinct floors

### Bays
- `GET /api/floors/{floor}/bays` — List bays on a floor

### Parking Spots
- `GET /api/spots` — List all spots with status
- `GET /api/spots?available=true` — Filter to available only
- `GET /api/spots/{id}` — Get single spot
- `PUT /api/spots/{id}/status` — Update spot status (body: `{ "status": "Available" | "Occupied" }`)
- `POST /api/spots` — Create a new spot

### Cars
- `POST /api/cars/checkin` — Assign car to available spot (body: `{ "licensePlate": "ABC-123" }`)
- `POST /api/cars/checkout/{licensePlate}` — Remove car, free spot
- `GET /api/cars/{licensePlate}` — Lookup car by plate

## Data Flow

```
HTTP Request → Controller → Service → Repository → EF Core → MySQL
                                        ↓
                              ILogger<T> (structured logging)
```

## Logging Strategy

- Use `ILogger<T>` injected into Controllers and Services
- **Information** — successful operations (check-in, check-out, spot created)
- **Warning** — not-found scenarios
- **Error** — exceptions, failed database operations

## Technology Stack

- **ASP.NET Core 10** Web API
- **EF Core 10** with Pomelo MySQL provider
- **MySQL** database
- **RESTful** JSON API
- **No authentication** required

## Configuration

Connection string via `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ParkingGarage;User=root;Password=..."
  }
}
```

## Database Schema (MySQL)

```sql
CREATE TABLE ParkingSpots (
    SpotId INT AUTO_INCREMENT PRIMARY KEY,
    Floor INT NOT NULL,
    Bay VARCHAR(10) NOT NULL,
    SpotNumber VARCHAR(10) NOT NULL,
    Status INT NOT NULL DEFAULT 0,
    SpotType INT NOT NULL DEFAULT 1,
    UNIQUE KEY uk_floor_bay_spot (Floor, Bay, SpotNumber)
);

CREATE TABLE Cars (
    CarId INT AUTO_INCREMENT PRIMARY KEY,
    LicensePlate VARCHAR(20) NOT NULL UNIQUE,
    AssignedSpotId INT NULL,
    CheckInTimestamp DATETIME NOT NULL,
    CheckOutTimestamp DATETIME NULL,
    FOREIGN KEY (AssignedSpotId) REFERENCES ParkingSpots(SpotId)
);
```

## Design Decisions

1. **Clean Architecture** — separation of concerns across Api, Application, Infrastructure layers
2. **EF Core** — convention-based ORM with migration support for MySQL
3. **Structured logging** — ILogger<T> throughout for observability
4. **DTO pattern** — request/response DTOs separate from domain entities
5. **Repository pattern** — abstraction over EF Core for testability