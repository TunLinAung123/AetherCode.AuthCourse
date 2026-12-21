## Chapter 54 — Role-based Authorization

### ၅၄.၁။ Login ဝင်ပြီးသား User ကို ဘာကြောင့် 403 ပြန်ပေးသလဲ

Customer တစ်ယောက်က ကိုယ့် Profile ကို ဖတ်လို့ရပေမယ့် ဝန်ထမ်းတွေအတွက် သတ်မှတ်ထားတဲ့ API ကို ခေါ်ရင် ဘာဖြစ်သင့်သလဲ။ ဒီအခန်းမှာ အသုံးပြုသူတစ်ယောက်ရဲ့ Token ကိုပဲ သုံးပြီး Endpoint သုံးခုမှာ ရလဒ်ကွာပုံကို စမ်းပါမယ်။

Chapter 53 ပြီးထားတဲ့ .NET 10 API၊ Development Database နဲ့ ကိုယ်တိုင် Register လုပ်ထားတဲ့ Test Account တစ်ခု လိုပါတယ်။ အခန်းပြီးရင် Role တစ်မျိုးတည်းနဲ့ Role အများကြီး ခွင့်ပြုပုံ၊ Controller နဲ့ Action ပေါ်က စည်းမျဉ်းတွေ ပေါင်းစပ်ပုံ၊ 401 နဲ့ 403 ခွဲခြားပုံကို လက်တွေ့အသုံးချနိုင်ပါမယ်။

### ၅၄.၂။ ခွင့်ပြုချက် အရင်သတ်မှတ်ခြင်း

အစစ်အမှန် စီမံခန့်ခွဲမှုလုပ်ငန်းတွေ မထည့်ခင် စမ်းသပ်ဖို့ Read-only Endpoint သုံးခု တည်ဆောက်ပါမယ်။ အားလုံးရဲ့ Route အစက `/api/role-lab` ဖြစ်ပါတယ်။

| GET Route | Token မပါ | USER | STAFF | ADMIN |
|---|---:|---:|---:|---:|
| /signed-in | 401 | 200 | 200 | 200 |
| /operations | 401 | 403 | 200 | 200 |
| /admin | 401 | 403 | 403 | 200 |

ADMIN က operations ကို ခေါ်နိုင်တာက ခွင့်ပြုစာရင်းထဲမှာ ADMIN ကို ထည့်ထားလို့ပါ။ ASP.NET Core က ADMIN ကို STAFF ရဲ့ အထက်အဆင့်လို့ အလိုအလျောက် မယူဆပါဘူး။ USER / CREDIT နဲ့ USER / PREPAID နှစ်ယောက်လုံးအတွက် USER ကော်လံအတိုင်းပဲ ဖြစ်ပါတယ်။

### ၅၄.၃။ ရှိပြီးသား Configuration စစ်ခြင်း

- Chapter 50 က Program.cs မှာ AddAuthentication၊ AddJwtBearer နဲ့ AddAuthorization Register လုပ်ပြီးသား ဖြစ်ရပါမယ်။ UseAuthentication ကို UseAuthorization ရှေ့မှာထားပြီး MapControllers ခေါ်ထားပါ။
- Chapter 51 ရဲ့ OnTokenValidated မှာ sub ကို စစ်တဲ့အပိုင်းကို ဆက်ထားပါ။
- Chapter 53 ရဲ့ TokenService က `role` Claim ထုတ်ပြီး JwtBearerOptionsSetup မှာ `MapInboundClaims = false` နဲ့ `RoleClaimType = "role"` သတ်မှတ်ထားရပါမယ်။
- `Common/Authentication/AppRoles.cs` မှာ Admin၊ Staff၊ User တို့ရဲ့ တန်ဖိုးတွေက ADMIN၊ STAFF၊ USER ဖြစ်ပါတယ်။

ဒီသင်ခန်းစာမှာ ကိုယ်တိုင်ထုတ်ထားတဲ့ JWT ရဲ့ Role Claim ကို သုံးပါတယ်။ ASP.NET Core Identity ရဲ့ Role Store၊ Database Table အသစ်နဲ့ NuGet Package ထပ်မလိုပါဘူး။

