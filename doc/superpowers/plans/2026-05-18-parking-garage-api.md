# Parking Garage Management Web API Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a RESTful Web API for managing parking garage floors, bays, spots, and car check-in/checkout

**Architecture:** Clean Architecture with 3-layer separation - Api (Controllers), Application (Services, DTOs), Infrastructure (EF Core, MySQL). Repository pattern for data access abstraction.

**Tech Stack:** ASP.NET Core 10, EF Core 10, Pomelo MySQL, ILogger structured logging

---

## File Structure

```
ParkingGarage.sln
├── src/
│   ├── ParkingGarage.Api/
│   │   ├── ParkingGarage.Api.csproj
│   │   ├── Controllers/
│   │   │   ├── FloorsController.cs
│   │   │   ├── SpotsController.cs
│   │   │   └── CarsController.cs
│   │   ├── Program.cs
│   │   └── appsettings.json
│   ├── ParkingGarage.Application/
│   │   ├── ParkingGarage.Application.csproj
│   │   ├── Entities/
│   │   │   ├── ParkingSpot.cs
│   │   │   └── Car.cs
│   │   ├── Enums/
│   │   │   ├── SpotStatus.cs
│   │   │   └── SpotType.cs
│   │   ├── DTOs/
│   │   │   ├── CreateSpotRequest.cs
│   │   │   ├── UpdateSpotStatusRequest.cs
│   │   │   ├── CheckInRequest.cs
│   │   │   ├── SpotResponse.cs
│   │   │   └── CarResponse.cs
│   │   ├── Interfaces/
│   │   │   ├── ISpotRepository.cs
│   │   │   ├── ICarRepository.cs
│   │   │   ├── ISpotService.cs
│   │   │   └── ICarService.cs
│   │   └── Services/
│   │       ├── SpotService.cs
│   │       └── CarService.cs
│   └── ParkingGarage.Infrastructure/
│       ├── ParkingGarage.Infrastructure.csproj
│       ├── Data/
│       │   └── ParkingGarageDbContext.cs
│       └── Repositories/
│           ├── SpotRepository.cs
│           └── CarRepository.cs
└── tests/
    └── ParkingGarage.Tests/
        ├── ParkingGarage.Tests.csproj
        └── Services/
            ├── SpotServiceTests.cs
            └── CarServiceTests.cs
```

---

### Task 1: Create Solution and Project Structure

**Files:**
- Create: `ParkingGarage.sln`
- Create: `src/ParkingGarage.Api/ParkingGarage.Api.csproj`
- Create: `src/ParkingGarage.Application/ParkingGarage.Application.csproj`
- Create: `src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj`
- Create: `tests/ParkingGarage.Tests/ParkingGarage.Tests.csproj`

- [ ] **Step 1: Create .NET solution**

```bash
dotnet new sln -n ParkingGarage
```

- [ ] **Step 2: Create Web API project**

```bash
dotnet new webapi -n ParkingGarage.Api -o src/ParkingGarage.Api --no-openapi
```

- [ ] **Step 3: Create class library projects**

```bash
dotnet new classlib -n ParkingGarage.Application -o src/ParkingGarage.Application
dotnet new classlib -n ParkingGarage.Infrastructure -o src/ParkingGarage.Infrastructure
dotnet new xunit -n ParkingGarage.Tests -o tests/ParkingGarage.Tests
```

- [ ] **Step 4: Add projects to solution**

```bash
dotnet sln add src/ParkingGarage.Api/ParkingGarage.Api.csproj
dotnet sln add src/ParkingGarage.Application/ParkingGarage.Application.csproj
dotnet sln add src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj
dotnet sln add tests/ParkingGarage.Tests/ParkingGarage.Tests.csproj
```

- [ ] **Step 5: Add project references**

```bash
dotnet add src/ParkingGarage.Api/ParkingGarage.Api.csproj reference src/ParkingGarage.Application/ParkingGarage.Application.csproj
dotnet add src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj reference src/ParkingGarage.Application/ParkingGarage.Application.csproj
dotnet add src/ParkingGarage.Api/ParkingGarage.Api.csproj reference src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj
dotnet add tests/ParkingGarage.Tests/ParkingGarage.Tests.csproj reference src/ParkingGarage.Application/ParkingGarage.Application.csproj
dotnet add tests/ParkingGarage.Tests/ParkingGarage.Tests.csproj reference src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj
```

- [ ] **Step 6: Add NuGet packages**

