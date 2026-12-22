## Chapter 57 — PREPAID / CREDIT Account Rules

### ၅၇.၁။ Account Type နဲ့ Role ဘာကွာသလဲ

Chapter 56 အထိ လိုက်ရေးထားတဲ့ API နဲ့ PostgreSQL ကို သုံးပါမယ်။ ဒီအခန်းမှာ Customer Feature ရွေးတဲ့အခါ Role နဲ့ Account Type နှစ်ခုလုံး စစ်ပုံ၊ Account ဖန်တီးတဲ့လမ်းကြောင်းအလိုက် Type သတ်မှတ်ပုံနဲ့ Database Constraint ထည့်ပုံကို လေ့လာပါမယ်။

PREPAID Customer က ကြိုဖြည့်ထားတဲ့ 100,000 ကျပ်ထဲက 30,000 သုံးရင် 70,000 ကျန်ပါတယ်။ CREDIT Customer က Limit 500,000 ထဲမှာ ပေးရန်ကျန် 150,000 ရှိရင် 350,000 ထပ်သုံးနိုင်တယ်လို့ ဥပမာယူနိုင်ပါတယ်။ Wallet၊ Balance နဲ့ ငွေစာရင်း Transaction ကို ဒီအခန်းမှာ မတည်ဆောက်သေးပါဘူး။

| Role | Account Type | ဖန်တီးပုံ | Customer Feature |
|---|---|---|---|
| USER | PREPAID | ကိုယ်တိုင် Register | Prepaid |
| USER | CREDIT | Admin သို့မဟုတ် Staff | Credit |
| STAFF | CREDIT | Admin | မရှိ |
| ADMIN | CREDIT | Admin သို့မဟုတ် Initial Setup | မရှိ |

Role က လုပ်ပိုင်ခွင့်အုပ်စု၊ Account Type က Business ပုံစံ၊ Status က လက်ရှိအသုံးပြုခွင့် အခြေအနေပါ။ ADMIN နဲ့ STAFF မှာ Schema အရ CREDIT သိမ်းထားလို့ Customer Credit Feature ကို Type တစ်ခုတည်းကြည့်ပြီး မပေးရပါဘူး။

### ၅၇.၂။ Constants နဲ့ Business Rules

`Common/Accounts/AccountTypes.cs`

```csharp
namespace AuthCourse.Api.Common.Accounts;

public static class AccountTypes
{
    public const string Prepaid = "PREPAID";
    public const string Credit = "CREDIT";
    public static bool IsKnown(string? accountType) => accountType is Prepaid or Credit;
}
```

`Common/Accounts/AccountTypeRules.cs`

```csharp
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Common.Accounts;

public static class AccountTypeRules
{
    public static bool IsValidCombination(string? role, string? accountType) =>
        role switch
        {
            AppRoles.User => accountType is AccountTypes.Prepaid or AccountTypes.Credit,
            AppRoles.Staff or AppRoles.Admin => accountType == AccountTypes.Credit,
            _ => false
        };

    public static bool IsPrepaidCustomer(string? role, string? accountType) =>
        role == AppRoles.User && accountType == AccountTypes.Prepaid;

    public static bool IsCreditCustomer(string? role, string? accountType) =>
        role == AppRoles.User && accountType == AccountTypes.Credit;
}
```

STAFF က USER ဖန်တီးခွင့်ရှိပါတယ်။ USER / PREPAID ကလည်း Valid Combination ပါ။ ဒါပေမဲ့ Staff က PREPAID ဖွင့်ပေးခွင့်မရှိပါဘူး။ ဒါကြောင့် Actor / Target စစ်ချက်နဲ့ Combination စစ်ချက်အပြင် Creation Method အလိုက် Type ကို Server က ရွေးပါမယ်။ Request DTO ထဲ Type မထည့်ပါနဲ့။

### ၅၇.၃။ Self Registration

`Features/Auth/RegisterService.cs` မှာ Chapter 47 ရဲ့ Hasher ကို ဆက်သုံးပြီး AccountTypes.Prepaid ပို့ပါ။ RegisterResult ကို သီးခြားဖိုင်မှာ ရှိပြီးသားဆိုရင် တစ်ကြိမ်ပဲ သတ်မှတ်ပါ။

