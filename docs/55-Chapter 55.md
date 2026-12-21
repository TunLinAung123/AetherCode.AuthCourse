## Chapter 55 — Claim-based နဲ့ Policy-based Authorization

### ၅၅.၁။ Role တူရင် လုပ်ပိုင်ခွင့်တူရမလား

Chapter 54 က .NET 10 API မှာ STAFF နှစ်ယောက်လုံး operations ကို ခေါ်နိုင်ပါတယ်။ တစ်ယောက်က Customer List ကြည့်ရပြီး နောက်တစ်ယောက်က Report ပဲကြည့်ရမယ်ဆိုရင် Role တစ်ခုတည်းနဲ့ ခွဲရခက်ပါတယ်။ Permission အတွဲတိုင်းအတွက် Role အသစ်ထည့်ရင် Role အရေအတွက် ထိန်းရခက်လာပါတယ်။

ဒီအခန်းပြီးရင် Claim နဲ့ Permission ကို ခွဲနိုင်မယ်၊ Named Policy မှာ AND / OR စည်းမျဉ်းတွေ ပေါင်းနိုင်မယ်၊ Controller နဲ့ Service နှစ်မျိုးလုံးကနေ စစ်နိုင်ပါမယ်။

| အယူအဆ | မေးခွန်း | ဥပမာ |
|---|---|---|
| Role | ဘာတာဝန်ယူသလဲ | STAFF |
| Claim | ဘယ်လိုအချက်အလက်ပါသလဲ | department = Sales |
| Permission | ဘာလုပ်ခွင့်ရှိသလဲ | users.read |
| Policy | ဘာတွေပြည့်ရမလဲ | CanReadUsers |

Role နဲ့ Permission နှစ်မျိုးလုံးကို Claim အဖြစ် ဖော်ပြနိုင်ပါတယ်။ ဒီ Lab မှာ ADMIN နဲ့ STAFF ကို users.read ပေးပြီး USER ကို မပေးပါဘူး။ Role တူသူတွေကို တစ်ယောက်ချင်း ခွဲပေးဖို့ နောင်မှာ သီးခြား Permission Storage လိုပါမယ်။

### ၅၅.၂။ Requirement တွေ ပေါင်းစပ်ပုံ

```csharp
policy.RequireAuthenticatedUser();
policy.RequireRole("ADMIN", "STAFF");
policy.RequireClaim("permission", "users.read");
```

အတည်ပြုပြီးသူ ဖြစ်ရမယ်၊ ADMIN သို့မဟုတ် STAFF ဖြစ်ရမယ်၊ users.read လည်း ရှိရမယ်။ RequireRole တစ်ကြိမ်ထဲက တန်ဖိုးတွေက OR ပါ။ သီးခြား RequireRole နှစ်ကြိမ်ခေါ်ရင် နှစ်ခုလုံး ပြည့်ရပါမယ်။ RequireClaim("permission") လို့ Type ပဲ စစ်ရင် reports.read တစ်ခုပဲရှိသူလည်း ဖြတ်သွားနိုင်ပါတယ်။ တန်ဖိုးအများကြီးထဲက တစ်ခုခုကို လက်ခံချင်ရင် `RequireClaim("department", "Sales", "Finance")` လို့ ရေးနိုင်ပါတယ်။

### ၅၅.၃။ Constants နဲ့ Default Permissions

`Common/Authentication/AppClaimTypes.cs`

```csharp
namespace AuthCourse.Api.Common.Authentication;

public static class AppClaimTypes
{
    public const string Role = "role";
    public const string Permission = "permission";
}
```

`Common/Authorization/AuthorizationPolicies.cs`

```csharp
namespace AuthCourse.Api.Common.Authorization;

public static class AuthorizationPolicies
{
    public const string AdminOnly = "AdminOnly";
    public const string StaffOrAdmin = "StaffOrAdmin";
    public const string CanReadUsers = "CanReadUsers";
}
```

`Common/Authorization/AppPermissions.cs`

```csharp
namespace AuthCourse.Api.Common.Authorization;

public static class AppPermissions
{
    public const string UsersRead = "users.read";
}
```

`Common/Authorization/DefaultRolePermissions.cs`

