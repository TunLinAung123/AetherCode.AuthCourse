## Chapter 53 — Admin၊ Staff၊ User Roles

### ၅၃.၁။ CREDIT Account ဆိုရင် Staff လား

Chapter 44 မှာ Staff က Customer အတွက် ဖွင့်ပေးတဲ့ Account ဟာ USER / CREDIT ဖြစ်ပါတယ်။ Staff ရဲ့ ကိုယ်ပိုင် Account ကတော့ STAFF / CREDIT ပါ။ နှစ်ယောက်လုံး CREDIT ဖြစ်ပေမယ့် လုပ်ပိုင်ခွင့် ကွာပါတယ်။

ဒီအခန်းပြီးရင် Role နဲ့ Account Type ခွဲနိုင်မယ်၊ Login အောင်မြင်ချိန်မှာ Database ထဲက Role ကို JWT ထဲ ထည့်နိုင်မယ်၊ ASP.NET Core က Role ကို ဖတ်နိုင်ကြောင်း စမ်းနိုင်ပါမယ်။ Chapter 49–52 ကို လိုက်ရေးထားတဲ့ .NET 10 API နဲ့ Development PostgreSQL Database လိုပါတယ်။

### ၅၃.၂။ ဘယ်အချက်က ဘာကို ဆုံးဖြတ်သလဲ

| role | account_type | Chapter 44 အရ ဖန်တီးပုံ |
|---|---|---|
| USER | PREPAID | ကိုယ်တိုင် Register လုပ်သူ |
| USER | CREDIT | Staff သို့မဟုတ် Admin က ဖွင့်ပေးတဲ့ Customer |
| STAFF | CREDIT | Admin က ဖန်တီးပေးတဲ့ ဝန်ထမ်း |
| ADMIN | CREDIT | Admin က ဖန်တီးပေးတဲ့ စီမံခန့်ခွဲသူ |

- `sub` က ဘယ်သူလဲဆိုတာ ဖော်ပြပါတယ်။ `role` က ဘယ်တာဝန်အုပ်စုဝင်လဲဆိုတာ ဖော်ပြပါတယ်။
- `account_type` က ငွေပေးချေမှုပုံစံပါ။ `status` နဲ့ `locked_until` က Login ဝင်နိုင်သေးသလား ဆုံးဖြတ်ရာမှာ သုံးပါတယ်။
- ADMIN မှာ STAFF Role အလိုအလျောက် မပါပါဘူး။ နှစ်မျိုးလုံး အသုံးပြုနိုင်တဲ့ Endpoint သတ်မှတ်ပုံကို Chapter 54 မှာ သင်ပါမယ်။
- ကိုယ်တိုင် Register လုပ်တဲ့ Request ထဲ Role ရွေးခွင့် မထည့်ပါနဲ့။ Chapter 46 ရဲ့ Server ဘက်က USER / PREPAID သတ်မှတ်ချက်ကို ဆက်ထားပါ။

Development Database ထဲမှာ လက်ရှိရှိတဲ့ အတွဲတွေကို စစ်ကြည့်ပါ။

```sql
SELECT role, account_type, count(*) AS total
FROM public.users
GROUP BY role, account_type
ORDER BY role, account_type;
```

Self-register ပဲ လုပ်ထားရင် USER / PREPAID တစ်ကြောင်းပဲ ရနိုင်ပါတယ်။ ဒီအခန်းအတွက် Table ပြင်ဖို့၊ Admin Account ဖန်တီးဖို့ မလိုပါဘူး။

### ၅၃.၃။ Role တန်ဖိုးတွေကို တစ်နေရာမှာ သတ်မှတ်ခြင်း

`Common/Authentication/AppRoles.cs` အသစ်ထည့်ပါ။

```csharp
namespace AuthCourse.Api.Common.Authentication;

public static class AppRoles
{
    public const string Admin = "ADMIN";
    public const string Staff = "STAFF";
    public const string User = "USER";

    public static bool IsKnown(string? role) =>
        role is Admin or Staff or User;
}
```

Role အမည်တွေကို Database က စာလုံးအကြီးအသေးအတိုင်း သုံးပါ။ `Admin` ဆိုတာ C# Constant ရဲ့ နာမည်ဖြစ်ပြီး တန်ဖိုးက `"ADMIN"` ပါ။ စာလုံးပေါင်းမှားတာ၊ null နဲ့ မသိတဲ့ Role အတွက် Token မထုတ်ပါဘူး။