### ၅၄.၄။ Controller တည်ဆောက်ခြင်း

`Controllers/RoleLabController.cs` အသစ်ထည့်ပါ။ Chapter 51 ရဲ့ UsersController ကို ဆက်ထားပါ။ Chapter 53 က ယာယီ GetMyRole Action ကို ဖယ်ထားလည်း ဒီ Lab လုပ်လို့ရပါတယ်။

```csharp
using AuthCourse.Api.Common.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/role-lab")]
[Authorize]
public sealed class RoleLabController : ControllerBase
{
    private const string OperationsRoles =
        AppRoles.Admin + "," + AppRoles.Staff;

    [HttpGet("signed-in")]
    public IActionResult SignedIn()
    {
        return Ok(new { area = "signed-in" });
    }

    [HttpGet("operations")]
    [Authorize(Roles = OperationsRoles)]
    public IActionResult Operations()
    {
        return Ok(new { area = "operations" });
    }

    [HttpGet("admin")]
    [Authorize(Roles = AppRoles.Admin)]
    public IActionResult AdminOnly()
    {
        return Ok(new { area = "admin" });
    }
}
```

၁။ Controller ပေါ်က `[Authorize]` ကြောင့် Action သုံးခုလုံးမှာ Authentication လိုပါတယ်။ SignedIn မှာ သီးခြား Role မတောင်းပါဘူး။

၂။ OperationsRoles ရဲ့ Compile-time Value က `"ADMIN,STAFF"` ဖြစ်ပါတယ်။ Attribute Argument အတွက် Constant သုံးနိုင်အောင် AppRoles မှာ const သတ်မှတ်ထားပါတယ်။ ဒီစာရင်းထဲက တစ်မျိုးမျိုး ရှိရင် Role စည်းမျဉ်း ပြည့်ပါတယ်။

၃။ AdminOnly မှာ ADMIN တစ်မျိုးတည်းကို ခွင့်ပြုပါတယ်။ Method နာမည်ကို AdminOnly လို့ပေးထားတာထက် အပေါ်က Authorize Attribute ကသာ အမှန်တကယ် ကန့်သတ်ပေးပါတယ်။

၄။ Action သုံးခုက သတ်မှတ်ထားတဲ့ စာသားပဲ ပြန်ပေးပါတယ်။ ဒီ Lab မှာ Login လုပ်ချိန်က Database ဖတ်ပြီး JWT ထုတ်ထားပြီးသားဖြစ်လို့ Protected Request တိုင်းမှာ Role ပြန်ဖတ်မယ့် Service နဲ့ Repository အသစ် မလိုပါဘူး။

### ၅၄.၅။ OR နဲ့ AND မမှားစေဖို့

အောက်က နမူနာနှစ်ခုကို နှိုင်းကြည့်ပါ။ နှစ်ခုလုံးကို Controller ထဲ ထပ်ထည့်စရာ မလိုပါဘူး။

```csharp
[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Staff)]
```

ဒီတစ်ခုက ADMIN **သို့မဟုတ်** STAFF ဖြစ်ရပါမယ်။

```csharp
[Authorize(Roles = AppRoles.Admin)]
[Authorize(Roles = AppRoles.Staff)]
```

ဒီတစ်ခုက ADMIN **နဲ့** STAFF နှစ်ခုလုံး ရှိရပါမယ်။ Chapter 53 က User တစ်ယောက်အတွက် Role တစ်ခုသာ ထုတ်ပေးလို့ လက်ရှိ Token တွေနဲ့ ဒီစည်းမျဉ်းကို မဖြည့်ဆည်းနိုင်ပါဘူး။

