## Chapter 47 — Password Hash သိမ်းခြင်းနဲ့ Verify လုပ်ခြင်း

### ၄၇.၁။ Register နှင့် Login

Chapter 46 မှာ BCrypt Hash ကို users.password_hash ထဲ သိမ်းခဲ့သည်။ ယခု Hash ထုတ်ခြင်းနှင့် Stored Hash ဖြင့် Password စစ်ခြင်းတို့ကို BcryptPasswordHasher ထဲ စုမည်။

| လုပ်ဆောင်ချက် | Input | ရလဒ် |
| --- | --- | --- |
| Register | Validated Password | သိမ်းမည့် BCrypt Hash |
| Login | Candidate Password နှင့် Stored Hash | Password ကိုက်ညီမှု |

### ၄၇.၂။ Password Hasher

Chapter 46 မှ BCrypt.Net-Next 4.2.0 ကို ဆက်သုံးပါ။ src/AuthCourse.Api/Features/Auth/BcryptPasswordHasher.cs တွင် ရေးပါ။

```csharp
using System.Text;
using BC = BCrypt.Net.BCrypt;

namespace AuthCourse.Api.Features.Auth;

public sealed class BcryptPasswordHasher
{
    private const int WorkFactor = 12;
    private const int MaxPasswordBytes = 72;

    public string Hash(string password)
    {
        if (!HasSupportedSize(password))
        {
            throw new ArgumentException(
                "Password must contain 1 to 72 UTF-8 bytes.",
                nameof(password));
        }

        return BC.HashPassword(password, workFactor: WorkFactor);
    }

    public bool Verify(string password, string storedHash)
    {
        if (!HasSupportedSize(password))
        {
            return false;
        }

        return BC.Verify(password, storedHash);
    }

    private static bool HasSupportedSize(string password) =>
        password.Length > 0 &&
        Encoding.UTF8.GetByteCount(password) <= MaxPasswordBytes;
}
```

Hash ထုတ်တိုင်း Library က Random Salt အသစ်သုံးသည်။ Salt နှင့် Work Factor ပါပြီးသား BCrypt Hash စာသားအပြည့်ကို သိမ်းရမည်။ Verify က Stored Hash ထဲရှိ အချက်အလက်ဖြင့် Candidate ကို စစ်သည်။

72-byte Check သည် BCrypt Input အတွက်ဖြစ်သည်။ Password အသစ်အတွက် Code Points 15 ခု စစ်ခြင်းကို RegisterRequestValidator ထဲ ဆက်ထားပါ။ Hash နှင့် Verify နှစ်ခုလုံးတွင် Password မူရင်းကို သုံးပါ။

### ၄၇.၃။ Register Service နှင့် ချိတ်ခြင်း

RegisterService.cs မှ BCrypt Alias ကို ဖယ်ပြီး Constructor ကို ပြောင်းပါ။

```csharp
public sealed class RegisterService(
    IValidator<RegisterRequest> validator,
    UserRegistrationRepository users,
    BcryptPasswordHasher passwordHasher)
```

RegisterAsync ထဲရှိ BCrypt Call ကို အစားထိုးပါ။

```csharp
cancellationToken.ThrowIfCancellationRequested();

var passwordHash = passwordHasher.Hash(request.Password!);

var userId = await users.InsertSelfRegisteredUserAsync(
    phoneNumber,
    displayName,
    passwordHash,
    cancellationToken);
```

Program.cs ရှိ builder.Build() မတိုင်မီ Register လုပ်ပါ။

```csharp
builder.Services.AddSingleton<BcryptPasswordHasher>();
```

Hasher တွင် Request State သို့မဟုတ် Database Connection မရှိသဖြင့် Singleton အဖြစ် သုံးနိုင်သည်။ BCrypt တွက်ချက်မှုကို Synchronous အဖြစ် ထားပြီး Database I/O ကို async Flow ဖြင့် ဆက်သုံးသည်။

### ၄၇.၄။ Database Hash စစ်ခြင်း

Local Development Database နှင့် API Run ပြီး Chapter 46 Register Request ကို မသုံးရသေးသော Test Number ဖြင့် ပို့ပါ။ 201 Response ထဲရှိ userId ကို အောက်မှာ 42 နေရာ အစားထိုးပါ။

