## Chapter 51 — Protected Endpoint နဲ့ Current User ID ရယူခြင်း

### ၅၁.၁။ ကိုယ်ပိုင် Profile ကြည့်ခြင်း

Chapter 50 ရဲ့ `GET /api/auth/check` က Authentication အောင်မြင်ကြောင်း ပြောနိုင်ပါပြီ။ အခု Request ပို့သူရဲ့ Profile ကို ပြန်ပေးချင်ပါတယ်။ ဒီအခန်းပြီးရင် HttpContext.User ကနေ User ID ရယူနိုင်မယ်၊ လိုအပ်တဲ့ Claim ကို စစ်နိုင်မယ်၊ Service Layer မှာ ICurrentUser အသုံးပြုပြီး `GET /api/users/me` တည်ဆောက်နိုင်ပါမယ်။

### ၅၁.၂။ User ID ကို Client ဆီက တောင်းသင့်သလား

Aung Aung ရဲ့ ID က 1၊ Mg Mg ရဲ့ ID က 2 ဆိုပါစို့။ `GET /api/users/{id}` မှာ Authorize ထည့်ထားပေမယ့် တောင်းထားတဲ့ Record ကို ဖတ်ခွင့်ရှိမရှိ မစစ်ထားရင် သူတစ်ပါး Profile ပေါက်ကြားနိုင်ပါတယ်။ ဒါကို Broken Object Level Authorization (BOLA) လို့ ခေါ်ပါတယ်။

| Endpoint | စစ်ဆေးမယ့်အရာ |
|---|---|
| GET /api/users/me | Validate ပြီးသား Token ထဲက ကိုယ်ပိုင် ID |
| GET /api/users/{id} | တောင်းထားတဲ့ Record အတွက် သီးခြားခွင့်ပြုချက် |
| GET /api/users | User List ကြည့်ခွင့် |

ဒီအခန်းမှာ ပထမ Endpoint ကို ရေးပါမယ်။ Route၊ Query String နဲ့ Request Body ကနေ ID မတောင်းပါဘူး။

### ၅၁.၃။ HttpContext နဲ့ ClaimsPrincipal

```mermaid
flowchart TD
    A[Bearer token] --> B[JWT validation]
    B --> C[ClaimsIdentity]
    C --> D[ClaimsPrincipal]
    D --> E[HttpContext.User]
    E --> F[Controller]
    E --> G[CurrentUser service]
```

Claim တစ်ခုမှာ Type နဲ့ Value ရှိပါတယ်။ ဥပမာ `new Claim("sub", "1")` မှာ Type က sub၊ Value က 1 ပါ။ ClaimsIdentity က Identity တစ်ခုရဲ့ Claims တွေကို စုထားပြီး ClaimsPrincipal မှာ Identity တစ်ခုထက်ပိုပြီး ပါနိုင်ပါတယ်။ Framework က ဒီ Objects တွေကို ဖန်တီးပေးပါတယ်။ လက်ရှိ Token မှာ role နဲ့ name မထည့်ရသေးပါဘူး။

| HttpContext Property | အသုံးပြုပုံ |
|---|---|
| Request / Response | ဝင်လာတဲ့ Request နဲ့ ပြန်ပေးမယ့် Response |
| User | လက်ရှိ Principal |
| Connection | Connection အချက်အလက် |
| RequestServices | Request Scope ထဲက Services |
| RequestAborted | Cancellation Token |
| TraceIdentifier | Request ခွဲခြားဖို့ ID |
| Items | Request အတွင်း ယာယီ Data မျှဝေရန် |

User A နဲ့ User B တစ်ချိန်တည်း Request ပို့ရင် HttpContext သီးခြားစီ ရှိပါတယ်။ Current User ID ကို Static Field တစ်ခုထဲ သိမ်းရင် တခြား Request က တန်ဖိုးနဲ့ ရောသွားနိုင်ပါတယ်။

### ၅၁.၄။ Controller မှာ တိုက်ရိုက်ဖတ်ကြည့်ခြင်း

AuthController ရဲ့ Check Action ကို ယာယီ အစားထိုးပါ။

```csharp
[Authorize]
[HttpGet("check")]
public IActionResult Check()
{
    var userId = User.FindFirst("sub")?.Value;
    return Ok(new { userId });
}
```

