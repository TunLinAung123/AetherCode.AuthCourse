## Chapter 49 — JWT Options နဲ့ Token Service

### ၄၉.၁။ Login ပြီးရင် ဘာဆက်ဖြစ်မလဲ

Chapter 48 မှာ Login အောင်မြင်ရင် `{"userId": 1}` ရပါတယ်။ နောက်တစ်ကြိမ် `GET /api/users/me` ခေါ်တဲ့အခါ User ID တစ်ခုတည်းနဲ့ တောင်းဆိုသူရဲ့ Identity ကို အတည်မပြုနိုင်ပါဘူး။ Request တိုင်း Password ထပ်မပို့ရအောင် သက်တမ်းတိုတဲ့ Access Token ထုတ်ပေးပါမယ်။

ဒီအခန်းပြီးရင် JWT Settings ကို Options Pattern နဲ့ ဖတ်နိုင်မယ်၊ Secret Key ကို Git ပြင်ပမှာ သိမ်းနိုင်မယ်၊ Configuration မှားရင် Startup မှာ သိနိုင်မယ်၊ User ID ကနေ Signed JWT ထုတ်ပေးတဲ့ Service ရေးနိုင်ပါမယ်။

```mermaid
sequenceDiagram
    participant C as Client
    participant A as Auth API
    participant D as PostgreSQL
    C->>A: POST /api/auth/login
    A->>D: Find user
    D-->>A: User and password hash
    A->>A: Verify password and status
    A-->>C: Signed access token
    C->>A: GET /api/users/me with bearer token
    A->>A: Validate token
    A-->>C: Profile
```

ဒီအခန်းမှာ Token ထုတ်တဲ့အပိုင်းကို ပြင်ဆင်ပါမယ်။ Login နဲ့ ချိတ်ပြီး Token စစ်တာကို Chapter 50 မှာ လုပ်ပါမယ်။

### ၄၉.၂။ JWT Configuration

| Setting | JWT Claim | အဓိပ္ပာယ် |
|---|---|---|
| Issuer | iss | Token ထုတ်ပေးသူ |
| Audience | aud | Token ကို လက်ခံအသုံးပြုမယ့် API |
| SecretKey | မပါဝင်ပါ | HS256 နဲ့ Sign လုပ်ဖို့ လျှို့ဝှက် Key |
| AccessTokenMinutes | exp တွက်ရန် | Token သက်တမ်း မိနစ် |

လက်ရှိ API က Token ထုတ်ပေးသူလည်းဖြစ်၊ လက်ခံသူလည်းဖြစ်လို့ Issuer နဲ့ Audience နှစ်ခုလုံးကို AuthCourse.Api လို့ သတ်မှတ်ထားပါတယ်။ API တွေခွဲထားရင် Audience ကို သက်ဆိုင်ရာ Resource Server အလိုက် ရွေးပါ။

### ၄၉.၃။ NuGet Package ထည့်ခြင်း

Visual Studio မှာ AuthCourse.Api → Manage NuGet Packages → Browse ကနေ `Microsoft.AspNetCore.Authentication.JwtBearer` ရဲ့ Stable 10.0.x ကို Install ပါ။ CLI သုံးရင် AuthCourse.Api Project Folder မှာ အောက်ပါ Command ကို သုံးပါ။

```powershell
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer --version "10.0.*"
```

ဒီ Package နဲ့အတူ IdentityModel Dependencies တွေပါ ရလာပါမယ်။ အဖွဲ့လိုက် အတူတူ Build လုပ်ဖို့ ရွေးထားတဲ့ Stable Patch Version ကို Project File မှာ အတိအကျ သတ်မှတ်ထားနိုင်ပါတယ်။

### ၄၉.၄။ appsettings.json

ရှိပြီးသား Database နဲ့ Logging Settings တွေကို ဆက်ထားပြီး အောက်ပါ `Jwt` Section ကို Root Object ထဲ ထည့်ပါ။

```json
{
  "Jwt": {
    "Issuer": "AuthCourse.Api",
    "Audience": "AuthCourse.Api",
    "AccessTokenMinutes": 15
  }
}
```

SecretKey ကို GitHub ပေါ်တင်မယ့် Configuration ထဲ မထည့်ပါနဲ့။

### ၄၉.၅။ Development Secret Key ထုတ်ခြင်း

AuthCourse.Api Project မှာ User Secrets သုံးပြီးသားဆိုရင် ပထမ Command ကို ကျော်ပါ။

```powershell
dotnet user-secrets init
```