```csharp
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Common.Authorization;

public static class DefaultRolePermissions
{
    public static IReadOnlyList<string> GetPermissions(string role) =>
        role switch
        {
            AppRoles.Admin => [AppPermissions.UsersRead],
            AppRoles.Staff => [AppPermissions.UsersRead],
            AppRoles.User => [],
            _ => []
        };
}
```

Unknown Role အတွက် Permission မပေးပါဘူး။ Login Request ထဲက Permission ကို မယုံကြည်ပါနဲ့။ Chapter 53 က Database မှာ စစ်ပြီးသား Role ကိုပဲ သုံးပါမယ်။

### ၅၅.၄။ JWT ထဲ Permission ထည့်ခြင်း

`Infrastructure/Authentication/TokenService.cs` ကို အစားထိုးပါ။

```csharp
using System.Globalization;
using AuthCourse.Api.Common.Authorization;
using AuthCourse.Api.Common.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AuthCourse.Api.Features.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class TokenService : ITokenService
{
    private readonly JwtOptions _options;
    private readonly SigningCredentials _credentials;
    private readonly TimeProvider _timeProvider;

    public TokenService(
        IOptions<JwtOptions> options,
        TimeProvider timeProvider)
    {
        _options = options.Value;
        _timeProvider = timeProvider;

        var keyBytes = Convert.FromBase64String(_options.SecretKey);
        var securityKey = new SymmetricSecurityKey(keyBytes);
        _credentials = new SigningCredentials(
            securityKey, SecurityAlgorithms.HmacSha256);
    }

    public AccessTokenResult CreateAccessToken(long userId, string role)
    {
        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId));

        if (!AppRoles.IsKnown(role))
            throw new ArgumentException("Unknown role.", nameof(role));

        var now = _timeProvider.GetUtcNow();
        var issuedAt = DateTimeOffset
            .FromUnixTimeSeconds(now.ToUnixTimeSeconds())
            .UtcDateTime;
        var expiresAt = issuedAt.AddMinutes(_options.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub,
                userId.ToString(CultureInfo.InvariantCulture)),
            new Claim(AppClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString("N"))
        };

        foreach (var permission in DefaultRolePermissions.GetPermissions(role))
        {
            claims.Add(new Claim(AppClaimTypes.Permission, permission));
        }

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = issuedAt,
            NotBefore = issuedAt,
            Expires = expiresAt,
            SigningCredentials = _credentials
        };

        var handler = new JwtSecurityTokenHandler();
        var token = handler.CreateToken(descriptor);
        return new AccessTokenResult(handler.WriteToken(token), expiresAt);
    }
}
```

Role အလိုက် အရေအတွက် မတူလို့ List သုံးပါတယ်။ Permission တစ်ခုစီကို Claim တစ်ခုစီ ထည့်ပါတယ်။ ITokenService၊ LoginService နဲ့ Repository မပြောင်းပါဘူး။

JwtBearerOptionsSetup.cs မှာ `using AuthCourse.Api.Common.Authentication;` ထည့်ပြီး မူလ RoleClaimType စာကြောင်းကို `RoleClaimType = AppClaimTypes.Role,` နဲ့ အစားထိုးပါ။ MapInboundClaims ကို false ဆက်ထားပါ။ Chapter 51 က sub စစ်ဆေးမှုကို မဖယ်ပါနဲ့။

### ၅၅.၅။ Named Policies Register လုပ်ခြင်း

Program.cs မှာ အောက်ပါ imports တွေ ရှိကြောင်း စစ်ပါ။

```csharp
using AuthCourse.Api.Common.Authentication;
using AuthCourse.Api.Common.Authorization;
using AuthCourse.Api.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
```