```csharp
using AuthCourse.Api.Common.Accounts;
using FluentValidation;

namespace AuthCourse.Api.Features.Auth;

public sealed record RegisterResult(
    long? UserId,
    Dictionary<string, string[]> Errors);

public sealed class RegisterService(
    IValidator<RegisterRequest> validator,
    UserRegistrationRepository users,
    BcryptPasswordHasher passwordHasher)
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

        var passwordHash = passwordHasher.Hash(request.Password!);
        var accountType = AccountTypes.Prepaid;

        var userId = await users.InsertSelfRegisteredUserAsync(
            phoneNumber,
            displayName,
            passwordHash,
            accountType,
            cancellationToken);

        return new RegisterResult(
            UserId: userId,
            Errors: new Dictionary<string, string[]>());
    }
}
```

`Features/Auth/UserRegistrationRepository.cs`

```csharp
using AuthCourse.Api.Common.Accounts;
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Auth;

public sealed class UserRegistrationRepository(DbSession dbSession)
{
    public async Task<long?> InsertSelfRegisteredUserAsync(
        string phoneNumber,
        string displayName,
        string passwordHash,
        string accountType,
        CancellationToken cancellationToken)
    {
        if (accountType != AccountTypes.Prepaid)
            throw new ArgumentException("Self registration requires PREPAID.", nameof(accountType));

        const string sql = """
            INSERT INTO public.users
                (phone_number, display_name, password_hash,
                 role, account_type, status, created_by)
            VALUES
                (@PhoneNumber, @DisplayName, @PasswordHash,
                 'USER', @AccountType, 'ACTIVE', NULL)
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
                PasswordHash = passwordHash,
                AccountType = accountType
            },
            transaction: dbSession.Transaction,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<long?>(command);
    }
}
```

Guard Clause က မှားယွင်းခေါ်တဲ့ Server Code ကို စောစောသိစေပါတယ်။ Client က Type မပေးရလို့ ဒီ Exception ကို Input Error 400 အဖြစ် မဖုံးပါနဲ့။

### ၅၇.၄။ Authorized Creation

`Features/Users/CreateUserService.cs`

```csharp
using AuthCourse.Api.Common.Accounts;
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

        var accountType = AccountTypes.Credit;
        if (!AccountTypeRules.IsValidCombination(targetRole, accountType))
            throw new InvalidOperationException("Invalid role and account type combination.");

        var phoneNumber = PhoneNumbers.Normalize(request.PhoneNumber);
        var displayName = request.DisplayName!.Trim();
        cancellationToken.ThrowIfCancellationRequested();
        var passwordHash = passwordHasher.Hash(request.Password!);

        var insertResult = await users.InsertAsync(
            phoneNumber, displayName, passwordHash, targetRole, accountType,
            actorId.Value, actorRole, cancellationToken);

        if (!insertResult.ActorAllowed)
            return new CreateUserResult(CreateUserStatus.Forbidden);
        if (insertResult.UserId is null)
            return new CreateUserResult(CreateUserStatus.DuplicatePhoneNumber);

        var response = new CreateUserResponse(
            insertResult.UserId.Value, targetRole, accountType, actorId.Value);
        return new CreateUserResult(CreateUserStatus.Success, response);
    }
}
```

`Features/Users/UserCreationRepository.cs`

```csharp
using AuthCourse.Api.Common.Accounts;
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Users;

public sealed class UserCreationRepository(DbSession dbSession)
{
    public async Task<UserCreationInsertResult> InsertAsync(
        string phoneNumber, string displayName, string passwordHash,
        string targetRole, string accountType, long actorId, string actorRole,
        CancellationToken cancellationToken)
    {
        if (accountType != AccountTypes.Credit)
            throw new ArgumentException("Authorized creation requires CREDIT.", nameof(accountType));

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
                       @AccountType, 'ACTIVE', authorized_actor.id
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
            AccountType = accountType,
            ActorId = actorId, ActorRole = actorRole
        }, transaction: dbSession.Transaction, cancellationToken: cancellationToken);
        return await connection.QuerySingleAsync<UserCreationInsertResult>(command);
    }
}
```

