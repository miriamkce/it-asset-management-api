# IT Asset Management API

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![C#](https://img.shields.io/badge/C%23-Programming-239120)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-CC2927)
![REST API](https://img.shields.io/badge/REST-API-009688)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D)
![Power BI](https://img.shields.io/badge/Power%20BI-Analytics-F2C811)
![DAX](https://img.shields.io/badge/DAX-Analytics-F2C811)

## Project Overview

IT Asset Management API is a portfolio project that combines backend development, relational database management, data analytics and Business Intelligence.

The solution provides a centralized RESTful API for managing organizational IT assets, monitoring equipment status, analyzing procurement costs and generating key performance indicators (KPIs).

The project demonstrates how operational data can be transformed into structured, actionable information to support data-driven decision-making.

## Power BI Dashboards

Two interactive Power BI dashboards were developed using synthetic demonstration data.

### Download the Power BI Report

[Download Power BI Report (.pbix)](./IT-Asset-Management.pbix)

Open the report in Power BI Desktop to explore the interactive dashboards, DAX measures, data model and visualizations.

Refreshing the data requires configuring the local data source.

### Asset Overview & Financial Analytics

This dashboard provides a centralized overview of:

- Total registered IT assets
- Equipment utilization and availability
- Asset status distribution
- Total and average purchase costs
- Procurement trends over time
- Category and manufacturer analysis
- Interactive filtering

![Asset Overview](asset-overview.png)

### Asset Lifecycle & Maintenance

This dashboard focuses on:

- Asset age distribution
- Maintenance requirements
- Maintenance rate
- Retired equipment
- Detailed asset inventory
- Conditional formatting based on asset status

![Asset Lifecycle and Maintenance](asset-lifecycle-maintenance.png)

Both dashboards demonstrate how operational IT asset data can be transformed into actionable business insights using Power BI, Power Query, DAX and interactive data visualizations.

## Business Problem

Organizations manage a wide range of IT equipment, including laptops, monitors, servers, smartphones and networking devices.

Without a centralized asset management solution, organizations may experience challenges such as:

- Limited visibility into available IT equipment
- Inconsistent or duplicated asset information
- Difficulty monitoring equipment utilization
- Limited insight into maintenance requirements
- Insufficient visibility into procurement costs
- Inefficient data-driven decision-making

This project addresses these challenges through a structured API with integrated data validation, database management and analytical capabilities.

## Key Features

### Asset Management

- Register new IT assets
- Retrieve individual assets by ID
- Update existing asset information
- Delete assets
- Search by asset name or serial number
- Filter by category, manufacturer and status
- Combine multiple search filters

### Data Quality and Validation

- Required field validation
- Unique serial number enforcement
- Duplicate prevention at application and database level
- Purchase price validation
- Controlled asset status values
- Appropriate HTTP response codes
- Structured validation error responses

### Business Intelligence and Analytics

- Total asset count
- Total purchase value
- Average purchase price
- Equipment utilization rate
- Maintenance rate
- Asset status distribution
- Category-level analysis
- Manufacturer-level analysis
- Annual procurement analysis

### API Documentation

- Interactive Swagger UI
- OpenAPI specification
- Documented API endpoints
- Request parameter descriptions
- HTTP response code documentation

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| .NET 8 | Application framework |
| ASP.NET Core Web API | REST API development |
| SQL Server | Relational database |
| Entity Framework Core | Object-relational mapping |
| LINQ | Data querying and aggregation |
| Swagger / OpenAPI | API documentation and testing |
| JSON | Data exchange |
| Git | Version control |
| GitHub | Source code management |
| Power BI | Interactive dashboards and business analytics |
| DAX | KPI calculations and analytical measures |
| Power Query | Data transformation and preparation |

## System Architecture

The project follows an end-to-end architecture that combines backend development, relational database management, REST API integration and Business Intelligence.

```mermaid
flowchart TD
    A[Swagger UI / API Client] --> B[ASP.NET Core REST API]
    B --> C[Assets Controller]
    C --> D[Validation and Business Logic]
    D --> E[Entity Framework Core]
    E <--> F[(SQL Server Database)]
    C --> G[Statistical Endpoints]
    C --> H[GET /api/Assets - JSON Response]
    H --> I[Power Query]
    I --> J[Power BI Data Model]
    J --> K[DAX Measures and KPIs]
    K --> L[Interactive Power BI Dashboards]
    L --> M[Asset Overview and Financial Analytics]
    L --> N[Asset Lifecycle and Maintenance]
```

The API communicates with SQL Server through Entity Framework Core.

Data is retrieved, filtered and aggregated using LINQ before being returned as structured JSON responses.

Power BI connects directly to the REST API through the following endpoint:

`http://localhost:5140/api/Assets`

Power Query retrieves and transforms the JSON data into a structured tabular format. DAX measures are used to calculate business metrics and KPIs, which are presented through interactive Power BI dashboards.

This architecture demonstrates how operational data can be transformed into actionable business insights through API integration, data transformation, analytical calculations and visualization.

The integration runs in a local development environment. The API must be running when refreshing data in Power BI.

## Project Structure

```text
it-asset-management-api/
|
|-- ITAssetManagementAPI/
|   |-- Controllers/
|   |   |-- AssetsController.cs
|   |
|   |-- Data/
|   |   |-- AssetDbContext.cs
|   |   |-- DataSeeder.cs
|   |
|   |-- Models/
|   |   |-- Asset.cs
|   |
|   |-- Migrations/
|   |-- Properties/
|   |-- Program.cs
|   |-- appsettings.json
|   |-- appsettings.Development.json
|   |-- ITAssetManagementAPI.csproj
|   |-- ITAssetManagementAPI.http
|
|-- asset-overview.png
|-- asset-lifecycle-maintenance.png
|-- .gitignore
|-- README.md
```

## Database Model

The application uses a relational SQL Server database to store and manage IT asset information.

| Field | Data Type | Description |
|---|---|---|
| Id | Integer | Primary key |
| Name | String | Asset name |
| Category | String | Equipment category |
| SerialNumber | String | Unique asset identifier |
| Manufacturer | String | Equipment manufacturer |
| Status | String | Current asset status |
| PurchaseDate | DateTime | Date of purchase |
| PurchasePrice | Decimal | Original purchase price |

The database includes a unique index on the serial number to maintain data integrity and prevent duplicate asset registrations.

### Asset Status Values

| Status | Description |
|---|---|
| Available | Equipment available for use |
| In Use | Equipment currently in use |
| Maintenance | Equipment undergoing maintenance |
| Retired | Equipment removed from active use |

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Assets` | Retrieve, search and filter assets |
| POST | `/api/Assets` | Register a new asset |
| GET | `/api/Assets/{id}` | Retrieve a specific asset |
| PUT | `/api/Assets/{id}` | Update an existing asset |
| DELETE | `/api/Assets/{id}` | Delete an asset |
| GET | `/api/Assets/statistics` | Retrieve overall KPIs |
| GET | `/api/Assets/statistics/categories` | Retrieve category statistics |
| GET | `/api/Assets/statistics/manufacturers` | Retrieve manufacturer statistics |
| GET | `/api/Assets/statistics/purchases` | Retrieve annual purchase statistics |

### Example: Search and Filtering

Retrieve available Dell laptops:

```http
GET /api/Assets?category=Laptop&manufacturer=Dell&status=Available
```

Search for an asset by name or serial number:

```http
GET /api/Assets?search=Dell
```

### Example: Register an Asset

```http
POST /api/Assets
Content-Type: application/json
```

```json
{
  "name": "Dell Latitude 5440",
  "category": "Laptop",
  "serialNumber": "EXAMPLE-001",
  "manufacturer": "Dell",
  "status": "Available",
  "purchaseDate": "2026-01-15",
  "purchasePrice": 12500
}
```

### HTTP Response Codes

| Status Code | Description |
|---|---|
| 200 OK | Request completed successfully |
| 201 Created | Asset successfully registered |
| 204 No Content | Asset successfully deleted |
| 400 Bad Request | Invalid input |
| 404 Not Found | Requested asset does not exist |
| 409 Conflict | Duplicate serial number |

## Business Intelligence Capabilities

The API includes dedicated analytical endpoints that transform operational asset data into aggregated business metrics.

### KPI Definitions

| KPI | Calculation |
|---|---|
| Total Assets | Number of registered assets |
| Total Purchase Value | Sum of original purchase prices |
| Average Purchase Price | Average original purchase price |
| Utilization Rate | Assets in use / Total assets × 100 |
| Maintenance Rate | Assets under maintenance / Total assets × 100 |
| Available Assets | Number of assets with Available status |
| Retired Assets | Number of assets with Retired status |

### Example Statistics Response

The following response was generated during local testing using demonstration data.

```json
{
  "totalAssets": 101,
  "totalPurchaseValue": 1798409,
  "availableAssets": 29,
  "assetsInUse": 55,
  "maintenanceAssets": 12,
  "retiredAssets": 5,
  "utilizationRate": 54.46,
  "maintenanceRate": 11.88,
  "averagePurchasePrice": 17806.03
}
```

### Business Value

These analytical capabilities can support:

- IT inventory planning
- Equipment utilization monitoring
- Procurement and budget planning
- Maintenance monitoring
- Manufacturer and category comparisons
- Asset lifecycle management
- Management reporting

Purchase statistics represent original purchase costs for currently registered assets, rather than depreciated asset values or complete historical expenditure.

## Getting Started

### Prerequisites

- Windows
- .NET 8 SDK
- SQL Server Express LocalDB
- Entity Framework Core CLI tools
- Git
- Visual Studio or Visual Studio Code

### 1. Clone the Repository

Clone the GitHub repository and navigate to the project directory:

```bash
git clone https://github.com/miriamkce/it-asset-management-api.git
cd it-asset-management-api
cd ITAssetManagementAPI
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Install Entity Framework Core CLI Tools

If the EF Core CLI tools are not already installed:

```bash
dotnet tool install --global dotnet-ef --version "8.0.*"
```

### 4. Configure the Database

The default configuration uses SQL Server LocalDB with Windows authentication.

The connection string is configured in `appsettings.json`.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ITAssetManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### 5. Apply Database Migrations

```bash
dotnet ef database update
```

This creates the database structure using the included Entity Framework Core migrations.

### 6. Generate Demonstration Data (Optional)

```bash
dotnet run -- --SeedDemoData=true
```

The application includes an optional data seeder that generates 100 synthetic IT assets across multiple categories, manufacturers, purchase dates and equipment statuses.

Existing demonstration serial numbers are checked to prevent duplicate registrations during repeated sequential runs.

Demo data generation is disabled by default.

### 7. Run the Application

If demonstration data generation is not required, start the API normally:

```bash
dotnet run
```

### 8. Open Swagger UI

Navigate to:

```text
http://localhost:5140/swagger/index.html
```

The interactive Swagger interface allows users to explore and test all available API endpoints.

## Testing and Validation

The API has been manually tested locally using Swagger UI.

Testing includes:

- Asset registration
- Asset retrieval
- Asset updates
- Asset deletion
- Duplicate serial number prevention
- Invalid purchase price validation
- Invalid status validation
- Search and filtering
- Statistical endpoint verification
- Repeated demonstration data generation

The application has also been successfully built locally without compilation errors.

## Security and Development Scope

This project is intended for local development and portfolio demonstration.

- Database access uses Windows authentication.
- No database passwords are stored in the default configuration.
- Generated build files and local database files are excluded through Git ignore rules.
- Swagger is enabled in the development environment.
- Demonstration data generation is restricted to the development environment.

Authentication and authorization are not currently implemented.

Additional security controls would be required before deploying the application to a public production environment.

## Future Improvements

- Automated Power BI data refresh
- Advanced asset lifecycle analytics
- Drill-through reporting and detailed asset analysis
- Employee and department management
- Equipment assignment tracking
- Software license management
- Authentication and role-based authorization
- Automated unit and integration testing
- Asset depreciation analysis
- Predictive maintenance capabilities
- Cloud deployment

## Project Status

- Backend development: Implemented and manually tested.
- Database integration: Implemented.
- API documentation: Implemented.
- Business Intelligence endpoints: Implemented.
- REST API integration with Power BI: Implemented.
- Data transformation using Power Query: Implemented.
- DAX measures and KPI calculations: Implemented.
- Financial analytics and reporting: Implemented.
- Asset lifecycle and maintenance reporting: Implemented.

The current version is a functional end-to-end portfolio solution combining backend development, database management, API integration and Business Intelligence in a local development environment.

## Author

**Miriam Kuce**

Business Intelligence Graduate

Interested in Business Intelligence, data analytics, software development, system integration and technology-driven innovation.

This project was developed to demonstrate practical technical skills and the ability to connect software engineering with data-driven business solutions.


