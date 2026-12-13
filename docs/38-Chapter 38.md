## Chapter 38 — JWT Header၊ Payload၊ Signature

### ၃၈.၁။ Chapter Introduction

Chapter 37 တွင် Bearer သည် Credential အသုံးပြုပုံဖြစ်ပြီး JWT သည် Format ဖြစ်ကြောင်း လေ့လာခဲ့သည်။ ယခုအခန်းတွင် JWT Structure နှင့် Signature ကာကွယ်ပုံကို လေ့လာမည်။ **Data ကို ဖတ်နိုင်ခြင်းသည် ယုံကြည်နိုင်ခြင်း မဟုတ်ပါ။** Validation ကို Chapter 39 တွင် ဆက်လုပ်မည်။

### ၃၈.၂။ Learning Objectives

- Signed JWT အပိုင်းသုံးပိုင်းနှင့် တာဝန်။
- Header၊ Payload နှင့် Base64url။
- Signature ဖြင့် ပြင်ဆင်မှုရှာဖွေပုံ။
- Registered Claims နှင့် Signed / Encrypted ကွာခြားမှု။

### ၃၈.၃။ JWT ဆိုတာ ဘာလဲ

JSON Web Token သည် Parties ကြား Claims သယ်ဆောင်ရန် Format ဖြစ်သည်။ Claim သည် Subject သို့မဟုတ် Token နှင့်ပတ်သက်သော အချက်အလက်ဖြစ်သည်။

```json
{
  "sub": "42",
  "role": "User"
}
```

Standard တွင် Signing နှင့် Encryption ပုံစံများ ပါဝင်သည်။ ဤသင်ရိုးတွင် Signature သို့မဟုတ် MAC ဖြင့် Integrity ကာကွယ်ထားသော Compact JWT ကို အဓိက လေ့လာမည်။

### ၃၈.၄။ အပိုင်းသုံးပိုင်း

```text
encodedHeader.encodedPayload.encodedSignature
```

| အပိုင်း | အချက်အလက် |
| --- | --- |
| Header | Algorithm နှင့် Type ကဲ့သို့ Metadata |
| Payload | Claims |
| Signature | Integrity စစ်ရန် Value |

ဤသည် JWS Compact Serialization ဖြစ်သည်။ JWT အားလုံး အပိုင်းသုံးပိုင်း မဟုတ်ပါ။ JWE Compact တွင် အပိုင်းငါးပိုင်း ရှိသည်။

### ၃၈.၅။ Header

```json
{
  "alg": "HS256",
  "typ": "JWT"
}
```

alg သည် Algorithm၊ typ သည် Type ဖြစ်သည်။ Header သည် မစစ်ရသေးသော Input ဖြစ်သဖြင့် ပြောသမျှ Algorithm မလက်ခံရပါ။ Server တွင် Allowed Algorithms သတ်မှတ်ပြီး ကိုက်ညီမှု စစ်ရမည်။

### ၃၈.၆။ Payload

အောက်ပါသည် ရှင်းလင်းရန် ဥပမာသာဖြစ်ပြီး လက်ရှိ Project Token မဟုတ်ပါ။

```json
{
  "iss": "authcourse-api",
  "aud": "authcourse-clients",
  "sub": "42",
  "jti": "f1bb064377bc4ecea91d732e9b684913",
  "role": "User",
  "iat": 1800000000,
  "nbf": 1800000000,
  "exp": 1800000900
}
```

| Claim | အဓိပ္ပာယ် |
| --- | --- |
| iss | Issuer |
| aud | ရည်ရွယ်ထားသော Audience |
| sub | Subject |
| jti | Token Identifier |
| iat | ထုတ်ပေးချိန် |
| nbf | ယင်းအချိန်မတိုင်မီ မလက်ခံရန် |
| exp | သက်တမ်းကုန်ချိန် |
| role | Application Role Claim |

