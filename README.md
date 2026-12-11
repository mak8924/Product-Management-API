# ASP.NET Core Web API – Product Management System

## Project Overview

A secure and RESTful ASP.NET Core Web API for managing products and categories.

The API provides user registration and authentication using ASP.NET Core Identity and JWT (JSON Web Tokens). It also supports complete CRUD operations for products and categories, with a relationship between products and their assigned categories.

The application uses Entity Framework Core with Microsoft SQL Server for database management and is deployed online using RunASP.

## Technologies Used

- ASP.NET Core Web API (.NET 10)
- C#
- Entity Framework Core 10
- Microsoft SQL Server
- ASP.NET Core Identity
- JWT Authentication
- Swagger / OpenAPI
- Git and GitHub
- RunASP Hosting

## Features

### 1. Authentication and Authorization

- User registration.
- User login.
- Password validation using ASP.NET Core Identity.
- JWT token generation.
- JWT-based authentication.
- Protected API endpoints.

### 2. Product Management

The API provides complete CRUD functionality for products.

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Products` | Retrieve all products |
| GET | `/api/Products/{id}` | Retrieve a product by ID |
| POST | `/api/Products` | Create a new product |
| PUT | `/api/Products/{id}` | Update an existing product |
| DELETE | `/api/Products/{id}` | Delete a product |

Products are associated with categories through a product-category relationship.

### 3. Category Management

The API provides CRUD operations for managing product categories.

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Categories` | Retrieve all categories |
| GET | `/api/Categories/{id}` | Retrieve a category by ID |
| POST | `/api/Categories` | Create a new category |
| PUT | `/api/Categories/{id}` | Update an existing category |
| DELETE | `/api/Categories/{id}` | Delete a category |

### 4. Authentication Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Authenticate a user and generate a JWT token |

### 5. Database Integration

- Microsoft SQL Server integration.
- Entity Framework Core for database operations.
- Code-First database development.
- EF Core Migrations.
- ASP.NET Core Identity database tables.
- Products and Categories database tables.
- Product-category relationship.

## Project Structure

```text
API/
│
├── Controllers/
│   ├── AuthController.cs
│   ├── CategoriesController.cs
│   └── ProductsController.cs
│
├── Data/
│   ├── AppDbContext.cs
│   └── Migrations/
│       ├── InitialCreate.cs
│       ├── InitialCreate.Designer.cs
│       ├── AddCategoriesAndProductRelationship.cs
│       ├── AddCategoriesAndProductRelationship.Designer.cs
│       └── AppDbContextModelSnapshot.cs
│
├── DTOs/
│   ├── CategoryDto.cs
│   ├── LoginDto.cs
│   ├── ProductDto.cs
│   └── RegisterDto.cs
│
├── Models/
│   ├── ApplicationUser.cs
│   ├── Category.cs
│   └── Product.cs
│
├── Services/
│   ├── ITokenService.cs
│   └── TokenService.cs
│
├── Properties/
│   └── launchSettings.json
│
├── Program.cs
├── API.csproj
├── API.http
├── appsettings.json
├── appsettings.Development.json
├── .gitignore
└── README.md
```

## Prerequisites

Install the following tools before running the project:

- .NET 10 SDK
- Visual Studio Code
- C# Dev Kit extension
- Microsoft SQL Server
- SQL Server Management Studio (SSMS), recommended for database management

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/mak8924/Product-Management-API.git
cd Product-Management-API
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Install Entity Framework Core CLI

Install the EF Core command-line tool:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

If it is already installed, update it when necessary:

```powershell
dotnet tool update --global dotnet-ef --version 10.0.15
```

### 4. Configure User Secrets

The project uses .NET User Secrets to store sensitive configuration values outside the source code.

The project already includes a `UserSecretsId` in its project file.

#### A. Configure the Database Connection

Make sure SQL Server is installed and running.

Configure your own SQL Server connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING"
```

For example, a local SQL Server Express connection may look like:

```text
Server=localhost\SQLEXPRESS;Database=ProductManagementDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True;
```

Replace the example with the connection string appropriate for your SQL Server installation.

#### B. Configure the JWT Secret Key

Generate a secure random JWT signing key using PowerShell:

```powershell
$keyBytes = New-Object byte[] 64
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($keyBytes)
$key = [Convert]::ToBase64String($keyBytes)
$rng.Dispose()
```

Save the generated key:

```powershell
dotnet user-secrets set "Jwt:Key" "$key"
```

#### C. Configure JWT Issuer and Audience

```powershell
dotnet user-secrets set "Jwt:Issuer" "Assignment5.API"
dotnet user-secrets set "Jwt:Audience" "Assignment5.Client"
```

**Security Note:** Never commit database passwords, connection strings, JWT signing keys, or other sensitive credentials to GitHub.

### 5. Apply Database Migrations

After configuring the database connection, run:

```powershell
dotnet ef database update
```

This applies the existing EF Core migrations to the configured SQL Server database and creates the required tables.

### 6. Run the Application

```powershell
dotnet run
```

Open the Swagger interface using the local URL displayed in the terminal:

```text
https://localhost:<PORT>/swagger
```

Replace `<PORT>` with the port displayed when the application starts.

## Authentication and Authorization

To test the API using Swagger:

1. Open the Swagger interface.
2. Register a new account using `/api/Auth/register`.
3. Log in using `/api/Auth/login`.
4. Copy the generated JWT token.
5. Click the **Authorize** button in Swagger.
6. Enter the JWT token.
7. Execute the protected Products and Categories endpoints.

Requests without a valid authentication token are rejected with an HTTP `401 Unauthorized` response for protected endpoints.

## Testing

The following functionality has been tested successfully through the Swagger interface:

- User registration.
- User login and JWT token generation.
- Swagger JWT authorization.
- Retrieving all products.
- Retrieving a product by ID.
- Creating products.
- Updating products.
- Deleting products.
- Retrieving categories.
- Creating, updating, and deleting categories.
- Product-category relationship.
- Rejecting unauthenticated requests with `401 Unauthorized`.

## Deployment

The application is successfully deployed and hosted on **RunASP**.

**Live API Documentation (Swagger):**

https://products-api.runasp.net/swagger

**API Base URL:**

https://products-api.runasp.net/api

**Hosting Provider:** RunASP

**Deployment Type:** ASP.NET Core Web API (.NET 10)

**Database:** Microsoft SQL Server

## Project Status

- Local development: Completed.
- Database integration: Completed.
- Authentication and authorization: Tested successfully.
- Product CRUD operations: Tested successfully.
- Category CRUD operations: Tested successfully.
- Product-category relationship: Implemented.
- Swagger documentation: Available online.
- Online deployment: Completed.

## Author

Developed by [mak8924](https://github.com/mak8924)

