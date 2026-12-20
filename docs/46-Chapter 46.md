## Chapter 46 — Register Flow နဲ့ Duplicate Account Handling

### ၄၆.၁။ Register API ၏ ရလဒ်များ

Chapter 44 မှ Self-registration Rules နှင့် Chapter 45 မှ Request Validator ကို သုံးပြီး POST /api/auth/register တည်ဆောက်မည်။

| အခြေအနေ | HTTP Status |
| --- | --- |
| Input မမှန် | 400 နှင့် Field Errors |
| Account သိမ်းပြီး ID ရ | 201 နှင့် User ID |
| Normalize လုပ်ထားသော ဖုန်းနံပါတ် ရှိပြီးသား | 409 Conflict |

Public Deployment တွင် Duplicate Response က Account ရှိမရှိ ဖော်ပြနိုင်ခြင်းကိုပါ ထည့်စဉ်းစားပါ။

### ၄၆.၂။ Controller

src/AuthCourse.Api/Controllers/AuthController.cs တွင် ရေးပါ။

```csharp
using AuthCourse.Api.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(RegisterService registerService)
    : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await registerService.RegisterAsync(
            request,
            cancellationToken);

        if (result.Errors.Count > 0)
        {
            return ValidationProblem(
                new ValidationProblemDetails(result.Errors)
                {
                    Status = StatusCodes.Status400BadRequest
                });
        }

        if (result.UserId is not long userId)
        {
            return Problem(
                title: "An account already exists for this phone number.",
                statusCode: StatusCodes.Status409Conflict);
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new { userId });
    }
}
```

Controller က Service Result ကို HTTP Response ပြောင်းပေးသည်။

### ၄၆.၃။ Register Service

API Project တွင် BCrypt Package ထည့်ပါ။

```powershell
dotnet add src/AuthCourse.Api/AuthCourse.Api.csproj package BCrypt.Net-Next --version 4.2.0
```

Features/Auth/RegisterService.cs တွင် ရေးပါ။

```csharp
using FluentValidation;
using BC = BCrypt.Net.BCrypt;

namespace AuthCourse.Api.Features.Auth;

public sealed record RegisterResult(
    long? UserId,
    Dictionary<string, string[]> Errors);

public sealed class RegisterService(
    IValidator<RegisterRequest> validator,
    UserRegistrationRepository users)
{
    public async Task<RegisterResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(
            request,
            cancellationToken);

        if (!validation.IsValid)
        {
            return new RegisterResult(
                UserId: null,
                Errors: validation.ToDictionary());
        }

        var phoneNumber = PhoneNumbers.Normalize(request.PhoneNumber);
        var displayName = request.DisplayName!.Trim();

        cancellationToken.ThrowIfCancellationRequested();

        var passwordHash = BC.HashPassword(
            request.Password!,
            workFactor: 12);

        var userId = await users.InsertSelfRegisteredUserAsync(
            phoneNumber,
            displayName,
            passwordHash,
            cancellationToken);

        return new RegisterResult(
            UserId: userId,
            Errors: new Dictionary<string, string[]>());
    }
}
```

Validate ပြီးမှ Phone နှင့် Display Name ကို ပြင်ဆင်သည်။ Password မူလတန်ဖိုးကို Hash ထုတ်ပြီး Repository ဆီ Hash ပို့သည်။

### ၄၆.၄။ Repository နှင့် Duplicate Handling

SELECT အရင်လုပ်ရုံဖြင့် Concurrent Requests ကို မတားနိုင်ပါ။ Insert အဆင့်တွင် Phone Unique Constraint ကို အသုံးပြုမည်။

Features/Auth/UserRegistrationRepository.cs တွင် ရေးပါ။

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Auth;