role သည် Application Claim ဖြစ်သည်။ Claim အားလုံးကို Standard က မဖြစ်မနေ တောင်းဆိုထားခြင်း မဟုတ်ပါ။ Application ၏ Token Profile နှင့် Validation Rules က လိုအပ်ချက်များ သတ်မှတ်မည်။

### ၃၈.၇။ Subject

AuthCourse တွင် sub ကို မပြောင်းလဲလွယ်သော User ID အဖြစ် သုံးမည်။ Phone Number နှင့် Display Name တို့က ပြောင်းနိုင်သည်။

```json
{
  "sub": "42"
}
```

String မှ လိုအပ်သော ID Type သို့ စစ်ဆေးပြောင်းလဲမည်။ ယုံကြည်ရန် Token Validation ပြီးရမည်။

### ၃၈.၈။ Time Claims

exp၊ nbf နှင့် iat သည် Unix Epoch မှ စက္ကန့်အရေအတွက်ကို အခြေခံသော NumericDate ဖြစ်သည်။

```csharp
var now =
    DateTimeOffset.UtcNow;

var issuedAt =
    now.ToUnixTimeSeconds();

var expiresAt =
    now.AddMinutes(15)
        .ToUnixTimeSeconds();
```

ToUnixTimeMilliseconds နှင့် မရောပါနှင့်။ ဥပမာတွင် 1800000900 - 1800000000 = 900 seconds ဖြစ်၍ ၁၅ မိနစ်ဖြစ်သည်။

### ၃၈.၉။ Base64url သည် Encryption မဟုတ်ပါ

Header / Payload ကို UTF-8 JSON Bytes မှ Base64url Encode လုပ်သည်။

| Base64 | Base64url |
| --- | --- |
| + | - |
| / | _ |
| = Padding | Compact JWS တွင် ချန်ထား |

Decode လုပ်နိုင်သောကြောင့် Password၊ Password Hash၊ Refresh Token၊ Connection String၊ Signing Secret နှင့် မလိုအပ်သော Personal Data မထည့်ပါနှင့်။ Signature က လျှို့ဝှက်မပေးပါ။

### ၃၈.၁၀။ Signature

HS256 Signing Input—

```text
base64url(header) + "." + base64url(payload)
```

ထို Input နှင့် Secret Key ကို HMAC-SHA-256 တွက်ပြီး Base64url Encode လုပ်သည်။

```text
signature =
    base64url(
        HMACSHA256(
            secretKey,
            signingInput
        )
    )
```

ဤသည် Concept Notation သာဖြစ်သည်။ Header / Payload ပြောင်းလျှင် မူလ Signature မကိုက်တော့၍ Verification တွင် သိနိုင်သည်။

### ၃၈.၁၁။ Role ပြောင်းလျှင်

```json
{
  "sub": "42",
  "role": "User"
}
```

ကို Client က အောက်ပါအတိုင်း ပြောင်း Encode လုပ်နိုင်သည်။

```json
{
  "sub": "42",
  "role": "Admin"
}
```

သို့သော် မူလ Signature သည် မူလ Input အတွက်သာဖြစ်သည်။ Key မရှိဘဲ ပြင်ထားသော Input အတွက် မှန်ကန်သော MAC မထုတ်နိုင်သင့်ပါ။ Server က Verify လုပ်လျှင် ငြင်းရမည်။ Decode ပြီး Role တိုက်ရိုက်ယုံသော Code တွင် ကာကွယ်မှု မရပါ။

### ၃၈.၁၂။ HS256 နှင့် RS256

| အချက် | HS256 | RS256 |
| --- | --- | --- |
| Key | Shared Secret | Private / Public Pair |
| ထုတ်ခြင်း | Secret ဖြင့် MAC | Private Key ဖြင့် Sign |
| စစ်ခြင်း | တူညီသော Secret | Public Key |
| သတိထားရန် | Secret ရှိသော Verifier က Token ထုတ်နိုင် | Public Key သာရှိသူက Sign မလုပ်နိုင် |

