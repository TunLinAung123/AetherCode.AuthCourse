## Chapter 50 — Access Token ထုတ်ခြင်းနဲ့ Validate လုပ်ခြင်း

### ၅၀.၁။ Login နဲ့ Token Service ချိတ်ဆက်ခြင်း

Chapter 48 က LoginService နဲ့ Chapter 49 က TokenService ကို ချိတ်ကြပါမယ်။ ဒီအခန်းပြီးရင် Login အောင်မြင်တဲ့အခါ Token ထုတ်ပေးနိုင်မယ်၊ JWT Bearer Authentication ကို Configure လုပ်နိုင်မယ်၊ Token သက်တမ်းကုန်တဲ့အခါ Protected Endpoint က ဘယ်လိုတုံ့ပြန်သလဲ စမ်းနိုင်ပါမယ်။

```mermaid
flowchart TD
    A[Login] --> B[Verify password and status]
    B -->|Valid| C[Issue access token]
    B -->|Invalid| D[401]
    C --> E[Client calls protected API]
    E --> F[Authenticate bearer token]
    F --> G[Check authorization]
    G -->|Allowed| H[Controller]
    G -->|Denied| I[401 or 403]
```

Token ထုတ်ပေးတဲ့တာဝန်က TokenService မှာ ရှိပါတယ်။ ပြန်ဝင်လာတဲ့ Token ကိုတော့ ASP.NET Core ရဲ့ JWT Bearer Handler က စစ်ပေးပါမယ်။

### ၅၀.၂။ Service Result နဲ့ API Response

`Features/Auth/LoginResult.cs` ကို အစားထိုးပါ။

```csharp
namespace AuthCourse.Api.Features.Auth;

public sealed record LoginResult(
    long? UserId,
    AccessTokenResult? Token = null,
    bool InvalidInput = false);
```

| အခြေအနေ | UserId | Token | InvalidInput |
|---|---|---|---|
| Login အောင်မြင် | 1 | AccessTokenResult | false |
| Credentials မှား | null | null | false |
| Input ပုံစံမှား | null | null | true |

`Features/Auth/LoginResponse.cs` အသစ်ထည့်ပါ။

```csharp
namespace AuthCourse.Api.Features.Auth;

public sealed record LoginResponse(
    long UserId,
    string AccessToken,
    DateTime ExpiresAtUtc);
```

LoginResult က Service အတွင်း အောင်မြင်မှုနဲ့ အမှားတွေကို ဖော်ပြပါတယ်။ LoginResponse က အောင်မြင်တဲ့အခါ Client အတွက် လိုအပ်တဲ့ Data ကိုသာ ပြန်ပေးပါတယ်။ နောင်မှာ Lockout အကြောင်းရင်းကို Service ထဲ ထပ်ဖြည့်ရင် Public Response ထဲ အလိုအလျောက် မပါလာပါဘူး။

### ၅၀.၃။ AuthController

`Controllers/AuthController.cs` က Login Action ကို အောက်ပါအတိုင်း အစားထိုးပါ။ Register ကို ဆက်ထားပါ။

```csharp
[HttpPost("login")]
public async Task<IActionResult> Login(
    [FromBody] LoginRequest request,
    CancellationToken cancellationToken)
{
    var result = await loginService.LoginAsync(request, cancellationToken);

    if (result.InvalidInput)
    {
        return BadRequest(new
        {
            message = "A valid phone number and password are required."
        });
    }

    if (result.UserId is null || result.Token is null)
    {
        return Unauthorized(new
        {
            message = "Invalid phone number or password."
        });
    }

    var response = new LoginResponse(
        result.UserId.Value,
        result.Token.AccessToken,
        result.Token.ExpiresAtUtc);

    Response.Headers.CacheControl = "no-store";
    Response.Headers.Pragma = "no-cache";
    return Ok(response);
}
```