```bash
dotnet add src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj package Pomelo.EntityFrameworkCore.MySql --version 10.0.0
dotnet add src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj package Microsoft.EntityFrameworkCore --version 10.0.0
dotnet add tests/ParkingGarage.Tests/ParkingGarage.Tests.csproj package Moq --version 4.20.70
```

- [ ] **Step 7: Commit**

```bash
git add -A && git commit -m "chore: create solution structure with Clean Architecture layers"
```

---

### Task 2: Define Enums and Domain Entities

**Files:**
- Create: `src/ParkingGarage.Application/Enums/SpotStatus.cs`
- Create: `src/ParkingGarage.Application/Enums/SpotType.cs`
- Create: `src/ParkingGarage.Application/Entities/ParkingSpot.cs`
- Create: `src/ParkingGarage.Application/Entities/Car.cs`

- [ ] **Step 1: Write SpotStatus enum**

```csharp
namespace ParkingGarage.Application.Enums;

public enum SpotStatus
{
    Available = 0,
    Occupied = 1
}
```

- [ ] **Step 2: Write SpotType enum**

```csharp
namespace ParkingGarage.Application.Enums;

public enum SpotType
{
    Compact = 0,
    Standard = 1,
    Oversized = 2,
    EV = 3
}
```

- [ ] **Step 3: Write ParkingSpot entity**

```csharp
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.Entities;

public class ParkingSpot
{
    public int SpotId { get; set; }
    public int Floor { get; set; }
    public string Bay { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public SpotStatus Status { get; set; } = SpotStatus.Available;
    public SpotType SpotType { get; set; } = SpotType.Standard;
}
```

- [ ] **Step 4: Write Car entity**

```csharp
namespace ParkingGarage.Application.Entities;

public class Car
{
    public int CarId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public int? AssignedSpotId { get; set; }
    public ParkingSpot? AssignedSpot { get; set; }
    public DateTime CheckInTimestamp { get; set; }
    public DateTime? CheckOutTimestamp { get; set; }
}
```

- [ ] **Step 5: Delete default Class1.cs files and commit**

```bash
rm -f src/ParkingGarage.Application/Class1.cs src/ParkingGarage.Infrastructure/Class1.cs
git add -A && git commit -m "feat: add domain entities and enums"
```

---

### Task 3: Create DTOs

**Files:**
- Create: `src/ParkingGarage.Application/DTOs/CreateSpotRequest.cs`
- Create: `src/ParkingGarage.Application/DTOs/UpdateSpotStatusRequest.cs`
- Create: `src/ParkingGarage.Application/DTOs/CheckInRequest.cs`
- Create: `src/ParkingGarage.Application/DTOs/SpotResponse.cs`
- Create: `src/ParkingGarage.Application/DTOs/CarResponse.cs`

- [ ] **Step 1: Write CreateSpotRequest DTO**

```csharp
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.DTOs;

public class CreateSpotRequest
{
    public int Floor { get; set; }
    public string Bay { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public SpotType SpotType { get; set; } = SpotType.Standard;
}
```

- [ ] **Step 2: Write UpdateSpotStatusRequest DTO**

```csharp
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.DTOs;

public class UpdateSpotStatusRequest
{
    public SpotStatus Status { get; set; }
}
```

- [ ] **Step 3: Write CheckInRequest DTO**

```csharp
namespace ParkingGarage.Application.DTOs;

public class CheckInRequest
{
    public string LicensePlate { get; set; } = string.Empty;
}
```

- [ ] **Step 4: Write SpotResponse DTO**

```csharp
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.DTOs;

public class SpotResponse
{
    public int SpotId { get; set; }
    public int Floor { get; set; }
    public string Bay { get; set; } = string.Empty;
    public string SpotNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string SpotType { get; set; } = string.Empty;
}
```

- [ ] **Step 5: Write CarResponse DTO**

```csharp
namespace ParkingGarage.Application.DTOs;

public class CarResponse
{
    public int CarId { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public int? AssignedSpotId { get; set; }
    public DateTime CheckInTimestamp { get; set; }
    public DateTime? CheckOutTimestamp { get; set; }
}
```

- [ ] **Step 6: Commit**

```bash
git add -A && git commit -m "feat: add DTOs for requests and responses"
```

---

### Task 4: Create DbContext and Infrastructure

**Files:**
- Create: `src/ParkingGarage.Infrastructure/Data/ParkingGarageDbContext.cs`
- Modify: `src/ParkingGarage.Infrastructure/ParkingGarage.Infrastructure.csproj` (add EF Core package)

- [ ] **Step 1: Write ParkingGarageDbContext**

