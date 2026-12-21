## Chapter 56 — Admin / Staff က Account ဖန်တီးခွင့် သတ်မှတ်ခြင်း

### ၅၆.၁။ ဘယ်သူက ဘယ် Account ဖန်တီးနိုင်သလဲ

Chapter 55 ရဲ့ StaffOrAdmin Policy ဖြတ်လာတဲ့ Staff တစ်ယောက်က Admin Account ဖန်တီးခွင့် ရသင့်သလား။ ဒီအခန်းမှာ Endpoint ဝင်ခွင့်နဲ့ ဖန်တီးလိုတဲ့ Role အတွက် ခွင့်ပြုချက်ကို ခွဲစစ်ပြီး created_by မှတ်တမ်းတင်ပါမယ်။ Chapter 44 ရဲ့ users Table၊ Register Validator၊ BCrypt Hasher၊ Chapter 51 ရဲ့ ICurrentUser နဲ့ Chapter 55 ရဲ့ Policy လိုပါတယ်။

| ဖန်တီးသူ Actor | Target Role | Type | created_by |
|---|---|---|---|
| ကိုယ်တိုင် Register | USER | PREPAID | NULL |
| STAFF | USER | CREDIT | Staff ID |
| ADMIN | USER၊ STAFF၊ ADMIN | CREDIT | Admin ID |

`POST /api/auth/register` ကို Public အဖြစ် ဆက်ထားပါ။ `POST /api/users` အသစ်က Authentication လိုပါတယ်။ USER က ဒီလမ်းကြောင်းနဲ့ Account ဖန်တီးခွင့် မရှိပါဘူး။

### ၅၆.၂။ Request နဲ့ Result

`Features/Users` အောက်မှာ အောက်ပါ Type တစ်ခုစီကို နာမည်တူ .cs ဖိုင်နဲ့ ခွဲနိုင်ပါတယ်။ ခွဲရင် ဖိုင်တိုင်းမှာ namespace ပြန်ထည့်ပါ။

```csharp
namespace AuthCourse.Api.Features.Users;

public sealed record CreateUserRequest(
    string? PhoneNumber, string? DisplayName, string? Password, string? Role);

public sealed record CreateUserResponse(
    long UserId, string Role, string AccountType, long CreatedBy);

public enum CreateUserStatus
{
    InvalidInput, Forbidden, DuplicatePhoneNumber, Success
}

public sealed record CreateUserResult(
    CreateUserStatus Status,
    CreateUserResponse? Response = null,
    Dictionary<string, string[]>? Errors = null);

public sealed class UserCreationInsertResult
{
    public bool ActorAllowed { get; init; }
    public long? UserId { get; init; }
}
```

AccountType၊ Status နဲ့ CreatedBy ကို Server က သတ်မှတ်ပါတယ်။ Password နဲ့ Hash ကို Response ထဲ မထည့်ပါဘူး။ Enum သုံးထားလို့ Result တစ်ခုမှာ Success နဲ့ Forbidden နှစ်မျိုးလုံး မဖြစ်နိုင်ပါဘူး။

### ၅၆.၃။ UsersController

`Controllers/UsersController.cs` မှာ GetMe ကို ဆက်ထားပြီး Create ထည့်ပါ။

```csharp
using AuthCourse.Api.Common.Authorization;
using AuthCourse.Api.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(
    UserProfileService userProfileService,
    CreateUserService createUserService) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> GetMe(CancellationToken cancellationToken)
    {
        var profile = await userProfileService.GetMyProfileAsync(cancellationToken);
        if (profile is null) return Forbid();
        Response.Headers.CacheControl = "no-store";
        return Ok(profile);
    }

    [HttpPost]
    [Authorize(Policy = AuthorizationPolicies.StaffOrAdmin)]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await createUserService.CreateAsync(request, cancellationToken);
        return result.Status switch
        {
            CreateUserStatus.Success =>
                StatusCode(StatusCodes.Status201Created, result.Response),
            CreateUserStatus.InvalidInput =>
                BadRequest(new ValidationProblemDetails(result.Errors!)),
            CreateUserStatus.Forbidden => Forbid(),
            CreateUserStatus.DuplicatePhoneNumber =>
                Conflict(new { message = "An account already exists for this phone number." }),
            _ => throw new InvalidOperationException("Unexpected account creation result.")
        };
    }
}
```

