## သင်ခန်းစာ ၃၄ — User CRUD ကို အရင်တည်ဆောက်ပြီး Data Flow နားလည်ခြင်း

အရင်အခန်းတွေမှာ Database Access၊ Service၊ Validation၊ Error Handling၊ Logging နဲ့ Configuration တို့ကို တစ်ပိုင်းချင်း လေ့လာခဲ့တယ်။ ဒီအခန်းမှာ အဲဒီအပိုင်းတွေကို ပေါင်းပြီး **User Data ဖန်တီးခြင်း၊ ဖတ်ခြင်း၊ ပြင်ခြင်းနဲ့ ဖျက်ခြင်း** ကို အစအဆုံး တည်ဆောက်မယ်။

### ၁။ ဒီအခန်းမှာ တည်ဆောက်မယ့်အရာ

မူလ users Table မှာ password_hash မဖြစ်မနေလိုပေမယ့် Password Hashing ကို မသင်ရသေးဘူး။ ဒါကြောင့် **user_crud_demo Table သီးခြားသုံးပြီး Phone Number နဲ့ Display Name ကိုသာ စီမံမယ်။** Auth Account အတု မဖန်တီးဘူး။

| Method | Endpoint | လုပ်ဆောင်ချက် |
| --- | --- | --- |
| GET | /api/user-crud-demo/users | နောက်ဆုံး Records ၅၀ |
| GET | /api/user-crud-demo/users/{id} | တစ်ယောက်ဖတ် |
| POST | /api/user-crud-demo/users | ဖန်တီး |
| PUT | /api/user-crud-demo/users/{id} | Fields နှစ်ခုလုံးပြင် |
| DELETE | /api/user-crud-demo/users/{id} | ဖျက် |

Development မှာသာ အသုံးပြုမယ်။ Production User Management အတွက် Authorization ကို နောက်အခန်းတွေမှာ တည်ဆောက်မယ်။

### ၂။ Learning Objectives

- Controller → Service → Repository → Database Flow ရေးနိုင်မယ်။
- Create / Update Validation သုံးနိုင်မယ်။
- Missing Record ကို 404၊ Duplicate Phone ကို 409 ပြန်နိုင်မယ်။
- Unexpected Database Errors ကို Global Handler ဆီ ဆက်ပို့နိုင်မယ်။

### ၃။ Create Flow

Controller က Request လက်ခံ၊ Service က Validate / Trim လုပ်၊ Repository က Parameterized INSERT လုပ်၊ Database က Row ပြန်၊ Service က DTO Map လုပ်၊ Controller က 201 ပြန်မယ်။ Phone ထပ်ရင် Unique Constraint က တားပြီး Service က Expected Conflict အဖြစ် ပြောင်းမယ်။

### ၄။ Controller လိုအပ်ချက်ကို အရင်ကြည့်မယ်

```csharp
await userService.GetAllAsync(ct);
await userService.GetByIdAsync(id, ct);
await userService.CreateAsync(request, ct);
await userService.UpdateAsync(id, request, ct);
await userService.DeleteAsync(id, ct);
```

ဒါက Preview ဖြစ်တယ်။ Methods ငါးခုအတွက် Supporting Types နဲ့ Database ကို အရင်ရေးမယ်။

### ၅။ Demo Table ဖန်တီးမယ်

Docker PostgreSQL Port 5433၊ authcourse Database ကို Admin နဲ့ ချိတ်ပါ။ Script ကို database/user_crud_demo.sql အဖြစ် သိမ်းနိုင်တယ်။ Table ရှိပြီးသားဆို CREATE ထပ်မလုပ်ပါနဲ့။

```sql
CREATE TABLE public.user_crud_demo
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    phone_number TEXT NOT NULL,
    display_name TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT uq_user_crud_demo_phone
        UNIQUE (phone_number),
    CONSTRAINT ck_user_crud_demo_phone
        CHECK (char_length(btrim(phone_number)) BETWEEN 1 AND 30),
    CONSTRAINT ck_user_crud_demo_display_name
        CHECK (char_length(btrim(display_name)) BETWEEN 1 AND 100)
);

GRANT SELECT, INSERT, UPDATE, DELETE
ON TABLE public.user_crud_demo
TO authcourse_app;
```

