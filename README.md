# Unit Conversion API

A professional, robust, and extensible ASP.NET Core Web API that allows callers to convert numerical values between different units of measurement across various physical categories (Length, Temperature, Weight/Mass, Volume, and Area).

## Features

- **Extensible Architecture**: Built using a Strategy and Registry Pattern, decoupling conversion algorithms from domain models. It is designed to scale to hundreds of units without cluttering code.
- **Rich Unit Database**: Supports 5 categories of measurement out-of-the-box:
  - **Length**: Meters (`m`), Kilometers (`km`), Centimeters (`cm`), Millimeters (`mm`), Miles (`mi`), Yards (`yd`), Feet (`ft`), Inches (`in`).
  - **Weight/Mass**: Kilograms (`kg`), Grams (`g`), Milligrams (`mg`), Pounds (`lb`), Ounces (`oz`), Stone (`st`).
  - **Temperature**: Celsius (`C`), Fahrenheit (`F`), Kelvin (`K`).
  - **Volume**: Liters (`L`), Milliliters (`mL`), Gallons (`gal`), Quarts (`qt`), Pints (`pt`), Cups (`cup`).
  - **Area**: Square Meters (`m2`), Square Kilometers (`km2`), Square Feet (`ft2`), Acres (`ac`), Hectares (`ha`).
- **Physical Safety Validation**: Validates physical constraints (e.g., preventing temperatures below Absolute Zero).
- **Automated Tests**: Comprehensive testing suite containing 37 tests (unit, integration, and controller-level tests).
- **Self-Documenting API**: Fully integrated with Swagger/OpenAPI UI, including rich XML documentation for endpoints.

---

## Getting Started

### Prerequisites

You need the [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed on your system.

To check if you have .NET 8 SDK installed, run:
```bash
dotnet --version
```

### Running the Project Locally

1. Clone or navigate to the repository directory:
   ```bash
   cd "c:/Users/Admin/Desktop/ATLAS COPCO"
   ```

2. Run the Web API project:
   ```bash
   dotnet run --project src/UnitConversion.API --launch-profile http
   ```
   *Note: If you omit `--launch-profile http`, the application will start in HTTPS mode on its default port.*

3. Open your browser and navigate to:
   - **Swagger OpenAPI Documentation**: [http://localhost:5092/swagger/index.html](http://localhost:5092/swagger/index.html)
   - **Check Categories**: [http://localhost:5092/api/conversions/categories](http://localhost:5092/api/conversions/categories)
   - **Perform Conversion**: [http://localhost:5092/api/conversions/convert?value=10&from=m&to=ft](http://localhost:5092/api/conversions/convert?value=10&from=m&to=ft)

### Running the Automated Tests

To run the full test suite (including unit tests for conversion logic and end-to-end integration tests for endpoints):
```bash
dotnet test
```

---

## Architectural Choices & Design Patterns

### 1. Strategy Pattern for Conversion Logic (`IUnitConverter`)
Conversions are split into distinct strategies:
- **`LinearUnitConverter`**: Handles all standard units that share a linear relationship through a multiplier relative to a base unit (e.g. Length, Mass, Volume, Area). 
- **`TemperatureConverter`**: Handles offset-based non-linear conversions (Celsius, Fahrenheit, Kelvin).

This approach isolates the conversion formulas into dedicated classes, making it simple to introduce new types of conversions (such as logarithmic or dynamic rates) without editing existing code.

### 2. Registry Pattern (`ConverterRegistry`)
A central registry maps measurement categories to their corresponding `IUnitConverter` implementations. At runtime, the `ConversionService` queries the registry to obtain the matching conversion algorithm.

### 3. Repository Pattern (`IUnitRepository`)
Unit metadata is retrieved via the `IUnitRepository` interface. In this version, units are pre-seeded in `InMemoryUnitRepository`. 
- **Scalability**: If the system needs to maintain thousands of dynamic units in the future, you can implement `SqlUnitRepository` using EF Core and swap it in `Program.cs` via Dependency Injection. No business logic or controller changes will be required.

---

## API Endpoints

### 1. `GET /api/conversions/convert`
Convert a numerical value from a source unit to a target unit.

- **Query Parameters**:
  - `value` (double): The numeric amount to convert.
  - `from` (string): Symbol of the source unit (e.g., `m`, `C`, `lb`). Case-insensitive.
  - `to` (string): Symbol of the target unit (e.g., `ft`, `F`, `kg`). Case-insensitive.

- **Sample Request**:
  `GET http://localhost:5092/api/conversions/convert?value=100&from=C&to=F`

- **Response (200 OK)**:
  ```json
  {
    "value": 100,
    "fromUnit": "C",
    "toUnit": "F",
    "convertedValue": 212,
    "category": "Temperature",
    "formattedResult": "100 °C = 212 °F"
  }
  ```

- **Error Responses**:
  - `400 Bad Request`: If either unit is not supported, or the units belong to different categories (e.g., converting meters to kilograms), or if the value is physically invalid (e.g., Kelvin < 0).

### 2. `GET /api/conversions/units`
Lists all supported units, grouped by their categories. Optionally filters by category via query parameter: `?category=Length`.

### 3. `GET /api/conversions/categories`
Lists all supported category names as string arrays.
