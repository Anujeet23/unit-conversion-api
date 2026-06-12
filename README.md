# Unit Conversion API

A RESTful ASP.NET Core Web API for converting numerical values between different units of measurement. Supports length, temperature, weight/mass, volume, speed, area, and energy.

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run Locally

```bash
# Clone the repository
git clone https://github.com/Anujeet23/unit-conversion-api.git
cd UnitConversionApi

# Start the API
dotnet run --project src/UnitConversionApi

# The API will start at http://localhost:5000
# Swagger UI is available at http://localhost:5000
```

### Run Tests

```bash
dotnet test
```

---

## API Reference

### `POST /api/convert`

Converts a value from one unit to another.

**Request body:**

```json
{
  "value": 100,
  "fromUnit": "C",
  "toUnit": "F"
}
```

**Success response (200):**

```json
{
  "inputValue": 100,
  "fromUnit": "C",
  "toUnit": "F",
  "convertedValue": 212,
  "category": "Temperature"
}
```

**Error response (400):**

```json
{
  "error": "Conversion error",
  "detail": "Unknown unit: 'xyz'."
}
```

---

### `GET /api/convert/units`

Returns all supported units. Optionally filter by category.

```
GET /api/convert/units
GET /api/convert/units?category=Length
```

**Response:**

```json
[
  { "code": "m",  "name": "Metre",  "category": "Length" },
  { "code": "km", "name": "Kilometre", "category": "Length" },
  ...
]
```

---

### `GET /api/convert/categories`

Returns all available conversion categories.

```json
["Area", "Energy", "Length", "Speed", "Temperature", "Volume", "Weight"]
```

---

## Supported Units

| Category    | Codes                                         |
|-------------|-----------------------------------------------|
| Length      | `m`, `km`, `cm`, `mm`, `mi`, `yd`, `ft`, `in`, `nmi` |
| Temperature | `C`, `F`, `K`                                 |
| Weight      | `kg`, `g`, `mg`, `t`, `lb`, `oz`, `st`       |
| Volume      | `L`, `mL`, `m3`, `gal`, `qt`, `pt`, `floz`, `cup` |
| Speed       | `mps`, `kph`, `mph`, `knot`                   |
| Area        | `m2`, `km2`, `ha`, `ac`, `ft2`, `in2`        |
| Energy      | `J`, `kJ`, `cal`, `kcal`, `Wh`, `kWh`, `BTU` |

Unit codes are **case-insensitive**.

---

## Design Decisions & Trade-offs

### Extensible Unit Registry

All unit definitions live in a single `UnitRegistry` class (`Converters/UnitRegistry.cs`). Adding a new unit requires one line — no changes to services, controllers, or routing. Each unit stores a pair of lambdas (`ToBase` / `FromBase`) relative to a canonical base unit per category. This keeps conversions correct by construction without a combinatorial lookup table.

### Two-step Conversion

Conversion always goes `source → base → target`. This is O(1), avoids an N² mapping table, and guarantees correctness for any pair of units in the same category.

### Separation of Concerns

- **Registry** — pure data, no HTTP dependency
- **ConversionService** — business logic, fully unit-testable without spinning up a server
- **ConvertController** — thin HTTP adapter; validates input, delegates to the service, maps exceptions to HTTP responses

### Current Limitations / Future Work

- **Persistence**: Unit definitions are hardcoded. A production version would load them from a database, allowing runtime management of hundreds of units without redeployment.
- **Authentication**: No auth is implemented. A production API would add API-key or OAuth2 authentication.
- **Pagination**: The `/units` endpoint returns all units at once. For a large catalogue, cursor-based pagination would be needed.
- **Localisation**: Unit names are in English only.