ControllerBase ရဲ့ User က HttpContext.User ကို ရည်ညွှန်းပါတယ်။ Chapter 50 မှာ MapInboundClaims ပိတ်ထားလို့ မူလ Claim Name နဲ့ ဖတ်နိုင်ပါတယ်။ FindFirst က ပထမဆုံး Claim ကို ပြန်ပေးပြီး မရှိရင် null ရပါတယ်။ `{"userId":"1"}` ထဲက ID ဟာ String ပါ။ PostgreSQL BIGINT အတွက် C# long ပြောင်းရပါမယ်။ Parse က Exception ဖြစ်နိုင်လို့ TryParse သုံးပါမယ်။

### ၅၁.၅။ UserIdClaimReader

`Infrastructure/Authentication/UserIdClaimReader.cs`

```csharp
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AuthCourse.Api.Infrastructure.Authentication;

public static class UserIdClaimReader
{
    public static bool TryRead(
        ClaimsPrincipal? principal,
        out long userId)
    {
        userId = 0;

        if (principal?.Identity?.IsAuthenticated != true)
            return false;

        var claims = principal
            .FindAll(JwtRegisteredClaimNames.Sub)
            .Take(2)
            .ToArray();

        if (claims.Length != 1)
            return false;

        return long.TryParse(
            claims[0].Value,
            NumberStyles.None,
            CultureInfo.InvariantCulture,
            out userId)
            && userId > 0;
    }
}
```

၁။ လက်ရှိ Bearer Identity က Authenticated ဖြစ်ကြောင်း စစ်ပါတယ်။

၂။ Principal ထဲမှာ sub တစ်ခုတည်း လိုပါတယ်။ နှစ်ခုတွေ့တာနဲ့ မမှန်ကြောင်း သိနိုင်လို့ Take(2) သုံးပါတယ်။

၃။ NumberStyles.None က Sign နဲ့ Whitespace မပါတဲ့ ဂဏန်းတွေကို လက်ခံပါတယ်။ InvariantCulture က Server ရဲ့ Regional Settings မတူလည်း တူညီတဲ့ Parsing စည်းမျဉ်း သုံးနိုင်စေပါတယ်။ ID က သုညထက် ကြီးရပါမယ်။

၄။ Static Method က Argument ကို ဖတ်ပြီး Result ပြန်ပေးပါတယ်။ User တစ်ယောက်ချင်းစီရဲ့ တန်ဖိုးကို Static Field မှာ မသိမ်းထားပါဘူး။

### ၅၁.၆။ OnTokenValidated မှာ Subject ကို စစ်ခြင်း

`Infrastructure/Authentication/JwtBearerOptionsSetup.cs` ရဲ့ `Configure(string? name, JwtBearerOptions options)` ထဲမှာ TokenValidationParameters သတ်မှတ်ထားတဲ့ `};` နောက်၊ Method မပိတ်မီ ထည့်ပါ။

```csharp
options.Events.OnTokenValidated = context =>
{
    if (!UserIdClaimReader.TryRead(context.Principal, out _))
    {
        context.Fail("Invalid subject claim.");
    }

    return Task.CompletedTask;
};
```

Standard JWT Validation အောင်မြင်ပြီး Principal တည်ဆောက်ပြီးချိန်မှာ ဒီ Event ကို ခေါ်ပါတယ်။ User ID မမှန်ရင် Authentication ကျရှုံးပြီး Protected Endpoint မှာ 401 ရပါမယ်။ ဒီနေရာမှာ Account ရှိမရှိ Database ထဲ မစစ်သေးပါဘူး။

### ၅၁.၇။ Service Layer အတွက် ICurrentUser

Controller က ID ဖတ်ပြီး Service Method ဆီ Parameter ပေးနိုင်ပါတယ်။ Password Change၊ Session နဲ့ Audit စတဲ့ Services မှာလည်း လက်ရှိ User လိုလာမှာမို့ ဒီ Project မှာ ICurrentUser ကို Inject လုပ်ပါမယ်။

`Common/Authentication/ICurrentUser.cs`