HS256 တတိယအပိုင်းကို Signature ဟု ခေါ်သော်လည်း Cryptographic အရ HMAC ဖြစ်သည်။ နောင် Implementation တွင် Algorithm နှင့် Key Policy တိတိကျကျ သတ်မှတ်မည်။

### ၃၈.၁၃။ လက်တွေ့ Lab

Production Token ထုတ်ခြင်း မဟုတ်ဘဲ Base64url Structure ကို လေ့လာမည်။

```powershell
dotnet new console --name JwtStructureDemo --framework net10.0 --output labs/JwtStructureDemo
```

External Package မလိုပါ။ labs/JwtStructureDemo/Program.cs—

```csharp
using System.Text;
using System.Text.Json;

var header = new
{
    alg = "HS256",
    typ = "JWT"
};

var payload = new
{
    iss = "authcourse-api",
    aud = "authcourse-clients",
    sub = "42",
    role = "User",
    iat = 1800000000L,
    exp = 1800000900L
};

var headerJson =
    JsonSerializer.Serialize(header);

var payloadJson =
    JsonSerializer.Serialize(payload);

var encodedHeader =
    EncodeBase64Url(headerJson);

var encodedPayload =
    EncodeBase64Url(payloadJson);

var signingInput =
    $"{encodedHeader}.{encodedPayload}";

Console.WriteLine("Header JSON:");
Console.WriteLine(headerJson);

Console.WriteLine();

Console.WriteLine("Payload JSON:");
Console.WriteLine(payloadJson);

Console.WriteLine();

Console.WriteLine("Signing input only:");
Console.WriteLine(signingInput);

Console.WriteLine();

Console.WriteLine(
    "No signature has been generated.");

Console.WriteLine(
    "This output is not an authentication token.");

static string EncodeBase64Url(string value)
{
    var bytes =
        Encoding.UTF8.GetBytes(value);

    return Convert
        .ToBase64String(bytes)
        .TrimEnd('=')
        .Replace('+', '-')
        .Replace('/', '_');
}
```

### ၃၈.၁၄။ Source Code Explanation

JsonSerializer.Serialize က Object ကို JSON ပြောင်းသည်။ Encoding.UTF8.GetBytes က JSON ကို Bytes ပြောင်းသည်။ Convert.ToBase64String နှင့် Character Replacement က Lab အတွက် Base64url ထုတ်သည်။

Production တွင် Serialization၊ Signing နှင့် Validation ကို Library သုံးမည်။ Encoded Segments နှစ်ခုကို Dot ဖြင့် ဆက်ထားခြင်းသည် Signing Input သာဖြစ်ပြီး Signature မပါသဖြင့် ပြီးပြည့်စုံသော Signed JWT မဟုတ်ပါ။

### ၃၈.၁၅။ Run ခြင်း

```powershell
dotnet run --project labs/JwtStructureDemo/JwtStructureDemo.csproj
```

Header JSON၊ Payload JSON၊ Dot တစ်ခုဖြင့် ဆက်ထားသော Encoded Segments နှစ်ခုနှင့် Signature မထုတ်ရသေးကြောင်း တွေ့ရမည်။ API Bearer Token အဖြစ် မသုံးပါနှင့်။ Time Values များလည်း ပုံသေဥပမာများ ဖြစ်သည်။

### ၃၈.၁၆။ Signature မှန်ရုံဖြင့် မလုံလောက်ခြင်း

Token သည် Key မှန်သော်လည်း Expired ဖြစ်နိုင်၊ အခြား API အတွက် ဖြစ်နိုင်၊ Issuer မကိုက်နိုင်၊ အခြား Token Type ဖြစ်နိုင်သည်။ Signature အပြင် Issuer၊ Audience၊ Lifetime နှင့် Token Rules စစ်ရမည်။ Algorithms ကို Server က ထိန်းမည်။ Chapter 39 တွင် ဆက်လေ့လာမည်။