Controller တစ်ခုလုံး Authentication လိုပြီး Create မှာ StaffOrAdmin ထပ်စစ်ပါတယ်။ ID အလိုက် GET Action မရှိသေးလို့ 201 နဲ့ Response ကို တိုက်ရိုက်ပြန်ပါတယ်။

### ၅၆.၄။ Validator ပြန်သုံးခြင်း

`Features/Users/CreateUserRequestValidator.cs`

```csharp
using AuthCourse.Api.Common.Authentication;
using AuthCourse.Api.Features.Auth;
using FluentValidation;

namespace AuthCourse.Api.Features.Users;

public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator(IValidator<RegisterRequest> registerValidator)
    {
        RuleFor(x => x.Role).Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Role is required.")
            .Must(AppRoles.IsKnown).WithMessage("Invalid role.");

        RuleFor(x => x).CustomAsync(async (request, context, ct) =>
        {
            var input = new RegisterRequest(
                request.PhoneNumber, request.DisplayName, request.Password);
            var validation = await registerValidator.ValidateAsync(input, ct);
            foreach (var error in validation.Errors)
                context.AddFailure(error.PropertyName, error.ErrorMessage);
        });
    }
}
```

Role က OWNER ဆိုရင် သတ်မှတ်မထားလို့ 400 ရပါတယ်။ STAFF က ADMIN ဖန်တီးချင်ရင် ADMIN ဟာ Valid Role ဖြစ်ပေမယ့် ခွင့်မရှိလို့ 403 ရပါမယ်။ Async Validator ကို Service မှာ ValidateAsync နဲ့ ခေါ်ပါ။

### ၅၆.၅။ Actor ရဲ့ Role ရယူခြင်း

`Common/Authentication/ICurrentUser.cs`

```csharp
namespace AuthCourse.Api.Common.Authentication;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    long? UserId { get; }
    string? Role { get; }
}
```

`Infrastructure/Authentication/CurrentUser.cs`

```csharp
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public bool IsAuthenticated => UserId.HasValue;

    public long? UserId
    {
        get
        {
            var principal = httpContextAccessor.HttpContext?.User;
            return UserIdClaimReader.TryRead(principal, out var id) ? id : null;
        }
    }

    public string? Role
    {
        get
        {
            var principal = httpContextAccessor.HttpContext?.User;
            if (principal?.Identity?.IsAuthenticated != true) return null;
            var roles = principal.FindAll(AppClaimTypes.Role).Take(2).ToArray();
            if (roles.Length != 1) return null;
            var role = roles[0].Value;
            return AppRoles.IsKnown(role) ? role : null;
        }
    }
}
```

Role တစ်ခုတည်း ထုတ်ပေးတဲ့ စနစ်ဖြစ်လို့ သုည သို့မဟုတ် နှစ်ခုရှိရင် ငြင်းပါတယ်။ Test Project မှာ FakeCurrentUser ရှိရင် `public string? Role { get; set; }` ထည့်ပါ။

### ၅၆.၆။ AccountCreationRules

`Features/Users/AccountCreationRules.cs`

```csharp
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Features.Users;

public static class AccountCreationRules
{
    public static bool CanCreate(string? actorRole, string? targetRole) =>
        actorRole switch
        {
            AppRoles.Admin => targetRole is AppRoles.Admin or AppRoles.Staff or AppRoles.User,
            AppRoles.Staff => targetRole == AppRoles.User,
            _ => false
        };
}
```

Input နှစ်ခုကိုပဲ ကြည့်လို့ HTTP နဲ့ Database မလိုဘဲ စမ်းနိုင်ပါတယ်။ Unknown Role အတွက် false ပြန်ပါတယ်။

### ၅၆.၇။ CreateUserService

`Features/Users/CreateUserService.cs`

