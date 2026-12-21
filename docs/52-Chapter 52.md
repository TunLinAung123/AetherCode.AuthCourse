## Chapter 52 — Failed Login Attempts နဲ့ Temporary Lockout

### ၅၂.၁။ ရည်ရွယ်ချက်

Chapter 44 ရဲ့ users Table၊ Chapter 48 ရဲ့ Password Verification နဲ့ Chapter 50 ရဲ့ LoginService ကို သုံးပါမယ်။ Password ငါးကြိမ်ဆက်တိုက်မှားရင် Login အသစ်ကို ၁၅ မိနစ်ပိတ်ပြီး အောင်မြင်တဲ့အခါ Counter ရှင်းပါမယ်။ Request နှစ်ခု တစ်ပြိုင်တည်း ရောက်လာရင်လည်း အမှားအရေအတွက် မလျော့အောင် PostgreSQL မှာ တွက်ပါမယ်။

| အချိန် | Password | Counter | locked_until |
|---|---|---:|---|
| 10:00 မှ 10:03 | လေးကြိမ်မှား | 4 | NULL |
| 10:04 | ငါးကြိမ်မြောက်မှား | 5 | 10:19 |
| 10:06 | မှန်လည်း ငြင်း | 5 | 10:19 |
| 10:19 | ထပ်မှား | 1 | NULL |
| 10:20 | မှန် | 0 | NULL |

ပိတ်နေစဉ် ထပ်ကြိုးစားလည်း သက်တမ်းမတိုးပါဘူး။ ပထမလေးကြိမ်အတွင်း Login အောင်မြင်ရင်လည်း Counter သုညပြန်ဖြစ်ပါတယ်။ ဒီ Policy မှာ အမှားတွေကြား အချိန်ကြာရုံနဲ့ Counter မရှင်းပါဘူး။

### ၅၂.၂။ Database စစ်ခြင်း

```sql
SELECT column_name, data_type, is_nullable, column_default
FROM information_schema.columns
WHERE table_schema = 'public' AND table_name = 'users'
  AND column_name IN ('failed_login_attempts', 'locked_until');
```

Counter က NULL လက်မခံဘဲ Default 0 ဖြစ်ရပါမယ်။ locked_until က NULL လက်ခံတဲ့ timestamptz ဖြစ်ရပါမယ်။ မကိုက်ရင် Chapter 44 ရဲ့ Schema ကို ပြန်စစ်ပါ။ ACTIVE Account တစ်ခုလည်း ယာယီပိတ်ထားနိုင်ပါတယ်။ သက်တမ်းကုန်ရင် အလိုအလျောက် ပြန်ဝင်နိုင်ဖို့ Database မှာ is_locked ထပ်မသိမ်းဘဲ Query မှာ အချိန်နဲ့ နှိုင်းပါမယ်။

### ၅၂.၃။ Configuration

appsettings.json ရဲ့ Root မှာ Jwt နဲ့ အတူ Auth ကို ပေါင်းထည့်ပါ။

```json
{
  "Auth": {
    "MaxFailedLoginAttempts": 5,
    "LockoutMinutes": 15
  }
}
```

Infrastructure/Authentication/AuthOptions.cs

```csharp
namespace AuthCourse.Api.Infrastructure.Authentication;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";
    public int MaxFailedLoginAttempts { get; set; }
    public int LockoutMinutes { get; set; }
}
```

Program.cs မှာ AuthCourse.Api.Infrastructure.Authentication ကို import လုပ်ထားပြီး Build မတိုင်မီ ထည့်ပါ။ အောက်ပါ ကန့်သတ်ချက်တွေက Project အတွက် ရွေးထားတာပါ။

```csharp
builder.Services.AddOptions<AuthOptions>()
    .BindConfiguration(AuthOptions.SectionName)
    .Validate(o => o.MaxFailedLoginAttempts is >= 1 and <= 20,
        "Maximum failed login attempts must be between 1 and 20.")
    .Validate(o => o.LockoutMinutes is >= 1 and <= 1440,
        "Lockout duration must be between 1 and 1440 minutes.")
    .ValidateOnStart();
```

### ၅၂.၄။ Controller နဲ့ LoginService

AuthController က မူလ Generic 401 ကို ဆက်ပြန်ပါမယ်။ Account ရှိမရှိ၊ ပိတ်ထားသလားဆိုတာ Response မှာ မခွဲပါဘူး။ Features/Auth/LoginUser.cs ရဲ့ Class အတွင်း Property တစ်ခု ထည့်ပါ။

```csharp
public bool IsLocked { get; init; }
```

Features/Auth/LoginService.cs ကို အစားထိုးပါ။

```csharp
using System.Text;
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

        if (!await users.TryCompleteLoginAsync(
                user.Id, user.PasswordHash, cancellationToken))
        {
            return new LoginResult(UserId: null);
        }

        cancellationToken.ThrowIfCancellationRequested();
        var token = tokenService.CreateAccessToken(user.Id);
        return new LoginResult(UserId: user.Id, Token: token);
    }
}
```

