## Chapter 41 — Authentication Scheme၊ Handler နဲ့ Middleware

### ၄၁.၁။ Chapter Introduction

Chapter 40 တွင် ClaimsPrincipal မှ User ID၊ Name နှင့် Role ကို ဖတ်ခဲ့သည်။ Controller ထဲတွင် User.FindFirst("sub") ဟု ရေးနိုင်ရန် Request ဝင်လာချိန်၌ ထို Principal ကို ဘယ်အပိုင်းက ပြင်ဆင်ပေးသလဲဆိုသည့် မေးခွန်း ကျန်သေးသည်။

ASP.NET Core တွင် **Scheme က Handler နှင့် Settings ကို အမည်ဖြင့် ရည်ညွှန်းပေးသည်။ Handler က Credential ကို စစ်ဆေးပြီး ရလဒ်ထုတ်ပေးသည်။ Middleware က ထိုအလုပ်ကို HTTP Request Pipeline နှင့် ချိတ်ဆက်ပေးသည်။**

### ၄၁.၂။ Learning Objectives

- Scheme အမည်၊ Handler နှင့် Options တို့ ဆက်နွယ်ပုံ။
- Authentication Middleware မှ HttpContext.User သို့ ရောက်လာပုံ။
- Authenticate၊ Challenge နှင့် Forbid ခေါ်သည့်အခြေအနေ။
- Cookie နှင့် Bearer နှစ်မျိုးသုံးသော App တွင် Scheme ရွေးချယ်ပုံ။

### ၄၁.၃။ Authentication Scheme

Scheme သည် **Handler တစ်ခုနှင့် ၎င်း၏ Options များကို ရည်ညွှန်းသည့် အမည်** ဖြစ်သည်။ Browser Web Pages နှင့် Mobile API ကို App တစ်ခုတည်းက ဝန်ဆောင်မှုပေးသည်ဆိုပါစို့။

| Scheme အမည် | Handler | Credential |
| --- | --- | --- |
| WebCookie | Cookie Authentication Handler | Authentication Cookie |
| ApiBearer | JWT Bearer Handler | Authorization: Bearer Header ပါ JWT |

ApiBearer သည် Server အတွင်း အသုံးပြုသော Scheme အမည်ဖြစ်သည်။ Client က Authorization: Bearer ဟု ပို့မည်။ Server က Scheme အမည်ဖြင့် Handler နှင့် Settings ရွေးသည်။

### ၄၁.၄။ Authentication Handler

Handler က Credential ကို ရှာပြီး Scheme အတွက် သတ်မှတ်ထားသော စည်းမျဉ်းများနှင့် စစ်သည်။ JWT Bearer Handler သည် Chapter 39 မှ Signature၊ Issuer၊ Audience နှင့် Lifetime Checks တို့ကို အသုံးပြုသည်။

| ရလဒ် | ဥပမာ | သက်ရောက်မှု |
| --- | --- | --- |
| Success | Valid JWT ပါလာသည်။ | Authenticated Principal ရသည်။ |
| NoResult | Bearer Credential ပါမလာပါ။ | ထို Scheme မှ Principal မရပါ။ |
| Failure | Expired JWT ပါလာသည်။ | Credential စစ်ဆေးမှု မအောင်မြင်ပါ။ |

Handler Result နှင့် HTTP Response ကို သီးခြားကြည့်ပါ။ Token မပါလျှင် Bearer Handler က NoResult ပြန်နိုင်သည်။ Public Endpoint ဖြစ်လျှင် Action ဆက်လုပ်နိုင်ပြီး Authentication တောင်းသော Endpoint ဖြစ်လျှင် Authorization က Challenge ခေါ်မည်။

### ၄၁.၅။ Request Pipeline

Authentication Middleware သည် Default Authenticate Scheme ရှိလျှင် ထို Scheme ကို သုံးသည်။ အောင်မြင်ပါက Principal ကို HttpContext.User တွင် သတ်မှတ်သည်။ Authorization က Endpoint Policy ကို စစ်ပြီး Policy တွင် Scheme သီးခြားပါလျှင် ထို Scheme ဖြင့် Authentication တောင်းနိုင်သည်။

```mermaid
flowchart TD
    A["HTTP Request"] --> B["Authentication Middleware"]
    B --> C["Default Scheme Handler"]
    C -->|"Success"| D["HttpContext.User သတ်မှတ်"]
    C -->|"Principal မရ"| E["Authorization စစ်"]
    D --> E
```

ဤပုံသည် Default Authenticate Scheme ရှိသော Flow ဖြစ်သည်။ Authorization အဆင့်မှာ Action ဆက်လုပ်မလား၊ Challenge သို့မဟုတ် Forbid ခေါ်မလား ဆုံးဖြတ်သည်။

### ၄၁.၆။ Authenticate၊ Challenge နှင့် Forbid

| လုပ်ဆောင်ချက် | ဘယ်အချိန် ခေါ်သလဲ | Bearer API ဥပမာ |
| --- | --- | --- |
| Authenticate | Credential မှ Identity ရယူချိန် | JWT စစ်ပြီး Principal တည်ဆောက်သည်။ |
| Challenge | Authentication တောင်းပြီး Authenticated Principal မရချိန် | 401 နှင့် WWW-Authenticate: Bearer ပြန်နိုင်သည်။ |
| Forbid | Authentication အောင်ပြီး Endpoint Rule မပြည့်ချိန် | User Role သာရှိသူက Admin Endpoint ခေါ်လျှင် 403 ပြန်နိုင်သည်။ |