User ID နဲ့ Token နှစ်ခုလုံး ရှိမှ Login အောင်မြင်ပါတယ်။ Token ပါတဲ့ Response ကို HTTP Cache တွေ မသိမ်းဖို့ no-store သတ်မှတ်ပါတယ်။

### ၅၀.၄။ LoginService

`Features/Auth/LoginService.cs` ရဲ့ Primary Constructor မှာ ITokenService ထည့်ပါ။ မူလ User ID ပြန်တဲ့နေရာမှာ CreateAccessToken ကို ခေါ်ပါ။ ပြင်ပြီးတဲ့ Class အပြည့်အစုံကို ကြည့်ပါ။

```csharp
using System.Text;

namespace AuthCourse.Api.Features.Auth;

public sealed class LoginService(
    UserLoginRepository users,
    BcryptPasswordHasher passwordHasher,
    DummyPasswordHash dummyPasswordHash,
    ITokenService tokenService)
{
    public async Task<LoginResult> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var phoneNumber = PhoneNumbers.Normalize(request.PhoneNumber);

        if (!PhoneNumbers.HasSupportedFormat(phoneNumber) ||
            string.IsNullOrEmpty(request.Password) ||
            Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            return new LoginResult(UserId: null, InvalidInput: true);
        }

        var user = await users.FindByPhoneNumberAsync(
            phoneNumber, cancellationToken);

        var storedHash = user?.PasswordHash ?? dummyPasswordHash.Value;
        cancellationToken.ThrowIfCancellationRequested();

        var passwordValid = passwordHasher.Verify(request.Password, storedHash);

        if (user is null || !passwordValid || user.Status != "ACTIVE")
        {
            return new LoginResult(UserId: null);
        }

        cancellationToken.ThrowIfCancellationRequested();
        var token = tokenService.CreateAccessToken(user.Id);
        return new LoginResult(UserId: user.Id, Token: token);
    }
}
```

Chapter 48 က Dummy Hash Verification နဲ့ Generic Error ကို ဆက်ထားပါတယ်။ User ရှိပြီး Password မှန်တယ်၊ Account ACTIVE ဖြစ်တယ်ဆိုမှ Token ထုတ်ပါတယ်။ Wrong Password နဲ့ စမ်းတဲ့အခါ CreateAccessToken ပေါ်က Breakpoint ကို မရောက်သင့်ပါဘူး။

### ၅၀.၅။ Token Generation အရင်စမ်းခြင်း

Scalar မှာ Register လုပ်ထားတဲ့ Test Account နဲ့ ခေါ်ပါ။

```http
POST /api/auth/login
Content-Type: application/json

{
  "phoneNumber": "+959123456789",
  "password": "MySecurePassword@123"
}
```

မျှော်မှန်း Response — 200 OK

```json
{
  "userId": 1,
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "expiresAtUtc": "2026-12-21T10:15:00Z"
}
```

ဒီ Token က အတိုချုံးပြထားတာပါ။ စမ်းသပ်တဲ့အခါ ကိုယ့် Response ထဲက တန်ဖိုးအပြည့်အစုံ သုံးပါ။ Token ကို Log ထဲ မရေးပါနဲ့။

### ၅၀.၆။ JWT Bearer Authentication

```http
GET /api/auth/check
Authorization: Bearer {accessToken}
```

Authorization က Header Name၊ Bearer က Authentication Scheme ဖြစ်ပါတယ်။ Token ရရှိသူက သက်တမ်းအတွင်း အသုံးပြုနိုင်ခြေရှိလို့ HTTPS နဲ့ ပို့ပါ။ Payload ကို Decode လုပ်ပြီး ဖတ်နိုင်ရုံနဲ့ ယုံကြည်လို့ မရပါဘူး။

### ၅၀.၇။ JwtBearerOptionsSetup

`Infrastructure/Authentication/JwtBearerOptionsSetup.cs`

