## Chapter 45 — Phone Number နဲ့ Password Validation

### ၄၅.၁။ Register Request

Public Registration တွင် Phone Number၊ Display Name နှင့် Password ကို လက်ခံမည်။ Chapter 44 မှ USER + PREPAID Account Rule ကို ဆက်သုံးပြီး ဤအခန်းတွင် Input Validation ကို ပြင်ဆင်မည်။

### ၄၅.၂။ Phone Number Normalization

AuthCourse API သည် + နှင့် Country Code ပါသော နံပါတ်ကို လက်ခံမည်။ ရှေ့နောက် Whitespace ကို Trim လုပ်သည်။

| Input | ရလဒ် |
| --- | --- |
| +959123456789 | လက်ခံသည်။ |
| ရှေ့နောက် Space ပါသော +959123456789 | Trim လုပ်ပြီး လက်ခံသည်။ |
| 09123456789 | Country Code လိုသည်။ |
| +95 9 123456789 | အတွင်း Space ပါ၍ ငြင်းသည်။ |
| +၉၅၉၁၂၃၄၅၆၇၈၉ | ASCII digits ဖြင့် ပြန်ဖြည့်ရန် လိုသည်။ |

Digit 7 မှ 15 လုံး၊ ပထမ Digit 1 မှ 9 ထိ လက်ခံမည်။ Format Check သည် Phone Ownership Verification နှင့် သီးခြားဖြစ်သည်။ Register နှင့် Login မှာ Normalization တူရမည်။ Chapter 17 မှ 09... Test Rows များကို International Format ဖြင့် ရှာလျှင် အလိုအလျောက် မတွေ့နိုင်ပါ။

### ၄၅.၃။ Password Policy

| Rule | စစ်ဆေးပုံ |
| --- | --- |
| Required | null၊ Empty နှင့် Whitespace သာပါသော Input ကို ငြင်းမည်။ |
| အနည်းဆုံး Unicode Code Points 15 ခု | EnumerateRunes ဖြင့် ရေတွက်မည်။ |
| အများဆုံး UTF-8 72 bytes | Encoding.UTF8.GetByteCount ဖြင့် စစ်မည်။ |
| မူလ Password ကို သုံးမည်။ | Trim၊ Lowercase နှင့် Truncate မလုပ်ပါ။ |

15 သည် Register Policy ဖြစ်သည်။ 72 bytes သည် Chapter 36 မှ BCrypt Input Limit နှင့် သက်ဆိုင်သည်။ Unicode Code Points နှင့် UTF-8 Bytes ကွာနိုင်သည်။ Input ကို ဖြတ်တောက်မည့်အစား Validation Error ပြန်ပါ။ နောင် Login တွင် Password အသစ်အတွက် Minimum Policy ကို ပြန်မစစ်မိစေရန် Validator ခွဲထားမည်။

### ၄၅.၄။ Request Model

src/AuthCourse.Api/Features/Auth/RegisterRequest.cs တွင် ရေးပါ။

```csharp
namespace AuthCourse.Api.Features.Auth;

public sealed record RegisterRequest(
    string? PhoneNumber,
    string? DisplayName,
    string? Password);
```

Nullable Properties ကြောင့် Field မပါခြင်း သို့မဟုတ် null ပို့ခြင်းကို Validator ဖြင့် ကိုင်တွယ်နိုင်သည်။ Password ပါသော Request Object ကို Log အပြည့်မထုတ်ပါနှင့်။ Record ၏ Generated ToString တွင် Properties ပါလာနိုင်သည်။

### ၄၅.၅။ Phone Number Helper

Features/Auth/PhoneNumbers.cs တွင် ရေးပါ။

```csharp
using System.Text.RegularExpressions;

namespace AuthCourse.Api.Features.Auth;

public static class PhoneNumbers
{
    private static readonly Regex InternationalFormat =
        new(@"\A\+[1-9][0-9]{6,14}\z", RegexOptions.CultureInvariant);

    public static string Normalize(string? value) =>
        value?.Trim() ?? string.Empty;

    public static bool HasSupportedFormat(string? value) =>
        InternationalFormat.IsMatch(Normalize(value));
}
```

