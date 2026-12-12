## Chapter 36 — Password Hashing၊ Salt နဲ့ BCrypt

### ၃၆.၁။ Chapter Introduction

Login လုပ်သည့်အခါ Server က အသုံးပြုသူပေးပို့လာသော Password မှန်မမှန် စစ်ဆေးရသည်။ Database ထဲတွင် Password မူရင်းကို သိမ်းထားရန် မလိုပါ။ သင့်တော်သော Password Hash ကို သိမ်းထားပြီး Login အချိန်တွင် Verify လုပ်နိုင်သည်။

ဤအခန်းတွင် Password Hashing ကို လေ့လာပြီး BCrypt ဖြင့် Hash ထုတ်ခြင်းနှင့် Password ပြန်စစ်ခြင်းတို့ကို Console Lab ဖြင့် စမ်းမည်။ Register / Login နှင့် Database ချိတ်ဆက်ခြင်းကို နောက်အခန်းများတွင် ဆက်လုပ်မည်။

### ၃၆.၂။ Learning Objectives

- Plaintext Password မသိမ်းသင့်သည့်အကြောင်းရင်း။
- Encoding၊ Encryption နှင့် Hashing ကွာခြားချက်။
- Salt နှင့် Work Factor အလုပ်လုပ်ပုံ။
- HashPassword() နှင့် Verify() အသုံးပြုပုံ။
- UTF-8 72-byte ကန့်သတ်ချက်နှင့် Unicode Password ဆက်နွယ်မှု။

### ၃၆.၃။ Plaintext Password မသိမ်းသင့်သည့်အကြောင်း

| User ID | Phone Number | Password |
| --- | --- | --- |
| 42 | +959123456789 | MyPassword123 |

ဤသို့သိမ်းထားပါက Database သို့မဟုတ် Backup ပေါက်ကြားလျှင် Password ကို ချက်ချင်းသိသွားမည်။ အခြား Services တွင် Password ပြန်သုံးထားပါက ထို Accounts များအထိ သက်ရောက်နိုင်သည်။

သိမ်းရမည့်ပုံစံမှာ User ID၊ Phone Number နှင့် Password Hash ဖြစ်သည်။ Hash ပေါက်ကြားလျှင်လည်း Attacker က Password Candidates စမ်းနိုင်သေးသည်။ သင့်တော်သော Password Hashing က ထိုစမ်းသပ်မှုကုန်ကျစရိတ်ကို မြှင့်ပေးသည်။

### ၃၆.၄။ Encoding၊ Encryption နှင့် Hashing

| နည်းလမ်း | ရည်ရွယ်ချက် | မူရင်းပြန်ရနိုင်သလား |
| --- | --- | --- |
| Encoding | Representation ပြောင်းခြင်း | Decode လုပ်၍ ပြန်ရသည်။ |
| Encryption | Key ဖြင့် Data လျှို့ဝှက်ခြင်း | သက်ဆိုင်ရာ Key ဖြင့် Decrypt လုပ်နိုင်သည်။ |
| Hashing | Input မှ Hash Value ထုတ်ခြင်း | Decrypt လုပ်၍ ပြန်ယူသည့်စနစ် မဟုတ်ပါ။ |

Base64 သည် Password Protection မဟုတ်ပါ။ Decode လုပ်နိုင်သည်။ Encryption Key ရရှိသူကလည်း Password မူရင်း ပြန်ဖော်နိုင်သည်။ Login စစ်ရန် မူရင်းပြန်ရယူစရာ မလိုသောကြောင့် Password Hashing အသုံးပြုသည်။

### ၃၆.၅။ SHA-256 တစ်ခါတွက်ရုံဖြင့် မလုံလောက်ခြင်း

SHA-256 သည် Cryptographic Hash Function ဖြစ်သော်လည်း Password Storage အတွက် တစ်ကြိမ်တည်း တိုက်ရိုက်တွက်သိမ်းခြင်းကို မရွေးသင့်ပါ။ လူကရွေးသော Password Candidates များကို Fast Hash ဖြင့် အမြန်စမ်းနိုင်သည်။ ကုန်ကျစရိတ် ထိန်းညှိနိုင်သော Password Hashing Algorithm လိုသည်။

OWASP လမ်းညွှန်က New Systems အတွက် Argon2id ကို ဦးစားပေးပြီး BCrypt ကို Legacy Systems အတွက် ဖော်ပြထားသည်။ ဤသင်ရိုးတွင် သတ်မှတ်ထားသည့် BCrypt ကို ဆက်လေ့လာမည်။ Production Project အသစ်တွင် လက်ရှိ Guidance အတိုင်း Algorithm ကို ပြန်သုံးသပ်ပါ။

