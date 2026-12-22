## Chapter 60 — Token ထုတ်ပြီးနောက် User Status ပြောင်းသွားတဲ့အခါ ကိုင်တွယ်ခြင်း

### ၆၀.၁။ Token သက်တမ်း ကျန်နေသေးရင် ဘာဖြစ်မလဲ

မနက် ၉ နာရီမှာ Staff က Login ဝင်ပြီး ၉ နာရီ ၁၅ မိနစ်အထိ သုံးနိုင်တဲ့ Access Token ရထားပါတယ်။ ၉ နာရီ ၅ မိနစ်မှာ Admin က Staff ကို SUSPENDED လုပ်လိုက်ပါတယ်။ ၉ နာရီ ၆ မိနစ်မှာ အဲဒီ Token နဲ့ Request ထပ်ပို့ရင် ဘာဖြစ်မလဲ။

JWT ထုတ်တုန်းက လက်မှတ်နဲ့ သက်တမ်းကို စစ်ရုံနဲ့ Database မှာ နောက်မှပြောင်းထားတဲ့ Status ကို မသိနိုင်ပါဘူး။ ဒီအခန်းမှာ Chapter 50–51 ရဲ့ JWT Validation၊ Chapter 55–56 ရဲ့ Role နဲ့ CurrentUser၊ Chapter 59 ရဲ့ Status ကို ဆက်စပ်ပြီး Protected Action မရောက်ခင် လက်ရှိ Account ကို စစ်ပါမယ်။

### ၆၀.၂။ စစ်ဆေးရမယ့် အဆင့်များ

1. JWT Handler က Signature၊ Issuer၊ Audience နဲ့ Lifetime ကို စစ်ပါတယ်။
2. `TokenValidated` မှာ Principal ထဲက Subject နဲ့ Role ကို ဖတ်ပါတယ်။
3. Database မှာ User ရှိသေးသလား၊ ACTIVE ဖြစ်သလား၊ Role တူသေးသလား စစ်ပါတယ်။
4. Authentication အောင်မြင်မှ Protected Endpoint ရဲ့ Authorization Policy ကို စစ်ပါတယ်။

အဆင့် ၃ မှာ မအောင်မြင်ရင် ဒီ Bearer Token ကို လက်မခံလို့ Protected Endpoint က 401 ပြန်ပါမယ်။ Account မှန်ပြီး လိုအပ်တဲ့ Permission မရှိရင် 403 ပြန်ပါမယ်။

### ၆၀.၃။ Role Claim ကို တစ်နေရာတည်းက ဖတ်ခြင်း

`Infrastructure/Authentication/RoleClaimReader.cs`

```csharp
using System.Security.Claims;
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Infrastructure.Authentication;

public static class RoleClaimReader
{
    public static bool TryRead(ClaimsPrincipal? principal, out string role)
    {
        role = string.Empty;
        if (principal?.Identity?.IsAuthenticated != true) return false;
        var claims = principal.FindAll(AppClaimTypes.Role).Take(2).ToArray();
        if (claims.Length != 1 || !AppRoles.IsKnown(claims[0].Value)) return false;
        role = claims[0].Value;
        return true;
    }
}
```

ဒီ Course မှာ User တစ်ယောက်ကို Role တစ်ခုပဲ သတ်မှတ်ထားပါတယ်။ `FindFirst` သုံးရင် Role နှစ်ခု ပါလာတာကို မသိနိုင်ပါဘူး။ နှစ်ခုတွေ့တာနဲ့ ပယ်နိုင်လို့ `Take(2)` သုံးပါတယ်။

`Infrastructure/Authentication/CurrentUser.cs` ကို အစားထိုးပါ။ Chapter 51 ရဲ့ `UserIdClaimReader` ကို ဆက်သုံးပါတယ်။

```csharp
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public bool IsAuthenticated => UserId.HasValue && Role is not null;

    public long? UserId =>
        UserIdClaimReader.TryRead(httpContextAccessor.HttpContext?.User, out var id)
            ? id : null;

    public string? Role =>
        RoleClaimReader.TryRead(httpContextAccessor.HttpContext?.User, out var role)
            ? role : null;
}
```

### ၆၀.၄။ Account စစ်တဲ့ Service

`Features/Auth/AccountValidationService.cs`

