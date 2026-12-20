## Chapter 40 — Claims၊ Identity နဲ့ `ClaimsPrincipal`

### ၄၀.၁။ Chapter Introduction

Chapter 39 တွင် JWT ကို Validate လုပ်ပြီးနောက် ClaimsPrincipal ရရှိခဲ့သည်။ ယခုအခန်းတွင် ထို Object မှ User ID၊ Name နှင့် Role ကို ဖတ်ပုံ၊ Mapping မကိုက်လျှင် ရလဒ်ပြောင်းပုံတို့ကို လေ့လာမည်။

### ၄၀.၂။ Learning Objectives

- Claim၊ ClaimsIdentity နှင့် ClaimsPrincipal တို့၏ တာဝန်ကို ခွဲခြားရန်။
- Claim Type၊ Value၊ Name နှင့် Role ကို ဖတ်ရန်။
- AuthenticationType နှင့် IsAuthenticated တို့ ဆက်စပ်ပုံကို ရှင်းပြရန်။
- JWT ထုတ်သည့်ဘက်နှင့် စစ်သည့်ဘက်တွင် Claim Names ကိုက်ညီစေရန်။

### ၄၀.၃။ Claim

```csharp
var claim = new Claim("sub", "42");
```

Type က sub ဖြစ်ပြီး Value က 42 ဖြစ်သည်။ Claim သည် Identity နှင့်သက်ဆိုင်သော အချက်အလက်တစ်ခုဖြစ်သည်။ ထိုအချက်အလက်ကို ယုံကြည်နိုင်မှုသည် မည်သည့် Trusted Process က ရယူပေးခဲ့သလဲဆိုသည့်အပေါ် မူတည်သည်။

### ၄၀.၄။ ClaimsIdentity

ClaimsIdentity သည် Claims များနှင့် AuthenticationType၊ NameClaimType၊ RoleClaimType ကဲ့သို့ Settings များကို စုစည်းထားသည်။

### ၄၀.၅။ ClaimsPrincipal

| Object | တာဝန် |
| --- | --- |
| Claim | Type နှင့် Value ပါဝင်သော အချက်အလက်တစ်ခု |
| ClaimsIdentity | Claims နှင့် Identity Settings များ |
| ClaimsPrincipal | Identity တစ်ခု သို့မဟုတ် အများအပြားကို ကိုယ်စားပြုသော Object |

ASP.NET Core တွင် HttpContext.User မှ Request Principal ကို ရယူနိုင်သည်။ Controller ထဲတွင် User Property ကို သုံးနိုင်သည်။

### ၄၀.၆။ Console Lab ဖန်တီးခြင်း

Repository Root မှ Run ပါ။ External Package မလိုပါ။ Identity ကို Object Model လေ့လာရန် Lab ထဲတွင် ဖန်တီးမည်။

```powershell
dotnet new console --name ClaimsDemo --framework net10.0 --output labs/ClaimsDemo
```

### ၄၀.၇။ အပြည့်အစုံ Code

labs/ClaimsDemo/Program.cs ကို အောက်ပါအတိုင်း ရေးပါ။

```csharp
using System.Globalization;
using System.Security.Claims;

var claims = new[]
{
    new Claim("sub", "42"),
    new Claim("name", "Demo User"),
    new Claim("role", "User"),
    new Claim("permission", "profile.read"),
    new Claim("permission", "profile.update")
};

var identityWithoutAuthenticationType =
    new ClaimsIdentity(
        claims,
        authenticationType: null,
        nameType: "name",
        roleType: "role");

Console.WriteLine(
    "Without authentication type: " +
    identityWithoutAuthenticationType.IsAuthenticated);

var identity = new ClaimsIdentity(
    claims,
    authenticationType: "Demo",
    nameType: "name",
    roleType: "role");

var principal =
    new ClaimsPrincipal(identity);

Console.WriteLine(
    $"Authenticated: {identity.IsAuthenticated}");

Console.WriteLine(
    $"Authentication type: {identity.AuthenticationType}");

Console.WriteLine(
    $"Name: {principal.Identity?.Name}");

Console.WriteLine(
    $"Is User: {principal.IsInRole("User")}");

Console.WriteLine(
    $"Is Admin: {principal.IsInRole("Admin")}");

var subject =
    principal.FindFirst("sub")?.Value;

var hasValidUserId = long.TryParse(
    subject,
    NumberStyles.None,
    CultureInfo.InvariantCulture,
    out var userId)
    && userId > 0;

Console.WriteLine(
    $"Valid user ID: {hasValidUserId}");

if (hasValidUserId)
{
    Console.WriteLine($"User ID: {userId}");
}

var permissions = principal
    .FindAll("permission")
    .Select(claim => claim.Value)
    .ToArray();

Console.WriteLine(
    $"Permissions: {string.Join(", ", permissions)}");

Console.WriteLine(
    "Can update profile claim: " +
    principal.HasClaim(
        "permission",
        "profile.update"));

var wrongRoleMapping = new ClaimsIdentity(
    claims,
    authenticationType: "Demo",
    nameType: "name",
    roleType: ClaimTypes.Role);

var wrongMappingPrincipal =
    new ClaimsPrincipal(wrongRoleMapping);

Console.WriteLine(
    "Is User with wrong role mapping: " +
    wrongMappingPrincipal.IsInRole("User"));
```