### ၃၆.၆။ Salt ဆိုတာ ဘာလဲ

Salt သည် Password တစ်ခုချင်း Hash ထုတ်ရာတွင် အသုံးပြုသော Random Value ဖြစ်သည်။

| Account | Password | Salt | Hash |
| --- | --- | --- | --- |
| User A | တူညီသော Password | Random Salt A | Hash A |
| User B | တူညီသော Password | Random Salt B | Hash B |

Password တူသော်လည်း Salt ကွာ၍ Hash မတူနိုင်သည်။ Salt သည် Secret မဟုတ်ဘဲ Hash နှင့်အတူ သိမ်းနိုင်သည်။ BCrypt Library က Random Salt Generate လုပ်ပြီး Encoded Hash ထဲ ထည့်ပေးနိုင်သဖြင့် မိမိဘာသာ ထုတ်၍ တွဲဆက်ရန် မလိုပါ။

### ၃၆.၇။ Work Factor

Work Factor က တွက်ချက်မှုကုန်ကျစရိတ်ကို ထိန်းချုပ်သည်။ တစ်ဆင့်တိုးလျှင် အဓိကတွက်ချက်မှု ခန့်မှန်းအားဖြင့် နှစ်ဆတိုးသည်။ အလွန်မြင့်လျှင် Login Requests က Server CPU ကို အလွန်သုံးနိုင်သည်။

ဤ Lab တွင် စတင်စမ်းသပ်ရန် 12 သုံးမည်။

```csharp
const int workFactor = 12;
```

Server အားလုံးအတွက် အကောင်းဆုံးဟု မဆိုလိုပါ။ Hardware၊ Traffic နှင့် Response Time အလိုက် တိုင်းတာရွေးချယ်ပါ။

### ၃၆.၈။ Console Project ဖန်တီးခြင်း

API Endpoint အသစ် မဖွင့်သေးဘဲ သီးခြား Console Lab သုံးမည်။ Repository Root မှ Run ပါ။

```powershell
dotnet new console --name PasswordHashingDemo --framework net10.0 --output labs/PasswordHashingDemo
```

Solution ထဲ ယခုမထည့်လည်း ရသည်။ --project ဖြင့် Run မည်။ Root global.json ၏ SDK Policy ကို ဆက်အသုံးပြုမည်။

### ၃၆.၉။ Package ထည့်ခြင်း

API Namespace တစ်သမတ်တည်း ဖြစ်စေရန် BCrypt.Net-Next 4.2.0 ကို Pin လုပ်မည်။ .NET 10 ကို ပံ့ပိုးသည်။

```powershell
dotnet add labs/PasswordHashingDemo/PasswordHashingDemo.csproj package BCrypt.Net-Next --version 4.2.0
```

Version ပြောင်းပါက Namespace နှင့် API Changes ကို ပြန်စစ်ပါ။

### ၃၆.၁၀။ လက်တွေ့ Code

labs/PasswordHashingDemo/Program.cs ကို အောက်ပါအတိုင်း အစားထိုးပါ။

```csharp
using System.Diagnostics;
using System.Text;
using BC = BCrypt.Net.BCrypt;

const int workFactor = 12;

// Demonstration data only. Do not use a real password here.
const string password =
    "Learning-Passwords-Only!2026";

var passwordByteCount =
    Encoding.UTF8.GetByteCount(password);

if (passwordByteCount > 72)
{
    throw new InvalidOperationException(
        "The demonstration password exceeds 72 UTF-8 bytes.");
}

var stopwatch = Stopwatch.StartNew();

var firstHash = BC.HashPassword(
    password,
    workFactor: workFactor);

stopwatch.Stop();

var hashElapsedMilliseconds =
    stopwatch.ElapsedMilliseconds;

var secondHash = BC.HashPassword(
    password,
    workFactor: workFactor);

var sameHash =
    firstHash == secondHash;

var correctPasswordAccepted =
    BC.Verify(password, firstHash);

var wrongPasswordAccepted =
    BC.Verify("Incorrect-Password", firstHash);

Console.WriteLine(
    $"Password UTF-8 bytes: {passwordByteCount}");

Console.WriteLine(
    $"Same hash text: {sameHash}");

Console.WriteLine(
    $"Correct password accepted: {correctPasswordAccepted}");

Console.WriteLine(
    $"Wrong password accepted: {wrongPasswordAccepted}");

Console.WriteLine(
    $"Hash length: {firstHash.Length}");

Console.WriteLine(
    $"Hash elapsed milliseconds: {hashElapsedMilliseconds}");
```

မိမိ Password အစစ်ကို Source ထဲ မရေးပါနှင့်။

### ၃၆.၁၁။ Source Code Explanation