```csharp
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class JwtBearerOptionsSetup(
    IOptions<JwtOptions> jwtOptions)
    : IConfigureNamedOptions<JwtBearerOptions>
{
    public void Configure(string? name, JwtBearerOptions options)
    {
        if (name != JwtBearerDefaults.AuthenticationScheme)
            return;

        var jwt = jwtOptions.Value;
        var keyBytes = Convert.FromBase64String(jwt.SecretKey);
        var securityKey = new SymmetricSecurityKey(keyBytes);

        options.MapInboundClaims = false;
        options.SaveToken = false;
        options.IncludeErrorDetails = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = securityKey,
            ValidateLifetime = true,
            RequireExpirationTime = true,
            RequireSignedTokens = true,
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
            ClockSkew = TimeSpan.Zero
        };
    }

    public void Configure(JwtBearerOptions options)
    {
        Configure(JwtBearerDefaults.AuthenticationScheme, options);
    }
}
```

### ၅၀.၈။ Named Options နဲ့ Validation စည်းမျဉ်းများ

Application တစ်ခုမှာ Bearer၊ Cookies စတဲ့ Scheme အများကြီး ရှိနိုင်ပါတယ်။ `IConfigureNamedOptions` နဲ့ Scheme Name စစ်ထားလို့ ဒီ Settings တွေက Bearer အတွက်သာ သက်ရောက်ပါတယ်။

| Setting | ဘာစစ်သလဲ |
|---|---|
| ValidateIssuer / ValidIssuer | iss က သတ်မှတ်ထားတဲ့ Token ထုတ်ပေးသူနဲ့ တူသလား |
| ValidateAudience / ValidAudience | aud က လက်ရှိ API ကို ရည်ရွယ်ထားသလား |
| IssuerSigningKey | Signature စစ်ဖို့ ယုံကြည်ထားတဲ့ Key |
| ValidateIssuerSigningKey | Signing Key ကိုလည်း Validate လုပ်ရန် |
| ValidateLifetime | nbf နဲ့ exp အရ အသုံးပြုခွင့်ရှိသေးသလား |
| RequireExpirationTime | exp မပါရင် ငြင်းပယ်ရန် |
| RequireSignedTokens | Signature မပါရင် ငြင်းပယ်ရန် |
| ValidAlgorithms | HS256 ကိုသာ လက်ခံရန် |

ဥပမာ Payment.Api အတွက်သာ ထုတ်ပေးထားတဲ့ Token ဟာ Signature မှန်နေရင်တောင် AuthCourse.Api အတွက် Audience မကိုက်ပါဘူး။ Key ကိုလည်း Chapter 49 အတိုင်း Base64 Decode လုပ်ဖို့ လိုပါတယ်။

### ၅၀.၉။ ClockSkew

Token ထုတ်တဲ့ Server နဲ့ API Server ကြား နာရီ စက္ကန့် 20 ကွာနေရင် သက်တမ်းစစ်တဲ့အခါ ပြဿနာဖြစ်နိုင်ပါတယ်။ ClockSkew က ဒီလို အချိန်ကွာခြားမှုအတွက် ခွင့်ပြုမယ့် ပမာဏပါ။ ဒီ Lab မှာ Server တစ်ခုတည်းသုံးပြီး သက်တမ်းကုန်ချိန်ကို ရှင်းရှင်းလင်းလင်း စမ်းနိုင်ဖို့ Zero ရွေးထားပါတယ်။

| nbf 10:00၊ exp 10:15 UTC | ရလဒ် |
|---|---|
| 09:59 | စောနေသေး |
| 10:01 | အသုံးပြုနိုင် |
| 10:14 | အသုံးပြုနိုင် |
| 10:16 | သက်တမ်းကုန် |

Production မှာ Server နာရီတွေ ညှိထားပြီး ခွင့်ပြုနိုင်တဲ့ ကွာခြားချိန်ကို သတ်မှတ်ပါ။

### ၅၀.၁၀။ Claims နဲ့ Error Details