```csharp
using AuthCourse.Api.Common.Accounts;
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Features.Auth;

public sealed class AccountValidationSnapshot
{
    public long Id { get; init; }
    public string Role { get; init; } = "";
    public string Status { get; init; } = "";
}

public sealed class AccountValidationService(AccountValidationRepository users)
{
    public async Task<bool> IsValidAsync(long userId, string tokenRole, CancellationToken ct)
    {
        if (userId <= 0 || !AppRoles.IsKnown(tokenRole)) return false;
        var account = await users.FindByIdAsync(userId, ct);
        return account is not null
            && account.Status == AccountStatuses.Active
            && string.Equals(account.Role, tokenRole, StringComparison.Ordinal);
    }
}
```

Role ပြောင်းသွားရင် Token အဟောင်းက Role ကို ဆက်မသုံးစေချင်လို့ တိတိကျကျ တိုက်စစ်ပါတယ်။ Chapter 52 က `locked_until` ဟာ Password နဲ့ Login ထပ်လုပ်တာကို ခဏတားဖို့ သတ်မှတ်ထားတာဖြစ်လို့ ဒီနေရာမှာ မစစ်ပါဘူး။

### ၆၀.၅။ လိုအပ်တဲ့ Column သုံးခုသာ ဖတ်ခြင်း

`Features/Auth/AccountValidationRepository.cs`

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Auth;

public sealed class AccountValidationRepository(DbSession dbSession)
{
    public async Task<AccountValidationSnapshot?> FindByIdAsync(long userId, CancellationToken ct)
    {
        const string sql = """
            SELECT id, role, status FROM public.users WHERE id = @UserId;
            """;
        var connection = await dbSession.GetConnectionAsync(ct);
        var command = new CommandDefinition(sql, new { UserId = userId },
            transaction: dbSession.Transaction, cancellationToken: ct);
        return await connection.QuerySingleOrDefaultAsync<AccountValidationSnapshot>(command);
    }
}
```

Primary Key နဲ့ ရှာလို့ အများဆုံး တစ်ကြောင်းပဲ ရပါမယ်။ User မရှိတော့ရင် null ရပြီး Service က false ပြန်ပါမယ်။ Password Hash နဲ့ Profile အပြည့်အစုံ ဖတ်ဖို့ မလိုပါဘူး။

### ၆၀.၆။ JwtBearerEvents နဲ့ ချိတ်ဆက်ခြင်း

`Infrastructure/Authentication/AppJwtBearerEvents.cs`

```csharp
using AuthCourse.Api.Features.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class AppJwtBearerEvents(AccountValidationService accountValidationService)
    : JwtBearerEvents
{
    public override async Task TokenValidated(TokenValidatedContext context)
    {
        if (!UserIdClaimReader.TryRead(context.Principal, out var userId) ||
            !RoleClaimReader.TryRead(context.Principal, out var role))
        {
            context.Fail("Invalid account claims.");
            return;
        }

        var valid = await accountValidationService.IsValidAsync(
            userId, role, context.HttpContext.RequestAborted);
        if (!valid) context.Fail("Account validation failed.");
    }
}
```

ဒီ Event အတွင်းမှာ Authentication မပြီးသေးလို့ `HttpContext.User` မှာ လက်ရှိစစ်နေတဲ့ Identity ရောက်ပြီးသားလို့ ယူဆလို့ မရပါဘူး။ Handler ပေးထားတဲ့ `context.Principal` ကို တိုက်ရိုက်ဖတ်ပါတယ်။ Claim မမှန်ရင် `Fail` ပြီး ချက်ချင်း return လုပ်လို့ Database ကို မခေါ်တော့ပါဘူး။

Database ပြတ်သွားတာနဲ့ Account မရှိတာက မတူပါဘူး။ Exception ကို ဖမ်းပြီး true မပြန်ပါနဲ့။ ယခုနမူနာမှာ Infrastructure Error ကို အပေါ်အဆင့် Error Handler ဆီ ဆက်ပို့ထားပါတယ်။ ယာယီ Database ပြဿနာအတွက် 503 သီးသန့် ပြန်ပေးမယ့် Mapping မပါသေးပါဘူး။

### ၆၀.၇။ Options နဲ့ Dependency Injection

`Infrastructure/Authentication/JwtBearerOptionsSetup.cs` မှာ Chapter 51 ရဲ့ `options.Events.OnTokenValidated = ...` တစ်ပိုဒ်လုံးကို ဖယ်ပါ။ Subject စစ်ချက်ကို Event အသစ်မှာ ထည့်ထားပြီးပါပြီ။ `using AuthCourse.Api.Common.Authentication;` ရှိကြောင်း စစ်ပါ။ လက်ရှိ `Configure(string? name, JwtBearerOptions options)` ကို အောက်ပါအတိုင်း အစားထိုးပါ။ Constructor နဲ့ အခြား Configure overload ကို ဆက်ထားပါ။

```csharp
public void Configure(string? name, JwtBearerOptions options)
{
    if (name != JwtBearerDefaults.AuthenticationScheme) return;

    var jwt = jwtOptions.Value;
    var keyBytes = Convert.FromBase64String(jwt.SecretKey);
    options.MapInboundClaims = false;
    options.SaveToken = false;
    options.IncludeErrorDetails = false;
    options.EventsType = typeof(AppJwtBearerEvents);

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwt.Issuer,
        ValidateAudience = true,
        ValidAudience = jwt.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateLifetime = true,
        RequireExpirationTime = true,
        RequireSignedTokens = true,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
        ClockSkew = TimeSpan.Zero,
        RoleClaimType = AppClaimTypes.Role
    };
}
```

`Program.cs` မှာ `using AuthCourse.Api.Features.Auth;` နဲ့ `using AuthCourse.Api.Infrastructure.Authentication;` ထည့်ပြီး Build မတိုင်ခင် အောက်ပါ Registration တွေ ထည့်ပါ။

```csharp
builder.Services.AddScoped<AccountValidationRepository>();
builder.Services.AddScoped<AccountValidationService>();
builder.Services.AddScoped<AppJwtBearerEvents>();
```

`EventsType` သုံးလို့ Request ရဲ့ DI Scope ကနေ Event ကို ရယူနိုင်ပါတယ်။ Event က သုံးတဲ့ Repository ဟာ Request ရဲ့ Scoped DbSession ကိုပဲ သုံးပါမယ်။ မူလ Authentication Registration ကို ထပ်မရေးပါနဲ့။ `UseAuthentication()` ကို `UseAuthorization()` ရှေ့မှာ ဆက်ထားပါ။

### ၆၀.၈။ Token တစ်ခုတည်းနဲ့ စမ်းကြည့်ခြင်း

Profile Service က Status ထပ်စစ်နေတဲ့အတွက် Profile Endpoint တစ်ခုတည်း စမ်းရင် ဘယ်အဆင့်က ပယ်လိုက်တာလဲ မသိနိုင်ပါဘူး။ Lab အတွက် `Controllers/AuthenticationLabController.cs` ကို ယာယီထည့်ပါ။

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/authentication-lab")]
[Authorize]
public sealed class AuthenticationLabController : ControllerBase
{
    [HttpGet("check")]
    public IActionResult Check() => Ok(new { authenticated = true });
}
```