မူလ Auth Tables မပြောင်းရဘူး။ Phone Format နဲ့ Login Normalization ကို Chapter 45 မှာ သီးခြားလေ့လာမယ်။ ယခု Nonblank / Length ကိုသာ စစ်မယ်။

### ၆။ Request နဲ့ Response

Contracts/UserCrudDemo/SaveDemoUserRequest.cs—

```csharp
namespace AuthCourse.Api.Contracts.UserCrudDemo;

public sealed record SaveDemoUserRequest(
    string PhoneNumber,
    string DisplayName);
```

Create နဲ့ Update နှစ်ခုလုံး Fields တူလို့ ဒီ Demo မှာ Request တစ်ခု မျှဝေသုံးတယ်။ Contracts/UserCrudDemo/DemoUserResponse.cs—

```csharp
namespace AuthCourse.Api.Contracts.UserCrudDemo;

public sealed record DemoUserResponse(
    long Id,
    string PhoneNumber,
    string DisplayName);
```

### ၇။ Validator

Features/UserCrudDemo/SaveDemoUserRequestValidator.cs—

```csharp
using AuthCourse.Api.Contracts.UserCrudDemo;
using FluentValidation;

namespace AuthCourse.Api.Features.UserCrudDemo;

public sealed class SaveDemoUserRequestValidator
    : AbstractValidator<SaveDemoUserRequest>
{
    public SaveDemoUserRequestValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Phone number is required.")
            .Must(value => value.Trim().Length <= 30)
                .WithMessage(
                    "Phone number must not exceed 30 characters.");

        RuleFor(x => x.DisplayName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Display name is required.")
            .Must(value => value.Trim().Length <= 100)
                .WithMessage(
                    "Display name must not exceed 100 characters.");
    }
}
```

Required မအောင်မြင်ရင် အဲဒီ Rule Chain ရဲ့ Trim ကို ဆက်မခေါ်ဘူး။ Validator က Value မပြောင်းလို့ Service မှာ Trim ဆက်လုပ်မယ်။

### ၈။ Database Model

Features/UserCrudDemo/DemoUser.cs—

```csharp
namespace AuthCourse.Api.Features.UserCrudDemo;

public sealed class DemoUser
{
    public long Id { get; set; }
    public string PhoneNumber { get; set; } = "";
    public string DisplayName { get; set; } = "";
}
```

Startup မှာ မူလ Underscore Mapping ကို ဆက်ထားပါ။

```csharp
DefaultTypeMap.MatchNamesWithUnderscores = true;
```

phone_number နဲ့ display_name ကို PascalCase Properties တွေဆီ Map လုပ်ဖို့ပါ။

### ၉။ Repository Interface

Features/UserCrudDemo/IDemoUserRepository.cs—

```csharp
namespace AuthCourse.Api.Features.UserCrudDemo;

public interface IDemoUserRepository
{
    Task<IReadOnlyList<DemoUser>> GetAllAsync(
        CancellationToken ct = default);
    Task<DemoUser?> GetByIdAsync(
        long id, CancellationToken ct = default);
    Task<DemoUser> CreateAsync(
        string phoneNumber, string displayName,
        CancellationToken ct = default);
    Task<DemoUser?> UpdateAsync(
        long id, string phoneNumber, string displayName,
        CancellationToken ct = default);
    Task<bool> DeleteAsync(
        long id, CancellationToken ct = default);
}
```

GetAll က Empty List ဖြစ်နိုင်တယ်။ GetById / Update က Row မရှိရင် null ပြန်မယ်။ Create က အောင်မြင်ရင် Row ပြန်ပြီး SQL Fail ရင် Exception ဖြစ်မယ်။ Delete က Affected Row ရှိမရှိကို bool ပြန်မယ်။

### ၁၀။ Repository Implementation

Features/UserCrudDemo/DemoUserRepository.cs—

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.UserCrudDemo;

