# E-Commerce API — Session 05 Demo

Builds on the Session 4 demo (Products + Redis-backed Basket) and adds the three
Session 5 topics: **Caching with an Action Filter**, a plain **Action Filter**
demo, and the **Identity Module** (ASP.NET Core Identity + JWT auth).

## What's new in this demo

| Session 5 Topic | Where it lives |
|---|---|
| **Caching (`ICacheService`)** | `E-Commerce.Application/Contracts/ICacheService.cs`, `E-Commerce.Persistence/Repositories/CacheService.cs` — reuses the Redis connection from the basket module |
| **`[Cached]` Action Filter** | `E-Commerce.API/Filters/CachedAttribute.cs` — checks Redis before the action runs, stores the result after; applied to every `ProductsController` GET |
| **Plain Action Filter demo** | `E-Commerce.API/Filters/LoggingActionFilter.cs` — `OnActionExecuting`/`OnActionExecuted` logging, registered globally in `Program.cs` |
| **Identity entities** | `E-Commerce.Persistence/Identity/Entities/ApplicationUser.cs`, `Address.cs` |
| **Identity DbContext** | `E-Commerce.Persistence/Identity/AppIdentityDbContext.cs` — separate database from the product catalog |
| **Role/user seeding** | `E-Commerce.Persistence/Identity/AppIdentityDbContextSeed.cs` — roles `Admin`/`SuperAdmin`, default user `Mohamed` → `SuperAdmin` |
| **JWT token generation** | `E-Commerce.Persistence/Identity/Services/TokenService.cs` |
| **Auth business logic** | `E-Commerce.Persistence/Identity/Services/AuthenticationService.cs` |
| **Authentication Controller** | `E-Commerce.API/Controllers/AuthenticationController.cs` |
| **Identity + JWT wiring** | `E-Commerce.Persistence/DependencyInjection.cs`, `E-Commerce.API/Program.cs` |

## Caching

`GET` requests on `ProductsController` are decorated with `[Cached(600)]`
(10 minutes). The filter:

1. Builds a cache key from the request path + query string.
2. On a hit, returns the cached JSON directly — the controller action never runs.
3. On a miss, lets the action run, then caches the `OkObjectResult` value.

```csharp
[Cached(600)]
[HttpGet]
public async Task<IActionResult> GetAllProducts([FromQuery] ProductSpecParams specParams)
    => Ok(await productService.GetAllProductsAsync(specParams));
```

`LoggingActionFilter` is registered globally (`options.Filters.Add<LoggingActionFilter>()`
in `Program.cs`) and just logs before/after every action — the "plain" filter shape
from the slides, to contrast with the caching filter's short-circuiting behavior.

## Identity Module

Uses **`AddIdentityCore<ApplicationUser>`** (not `AddIdentity`) since this is an
API with no cookie-based UI — `UserManager`, `SignInManager`, and `RoleManager`
are all that's needed, backed by JWT bearer tokens instead of cookies.

### Endpoints

```
POST /api/Authentication/Login           # email + password -> JWT + user info
POST /api/Authentication/Register        # create account -> JWT + user info
GET  /api/Authentication/emailexists     # ?email=... -> true/false
GET  /api/Authentication/CurrentUser     # [Authorize] reads the JWT
GET  /api/Authentication/Address         # [Authorize] get saved address
PUT  /api/Authentication/Address         # [Authorize] update saved address
```

`CurrentUser` and `Address` are `[Authorize]`-protected: the email is read from
the `ClaimTypes.Email` claim embedded in the JWT (no need for the client to
resend it).

### Seeded data

On startup the identity database is migrated and seeded with:

- Roles: `Admin`, `SuperAdmin`
- User: `mohamed@ecommerce.com` / `Pass@w0rd`, assigned to `SuperAdmin`

## Project structure

```
E-Commerce.Domain          (unchanged from Session 4)
E-Commerce.Application     + ICacheService, ITokenService, IAuthenticationService,
                              DTOs/Identity (Login/Register/User/Address), JwtSettings
E-Commerce.Persistence      + CacheService, Identity/ (entities, DbContext, seed, services)
E-Commerce.API              + Filters/ (CachedAttribute, LoggingActionFilter),
                              AuthenticationController
```

## Running it

1. Redis and SQL Server from Session 4 still apply — the `Cached` filter reuses
   the same Redis connection the basket module registers.
2. Two SQL Server databases are used now:
   - `DefaultConnection` — products (`ECommerceDB2`)
   - `IdentityConnection` — identity (`ECommerceIdentityDB`)

   Both are migrated automatically on startup (`dbContext.Database.MigrateAsync()`
   / `identityContext.Database.MigrateAsync()` in `Program.cs`), so no separate
   `dotnet ef database update` step is required — just make sure a migration has
   been added for `AppIdentityDbContext`:
   ```
   dotnet ef migrations add InitialIdentity -c AppIdentityDbContext -p E-Commerce.Persistence -s E-Commerce.API
   ```
3. Update `JwtSettings:Key` in `appsettings.json` before using this anywhere
   beyond a local demo — the checked-in value is a placeholder.
4. Open `E-Commerce.sln` and run `dotnet build`, or open it in Visual Studio / Rider.
5. Run the API — Swagger is available at `/swagger`. Use the "Authorize" button
   with `Bearer {token}` (the token returned by Login/Register) to call the
   protected `CurrentUser`/`Address` endpoints.
