## Chapter 39 — JWT ကို ဖတ်ခြင်းနဲ့ Validate လုပ်ခြင်း ကွာခြားချက်

### ၃၉.၁။ Chapter Introduction

JWT Payload တွင် sub=42၊ role=Admin ဟု ဖတ်ရရုံဖြင့် Caller သည် Admin ဟု မဆုံးဖြတ်နိုင်ပါ။ မည်သူထုတ်သနည်း၊ ပြင်ထားသလား၊ ယခု API အတွက်လား၊ သက်တမ်းကုန်ပြီလား စစ်ရမည်။ Parsing နှင့် Validation ကွာခြားမှုကို Console Lab ဖြင့် လေ့လာမည်။

### ၃၉.၂။ Learning Objectives

- ဖတ်နိုင်ခြင်းနှင့် Valid ဖြစ်ခြင်း ခွဲခြားခြင်း။
- Signature၊ Algorithm၊ Issuer၊ Audience နှင့် Lifetime စစ်ခြင်း။
- TokenValidationParameters သုံးခြင်း။
- ပြင်ထားသော Token စမ်းခြင်း။
- Validated Claims ကိုသာ အသုံးပြုခြင်း။

### ၃၉.၃။ Reading / Parsing

```csharp
var jwt =
    handler.ReadJwtToken(token);
```

Parsing သည် စာသားမှ Header / Claims ကို Object ပြောင်းခြင်းဖြစ်သည်။ ReadJwtToken က Validate မလုပ်ပါ။ Signature မှား၊ Expired၊ Audience မှား သို့မဟုတ် Issuer မှားသော်လည်း ဖတ်၍ရနိုင်သည်။ ယင်းရလဒ်ဖြင့် Security ဆုံးဖြတ်ချက် မချရပါ။

### ၃၉.၄။ Validation

| Check | မေးခွန်း |
| --- | --- |
| Signature | Trusted Key နှင့် ကိုက်သလား၊ ပြင်ထားသလား။ |
| Algorithm | Server ခွင့်ပြုထားသလား။ |
| Issuer | လက်ခံထားသော ထုတ်ပေးသူလား။ |
| Audience | ယခု API အတွက်လား။ |
| Lifetime | အသုံးပြုနိုင်သည့် အချိန်လား။ |
| Token Profile | ယခုရည်ရွယ်ချက်အတွက် လက်ခံသောပုံစံလား။ |

Signature မှန်ရုံကို Validation အပြည့်အစုံ မယူဆပါနှင့်။

### ၃၉.၅။ Signature မှန်သော်လည်း ငြင်းရနိုင်ခြင်း

Inventory အတွက် ထုတ်သော Token ကို Payroll API က အလိုအလျောက် မလက်ခံရပါ။ Audience Check လိုသည်။ Issuer၊ Lifetime နှင့် Token Purpose တို့လည်း အလားတူဖြစ်သည်။

### ၃၉.၆။ Lab Cases

| Case | ဖတ်နိုင်သလား | Validation |
| --- | --- | --- |
| Valid | ရနိုင် | Accept |
| Role ပြင်ထား | ရနိုင် | Reject |
| Expired | ရနိုင် | Reject |
| Wrong Audience | ရနိုင် | Reject |

API Login မတည်ဆောက်သေးဘဲ Lab ထဲ Token ထုတ်ပြီး ပြန်စစ်မည်။

### ၃၉.၇။ Project နှင့် Package

Repository Root မှ—

```powershell
dotnet new console --name JwtValidationDemo --framework net10.0 --output labs/JwtValidationDemo
dotnet add labs/JwtValidationDemo/JwtValidationDemo.csproj package System.IdentityModel.Tokens.Jwt --version 8.25.0
```

8.25.0 ကို Lab အတွက် Pin လုပ်ထားသည်။

### ၃၉.၈။ အပြည့်အစုံ Code

labs/JwtValidationDemo/Program.cs—

