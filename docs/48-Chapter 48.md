## Chapter 48 — Login Flow နဲ့ Generic Error Responses

### ၄၈.၁။ Login Request တစ်ခုရဲ့ ခရီးစဉ်

Chapter 47 မှာ သိမ်းခဲ့တဲ့ Password Hash ကို အခု Login ဝင်တဲ့အခါ အသုံးပြုပါမယ်။ ဒီအခန်းပြီးရင် Phone Number နဲ့ User ရှာနိုင်မယ်၊ Password နဲ့ Account Status စစ်နိုင်မယ်၊ Login ကျရှုံးတဲ့အခါ Account ရှိမရှိ မဖော်ပြဘဲ Response ပြန်နိုင်ပါမယ်။

```http
POST /api/auth/login
Content-Type: application/json

{
  "phoneNumber": "+959123456789",
  "password": "MySecurePassword@123"
}
```

Input ပုံစံမှားရင် 400 ပြန်ပါမယ်။ ပုံစံမှန်ရင် User ရှာပြီး BCrypt နဲ့ Verify လုပ်ပါမယ်။ User ရှိတယ်၊ Password မှန်တယ်၊ Account က ACTIVE ဖြစ်တယ်ဆိုမှ 200 နဲ့ User ID ပြန်ပါမယ်။ ဒီ ID ကို နောက် Request မှာ Authentication အထောက်အထားအဖြစ် လက်မခံရပါဘူး။ Token ထုတ်ခြင်းကို Chapter 50 မှာ ဆက်လုပ်ပါမယ်။

### ၄၈.၂။ Generic Error Response

ဖုန်းနံပါတ်တစ်ခုအတွက် “Incorrect password” လို့ ပြန်ပြီး နောက်တစ်ခုအတွက် “Phone number does not exist” လို့ ပြန်ရင် ဘယ်နံပါတ်က Register လုပ်ထားတယ်ဆိုတာ သိနိုင်ပါတယ်။ ဒါကို User Enumeration လို့ ခေါ်ပါတယ်။

Account မရှိတာ၊ Password မှားတာ၊ Account ပိတ်ထားတာတွေကို တူညီတဲ့ 401 နဲ့ အောက်ပါ JSON ပြန်ပါမယ်။

```json
{ "message": "Invalid phone number or password." }
```

### ၄၈.၃။ Request နဲ့ Controller

Features/Auth/LoginRequest.cs

```csharp
namespace AuthCourse.Api.Features.Auth;

public sealed record LoginRequest(string? PhoneNumber, string? Password);
```

Controllers/AuthController.cs မှာ ရှိပြီးသား Attributes နဲ့ Register Action ကို ဆက်ထားပါ။ Primary Constructor ကို အောက်ပါအတိုင်း ပြောင်းပါ။

```csharp
public sealed class AuthController(
    RegisterService registerService,
    LoginService loginService) : ControllerBase
```

Class အတွင်း Login Action ထည့်ပါ။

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

    if (result.UserId is null)
    {
        return Unauthorized(new
        {
            message = "Invalid phone number or password."
        });
    }

    return Ok(new { userId = result.UserId });
}
```

### ၄၈.၄။ Service Result နဲ့ Database Result

Features/Auth/LoginResult.cs

```csharp
namespace AuthCourse.Api.Features.Auth;

public sealed record LoginResult(long? UserId, bool InvalidInput = false);
```

UserId ရှိရင် အောင်မြင်ပါတယ်။ UserId မရှိရင် InvalidInput ကိုကြည့်ပြီး 400 နဲ့ 401 ခွဲပေးပါတယ်။

Features/Auth/LoginUser.cs

```csharp
namespace AuthCourse.Api.Features.Auth;

public sealed class LoginUser
{
    public long Id { get; init; }
    public string PasswordHash { get; init; } = null!;
    public string Status { get; init; } = null!;
}
```

LoginUser မှာ PasswordHash ပါတဲ့အတွက် Controller ကနေ တိုက်ရိုက်ပြန်မပေးရပါဘူး။

### ၄၈.၅။ LoginService

Features/Auth/LoginService.cs

```csharp
using System.Text;

namespace AuthCourse.Api.Features.Auth;