- `MapInboundClaims = false` ထားလို့ Chapter 51 မှာ `User.FindFirst("sub")` နဲ့ JWT ရဲ့ မူလ Claim Name ကို ဖတ်နိုင်ပါမယ်။
- `SaveToken = false` က Authentication Properties ထဲမှာ Raw Token ထပ်မသိမ်းဖို့ပါ။
- `IncludeErrorDetails = false` က Challenge Header မှာ အသေးစိတ် Validation Error ဖော်ပြမှုကို လျှော့ချပေးပါတယ်။

### ၅၀.၁၁။ Program.cs မှာ Register လုပ်ခြင်း

`using Microsoft.AspNetCore.Authentication.JwtBearer;` နဲ့ `using AuthCourse.Api.Infrastructure.Authentication;` ထည့်ပါ။ Chapter 49 က JwtOptions ကို ဆက်ထားပြီး Build မတိုင်မီ အောက်ပါ Registration တွေ ထည့်ပါ။

```csharp
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services.ConfigureOptions<JwtBearerOptionsSetup>();
builder.Services.AddAuthorization();
```

AddAuthentication က Default Scheme ကို ရွေးပါတယ်။ AddJwtBearer က Handler ထည့်ပြီး ConfigureOptions က ရေးထားတဲ့ Setup ကို ချိတ်ပေးပါတယ်။ AddAuthorization က Access Rules စစ်ဖို့ Services ထည့်ပါတယ်။

### ၅၀.၁၂။ Middleware အစီအစဉ်

ရှိပြီးသား Exception Handling၊ Scalar၊ OpenAPI နဲ့ DummyPasswordHash Initialization ကို ဆက်ထားပါ။ အောက်ပါအစီအစဉ်နဲ့ ကိုက်အောင် ညှိပါ။ ရှိပြီးသားလိုင်းတွေ ထပ်မထည့်ပါနဲ့။