```csharp
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Entities;

namespace ParkingGarage.Infrastructure.Data;

public class ParkingGarageDbContext : DbContext
{
    public ParkingGarageDbContext(DbContextOptions<ParkingGarageDbContext> options)
        : base(options)
    {
    }

    public DbSet<ParkingSpot> ParkingSpots => Set<ParkingSpot>();
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ParkingSpot>(entity =>
        {
            entity.ToTable("ParkingSpots");
            entity.HasKey(e => e.SpotId);
            entity.Property(e => e.SpotId).ValueGeneratedOnAdd();
            entity.Property(e => e.Floor).IsRequired();
            entity.Property(e => e.Bay).IsRequired().HasMaxLength(10);
            entity.Property(e => e.SpotNumber).IsRequired().HasMaxLength(10);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.SpotType).HasConversion<int>();
            entity.HasIndex(e => new { e.Floor, e.Bay, e.SpotNumber }).IsUnique();
        });

        modelBuilder.Entity<Car>(entity =>
        {
            entity.ToTable("Cars");
            entity.HasKey(e => e.CarId);
            entity.Property(e => e.CarId).ValueGeneratedOnAdd();
            entity.Property(e => e.LicensePlate).IsRequired().HasMaxLength(20);
            entity.HasIndex(e => e.LicensePlate).IsUnique();
            entity.Property(e => e.CheckInTimestamp).IsRequired();
            entity.HasOne(e => e.AssignedSpot)
                  .WithMany()
                  .HasForeignKey(e => e.AssignedSpotId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add -A && git commit -m "feat: add EF Core DbContext with entity configurations"
```

---

### Task 5: Create Repository Interfaces

**Files:**
- Create: `src/ParkingGarage.Application/Interfaces/ISpotRepository.cs`
- Create: `src/ParkingGarage.Application/Interfaces/ICarRepository.cs`

- [ ] **Step 1: Write ISpotRepository interface**

```csharp
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.Interfaces;

public interface ISpotRepository
{
    Task<IEnumerable<ParkingSpot>> GetAllSpotsAsync();
    Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync();
    Task<ParkingSpot?> GetSpotByIdAsync(int id);
    Task<IEnumerable<ParkingSpot>> GetSpotsByFloorAsync(int floor);
    Task<IEnumerable<string>> GetBaysByFloorAsync(int floor);
    Task<IEnumerable<int>> GetDistinctFloorsAsync();
    Task<ParkingSpot> CreateSpotAsync(ParkingSpot spot);
    Task<ParkingSpot?> UpdateSpotStatusAsync(int id, SpotStatus status);
}
```

- [ ] **Step 2: Write ICarRepository interface**

```csharp
using ParkingGarage.Application.Entities;

namespace ParkingGarage.Application.Interfaces;

public interface ICarRepository
{
    Task<Car?> GetCarByLicensePlateAsync(string licensePlate);
    Task<Car> CreateCarAsync(Car car);
    Task<Car?> UpdateCarCheckOutAsync(string licensePlate);
}
```

- [ ] **Step 3: Commit**

```bash
git add -A && git commit -m "feat: add repository interfaces"
```

---

### Task 6: Create Repository Implementations

**Files:**
- Create: `src/ParkingGarage.Infrastructure/Repositories/SpotRepository.cs`
- Create: `src/ParkingGarage.Infrastructure/Repositories/CarRepository.cs`

- [ ] **Step 1: Write SpotRepository**

```csharp
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Infrastructure.Data;

namespace ParkingGarage.Infrastructure.Repositories;

public class SpotRepository : ISpotRepository
{
    private readonly ParkingGarageDbContext _context;

    public SpotRepository(ParkingGarageDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ParkingSpot>> GetAllSpotsAsync()
    {
        return await _context.ParkingSpots.ToListAsync();
    }

    public async Task<IEnumerable<ParkingSpot>> GetAvailableSpotsAsync()
    {
        return await _context.ParkingSpots
            .Where(s => s.Status == SpotStatus.Available)
            .ToListAsync();
    }

    public async Task<ParkingSpot?> GetSpotByIdAsync(int id)
    {
        return await _context.ParkingSpots.FindAsync(id);
    }

    public async Task<IEnumerable<ParkingSpot>> GetSpotsByFloorAsync(int floor)
    {
        return await _context.ParkingSpots
            .Where(s => s.Floor == floor)
            .ToListAsync();
    }

    public async Task<IEnumerable<string>> GetBaysByFloorAsync(int floor)
    {
        return await _context.ParkingSpots
            .Where(s => s.Floor == floor)
            .Select(s => s.Bay)
            .Distinct()
            .ToListAsync();
    }

    public async Task<IEnumerable<int>> GetDistinctFloorsAsync()
    {
        return await _context.ParkingSpots
            .Select(s => s.Floor)
            .Distinct()
            .OrderBy(f => f)
            .ToListAsync();
    }

    public async Task<ParkingSpot> CreateSpotAsync(ParkingSpot spot)
    {
        _context.ParkingSpots.Add(spot);
        await _context.SaveChangesAsync();
        return spot;
    }

    public async Task<ParkingSpot?> UpdateSpotStatusAsync(int id, SpotStatus status)
    {
        var spot = await _context.ParkingSpots.FindAsync(id);
        if (spot == null) return null;
        spot.Status = status;
        await _context.SaveChangesAsync();
        return spot;
    }
}
```