Windows PowerShell မှာ Random 32 bytes ထုတ်ပြီး Base64 ပြောင်းသိမ်းပါ။ HS256 အတွက် အနည်းဆုံး 256 bits လိုအပ်ပါတယ်။

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
try {
    $rng.GetBytes($bytes)
    $secretKey = [Convert]::ToBase64String($bytes)
    dotnet user-secrets set "Jwt:SecretKey" $secretKey
}
finally {
    $rng.Dispose()
    Remove-Variable secretKey, bytes, rng -ErrorAction SilentlyContinue
}
```

Development မှာ Default Configuration က appsettings.json နဲ့ User Secrets ကို ပေါင်းဖတ်ပါတယ်။ Base64 က Encoding ဖြစ်ပြီး User Secrets ထဲက တန်ဖိုးတွေကို Encrypt မလုပ်ထားပါဘူး။ Production မှာ Secret Manager ကို သုံးပါ။ Key ပေါက်ကြားသွားရင် Git ထဲက စာကြောင်းဖျက်ရုံနဲ့ မလုံလောက်ပါဘူး။ Key ကို လဲပြီး ထိခိုက်နိုင်တဲ့ Token တွေကို ပြန်လည်စီမံပါ။

### ၄၉.၆။ JwtOptions တည်ဆောက်ခြင်း

`Infrastructure/Authentication/JwtOptions.cs`

```csharp
namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int AccessTokenMinutes { get; set; }

    public static bool HasValidSecretKey(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            return Convert.FromBase64String(value).Length >= 32;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
```

`configuration["Jwt:Issure"]` လို့ စာလုံးပေါင်းမှားရင် Compiler က မသိနိုင်ပါဘူး။ Options သုံးရင် `options.Issuer` လို့ Property နဲ့ ဖတ်နိုင်ပါတယ်။ Key အရှည်ကို Base64 Decode ပြီးမှ စစ်ပါတယ်။ အရှည်ပြည့်ရုံနဲ့ Randomness လုံလောက်ကြောင်း မသိနိုင်လို့ Key ဖန်တီးစဉ်ကတည်းက RandomNumberGenerator သုံးထားပါတယ်။

### ၄၉.၇။ Startup မှာ Configuration စစ်ခြင်း

Program.cs အပေါ်မှာ `using AuthCourse.Api.Infrastructure.Authentication;` ထည့်ပါ။ `builder.Build()` မတိုင်မီ Register လုပ်ပါ။

```csharp
builder.Services.AddOptions<JwtOptions>()
    .BindConfiguration(JwtOptions.SectionName)
    .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer),
        "JWT Issuer is required.")
    .Validate(o => !string.IsNullOrWhiteSpace(o.Audience),
        "JWT Audience is required.")
    .Validate(o => JwtOptions.HasValidSecretKey(o.SecretKey),
        "JWT SecretKey must contain at least 32 decoded bytes.")
    .Validate(o => o.AccessTokenMinutes is > 0 and <= 60,
        "Access token lifetime must be between 1 and 60 minutes.")
    .ValidateOnStart();
```

BindConfiguration က Jwt Section ကို Object ထဲ ဖြည့်ပါတယ်။ Validate က စည်းမျဉ်းတစ်ခုစီ စစ်ပါတယ်။ 1–60 မိနစ်ဟာ ဒီ Project အတွက် သတ်မှတ်ချက်ပါ။ ValidateOnStart ကြောင့် Configuration မှားရင် ပထမ Login အထိ စောင့်စရာမလိုဘဲ Startup မှာ OptionsValidationException ရပါမယ်။

### ၄၉.၈။ Token Service Contract

`Features/Auth/AccessTokenResult.cs`

```csharp
namespace AuthCourse.Api.Features.Auth;

public sealed record AccessTokenResult(
    string AccessToken,
    DateTime ExpiresAtUtc);
```

`Features/Auth/ITokenService.cs`

```csharp
namespace AuthCourse.Api.Features.Auth;

public interface ITokenService
{
    AccessTokenResult CreateAccessToken(long userId);
}
```

LoginService က User ID ပေးပြီး Token နဲ့ သက်တမ်းကုန်ချိန် ပြန်ယူပါမယ်။ Signing Algorithm နဲ့ Key ဖတ်ပုံကို TokenService ထဲမှာ စုထားပါမယ်။

### ၄၉.၉။ TokenService တည်ဆောက်ခြင်း

`Infrastructure/Authentication/TokenService.cs`

```csharp
using System.Globalization;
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

    public AccessTokenResult CreateAccessToken(long userId)
    {
        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId));

        var now = _timeProvider.GetUtcNow();
        var issuedAt = DateTimeOffset
            .FromUnixTimeSeconds(now.ToUnixTimeSeconds())
            .UtcDateTime;
        var expiresAt = issuedAt.AddMinutes(_options.AccessTokenMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,
                userId.ToString(CultureInfo.InvariantCulture)),
            new Claim(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString("N"))
        };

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

### ၄၉.၁၀။ Token တစ်ခု ဘယ်လိုရလာသလဲ

၁။ `options.Value` ကနေ စစ်ဆေးပြီးသား Configuration ကို ယူပါတယ်။ `Convert.FromBase64String` က မူလ Random Bytes ကို ပြန်ပေးပါတယ်။ `Encoding.UTF8.GetBytes` သုံးရင် Base64 စာလုံးတွေရဲ့ Bytes ကို ရမယ်။

၂။ SymmetricSecurityKey နဲ့ HS256 ကို SigningCredentials ထဲမှာ တွဲထားပါတယ်။ Token ထုတ်သူနဲ့ စစ်ဆေးသူက တူညီတဲ့ Secret ကို သုံးပါတယ်။ ဒီ Key ရသူက Token လည်း ထုတ်နိုင်လို့ Client ကို မပေးရပါဘူး။

