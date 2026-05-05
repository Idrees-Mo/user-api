# UserApi — .NET Learning Project

> Written for a MEAN stack / Angular developer learning .NET as a backend.
> Every concept is compared to its Node/Express/Angular equivalent where helpful.

---

## Table of Contents

1. [What This Project Does](#what-this-project-does)
2. [Tech Stack](#tech-stack)
3. [Project Structure](#project-structure)
4. [File-by-File Explanation](#file-by-file-explanation)
   - [Program.cs](#programcs--your-appmoduletsserver-entrypoint)
   - [UserApi.csproj](#userapicsproj--your-packagejson)
   - [appsettings.json](#appsettingsjson--your-env--config-files)
   - [Properties/launchSettings.json](#propertieslaunchsettingsjson--your-angular-json-serve-config)
   - [Models/User.cs](#modelsusercs--your-mongoose-schema--interface)
   - [Data/AppDbContext.cs](#dataappdbcontextcs--your-mongoose-connection--model-registry)
   - [DTOs/CreateUserDto.cs & UserDto.cs](#dtoscreateuserdtocs--userdtocs--your-request--response-interfaces)
   - [Services/UserService.cs](#servicesuserservicecs--your-service-layer)
   - [Controllers/UsersController.cs](#controllersuserscontrollercs--your-express-router--controller)
5. [How a Request Flows Through the App](#how-a-request-flows-through-the-app)
6. [Key .NET Concepts Explained](#key-net-concepts-explained)
   - [Dependency Injection](#dependency-injection)
   - [Async / Await](#async--await)
   - [Entity Framework Core (EF Core)](#entity-framework-core-ef-core)
   - [CORS](#cors)
7. [Daily Dev Commands](#daily-dev-commands)
8. [API Reference](#api-reference)
9. [What to Learn Next](#what-to-learn-next)

---

## What This Project Does

A simple REST API that lets you **list** and **create** users. It is backed by a SQLite database file (`users.db`) that lives in the project folder. An Angular frontend running on `http://localhost:4200` talks to this API on `http://localhost:5190`.

---

## Tech Stack

| .NET Piece             | What You Know From Node/Angular        |
| ---------------------- | -------------------------------------- |
| ASP.NET Core (Web API) | Express.js                             |
| Entity Framework Core  | Mongoose / TypeORM                     |
| SQLite                 | MongoDB (local file instead of server) |
| C#                     | TypeScript (very similar syntax)       |
| `dotnet run`           | `node index.js` / `ng serve`           |
| `dotnet build`         | `tsc` / `npm run build`                |
| NuGet packages         | npm packages                           |
| `.csproj`              | `package.json`                         |
| `appsettings.json`     | `.env` file                            |

---

## Project Structure

```
UserApi/
├── Controllers/
│   └── UsersController.cs      ← Route handlers (like Express router)
├── Data/
│   └── AppDbContext.cs          ← Database context (like Mongoose connection)
├── DTOs/
│   ├── CreateUserDto.cs         ← Shape of incoming POST body
│   └── UserDto.cs               ← Shape of outgoing response
├── Models/
│   └── User.cs                  ← Database entity / table definition
├── Services/
│   └── UserService.cs           ← Business logic layer (currently unused by controller)
├── Properties/
│   └── launchSettings.json      ← Dev server port config
├── Program.cs                   ← App entry point and startup config
├── UserApi.csproj               ← Project / dependency manifest
├── appsettings.json             ← App configuration (connection strings, logging)
└── users.db                     ← SQLite database file (auto-created on first run)
```

---

## File-by-File Explanation

---

### `Program.cs` — Your AppModule.ts/server entry point

```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
```

- `builder` is where you **register services** (think: `providers` in Angular's `AppModule`, or `app.use()` in Express).
- Everything you add to `builder.Services` becomes available via **Dependency Injection** throughout the app.

```csharp
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
```

- Reads `"DefaultConnection"` from `appsettings.json` (equivalent to `process.env.DB_URL`).
- The `??` operator means "if null, throw an error" — fail fast at startup rather than silently.

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));
```

- Registers the database context so any class can request it via DI.
- `UseSqlite(...)` sets SQLite as the database provider. You could swap this for `UseSqlServer(...)` to connect to SQL Server later.

```csharp
builder.Services.AddControllers();
```

- Scans the project for all classes decorated with `[ApiController]` and registers their routes.
- This is equivalent to `app.use('/api', router)` in Express, but automatic.

```csharp
builder.Services.AddSingleton<UserService>();
```

- Registers `UserService` as a singleton (one instance shared by everyone).
- Three DI lifetimes exist: `AddSingleton` (one for app lifetime), `AddScoped` (one per HTTP request), `AddTransient` (new one every injection). For a stateless service, `AddScoped` is usually the right choice.

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

- Allows your Angular dev server to call this API (browser CORS restriction bypass).

```csharp
var app = builder.Build();
app.UseCors("AllowAngularDev");
```

- `app.Build()` locks in registrations and creates the app — similar to bootstrapping Angular.
- `app.UseCors(...)` plugs CORS into the **middleware pipeline** (like `app.use(cors())` in Express).
- **Middleware order matters** — CORS must come before controller routing.

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}
```

- On every startup, checks if `users.db` and its tables exist. If not, creates them automatically.
- This is handy for local dev. In production you would use **Migrations** instead.

```csharp
app.MapControllers();
app.Run();
```

- Maps all controller routes and starts the HTTP server.

---

### `UserApi.csproj` — Your `package.json`

```xml
<TargetFramework>net10.0</TargetFramework>
<Nullable>enable</Nullable>
<ImplicitUsings>enable</ImplicitUsings>
```

- `net10.0` is like `"engines": { "node": "20" }` — targets .NET 10.
- `Nullable>enable` turns on strict null-checking (like `"strict": true` in `tsconfig.json`).
- `ImplicitUsings>enable` auto-imports common namespaces so you don't have to `using System;` everywhere.

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.7" />
```

- NuGet package references work exactly like npm `dependencies` in `package.json`.
- `dotnet restore` = `npm install`.

---

### `appsettings.json` — Your `.env` / config files

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=users.db"
  }
}
```

- `Data Source=users.db` tells SQLite to use a file named `users.db` in the project directory.
- For SQL Server it would look like: `"Server=localhost;Database=UsersDb;Trusted_Connection=True;"`
- `appsettings.Development.json` overrides `appsettings.json` when `ASPNETCORE_ENVIRONMENT=Development` — same idea as having separate `.env.development` and `.env.production` files.

---

### `Properties/launchSettings.json` — Your `angular.json` serve config

```json
"applicationUrl": "http://localhost:5190"
```

- Sets which port the dev server listens on.
- Change the number here if you need a different port.
- The `https` profile also registers port 7250 for HTTPS in dev (optional).

---

### `Models/User.cs` — Your Mongoose Schema / TypeScript Interface

```csharp
public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}
```

- This is the **database entity** — it maps directly to the `Users` table.
- `{ get; set; }` is C# property syntax. Think of it as a TypeScript class with getters/setters auto-generated.
- EF Core sees this class and creates a table with columns `Id` (auto-increment primary key) and `Name` (TEXT).

**TypeScript equivalent:**

```typescript
interface User {
  id: number;
  name: string;
}
```

---

### `Data/AppDbContext.cs` — Your Mongoose connection & model registry

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users { get; set; }
}
```

- `DbContext` is EF Core's central class — it manages the database connection and tracks changes to entities.
- `DbSet<User> Users` represents the `Users` table. You query it like `_context.Users.ToListAsync()`.
- The constructor takes `DbContextOptions` — this is how DI passes the connection string configuration in.

**Node/Mongoose equivalent:**

```typescript
mongoose.connect(process.env.DB_URL);
const UserModel = mongoose.model("User", userSchema);
```

---

### `DTOs/CreateUserDto.cs` & `UserDto.cs` — Your request/response interfaces

**CreateUserDto** (incoming POST body):

```csharp
public class CreateUserDto
{
    [Required]
    [MinLength(2)]
    public string? Name { get; set; }
}
```

- `[Required]` and `[MinLength(2)]` are **Data Annotations** — validation decorators.
- `[ApiController]` on the controller auto-validates these and returns a 400 Bad Request if they fail (no manual check needed).
- This is your incoming shape — like a TypeScript interface for `req.body`.

**UserDto** (outgoing response):

```csharp
public class UserDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
}
```

- This controls exactly what the API returns to the client — never expose the raw database entity directly.
- Same pattern as mapping a Mongoose document to a plain response object before sending.

---

### `Services/UserService.cs` — Your service layer

```csharp
public class UserService
{
    private static List<User> _users = new() { ... };

    public List<User> GetAll() => _users;
    public User Add(User user) { ... }
}
```

- This was the **original in-memory implementation** before EF Core was added.
- It is still registered in `Program.cs` (`AddSingleton<UserService>`) but the controller no longer uses it — the controller now talks directly to EF Core.
- In a real app, the controller should call the service, and the service should call the database. That separation keeps business logic out of controllers.
- This is the same Service pattern you use in Angular (`@Injectable` services).

---

### `Controllers/UsersController.cs` — Your Express router + controller

```csharp
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
```

- `[ApiController]` enables automatic model validation, binding, and error responses.
- `[Route("api/[controller]")]` sets the base route. `[controller]` is replaced with the class name minus "Controller", so this becomes `api/users`.
- In Express this is `router.get('/api/users', ...)`.

```csharp
public UsersController(AppDbContext context, ILogger<UsersController> logger)
{
    _context = context;
    _logger = logger;
}
```

- The constructor receives `AppDbContext` and `ILogger` via **Dependency Injection** automatically.
- You never `new AppDbContext()` manually — .NET wires it up for you based on what you registered in `Program.cs`.

```csharp
[HttpGet]
public async Task<IActionResult> Get()
{
    var users = await _context.Users
        .Select(u => new UserDto { Id = u.Id, Name = u.Name })
        .ToListAsync();

    return Ok(users);
}
```

- `[HttpGet]` maps to `GET api/users`.
- `_context.Users.Select(...).ToListAsync()` is a LINQ query that translates to `SELECT Id, Name FROM Users`.
- `.Select(u => new UserDto {...})` projects the result — like `.map()` in JavaScript.
- `Ok(users)` returns HTTP 200 with JSON body — like `res.json(users)` in Express.

```csharp
[HttpPost]
public async Task<IActionResult> Post([FromBody] CreateUserDto dto)
{
    var user = new User { Name = dto.Name };
    _context.Users.Add(user);
    await _context.SaveChangesAsync();
    return Ok(new UserDto { Id = user.Id, Name = user.Name });
}
```

- `[FromBody]` reads the JSON request body and maps it to `CreateUserDto` — like `req.body` in Express.
- `_context.Users.Add(user)` stages the insert (nothing hits the DB yet).
- `SaveChangesAsync()` commits — equivalent to `await user.save()` in Mongoose.

---

## How a Request Flows Through the App

```
Angular (localhost:4200)
    │
    │  HTTP GET /api/users
    ▼
ASP.NET Core Middleware Pipeline (Program.cs)
    │  → CORS middleware checks origin
    │  → Routing middleware matches URL to controller
    ▼
UsersController.Get()
    │  → Calls _context.Users.Select(...).ToListAsync()
    ▼
AppDbContext (EF Core)
    │  → Translates LINQ to SQL: SELECT "Id", "Name" FROM "Users"
    ▼
SQLite (users.db file)
    │  → Returns rows
    ▼
EF Core maps rows → List<UserDto>
    ▼
Controller returns Ok(users)
    ▼
JSON response → Angular
```

---

## Key .NET Concepts Explained

### Dependency Injection

In Angular you write:

```typescript
constructor(private userService: UserService) {}
```

In .NET you write exactly the same pattern:

```csharp
public UsersController(AppDbContext context, ILogger<UsersController> logger)
```

The difference is that in Angular, `@Injectable` registers the service. In .NET, you register in `Program.cs` with `builder.Services.Add...()`. The framework then wires everything up automatically.

---

### Async / Await

C# async/await is identical in concept to JavaScript async/await:

```javascript
// JavaScript
const users = await UserModel.find();
res.json(users);
```

```csharp
// C#
var users = await _context.Users.ToListAsync();
return Ok(users);
```

`Task<IActionResult>` is C#'s equivalent of a `Promise<Response>`.

---

### Entity Framework Core (EF Core)

EF Core is an ORM — it lets you write C# instead of raw SQL.

| EF Core                             | Mongoose equivalent                                          |
| ----------------------------------- | ------------------------------------------------------------ |
| `DbContext`                         | `mongoose.connection`                                        |
| `DbSet<User>`                       | `UserModel`                                                  |
| `_context.Users.ToListAsync()`      | `UserModel.find()`                                           |
| `_context.Users.Add(user)`          | `new UserModel(data)`                                        |
| `_context.SaveChangesAsync()`       | `user.save()`                                                |
| `EnsureCreated()`                   | Auto-creating collections (Mongoose does this automatically) |
| Migrations (`dotnet ef migrations`) | `mongoose-migrate` / schema versioning                       |

---

### CORS

In Express you do:

```javascript
app.use(cors({ origin: "http://localhost:4200" }));
```

In .NET you do:

```csharp
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAngularDev", policy =>
        policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod());
});
app.UseCors("AllowAngularDev");
```

Same concept — two steps: register the policy, then apply it in the middleware pipeline.

---

## Daily Dev Commands

```bash
# Start development server (manual restart required after changes)
dotnet run

# Start with auto-restart on file change (recommended while learning)
dotnet watch run

# Build only (check for compile errors without running)
dotnet build

# Restore NuGet packages (like npm install)
dotnet restore

# Find what is using port 5190
lsof -nP -iTCP:5190 -sTCP:LISTEN

# Kill process by PID (replace 12345)
kill 12345
```

---

## API Reference

### GET /api/users

Returns all users.

**Response 200:**

```json
[{ "id": 1, "name": "John" }]
```

---

### POST /api/users

Creates a new user.

**Request body:**

```json
{ "name": "Alice" }
```

**Response 200:**

```json
{ "id": 2, "name": "Alice" }
```

**Response 400** (if name is missing or too short):

```json
{
  "errors": {
    "Name": ["The Name field is required."]
  }
}
```

---

## What to Learn Next

Follow these in order — each builds on the previous one.

---

### Step 1 — Complete CRUD (most immediate)

You have GET and POST. Add PUT and DELETE to finish the standard REST set.

```csharp
// PUT api/users/1
[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] CreateUserDto dto)
{
    var user = await _context.Users.FindAsync(id);
    if (user == null) return NotFound();

    user.Name = dto.Name;
    await _context.SaveChangesAsync();
    return Ok(new UserDto { Id = user.Id, Name = user.Name });
}

// DELETE api/users/1
[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var user = await _context.Users.FindAsync(id);
    if (user == null) return NotFound();

    _context.Users.Remove(user);
    await _context.SaveChangesAsync();
    return NoContent(); // HTTP 204 — like res.status(204).send()
}
```

**Angular equivalent:** Adding `.put()` and `.delete()` methods to your `UserService`.

---

### Step 2 — Move DB logic into the Service layer

Right now your controller talks to EF Core directly. The proper pattern is:

```
Controller  →  Service  →  DbContext (EF Core)  →  Database
```

This keeps business logic out of controllers, exactly like Angular services keep logic out of components.

**What to do:**

1. Inject `AppDbContext` into `UserService` instead of `UserService` being in-memory.
2. Move the `GetAll`, `Add`, `Update`, `Delete` methods there.
3. Change `UserService` registration from `AddSingleton` to `AddScoped` (one per HTTP request, same lifetime as DbContext).
4. Have the controller call `_userService.GetAll()` instead of `_context.Users` directly.

---

### Step 3 — EF Core Migrations (proper schema versioning)

Right now `EnsureCreated()` creates the DB on first run but **cannot update it** if you add a new column. Migrations solve this — they are like Git commits for your database schema.

```bash
# One-time tool install
dotnet tool install --global dotnet-ef

# Create your first migration (snapshot of current schema)
dotnet ef migrations add InitialCreate

# Apply it to the database
dotnet ef database update
```

After this, every time you change a Model:

```bash
dotnet ef migrations add AddEmailToUser
dotnet ef database update
```

**Node equivalent:** Knex migrations / Mongoose `migrate-mongo`.

---

### Step 4 — Add Swagger UI (interactive API docs)

Swagger gives you a browser-based UI to test your endpoints without Postman. The package is already referenced in your `.csproj`.

Add to `Program.cs`:

```csharp
builder.Services.AddOpenApi(); // already there if using .NET 10 template

// then after app.Build():
app.MapOpenApi();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/openapi/v1.json", "UserApi v1"));
```

Then open: `http://localhost:5190/swagger`

---

### Step 5 — Environment-specific configuration

Your `appsettings.Development.json` is already wired up but empty. Use it to override settings for dev only.

**Example:** use a different DB file in dev vs production:

`appsettings.json` (production default):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=/var/data/users.db"
  }
}
```

`appsettings.Development.json` (dev override):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=users.db"
  }
}
```

.NET automatically picks `appsettings.Development.json` when `ASPNETCORE_ENVIRONMENT=Development` (set in `launchSettings.json`).

**Angular equivalent:** `environment.ts` vs `environment.prod.ts`.

---

### Step 6 — Return proper HTTP status codes

Right now both endpoints return `Ok()` (HTTP 200) for everything. RESTful convention:

| Situation              | Method to return       | Status Code |
| ---------------------- | ---------------------- | ----------- |
| Success GET            | `Ok(data)`             | 200         |
| Success POST (created) | `CreatedAtAction(...)` | 201         |
| Success DELETE         | `NoContent()`          | 204         |
| Not found              | `NotFound()`           | 404         |
| Bad input              | `BadRequest(message)`  | 400         |

Change your POST to return 201:

```csharp
return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
```

---

### Step 7 — Switch to SQL Server (when you have one)

When you are ready for a real database, only two lines change:

In `Program.cs`, swap:

```csharp
options.UseSqlite(connectionString)
// to:
options.UseSqlServer(connectionString)
```

In `appsettings.json`, swap:

```json
"DefaultConnection": "Server=localhost;Database=UsersDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

Everything else — models, EF queries, services, controllers — stays exactly the same. That is the power of EF Core abstracting the database.

---

### Step 8 — Global error handling (instead of try/catch everywhere)

Instead of wrapping every controller method in try/catch, add a single global handler in `Program.cs`:

```csharp
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred." });
    });
});
```

**Express equivalent:** `app.use((err, req, res, next) => { res.status(500).json(...) })`.

---

### Suggested Learning Order Summary

```
1. ✅ GET + POST (done)
2. → Add PUT + DELETE
3. → Move logic into UserService
4. → Switch to EF Migrations
5. → Add Swagger UI
6. → Proper HTTP status codes
7. → Global error handling
8. → SQL Server (when ready)
```