public sealed class DemoUserRepository(
    DbSession dbSession) : IDemoUserRepository
{
    public async Task<IReadOnlyList<DemoUser>> GetAllAsync(
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, phone_number, display_name
            FROM public.user_crud_demo
            ORDER BY id DESC
            LIMIT 50;
            """;

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            transaction: dbSession.Transaction,
            cancellationToken: ct);

        var users =
            await connection.QueryAsync<DemoUser>(command);

        return users.AsList();
    }

    public async Task<DemoUser?> GetByIdAsync(
        long id,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT id, phone_number, display_name
            FROM public.user_crud_demo
            WHERE id = @Id;
            """;

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new { Id = id },
            transaction: dbSession.Transaction,
            cancellationToken: ct);

        return await connection
            .QuerySingleOrDefaultAsync<DemoUser>(command);
    }

    public async Task<DemoUser> CreateAsync(
        string phoneNumber,
        string displayName,
        CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO public.user_crud_demo (
                phone_number,
                display_name
            )
            VALUES (
                @PhoneNumber,
                @DisplayName
            )
            RETURNING id, phone_number, display_name;
            """;

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new
            {
                PhoneNumber = phoneNumber,
                DisplayName = displayName
            },
            transaction: dbSession.Transaction,
            cancellationToken: ct);

        return await connection
            .QuerySingleAsync<DemoUser>(command);
    }

    public async Task<DemoUser?> UpdateAsync(
        long id,
        string phoneNumber,
        string displayName,
        CancellationToken ct = default)
    {
        const string sql = """
            UPDATE public.user_crud_demo
            SET
                phone_number = @PhoneNumber,
                display_name = @DisplayName,
                updated_at = CURRENT_TIMESTAMP
            WHERE id = @Id
            RETURNING id, phone_number, display_name;
            """;

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new
            {
                Id = id,
                PhoneNumber = phoneNumber,
                DisplayName = displayName
            },
            transaction: dbSession.Transaction,
            cancellationToken: ct);

        return await connection
            .QuerySingleOrDefaultAsync<DemoUser>(command);
    }

    public async Task<bool> DeleteAsync(
        long id,
        CancellationToken ct = default)
    {
        const string sql = """
            DELETE FROM public.user_crud_demo
            WHERE id = @Id;
            """;

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new { Id = id },
            transaction: dbSession.Transaction,
            cancellationToken: ct);

        var affectedRows =
            await connection.ExecuteAsync(command);

        return affectedRows > 0;
    }
}
```

GetAll က အကန့်အသတ်မရှိ မဖတ်ဘဲ နောက်ဆုံး ၅၀ ကို ယူတယ်။ Pagination အပြည့်အစုံ မဟုတ်သေးဘူး။ Update က UPDATE RETURNING နဲ့ Row ရှိမရှိ သိလို့ အရင် SELECT သီးခြားမလိုဘူး။ Delete မှာ ExecuteAsync ရဲ့ Affected Row Count ကို အသုံးပြုတယ်။

### ၁၁။ Explicit Transaction မစသေးသည့်အကြောင်း

လက်ရှိ Write တစ်ခုစီ SQL Statement တစ်ကြောင်းပဲရှိပြီး PostgreSQL က Statement Atomicity ကို ပေးပြီးသားဖြစ်တယ်။ ဒီ Service မှာ UnitOfWork မထည့်သေးဘူး။ နောက် Related Operations များကို All-or-nothing လုပ်ဖို့လိုရင် Shared DbSession ကို သုံးထားတဲ့ Repository ပေါ်မှာ Transaction Boundary ထည့်နိုင်တယ်။

### ၁၂။ Write Results

Features/UserCrudDemo/DemoUserWriteResult.cs—

```csharp
using AuthCourse.Api.Contracts.UserCrudDemo;

namespace AuthCourse.Api.Features.UserCrudDemo;

public abstract record DemoUserWriteResult
{
    public sealed record Success(
        DemoUserResponse User) : DemoUserWriteResult;
    public sealed record Invalid(
        string Message) : DemoUserWriteResult;
    public sealed record NotFound : DemoUserWriteResult;
    public sealed record DuplicatePhone : DemoUserWriteResult;
}
```

Create နဲ့ Update က Success / Invalid / Duplicate ဖြစ်နိုင်တယ်။ Update က Record မရှိခြင်းပါ ဖြစ်နိုင်တယ်။ Result က HTTP ကို မဆုံးဖြတ်ဘူး။

### ၁၃။ Service Interface

Features/UserCrudDemo/IDemoUserService.cs—

```csharp
using AuthCourse.Api.Contracts.UserCrudDemo;

namespace AuthCourse.Api.Features.UserCrudDemo;

public interface IDemoUserService
{
    Task<IReadOnlyList<DemoUserResponse>> GetAllAsync(
        CancellationToken ct = default);
    Task<DemoUserResponse?> GetByIdAsync(
        long id, CancellationToken ct = default);
    Task<DemoUserWriteResult> CreateAsync(
        SaveDemoUserRequest request,
        CancellationToken ct = default);
    Task<DemoUserWriteResult> UpdateAsync(
        long id, SaveDemoUserRequest request,
        CancellationToken ct = default);
    Task<bool> DeleteAsync(
        long id, CancellationToken ct = default);
}
```

### ၁၄။ Service Implementation

Features/UserCrudDemo/DemoUserService.cs—

```csharp
using AuthCourse.Api.Contracts.UserCrudDemo;
using FluentValidation;
using Npgsql;

namespace AuthCourse.Api.Features.UserCrudDemo;

public sealed class DemoUserService(
    IDemoUserRepository userRepository,
    IValidator<SaveDemoUserRequest> validator,
    ILogger<DemoUserService> logger) : IDemoUserService
{
    public async Task<IReadOnlyList<DemoUserResponse>> GetAllAsync(
        CancellationToken ct = default)
    {
        var users = await userRepository.GetAllAsync(ct);
        return users.Select(ToResponse).ToArray();
    }

    public async Task<DemoUserResponse?> GetByIdAsync(
        long id,
        CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(id, ct);
        return user is null ? null : ToResponse(user);
    }

    public async Task<DemoUserWriteResult> CreateAsync(
        SaveDemoUserRequest request,
        CancellationToken ct = default)
    {
        var validation =
            await validator.ValidateAsync(request, ct);

        if (!validation.IsValid)
        {
            return new DemoUserWriteResult.Invalid(
                validation.Errors[0].ErrorMessage);
        }

        try
        {
            var user = await userRepository.CreateAsync(
                request.PhoneNumber.Trim(),
                request.DisplayName.Trim(),
                ct);

            logger.LogInformation(
                "Demo user created. UserId: {UserId}", user.Id);

            return new DemoUserWriteResult.Success(
                ToResponse(user));
        }
        catch (PostgresException exception)
            when (IsDuplicatePhone(exception))
        {
            return new DemoUserWriteResult.DuplicatePhone();
        }
    }

    public async Task<DemoUserWriteResult> UpdateAsync(
        long id,
        SaveDemoUserRequest request,
        CancellationToken ct = default)
    {
        var validation =
            await validator.ValidateAsync(request, ct);

        if (!validation.IsValid)
        {
            return new DemoUserWriteResult.Invalid(
                validation.Errors[0].ErrorMessage);
        }

        try
        {
            var user = await userRepository.UpdateAsync(
                id,
                request.PhoneNumber.Trim(),
                request.DisplayName.Trim(),
                ct);

            if (user is null)
            {
                return new DemoUserWriteResult.NotFound();
            }

            logger.LogInformation(
                "Demo user updated. UserId: {UserId}", user.Id);

            return new DemoUserWriteResult.Success(
                ToResponse(user));
        }
        catch (PostgresException exception)
            when (IsDuplicatePhone(exception))
        {
            return new DemoUserWriteResult.DuplicatePhone();
        }
    }

    public async Task<bool> DeleteAsync(
        long id,
        CancellationToken ct = default)
    {
        var deleted = await userRepository.DeleteAsync(id, ct);

        if (deleted)
        {
            logger.LogInformation(
                "Demo user deleted. UserId: {UserId}", id);
        }

        return deleted;
    }

    private static bool IsDuplicatePhone(
        PostgresException exception)
    {
        return exception.SqlState
                == PostgresErrorCodes.UniqueViolation
            && exception.ConstraintName
                == "uq_user_crud_demo_phone";
    }

    private static DemoUserResponse ToResponse(DemoUser user)
    {
        return new DemoUserResponse(
            user.Id, user.PhoneNumber, user.DisplayName);
    }
}
```

### ၁၅။ Duplicate Phone ကို Constraint နဲ့ စစ်ခြင်း

Phone ရှိမရှိ ကြို SELECT လုပ်ထားလည်း Requests နှစ်ခု တစ်ပြိုင်နက် Insert လုပ်နိုင်တယ်။ နောက်ဆုံး Integrity ကို Unique Constraint က ထိန်းရမယ်။ SqlState ကို UniqueViolation နဲ့စစ်ပြီး ConstraintName ကို uq_user_crud_demo_phone နဲ့ပါ တိုက်ထားတယ်။ Error Message စာသားကို Parse မလုပ်ဘူး။ SQL၊ Permission နဲ့ Network Errors အားလုံးကို Duplicate လို့ မပြောင်းထားဘူး။

### ၁၆။ DI Registration

Program.cs မှာ Contracts.UserCrudDemo၊ Features.UserCrudDemo နဲ့ FluentValidation Namespaces ကို Import လုပ်ပြီး Build မတိုင်မီ—

```csharp
builder.Services.AddScoped<
    IValidator<SaveDemoUserRequest>,
    SaveDemoUserRequestValidator>();

builder.Services.AddScoped<
    IDemoUserRepository,
    DemoUserRepository>();

builder.Services.AddScoped<
    IDemoUserService,
    DemoUserService>();
```

မူလ NpgsqlDataSource၊ DbSession နဲ့ အခြား Feature Registrations တွေ ဆက်ထားရမယ်။

### ၁၇။ Controller ဆီ ပြန်လာမယ်

Controllers/UserCrudDemoController.cs—

```csharp
using AuthCourse.Api.Contracts.UserCrudDemo;
using AuthCourse.Api.Features.UserCrudDemo;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/user-crud-demo/users")]
public sealed class UserCrudDemoController(
    IDemoUserService userService,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpGet]
    public async Task<Results<
        Ok<IReadOnlyList<DemoUserResponse>>,
        NotFound>> GetAll(CancellationToken ct)
    {
        if (!environment.IsDevelopment())
        {
            return TypedResults.NotFound();
        }

        var users = await userService.GetAllAsync(ct);
        return TypedResults.Ok(users);
    }

    [HttpGet("{id:long}")]
    public async Task<Results<
        Ok<DemoUserResponse>,
        NotFound>> GetById(
            [FromRoute] long id,
            CancellationToken ct)
    {
        if (!environment.IsDevelopment())
        {
            return TypedResults.NotFound();
        }

        var user = await userService.GetByIdAsync(id, ct);

        if (user is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(user);
    }

    [HttpPost]
    public async Task<Results<
        Created<DemoUserResponse>,
        NotFound,
        ProblemHttpResult>> Create(
            [FromBody] SaveDemoUserRequest request,
            CancellationToken ct)
    {
        if (!environment.IsDevelopment())
        {
            return TypedResults.NotFound();
        }

        var result = await userService.CreateAsync(request, ct);

        return result switch
        {
            DemoUserWriteResult.Success success =>
                TypedResults.Created(
                    $"/api/user-crud-demo/users/{success.User.Id}",
                    success.User),
            _ => ToProblem(result)
        };
    }

    [HttpPut("{id:long}")]
    public async Task<Results<
        Ok<DemoUserResponse>,
        NotFound,
        ProblemHttpResult>> Update(
            [FromRoute] long id,
            [FromBody] SaveDemoUserRequest request,
            CancellationToken ct)
    {
        if (!environment.IsDevelopment())
        {
            return TypedResults.NotFound();
        }

        var result = await userService.UpdateAsync(
            id, request, ct);

        return result switch
        {
            DemoUserWriteResult.Success success =>
                TypedResults.Ok(success.User),
            DemoUserWriteResult.NotFound _ =>
                TypedResults.NotFound(),
            _ => ToProblem(result)
        };
    }

    [HttpDelete("{id:long}")]
    public async Task<Results<
        NoContent,
        NotFound>> Delete(
            [FromRoute] long id,
            CancellationToken ct)
    {
        if (!environment.IsDevelopment())
        {
            return TypedResults.NotFound();
        }

        var deleted = await userService.DeleteAsync(id, ct);

        if (!deleted)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.NoContent();
    }

    private static ProblemHttpResult ToProblem(
        DemoUserWriteResult result)
    {
        return result switch
        {
            DemoUserWriteResult.Invalid invalid =>
                TypedResults.Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Validation failed.",
                    detail: invalid.Message),
            DemoUserWriteResult.DuplicatePhone _ =>
                TypedResults.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Phone number already exists.",
                    detail: "Use a different phone number."),
            _ => throw new InvalidOperationException(
                "Unexpected demo user write result.")
        };
    }
}
```

### ၁၈။ HTTP Results

Collection အလွတ်ဆို Empty List နဲ့ 200 ပြန်မယ်။ Single Record မရှိရင် 404၊ Create အောင်မြင်ရင် Location Header နဲ့ 201၊ PUT အောင်မြင်ရင် Updated Row နဲ့ 200၊ Delete အောင်မြင်ရင် Body မပါသော 204 ပြန်မယ်။

PUT က Phone နဲ့ Display Name နှစ်ခုလုံး သတ်မှတ်ပေးတဲ့ Full Update ဖြစ်တယ်။ ထပ်ဖျက်ရင် ဒီ Contract အရ 404 ရနိုင်ပေမယ့် Resource ရဲ့ နောက်ဆုံးအခြေအနေက မရှိခြင်းအတိုင်းပဲ ဖြစ်တယ်။

### ၁၉။ Build နဲ့ Create

```powershell
dotnet build
```

```powershell
dotnet run --project src/AuthCourse.Api --launch-profile https
```

```http
POST /api/user-crud-demo/users
```

```json
{"phoneNumber":"09900000001","displayName":"CRUD Demo User"}
```

201၊ Generated ID နဲ့ Location Header ရရမယ်။ ID က 1 ဖြစ်မယ်လို့ မယူဆဘဲ မိမိရတဲ့ ID ကို နောက် Cases တွေမှာ သုံးပါ။

### ၂၀။ Read

```http
GET /api/user-crud-demo/users
GET /api/user-crud-demo/users/1
```

List မှာ နောက်ဆုံး ၅၀ အတွင်း Record ပါပြီး GetById မှာ User တစ်ယောက် ရရမယ်။ မရှိကြောင်းသေချာတဲ့ ID ဆို 404 ရရမယ်။

### ၂၁။ Update

```http
PUT /api/user-crud-demo/users/1
```

```json
{"phoneNumber":"09900000002","displayName":"Updated Demo User"}
```

200 ရပြီး GET ပြန်ခေါ်ရင် Data ပြောင်းရမယ်။

```sql
SELECT id, phone_number, display_name, created_at, updated_at
FROM public.user_crud_demo
WHERE id = 1;
```

### ၂၂။ Invalid နဲ့ Duplicate

Whitespace Phone နဲ့ POST ပို့ရင် 400 ဖြစ်ပြီး Write မလုပ်ရဘူး။ ရှိပြီးသား Phone နဲ့ Create ဆို 409 ဖြစ်ရမယ်။ Users နှစ်ယောက်ဖန်တီးပြီး တစ်ယောက်ရဲ့ Phone ကို နောက်တစ်ယောက် Phone နဲ့ တူအောင် Update လုပ်ရင် 409 ရပြီး မူလ Data မပြောင်းရဘူး။ မိမိလက်ရှိ Phone နဲ့ပဲ Update လုပ်တာတော့ Duplicate မဖြစ်သင့်ဘူး။

### ၂၃။ Delete

```http
DELETE /api/user-crud-demo/users/1
```

204 ရပြီး အဲဒီ ID နဲ့ GET ဆို 404 ရရမယ်။ ဒီ Demo က Hard Delete ဖြစ်တယ်။ Sessions / Audit နဲ့ ဆက်စပ်တဲ့ တကယ့် Auth Accounts မှာ ဒီ Delete ကို တိုက်ရိုက်မကူးသုံးရဘူး။

### ၂၄။ Debugger နဲ့ Flow ကြည့်ခြင်း

Controller Create၊ Service Repository Call နဲ့ Repository QuerySingleAsync မှာ Breakpoints ထားပါ။ Valid ဆို သုံးနေရာလုံးရောက်၊ Invalid ဆို Service မှာ ပြန်ထွက်၊ Duplicate ဆို Repository Error က Filtered Catch ကို ရောက်ပြီး Conflict ပြန်တာကို ကြည့်ပါ။

### ၂၅။ Design Decisions နဲ့ Best Practices

Auth Data နဲ့ Demo ကို ခွဲထားတယ်။ သိထားသော Constraint Conflict ကိုသာ Result ပြောင်းတယ်။ Phone / Display Name အစား Generated ID ကိုသာ Log ရေးတယ်။ Update Result နဲ့ Affected Row Count ကို သုံးတယ်။ HTTP Status ကို Controller ကသာ ဆုံးဖြတ်တယ်။

### ၂၆။ Common Mistakes

| ပြဿနာ | စစ်ရန် |
| --- | --- |
| Table မရှိ | Docker authcourse မှာ Script Run သလား |
| Permission denied | App Role Grants ရှိသလား |
| Phone / Name အလွတ် | Underscore Mapping ရှိသလား |
| Validator Resolve မရ | IValidator Registration ရှိသလား |
| Duplicate က 500 | Constraint Name ကိုက်သလား |
| Error အားလုံး 409 | Catch Filter ကျယ်လွန်းသလား |
| PUT မှာ Field ပျောက် | Fields နှစ်ခုလုံး ပို့သလား |
| Auth Login မရ | ဒီ Table က Auth Accounts မဟုတ်ဘူး |
| Production 404 | Controller က Development-only ဖြစ်တယ် |

### ၂၇။ လေ့ကျင့်ခန်းများ

1. Create → GetById → Update → GetById → Delete → GetById ကို အစဉ်လိုက် စမ်းပြီး Status Codes မှတ်ပါ။
2. Phone တူ Requests နှစ်ခု ပို့ပြီး Row တစ်ခုသာ ရှိကြောင်း စစ်ပါ။
3. Required Rule၊ INSERT SQL၊ TypedResults.Created၊ DTO Mapping နဲ့ Unique Constraint တို့ ဘယ် Layer မှာ ရှိသလဲ ဖြေပါ။

### ၂၈။ ပြီးဆုံးမှု Checklist

- [ ] Demo Table နဲ့ App Permissions ရှိတယ်။
- [ ] DTO / Validator / Model ရှိတယ်။
- [ ] Repository နဲ့ Service Methods ငါးခုစီ ရှိတယ်။
- [ ] Duplicate ကို သတ်မှတ်ထားတဲ့ Constraint နဲ့သာ ကိုင်တွယ်တယ်။
- [ ] Controller က HTTP Results ဆုံးဖြတ်တယ်။
- [ ] CRUD နဲ့ Invalid / Missing / Duplicate Cases စမ်းပြီးပြီ။
- [ ] Phone နဲ့ Display Name ကို Log မရေးဘူး။
- [ ] မူလ Auth Tables မပြောင်းဘူး။

Request မှ Database Write အထိနဲ့ Result မှ HTTP Response အထိ Flow ကို စုပေါင်းတည်ဆောက်ခဲ့တယ်။ ဤ Code ကို လက်ရှိ Project ပေါ်တွင် Build/Run စမ်းသပ်ထားခြင်း မရှိသေးပါ။ Cases များအတိုင်း အတည်ပြုရန် လိုအပ်သည်။

နောက် **Git Lab 03 — Pull Request & Code Review**၊ ပြီးရင် **Docker Lab 02 — API Containerization** ကို လေ့လာပြီးမှ Chapter 35 ဆက်မယ်။

### References

- [Dapper Official Repository](https://github.com/DapperLib/Dapper)
- [Npgsql PostgresException](https://www.npgsql.org/doc/api/Npgsql.PostgresException.html)
- [PostgreSQL Error Codes](https://www.postgresql.org/docs/17/errcodes-appendix.html)

[သင်ရိုးစာရင်း](./00-Tableof_Contents.md) · [အရင်အခန်း — Chapter 33](./33-Chapter%2033.md)