### ၅၃.၄။ Controller ကနေ LoginService ဆီ

`POST /api/auth/login` မှာ Phone Number နဲ့ Password ပဲ လက်ခံပါမယ်။ AuthController၊ LoginRequest၊ LoginResult နဲ့ LoginResponse ကို မပြောင်းပါဘူး။ Token ကို Server က Sign လုပ်ပေးတာကြောင့် Role ကို Client ပေးတဲ့တန်ဖိုးကနေ ယူမိရင် မမှန်တဲ့ လုပ်ပိုင်ခွင့်ကို Server ကိုယ်တိုင် အတည်ပြုပေးလိုက်သလို ဖြစ်နိုင်ပါတယ်။

`Features/Auth/LoginService.cs` ကို အောက်ပါအတိုင်း အစားထိုးပါ။ Repository နဲ့ Token Contract ပါ ပြင်ပြီးမှ Build လုပ်ပါ။

```csharp
using System.Text;
using AuthCourse.Api.Common.Authentication;
using AuthCourse.Api.Infrastructure.Authentication;
using Microsoft.Extensions.Options;

namespace AuthCourse.Api.Features.Auth;

public sealed class LoginService(
    UserLoginRepository users,
    BcryptPasswordHasher passwordHasher,
    DummyPasswordHash dummyPasswordHash,
    ITokenService tokenService,
    IOptions<AuthOptions> authOptions)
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

        if (user is null || user.Status != "ACTIVE" || user.IsLocked)
        {
            return new LoginResult(UserId: null);
        }

        cancellationToken.ThrowIfCancellationRequested();
        if (!passwordValid)
        {
            await users.RecordFailedLoginAsync(
                user.Id, user.PasswordHash,
                authOptions.Value.MaxFailedLoginAttempts,
                authOptions.Value.LockoutMinutes, cancellationToken);
            return new LoginResult(UserId: null);
        }

        var role = await users.TryCompleteLoginAsync(
            user.Id, user.PasswordHash, cancellationToken);

        if (role is null || !AppRoles.IsKnown(role))
        {
            return new LoginResult(UserId: null);
        }

        cancellationToken.ThrowIfCancellationRequested();
        var token = tokenService.CreateAccessToken(user.Id, role);
        return new LoginResult(UserId: user.Id, Token: token);
    }
}
```

၁။ Chapter 52 က Input Validation၊ Dummy Verify၊ Account Status နဲ့ Lockout ကို ဆက်စစ်ပါတယ်။

၂။ Password မှားရင် အမှားမှတ်ပြီး ပြန်ထွက်ပါတယ်။ မှန်ရင် TryCompleteLoginAsync က အရင်လို bool အစား `string?` ပြန်ပေးပါမယ်။ Row မရရင် null ဖြစ်ပါတယ်။

၃။ သိထားတဲ့ Role ဖြစ်မှ Token ထုတ်ပါတယ်။ မအောင်မြင်ရင် Controller က မူလ Generic 401 ပြန်ပေးပါတယ်။

### ၅၃.၅။ PostgreSQL ကနေ Role ပြန်ယူခြင်း

`Features/Auth/UserLoginRepository.cs` အပြည့်အစုံပါ။ အဓိကပြောင်းတာ နောက်ဆုံး Method ဖြစ်ပါတယ်။

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Auth;

public sealed class UserLoginRepository(DbSession dbSession)
{
    public async Task<LoginUser?> FindByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id, password_hash AS "PasswordHash", status,
                COALESCE(locked_until > statement_timestamp(), FALSE) AS "IsLocked"
            FROM public.users
            WHERE phone_number = @PhoneNumber;
            """;

        var connection = await dbSession.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(
            commandText: sql,
            parameters: new { PhoneNumber = phoneNumber },
            transaction: dbSession.Transaction,
            cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<LoginUser>(command);
    }

    public async Task RecordFailedLoginAsync(
        long userId, string expectedPasswordHash,
        int maxFailedAttempts, int lockoutMinutes,
        CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE public.users
            SET failed_login_attempts =
                    CASE WHEN locked_until IS NOT NULL THEN 1
                         ELSE failed_login_attempts + 1 END,
                locked_until =
                    CASE WHEN
                        (CASE WHEN locked_until IS NOT NULL THEN 1
                              ELSE failed_login_attempts + 1 END)
                        >= @MaxFailedAttempts
                    THEN statement_timestamp()
                         + make_interval(mins => @LockoutMinutes)
                    ELSE NULL END
            WHERE id = @UserId
              AND status = 'ACTIVE'
              AND password_hash = @ExpectedPasswordHash
              AND (locked_until IS NULL OR locked_until <= statement_timestamp());
            """;