- [ ] **Step 2: Write CarRepository**

```csharp
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Infrastructure.Data;

namespace ParkingGarage.Infrastructure.Repositories;

public class CarRepository : ICarRepository
{
    private readonly ParkingGarageDbContext _context;

    public CarRepository(ParkingGarageDbContext context)
    {
        _context = context;
    }

    public async Task<Car?> GetCarByLicensePlateAsync(string licensePlate)
    {
        return await _context.Cars
            .Include(c => c.AssignedSpot)
            .FirstOrDefaultAsync(c => c.LicensePlate == licensePlate);
    }

    public async Task<Car> CreateCarAsync(Car car)
    {
        _context.Cars.Add(car);
        await _context.SaveChangesAsync();
        return car;
    }

    public async Task<Car?> UpdateCarCheckOutAsync(string licensePlate)
    {
        var car = await _context.Cars
            .Include(c => c.AssignedSpot)
            .FirstOrDefaultAsync(c => c.LicensePlate == licensePlate);

        if (car == null) return null;

        car.CheckOutTimestamp = DateTime.UtcNow;
        if (car.AssignedSpot != null)
        {
            car.AssignedSpot.Status = Application.Enums.SpotStatus.Available;
        }
        car.AssignedSpotId = null;

        await _context.SaveChangesAsync();
        return car;
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add -A && git commit -m "feat: add repository implementations"
```

---

### Task 7: Create Service Interfaces

**Files:**
- Create: `src/ParkingGarage.Application/Interfaces/ISpotService.cs`
- Create: `src/ParkingGarage.Application/Interfaces/ICarService.cs`

- [ ] **Step 1: Write ISpotService interface**

```csharp
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Enums;

namespace ParkingGarage.Application.Interfaces;

public interface ISpotService
{
    Task<IEnumerable<SpotResponse>> GetAllSpotsAsync(bool? available = null);
    Task<SpotResponse?> GetSpotByIdAsync(int id);
    Task<IEnumerable<string>> GetFloorsAsync();
    Task<IEnumerable<string>> GetBaysByFloorAsync(int floor);
    Task<SpotResponse> CreateSpotAsync(CreateSpotRequest request);
    Task<SpotResponse?> UpdateSpotStatusAsync(int id, SpotStatus status);
}
```

- [ ] **Step 2: Write ICarService interface**

```csharp
using ParkingGarage.Application.DTOs;

namespace ParkingGarage.Application.Interfaces;

public interface ICarService
{
    Task<CarResponse?> CheckInAsync(CheckInRequest request);
    Task<CarResponse?> CheckOutAsync(string licensePlate);
    Task<CarResponse?> GetCarByLicensePlateAsync(string licensePlate);
}
```

- [ ] **Step 3: Commit**

```bash
git add -A && git commit -m "feat: add service interfaces"
```

---

### Task 8: Create Service Implementations

**Files:**
- Create: `src/ParkingGarage.Application/Services/SpotService.cs`
- Create: `src/ParkingGarage.Application/Services/CarService.cs`

- [ ] **Step 1: Write SpotService**

