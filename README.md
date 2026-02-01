# MiruCodeGen

A modern, declarative code generation framework for .NET that scaffolds complete ASP.NET Core solutions from YAML configuration files. Inspired by [Beef CodeGen](https://github.com/Avanade/Beef) and designed to work seamlessly with enterprise patterns.

> **Note:** This project is a work in progress. Contributions, feedback, and ideas are welcome!

## Overview

MiruCodeGen generates a complete, layered .NET solution from simple YAML entity definitions. Instead of writing boilerplate code for controllers, managers, DTOs, and service registration, you define your entities declaratively and let the generator do the heavy lifting.

### What Gets Generated

```
YourApp/
├── YourApp.sln
└── src/
    ├── YourApp.Api/                    # ASP.NET Core Web API
    │   ├── Controllers/                # Auto-generated controllers
    │   ├── Program.cs                  # Minimal API setup
    │   └── Startup.cs                  # Service registration (auto-generated)
    │
    ├── YourApp.Business/               # Business logic layer
    │   ├── Entities/                   # DTOs
    │   └── Managers/                   # Business managers with partial classes
    │
    └── YourApp.Core/                   # Framework infrastructure
        ├── IWebApiManager.cs           # Cross-cutting concerns interface
        └── WebApiManager.cs            # Exception handling, logging
```

## Features

- **Declarative YAML Configuration** - Define entities, DTOs, and controllers in clean YAML files
- **Layered Architecture** - Generates API, Business, and Core layers with proper separation
- **WebApiManager Pattern** - Centralized exception handling and logging for all endpoints
- **Partial Class Pattern** - Generated managers use partial classes so you can extend without losing changes
- **Auto DI Registration** - Services are automatically registered in Startup.cs
- **Swagger Support** - Generated APIs include OpenAPI documentation out of the box

## Quick Start

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later

### Installation

```bash
# Clone the repository
git clone https://github.com/rui-martins/miru-codegen.git
cd MiruCodeGen/MiruCodeGen

# Build the generator
dotnet build
```

### Generate Your First Project

1. **Configure your project** in `project.miru.yaml`:

```yaml
project:
  targetFramework: net8.0

layers:
  api: true
  business: true
  data: false          # Coming soon
  integrations: false  # Coming soon

includes:
  - "*.entity.miru.yaml"
```

2. **Define your entities** in `main.entity.miru.yaml`:

```yaml
entities:
  - name: Product
    description: Represents a product in the catalog
    namespace: MyApp.Business.Models

    dtos:
      - name: ProductDto
        properties:
          - { name: Id, type: Guid }
          - { name: Name, type: string }
          - { name: Price, type: decimal }

      - name: CreateProductDto
        properties:
          - { name: Name, type: string }
          - { name: Price, type: decimal }

    controllers:
      - name: Products
        route: api/products
        methods:
          - name: GetAll
            verb: HttpGet
            returns: List<ProductDto>
            summary: "Get all products"

          - name: GetById
            verb: HttpGet
            route: "{id}"
            returns: ProductDto
            params:
              - { name: id, type: Guid, source: FromRoute }

          - name: Create
            verb: HttpPost
            returns: ProductDto
            params:
              - { name: product, type: CreateProductDto, source: FromBody }
```

3. **Run the generator**:

```bash
dotnet run create MyApp ../output
```

4. **Build and run** your generated solution:

```bash
cd ../output
dotnet build
dotnet run --project src/MyApp.Api
```

5. Open `http://localhost:5000/swagger` to see your API!

## Architecture

### The WebApiManager Pattern

All controller methods delegate to `WebApiManager`, which provides:

- **Centralized exception handling** - Consistent error responses across all endpoints
- **Structured logging** - Request/response logging with correlation
- **HTTP status code mapping** - Exceptions map to appropriate status codes

```csharp
// Generated controller method
public Task<ActionResult<ProductDto>> GetById([FromRoute] Guid id)
    => _webApi.GetAsync(Request, () => _manager.GetByIdAsync(id));
```

**Exception Mapping:**

| Exception | HTTP Status |
|-----------|-------------|
| `ArgumentException` | 400 Bad Request |
| `KeyNotFoundException` | 404 Not Found |
| `UnauthorizedAccessException` | 401 Unauthorized |
| `InvalidOperationException` | 409 Conflict |
| `NotImplementedException` | 501 Not Implemented |
| Other exceptions | 500 Internal Server Error |

### Manager Pattern with Partial Classes

Managers are generated as partial classes with a delegation pattern:

```csharp
// Generated: ProductManager.cs (DO NOT EDIT - will be overwritten)
public partial class ProductManager : IProductManager
{
    public Task<ProductDto> GetByIdAsync(Guid id)
        => GetByIdOnImplAsync(id);
}

// Generated once: ProductManager.Impl.cs (YOUR CODE GOES HERE)
public partial class ProductManager
{
    private Task<ProductDto> GetByIdOnImplAsync(Guid id)
    {
        // Implement your business logic here
        throw new NotImplementedException();
    }
}
```

The `.Impl.cs` files are generated only if they don't exist, so your implementations are preserved during regeneration.

## YAML Schema Reference

### Project Configuration (`project.miru.yaml`)

```yaml
project:
  targetFramework: net8.0    # Target .NET framework

layers:
  api: true                  # Generate API layer
  business: true             # Generate Business layer
  data: false                # Data layer (planned)
  integrations: false        # Integrations layer (planned)

includes:
  - "*.entity.miru.yaml"     # Glob patterns for entity files
```

### Entity Definition

```yaml
entities:
  - name: EntityName                    # Entity identifier
    description: "Description"          # Documentation
    namespace: App.Business.Models      # C# namespace for generated code
    baseClass: EntityBase               # Optional base class

    dtos:
      - name: EntityDto
        description: "DTO description"
        properties:
          - name: PropertyName
            type: PropertyType          # Any C# type (Guid, string, List<T>, etc.)

    controllers:
      - name: ControllerName            # Without "Controller" suffix
        route: api/endpoint
        methods:
          - name: MethodName
            verb: HttpGet               # HttpGet, HttpPost, HttpPut, HttpDelete, HttpPatch
            route: "{id}"               # Optional sub-route
            returns: ReturnType         # Return type (null for void)
            summary: "Description"      # OpenAPI documentation
            params:
              - name: paramName
                type: ParamType
                source: FromRoute       # FromRoute, FromQuery, FromBody
                isMandatory: true       # Optional, defaults to false
```

## CLI Commands

```bash
# Create a new solution
dotnet run create <AppName> <OutputPath>

# Examples
dotnet run create MyApp .                    # Current directory
dotnet run create MyApp ./output             # Relative path
dotnet run create MyApp C:\Projects\MyApp    # Absolute path
```

### Planned Commands

- `dotnet run regen` - Regenerate code without re-scaffolding
- `dotnet run clean` - Clean generated files

## Roadmap

### Current Features (v0.1)

- [x] Solution scaffolding via `dotnet` CLI
- [x] API layer generation (Controllers)
- [x] Business layer generation (DTOs, Managers)
- [x] Core infrastructure (WebApiManager)
- [x] Automatic DI registration
- [x] Partial class pattern for managers
- [x] Exception handling and logging

### Planned Features

- [ ] **Data Layer** - Entity Framework Core integration, DbContext generation
- [ ] **Repository Pattern** - Generic and specific repositories
- [ ] **Validation** - FluentValidation integration
- [ ] **AutoMapper** - DTO mapping configuration
- [ ] **Authentication** - JWT/OAuth scaffolding
- [ ] **Testing** - Unit test project generation
- [ ] **NuGet Package** - Distribute Core as a NuGet package
- [ ] **Regen Command** - Regenerate without re-scaffolding
- [ ] **Watch Mode** - Auto-regenerate on YAML changes

## Contributing

This project is open source and contributions are welcome! Whether it's:

- Bug reports and feature requests
- Documentation improvements
- Code contributions
- Ideas and feedback

Feel free to open an issue or submit a pull request.

### Development Setup

```bash
git clone https://github.com/rui-martins/miru-codegen.git
cd MiruCodeGen/MiruCodeGen
dotnet build
```

### Project Structure

```
MiruCodeGen/
├── Core/                    # YAML loading utilities
├── Enums/                   # HttpVerb, ParameterSource
├── Generation/              # Code generators
│   ├── BusinessEntitiesGenerator.cs
│   ├── CodeGenerationPipeline.cs
│   ├── ControllerGenerator.cs
│   ├── ManagerGenerator.cs
│   ├── SolutionBuilder.cs
│   ├── SolutionsScaffolder.cs
│   └── StartupGenerator.cs
├── Helpers/                 # Path resolution
├── Models/                  # Configuration and entity models
├── Templates/               # Static templates (Core project)
├── Program.cs               # CLI entry point
└── project.miru.yaml        # Sample configuration
```

## License

This project is open source. See the LICENSE file for details.

## Acknowledgments

- Inspired by [Beef CodeGen](https://github.com/Avanade/Beef) and [CoreEx](https://github.com/Avanade/CoreEx)
- Built with [YamlDotNet](https://github.com/aaubry/YamlDotNet)

---

**MiruCodeGen** - Stop writing boilerplate. Start building features.