```csharp
namespace AuthCourse.Api.Common.Authentication;

public interface ICurrentUser
{
    bool IsAuthenticated { get; }
    long? UserId { get; }
}
```

Register နဲ့ Login လို Public Request တွေမှာ Authenticated User မရှိနိုင်လို့ UserId ကို Nullable ထားပါတယ်။

`Infrastructure/Authentication/CurrentUser.cs`

```csharp
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class CurrentUser(
    IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public bool IsAuthenticated => UserId.HasValue;

    public long? UserId
    {
        get
        {
            var principal = httpContextAccessor.HttpContext?.User;

            if (!UserIdClaimReader.TryRead(principal, out var userId))
                return null;

            return userId;
        }
    }
}
```

IHttpContextAccessor က Controller ပြင်ပမှာ လက်ရှိ HttpContext ကို ရယူပေးပါတယ်။ Constructor မှာ Context ကို သိမ်းမထားဘဲ Property ဖတ်တဲ့အချိန်မှာ ယူပါတယ်။ Request ပြင်ပမှာ null ဖြစ်နိုင်ပြီး HttpContext က Thread-safe မဖြစ်ပါဘူး။ Background Job အတွက် လိုအပ်တဲ့ ID ကိုသာ ကြိုဖတ်ပြီး ပို့ပါ။

### ၅၁.၈။ Dependency Injection

Program.cs အပေါ်မှာ `using AuthCourse.Api.Common.Authentication;` နဲ့ `using AuthCourse.Api.Infrastructure.Authentication;` ထည့်ပြီး Build မတိုင်မီ Register ပါ။

```csharp
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
```

Accessor က Singleton ဖြစ်ပေမယ့် လက်ရှိ Async Execution Context ရဲ့ HttpContext ကို ရယူပေးပါတယ်။ CurrentUser ကိုတော့ DbSession လိုပဲ Request Scope အတွင်း သုံးပါမယ်။

### ၅၁.၉။ UserProfileResponse

`Features/Users/UserProfileResponse.cs`

```csharp
namespace AuthCourse.Api.Features.Users;

public sealed class UserProfileResponse
{
    public long Id { get; init; }
    public string PhoneNumber { get; init; } = null!;
    public string DisplayName { get; init; } = null!;
    public string Role { get; init; } = null!;
    public string AccountType { get; init; } = null!;
    public string Status { get; init; } = null!;
}
```

Password Hash၊ Refresh Token နဲ့ Failed Login Attempts တွေကို Profile Response မှာ မထည့်ပါဘူး။

### ၅၁.၁၀။ UsersController

`Controllers/UsersController.cs`

```csharp
using AuthCourse.Api.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(
    UserProfileService userProfileService) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> GetMe(
        CancellationToken cancellationToken)
    {
        var profile = await userProfileService
            .GetMyProfileAsync(cancellationToken);

        if (profile is null)
            return Forbid();

        Response.Headers.CacheControl = "no-store";
        return Ok(profile);
    }
}
```

Controller Level မှာ Authorize ထည့်ထားလို့ ဒီ Controller ရဲ့ Actions အားလုံးမှာ ပုံမှန်အားဖြင့် Authentication လိုပါတယ်။ Valid Principal ရှိပေမယ့် Profile ကြည့်ခွင့် မရှိရင် ဒီ Project မှာ 403 ပြန်ဖို့ ရွေးထားပါတယ်။

### ၅၁.၁၁။ UserProfileService

`Features/Users/UserProfileService.cs`

```csharp
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Features.Users;

public sealed class UserProfileService(
    ICurrentUser currentUser,
    UserProfileRepository users)
{
    public async Task<UserProfileResponse?> GetMyProfileAsync(
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        if (userId is null)
            return null;

        var profile = await users.FindByIdAsync(
            userId.Value, cancellationToken);

        if (profile is null || profile.Status != "ACTIVE")
            return null;

        return profile;
    }
}
```

Service ကို HTTP Request ပြင်ပက ခေါ်လို့ User ID မရှိရင် Query မလုပ်ပါဘူး။ ID ရရင် Profile ကို ဖတ်ပြီး လက်ရှိ Status ကို စစ်ပါတယ်။ Login ပြီးနောက် Account ပိတ်သွားတာ၊ User Record မရှိတော့တာမျိုးမှာ Profile မပြန်ပါဘူး။