```csharp
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using Microsoft.IdentityModel.Tokens;

const string issuer = "authcourse-lab";
const string audience = "authcourse-lab-client";

// Lab-only key. A new key is generated on every run.
var signingKey = new SymmetricSecurityKey(
    RandomNumberGenerator.GetBytes(32));

var handler = new JwtSecurityTokenHandler
{
    MapInboundClaims = false
};

var validationParameters = new TokenValidationParameters
{
    RequireSignedTokens = true,

    ValidateIssuerSigningKey = true,
    IssuerSigningKey = signingKey,

    ValidAlgorithms =
        new[] { SecurityAlgorithms.HmacSha256 },

    ValidateIssuer = true,
    ValidIssuer = issuer,

    ValidateAudience = true,
    ValidAudience = audience,

    ValidateLifetime = true,
    RequireExpirationTime = true,

    ClockSkew = TimeSpan.Zero,

    NameClaimType = JwtRegisteredClaimNames.Sub,
    RoleClaimType = "role",

    IncludeTokenOnFailedValidation = false
};

var now = DateTime.UtcNow;

var validToken = CreateToken(
    handler,
    signingKey,
    issuer,
    audience,
    now.AddSeconds(-10),
    now.AddMinutes(5));

var expiredToken = CreateToken(
    handler,
    signingKey,
    issuer,
    audience,
    now.AddMinutes(-10),
    now.AddMinutes(-5));

var wrongAudienceToken = CreateToken(
    handler,
    signingKey,
    issuer,
    "another-client",
    now.AddSeconds(-10),
    now.AddMinutes(5));

var tamperedToken =
    ChangeRoleWithoutSigning(validToken);

var cases = new[]
{
    (Name: "Valid", Token: validToken),
    (Name: "Tampered", Token: tamperedToken),
    (Name: "Expired", Token: expiredToken),
    (Name: "Wrong audience", Token: wrongAudienceToken)
};

foreach (var testCase in cases)
{
    Console.WriteLine($"--- {testCase.Name} ---");

    // Reading only. These claims are not trusted.
    var untrustedJwt =
        handler.ReadJwtToken(testCase.Token);

    var untrustedRole = untrustedJwt.Claims
        .FirstOrDefault(claim => claim.Type == "role")
        ?.Value;

    Console.WriteLine(
        $"Read role (untrusted): {untrustedRole}");

    try
    {
        var principal = handler.ValidateToken(
            testCase.Token,
            validationParameters,
            out _);

        Console.WriteLine("Validation: accepted");

        Console.WriteLine(
            $"Validated subject: " +
            principal.FindFirst(
                JwtRegisteredClaimNames.Sub)?.Value);

        Console.WriteLine(
            $"Is Admin: {principal.IsInRole("Admin")}");
    }
    catch (SecurityTokenException)
    {
        Console.WriteLine("Validation: rejected");
    }

    Console.WriteLine();
}

static string CreateToken(
    JwtSecurityTokenHandler handler,
    SecurityKey signingKey,
    string issuer,
    string audience,
    DateTime notBefore,
    DateTime expires)
{
    var claims = new[]
    {
        new Claim(
            JwtRegisteredClaimNames.Sub,
            "42"),

        new Claim("role", "User"),

        new Claim(
            JwtRegisteredClaimNames.Jti,
            Guid.NewGuid().ToString("N"))
    };

    var token = new JwtSecurityToken(
        issuer: issuer,
        audience: audience,
        claims: claims,
        notBefore: notBefore,
        expires: expires,
        signingCredentials: new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256));

    return handler.WriteToken(token);
}

static string ChangeRoleWithoutSigning(string token)
{
    var parts = token.Split('.');

    var payloadJson =
        Base64UrlEncoder.Decode(parts[1]);

    var payload =
        JsonNode.Parse(payloadJson)!.AsObject();

    payload["role"] = "Admin";

    parts[1] = Base64UrlEncoder.Encode(
        payload.ToJsonString());

    // Keep the original signature intentionally.
    return string.Join(".", parts);
}
```