1. ACTIVE USER နဲ့ Login ဝင်ပြီး Token A ကို စမ်းသပ်ဖို့ ယာယီသီးသန့်ထားပါ။ သက်တမ်းကုန်ချိန် မှတ်ထားပါ။ Token ကို Log နဲ့ Git ထဲ မထည့်ပါနဲ့။
2. `Check()` မှာ Breakpoint ထားပြီး Token A နဲ့ `GET /api/authentication-lab/check` ခေါ်ပါ။ Action ထဲရောက်ပြီး 200 ရပါမယ်။
3. သီးခြား Admin Token နဲ့ Chapter 59 ရဲ့ `PATCH /api/users/10/status` ကို `{"status":"SUSPENDED"}` ပို့ပါ။ 10 ကို Token A ပိုင်ရှင်ရဲ့ ID နဲ့ အစားထိုးပါ။
4. Login အသစ်မဝင်ဘဲ Token A ကို ပြန်ရွေးပြီး GET ထပ်ခေါ်ပါ။ 401 ရပြီး Action ထဲ မရောက်သင့်ပါဘူး။ Scalar က နောက်ဆုံး Login ရဲ့ Admin Token ကို အလိုအလျောက် ထည့်မထားကြောင်း စစ်ပါ။
5. Admin က ACTIVE ပြန်လုပ်ပြီး Token A သက်တမ်းမကုန်သေးချိန် Role မပြောင်းဘဲ GET ထပ်ခေါ်ပါ။ 200 ပြန်ရနိုင်ပါတယ်။ စမ်းပြီးရင် Lab Controller ကို ဖယ်ပါ။