```csharp
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

Authentication က Request ပို့သူ ဘယ်သူလဲ စစ်ပြီး HttpContext.User ဖြည့်ပါတယ်။ Authorization က အဲဒီ User အတွက် Endpoint အသုံးပြုခွင့် ရှိမရှိ ဆုံးဖြတ်ပါတယ်။ Protected Endpoint မှာ Authentication မအောင်မြင်ရင် ပုံမှန်အားဖြင့် 401၊ Authentication အောင်မြင်ပေမယ့် ခွင့်မရှိရင် 403 ရပါတယ်။

### ၅၀.၁၃။ စမ်းသပ်ရန် Protected Endpoint

AuthController.cs မှာ `using Microsoft.AspNetCore.Authorization;` ထည့်ပါ။ Register နဲ့ Login ကို Public အဖြစ် ဆက်ထားပြီး ဒီ Action တစ်ခုမှာသာ Authorize ထည့်ပါ။

```csharp
[Authorize]
[HttpGet("check")]
public IActionResult Check()
{
    return Ok(new { message = "Authentication successful." });
}
```

Authentication Service Register လုပ်ထားရုံနဲ့ လက်ရှိ Project ရဲ့ Endpoint အားလုံး Protected ဖြစ်မလာပါဘူး။ Controller တိုင်းမှာ Header ကို ကိုယ်တိုင်ခွဲဖတ်ပြီး Validate ထပ်လုပ်စရာလည်း မလိုပါဘူး။

### ၅၀.၁၄။ Postman Lab

၁။ `GET /api/auth/check` ကို Token မပါဘဲ ခေါ်ပါ။ 401 ရပြီး Action ထဲက Breakpoint ဆီ မရောက်သင့်ပါဘူး။

၂။ Login အသစ်ဝင်ပြီး Postman → Authorization → Bearer Token မှာ Token တန်ဖိုးကိုသာ Paste လုပ်ပါ။ Bearer စာသား ထပ်မထည့်ပါနဲ့။ ပြန်ခေါ်ရင် 200 နဲ့ `Authentication successful.` ရပါမယ်။

၃။ AccessTokenMinutes ကို 1 ပြောင်းပြီး Restart လုပ်ပါ။ Login အသစ်ဝင်ပြီး Token တစ်ခုတည်းနဲ့ ချက်ချင်းတစ်ကြိမ်၊ စက္ကန့် 70 အကြာ တစ်ကြိမ် စမ်းပါ။ 200 ကနေ 401 ပြောင်းသင့်ပါတယ်။ 15 မိနစ် ပြန်ထားပြီး Restart လုပ်ပါ။ ထုတ်ပြီးသား Token ရဲ့ exp က မပြောင်းပါဘူး။

| Test | HTTP Status |
|---|---|
| မှန်ကန်တဲ့ Login | 200 |
| Wrong Password / Unknown Account | 401 |
| Invalid Login Input | 400 |
| Protected API မှာ Token မပါ၊ Format မှား သို့မဟုတ် သက်တမ်းကုန် | 401 |
| Valid Token | 200 |

### ၅၀.၁၅။ Account ပိတ်လိုက်ရင် ဘာဖြစ်မလဲ

10:00 မှာ Login အောင်မြင်ပြီး 10:15 အထိ သက်တမ်းရှိတဲ့ Token ရထားပါတယ်။ Admin က 10:05 မှာ Account ပိတ်လိုက်ရင် 10:10 မှာ check Endpoint ကို ခေါ်လို့ရနေသေးနိုင်ပါတယ်။ JWT Handler က Database ထဲက Account Status ကို မဖတ်လို့ပါ။

သက်တမ်းတိုတဲ့ Token က ဒီကာလကို လျှော့ပေးပါတယ်။ ချက်ချင်းပိတ်ဖို့ Session သို့မဟုတ် Account ကို ထပ်စစ်ရနိုင်ပါတယ်။ Refresh Token ပိတ်ရုံနဲ့ ထုတ်ပြီးသား Access Token မပျက်ပါဘူး။ နောက်အခန်းမှာ Profile ဖတ်တဲ့အခါ လက်ရှိ Status ကို ထပ်စစ်ပါမယ်။

### ၅၀.၁၆။ Exercises နဲ့ အနှစ်ချုပ်

- ClockSkew ကို `TimeSpan.FromSeconds(30)` ပြောင်းပြီး Token သက်တမ်းကုန်ပြီးနောက် 10 စက္ကန့်နဲ့ 40 စက္ကန့်မှာ စမ်းပါ။ ပြီးရင် Zero ပြန်ထားပါ။
- Wrong Password နဲ့ Login စမ်းပြီး TokenService ကို မခေါ်ကြောင်း Debugger မှာ စစ်ပါ။
- JWT မှန်ပေမယ့် Admin လုပ်ဆောင်ခွင့် မရှိနိုင်တဲ့အကြောင်း ရှင်းပြပါ။

LoginService က Access Token ထုတ်ပေးပြီး JWT Bearer Handler က ပြန်ဝင်လာတဲ့ Token ကို စစ်ပေးပါတယ်။ Chapter 51 မှာ Validate ပြီးသား Principal ကနေ User ID ရယူပါမယ်။

### ၅၀.၁၇။ References

- [Microsoft Learn — JWT Bearer Authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)
- [Middleware](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0)
- [TokenValidationParameters](https://learn.microsoft.com/en-us/dotnet/api/microsoft.identitymodel.tokens.tokenvalidationparameters)
- [RFC 7519](https://www.rfc-editor.org/rfc/rfc7519.html)

**စမ်းသပ်မှုမှတ်ချက်** — နမူနာ Code ကို Build / Run မစမ်းသပ်ရသေးပါ။ ဇယားပါ ရလဒ်များသည် မျှော်မှန်းချက်များ ဖြစ်ပါတယ်။

---

[ယခင်အခန်း — Chapter 49](./49-Chapter%2049.md) | [Table of Contents](./00-Tableof_Contents.md) | [နောက်အခန်း — Chapter 51](./51-Chapter%2051.md)