### ၃၉.၉။ Lab Key

RandomNumberGenerator.GetBytes(32) သည် Lab Key ထုတ်သည်။ Source တွင် Secret Hardcode မလုပ်ထားဘဲ Run တိုင်းပြောင်းမည်။ Production သို့ မကူးသုံးပါနှင့်။ API Restart တိုင်း Key ပြောင်းလျှင် ယခင် Tokens မစစ်နိုင်တော့ပါ။ နောင် Configuration နှင့် Secret Management သုံးမည်။

### ၃၉.၁၀။ Validation Parameters Explanation

RequireSignedTokens သည် Signed Token လိုအပ်စေသည်။ IssuerSigningKey က Trusted Key ပေးသည်။ Library က Signature Verification လုပ်သည်။ ValidateIssuerSigningKey သည် Signing Key Validation နှင့် ဆက်စပ်ပြီး Signature Verification ကို အစားထိုးခြင်း မဟုတ်ပါ။

ValidAlgorithms က HS256 သာ Allow လုပ်သည်။ Issuer / Audience ကို Trusted Configuration မှယူရမည်။ Incoming Token ထဲ တန်ဖိုးများကို Expected Values အဖြစ် ပြန်မသတ်မှတ်ရပါ။

ValidateLifetime နှင့် RequireExpirationTime က Expiry လိုအပ်ပြီး Lifetime စစ်စေသည်။ nbf ပါလျှင် စတင်အသုံးပြုခွင့်ချိန် စစ်သည်။ ClockSkew Zero သည် Lab ရှင်းလင်းရန် Tolerance မပေးခြင်းဖြစ်ပြီး Production တွင် Clock Sync နှင့် Tolerance ဆုံးဖြတ်ရမည်။

### ၃၉.၁၁။ Tampering

payload["role"] = "Admin" ဟု ပြောင်းပြီး မူလ Signature ထားသည်။ ReadJwtToken ဖြင့် Admin ဖတ်နိုင်သော်လည်း ValidateToken တွင် Signing Input မကိုက်၍ ငြင်းသင့်သည်။ Client ပြောသော Role နှင့် Validated Role ကို မရောပါနှင့်။

### ၃၉.၁၂။ Run နှင့် Expected Results

```powershell
dotnet run --project labs/JwtValidationDemo/JwtValidationDemo.csproj
```

```text
--- Valid ---
Read role (untrusted): User
Validation: accepted
Validated subject: 42
Is Admin: False

--- Tampered ---
Read role (untrusted): Admin
Validation: rejected

--- Expired ---
Read role (untrusted): User
Validation: rejected

--- Wrong audience ---
Read role (untrusted): User
Validation: rejected
```

အားလုံးဖတ်နိုင်သော်လည်း တစ်ခုသာ Validation အောင်သည်။

### ၃၉.၁၃။ Validated Principal

ValidateToken အောင်မြင်လျှင် ClaimsPrincipal ပြန်ပေးသည်။ MapInboundClaims false ဖြစ်၍ sub ကဲ့သို့ Names မူလအတိုင်း ရှိသည်။ RoleClaimType = "role" ကြောင့် IsInRole က ယင်း Claim Type ကို သုံးသည်။ Chapter 40 တွင် အသေးစိတ် ဆက်လုပ်မည်။

### ၃၉.၁၄။ Validation ၏ အကန့်အသတ်

Validation အောင်သည်မှာ သတ်မှတ်ထားသော Token Rules ဖြတ်သန်းခြင်းဖြစ်သည်။ Account Suspend၊ Session Logout၊ Current DB Role၊ Ownership နှင့် Operation Permission များ အလိုအလျောက် စစ်ပြီးဟု မဆိုလိုပါ။ Account / Session Checks နှင့် Authorization ကို တာဝန်ခွဲရမည်။

### ၃၉.၁၅။ API Implementation