Chapter 56 က Role နဲ့ Status ပြန်စစ်တာ၊ FOR SHARE၊ Duplicate Handling နဲ့ Created By ကို ဆက်ထားပါတယ်။ SQL နဲ့ Response နှစ်နေရာလုံးမှာ Service ရွေးထားတဲ့ တန်ဖိုး သုံးပါတယ်။ Solution ထဲက InsertSelfRegisteredUserAsync နဲ့ UserCreationRepository.InsertAsync ခေါ်တဲ့ Test Code တွေမှာလည်း Parameter အသစ် ထည့်ပါ။

### ၅၇.၅။ လက်ရှိ Data နဲ့ Constraints စစ်ခြင်း

Development Database မှာ အောက်ပါ Query နှစ်ခုကို အရင် Run ပါ။

```sql
SELECT conname, pg_get_constraintdef(oid) AS definition
FROM pg_constraint
WHERE conrelid = 'public.users'::regclass AND contype = 'c'
ORDER BY conname;

SELECT id, display_name, role, account_type, created_by
FROM public.users
WHERE (
    (role = 'USER' AND account_type IN ('PREPAID', 'CREDIT'))
    OR (role IN ('ADMIN', 'STAFF') AND account_type = 'CREDIT')
) IS NOT TRUE;
```

ဒုတိယ Query က သုညကြောင်း မရရင် Migration ရပ်ပြီး မကိုက်ညီတဲ့ Record တွေရဲ့ အကြောင်းရင်းကို စစ်ပါ။ Data အားလုံးကို အလိုအလျောက် ပြောင်းမပစ်ပါနဲ့။ Role နဲ့ Type သီးခြား CHECK တွေက ADMIN / PREPAID ကို ဖြတ်သွားစေနိုင်ပါတယ်။ အလားတူ Combination Constraint မရှိသေးဘဲ Data ကိုက်မှ အောက်ပါ SQL ကို တစ်ကြိမ် Run ပါ။

```sql
ALTER TABLE public.users
ADD CONSTRAINT ck_users_role_account_type
CHECK (
    (role = 'USER' AND account_type IN ('PREPAID', 'CREDIT'))
    OR (role IN ('ADMIN', 'STAFF') AND account_type = 'CREDIT')
);
```

ပထမ Query ပြန်ခေါ်ပြီး Constraint Name နဲ့ Definition စစ်ပါ။ CHECK Expression က NULL ရရင်လည်း လက်ခံနိုင်လို့ Chapter 44 က NOT NULL နှစ်ခုကို ဆက်ထားပါ။ Production Table ကြီးရင် Scan နဲ့ Lock အတွက် Migration Plan သီးခြားလိုပါတယ်။

created_by က မူလဖန်တီးသူကို မှတ်တမ်းတင်ပါတယ်။ နောင် Self-registered Account ကို CREDIT ပြောင်းခွင့်ပေးခဲ့ရင် မူလ created_by က NULL ပဲ ဖြစ်နိုင်လို့ Type ပြောင်းတိုင်း Creator ကို ပြန်မရေးပါနဲ့။ လက်ရှိ Account Type နဲ့ Creator ကို အမြဲတွဲချုပ်တဲ့ Constraint မထည့်ထားပါဘူး။

### ၅၇.၆။ ကိုယ်ပိုင် Feature တွေ ဖတ်ခြင်း

Chapter 51 ရဲ့ UserProfileService က Database ထဲက Role၊ Type နဲ့ ACTIVE Status ကို ဖတ်ပြီးသားပါ။ Token ထုတ်ပြီးမှ Type ပြောင်းရင်လည်း လက်ရှိတန်ဖိုး ရဖို့ ဒီ Service ကို ပြန်သုံးပါမယ်။ JWT ထဲ Account Type ထပ်မထည့်ပါဘူး။

`Features/Users/AccountFeaturesResponse.cs`

```csharp
namespace AuthCourse.Api.Features.Users;

public sealed record AccountFeaturesResponse(
    string AccountType, bool CanUsePrepaidFeatures, bool CanUseCreditFeatures);
```