```csharp
using AuthCourse.Api.Common.Authentication;
using AuthCourse.Api.Features.Auth;
using FluentValidation;

namespace AuthCourse.Api.Features.Users;

public sealed class CreateUserService(
    ICurrentUser currentUser,
    IValidator<CreateUserRequest> validator,
    BcryptPasswordHasher passwordHasher,
    UserCreationRepository users)
{
    public async Task<CreateUserResult> CreateAsync(
        CreateUserRequest request, CancellationToken cancellationToken)
    {
        var actorId = currentUser.UserId;
        var actorRole = currentUser.Role;
        if (actorId is null || actorRole is null)
            return new CreateUserResult(CreateUserStatus.Forbidden);

        var validation = await validator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return new CreateUserResult(CreateUserStatus.InvalidInput,
                Errors: validation.ToDictionary());

        var targetRole = request.Role!;
        if (!AccountCreationRules.CanCreate(actorRole, targetRole))
            return new CreateUserResult(CreateUserStatus.Forbidden);

        var phoneNumber = PhoneNumbers.Normalize(request.PhoneNumber);
        var displayName = request.DisplayName!.Trim();
        cancellationToken.ThrowIfCancellationRequested();
        var passwordHash = passwordHasher.Hash(request.Password!);

        var insertResult = await users.InsertAsync(
            phoneNumber, displayName, passwordHash, targetRole,
            actorId.Value, actorRole, cancellationToken);

        if (!insertResult.ActorAllowed)
            return new CreateUserResult(CreateUserStatus.Forbidden);
        if (insertResult.UserId is null)
            return new CreateUserResult(CreateUserStatus.DuplicatePhoneNumber);

        var response = new CreateUserResponse(
            insertResult.UserId.Value, targetRole, "CREDIT", actorId.Value);
        return new CreateUserResult(CreateUserStatus.Success, response);
    }
}
```

Actor ကို Validated Claims ကနေ ယူပါတယ်။ Target Role ကို Validator နဲ့ စစ်ပြီးမှ လုပ်ပိုင်ခွင့် စစ်ပါတယ်။ ခွင့်မရှိရင် BCrypt တွက်စရာ မလိုပါဘူး။ Display Name ကို Trim လုပ်ပေမယ့် Password ကို မပြောင်းပါဘူး။

### ၅၆.၈။ Database မှာ ပြန်စစ်ရတဲ့အကြောင်း

10:00 မှာ ADMIN Token ထုတ်ပြီး 10:05 မှာ Database Role ကို STAFF ပြောင်းလိုက်ရင် Token အဟောင်းမှာ ADMIN ကျန်ပါတယ်။ အဲဒီ Token နဲ့ 10:10 မှာ Account ဖန်တီးတဲ့အခါ Role မကိုက်တော့လို့ ငြင်းပါမယ်။

`Features/Users/UserCreationRepository.cs`

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Users;