၁။ User မရှိရင်လည်း Dummy Hash နဲ့ Verify လုပ်ပါတယ်။ BCrypt ပြီးမှ Status နဲ့ Lockout စစ်ပါတယ်။

၂။ Password မှားရင် Counter တိုးပြီး 401 ပြန်ပါတယ်။ Authentication ကျရှုံးပေမယ့် အမှားမှတ်တမ်းကို သိမ်းရပါမယ်။

၃။ Password မှန်ရင် Database မှာ Login ခွင့်ရှိသေးသလား ထပ်စစ်ပြီး Reset အောင်မြင်မှ Token ထုတ်ပါတယ်။ Verify လုပ်နေစဉ် Password ပြောင်းသွားရင် Hash အဟောင်းနဲ့ Login မဝင်နိုင်အောင် စစ်ထားပါတယ်။

### ၅၂.၅။ Repository အပြည့်အစုံ

Features/Auth/UserLoginRepository.cs ကို အစားထိုးပါ။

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

    public async Task<bool> TryCompleteLoginAsync(
        long userId, string expectedPasswordHash,
        CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE public.users
            SET failed_login_attempts = 0, locked_until = NULL
            WHERE id = @UserId
              AND status = 'ACTIVE'
              AND password_hash = @ExpectedPasswordHash
              AND (locked_until IS NULL OR locked_until <= statement_timestamp());
            """;

        var connection = await dbSession.GetConnectionAsync(cancellationToken);
        var command = new CommandDefinition(sql, new
        {
            UserId = userId,
            ExpectedPasswordHash = expectedPasswordHash
        }, transaction: dbSession.Transaction,
           cancellationToken: cancellationToken);

        return await connection.ExecuteAsync(command) == 1;
    }
}
```

### ၅၂.၆။ SQL ကို လိုက်ဖတ်ခြင်း

- COALESCE က locked_until မရှိချိန်မှာ IsLocked ကို false ပြန်ပေးပါတယ်။ statement_timestamp() က လက်ရှိ SQL Statement စတင်ချိန်ပါ။
- WHERE က ပိတ်နေဆဲ Row ကို ဖယ်ထားပါတယ်။ ဒါကြောင့် UPDATE လုပ်ခွင့်ရတဲ့ Row မှာ locked_until ရှိနေသေးရင် ယခင် Lockout ကုန်သွားပြီလို့ သိနိုင်ပြီး Counter ကို 1 ပြန်ထားပါတယ်။ Timer မလိုပါဘူး။
- SET မှာ မူလ Row တန်ဖိုးတွေကို ဖတ်တဲ့အတွက် ပဉ္စမအကြိမ်ကို မှန်အောင် Next Counter ကို CASE နှစ်နေရာလုံးမှာ တွက်ပါတယ်။ make_interval က မိနစ်ကို အချိန်ကာလ ပြောင်းပေးပါတယ်။
- Login အောင်မြင်ဖို့ UPDATE တစ်ကြောင်း ထိရပါမယ်။ Account ပိတ်တာ၊ Password ပြောင်းတာ၊ User မရှိတော့တာတွေကြောင့် သုညဖြစ်ရင် Token မထုတ်ပါဘူး။ Database Exception ကို 401 အဖြစ် မဖုံးပါနဲ့။

### ၅၂.၇။ Concurrent Requests နဲ့ Transaction

Counter 3 ကို Request နှစ်ခုလုံး ဖတ်ပြီး C# မှာ 4 တွက်ကာ အသီးသီးပြန်ရေးရင် နောက်ဆုံး 4 ပဲကျန်ပါတယ်။ ဒါကို Lost Update လို့ ခေါ်ပါတယ်။ PostgreSQL ရဲ့ Default Read Committed မှာ တူညီတဲ့ Row ကို UPDATE လုပ်တဲ့ ဒုတိယ Request က စောင့်ပြီး ပြောင်းပြီးသား Row ပေါ်မှာ WHERE ပြန်စစ်ပါတယ်။ ဒီ SQL မှာ 3 → 4 → 5 ဖြစ်ပြီး နောက်ထပ် အမှားတွေက Lockout သက်တမ်း မတိုးစေပါဘူး။

တစ်ကြိမ်ချင်း State ပြောင်းတာကို UPDATE တစ်ခုတည်းနဲ့ ပြီးစေပါတယ်။ Login Flow တစ်ခုလုံးကို Transaction တစ်ခုတည်းထဲ မထည့်ထားပါဘူး။ နောင် Session နဲ့ Refresh Token အတူသိမ်းတဲ့အခါ Service က Unit of Work ကို စီမံပါ။ Wrong Password ဖြစ်တိုင်း Rollback လုပ်မိရင် Counter ပါ ပျောက်သွားပါမယ်။ BCrypt တွက်နေစဉ် Row Lock ကိုင်ထားတာလည်း ရှောင်ပါ။

### ၅၂.၈။ Scalar Lab

Development Test Account နဲ့သာ စမ်းပါ။ တစ်မိနစ်နဲ့ စမ်းချင်ရင် LockoutMinutes ကို 1 ပြောင်းပြီး Restart လုပ်ပါ။ ရှိပြီးသား locked_until မပြောင်းလို့ Cycle အသစ်နဲ့ စမ်းပါ။

```http
POST /api/auth/login
Content-Type: application/json

{"phoneNumber":"+959123456789","password":"WrongPassword@123"}
```

Request တစ်ကြိမ်စီအပြီး အောက်ပါ Query နဲ့ စစ်ပါ။ ကိုယ့် Test Account နံပါတ်ကို သုံးပါ။

```sql
SELECT failed_login_attempts, locked_until, statement_timestamp() AS db_time,
       COALESCE(locked_until > statement_timestamp(), FALSE) AS is_locked
FROM public.users WHERE phone_number = '+959123456789';
```

| စမ်းသပ်ချက် | မျှော်မှန်းရလဒ် |
|---|---|
| မှန်တဲ့ Password နဲ့ အရင် Login ဝင် | 200၊ Counter 0 |
| လေးကြိမ်မှားပြီး မှန် | 401 လေးကြိမ်၊ ပြီးရင် 200 နဲ့ Counter 0 |
| ငါးကြိမ်ဆက်မှား | 401၊ Counter 5၊ is_locked true |
| ပိတ်နေစဉ် မှန်တာနဲ့ မှားတာ နှစ်မျိုးစမ်း | 401၊ Counter နဲ့ သက်တမ်းမပြောင်း |
| Restart ပြီး သက်တမ်းမကုန်မီ စမ်း | 401 |
| သက်တမ်းကုန်ပြီး ပထမအကြိမ်မှား | 401၊ Counter 1၊ locked_until NULL |
| Password မှန် | 200၊ Counter 0၊ Token ရ |
| Unknown Account သို့မဟုတ် Disabled | 401၊ Token မရ |
| Input အလွတ် | 400 |

စမ်းပြီးရင် 5 ကြိမ်၊ 15 မိနစ် ပြန်ထားပြီး Restart လုပ်ပါ။

### ၅၂.၉။ Security နဲ့ Exercises

ဒီ Policy က Login အသစ်ကိုပဲ ပိတ်ပါတယ်။ Chapter 51 က Profile Endpoint ဟာ ACTIVE Status ကို စစ်တာကြောင့် မူလ Token သက်တမ်းရှိသေးရင် ဆက်သုံးနိုင်ပါတယ်။ Account Lockout က တစ်ဦးတစ်ယောက်ရဲ့ Account ကို တမင်ပိတ်ခံရစေနိုင်သလို BCrypt CPU သုံးစွဲမှုကိုလည်း မတားနိုင်ပါဘူး။ Production မှာ Rate Limiting၊ Monitoring နဲ့ Account Recovery ကိုပါ စီစဉ်ပါ။

၁။ Threshold 3 နဲ့ စမ်းပြီး Lockout ကုန်ချိန်မှာ Password မှန်ရင် 0၊ မှားရင် 1 ဖြစ်ပုံ နှိုင်းပါ။
၂။ Threshold 5 မှာ Test Account ရဲ့ Counter 3 ကနေ မှားတဲ့ Request နှစ်ခု တစ်ပြိုင်တည်း စမ်းပြီး 5 ရောက်သလား စစ်ပါ။
၃။ Rate Limiting နဲ့ Account Lockout ဘယ်လိုကွာသလဲ၊ Failed Login မှာ Rollback လုပ်မိရင် ဘာဖြစ်မလဲ ရှင်းပြပါ။

### ၅၂.၁၀။ အနှစ်ချုပ်

Account အလိုက် အမှားတွေကို မှတ်ပြီး Login အောင်မြင်ချိန်နဲ့ Lockout ကုန်ချိန်မှာ Cycle ပြန်စနိုင်ပါပြီ။ နောက် Lab မှာ ဒီ Policy အပေါ် Branch နှစ်ခုရဲ့ ပြင်ဆင်ချက်တွေ တိုက်ဆိုင်တဲ့အခါ ဖြေရှင်းပါမယ်။

**စမ်းသပ်မှုမှတ်ချက်** — C# နဲ့ SQL ကို Build / Run မစမ်းသပ်ရသေးပါ။

### References

- [OWASP — Account Lockout](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html#account-lockout)
- [PostgreSQL — Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [UPDATE](https://www.postgresql.org/docs/17/sql-update.html) · [Date and Time Functions](https://www.postgresql.org/docs/17/functions-datetime.html)

---

[Chapter 51](./51-Chapter%2051.md) | [Table of Contents](./00-Tableof_Contents.md) | [Git Lab 04](./53-01-GitLab%2004.md)