### ၄၀.၈။ Expected Results

```powershell
dotnet run --project labs/ClaimsDemo/ClaimsDemo.csproj
```

```text
Without authentication type: False
Authenticated: True
Authentication type: Demo
Name: Demo User
Is User: True
Is Admin: False
Valid user ID: True
User ID: 42
Permissions: profile.read, profile.update
Can update profile claim: True
Is User with wrong role mapping: False
```

### ၄၀.၉။ IsAuthenticated

ပုံမှန် ClaimsIdentity တွင် AuthenticationType သည် null သို့မဟုတ် Empty ဖြစ်ပါက IsAuthenticated က false ဖြစ်သည်။ Demo ဟူသော တန်ဖိုးထည့်လိုက်သော Lab Identity တွင် true ဖြစ်လာသည်။ Property ဖတ်ချိန်၌ Password သို့မဟုတ် JWT Signature ကို ပြန်မစစ်ပါ။ API တွင် Trusted Handler က Credential ကို အရင်စစ်ပြီးမှ Identity သတ်မှတ်ရမည်။

### ၄၀.၁၀။ Identity.Name

nameType ကို name ဟု သတ်မှတ်ထား၍ Identity.Name က Demo User ပြန်ပေးသည်။ Chapter 39 တွင် NameClaimType ကို sub ဟု သတ်မှတ်ခဲ့သဖြင့် ထို Lab ၏ Name က Subject ID ဖြစ်နိုင်သည်။ AuthCourse တွင် User ID ကို sub မှ သီးခြားဖတ်မည်။

### ၄၀.၁၁။ FindFirst နှင့် FindAll

```csharp
var subject = principal.FindFirst("sub")?.Value;
var permissions = principal.FindAll("permission");
```

FindFirst သည် ပထမဆုံးကိုက်ညီသော Claim ကို ရယူသည်။ မရှိပါက null ဖြစ်နိုင်သည်။ တူညီသော Type ရှိ Permission Claims အားလုံးရယူရန် FindAll ကို သုံးသည်။

### ၄၀.၁၂။ Claim Value ကို Type ပြောင်းခြင်း

Value က String ဖြစ်သဖြင့် User ID ကို long.TryParse ဖြင့် ပြောင်းပြီး Positive ID ဖြစ်ကြောင်း စစ်သည်။ Missing၊ Invalid၊ Overflow၊ Zero နှင့် Negative Values များကို သီးခြားကိုင်တွယ်ပါ။ Token အတွက် Cryptographic Validation နှင့် Application လိုအပ်သော Value Format တို့သည် သီးခြားစစ်ဆေးမှုများ ဖြစ်သည်။

### ၄၀.၁၃။ IsInRole နှင့် Role Mapping

Lab တွင် role Claim ရှိသော်လည်း roleType ကို ClaimTypes.Role သတ်မှတ်သော Identity အတွက် IsInRole("User") က false ပြန်သည်။ ClaimTypes.Role နှင့် "role" တို့ Type အမည်ကွာသည်။ Role Value မရှိခြင်းနှင့် Mapping မကိုက်ခြင်းတို့ကို ခွဲစစ်ပါ။

### ၄၀.၁၄။ JWT Claim Mapping

အောက်ပါ Configuration Preview ကို နောင် JWT Setup တွင် သုံးမည်။

```csharp
options.MapInboundClaims = false;

options.TokenValidationParameters.NameClaimType = "name";
options.TokenValidationParameters.RoleClaimType = "role";
```

Token Claim Names များကို မူလအတိုင်း သုံးရန် Mapping ပိတ်ပြီး Name နှင့် Role အတွက် သတ်မှတ်မည့် Type များကို ထုတ်ပေးသူနှင့် စစ်သူ နှစ်ဖက်လုံးတွင် ကိုက်ညီစေပါ။

### ၄၀.၁၅။ Claim နှင့် Authorization

HasClaim("permission", "profile.update") က သက်ဆိုင်ရာ Claim ပါဝင်မှုကို စစ်သည်။ Profile ပြင်ခွင့် ဆုံးဖြတ်ရာတွင် Authentication၊ Permission၊ Ownership နှင့် Account Status တို့ကို သက်ဆိုင်သလို စစ်ရမည်။ Policy-based Authorization ကို Chapter 55 တွင် ဆက်လေ့လာမည်။

### ၄၀.၁၆။ Controller Preview