Controller မှာ ADMIN သတ်မှတ်ပြီး Action မှာ STAFF သတ်မှတ်ရင်လည်း စည်းမျဉ်းနှစ်ခုလုံး ပြည့်ရပါတယ်။ Action က Controller ရဲ့ စည်းမျဉ်းကို အစားမထိုးပါဘူး။ ဒါကြောင့် ဒီ Lab မှာ Controller ကို Authentication ပဲ တောင်းထားပြီး Role ကန့်သတ်ချက်ကို Action တစ်ခုချင်းစီမှာ ရေးထားပါတယ်။

### ၅၄.၆။ Request ကနေ Response အထိ

```mermaid
flowchart TD
    A[GET /api/role-lab/operations] --> B{Authenticated?}
    B -->|No| C[401 Unauthorized]
    B -->|Yes| D{ADMIN or STAFF?}
    D -->|No| E[403 Forbidden]
    D -->|Yes| F[Operations action]
    F --> G[200 OK]
```

JWT Bearer Handler က Signature၊ Issuer၊ Audience၊ သက်တမ်းနဲ့ သတ်မှတ်ထားတဲ့ Subject ကို စစ်ပါတယ်။ Authorization Middleware က Endpoint ရဲ့ လိုအပ်ချက်တွေနဲ့ Principal ကို တိုက်စစ်ပါတယ်။ မအောင်မြင်ရင် Controller Action ထဲ မဝင်ပါဘူး။

| Status | ဒီ Lab မှာ ဆိုလိုတာ | အရင်စစ်ရန် |
|---|---|---|
| 401 | လက်ခံနိုင်တဲ့ Identity မရ | Bearer Header၊ Token သက်တမ်း၊ sub |
| 403 | Identity ရပေမယ့် Role မကိုက် | role Claim၊ RoleClaimType၊ ခွင့်ပြုစာရင်း |
| 200 | စစ်ဆေးချက်အားလုံး အောင်မြင် | Response ထဲက area |

Chapter 48 က Login Failure JSON ကို ဒီ Middleware က အလိုအလျောက် ပြန်မပေးပါဘူး။ Body အလွတ်ဖြစ်ရင် Status Code ကို အရင်ကြည့်ပါ။

### ၅၄.၇။ Test Account တစ်ခုနဲ့ 401၊ 200၊ 403 ကို စမ်းခြင်း

AuthCourse.Api Project Folder မှာ အောက်ပါ Command တွေကို အစဉ်လိုက် Run ပါ။

```powershell
dotnet build
dotnet run
```

Postman မှာ Application ပြထားတဲ့ HTTPS Base URL ကို သုံးပါ။ Parent Collection က Token ဆက်ခံနေရင် ပထမ Request မှာ No Auth ရွေးပါ။

၁။ Token မပါဘဲ `GET /api/role-lab/signed-in` ခေါ်ပါ။ 401 ရသင့်ပါတယ်။

၂။ Chapter 53 ပြင်ဆင်ပြီးနောက် ကိုယ်တိုင် Register လုပ်ထားတဲ့ Development Account နဲ့ Login အသစ်ဝင်ပါ။ Placeholder တွေကို ကိုယ့် Test Data နဲ့ အစားထိုးပါ။

```http
POST /api/auth/login
Content-Type: application/json

{
  "phoneNumber": "<test-phone>",
  "password": "<test-password>"
}
```

၃။ Login Response ထဲက accessToken တန်ဖိုးကို Postman → Authorization → Bearer Token ထဲ ထည့်ပါ။ Bearer ကို ထပ်မရိုက်ပါနဲ့။ Token တစ်ခုတည်းနဲ့ အောက်က Request သုံးခုကို အစဉ်လိုက် ခေါ်ပါ။

```http
GET /api/role-lab/signed-in
```

မျှော်မှန်းရလဒ်က 200 ဖြစ်ပါတယ်။

```json
{ "area": "signed-in" }
```

```http
GET /api/role-lab/operations
```

```http
GET /api/role-lab/admin
```

နောက်ဆုံးနှစ်ခုလုံးမှာ USER အတွက် 403 ရသင့်ပါတယ်။ သက်တမ်းရှိတဲ့ USER Token အသစ်နဲ့ ထပ်ခေါ်လည်း ခွင့်ပြုစာရင်း မပြောင်းရင် 403 ပဲ ရပါမယ်။