### ၅၁.၁၂။ UserProfileRepository

`Features/Users/UserProfileRepository.cs`

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Users;

public sealed class UserProfileRepository(DbSession dbSession)
{
    public async Task<UserProfileResponse?> FindByIdAsync(
        long userId,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                id,
                phone_number AS "PhoneNumber",
                display_name AS "DisplayName",
                role,
                account_type AS "AccountType",
                status
            FROM public.users
            WHERE id = @UserId;
            """;

        var connection = await dbSession.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            commandText: sql,
            parameters: new { UserId = userId },
            transaction: dbSession.Transaction,
            cancellationToken: cancellationToken);

        return await connection
            .QuerySingleOrDefaultAsync<UserProfileResponse>(command);
    }
}
```

လိုတဲ့ Column တွေကိုသာ ဖတ်လို့ Password Hash ကို Database ကနေ ဆွဲထုတ်စရာ မလိုပါဘူး။ ဘယ် ID ကို ဖတ်ခွင့်ရှိသလဲ Service က ဆုံးဖြတ်ပါတယ်။ နောင် Admin Feature မှာ သီးခြား Permission စစ်ပြီးမှ ဒီ Repository Method ကို ပြန်သုံးနိုင်ပါတယ်။

Program.cs မှာ `using AuthCourse.Api.Features.Users;` ထည့်ပြီး Build မတိုင်မီ အောက်ပါနှစ်ကြောင်း ထည့်ပါ။

```csharp
builder.Services.AddScoped<UserProfileRepository>();
builder.Services.AddScoped<UserProfileService>();
```

### ၅၁.၁၃။ Request Flow

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Authentication
    participant U as UsersController
    participant S as Profile Service
    participant R as Repository
    C->>A: GET /api/users/me with JWT
    A->>A: Validate JWT and subject
    A->>U: Authorized request
    U->>S: GetMyProfileAsync
    S->>S: Read ICurrentUser.UserId
    S->>R: FindByIdAsync
    R-->>S: Profile from PostgreSQL
    S->>S: Check account status
    S-->>U: Profile
    U-->>C: 200 OK
```

### ၅၁.၁၄။ Postman Lab

Login ဝင်ပြီး Chapter 50 အတိုင်း Bearer Token ထည့်ပါ။ Request Body မလိုပါဘူး။

```http
GET /api/users/me
Authorization: Bearer {accessToken}
```

မျှော်မှန်း Response — 200 OK

```json
{
  "id": 1,
  "phoneNumber": "+959123456789",
  "displayName": "Aung Aung",
  "role": "USER",
  "accountType": "PREPAID",
  "status": "ACTIVE"
}
```

| Test | မျှော်မှန်းရလဒ် |
|---|---|
| Token မပါ | 401၊ Action ထဲ မရောက် |
| Account A Token | A ရဲ့ Profile |
| Account B Token | B ရဲ့ Profile |
| Display Name ပြောင်းပြီး Token အဟောင်းနဲ့ ခေါ် | Name အသစ် |
| Login ပြီးနောက် ပိတ်ထားတဲ့ Test Account၊ သက်တမ်းရှိ Token နဲ့ /api/auth/check ခေါ် | 200 |
| အဲဒီ Token နဲ့ /api/users/me ခေါ် | 403 |

နောက်ဆုံးနှစ်ခုကို Development Database မှာသာ စမ်းပါ။ Schema က ခွင့်ပြုတဲ့ Inactive Status သုံးပြီး စမ်းပြီးရင် ACTIVE ပြန်ထားပါ။ Profile Endpoint မှာသာ Account Status ထပ်စစ်ထားတဲ့အတွက် Application တစ်ခုလုံးမှာ Token ပိတ်ပြီးသားလို့ မယူဆပါနဲ့။ စမ်းပြီးရင် ယာယီ Check Action ကို ဖယ်ရှားနိုင်ပါတယ်။

### ၅၁.၁၅။ Debugger ဖြင့် လိုက်ကြည့်ခြင်း

| Breakpoint | Watch Window မှာ ကြည့်ရမယ့်တန်ဖိုး |
|---|---|
| OnTokenValidated | context.Principal?.Claims |
| UsersController.GetMe | User.Identity?.IsAuthenticated၊ User.FindFirst("sub")?.Value |
| GetMyProfileAsync | currentUser.UserId |
| FindByIdAsync | userId |

Token ထဲက String ID နဲ့ Repository ဆီ ရောက်လာတဲ့ long ID ကို ယှဉ်ကြည့်ပါ။ Request တစ်ခုစီအတွက် HttpContext.TraceIdentifier ကိုပါ စစ်ပါ။

### ၅၁.၁၆။ Performance နဲ့ Testing

JWT ထဲမှာ Profile အားလုံး ထည့်ရင် Query သက်သာပေမယ့် Token ကြီးလာပြီး အချက်အလက်တွေက Token ထုတ်ချိန်ကအတိုင်း ကျန်နိုင်ပါတယ်။ ဒီ Endpoint မှာ Query တစ်ကြိမ်သုံးပြီး လက်ရှိ Profile နဲ့ Status ကို ရယူထားပါတယ်။

Test Project မှာ HTTP Request မဖန်တီးဘဲ Current User ကို အောက်ပါအတိုင်း အစားထိုးနိုင်ပါတယ်။

```csharp
using AuthCourse.Api.Common.Authentication;

public sealed class FakeCurrentUser : ICurrentUser
{
    public long? UserId { get; set; }
    public bool IsAuthenticated => UserId.HasValue;
}
```

`new FakeCurrentUser { UserId = 100 }` နဲ့ `new FakeCurrentUser { UserId = null }` ကို နှိုင်းယှဉ်ပါ။ Repository ကိုပါ အစားထိုးပြီး Service တစ်ခုလုံး သီးခြား Unit Test လုပ်ဖို့ နောက်ထပ် Abstraction လိုပါမယ်။

### ၅၁.၁၇။ Exercises နဲ့ အနှစ်ချုပ်

- Authenticated ClaimsIdentity တစ်ခု ဖန်တီးပြီး TryRead ကို စမ်းပါ။ `"123"` ကို လက်ခံပြီး `"0"`၊ `"-100"`၊ `"ABC"`၊ `" 123 "`၊ အလွတ်၊ sub မပါခြင်းနဲ့ sub နှစ်ခုပါခြင်းတို့ကို ငြင်းပယ်သင့်ပါတယ်။
- Account နှစ်ခုနဲ့ Profile ခွဲစမ်းပြီး Client ပေးတဲ့ ID ကို ဘာကြောင့် မသုံးသလဲ ရှင်းပြပါ။
- ICurrentUser ကို Scoped ထားတဲ့အကြောင်းနဲ့ Background Job မှာ HttpContext ကို ဘာကြောင့် မသိမ်းသင့်သလဲ ရှင်းပြပါ။

JWT Handler က Principal ကို တည်ဆောက်ပြီး UserIdClaimReader က Subject ကို စစ်ပါတယ်။ ICurrentUser က Service ကို ID ပေးပြီး Repository က လိုအပ်တဲ့ Profile ကို ဖတ်ပါတယ်။ နောက်သင်ခန်းစာ **Chapter 52 — Failed Login Attempts နဲ့ Temporary Lockout** မှာ Password ငါးကြိမ်မှားရင် 15 မိနစ် ယာယီပိတ်ပုံ လေ့လာပါမယ်။

### ၅၁.၁၈။ References

- [Microsoft Learn — HttpContext](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/use-http-context?view=aspnetcore-10.0)
- [Simple Authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/simple?view=aspnetcore-10.0)
- [OnTokenValidated](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.jwtbearer.jwtbearerevents.ontokenvalidated?view=aspnetcore-10.0)
- [ClaimsPrincipal](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsprincipal)
- [OWASP — Broken Object Level Authorization](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)

**စမ်းသပ်မှုမှတ်ချက်** — နမူနာ Code ကို Build / Run မစမ်းသပ်ရသေးပါ။ ဇယားပါ ရလဒ်များသည် မျှော်မှန်းချက်များ ဖြစ်ပါတယ်။

---

[ယခင်အခန်း — Chapter 50](./50-Chapter%2050.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 52](./52-Chapter%2052.md)