```csharp
using BC = BCrypt.Net.BCrypt;
```

BC သည် Library Class အတွက် Alias ဖြစ်သည်။

```csharp
var firstHash = BC.HashPassword(
    password,
    workFactor: workFactor);
```

Library က Random Salt အသစ်နှင့် Work Factor ကို သုံးပြီး Hash ထုတ်သည်။

```csharp
var secondHash = BC.HashPassword(
    password,
    workFactor: workFactor);
```

Salt အသစ်ကြောင့် ပုံမှန်အားဖြင့် Hash စာသား မတူပါ။

```csharp
var correctPasswordAccepted =
    BC.Verify(password, firstHash);
```

Verify က Stored Hash ထဲရှိ Parameters ကို အသုံးပြု၍ Candidate ကို စစ်သည်။ Salt အသစ်ဖြင့် Hash ပြန်ထုတ်ပြီး စာသားနှစ်ခု တိုက်ရိုက်မနှိုင်းယှဉ်ရပါ။

### ၃၆.၁၂။ Run လုပ်ခြင်း

```powershell
dotnet run --project labs/PasswordHashingDemo/PasswordHashingDemo.csproj --configuration Release
```

အဓိက Expected Results—

```text
Same hash text: False
Correct password accepted: True
Wrong password accepted: False
Hash length: 60
```

Elapsed Time သည် Hardware၊ Load နှင့် Runtime အလိုက် ကွာမည်။ တစ်ကြိမ် Run သည့်အချိန်ကို Production Benchmark အဖြစ် မယူပါနှင့်။ Hash မတူသော်လည်း မူလ Password ဖြင့် နှစ်ခုစလုံး Verify အောင်မြင်နိုင်သည်။

### ၃၆.၁၃။ Database တွင် ဘာသိမ်းမလဲ

နောင် Register တွင်—

```csharp
var passwordHash =
    BC.HashPassword(
        request.Password,
        workFactor: 12);
```

ရရှိသော Encoded Hash ကို password_hash ထဲ သိမ်းမည်။ Algorithm Version၊ Cost၊ Salt နှင့် Hash ပါဝင်သဖြင့် ပုံမှန်အသုံးပြုမှုတွင် သီးခြား Salt Column မလိုပါ။

Algorithm ပြောင်းနိုင်မှုအတွက် Column လုံလောက်စွာထားပါ။ ယခင် PostgreSQL TEXT ကို ဆက်သုံးနိုင်သည်။ Password Hash ကို Response DTO ထဲ မထည့်ပါနှင့်။

### ၃၆.၁၄။ Login တွင် စစ်ပုံ

```csharp
var passwordMatches =
    BC.Verify(
        request.Password,
        user.PasswordHash);
```

ဤသည် နောင် Flow Preview ဖြစ်သည်။ request နှင့် user ကို ယခု Lab တွင် ထပ်မထည့်ရပါ။

အောက်ပါနည်း မသုံးရပါ။

```csharp
// Incorrect verification approach.
var passwordMatches =
    BC.HashPassword(request.Password)
    == user.PasswordHash;
```

Salt အသစ်ကြောင့် မှန်သော Password ဖြစ်သော်လည်း Hash စာသား မတူနိုင်သည်။

### ၃၆.၁၅။ 72-byte ကန့်သတ်ချက်

ပုံမှန် BCrypt တွင် Input ကို 72 bytes ထက် မကျော်စေရန် ထိန်းရသည်။ Characters နှင့် Bytes မတူပါ။

```csharp
password.Length
```

သည် UTF-8 Byte Count မဟုတ်ပါ။ မြန်မာစာနှင့် Emoji များတွင် အထူးသတိထားပါ။

```csharp
var byteCount =
    Encoding.UTF8.GetByteCount(password);
```

Register၊ Change Password နှင့် Login တို့၏ Input Handling တစ်သမတ်တည်း ဖြစ်ရမည်။ ကျော်လွန်သော Input ကို မသိမသာ ဖြတ်ပစ်ခြင်း မလုပ်ပါနှင့်။ ရှင်းလင်းသော Validation Error ပြန်ပေးပါ။

ဤကန့်သတ်ချက်ကျော်ရန် မိမိဘာသာ SHA-256 တွဲသည့် Scheme မတီထွင်ပါနှင့်။ Long Password Support လိုပါက Algorithm နှင့် Library Design ကို သီးခြားရွေးချယ်ပါ။

### ၃၆.၁၆။ Password ကို မသိမသာ မပြောင်းခြင်း

အောက်ပါတို့ကို Password တွင် မသိမသာ မလုပ်ပါနှင့်။

```csharp
password.Trim();
password.ToLowerInvariant();
```