Challenge နှင့် Forbid ကို Handler က Scheme အလိုက် တုံ့ပြန်သည်။ Cookie Web Page နှင့် Bearer API တို့တွင် တုံ့ပြန်ပုံ ကွာနိုင်သည်။ Chapter 43 တွင် Status Codes ဆက်လေ့လာမည်။

### ၄၁.၇။ Default Scheme နှင့် Endpoint Scheme

API တစ်ခုလုံး JWT Bearer သုံးပါက Bearer ကို Default Scheme သတ်မှတ်ထားနိုင်သည်။ Cookie နှင့် Bearer နှစ်မျိုးရှိပါက Endpoint သို့မဟုတ် Policy တွင် သက်ဆိုင်ရာ Scheme ဖော်ပြနိုင်သည်။ Authenticate၊ Challenge နှင့် Forbid အတွက် Defaults သီးခြား သတ်မှတ်နိုင်သည်။

အမည်တူ Scheme Register လုပ်ထားပြီးသား App အတွက် နမူနာကို ကြည့်ပါ။

```csharp
[Authorize(AuthenticationSchemes = "ApiBearer")]
[HttpGet("me")]
public IActionResult Me()
{
    return Ok(new
    {
        userId = User.FindFirst("sub")?.Value
    });
}
```

AuthenticationSchemes က Endpoint အတွက် Scheme ကို ရွေးပေးသည်။ Token အောင်မြင်စွာ စစ်ဆေးပြီး sub ကို မူလအမည်အတိုင်း ထိန်းထားလျှင် Action ထဲတွင် User ID ဖတ်နိုင်မည်။

### ၄၁.၈။ လက်တွေ့လေ့ကျင့်ခြင်း — Request Flow

| Endpoint | Requirement |
| --- | --- |
| GET /api/status | Anonymous အသုံးပြုခွင့် |
| GET /api/users/me | Authenticated Bearer Principal |
| GET /api/admin/users | Authenticated Bearer Principal နှင့် Admin Role |

Request တစ်ခုချင်းအတွက် Handler Result၊ Authorization Decision နှင့် HTTP Result ကို ချရေးပြီး အောက်ပါအဖြေများနှင့် တိုက်ကြည့်ပါ။

| Request | Handler Result | Authorization နှင့် HTTP Result |
| --- | --- | --- |
| Status endpoint သို့ Token မပါဘဲ ခေါ်သည်။ | NoResult | Public Endpoint ဖြစ်၍ Action ဆက်လုပ်နိုင်သည်။ |
| /api/users/me သို့ Token မပါဘဲ ခေါ်သည်။ | NoResult | Challenge ဖြစ်ပြီး 401 ပြန်သည်။ |
| /api/users/me သို့ Expired Token ဖြင့် ခေါ်သည်။ | Failure | Challenge ဖြစ်ပြီး 401 ပြန်သည်။ |
| Admin endpoint သို့ Valid Token နှင့် User Role ဖြင့် ခေါ်သည်။ | Success | Role Rule မပြည့်၍ Forbid ဖြစ်ပြီး 403 ပြန်သည်။ |

နမူနာ Controller နှင့် HTTP ရလဒ်များကို Running Project တွင် အတည်မပြုရသေးပါ။ Chapter 42 တွင် Scheme Registration နှင့် Middleware ကို ချိတ်ဆက်ပြီး Protected Endpoint စမ်းမည်။

### ၄၁.၉။ Common Mistakes

| အခြေအနေ | စစ်ဆေးရန် |
| --- | --- |
| Token ပါပေမယ့် Cookie Handler ကို သုံးနေသည်။ | Default Scheme နှင့် Endpoint Policy စစ်ပါ။ |
| Authorize ပါပြီး Scheme မတွေ့ပါ။ | Attribute နှင့် Registered Scheme အမည် တိုက်စစ်ပါ။ |
| Authenticated ဖြစ်ပေမယ့် Role Rule မအောင်ပါ။ | Role Value နှင့် RoleClaimType စစ်ပါ။ |
| Middleware ထဲ User အချက်အလက် မရသေးပါ။ | User ကို မှီခိုသည့် Middleware မတိုင်မီ Authentication ရောက်သလား စစ်ပါ။ |

### ၄၁.၁၀။ Exercises

၁။ WebCookie နှင့် ApiBearer နှစ်မျိုးရှိသော App တွင် Mobile API က Bearer တစ်မျိုးတည်း လက်ခံရန် ဘယ်နေရာမှာ Scheme သတ်မှတ်မလဲ။  
၂။ User Role ပါသော Valid Token ဖြင့် Admin Endpoint ခေါ်ပါက ဘယ်အဆင့် အောင်မြင်ပြီး ဘယ်အဆင့် မအောင်မြင်သလဲ။  
၃။ Public နှင့် Protected Endpoint နှစ်ခုစလုံးကို Credential မပါဘဲ ခေါ်ပါက Handler Result တူပြီး Response ဘာကြောင့် ကွာနိုင်သလဲ။

### ၄၁.၁၁။ Chapter Summary

Scheme က Handler နှင့် Settings ကို ရွေးပေးသည်။ Handler က Credential ကို စစ်ပြီး Principal ရရှိနိုင်မနိုင် ဆုံးဖြတ်သည်။ Middleware က ထိုရလဒ်ကို Request Pipeline ထဲ အသုံးပြုနိုင်စေပြီး Authorization က Endpoint ၏ Access Rules ကို ဆက်စစ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 42 — AddAuthentication()၊ UseAuthentication() နဲ့ [Authorize]** ဖြစ်သည်။

### References

- [Microsoft Learn — Overview of ASP.NET Core Authentication (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0)

---

[ယခင်အခန်း — Chapter 40](./40-Chapter%2040.md) | [Table of Contents](./00-Tableof_Contents.md)