```sql
SELECT
    id,
    length(password_hash) AS hash_length,
    left(password_hash, 4) AS hash_prefix
FROM public.users
WHERE id = 42;
```

Hash အပြည့်ကို မပြဘဲ အရှည်နှင့် Prefix စစ်နိုင်သည်။ ပုံမှန် BCrypt Hash သည် 60 characters ဖြစ်သည်။ Password ကိုက်ညီမှုကို Verify ဖြင့် စစ်ရမည်။

### ၄၇.၅။ Stored Hash နှင့် Verify လုပ်ခြင်း

```csharp
var matches = passwordHasher.Verify(
    submittedPassword,
    account.PasswordHash);
```

Password တူသော်လည်း Hash အသစ်ထုတ်လျှင် Salt ကွာနိုင်သည်။ Login တွင် Stored Hash ကို ဒုတိယ Argument အဖြစ် သုံးပါ။ Account Status နှင့် Login Rules ကို နောက်အခန်းတွင် ဆက်စစ်မည်။

Stored Hash ပျက်စီးလျှင် BCrypt က Exception ထုတ်နိုင်သည်။ Server Data Error အဖြစ် ကိုင်တွယ်ပြီး Response နှင့် Logs ထဲ Password သို့မဟုတ် Hash အပြည့် မထည့်ပါနှင့်။

### ၄၇.၆။ Console Lab

Chapter 36 မှ labs/PasswordHashingDemo Project ထဲ BcryptPasswordHasher.cs ကူးပြီး Program.cs ကို အောက်ပါအတိုင်း ပြောင်းပါ။

```csharp
using AuthCourse.Api.Features.Auth;

var hasher = new BcryptPasswordHasher();

const string password = "AuthCourse Demo Password 2026";
var firstHash = hasher.Hash(password);
var secondHash = hasher.Hash(password);

Console.WriteLine($"Same hash text: {firstHash == secondHash}");
Console.WriteLine($"Correct password: {hasher.Verify(password, firstHash)}");
Console.WriteLine($"Second hash: {hasher.Verify(password, secondHash)}");
Console.WriteLine($"Wrong password: {hasher.Verify("Wrong password", firstHash)}");
Console.WriteLine($"Added space: {hasher.Verify(password + " ", firstHash)}");
Console.WriteLine($"Over byte limit: {hasher.Verify(new string('က', 25), firstHash)}");
```

```powershell
dotnet run --project labs/PasswordHashingDemo/PasswordHashingDemo.csproj
```

| စမ်းသပ်ချက် | မျှော်မှန်းရလဒ် |
| --- | --- |
| Hash စာသားတူခြင်း | False |
| မူလ Password နှင့် ပထမ Hash | True |
| မူလ Password နှင့် ဒုတိယ Hash | True |
| Wrong Password | False |
| Password နောက် Space ထည့်ခြင်း | False |
| UTF-8 75 bytes | False |

### ၄၇.၇။ Exercises

၁။ နောက်ဆုံးတွင် Space ပါသော Password ကို Hash ထုတ်ပြီး Space ပါခြင်းနှင့် ဖြုတ်ထားခြင်းတို့ကို Verify ဖြင့် နှိုင်းယှဉ်ပါ။  
၂။ new string('က', 24) နှင့် new string('က', 25) ကို Hash ဖြင့် စမ်းပါ။  
၃။ Register Response တွင် userId သာပါပြီး Password နှင့် Hash မပါကြောင်း စစ်ပါ။

Register က Hash ထုတ်ရန် BcryptPasswordHasher သုံးပြီး Login အတွက် Verify ကို ပြင်ဆင်ထားသည်။ C# နှင့် SQL နမူနာကို ဤနေရာတွင် Build / Run မစမ်းသပ်ရသေးပါ။

နောက်သင်ခန်းစာမှာ **Chapter 48 — Login Flow နဲ့ Generic Error Responses** ဖြစ်သည်။

### References

- [BCrypt.Net 4.2.0 Source](https://github.com/BcryptNet/bcrypt.net/tree/v4.2.0)

---

[ယခင်အခန်း — Chapter 46](./46-Chapter%2046.md) | [Table of Contents](./00-Tableof_Contents.md) | [နောက်အခန်း — Chapter 48](./48-Chapter%2048.md)
