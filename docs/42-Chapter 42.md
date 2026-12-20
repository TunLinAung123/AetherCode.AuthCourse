## Chapter 42 — `AddAuthentication()`၊ `UseAuthentication()` နဲ့ `[Authorize]`

### ၄၂.၁။ Chapter Introduction

Chapter 41 မှ Scheme၊ Handler နှင့် Middleware တို့ကို .NET 10 Controller API တွင် ချိတ်ဆက်မည်။ GET /api/access/public ကို Token မပါဘဲ ခေါ်နိုင်ပြီး GET /api/access/member ကို Valid Bearer JWT ဖြင့် ခေါ်မည်။ Lab ကို သီးခြား Project တွင် ဆောက်ပြီး Local Test Token ကို dotnet user-jwts ဖြင့် ထုတ်မည်။

### ၄၂.၂။ Code အပိုင်းတစ်ခုချင်း၏ တာဝန်

| Code | တာဝန် |
| --- | --- |
| AddAuthentication(...) | Authentication Services ထည့်ပြီး Default Scheme ရွေးသည်။ |
| AddJwtBearer(...) | JWT Bearer Handler နှင့် Options ထည့်သည်။ |
| AddAuthorization() | Authorization Services ထည့်သည်။ |
| UseAuthentication() | Authentication ကို Request Pipeline ထဲ ချိတ်သည်။ |
| UseAuthorization() | Endpoint Access Requirements ကို စစ်သည်။ |
| [Authorize] | Endpoint အတွက် Authorization Requirement သတ်မှတ်သည်။ |

ဤ Lab တွင် [Authorize] က Default Policy ဖြင့် Authenticated User တောင်းသည်။

### ၄၂.၃။ Project ဖန်တီးခြင်း

Repository Root မှ PowerShell တွင် Run ပါ။

```powershell
dotnet new webapi --name JwtBearerDemo --framework net10.0 --use-controllers --no-openapi --output labs/JwtBearerDemo
Set-Location labs/JwtBearerDemo
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version 10.0.15
```

နောက် Commands များကို JwtBearerDemo.csproj ရှိသော Folder မှ ဆက်လုပ်ပါ။

### ၄၂.၄။ Controller ရေးခြင်း

Controllers/AccessController.cs ဖိုင် ဖန်တီးပါ။

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtBearerDemo.Controllers;

[ApiController]
[Route("api/access")]
public sealed class AccessController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok(new
        {
            message = "Public endpoint"
        });
    }

    [Authorize]
    [HttpGet("member")]
    public IActionResult Member()
    {
        return Ok(new
        {
            message = "Protected endpoint",
            authenticated = User.Identity?.IsAuthenticated == true
        });
    }
}
```

AllowAnonymous က Public Action ကို Anonymous Access ပေးသည်။ Member Action သည် Authorization Requirement ပြည့်မှ ဆက်အလုပ်လုပ်သည်။ authenticated Field က Principal ရောက်လာပုံကို ပြသည်။

### ၄၂.၅။ Registration နှင့် Middleware

Lab Project ရှိ Program.cs ကို အောက်ပါအတိုင်း ရေးပါ။

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters.RequireSignedTokens = true;
        options.TokenValidationParameters.ValidateIssuerSigningKey = true;
        options.TokenValidationParameters.ValidateIssuer = true;
        options.TokenValidationParameters.ValidateAudience = true;
        options.TokenValidationParameters.ValidateLifetime = true;
        options.TokenValidationParameters.RequireExpirationTime = true;
        options.TokenValidationParameters.ClockSkew = TimeSpan.Zero;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
```

JwtBearerDefaults.AuthenticationScheme က Bearer Scheme ကို ရွေးသည်။ AddJwtBearer က Handler ထည့်ပြီး MapInboundClaims = false က Token Claim Type အမည်များကို မူလအတိုင်း ထားပေးသည်။ UseAuthentication ကို UseAuthorization ရှေ့တွင် ထားသဖြင့် Authentication ရလဒ်မှ Principal ကို Endpoint Requirement စစ်ရာတွင် အသုံးပြုနိုင်သည်။

### ၄၂.၆။ Development JWT ထုတ်ခြင်း

```powershell
dotnet user-jwts create --name DemoUser --audience jwt-bearer-demo
```