၄။ Operations နဲ့ AdminOnly ရဲ့ return စာကြောင်းတွေမှာ Breakpoint ထားပါ။ USER Token နဲ့ ခေါ်ရင် Breakpoint မရောက်သင့်ပါဘူး။ Development မှာ STAFF နဲ့ ADMIN Test Account တွေ ရှိပြီးသားဆိုရင် သီးခြား Login ဝင်ပြီး အပိုင်း ၅၄.၂ ရဲ့ ဇယားနဲ့ တိုက်စစ်ပါ။

### ၅၄.၈။ Staff နဲ့ Admin Account မရှိသေးရင်

Role စစ်တဲ့ Logic ကို HTTP ပြင်ပမှာ သီးခြားစမ်းနိုင်ပါတယ်။ `dotnet run` ကို ရပ်ပြီး Local Development Project ရဲ့ Program.cs မှာ အောက်ပါ imports ထည့်ပါ။ ရှိပြီးသားတွေ ထပ်မထည့်ပါနဲ့။

```csharp
using System.Security.Claims;
using AuthCourse.Api.Common.Authentication;
using Microsoft.AspNetCore.Authorization;
```

ရှိပြီးသား `var app = builder.Build();` အောက်၊ `app.Run();` မတိုင်မီ ဒီယာယီ Test Block ထည့်ပါ။

```csharp
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var auth = scope.ServiceProvider
        .GetRequiredService<IAuthorizationService>();

    var operations = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireRole(AppRoles.Admin, AppRoles.Staff)
        .Build();

    var adminOnly = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireRole(AppRoles.Admin)
        .Build();

    var cases = new[]
    {
        (Role: AppRoles.User, Ops: false, Admin: false),
        (Role: AppRoles.Staff, Ops: true, Admin: false),
        (Role: AppRoles.Admin, Ops: true, Admin: true)
    };

    foreach (var item in cases)
    {
        var identity = new ClaimsIdentity(
            new[] { new Claim("role", item.Role) },
            "LocalLab", "name", "role");

        var principal = new ClaimsPrincipal(identity);
        var ops = await auth.AuthorizeAsync(principal, null, operations);
        var admin = await auth.AuthorizeAsync(principal, null, adminOnly);

        if (ops.Succeeded != item.Ops || admin.Succeeded != item.Admin)
            throw new InvalidOperationException($"Unexpected role result for {item.Role}");

        Console.WriteLine(
            $"{item.Role}: operations={ops.Succeeded}, admin={admin.Succeeded}");
    }
}
```

Development Environment နဲ့ ပြန် Run ပါ။ မျှော်မှန်း Console Output က အောက်ပါအတိုင်းပါ။

```text
USER: operations=False, admin=False
STAFF: operations=True, admin=False
ADMIN: operations=True, admin=True
```

ဒီ Code က Memory ထဲမှာ Principal သုံးခုဖန်တီးပြီး Role စည်းမျဉ်းကို သီးသန့်စစ်ပါတယ်။ HTTP Request ရဲ့ User ကို အစားမထိုးပါဘူး။ JWT Signature၊ Middleware နဲ့ Controller ရဲ့ Attribute တွေကို ဒီ Test က မစစ်နိုင်လို့ နောက်ပိုင်း Test Account အစစ်တွေရတဲ့အခါ HTTP ဇယားကို ပြန်စမ်းပါ။ စမ်းပြီးရင် ယာယီ Block နဲ့ အသစ်ထည့်ထားတဲ့ အသုံးမလိုတော့တဲ့ imports တွေကို ဖယ်ပါ။

### ၅၄.၉။ အမှားရှာခြင်းနဲ့ လုံခြုံရေး