public sealed class UserCreationRepository(DbSession dbSession)
{
    public async Task<UserCreationInsertResult> InsertAsync(
        string phoneNumber, string displayName, string passwordHash,
        string targetRole, long actorId, string actorRole,
        CancellationToken cancellationToken)
    {
        const string sql = """
            WITH authorized_actor AS
            (
                SELECT id FROM public.users
                WHERE id = @ActorId AND role = @ActorRole AND status = 'ACTIVE'
                  AND (
                      (role = 'ADMIN' AND @TargetRole IN ('ADMIN', 'STAFF', 'USER'))
                      OR (role = 'STAFF' AND @TargetRole = 'USER')
                  )
                FOR SHARE
            ),
            inserted_user AS
            (
                INSERT INTO public.users
                    (phone_number, display_name, password_hash, role,
                     account_type, status, created_by)
                SELECT @PhoneNumber, @DisplayName, @PasswordHash, @TargetRole,
                       'CREDIT', 'ACTIVE', authorized_actor.id
                FROM authorized_actor
                ON CONFLICT ON CONSTRAINT uq_users_phone_number DO NOTHING
                RETURNING id
            )
            SELECT EXISTS (SELECT 1 FROM authorized_actor) AS "ActorAllowed",
                   (SELECT id FROM inserted_user) AS "UserId";
            """;

        var connection = await dbSession.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new
        {
            PhoneNumber = phoneNumber, DisplayName = displayName,
            PasswordHash = passwordHash, TargetRole = targetRole,
            ActorId = actorId, ActorRole = actorRole
        }, transaction: dbSession.Transaction, cancellationToken: cancellationToken);
        return await connection.QuerySingleAsync<UserCreationInsertResult>(command);
    }
}
```

### ၅၆.၉။ CTE နှစ်ခုနဲ့ Result တစ်ကြောင်း

၁။ WITH က Statement အတွင်း Query Result ကို နာမည်ပေးထားတာပါ။ authorized_actor က Actor ID၊ Role၊ ACTIVE Status နဲ့ Target Role ပြန်စစ်ပါတယ်။ FOR SHARE က ဒီ Transaction ပြီးတဲ့အထိ Actor Row ကို တိုက်ဆိုင်ပြီး ပြင်တာ၊ ဖျက်တာကို ထိန်းပေးပါတယ်။ Password Hash ကို Lock မယူခင် တွက်ပြီးသားပါ။

၂။ INSERT ... SELECT က authorized_actor ရှိမှ ထည့်ပါတယ်။ created_by ကို အဲဒီ Row က ယူပါတယ်။ Foreign Key က Creator ရှိကြောင်း စစ်နိုင်ပေမယ့် ဖန်တီးခွင့်ရှိမရှိကိုတော့ Rule နဲ့ စစ်ရပါတယ်။

၃။ Phone Number တူတဲ့ Request နှစ်ခု တိုက်ဆိုင်နိုင်လို့ Unique Constraint နဲ့ ON CONFLICT သုံးပါတယ်။ အခြား Database Error တွေကို 409 အဖြစ် မဖုံးပါနဲ့။

၄။ နောက်ဆုံး SELECT က တစ်ကြောင်းပဲ ပြန်လို့ QuerySingleAsync သုံးပါတယ်။

| ActorAllowed | UserId | HTTP |
|---|---|---|
| true | ID အသစ် | 201 |
| true | NULL | 409 |
| false | NULL | 403 |

Permission Matrix ပြောင်းရင် C# နဲ့ SQL နှစ်နေရာလုံး ပြင်စစ်ပါ။ နောင် Balance၊ Permission နဲ့ Audit Record ပါ တစ်ပြိုင်တည်း သိမ်းဖို့ လိုရင် Service က Unit of Work စီမံပါ။

### ၅၆.၁၀။ Registration နဲ့ Local Lab

Program.cs မှာ `using AuthCourse.Api.Features.Users;` နဲ့ `using FluentValidation;` ထည့်ပါ။ Build မတိုင်မီ Register ပါ။ Assembly Scanning က Validator ထည့်ပြီးသားဆိုရင် ပထမလိုင်းကို ကျော်ပါ။

```csharp
builder.Services.AddScoped<IValidator<CreateUserRequest>, CreateUserRequestValidator>();
builder.Services.AddScoped<UserCreationRepository>();
builder.Services.AddScoped<CreateUserService>();
```

Build ပြီး app.Run() မတိုင်မီ ယာယီထည့်ပြီး `dotnet run` နဲ့ Development မှာ စမ်းပါ။

```csharp
if (app.Environment.IsDevelopment())
{
    string[] roles = ["ADMIN", "STAFF", "USER", "UNKNOWN"];
    var allowed = new HashSet<(string, string)>
    {
        ("ADMIN", "ADMIN"), ("ADMIN", "STAFF"),
        ("ADMIN", "USER"), ("STAFF", "USER")
    };
    foreach (var actor in roles)
    foreach (var target in roles)
    {
        var actual = AccountCreationRules.CanCreate(actor, target);
        Console.WriteLine($"{actor} -> {target} = {actual}");
        if (actual != allowed.Contains((actor, target)))
            throw new InvalidOperationException("Unexpected account creation rule.");
    }
}
```

၁၆ တွဲထဲက လေးတွဲသာ true ဖြစ်ရပါမယ်။ ပြီးရင် ယာယီ Block ဖယ်ပါ။ ပထမဆုံး Admin မရှိသေးရင် Local Lab ကို စမ်းနိုင်ပါတယ်။ Public Register ကနေ ADMIN ရွေးခွင့် မပေးပါနဲ့။ Initial Admin အတွက် ထိန်းချုပ်ထားတဲ့ One-time Setup သို့မဟုတ် Seed Process သီးခြား လိုသေးပါတယ်။

### ၅၆.၁၁။ Postman Lab

Test Account နဲ့ Login ဝင်ပြီး Bearer Token ထည့်ပါ။ ဖန်တီးမှု အောင်မြင်ရမယ့် Test တစ်ခုစီမှာ နံပါတ်အသစ် သုံးပါ။

```http
POST /api/users
Content-Type: application/json
Authorization: Bearer {accessToken}