| ထပ်စမ်းရန် | မျှော်မှန်းရလဒ် |
|---|---|
| Bearer Token မပါ သို့မဟုတ် သက်တမ်းကုန် | 401၊ Account Query မခေါ် |
| Token ထုတ်ပြီးနောက် Account BLOCKED ဖြစ် | 401 |
| လက်ရှိ DB Role နဲ့ Token Role ကွာ | 401 |
| ACTIVE USER က /api/customers ကို ခေါ် | 403 |
| ACTIVE USER က Lab Endpoint ကို ခေါ် | 200 |

အားလုံး 401 ဖြစ်နေရင် `sub`၊ `role`၊ `MapInboundClaims` နဲ့ Database ရဲ့ Role ကို စစ်ပါ။ Event ထဲ မရောက်ရင် Token သက်တမ်း၊ Bearer Scheme နဲ့ `EventsType` ကို စစ်ပါ။ Event ကို Resolve မလုပ်နိုင်ရင် Scoped Registration သုံးခု ပြန်စစ်ပါ။

### ၆၀.၉။ ဒီနည်းလမ်းရဲ့ အကန့်အသတ်

- JWT စစ်ဆေးမှုနဲ့ Claim စစ်ဆေးမှု အောင်မြင်တိုင်း Account Query တစ်ကြိမ် ပိုလာပါတယ်။ Cache ထည့်ရင် Status ပြောင်းပြီးနောက် အဟောင်းကို ဘယ်လောက်ကြာအထိ လက်ခံနိုင်သလဲ အရင်သတ်မှတ်ပါ။
- Request စစ်ပြီးမှ Admin က Status ပြောင်းနိုင်ပါတယ်။ Chapter 58–59 ရဲ့ SQL ထဲက Actor စစ်ချက်တွေကို ဆက်ထားပါ။
- ACTIVE ပြန်ဖြစ်ရင် သက်တမ်းကျန်တဲ့ Token အဟောင်း ပြန်သုံးနိုင်ပါတယ်။ အမြဲတမ်း ရုပ်သိမ်းချင်ရင် Session သို့မဟုတ် Token Version စစ်ဖို့ လိုပါတယ်။
- Role တူနေပြီး Permission ပဲ ပြောင်းသွားရင် ဒီ Query က မသိနိုင်ပါဘူး။ Token ထဲက Permission အသစ်ဖြစ်လာဖို့ သီးခြားစီမံရပါမယ်။

### ၆၀.၁၀။ လေ့ကျင့်ခန်းနဲ့ အနှစ်ချုပ်

Role Claim မပါခြင်း၊ တစ်ခုပါခြင်း၊ တူညီတဲ့ Role နှစ်ခုပါခြင်းတို့အတွက် `RoleClaimReader.TryRead` ကို စမ်းပါ။ ဒုတိယအခြေအနေမှာသာ သိရှိထားတဲ့ Role နဲ့ Authenticated Identity ဖြစ်ရင် အောင်မြင်ရပါမယ်။ Account Query မှာ Breakpoint ထားပြီး သက်တမ်းကုန် Token နဲ့ SUSPENDED Account ရဲ့ Token တို့ ဘယ်အဆင့်မှာ ကွာသလဲ မှတ်တမ်းတင်ပါ။

JWT ရဲ့ မှန်ကန်မှုနဲ့ လက်ရှိ Account အခြေအနေကို စစ်ပြီးမှ Endpoint Policy ကို ဆက်စစ်ပါတယ်။ နောက်သင်ခန်းစာက **Git Lab 05 — Mistakes & Recovery** ဖြစ်ပြီး အဲဒီနောက် Chapter 61 မှာ Access Token တစ်ခုတည်း ဘာကြောင့် မလုံလောက်သလဲ လေ့လာပါမယ်။

### ၆၀.၁၁။ ကိုးကားချက်

- [Microsoft Learn — JwtBearerEvents](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.jwtbearer.jwtbearerevents?view=aspnetcore-10.0)
- [Microsoft Learn — EventsType](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.authentication.authenticationschemeoptions.eventstype?view=aspnetcore-10.0)
- [Microsoft Learn — Scoped services](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)

**စမ်းသပ်မှုမှတ်ချက်** — .NET 10 နဲ့ PostgreSQL မှာ Build / Run မစမ်းရသေးပါ။ Lab ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

---

[Chapter 59](./59-Chapter%2059.md) | [Table of Contents](./00-Tableof_Contents.md)