Regex က စာသားအစမှအဆုံးနှင့် ASCII digits ကို စစ်သည်။ Service က Lookup နှင့် Insert အတွက် Normalize ရလဒ် တစ်ခုတည်း သုံးမည်။

### ၄၅.၆။ FluentValidation Validator

Features/Auth/RegisterRequestValidator.cs တွင် ရေးပါ။

```csharp
using System.Text;
using FluentValidation;

namespace AuthCourse.Api.Features.Auth;

public sealed class RegisterRequestValidator
    : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(request => request.PhoneNumber)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Phone number is required.")
            .Must(PhoneNumbers.HasSupportedFormat)
                .WithMessage(
                    "Enter a phone number with + and its country code.");

        RuleFor(request => request.DisplayName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Display name is required.")
            .Must(name => name!.Trim().Length <= 100)
                .WithMessage("Display name must be at most 100 characters.");

        RuleFor(request => request.Password)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Password is required.")
            .Must(password => Encoding.UTF8.GetByteCount(password!) <= 72)
                .WithMessage("Password must be at most 72 UTF-8 bytes.")
            .Must(password => HasMinimumPasswordLength(password!))
                .WithMessage("Password must contain at least 15 characters.");
    }

    private static bool HasMinimumPasswordLength(string password)
    {
        var count = 0;

        foreach (var rune in password.EnumerateRunes())
        {
            count++;
            if (count >= 15)
            {
                return true;
            }
        }

        return false;
    }
}
```

CascadeMode.Stop သည် Field တစ်ခုတွင် Rule မအောင်လျှင် ကျန် Rules ကို ရပ်ပေးသည်။ အခြား Fields ကို ဆက်စစ်သည်။ Display Name အတွက် C# Length က UTF-16 Code Units ဖြစ်သဖြင့် Emoji ပါလျှင် PostgreSQL char_length ထက် ပိုတင်းကျပ်နိုင်သည်။

### ၄၅.၇။ Validator စမ်းခြင်း

```csharp
var validator = new RegisterRequestValidator();

var request = new RegisterRequest(
    PhoneNumber: " +959123456789 ",
    DisplayName: "Demo User",
    Password: new string('က', 25));

var result = await validator.ValidateAsync(request);

foreach (var error in result.Errors)
{
    Console.WriteLine($"{error.PropertyName}: {error.ErrorMessage}");
}
```

| Input | မျှော်မှန်းရလဒ် |
| --- | --- |
| Password: new string('a', 14) | Minimum Length Error |
| Password: new string('a', 15) | Password Rules အောင်သည်။ |
| Password: new string('က', 24) | 72 bytes ဖြစ်၍ Byte Limit ဖြတ်သည်။ |
| Password: new string('က', 25) | 75 bytes ဖြစ်၍ Byte Limit Error |
| Phone: 09123456789 | Format Error |

Passwords များသည် Boundary Test Fixtures ဖြစ်သည်။ Lab ကို ဤနေရာတွင် Build / Run မစမ်းထားသေးပါ။

### ၄၅.၈။ Service နှင့် ဆက်သွယ်ခြင်း

Validation အောင်မြင်မှ Service က Phone Normalize လုပ်မည်၊ Display Name ကို Trim လုပ်မည်၊ Original Password ကို Hashing Service သို့ ပို့မည်။ Duplicate Handling အတွက် PostgreSQL UNIQUE Constraint ကို အသုံးပြုမည်။

၁။ ရှေ့နောက် Space ပါသည့် Phone နှင့် မပါသည့် Phone ကို Normalize လုပ်ပြီး တိုက်ကြည့်ပါ။  
၂။ နံပါတ်အတွင်း Space နှင့် မြန်မာဂဏန်း ထည့်စမ်းပါ။  
၃။ ASCII၊ မြန်မာစာ၊ Emoji တို့ဖြင့် 72-byte နယ်နိမိတ်ကို စမ်းပါ။

နောက်သင်ခန်းစာမှာ **Chapter 46 — Register Flow နဲ့ Duplicate Account Handling** ဖြစ်သည်။

### References

- [FluentValidation — Built-in Validators](https://docs.fluentvalidation.net/en/latest/built-in-validators.html)
- [OWASP — Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)

---

[ယခင်အခန်း — Chapter 44](./44-Chapter%2044.md) | [Table of Contents](./00-Tableof_Contents.md)