{
  "phoneNumber": "+959100000002",
  "displayName": "Credit Customer",
  "password": "<valid-test-password>",
  "role": "USER"
}
```

| Actor နဲ့ Request | မျှော်မှန်းချက် |
|---|---|
| Token မပါ | 401 |
| USER က Role တစ်မျိုးမျိုး ဖန်တီး | 403၊ Action မရောက် |
| STAFF က USER ဖန်တီး | 201 |
| STAFF က STAFF သို့မဟုတ် ADMIN ဖန်တီး | 403၊ Service မှာ ရပ် |
| ADMIN က ADMIN၊ STAFF၊ USER အသီးသီး ဖန်တီး | 201 |
| ခွင့်ရှိသူက OWNER သို့မဟုတ် Phone Format အမှားပို့ | 400 |
| အောင်မြင်ပြီးသား Request ထပ်ပို့ | 409 |
| Token သက်တမ်းရှိပေမယ့် Actor Status ပိတ်ထား သို့မဟုတ် Role ပြောင်းထား | 403 |

ဥပမာ Staff ID 5 က ဖန်တီးတဲ့ Result ကို Database နဲ့ တိုက်စစ်ပါ။

```json
{"userId":10,"role":"USER","accountType":"CREDIT","createdBy":5}
```

```sql
SELECT id, phone_number, display_name, role, account_type, status, created_by
FROM public.users WHERE phone_number = '+959100000002';
```

### ၅၆.၁၂။ Production အတွက် ကျန်ရှိချက်နဲ့ Exercises

ကနဦး Password ကို ဖန်တီးသူသိနေပါတယ်။ ပထမ Login မှာ မဖြစ်မနေပြောင်းစေခြင်း သို့မဟုတ် One-time Activation မပြီးသေးလို့ ဒီ Flow က Production အတွက် မပြည့်စုံသေးပါဘူး။ Admin ဖန်တီးမှုမှာ MFA၊ Approval နဲ့ Audit Log လိုအပ်ချက်ကိုပါ စဉ်းစားပါ။

၁။ Staff က ADMIN ဖန်တီးတဲ့အခါ Hash မထုတ်မီ ရပ်ကြောင်း Breakpoint နဲ့ စစ်ပါ။
၂။ users Table ကို Self Join လုပ်ပြီး Creator နဲ့ Customer အမည်တွေ ထုတ်ပါ။ created_by က ဖန်တီးမှုသမိုင်းပါ။ အမြဲတမ်း Ownership ဖြစ်မဖြစ် Business Rule လိုပါတယ်။
၃။ Admin က Admin ထပ်ဖန်တီးခွင့် မရှိတော့ရင် SQL၊ C# နဲ့ Test Matrix ကို ဘယ်လို ပြောင်းမလဲ။

### ၅၆.၁၃။ အနှစ်ချုပ်

Controller က ဝင်ခွင့်၊ Service က Target Role၊ Database က ရေးချိန်မှာ Actor ရဲ့ အခြေအနေကို စစ်ပါတယ်။ နောက်အခန်းမှာ PREPAID နဲ့ CREDIT ကို ခွဲပါမယ်။

### ၅၆.၁၄။ References

- [PostgreSQL — INSERT](https://www.postgresql.org/docs/17/sql-insert.html) · [WITH](https://www.postgresql.org/docs/17/queries-with.html) · [Row locks](https://www.postgresql.org/docs/17/explicit-locking.html)
- [FluentValidation](https://docs.fluentvalidation.net/en/latest/custom-validators.html)
- [Microsoft Learn — Policies](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0)

**စမ်းသပ်မှုမှတ်ချက်** — Build / Run မစမ်းရသေးပါ။ ဖော်ပြထားတဲ့ Lab ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

---

[Chapter 55](./55-Chapter%2055.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 57](./57-Chapter%2057.md)