        var connection = await dbSession.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new
        {
            UserId = userId,
            ExpectedPasswordHash = expectedPasswordHash,
            MaxFailedAttempts = maxFailedAttempts,
            LockoutMinutes = lockoutMinutes
        }, transaction: dbSession.Transaction,
           cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }

    public async Task<string?> TryCompleteLoginAsync(
        long userId, string expectedPasswordHash,
        CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE public.users
            SET failed_login_attempts = 0, locked_until = NULL
            WHERE id = @UserId
              AND status = 'ACTIVE'
              AND password_hash = @ExpectedPasswordHash
              AND (locked_until IS NULL OR locked_until <= statement_timestamp())
            RETURNING role;
            """;

        var connection = await dbSession.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new
        {
            UserId = userId,
            ExpectedPasswordHash = expectedPasswordHash
        }, transaction: dbSession.Transaction,
           cancellationToken: cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<string?>(command);
    }
}
```

Password စစ်နေတုန်း Admin က User ရဲ့ Role ပြောင်းလိုက်တယ်ဆိုပါစို့။ ပထမ SELECT တုန်းက Role ကို မှတ်ထားရင် အဟောင်းနဲ့ Token ထုတ်မိနိုင်ပါတယ်။ PostgreSQL ရဲ့ `UPDATE ... RETURNING role` က Counter Reset လုပ်တဲ့ Row ရဲ့ Role ကို တစ်ခါတည်း ပြန်ပေးလို့ နောက်ထပ် SELECT မလိုပါဘူး။

| UPDATE လုပ်ချိန် | ပြန်ရမယ့်တန်ဖိုး |
|---|---|
| ACTIVE၊ မပိတ်ထား၊ Hash တူ | လက်ရှိ Role |
| Password Hash ပြောင်းပြီး၊ Account ပိတ်ပြီး သို့မဟုတ် Row မရှိ | null |
| တခြား Request ကြောင့် Lockout ဝင်သွား | null |

ဒီနည်းက UPDATE လုပ်ချိန်အထိ Role ကို သိနိုင်ပါတယ်။ နောက်ပိုင်း Database မှာ Role ပြောင်းရင် ထုတ်ပြီးသား Token ထဲက တန်ဖိုးကတော့ မပြောင်းပါဘူး။

### ၅၃.၆။ Token Service Contract နဲ့ Implementation

`Features/Auth/ITokenService.cs`

```csharp
namespace AuthCourse.Api.Features.Auth;

public interface ITokenService
{
    AccessTokenResult CreateAccessToken(long userId, string role);
}
```

`Infrastructure/Authentication/TokenService.cs`

```csharp
using System.Globalization;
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

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,
                userId.ToString(CultureInfo.InvariantCulture)),
            new Claim("role", role),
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

Service ကို တခြားနေရာက ခေါ်လာရင်လည်း Role အမှား မဝင်စေဖို့ ထပ်စစ်ပါတယ်။ `sub` နဲ့ `jti` ကို ဆက်ထားပြီး `new Claim("role", role)` ထည့်လိုက်ပါတယ်။ Solution တစ်ခုလုံးမှာ `CreateAccessToken(` ရှာပြီး Call Site အားလုံး Argument နှစ်ခု ပေးထားကြောင်း စစ်ပါ။

### ၅၃.၇။ ASP.NET Core က Role ကို ဘယ်လိုသိမလဲ

`Infrastructure/Authentication/JwtBearerOptionsSetup.cs` မှာ Chapter 50 က `options.MapInboundClaims = false;` ကို ဆက်ထားပါ။ ရှိပြီးသား `TokenValidationParameters` Object ထဲမှာ `ValidateIssuer = true,` မတိုင်မီ အောက်ပါ Property တစ်ကြောင်း ထည့်ပါ။

```csharp
RoleClaimType = "role",
```

ဒီလိုင်းက Identity ကို Role စစ်တဲ့အခါ ဘယ် Claim Type သုံးရမလဲ ပြောတာပါ။ Claim ကို အသစ်ဖန်တီးပေးတာ၊ Role တစ်ခုခု မဖြစ်မနေ ပါစေတာမျိုး မလုပ်ပေးပါဘူး။ Chapter 51 ရဲ့ OnTokenValidated နဲ့ Chapter 50 ရဲ့ Signature၊ Issuer၊ Audience၊ Lifetime စစ်ဆေးမှုတွေ မဖယ်ပါနဲ့။ Program.cs မှာ DI Registration အသစ် မလိုပါဘူး။

### ၅၃.၈။ ကိုယ်ပိုင် Role စစ်ဖို့ ယာယီ Endpoint

`Controllers/UsersController.cs` အပေါ်မှာ `using AuthCourse.Api.Common.Authentication;` ထည့်ပါ။ Chapter 51 က Controller Level `[Authorize]` ကို ဆက်ထားပြီး Class ထဲမှာ ဒီ Action ထည့်ပါ။

```csharp
[HttpGet("me/role")]
public IActionResult GetMyRole()
{
    Response.Headers.CacheControl = "no-store";

    return Ok(new
    {
        role = User.FindFirst("role")?.Value,
        isAdmin = User.IsInRole(AppRoles.Admin),
        isStaff = User.IsInRole(AppRoles.Staff),
        isUser = User.IsInRole(AppRoles.User)
    });
}
```

FindFirst က Claim တန်ဖိုးကို ဖတ်ပါတယ်။ IsInRole က Identity ရဲ့ RoleClaimType နဲ့ ကိုက်တဲ့ Claim ထဲမှာ သတ်မှတ်ထားတဲ့ Role ရှိသလား စစ်ပါတယ်။ ဒီ Action က စစ်ဆေးရလဒ်ကို ပြပေးတာပါ။ Admin သီးသန့် Endpoint ကန့်သတ်ချက်ကို နောက်အခန်းမှာ ထည့်ပါမယ်။

### ၅၃.၉။ Postman Lab

AuthCourse.Api Project Folder မှာ Build ပြီး Development Environment နဲ့ Run ပါ။

```powershell
dotnet build
dotnet run
```

၁။ `GET /api/users/me/role` ကို Authorization မပါဘဲ ခေါ်ပါ။ 401 ရသင့်ပါတယ်။

၂။ Chapter 46 မှာ ကိုယ်တိုင် Register လုပ်ထားတဲ့ Test Account နဲ့ Login အသစ်ဝင်ပါ။ အောက်က Placeholder နှစ်ခုကို ကိုယ့် Test Data နဲ့ အစားထိုးပါ။

```http
POST /api/auth/login
Content-Type: application/json

{
  "phoneNumber": "<test-phone>",
  "password": "<test-password>"
}
```

၃။ 200 ရရင် Response ထဲက accessToken ကို Postman → Authorization → Bearer Token မှာ ထည့်ပြီး `GET /api/users/me/role` ပြန်ခေါ်ပါ။ Token ကို ပြင်ပ Decoder သို့မဟုတ် Log ထဲ မပို့ပါနဲ့။

```json
{
  "role": "USER",
  "isAdmin": false,
  "isStaff": false,
  "isUser": true
}
```

၄။ `GET /api/users/me` က Database Role နဲ့ ယှဉ်ပါ။ အခြား Test Accounts ရှိပြီးသားဆိုရင် အသစ် Login ဝင်ပြီး အောက်ပါဇယားနဲ့ စစ်ပါ။

| Token Role | isAdmin | isStaff | isUser |
|---|---|---|---|
| USER | false | false | true |
| STAFF | false | true | false |
| ADMIN | true | false | false |

၅။ Wrong Password တစ်ကြိမ်နဲ့ စမ်းပါ။ 401 ရပြီး Token မပါရပါဘူး။ Chapter 52 အတိုင်း အမှားရေတိုးပြီး နောက်တစ်ခါ မှန်ကန်စွာ Login ဝင်ရင် Counter Reset ဖြစ်ကြောင်း စစ်ပါ။ Lab ပြီးရင် ယာယီ GetMyRole Action ကို ဖယ်ရှားနိုင်ပါတယ်။

### ၅၃.၁၀။ အမှားရှာခြင်းနဲ့ Security

| တွေ့ရတဲ့အခြေအနေ | ပြန်စစ်ရန် |
|---|---|
| role က null၊ Boolean သုံးခုလုံး false | Chapter 53 မတိုင်မီ ထုတ်ထားတဲ့ Token ဖြစ်နိုင်လို့ Login အသစ်ဝင်ပါ။ |
| role က USER၊ isUser က false | RoleClaimType၊ MapInboundClaims နဲ့ စာလုံးအကြီးအသေး စစ်ပါ။ |
| 401 | Token သက်တမ်း၊ Bearer Header နဲ့ Chapter 51 ရဲ့ sub Validation ကို စစ်ပါ။ |
| Profile နဲ့ Token Role မတူ | Token ထုတ်ပြီးနောက် Database Role ပြောင်းထားသလား စစ်ပါ။ |
| Build မှာ bool နဲ့ string မကိုက် | TryCompleteLoginAsync ရဲ့ Return Type နဲ့ LoginService ကို အတူပြောင်းထားသလား စစ်ပါ။ |

အဟောင်း Token မှာ role မပါလည်း သက်တမ်းနဲ့ တခြားစစ်ဆေးချက်တွေ မှန်ရင် သာမန် Authorize က လက်ခံနိုင်ပါတယ်။ Admin ကို Staff အဖြစ် ပြောင်းလိုက်ရင်လည်း မူလ Token မှာ ADMIN ကျန်နိုင်ပါတယ်။ ချက်ချင်းအခွင့်အရေးရုပ်သိမ်းရမယ့် လုပ်ဆောင်ချက်တွေအတွက် လက်ရှိ Account သို့မဟုတ် Session ကို Server ဘက်က ထပ်စစ်ဖို့ လိုပါတယ်။ Client ဘက် Button ဖျောက်ရုံနဲ့ API ကို မကာကွယ်နိုင်ပါဘူး။

### ၅၃.၁၁။ Exercises နဲ့ အနှစ်ချုပ်

၁။ USER / CREDIT နဲ့ STAFF / CREDIT ကို ခွဲဖို့ ဘယ် Column ကို စစ်ရမလဲ။ ဘာကြောင့်လဲ။

၂။ Debugger မှာ TryCompleteLoginAsync ပြန်လာတဲ့ Role၊ TokenService ထဲက Claim နဲ့ GetMyRole ထဲက Principal ကို အဆင့်လိုက် ယှဉ်ပါ။ Raw Token နဲ့ Password ကို မမှတ်တမ်းတင်ပါနဲ့။

၃။ AppRoles.IsKnown ကို `"USER"`၊ `"Admin"`၊ `"OWNER"` နဲ့ null ပေးစမ်းပါ။ ပထမတစ်ခုသာ true ဖြစ်ရပါမယ်။

ဒီအခန်းမှာ Database ထဲက Role ကို Login အောင်မြင်တဲ့အချိန်မှာ ယူပြီး Signed JWT ထဲ ထည့်ခဲ့ပါတယ်။ ASP.NET Core က Role ကို မှန်ကန်စွာ ဖတ်နိုင်ရင် **Chapter 54 — Role-based Authorization** မှာ Endpoint တစ်ခုချင်းစီကို ဘယ်သူတွေ ဝင်ခွင့်ရှိမလဲ သတ်မှတ်ပါမယ်။

**စမ်းသပ်မှုမှတ်ချက်** — Code နဲ့ SQL ကို Build / Run မစမ်းရသေးပါ။ Lab ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

### References

- [Microsoft Learn — Claims mapping and RoleClaimType](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/claims?view=aspnetcore-10.0)
- [Microsoft Learn — ClaimsPrincipal.IsInRole](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsprincipal.isinrole)
- [PostgreSQL 17 — Returning data from modified rows](https://www.postgresql.org/docs/17/dml-returning.html)

---

[Git Lab 04](./53-01-GitLab%2004.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 54](./54-Chapter%2054.md)