```csharp
var isAuthenticated =
    User.Identity?.IsAuthenticated == true;

var subject =
    User.FindFirst("sub")?.Value;

var displayName =
    User.Identity?.Name;

var isAdmin =
    User.IsInRole("Admin");
```

Authentication Setup ပြီးမှ Request Principal တွင် မျှော်မှန်းထားသော Claims ရမည်။ Current User ID ဖတ်ခြင်းနှင့် စစ်ခြင်းကို နောင် တစ်နေရာတည်းတွင် စုစည်းမည်။

### ၄၀.၁၇။ Principal နှင့် Database User

Principal က Request ၏ Identity ကို ကိုယ်စားပြုပြီး Database User က သိမ်းဆည်းထားသော Account Data ကို ကိုယ်စားပြုသည်။ Token ထုတ်ပြီးနောက် Role သို့မဟုတ် Account Status ပြောင်းနိုင်သောကြောင့် လိုအပ်သော Operations အတွက် လက်ရှိအခြေအနေကို စစ်ပါ။ Password Hash ကို Principal ထဲ မထည့်ပါနှင့်။

### ၄၀.၁၈။ Multiple Identities

Principal တွင် Identities အများအပြားပါနိုင်ပြီး Claim Search နှင့် Role Checks တို့က Identity တစ်ခုထက်ပို၍ ကြည့်နိုင်သည်။ Identity Property သည် Primary Identity ကို ပြသည်။ Scheme အများအပြား ပေါင်းသုံးလျှင် Claim Sources နှင့် Trust Boundaries ကို သတ်မှတ်ပါ။

### ၄၀.၁၉။ Design Decisions နှင့် Best Practices

- sub၊ name နှင့် role အမည်များကို Token ထုတ်သူနှင့် စစ်သူကြား တစ်သမတ်တည်း ထားပါ။
- Missing နှင့် Invalid Claims ကို ကိုင်တွယ်ပါ။
- ယုံကြည်ရသော Authentication Flow ပြီးမှ Identity ဖန်တီးပါ။
- Role နှင့် Permission Values ကို တစ်သမတ်တည်း ထားပါ။
- Response နှင့် Logs တွင် လိုအပ်သော အချက်အလက်ကိုသာ အသုံးပြုပါ။

### ၄၀.၂၀။ Common Mistakes

| အမှား | ပြင်ဆင်ရန် |
| --- | --- |
| Identity.Name ကို User ID ဟု အမြဲယူဆ | Name Mapping စစ်ပြီး ID ကို sub မှယူပါ။ |
| Claims သို့မဟုတ် AuthenticationType ရှိရုံဖြင့် ယုံကြည် | Credential ကို Trusted Handler ဖြင့် အရင်စစ်ပါ။ |
| "role" နှင့် ClaimTypes.Role တူသည်ဟု ယူဆ | RoleClaimType ကို ကိုက်ညီစေပါ။ |
| Permission များကို FindFirst ဖြင့်သာဖတ် | FindAll သုံးပါ။ |
| Value ကို long.Parse ဖြင့် အမြဲပြောင်း | Missing နှင့် Invalid Values စစ်ပါ။ |

### ၄၀.၂၁။ Exercises

၁။ nameType ကို name မှ sub သို့ ပြောင်းပြီး Identity.Name ကို ကြည့်ပါ။  
၂။ နောက်ဆုံး Identity ၏ roleType ကို role သို့ ပြောင်းပြီး IsInRole("User") ရလဒ်ကို ရှင်းပြပါ။  
၃။ sub ကို abc၊ 0 နှင့် long Range ကျော်သော String ဖြင့် အစားထိုးပြီး ID Check ရလဒ်ကို စမ်းပါ။

### ၄၀.၂၂။ Chapter Summary

Claim က အချက်အလက်တစ်ခုကို ကိုယ်စားပြုသည်။ ClaimsIdentity က Claims နှင့် Settings ကို စုစည်းပြီး ClaimsPrincipal က Identities များကို ကိုယ်စားပြုသည်။ Name နှင့် Role ရလဒ်များသည် Mapping ပေါ်တွင် မူတည်သည်။ Credential Validation ကို Trusted Authentication Flow က ဆောင်ရွက်သည်။

Console Lab ကို ဤနေရာတွင် Build / Run အတည်မပြုရသေးပါ။ Expected Results အတိုင်း Local တွင် စစ်နိုင်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 41 — Authentication Scheme၊ Handler နဲ့ Middleware** ဖြစ်သည်။

### References

- [ClaimsIdentity](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsidentity?view=net-10.0)
- [IsAuthenticated](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsidentity.isauthenticated?view=net-10.0)
- [ClaimsPrincipal](https://learn.microsoft.com/en-us/dotnet/api/system.security.claims.claimsprincipal?view=net-10.0)
- [Claims Mapping](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/claims?view=aspnetcore-10.0)

---

[ယခင်အခန်း — Chapter 39](./39-Chapter%2039.md) | [Table of Contents](./00-Tableof_Contents.md)