public sealed class UserRegistrationRepository(DbSession dbSession)
{
    public async Task<long?> InsertSelfRegisteredUserAsync(
        string phoneNumber,
        string displayName,
        string passwordHash,
        CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO public.users
                (phone_number, display_name, password_hash,
                 role, account_type, status, created_by)
            VALUES
                (@PhoneNumber, @DisplayName, @PasswordHash,
                 'USER', 'PREPAID', 'ACTIVE', NULL)
            ON CONFLICT ON CONSTRAINT uq_users_phone_number
                DO NOTHING
            RETURNING id;
            """;

        var connection = await dbSession.GetConnectionAsync(
            cancellationToken);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new
            {
                PhoneNumber = phoneNumber,
                DisplayName = displayName,
                PasswordHash = passwordHash
            },
            transaction: dbSession.Transaction,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<long?>(command);
    }
}
```

Insert အောင်လျှင် ID ရသည်။ Phone Constraint တိုက်မိလျှင် RETURNING မှ Row မထွက်၍ null ရသည်။ အခြား Database Errors များကို ပုံမှန် Error Handling ထံ ပို့သည်။ USER၊ PREPAID၊ ACTIVE နှင့် created_by NULL သည် Self-registration အတွက် သတ်မှတ်ထားသော တန်ဖိုးများ ဖြစ်သည်။

### ၄၆.၅။ DI ချိတ်ခြင်း

Program.cs တွင် Namespaces ထည့်ပါ။

```csharp
using AuthCourse.Api.Features.Auth;
using FluentValidation;
```

builder.Build() မခေါ်မီ ထည့်ပါ။

```csharp
builder.Services.AddScoped<
    IValidator<RegisterRequest>,
    RegisterRequestValidator>();

builder.Services.AddScoped<UserRegistrationRepository>();
builder.Services.AddScoped<RegisterService>();
```

Validator ကို Assembly Scanning ဖြင့် Register လုပ်ပြီးသားဆိုလျှင် Explicit Registration ထပ်မလိုပါ။ ယခင် DbSession နှင့် Controller Setup ကို ဆက်သုံးပါ။

### ၄၆.၆။ စမ်းသပ်ခြင်း

Development Database တွင် မသုံးရသေးသော နံပါတ်ကို ရွေးပါ။ URL Port ကို Startup Log နှင့် ကိုက်ညီစေပါ။

```http
POST https://localhost:7100/api/auth/register
Content-Type: application/json

{
  "phoneNumber": "+959123456789",
  "displayName": "Demo Learner",
  "password": "AuthCourse Demo Password 2026"
}
```

| စမ်းသပ်ချက် | မျှော်မှန်းရလဒ် |
| --- | --- |
| Valid Request | 201 နှင့် userId |
| တူသော Phone နံပါတ်ကို ရှေ့နောက် Space ထည့်ပြီး ထပ်ပို့ | 409 |
| Password အတိုလွန်းသည် | 400 |
| မသုံးရသေးသော Phone တစ်ခုကို Request နှစ်ခု တစ်ပြိုင်တည်းပို့ | 201 တစ်ခု၊ 409 တစ်ခု၊ Database Row တစ်ခု |

```sql
SELECT id, phone_number, role, account_type, status, created_by
FROM public.users
WHERE phone_number = '+959123456789';
```

USER၊ PREPAID၊ ACTIVE နှင့် created_by NULL ဖြစ်သင့်သည်။

### ၄၆.၇။ လေ့ကျင့်ခန်း

၁။ Phone တူပြီး Display Name ကွာသော Requests နှစ်ခု ပို့ပါ။ ပထမ Account အချက်အလက် ဆက်ရှိကြောင်း စစ်ပါ။  
၂။ RETURNING id ဖယ်ပါက Repository က Success နှင့် Conflict ကို ယခုပုံစံဖြင့် ခွဲနိုင်မနိုင် ရှင်းပြပါ။  
၃။ Concurrent Requests နှစ်ခုတွင် SELECT အရင်လုပ်ရုံဖြင့် Duplicate မတားနိုင်ပုံကို အဆင့်လိုက် ချရေးပါ။

နမူနာ C# နှင့် SQL ကို ဒီနေရာမှာ Build / Run မစမ်းသပ်ရသေးပါ။ ဇယားသည် Local Lab အတွက် မျှော်မှန်းရလဒ် ဖြစ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 47 — Password Hash သိမ်းခြင်းနဲ့ Verify လုပ်ခြင်း** ဖြစ်သည်။

### References

- [PostgreSQL 17 — INSERT](https://www.postgresql.org/docs/17/sql-insert.html)

---

[ယခင်အခန်း — Chapter 45](./45-Chapter%2045.md) | [Table of Contents](./00-Tableof_Contents.md)