### ၃၈.၁၇။ Claim Freshness

```json
{
  "role": "Admin"
}
```

ထုတ်ပြီးနောက် Database Role ပြောင်းသော်လည်း ရှိပြီးသား Token မပြောင်းပါ။ Signature မှန်ရုံဖြင့် လက်ရှိ Account Status နှင့် Role စစ်ပြီးဟု မဆိုလိုပါ။ Lifetime၊ Current User Checks နှင့် Revocation ကို နောင်တွဲစဉ်းစားမည်။ jti ပါရုံဖြင့်လည်း Revocation အလိုအလျောက် မဖြစ်ပါ။

### ၃၈.၁၈။ Best Practices

- လိုအပ်သော Claims သာထည့်ပါ။
- Sensitive Data မထည့်ပါနှင့်။
- Signing Secret ကို Client မပေးပါနှင့်။
- Token အပြည့်ကို Log မထုတ်ပါနှင့်။
- Production Token ကို Online Decoder သို့ မတင်ပါနှင့်။ Demo Data သာသုံးပါ။

### ၃၈.၁၉။ Common Mistakes

| အမှား | ပြင်ဆင်ရန် |
| --- | --- |
| JWT သည် Encryption ဟုယူဆ | Signed / Encrypted ခွဲပါ။ |
| Decode ရလျှင် Valid ဟုယူဆ | Validation လိုသည်။ |
| Header Algorithm အားလုံးလက်ခံ | Server Allowlist သတ်မှတ်ပါ။ |
| exp Milliseconds သုံး | Seconds သုံးပါ။ |
| Role ကို လက်ရှိ DB State ဟုယူဆ | Freshness စဉ်းစားပါ။ |
| jti ဖြင့် Logout အလိုအလျောက်ရဟုယူဆ | Revocation Mechanism လိုသည်။ |
| Password Hash ထည့် | Sensitive Data ဖယ်ပါ။ |

### ၃၈.၂၀။ Exercises

**Exercise 1** — Lab Role ကို Admin ပြောင်းပြီး Payload / Signing Input ကွာခြားပုံ ကြည့်ပါ။ Encode နိုင်ခြင်းက Admin Token အစစ် ထုတ်နိုင်ပြီဟု ဘာကြောင့် မဆိုလိုသနည်း။

**Exercise 2** — Lifetime မိနစ်တွက်ပါ။

```json
{
  "iat": 1800000000,
  "exp": 1800001800
}
```

**Exercise 3** — User ID၊ Password Hash၊ Role၊ Refresh Token၊ Database Password နှင့် Expiry တို့ထဲမှ မထည့်သင့်သောအချက်များ ရွေးပြီး ရှင်းပြပါ။

### ၃၈.၂၁။ Chapter Summary

Signed Compact JWT တွင် Header၊ Payload နှင့် Signature ပါသည်။ ပထမနှစ်ခုကို Base64url Encode လုပ်ပြီး Signature က Integrity စစ်စေသည်။ Payload ကို လျှို့ဝှက်ခြင်း မဟုတ်ပါ။

Console Lab သည် Signing Input သာပြပြီး ဤနေရာတွင် Build / Run မစမ်းသပ်ထားပါ။

နောက်သင်ခန်းစာမှာ **Chapter 39 — JWT ကို ဖတ်ခြင်းနဲ့ Validate လုပ်ခြင်း ကွာခြားချက်** ဖြစ်သည်။

### References

- [RFC 7519 — JWT](https://www.rfc-editor.org/rfc/rfc7519.html)
- [RFC 7515 — JWS](https://www.rfc-editor.org/rfc/rfc7515.html)
- [RFC 8725 — JWT Best Practices](https://www.rfc-editor.org/rfc/rfc8725.html)

---

[ယခင်အခန်း — Chapter 37](./37-Chapter%2037.md) | [Table of Contents](./00-Tableof_Contents.md)
