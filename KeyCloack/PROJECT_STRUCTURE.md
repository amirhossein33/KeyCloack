# Food API - Clean Architecture

## ?? Project Structure

```
KeyCloack/
??? Controllers/
?   ??? FoodsController.cs      # API endpoints
??? Services/
?   ??? IFoodService.cs         # Service interface
?   ??? FoodService.cs # Service implementation
??? DTOs/
?   ??? CreateFoodDto.cs      # Create request DTO
?   ??? UpdateFoodDto.cs    # Update request DTO
?   ??? FoodResponseDto.cs      # Response DTO
??? Mappers/
?   ??? FoodMapper.cs      # Entity ? DTO mapping
??? Migrations/
?   ??? ...      # EF Core migrations
??? Food.cs             # Entity model
??? AppDbContext.cs    # Database context
??? Program.cs       # Application entry point
??? appsettings.json            # Configuration
```

## ??? Architecture Layers

### 1. **Controllers Layer** (`Controllers/`)
- Handles HTTP requests and responses
- Validates input using Data Annotations
- Returns proper HTTP status codes
- Routes: `/api/foods`

### 2. **Service Layer** (`Services/`)
- Contains business logic
- Interfaces for dependency injection
- Database operations through DbContext
- Returns DTOs instead of entities

### 3. **DTOs** (`DTOs/`)
- Data Transfer Objects for API contracts
- Input validation attributes
- Separation of concerns (request/response)

### 4. **Mappers** (`Mappers/`)
- Extension methods for mapping
- Entity ? DTO conversion
- DTO ? Entity conversion

### 5. **Data Layer**
- `Food.cs`: Entity model
- `AppDbContext.cs`: EF Core context
- Migrations for database schema

## ?? Technologies

- **.NET 9** - Web API
- **Entity Framework Core** - ORM
- **SQL Server** - Database
- **Swashbuckle** - API Documentation (Swagger)

## ?? API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/foods` | Get all foods |
| GET | `/api/foods/{id}` | Get food by ID |
| POST | `/api/foods` | Create new food |
| PUT | `/api/foods/{id}` | Update existing food |
| DELETE | `/api/foods/{id}` | Delete food |

## ?? Example Requests

### Create Food
```json
POST /api/foods
{
  "name": "?????",
  "price": 150000,
  "description": "????? ?????"
}
```

### Update Food
```json
PUT /api/foods/1
{
  "name": "????? ????",
  "price": 180000,
  "description": "????? ????? ?? ???? ?????"
}
```

## ?? Key Features

? Clean Architecture with separation of concerns  
? Dependency Injection (DI)  
? Data Transfer Objects (DTOs)
? Input validation with Data Annotations  
? Async/await pattern  
? EF Core with Code-First migrations  
? Swagger/OpenAPI documentation  
? RESTful API design  
? Proper HTTP status codes  

## ?? Validation Rules

- **Name**: Required, 1-200 characters
- **Price**: Required, must be > 0
- **Description**: Optional, max 1000 characters
- **CreatedAt**: Auto-generated (UTC)
- **Id**: Auto-increment (Identity)

## ?? Access

- **Swagger UI**: `https://localhost:7280/swagger`
- **API Base URL**: `https://localhost:7280/api`