- **အားလုံး 404 ဖြစ်ရင်** Base URL၊ Port၊ Route နဲ့ MapControllers ကို စစ်ပါ။
- **signed-in 200၊ operations 403 ဖြစ်ရင်** USER အတွက် မှန်ပါတယ်။ STAFF ဖြစ်သင့်ရင် Chapter 53 က Role ထည့်ပြီးနောက် Login အသစ်ဝင်ထားသလား၊ Claim Type က role ဖြစ်သလား၊ တန်ဖိုးက STAFF လို့ စာလုံးအကြီးမှန်သလား စစ်ပါ။
- **Token မပါဘဲ 200 ရရင်** Postman က Parent Authorization ဆက်ခံနေလား၊ Controller သို့မဟုတ် Action ပေါ်မှာ AllowAnonymous ပါနေလား စစ်ပါ။ AllowAnonymous က Authorize စစ်ဆေးမှုကို ကျော်စေနိုင်ပါတယ်။
- **Role ပြောင်းပြီးနောက် အဟောင်းနဲ့ ဝင်လို့ရနေသေးရင်** JWT ထဲက Role ဟာ Token ထုတ်ချိန်က တန်ဖိုးပါ။ အခွင့်အရေး ချက်ချင်းရုပ်သိမ်းဖို့ လိုရင် Server ဘက်မှာ လက်ရှိ Account သို့မဟုတ် Session အခြေအနေ ထပ်စစ်ဖို့ လိုပါတယ်။
- STAFF Role ရှိတယ်ဆိုရုံနဲ့ Customer Record အားလုံးကို ကြည့်ခွင့်မရပါဘူး။ သက်ဆိုင်ရာ Record ကို ကြည့်ပိုင်ခွင့်ရှိမရှိ Chapter 51 မှာ ဆွေးနွေးခဲ့သလို ထပ်စစ်ရပါမယ်။

### ၅၄.၁၀။ လေ့ကျင့်ခန်းနဲ့ အနှစ်ချုပ်

၁။ Local Lab မှာ OperationsRoles ကို AppRoles.Staff တစ်မျိုးတည်း ယာယီပြောင်းပါ။ ADMIN အတွက် ဘာရမလဲ ခန့်မှန်းပြီး ဇယားဆွဲပါ။ မူလတန်ဖိုး ပြန်ထားပါ။

၂။ Chapter 53 မတိုင်မီ ထုတ်ထားတဲ့ သက်တမ်းရှိ Token မှာ role မပါရင် signed-in နဲ့ admin ဘာကြောင့် မတူတဲ့ Status ရနိုင်သလဲ ရှင်းပြပါ။

၃။ Admin သို့မဟုတ် Staff ဖြစ်ပြီး သီးခြားခွင့်ပြုချက်တစ်ခုပါ ရှိရမယ်ဆိုရင် Role တစ်ခုတည်းနဲ့ ဖော်ပြဖို့ ဘာကြောင့် ခက်လာသလဲ စဉ်းစားပါ။

Lab ပြီးရင် RoleLabController ကို ဖယ်ရှားနိုင်ပါတယ်။ မူလ UsersController နဲ့ AuthController ကို ဆက်ထားပါ။ ဒီအခန်းမှာ Role တစ်မျိုးမျိုး လက်ခံဖို့ Comma စာရင်းသုံးပြီး သီးခြား Authorize စည်းမျဉ်းတွေကို အားလုံးပြည့်ရကြောင်း လေ့လာခဲ့ပါတယ်။ Chapter 55 မှာ Claim နဲ့ Policy ကို သုံးပြီး ပိုအသေးစိတ်တဲ့ စည်းမျဉ်းတွေ ရေးပါမယ်။

**စမ်းသပ်မှုမှတ်ချက်** — .NET 10 Build၊ Local Role Test နဲ့ HTTP Requests ကို မစမ်းရသေးပါ။ ဖော်ပြထားတဲ့ ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

### References

- [Microsoft Learn — Role-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0)
- [Microsoft Learn — Simple authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/simple?view=aspnetcore-10.0)
- [Microsoft Learn — Claims mapping](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/claims?view=aspnetcore-10.0)

---

[Chapter 53](./53-Chapter%2053.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 55](./55-Chapter%2055.md)
