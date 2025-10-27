# Keycloak Setup Guide

## ?? Quick Start

### Prerequisites
- Docker Desktop installed and running
- Port 8080 available

### Start Keycloak

```bash
# Using docker-compose (Recommended)
docker-compose up -d

# Or using keyCloack.yml
docker-compose -f KeyCloack/keyCloack.yml up -d
```

### Access Keycloak Admin Console
```
URL: http://localhost:8080
Username: admin
Password: admin
```

## ?? Common Commands

### Start Keycloak
```bash
docker-compose up -d
```

### Stop Keycloak
```bash
docker-compose down
```

### View Logs
```bash
docker-compose logs -f keycloak
```

### Restart Keycloak
```bash
docker-compose restart
```

### Check Status
```bash
docker-compose ps
```

### Remove Keycloak (including volumes)
```bash
docker-compose down -v
```

## ?? Configuration

### Environment Variables

| Variable | Value | Description |
|----------|-------|-------------|
| `KC_DB` | `dev-mem` | In-memory database (development only) |
| `KC_HOSTNAME` | `localhost` | Hostname for Keycloak |
| `KC_HTTP_PORT` | `8080` | HTTP port |
| `KC_PROXY` | `edge` | Proxy mode |
| `KC_BOOTSTRAP_ADMIN_USERNAME` | `admin` | Admin username |
| `KC_BOOTSTRAP_ADMIN_PASSWORD` | `admin` | Admin password |

### Ports
- **8080**: Keycloak HTTP port

## ?? Next Steps

### 1. Create a Realm
1. Login to Admin Console: http://localhost:8080
2. Click **Create Realm**
3. Name: `FoodAPI`
4. Click **Create**

### 2. Create a Client
1. Go to **Clients** ? **Create client**
2. Client ID: `food-api`
3. Client Protocol: `openid-connect`
4. Root URL: `http://localhost:5149`
5. Valid redirect URIs: `http://localhost:5149/*`
6. Web origins: `http://localhost:5149`

### 3. Create Users
1. Go to **Users** ? **Add user**
2. Username: `testuser`
3. Email: `test@example.com`
4. Click **Create**
5. Go to **Credentials** tab
6. Set password: `Test@123`
7. Temporary: **OFF**

### 4. Create Roles
1. Go to **Realm roles** ? **Create role**
2. Role name: `FoodManager`
3. Click **Save**

### 5. Assign Role to User
1. Go to **Users** ? Select user
2. Go to **Role mapping** tab
3. Click **Assign role**
4. Select `FoodManager`
5. Click **Assign**

## ?? Integration with Food API

### Install NuGet Packages
```bash
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Microsoft.AspNetCore.Authentication.OpenIdConnect
```

### Update appsettings.json
```json
{
  "Keycloak": {
    "Authority": "http://localhost:8080/realms/FoodAPI",
    "Audience": "food-api",
    "RequireHttpsMetadata": false
  }
}
```

### Configure Program.cs
```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.Audience = builder.Configuration["Keycloak:Audience"];
    options.RequireHttpsMetadata = false;
    });

builder.Services.AddAuthorization();

app.UseAuthentication();
app.UseAuthorization();
```

### Protect Endpoints
```csharp
[Authorize]
[HttpPost]
public async Task<ActionResult<FoodResponseDto>> CreateFood([FromBody] CreateFoodDto dto)
{
    // ...
}

[Authorize(Roles = "FoodManager")]
[HttpDelete("{id:int}")]
public async Task<IActionResult> DeleteFood(int id)
{
    // ...
}
```

## ?? Troubleshooting

### Port 8080 already in use
```bash
# Find process using port 8080
netstat -ano | findstr :8080

# Kill process (replace PID with actual process ID)
taskkill /PID <PID> /F
```

### Container not starting
```bash
# Check logs
docker-compose logs keycloak

# Remove and recreate
docker-compose down
docker-compose up -d
```

### Cannot access admin console
1. Wait 1-2 minutes for Keycloak to fully start
2. Check logs: `docker-compose logs -f keycloak`
3. Verify container is running: `docker ps`
4. Check health: `docker-compose ps`

## ?? References

- [Keycloak Documentation](https://www.keycloak.org/documentation)
- [Keycloak Docker Image](https://quay.io/repository/keycloak/keycloak)
- [Keycloak REST API](https://www.keycloak.org/docs-api/latest/rest-api/index.html)

## ?? Production Notes

**This configuration is for DEVELOPMENT ONLY!**

For production:
- Use PostgreSQL or MySQL instead of `dev-mem`
- Enable HTTPS
- Use strong admin credentials
- Configure proper networking
- Enable security features
- Use secrets management