`Controllers/UsersController.cs` ကို အောက်ပါအတိုင်း ပြင်ပါ။ ရှိပြီးသား GetMe နဲ့ Create ကို ဆက်ထားပါတယ်။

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
    CreateUserService createUserService,
    AccountFeatureService accountFeatureService) : ControllerBase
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
    [HttpGet("me/account-features")]
    public async Task<IActionResult> GetAccountFeatures(CancellationToken cancellationToken)
    {
        var features = await accountFeatureService.GetMyFeaturesAsync(cancellationToken);
        if (features is null) return Forbid();
        Response.Headers.CacheControl = "no-store";
        return Ok(features);
    }
}
```

`Features/Users/AccountFeatureService.cs`

```csharp
using AuthCourse.Api.Common.Accounts;

namespace AuthCourse.Api.Features.Users;

public sealed class AccountFeatureService(UserProfileService userProfileService)
{
    public async Task<AccountFeaturesResponse?> GetMyFeaturesAsync(
        CancellationToken cancellationToken)
    {
        var profile = await userProfileService.GetMyProfileAsync(cancellationToken);
        if (profile is null ||
            !AccountTypeRules.IsValidCombination(profile.Role, profile.AccountType))
            return null;

        return new AccountFeaturesResponse(
            profile.AccountType,
            AccountTypeRules.IsPrepaidCustomer(profile.Role, profile.AccountType),
            AccountTypeRules.IsCreditCustomer(profile.Role, profile.AccountType));
    }
}
```

Program.cs မှာ `using AuthCourse.Api.Features.Users;` ထည့်ထားပြီး Build မတိုင်မီ Register ပါ။

```csharp
builder.Services.AddScoped<AccountFeatureService>();
```

Feature Service က Profile Service ကို တစ်ကြိမ်ခေါ်ပါတယ်။ Profile Service က Feature Service ကို ပြန်ခေါ်ရင် Circular Dependency ဖြစ်နိုင်ပါတယ်။ ဒီ Response ကို Menu ပြဖို့ သုံးပါ။ တကယ်ငွေစာရင်းလုပ်ချိန်မှာ Backend က ခွင့်ပြုချက်နဲ့ လက်ရှိအခြေအနေကို ပြန်စစ်ရပါမယ်။

### ၅၇.၇။ Local Rules Lab

Program.cs အပေါ်မှာ `using AuthCourse.Api.Common.Accounts;` ထည့်ပါ။ Build ပြီး app.Run() မတိုင်မီ ဒီ Block ကို ယာယီထည့်ပြီး Development မှာ စမ်းပါ။

```csharp
if (app.Environment.IsDevelopment())
{
    var cases = new (string? Role, string? Type, bool Valid, bool Prepaid, bool Credit)[]
    {
        ("USER", "PREPAID", true, true, false),
        ("USER", "CREDIT", true, false, true),
        ("STAFF", "CREDIT", true, false, false),
        ("ADMIN", "CREDIT", true, false, false),
        ("ADMIN", "PREPAID", false, false, false),
        ("STAFF", "PREPAID", false, false, false),
        ("UNKNOWN", "CREDIT", false, false, false),
        (null, "CREDIT", false, false, false),
        ("USER", null, false, false, false)
    };
    foreach (var test in cases)
    {
        var actual = (
            AccountTypeRules.IsValidCombination(test.Role, test.Type),
            AccountTypeRules.IsPrepaidCustomer(test.Role, test.Type),
            AccountTypeRules.IsCreditCustomer(test.Role, test.Type));
        if (actual != (test.Valid, test.Prepaid, test.Credit))
            throw new InvalidOperationException($"Unexpected rules for {test.Role}/{test.Type}");
    }
    Console.WriteLine("All nine account type cases passed.");
}
```

`dotnet build` နဲ့ `dotnet run` လုပ်ပါ။ ကိုးမျိုးလုံး ကိုက်မှ နောက်ဆုံး Message ပေါ်ပါမယ်။ ပြီးရင် ယာယီ Block ကို ဖယ်ပါ။

### ၅၇.၈။ Postman Lab

၁။ `POST /api/auth/register` ကို Test Phone Number အသစ်နဲ့ ခေါ်ပါ။

```json
{"phoneNumber":"+959100000011","displayName":"Prepaid Customer","password":"<valid-test-password>"}
```

၂။ STAFF သို့မဟုတ် ADMIN Test Token ရှိရင် `POST /api/users` ကို Bearer Token နဲ့ ခေါ်ပါ။

```json
{"phoneNumber":"+959100000012","displayName":"Credit Customer","password":"<valid-test-password>","role":"USER"}
```

၃။ Placeholder တွေကို Test Password နဲ့ အစားထိုးပြီး Account တစ်ခုစီအတွက် `POST /api/auth/login` မှာ phoneNumber နဲ့ password ပေးပါ။ Creator Token အစား Customer ရဲ့ ကိုယ်ပိုင် Access Token နဲ့ `GET /api/users/me/account-features` ခေါ်ပါ။

```json
{"accountType":"PREPAID","canUsePrepaidFeatures":true,"canUseCreditFeatures":false}
```

| Account | HTTP | Prepaid | Credit |
|---|---:|---|---|
| Self-registered USER | 200 | true | false |
| Staff-created USER | 200 | false | true |
| ADMIN / STAFF | 200 | false | false |
| Token မပါ | 401 | — | — |
| Valid Token ရှိပေမယ့် ACTIVE မဖြစ် | 403 | — | — |

### ၅၇.၉။ Reporting နဲ့ Exercises

```sql
SELECT id, role, account_type, status, created_by
FROM public.users WHERE phone_number IN ('+959100000011', '+959100000012');