"my password" နှင့် "my password " သည် မတူသော Inputs ဖြစ်သည်။ Normalization သုံးမည်ဆိုပါက Enrollment နှင့် Verification နှစ်ဖက်လုံးအတွက် ရှင်းလင်းသော Policy လိုသည်။ ယခုသင်ရိုးတွင် မူလ Input ကို Trim / Lowercase မလုပ်ဘဲ စစ်မည်။

### ၃၆.၁၇။ Performance နှင့် Maintainability

**Cost တိုင်းတာပါ။** မြင့်လွန်းလျှင် CPU ပိတ်ဆို့နိုင်သည်။ နောင် Rate Limiting နှင့် Lockout ထည့်မည်။

**Hashing သည် CPU-bound ဖြစ်သည်။** async ဟုရေးရုံဖြင့် CPU ကုန်ကျစရိတ် မလျော့ပါ။ Request တိုင်း Task.Run သုံးရုံဖြင့် Capacity မတိုးပါ။

**Rehash စီစဉ်ပါ။** Cost Policy ပြောင်းသောအခါ Password မရှိဘဲ Hash အဟောင်းကို တိုက်ရိုက်ပြောင်းမရပါ။ Login အောင်မြင်ချိန် ရရှိသော Password ဖြင့် Policy အသစ်အတိုင်း Hash ထုတ်ပြီး သိမ်းနိုင်သည်။

နောင် Library Calls ကို Password Hashing Service တွင် စုစည်းမည်။

### ၃၆.၁၈။ Common Mistakes

| အမှား | ပြင်ဆင်ရန် |
| --- | --- |
| Plaintext သိမ်းခြင်း | Password Hash သိမ်းပါ။ |
| Base64 ကို Protection ဟုယူဆခြင်း | Encoding နှင့် Hashing ခွဲပါ။ |
| SHA-256 တစ်ကြိမ်တွက်ခြင်း | Password Hashing Algorithm သုံးပါ။ |
| Username မှ Salt ထုတ်ခြင်း | Library Random Salt သုံးပါ။ |
| Hash အသစ်နှင့် တိုက်ရိုက်နှိုင်းခြင်း | Verify သုံးပါ။ |
| Password Trim / Lowercase | Input Policy အတိုင်း ထိန်းပါ။ |
| 72 Characters စစ်ခြင်း | UTF-8 Bytes စစ်ပါ။ |
| Password / Hash Log ထုတ်ခြင်း | Sensitive Values မထုတ်ပါနှင့်။ |

### ၃၆.၁၉။ Exercises

**Exercise 1 — Salt**

Password တစ်ခုကို သုံးကြိမ် Hash လုပ်ပြီး မူလ Password ဖြင့် တစ်ခုချင်း Verify လုပ်ပါ။ စာသားမတူသော်လည်း Verify အောင်မြင်ပုံ ရှင်းပြပါ။

**Exercise 2 — Cost**

Work Factor 10၊ 11 နှင့် 12 ကို Release Mode တွင် အကြိမ်အနည်းငယ် စမ်းပြီး အချိန်နှိုင်းယှဉ်ပါ။

**Exercise 3 — Unicode**

မြန်မာစာပါ Demo String ဖြင့် အောက်ပါတို့ နှိုင်းယှဉ်ပါ။

```csharp
Console.WriteLine(password.Length);

Console.WriteLine(
    Encoding.UTF8.GetByteCount(password));
```

### ၃၆.၂၀။ Chapter Summary

Password Hash သိမ်းပြီး Candidate ကို Verify လုပ်နိုင်သည်။ BCrypt တွင် Random Salt ကြောင့် Password တူသော်လည်း Hash မတူနိုင်သည်။ Work Factor က ကုန်ကျစရိတ်ထိန်းပြီး UTF-8 72-byte ကန့်သတ်ချက်ကို Input Validation တွင် ထည့်စဉ်းစားရမည်။

ဤ Console နမူနာကို ဤနေရာတွင် Build / Run မစမ်းသပ်ထားပါ။ Expected Results အတိုင်း Local တွင် အတည်ပြုပါ။

နောက်သင်ခန်းစာမှာ **Chapter 37 — Cookie Auth နဲ့ Bearer Token Auth** ဖြစ်သည်။

### References

- [OWASP — Password Storage](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [BCrypt.Net-Next 4.2.0](https://www.nuget.org/packages/BCrypt.Net-Next/4.2.0)
- [BCrypt.Net 4.2.0 Source](https://github.com/BcryptNet/bcrypt.net/tree/v4.2.0)

---

[ယခင်အခန်း — Chapter 35](./35-Chapter%2035.md) | [Table of Contents](./00-Tableof_Contents.md)