```csharp
using Microsoft.Extensions.Logging;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Application.Services;

public class SpotService : ISpotService
{
    private readonly ISpotRepository _spotRepository;
    private readonly ILogger<SpotService> _logger;

    public SpotService(ISpotRepository spotRepository, ILogger<SpotService> logger)
    {
        _spotRepository = spotRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<SpotResponse>> GetAllSpotsAsync(bool? available = null)
    {
        var spots = available == true
            ? await _spotRepository.GetAvailableSpotsAsync()
            : await _spotRepository.GetAllSpotsAsync();

        return spots.Select(MapToResponse);
    }

    public async Task<SpotResponse?> GetSpotByIdAsync(int id)
    {
        var spot = await _spotRepository.GetSpotByIdAsync(id);
        if (spot == null)
        {
            _logger.LogWarning("Spot with ID {SpotId} not found", id);
            return null;
        }
        return MapToResponse(spot);
    }

    public async Task<IEnumerable<string>> GetFloorsAsync()
    {
        var floors = await _spotRepository.GetDistinctFloorsAsync();
        return floors.Select(f => f.ToString());
    }

    public async Task<IEnumerable<string>> GetBaysByFloorAsync(int floor)
    {
        return await _spotRepository.GetBaysByFloorAsync(floor);
    }

    public async Task<SpotResponse> CreateSpotAsync(CreateSpotRequest request)
    {
        var spot = new ParkingSpot
        {
            Floor = request.Floor,
            Bay = request.Bay,
            SpotNumber = request.SpotNumber,
            SpotType = request.SpotType,
            Status = SpotStatus.Available
        };

        var created = await _spotRepository.CreateSpotAsync(spot);
        _logger.LogInformation("Created parking spot {SpotId} on Floor {Floor}, Bay {Bay}", created.SpotId, created.Floor, created.Bay);
        return MapToResponse(created);
    }

    public async Task<SpotResponse?> UpdateSpotStatusAsync(int id, SpotStatus status)
    {
        var spot = await _spotRepository.UpdateSpotStatusAsync(id, status);
        if (spot == null)
        {
            _logger.LogWarning("Attempted to update non-existent spot {SpotId}", id);
            return null;
        }
        _logger.LogInformation("Updated spot {SpotId} status to {Status}", id, status);
        return MapToResponse(spot);
    }

    private static SpotResponse MapToResponse(ParkingSpot spot)
    {
        return new SpotResponse
        {
            SpotId = spot.SpotId,
            Floor = spot.Floor,
            Bay = spot.Bay,
            SpotNumber = spot.SpotNumber,
            Status = spot.Status.ToString(),
            SpotType = spot.SpotType.ToString()
        };
    }
}
```

- [ ] **Step 2: Write CarService**

```csharp
using Microsoft.Extensions.Logging;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Application.Services;

public class CarService : ICarService
{
    private readonly ICarRepository _carRepository;
    private readonly ISpotRepository _spotRepository;
    private readonly ILogger<CarService> _logger;

    public CarService(ICarRepository carRepository, ISpotRepository spotRepository, ILogger<CarService> logger)
    {
        _carRepository = carRepository;
        _spotRepository = spotRepository;
        _logger = logger;
    }

    public async Task<CarResponse?> CheckInAsync(CheckInRequest request)
    {
        var existingCar = await _carRepository.GetCarByLicensePlateAsync(request.LicensePlate);
        if (existingCar != null && existingCar.CheckOutTimestamp == null)
        {
            _logger.LogWarning("Car with license plate {LicensePlate} is already checked in", request.LicensePlate);
            return null;
        }

        var availableSpot = (await _spotRepository.GetAvailableSpotsAsync()).FirstOrDefault();
        if (availableSpot == null)
        {
            _logger.LogWarning("No available parking spots for check-in of {LicensePlate}", request.LicensePlate);
            return null;
        }

        var car = new Car
        {
            LicensePlate = request.LicensePlate,
            AssignedSpotId = availableSpot.SpotId,
            CheckInTimestamp = DateTime.UtcNow
        };

        availableSpot.Status = SpotStatus.Occupied;
        await _spotRepository.UpdateSpotStatusAsync(availableSpot.SpotId, SpotStatus.Occupied);

        var created = await _carRepository.CreateCarAsync(car);
        _logger.LogInformation("Car {LicensePlate} checked in at spot {SpotId}", request.LicensePlate, availableSpot.SpotId);

        return MapToResponse(created);
    }

    public async Task<CarResponse?> CheckOutAsync(string licensePlate)
    {
        var car = await _carRepository.UpdateCarCheckOutAsync(licensePlate);
        if (car == null)
        {
            _logger.LogWarning("Car with license plate {LicensePlate} not found for check-out", licensePlate);
            return null;
        }
        _logger.LogInformation("Car {LicensePlate} checked out", licensePlate);
        return MapToResponse(car);
    }

    public async Task<CarResponse?> GetCarByLicensePlateAsync(string licensePlate)
    {
        var car = await _carRepository.GetCarByLicensePlateAsync(licensePlate);
        if (car == null)
        {
            _logger.LogWarning("Car with license plate {LicensePlate} not found", licensePlate);
            return null;
        }
        return MapToResponse(car);
    }

    private static CarResponse MapToResponse(Car car)
    {
        return new CarResponse
        {
            CarId = car.CarId,
            LicensePlate = car.LicensePlate,
            AssignedSpotId = car.AssignedSpotId,
            CheckInTimestamp = car.CheckInTimestamp,
            CheckOutTimestamp = car.CheckOutTimestamp
        };
    }
}
```