Local Test JWT ကို စမ်းသပ်ရန် ခေတ္တကူးထားပါ။ Tool က Issuer နှင့် Audience တို့ကို appsettings.Development.json ရှိ Authentication:Schemes:Bearer အောက်တွင် စီစဉ်ပေးပြီး Signing Key ကို User Secrets တွင် ထားသည်။ Development Environment တွင် Handler က ထို Settings များကို အသုံးပြုနိုင်သည်။ Test Token ကို Git History ထဲ မထည့်ပါနှင့်။

### ၄၂.၇။ API Run ခြင်း

```powershell
dotnet dev-certs https --trust
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --no-launch-profile --urls https://localhost:7242
```

Startup Log တွင် Port 7242 ပေါ် နားထောင်နေကြောင်း စစ်ပါ။ Port ကို ပြောင်းလျှင် အောက်ပါ Request URLs တွင်လည်း ပြောင်းပါ။ Audience ကို jwt-bearer-demo ဟု သီးခြား သတ်မှတ်ထားသည်။

### ၄၂.၈။ Request သုံးမျိုး စမ်းခြင်း

API Run နေစဉ် အခြား PowerShell Window မှ စမ်းပါ။

```powershell
curl.exe -i https://localhost:7242/api/access/public
curl.exe -i https://localhost:7242/api/access/member
```

ပထမ Request က 200 OK ပြန်သင့်သည်။ ဒုတိယ Request က 401 Unauthorized နှင့် WWW-Authenticate: Bearer ပြန်သင့်သည်။

```powershell
$token = Read-Host 'Paste the local test JWT'
curl.exe -i -H "Authorization: Bearer $token" https://localhost:7242/api/access/member
Remove-Variable token
```

Validation အောင်မြင်လျှင် 200 OK နှင့် အောက်ပါ Response ရသင့်သည်။

```json
{
  "message": "Protected endpoint",
  "authenticated": true
}
```

| Request | မျှော်မှန်းရလဒ် |
| --- | --- |
| Public၊ Token မပါ | 200 OK |
| Protected၊ Token မပါ | 401 Unauthorized |
| Protected၊ Valid Token ပါ | 200 OK နှင့် authenticated: true |

### ၄၂.၉။ Valid Token ထည့်ပြီး 401 ရလျှင်

| စစ်ဆေးရန် | ကြည့်ရမည့်အချက် |
| --- | --- |
| Project | Token ကို JwtBearerDemo Project အတွက် ထုတ်ထားသလား။ |
| Environment | Development ဖြင့် Run နေသလား။ |
| Header | Bearer၊ Space နှင့် JWT အပြည့် ပါသလား။ |
| Issuer နှင့် Audience | Development Settings နှင့် Token ကိုက်ညီသလား။ |
| Lifetime | Token သက်တမ်းကုန်နေသလား။ |

Validation Checks ဆက်ထားပြီး ဘယ် Requirement မကိုက်သလဲ ခွဲစစ်ပါ။

### ၄၂.၁၀။ Exercises

၁။ Member Action တွင် Breakpoint ထားပြီး Token မပါသော Request နှင့် Valid Token ပါသော Request ကို နှိုင်းယှဉ်ပါ။  
၂။ Valid Token ရှိသော်လည်း Header မထည့်ဘဲ ခေါ်ပါ။ Server ဘက်က ဘာလက်ခံရသလဲ ရှင်းပြပါ။  
၃။ Request သုံးမျိုးအတွက် Scheme၊ Handler Result နှင့် Action ဆီ ရောက်မရောက် မှတ်သားပါ။

### ၄၂.၁၁။ Chapter Summary

Registration က Handler ထည့်ပေးသည်။ Middleware က Token စစ်ဆေးပြီး Principal ပြင်ဆင်သည်။ [Authorize] က Endpoint Access Requirement ကို အသုံးချပေးသည်။

ဤ Lab ကို ဒီနေရာမှာ Build / Run မစမ်းသပ်ရသေးပါ။ HTTP Status နှင့် Response များသည် Local Lab အတွက် မျှော်မှန်းရလဒ်များ ဖြစ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 43 — 401 Unauthorized နဲ့ 403 Forbidden** ဖြစ်သည်။

### References

- [ASP.NET Core Authentication Overview](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0)
- [Manage JWTs in Development with dotnet user-jwts](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authentication.JwtBearer 10.0.15](https://www.nuget.org/packages/Microsoft.AspNetCore.Authentication.JwtBearer/10.0.15)

---

[ယခင်အခန်း — Chapter 41](./41-Chapter%2041.md) | [Table of Contents](./00-Tableof_Contents.md)