public sealed class LoginService(
    UserLoginRepository users,
    BcryptPasswordHasher passwordHasher,
    DummyPasswordHash dummyPasswordHash)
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

        return new LoginResult(UserId: user.Id);
    }
}
```

၁။ Register တုန်းက Normalize လုပ်တဲ့ နည်းလမ်းအတိုင်း Phone Number ကို ပြင်ဆင်ပါတယ်။ Password ကိုတော့ Trim မလုပ်ပါနဲ့။ Space က Password ရဲ့ အစိတ်အပိုင်း ဖြစ်နိုင်ပါတယ်။

၂။ Chapter 47 ရဲ့ Hasher က လက်ခံတဲ့ UTF-8 72 bytes ကန့်သတ်ချက်ကို စစ်ပါတယ်။ Password အသစ်အတွက် အနည်းဆုံးအရှည်ကို နောက်ပိုင်းတိုးလိုက်ရင် အရင် User တွေ Login ဝင်လို့ရအောင် Register Policy အားလုံးကို ပြန်မစစ်ပါဘူး။

၃။ Database မှာ User မတွေ့လည်း Verify တစ်ကြိမ်လုပ်ပါတယ်။ နောက်ဆုံး ဆုံးဖြတ်ချိန်မှာ User ကို အတိအကျ ပြန်စစ်တဲ့အတွက် Dummy Hash နဲ့ တိုက်ဆိုင်ရုံနဲ့ Login မအောင်မြင်နိုင်ပါဘူး။

### ၄၈.၆။ Dummy Hash ဘာကြောင့်လိုတာလဲ

User မတွေ့တာနဲ့ ချက်ချင်း Return ပြန်ရင် BCrypt စစ်ရတဲ့အချိန် သက်သာသွားပါတယ်။ Response စာသားတူနေပေမယ့် ကြာချိန်ကွာခြားမှုက Account ရှိမရှိ ခန့်မှန်းနိုင်စေပါတယ်။ ဒါကို Timing Side Channel လို့ ခေါ်ပါတယ်။

Features/Auth/DummyPasswordHash.cs

```csharp
using System.Security.Cryptography;

namespace AuthCourse.Api.Features.Auth;

public sealed class DummyPasswordHash
{
    public string Value { get; }

    public DummyPasswordHash(BcryptPasswordHasher passwordHasher)
    {
        var randomPassword = Convert.ToHexString(
            RandomNumberGenerator.GetBytes(32));

        Value = passwordHasher.Hash(randomPassword);
    }
}
```

Random 32 bytes ကို Hex ပြောင်းရင် ASCII 64 လုံး ရပါတယ်။ လက်ရှိ Register Hasher နဲ့ Hash ထုတ်တာကြောင့် လက်ရှိ Work Factor တူပါတယ်။ Request တိုင်း Hash အသစ်ထုတ်ရင် CPU အပိုသုံးရမှာမို့ Startup မှာ တစ်ကြိမ်တည်း ဖန်တီးပါမယ်။ ဒီနည်းက ကြာချိန်ကွာခြားမှုကို လျှော့ချပေးပေမယ့် အတိအကျတူဖို့ အာမမခံနိုင်ပါဘူး။

### ၄၈.၇။ UserLoginRepository

Features/Auth/UserLoginRepository.cs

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
            SELECT id, password_hash AS "PasswordHash", status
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
}
```

Phone Number ကို Parameter နဲ့ ပေးပါတယ်။ Unique Constraint ရှိတဲ့အတွက် Row တစ်ခုသာ မျှော်လင့်ပါတယ်။ QuerySingleOrDefaultAsync က Row မရှိရင် null၊ တစ်ခုရှိရင် Object ပြန်ပေးပြီး တစ်ခုထက်ပိုရင် Exception ဖြစ်ပါတယ်။ Repository က Transaction အသစ် မစတင်ပါဘူး။

### ၄၈.၈။ Program.cs

Chapter 47 မှာ BcryptPasswordHasher ကို Singleton အဖြစ် ထည့်ပြီးပါပြီ။ Build မလုပ်မီ အောက်ပါ Registration တွေ ထပ်ဖြည့်ပါ။

```csharp
builder.Services.AddSingleton<DummyPasswordHash>();
builder.Services.AddScoped<UserLoginRepository>();
builder.Services.AddScoped<LoginService>();
```

ရှိပြီးသား var app = builder.Build(); အောက်မှာ ဒီတစ်ကြောင်း ထည့်ပါ။