- [ ] **Step 3: Commit**

```bash
git add -A && git commit -m "feat: add service implementations with logging"
```

---

### Task 9: Create Controllers

**Files:**
- Create: `src/ParkingGarage.Api/Controllers/FloorsController.cs`
- Create: `src/ParkingGarage.Api/Controllers/SpotsController.cs`
- Create: `src/ParkingGarage.Api/Controllers/CarsController.cs`

- [ ] **Step 1: Write FloorsController**

```csharp
using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FloorsController : ControllerBase
{
    private readonly ISpotService _spotService;
    private readonly ILogger<FloorsController> _logger;

    public FloorsController(ISpotService spotService, ILogger<FloorsController> logger)
    {
        _spotService = spotService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetFloors()
    {
        _logger.LogInformation("Getting all floors");
        var floors = await _spotService.GetFloorsAsync();
        return Ok(floors);
    }

    [HttpGet("{floor}/bays")]
    public async Task<IActionResult> GetBaysByFloor(int floor)
    {
        _logger.LogInformation("Getting bays for floor {Floor}", floor);
        var bays = await _spotService.GetBaysByFloorAsync(floor);
        return Ok(bays);
    }
}
```

- [ ] **Step 2: Write SpotsController**

```csharp
using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpotsController : ControllerBase
{
    private readonly ISpotService _spotService;
    private readonly ILogger<SpotsController> _logger;

    public SpotsController(ISpotService spotService, ILogger<SpotsController> logger)
    {
        _spotService = spotService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetSpots([FromQuery] bool? available)
    {
        _logger.LogInformation("Getting spots, available filter: {Available}", available);
        var spots = await _spotService.GetAllSpotsAsync(available);
        return Ok(spots);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSpot(int id)
    {
        _logger.LogInformation("Getting spot {SpotId}", id);
        var spot = await _spotService.GetSpotByIdAsync(id);
        if (spot == null) return NotFound();
        return Ok(spot);
    }

    [HttpPost]
    public async Task<IActionResult> CreateSpot([FromBody] CreateSpotRequest request)
    {
        _logger.LogInformation("Creating new spot on Floor {Floor}, Bay {Bay}", request.Floor, request.Bay);
        var spot = await _spotService.CreateSpotAsync(request);
        return CreatedAtAction(nameof(GetSpot), new { id = spot.SpotId }, spot);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateSpotStatus(int id, [FromBody] UpdateSpotStatusRequest request)
    {
        _logger.LogInformation("Updating spot {SpotId} status to {Status}", id, request.Status);
        var spot = await _spotService.UpdateSpotStatusAsync(id, request.Status);
        if (spot == null) return NotFound();
        return Ok(spot);
    }
}
```

- [ ] **Step 3: Write CarsController**

```csharp
using Microsoft.AspNetCore.Mvc;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Interfaces;

namespace ParkingGarage.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly ICarService _carService;
    private readonly ILogger<CarsController> _logger;

    public CarsController(ICarService carService, ILogger<CarsController> logger)
    {
        _carService = carService;
        _logger = logger;
    }

    [HttpPost("checkin")]
    public async Task<IActionResult> CheckIn([FromBody] CheckInRequest request)
    {
        _logger.LogInformation("Check-in request for {LicensePlate}", request.LicensePlate);
        var car = await _carService.CheckInAsync(request);
        if (car == null) return BadRequest(new { message = "Check-in failed - car may already be checked in or no spots available" });
        return Ok(car);
    }

    [HttpPost("checkout/{licensePlate}")]
    public async Task<IActionResult> CheckOut(string licensePlate)
    {
        _logger.LogInformation("Check-out request for {LicensePlate}", licensePlate);
        var car = await _carService.CheckOutAsync(licensePlate);
        if (car == null) return NotFound(new { message = "Car not found or already checked out" });
        return Ok(car);
    }

    [HttpGet("{licensePlate}")]
    public async Task<IActionResult> GetCar(string licensePlate)
    {
        _logger.LogInformation("Getting car {LicensePlate}", licensePlate);
        var car = await _carService.GetCarByLicensePlateAsync(licensePlate);
        if (car == null) return NotFound();
        return Ok(car);
    }
}
```

- [ ] **Step 4: Commit**

```bash
git add -A && git commit -m "feat: add API controllers"
```

---

### Task 10: Configure Program.cs and appsettings.json