Manual Validation သည် Lab အတွက်ဖြစ်သည်။ နောင် Controller တိုင်း Token ခွဲဖတ်မည် မဟုတ်ပါ။ Authentication Handler / Middleware က စစ်ပြီး HttpContext.User သတ်မှတ်ပေးမည်။ Endpoint က Authorization ဆက်စစ်မည်။ Chapters 41 / 42 တွင် Setup လုပ်မည်။

### ၃၉.၁၆။ Error Handling နှင့် Best Practices

- Failure ဖြစ်ပြီးနောက် Parsed Claims ဖြင့် Access မပေးပါနှင့်။
- Production Client သို့ Key၊ Token နှင့် Exception Details မပို့ပါနှင့်။
- Logs တွင် Token နှင့် Sensitive Claims မပေါ်စေရန် ထိန်းပါ။
- Error ဖြေရှင်းရန် Validation မပိတ်ပါနှင့်။ Issuer / Audience / Key Configuration ကို ပြင်ပါ။
- Lab Token များကို ကိုယ်တိုင်ထုတ်ထား၍ Well-formed ဟုသိသည်။ External Inputs အတွက် Malformed Cases နှင့် Size Limits ထည့်စဉ်းစားပါ။

### ၃၉.၁၇။ Common Mistakes

| အမှား | ပြင်ဆင်ရန် |
| --- | --- |
| ReadJwtToken ဖြင့် Identity ဆုံးဖြတ် | Validated Principal သုံးပါ။ |
| exp သာစစ် | အခြား Rules ပါစစ်ပါ။ |
| Expected Issuer ကို Token မှယူ | Trusted Configuration သုံးပါ။ |
| Algorithm အားလုံးလက်ခံ | Allowlist သုံးပါ။ |
| Fail ပြီး Parsed Role သုံး | Request ငြင်းပါ။ |
| Valid JWT ဖြစ်လျှင် Account Active ဟုယူဆ | State Checks ဆက်လုပ်ပါ။ |

### ၃၉.၁၈။ Exercises

**Exercise 1** — Issuer သာပြောင်းထားသော Token ထုတ်ပြီး Read / Validate နှိုင်းယှဉ်ပါ။

**Exercise 2** — notBefore နောက်ငါးမိနစ်၊ expires နောက်ဆယ်မိနစ်ထားပြီး ယခုအချိန် ဘာကြောင့် မလက်ခံသင့်သလဲ ရှင်းပြပါ။

**Exercise 3** — Signing Key နှင့် Validation Key မတူအောင်ထားပြီး ရလဒ်စမ်းပါ။

### ၃၉.၁၉။ Chapter Summary

Parsing သည် Data ဖတ်ခြင်းဖြစ်ပြီး Validation သည် Rules အရ ယုံကြည်လက်ခံနိုင်မှု စစ်ခြင်းဖြစ်သည်။ Validated Principal သုံးပြီး Account State၊ Session နှင့် Authorization ကို လိုအပ်သလို ဆက်စစ်ရမည်။

ဤ Console Code ကို ဤနေရာတွင် Build / Run မစမ်းသပ်ထားပါ။ Expected Results အတိုင်း Local တွင် အတည်ပြုပါ။

နောက်သင်ခန်းစာမှာ **Chapter 40 — Claims၊ Identity နဲ့ ClaimsPrincipal** ဖြစ်သည်။

### References

- [ReadJwtToken](https://learn.microsoft.com/en-us/dotnet/api/system.identitymodel.tokens.jwt.jwtsecuritytokenhandler.readjwttoken)
- [TokenValidationParameters](https://learn.microsoft.com/en-us/dotnet/api/microsoft.identitymodel.tokens.tokenvalidationparameters)
- [System.IdentityModel.Tokens.Jwt 8.25.0](https://www.nuget.org/packages/System.IdentityModel.Tokens.Jwt/8.25.0)
- [RFC 8725](https://www.rfc-editor.org/rfc/rfc8725.html)

---

[ယခင်အခန်း — Chapter 38](./38-Chapter%2038.md) | [Table of Contents](./00-Tableof_Contents.md)