```csharp
_ = app.Services.GetRequiredService<DummyPasswordHash>();
```

ဒါဆို ပထမဆုံး Request မဝင်ခင် Dummy Hash အဆင်သင့်ဖြစ်နေပါမယ်။

### ၄၈.၉။ Scalar Lab

စမ်းသပ်ဖို့ Register လုပ်ထားတဲ့ Test Account ကို သုံးပါ။ အခန်းအစက JSON ကို မူတည်ပြီး တစ်ကြိမ်မှာ တန်ဖိုးတစ်ခုစီ ပြောင်းစမ်းပါ။

| စမ်းသပ်ချက် | မျှော်မှန်းရလဒ် |
|---|---|
| ACTIVE User နဲ့ မှန်ကန်တဲ့ Password | 200 နဲ့ userId |
| Password မှား | 401 |
| Format မှန်ပြီး Register မလုပ်ရသေးတဲ့ နံပါတ် | 401 |
| ACTIVE မဖြစ်တဲ့ Test Account နဲ့ မှန်ကန်တဲ့ Password | 401 |
| Password အလွတ် သို့မဟုတ် UTF-8 72 bytes ကျော် | 400 |
| Phone Number ကို abc ပေးခြင်း | 400 |

401 သုံးမျိုးလုံးရဲ့ Response Body ကိုပါ နှိုင်းယှဉ်ပါ။

### ၄၈.၁၀။ သတိထားရမည့်အချက်များ

- BCrypt က Salt အသစ် သုံးတဲ့အတွက် Hash အသစ်ထုတ်ပြီး String နှစ်ခု နှိုင်းယှဉ်မယ့်အစား Verify သုံးပါ။
- Password၊ Hash နဲ့ Token တွေကို Log မရေးပါနဲ့။
- Database Connection ပြတ်တာကို 401 အဖြစ် ဖုံးမထားပါနဲ့။ Application Exception Handler ကို ကိုင်တွယ်စေပါ။
- BCrypt က CPU သုံးတာကြောင့် Production မှာ Rate Limiting လိုပါတယ်။ Temporary Lockout ကို Chapter 52 မှာ ဆက်လုပ်ပါမယ်။
- Chapter 46 ရဲ့ Duplicate Register Response က Account ရှိကြောင်း ဖော်ပြနိုင်ဆဲပါ။ Production မှာ Register နဲ့ Account Recovery ကိုပါ တွဲစစ်ပါ။

### ၄၈.၁၁။ Exercises

၁။ LoginService မှာ Breakpoint ထားပြီး User ရှိချိန်နဲ့ မရှိချိန်မှာ storedHash ကို ဘယ်လို ရွေးသလဲ စစ်ပါ။
၂။ DummyPasswordHash Constructor မှာ Breakpoint ထားပြီး Application တစ်ကြိမ် Run ထားစဉ် Login သုံးကြိမ် စမ်းပါ။ Constructor ဘယ်နှကြိမ် အလုပ်လုပ်သလဲ။
၃။ Password နောက်ဆုံးမှာ Space တစ်ခု ထည့်ပြီး စမ်းပါ။ ဘာကြောင့် Result ပြောင်းသလဲ ရှင်းပြပါ။

### ၄၈.၁၂။ အနှစ်ချုပ်

Controller က HTTP Response ကို ရွေးပြီး Service က Credentials နဲ့ Account Status ကို စစ်ပါတယ်။ Repository က လိုအပ်တဲ့ Column တွေသာ ဖတ်ပါတယ်။ Login အောင်မြင်ပြီးနောက် နောက်ထပ် Request တွေအတွက် လိုမယ့် Token Service ကို နောက်အခန်းမှာ ပြင်ဆင်ပါမယ်။

ဤနမူနာကို Build / Run မစမ်းသပ်ရသေးပါ။

### References

- [OWASP — Authentication Responses](https://cheatsheetseries.owasp.org/cheatsheets/Authentication_Cheat_Sheet.html#authentication-responses)
- [BCrypt.Net](https://github.com/BcryptNet/bcrypt.net)
- [Dapper](https://github.com/DapperLib/Dapper)

---

[ယခင်အခန်း — Chapter 47](./47-Chapter%2047.md) | [Table of Contents](./00-Tableof_Contents.md) | [နောက်အခန်း — Chapter 49](./49-Chapter%2049.md)