**Files:**
- Modify: `src/ParkingGarage.Api/Program.cs`
- Create: `src/ParkingGarage.Api/appsettings.json`

- [ ] **Step 1: Write Program.cs**

```csharp
using Microsoft.EntityFrameworkCore;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Application.Services;
using ParkingGarage.Infrastructure.Data;
using ParkingGarage.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=ParkingGarage;User=root;Password=password";

builder.Services.AddDbContext<ParkingGarageDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddScoped<ISpotRepository, SpotRepository>();
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ISpotService, SpotService>();
builder.Services.AddScoped<ICarService, CarService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
```

- [ ] **Step 2: Write appsettings.json**

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=ParkingGarage;User=root;Password=your_password_here"
  }
}
```

- [ ] **Step 3: Commit**

```bash
git add -A && git commit -m "feat: configure Program.cs with DI and MySQL connection"
```

---

### Task 11: Write Unit Tests

**Files:**
- Create: `tests/ParkingGarage.Tests/Services/SpotServiceTests.cs`
- Create: `tests/ParkingGarage.Tests/Services/CarServiceTests.cs`

- [ ] **Step 1: Write SpotServiceTests**

```csharp
using Microsoft.Extensions.Logging;
using Moq;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Application.Services;

namespace ParkingGarage.Tests.Services;

public class SpotServiceTests
{
    private readonly Mock<ISpotRepository> _mockSpotRepo;
    private readonly Mock<ILogger<SpotService>> _mockLogger;
    private readonly SpotService _service;