Build မတိုင်မီ မူလ AddAuthorization() ကို အစားထိုးပါ။

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.AdminOnly, policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole(AppRoles.Admin);
    });

    options.AddPolicy(AuthorizationPolicies.StaffOrAdmin, policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole(AppRoles.Admin, AppRoles.Staff);
    });

    options.AddPolicy(AuthorizationPolicies.CanReadUsers, policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireRole(AppRoles.Admin, AppRoles.Staff);
        policy.RequireClaim(AppClaimTypes.Permission, AppPermissions.UsersRead);
    });
});
```

Policy တူတဲ့ Endpoint ဆယ်ခုမှာ Rule ပြောင်းချင်ရင် ဒီနေရာတစ်ခုတည်းမှာ ပြင်နိုင်ပါတယ်။

### ၅၅.၆။ Controller မှာ အသုံးပြုခြင်း

`Controllers/PolicyLabController.cs`

```csharp
using AuthCourse.Api.Common.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/policy-lab")]
[Authorize]
public sealed class PolicyLabController : ControllerBase
{
    [HttpGet("admin")]
    [Authorize(Policy = AuthorizationPolicies.AdminOnly)]
    public IActionResult AdminOnly() =>
        Ok(new { message = "Admin access granted." });

    [HttpGet("operations")]
    [Authorize(Policy = AuthorizationPolicies.StaffOrAdmin)]
    public IActionResult Operations() =>
        Ok(new { message = "Operations access granted." });

    [HttpGet("users")]
    [Authorize(Policy = AuthorizationPolicies.CanReadUsers)]
    public IActionResult ReadUsers() =>
        Ok(new { message = "User read permission granted." });
}
```

User List အစစ်မဖတ်သေးပါဘူး။ Policy အောင်မြင်မှ Action ထဲ ရောက်လာကြောင်း စမ်းဖို့ပါ။

### ၅၅.၇။ Service အတွင်း Policy စစ်ခြင်း

`Common/Authorization/ICurrentUserAuthorization.cs`

```csharp
namespace AuthCourse.Api.Common.Authorization;

public interface ICurrentUserAuthorization
{
    Task<bool> IsAllowedAsync(string policyName);
}
```

`Infrastructure/Authentication/CurrentUserAuthorization.cs`

```csharp
using AuthCourse.Api.Common.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class CurrentUserAuthorization(
    IHttpContextAccessor httpContextAccessor,
    IAuthorizationService authorizationService) : ICurrentUserAuthorization
{
    public async Task<bool> IsAllowedAsync(string policyName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(policyName);
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal?.Identity?.IsAuthenticated != true)
            return false;

        var result = await authorizationService.AuthorizeAsync(
            principal, null, policyName);
        return result.Succeeded;
    }
}
```

Program.cs မှာ Chapter 51 က AddHttpContextAccessor ကို ဆက်ထားပြီး Build မတိုင်မီ ထည့်ပါ။

```csharp
builder.Services.AddScoped<ICurrentUserAuthorization, CurrentUserAuthorization>();
```

Business Service ထဲမှာ အသုံးပြုပုံ နမူနာပါ။ ဒီ Class ကို ထပ်ထည့်စရာ မလိုသေးပါဘူး။

```csharp
using AuthCourse.Api.Common.Authorization;