SELECT account_type, COUNT(*) AS total_customers
FROM public.users WHERE role = 'USER'
GROUP BY account_type ORDER BY account_type;

SELECT COUNT(*) AS total_customers,
       COUNT(*) FILTER (WHERE account_type = 'PREPAID') AS prepaid_customers,
       COUNT(*) FILTER (WHERE account_type = 'CREDIT') AS credit_customers,
       COUNT(*) FILTER (WHERE status = 'ACTIVE') AS active_customers
FROM public.users WHERE role = 'USER';
```

ပထမ Account ရဲ့ created_by က NULL၊ ဒုတိယ Account မှာ Creator ID ဖြစ်ရပါမယ်။ နောက်ဆုံး Query မှာ role စစ်ချက်ဖြုတ်ရင် ADMIN နဲ့ STAFF ပါ CREDIT Customer အဖြစ် ရေတွက်မိပါမယ်။

၁။ ACTIVE PREPAID Customers ကိုသာ ရေတွက်ပါ။
၂။ Staff တစ်ယောက်ချင်းစီ ဖန်တီးခဲ့တဲ့ CREDIT Customers ကို Self Join နဲ့ GROUP BY သုံးပြီး ရေတွက်ပါ။
၃။ PREPAID ကနေ CREDIT ပြောင်းရင် လက်ရှိလက်ကျန်ငွေနဲ့ မူလဖန်တီးသူမှတ်တမ်းကို ဘယ်လိုကိုင်တွယ်မလဲ ဆွေးနွေးပါ။

### ၅၇.၁၀။ အနှစ်ချုပ်

Creation Flow က Type ရွေးပြီး Database က Role / Type အတွဲကို ထိန်းပါတယ်။ Feature Access ကို လက်ရှိ Profile ကနေ ဆုံးဖြတ်ပါတယ်။ Staff နှစ်ယောက်လုံး users.read ရှိရင် ဘယ် Customer Record ကို ဘယ်သူကြည့်ခွင့်ရှိသလဲဆိုတာ Chapter 58 မှာ ဆက်လေ့လာပါမယ်။

### ၅၇.၁၁။ References

- [PostgreSQL — Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html) · [ALTER TABLE](https://www.postgresql.org/docs/17/sql-altertable.html)
- [Aggregate functions](https://www.postgresql.org/docs/17/functions-aggregate.html)
- [Microsoft Learn — Pattern matching](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/functional/pattern-matching)

**စမ်းသပ်မှုမှတ်ချက်** — Build / Run မစမ်းရသေးပါ။ ဖော်ပြထားတဲ့ Lab ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

---

[Chapter 56](./56-Chapter%2056.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 58](./58-Chapter%2058.md)