၃။ TimeProvider ကနေ UTC အချိန်ရယူပြီး JWT Timestamp နဲ့ ကိုက်အောင် စက္ကန့်အထိယူပါတယ်။ 10:00 UTC မှာ ထုတ်ပြီး သက်တမ်း 15 မိနစ်ဆိုရင် 10:15 UTC မှာ ကုန်ပါမယ်။ စမ်းသပ်တဲ့အခါ TimeProvider အစားထိုးပြီး အချိန်ကို ထိန်းနိုင်ပါတယ်။

၄။ `sub` က User ကို ရည်ညွှန်းပြီး `jti` က Token ကို ခွဲခြားပေးပါတယ်။ User တစ်ယောက် Login နှစ်ကြိမ်ဝင်ရင် sub တူပြီး jti ကွဲပါမယ်။ jti ပါရုံနဲ့ Token ကို ပြန်သုံးတာ အလိုအလျောက် မတားနိုင်ပါဘူး။

၅။ Descriptor ထဲက IssuedAt၊ NotBefore၊ Expires တွေဟာ `iat`၊ `nbf`၊ `exp` ဖြစ်လာပါတယ်။ CreateToken က Token Object တည်ဆောက်ပြီး WriteToken က ပေးပို့နိုင်တဲ့ String ပြန်ပေးပါတယ်။

### ၄၉.၁၁။ Dependency Injection

Program.cs မှာ `using AuthCourse.Api.Features.Auth;` ရှိကြောင်းစစ်ပြီး Build မတိုင်မီ ထည့်ပါ။

```csharp
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
builder.Services.AddSingleton<ITokenService, TokenService>();
```

User ID နဲ့ Claims တွေကို Method Local Variables ထဲမှာသာ ထားလို့ Request တွေကြား မရောပါဘူး။ Singleton ထဲမှာ Scoped DbSession မထည့်ပါနဲ့။ ဒီနမူနာက Startup Key ကို သုံးထားလို့ Key ပြောင်းရင် App ကို Restart လုပ်ပါ။

### ၄၉.၁၂။ Configuration Lab နဲ့ Exercises

AuthCourse.Api Folder မှာ `dotnet run` နဲ့ စမ်းပါ။ တစ်ကြိမ်မှာ Setting တစ်ခုသာ ပြောင်းပြီး Restart လုပ်ပါ။

| စမ်းသပ်ချက် | မျှော်မှန်းချက် |
|---|---|
| AccessTokenMinutes = 30 | Startup အောင်မြင် |
| AccessTokenMinutes = 0 သို့မဟုတ် 120 | Lifetime Validation Error |
| Issuer အလွတ် | JWT Issuer is required. |
| Key Format မမှန် သို့မဟုတ် Decode ပြီး 16 bytes | Key Validation Error |
| Random Key 32 သို့မဟုတ် 64 bytes | Key Validation အောင်မြင် |

မူလ Issuer နဲ့ 15 မိနစ်ကို ပြန်ထားပါ။ Issuer နဲ့ Audience ကွာခြားပုံ၊ sub နဲ့ jti ဘာကြောင့် နှစ်ခုလုံးလိုသလဲ၊ TokenService ထဲမှာ User ID ကို Field အဖြစ် သိမ်းရင် ဘာဖြစ်နိုင်သလဲ ရှင်းပြပါ။

### ၄၉.၁၃။ အနှစ်ချုပ်

JWT ထုတ်ပေးဖို့ Configuration၊ Startup Validation နဲ့ Service ကို ပြင်ဆင်ခဲ့ပါတယ်။ Signed JWT ရဲ့ Payload ကို ဖတ်နိုင်လို့ Password၊ Hash၊ Refresh Token နဲ့ Secret မထည့်ပါနဲ့။ Access Token ကိုလည်း Log မရေးပါနဲ့။ နောက်အခန်းမှာ Login နဲ့ ချိတ်ပြီး Protected Endpoint မှာ စမ်းပါမယ်။

### ၄၉.၁၄။ References

- [Microsoft Learn — Options pattern](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0)
- [Microsoft Learn — User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0)
- [JwtSecurityTokenHandler](https://learn.microsoft.com/en-us/dotnet/api/system.identitymodel.tokens.jwt.jwtsecuritytokenhandler)
- [RFC 7518 section 3.2](https://www.rfc-editor.org/rfc/rfc7518.html#section-3.2) · [RFC 7519](https://www.rfc-editor.org/rfc/rfc7519.html)

**စမ်းသပ်မှုမှတ်ချက်** — နမူနာ Code ကို Build / Run မစမ်းသပ်ရသေးပါ။ ဇယားပါ ရလဒ်များသည် မျှော်မှန်းချက်များ ဖြစ်ပါတယ်။

---

[ယခင်အခန်း — Chapter 48](./48-Chapter%2048.md) | [Table of Contents](./00-Tableof_Contents.md) | [နောက်အခန်း — Chapter 50](./50-Chapter%2050.md)