public sealed class UserManagementService(ICurrentUserAuthorization authorization)
{
    public Task<bool> CanReadUsersAsync() =>
        authorization.IsAllowedAsync(AuthorizationPolicies.CanReadUsers);
}
```

AuthorizeAsync ရဲ့ ဒုတိယ Parameter က Resource ပါ။ ဒီနေရာမှာ Record သီးသန့် မစစ်လို့ null ပေးပါတယ်။ Controller က စစ်ပြီးတဲ့ Policy ကို အကြောင်းမရှိဘဲ ထပ်စစ်ဖို့ မလိုပါဘူး။ Chapter 56 မှာ လက်ရှိ Actor က ဘယ် Role ကို ဖန်တီးခွင့်ရှိသလဲဆိုတဲ့ ထပ်ဆောင်း Business Rule ကို Service မှာ စစ်ပါမယ်။

### ၅၅.၈။ Local Policy Lab

Program.cs မှာ app = builder.Build() ပြီးနောက် app.Run() မတိုင်မီ ယာယီထည့်ပါ။ Test Account အသစ် မလိုပါဘူး။

```csharp
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var auth = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
    foreach (var role in new[] { AppRoles.Admin, AppRoles.Staff, AppRoles.User })
    foreach (var hasPermission in new[] { true, false })
    {
        var claims = new List<Claim>
        {
            new Claim("sub", "1"),
            new Claim(AppClaimTypes.Role, role)
        };
        if (hasPermission)
            claims.Add(new Claim(AppClaimTypes.Permission, AppPermissions.UsersRead));

        var identity = new ClaimsIdentity(claims, "LocalPolicyTest", "name", AppClaimTypes.Role);
        var result = await auth.AuthorizeAsync(
            new ClaimsPrincipal(identity), null, AuthorizationPolicies.CanReadUsers);
        var expected = role != AppRoles.User && hasPermission;
        Console.WriteLine($"{role} permission={hasPermission} allowed={result.Succeeded}");
        if (result.Succeeded != expected)
            throw new InvalidOperationException("Policy test failed.");
    }
}
```

`dotnet run` နဲ့ Development မှာ စမ်းပါ။ ခြောက်မျိုးထဲမှာ Permission ပါတဲ့ ADMIN နဲ့ STAFF နှစ်ခုသာ true ဖြစ်ရပါမယ်။ ဒီ Test က Named Policy ကိုပဲ စစ်ပါတယ်။ HTTP နဲ့ JWT စစ်ဖို့ အောက်ပါ Lab ကို ဆက်လုပ်ပါ။ ယာယီ Block ကို ပြီးရင် ဖယ်ပါ။

### ၅၅.၉။ Postman Lab

`POST /api/auth/login` ကနေ Token အသစ်ယူပြီး Postman Bearer Token မှာ ထည့်ပါ။ `GET /api/policy-lab` နောက်မှာ အောက်ပါ Path တွေ တွဲခေါ်ပါ။

| Path | Token မပါ | USER | STAFF | ADMIN |
|---|---:|---:|---:|---:|
| /admin | 401 | 403 | 403 | 200 |
| /operations | 401 | 403 | 200 | 200 |
| /users | 401 | 403 | 200 | 200 |

သက်တမ်းရှိ STAFF Token အဟောင်းမှာ role ပဲပါရင် operations က 200၊ users က 403 ဖြစ်ပါမယ်။ Token အသစ်နဲ့လည်း မရရင် Claim Type၊ Value နဲ့ Policy Registration စစ်ပါ။ Lab ပြီးရင် PolicyLabController ကို ဖယ်နိုင်ပါတယ်။

### ၅၅.၁၀။ Design နဲ့ Exercises

JWT ထဲ Permission ထည့်ရင် Request တိုင်း Query မလိုပေမယ့် Token ကြီးလာပြီး ခွင့်ပြုချက်အဟောင်း ကျန်နိုင်ပါတယ်။ Database ကနေ ဖတ်ရင် လက်ရှိတန်ဖိုးရပြီး Query စရိတ်ရှိပါတယ်။ Cache သုံးရင် Permission ပြောင်းချိန်မှာ Cache ရှင်းဖို့ စီစဉ်ပါ။ Frontend Button ဖျောက်ထားရုံနဲ့ API ကို မကာကွယ်နိုင်ပါဘူး။

၁။ reports.read ကို ADMIN တစ်မျိုးတည်းပေးပြီး CanReadReports Policy နဲ့ reports Endpoint တည်ဆောက်ပါ။ Anonymous 401၊ USER နဲ့ STAFF 403၊ ADMIN 200 စမ်းပါ။
၂။ STAFF နှစ်ယောက် Permission မတူဖို့ ဘယ် Data ထပ်လိုမလဲ စဉ်းစားပါ။

### ၅၅.၁၁။ အနှစ်ချုပ်

Claim ထဲမှာ လုပ်ပိုင်ခွင့် ဖော်ပြပြီး Named Policy မှာ Role နဲ့ တွဲစစ်ခဲ့ပါတယ်။ နောက်အခန်းမှာ StaffOrAdmin ကို အသုံးပြုပြီး Account ဖန်တီးပါမယ်။

### ၅၅.၁၂။ References

- [Microsoft Learn — Claims](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/claims?view=aspnetcore-10.0)
- [Policies](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0)
- [Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0)

**စမ်းသပ်မှုမှတ်ချက်** — Build / Run မစမ်းရသေးပါ။ ဖော်ပြထားတဲ့ Lab ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

---

[Chapter 54](./54-Chapter%2054.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 56](./56-Chapter%2056.md)