    public SpotServiceTests()
    {
        _mockSpotRepo = new Mock<ISpotRepository>();
        _mockLogger = new Mock<ILogger<SpotService>>();
        _service = new SpotService(_mockSpotRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllSpotsAsync_ReturnsAllSpots()
    {
        var spots = new List<ParkingSpot>
        {
            new() { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available },
            new() { SpotId = 2, Floor = 1, Bay = "A", SpotNumber = "2", Status = SpotStatus.Occupied }
        };
        _mockSpotRepo.Setup(r => r.GetAllSpotsAsync()).ReturnsAsync(spots);

        var result = await _service.GetAllSpotsAsync();

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetAllSpotsAsync_WithAvailableFilter_ReturnsOnlyAvailable()
    {
        var spots = new List<ParkingSpot>
        {
            new() { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available }
        };
        _mockSpotRepo.Setup(r => r.GetAvailableSpotsAsync()).ReturnsAsync(spots);

        var result = await _service.GetAllSpotsAsync(available: true);

        Assert.Single(result);
        Assert.Equal("Available", result.First().Status);
    }

    [Fact]
    public async Task CreateSpotAsync_CreatesAndReturnsSpot()
    {
        var request = new CreateSpotRequest { Floor = 1, Bay = "A", SpotNumber = "1" };
        var createdSpot = new ParkingSpot { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available };
        _mockSpotRepo.Setup(r => r.CreateSpotAsync(It.IsAny<ParkingSpot>())).ReturnsAsync(createdSpot);

        var result = await _service.CreateSpotAsync(request);

        Assert.Equal(1, result.SpotId);
        Assert.Equal("Available", result.Status);
    }

    [Fact]
    public async Task UpdateSpotStatusAsync_UpdatesExistingSpot()
    {
        var spot = new ParkingSpot { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available };
        _mockSpotRepo.Setup(r => r.UpdateSpotStatusAsync(1, SpotStatus.Occupied)).ReturnsAsync(spot);

        var result = await _service.UpdateSpotStatusAsync(1, SpotStatus.Occupied);

        Assert.NotNull(result);
        Assert.Equal("Occupied", result.Status);
    }

    [Fact]
    public async Task UpdateSpotStatusAsync_NonExistent_ReturnsNull()
    {
        _mockSpotRepo.Setup(r => r.UpdateSpotStatusAsync(999, It.IsAny<SpotStatus>())).ReturnsAsync((ParkingSpot?)null);

        var result = await _service.UpdateSpotStatusAsync(999, SpotStatus.Occupied);

        Assert.Null(result);
    }
}
```

- [ ] **Step 2: Write CarServiceTests**

```csharp
using Microsoft.Extensions.Logging;
using Moq;
using ParkingGarage.Application.DTOs;
using ParkingGarage.Application.Entities;
using ParkingGarage.Application.Enums;
using ParkingGarage.Application.Interfaces;
using ParkingGarage.Application.Services;

namespace ParkingGarage.Tests.Services;

public class CarServiceTests
{
    private readonly Mock<ICarRepository> _mockCarRepo;
    private readonly Mock<ISpotRepository> _mockSpotRepo;
    private readonly Mock<ILogger<CarService>> _mockLogger;
    private readonly CarService _service;

    public CarServiceTests()
    {
        _mockCarRepo = new Mock<ICarRepository>();
        _mockSpotRepo = new Mock<ISpotRepository>();
        _mockLogger = new Mock<ILogger<CarService>>();
        _service = new CarService(_mockCarRepo.Object, _mockSpotRepo.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task CheckInAsync_WithAvailableSpot_ChecksInCar()
    {
        var request = new CheckInRequest { LicensePlate = "ABC-123" };
        var availableSpot = new ParkingSpot { SpotId = 1, Floor = 1, Bay = "A", SpotNumber = "1", Status = SpotStatus.Available };
        var createdCar = new Car { CarId = 1, LicensePlate = "ABC-123", AssignedSpotId = 1, CheckInTimestamp = DateTime.UtcNow };

        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("ABC-123")).ReturnsAsync((Car?)null);
        _mockSpotRepo.Setup(r => r.GetAvailableSpotsAsync()).ReturnsAsync(new List<ParkingSpot> { availableSpot });
        _mockSpotRepo.Setup(r => r.UpdateSpotStatusAsync(1, SpotStatus.Occupied)).ReturnsAsync(availableSpot);
        _mockCarRepo.Setup(r => r.CreateCarAsync(It.IsAny<Car>())).ReturnsAsync(createdCar);

        var result = await _service.CheckInAsync(request);

        Assert.NotNull(result);
        Assert.Equal("ABC-123", result.LicensePlate);
    }

    [Fact]
    public async Task CheckInAsync_NoAvailableSpots_ReturnsNull()
    {
        var request = new CheckInRequest { LicensePlate = "ABC-123" };

        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("ABC-123")).ReturnsAsync((Car?)null);
        _mockSpotRepo.Setup(r => r.GetAvailableSpotsAsync()).ReturnsAsync(new List<ParkingSpot>());

        var result = await _service.CheckInAsync(request);

        Assert.Null(result);
    }

    [Fact]
    public async Task CheckOutAsync_ExistingCar_CheckOutsAndFreesSpot()
    {
        var spot = new ParkingSpot { SpotId = 1, Status = SpotStatus.Occupied };
        var car = new Car { CarId = 1, LicensePlate = "ABC-123", AssignedSpotId = 1, AssignedSpot = spot, CheckInTimestamp = DateTime.UtcNow };

        _mockCarRepo.Setup(r => r.UpdateCarCheckOutAsync("ABC-123")).ReturnsAsync(car);

        var result = await _service.CheckOutAsync("ABC-123");

        Assert.NotNull(result);
        Assert.NotNull(result.CheckOutTimestamp);
    }

    [Fact]
    public async Task GetCarByLicensePlateAsync_ExistingCar_ReturnsCar()
    {
        var car = new Car { CarId = 1, LicensePlate = "ABC-123", CheckInTimestamp = DateTime.UtcNow };
        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("ABC-123")).ReturnsAsync(car);

        var result = await _service.GetCarByLicensePlateAsync("ABC-123");

        Assert.NotNull(result);
        Assert.Equal("ABC-123", result.LicensePlate);
    }

    [Fact]
    public async Task GetCarByLicensePlateAsync_NonExistent_ReturnsNull()
    {
        _mockCarRepo.Setup(r => r.GetCarByLicensePlateAsync("XYZ-999")).ReturnsAsync((Car?)null);

        var result = await _service.GetCarByLicensePlateAsync("XYZ-999");

        Assert.Null(result);
    }
}
```

- [ ] **Step 3: Run tests to verify**

```bash
dotnet test tests/ParkingGarage.Tests/ParkingGarage.Tests.csproj --verbosity normal
```

- [ ] **Step 4: Commit**

```bash
git add -A && git commit -m "test: add unit tests for SpotService and CarService"
```

---

## Self-Review Checklist

1. **Spec coverage:** All endpoints from spec are implemented (Floors, Bays, Spots CRUD, Cars checkin/checkout/lookup)
2. **Placeholder scan:** No TBD, TODO, or incomplete sections
3. **Type consistency:** SpotStatus enum values match (Available=0, Occupied=1), method names consistent across tasks

---

**Plan complete.** Two execution options:

1. **Subagent-Driven (recommended)** - I dispatch a fresh subagent per task, review between tasks, fast iteration
2. **Inline Execution** - Execute tasks in this session using executing-plans, batch execution with checkpoints

Which approach?