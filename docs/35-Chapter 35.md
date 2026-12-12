## Chapter 35 — Authentication နဲ့ Authorization ကွာခြားချက်

### ၃၅.၁။ Chapter Introduction

ယခင်အခန်းများတွင် Request Validation၊ Exception Handling၊ Configuration နှင့် User CRUD တို့ကို တည်ဆောက်ခဲ့သည်။ Application သည် Request ကို လက်ခံပြီး Database မှ Data ကို ဖတ်ခြင်း၊ ပြင်ဆင်ခြင်းတို့ လုပ်နိုင်လာပြီ။

ယခုအဆင့်တွင် မေးခွန်းနှစ်ခုကို ဖြေရှင်းရန် လိုလာသည်။

၁။ **Request ပို့လာသူက မည်သူဖြစ်သလဲ။**  
၂။ **ထိုသူကို ယခုလုပ်ဆောင်မှုအတွက် ခွင့်ပြုထားသလား။**

ပထမမေးခွန်းကို Authentication က ဖြေရှင်းပြီး ဒုတိယမေးခွန်းကို Authorization က ဖြေရှင်းသည်။ Login အောင်မြင်ခြင်းတစ်ခုတည်းဖြင့် Data အားလုံးကို ကြည့်ခွင့်၊ ပြင်ခွင့် ရသွားခြင်း မဟုတ်ပါ။

### ၃၅.၂။ Learning Objectives

- Authentication နှင့် Authorization ကွာခြားချက်ကို ရှင်းပြနိုင်ခြင်း။
- Login နှင့် နောက်ဆက်တွဲ API Requests ဆက်နွယ်မှုကို နားလည်ခြင်း။
- Identity၊ Role၊ Permission နှင့် Ownership တို့ကို ခွဲခြားခြင်း။
- Client ပေးပို့သော User ID ကို တိုက်ရိုက်မယုံကြည်သင့်သည့် အကြောင်းရင်းကို နားလည်ခြင်း။
- Endpoint တစ်ခုအတွက် Access Rules သတ်မှတ်ခြင်း။
- Authentication Setup ရှိရုံဖြင့် Endpoints အားလုံး Protected မဖြစ်ကြောင်း နားလည်ခြင်း။

### ၃၅.၃။ Authentication ဆိုတာ ဘာလဲ

Authentication သည် Request နှင့် ဆက်စပ်နေသော Identity ကို စစ်ဆေးအတည်ပြုသည့် လုပ်ငန်းစဉ်ဖြစ်သည်။

ဥပမာ Login Password စစ်ဆေးခြင်း၊ Authentication Cookie စစ်ဆေးခြင်းနှင့် Bearer Token Validate လုပ်ခြင်းတို့ ဖြစ်သည်။ ASP.NET Core တွင် Authentication မှ ရရှိသော Identity ကို Authorization ဆုံးဖြတ်ချက်အတွက် အသုံးပြုသည်။

```http
POST /api/auth/login
Content-Type: application/json

{
  "phoneNumber": "+959123456789",
  "password": "example-password"
}
```

Server က စစ်ဆေးရမည့် မေးခွန်းမှာ ဤ Login Information ကို အသုံးပြုသူသည် သက်ဆိုင်ရာ Account အတွက် မှန်ကန်သော အထောက်အထား ပေးနိုင်သလား ဖြစ်သည်။

Account ရှိကြောင်း တွေ့ရုံဖြင့် မလုံလောက်ပါ။ Password မှန်ကြောင်းပါ စစ်ဆေးရမည်။ Password သိမ်းဆည်းခြင်းနှင့် စစ်ဆေးခြင်းကို Chapter 36 တွင် ဆက်လေ့လာမည်။

### ၃၅.၄။ Authorization ဆိုတာ ဘာလဲ

Authorization သည် Request တစ်ခုကို ခွင့်ပြုမပြု ဆုံးဖြတ်သည့် လုပ်ငန်းစဉ်ဖြစ်သည်။ Role၊ Permission၊ Resource ပိုင်ရှင်၊ Account Status နှင့် Business Rules တို့ကို အသုံးပြုနိုင်သည်။

ASP.NET Core Authorization တွင် Role နှင့် Policy များအပြင် User နှင့် Resource အချက်အလက်တို့ကို အခြေခံ၍လည်း ဆုံးဖြတ်နိုင်သည်။

```http
DELETE /api/users/42
Authorization: Bearer <access-token>
```

Token မှန်ကြောင်း စစ်ဆေးပြီးနောက် မေးခွန်းတစ်ခု ကျန်သေးသည်။

> ဤ Request ပို့သူကို User 42 အား ဖျက်ခွင့် ပေးထားသလား။

Authentication နှင့် Authorization အောင်မြင်မှုကို သီးခြားစစ်ရမည်။

### ၃၅.၅။ နှစ်ခုကို နှိုင်းယှဉ်ခြင်း

| အချက် | Authentication | Authorization |
| --- | --- | --- |
| မေးခွန်း | Request ပို့သူက မည်သူလဲ။ | ယခုလုပ်ဆောင်မှုကို ခွင့်ပြုထားသလား။ |
| အချက်အလက် | Password၊ Cookie၊ Token | Identity၊ Role၊ Permission၊ Resource နှင့် Rules |
| ရလဒ် | Identity ကို အတည်ပြုနိုင် / မပြုနိုင် | Access ခွင့်ပြု / ငြင်းပယ် |
| ဥပမာ | Token Validate လုပ်ခြင်း | Admin Role ရှိမရှိ စစ်ခြင်း |

ရုံးဝန်ထမ်းကတ်ကို စစ်ပြီး မည်သူဖြစ်ကြောင်း အတည်ပြုခြင်းသည် Authentication နှင့် ဆင်တူသည်။ ထိုဝန်ထမ်းကို Server Room ဝင်ခွင့် ပေးထားသလား စစ်ခြင်းသည် Authorization နှင့် ဆင်တူသည်။

### ၃၅.၆။ Login သည် ပထမအဆင့်သာ ဖြစ်သည်

Login အောင်မြင်ပြီးနောက် Client က Requests များ ဆက်ပို့မည်။

```http
GET /api/users/me
Authorization: Bearer <access-token>
```

Bearer Token Flow တွင် Server က Request ပါ Token ကို Validate လုပ်ပြီး Identity သတ်မှတ်သည်။ ထို့နောက် Endpoint ၏ Access Rules ကို စစ်ဆေးသည်။

ယခင်တစ်ကြိမ် Login ဝင်ခဲ့ဖူးကြောင်း Client က ပြောရုံဖြင့် မလုံလောက်ပါ။ Request အသစ်တွင် Server က စစ်ဆေးနိုင်သည့် အထောက်အထား ပါရမည်။ Login Response ရခြင်းနှင့် နောက် Request ကို ခွင့်ပြုခြင်းသည် သီးခြားအဆင့်များဖြစ်သည်။

### ၃၅.၇။ Identity၊ Role၊ Permission နှင့် Ownership

| ဝေါဟာရ | အဓိပ္ပာယ် | ဥပမာ |
| --- | --- | --- |
| Identity | Request နှင့် ဆက်စပ်သော Account အချက်အလက် | User ID 42 |
| Role | User ကို သတ်မှတ်ထားသော အုပ်စု | Admin၊ Staff၊ User |
| Permission | လုပ်ဆောင်ခွင့်တစ်ခု | users.read၊ users.suspend |
| Ownership | Resource နှင့် User ပိုင်ဆိုင်မှုဆက်နွယ်ချက် | Profile 42 သည် User 42 ၏ Profile ဖြစ်ခြင်း |

User Role ရှိသူသည် ကိုယ့် Profile ကို ပြင်ခွင့်ရှိသော်လည်း အခြားသူ၏ Profile ကို ပြင်ခွင့် မရှိနိုင်ပါ။ Role တူရုံဖြင့် Resources အားလုံးကို Access မရပါ။

### ၃၅.၈။ Client ပေးသော User ID ကို မယုံကြည်သင့်သည့်အကြောင်း

```http
PUT /api/users/42
Content-Type: application/json

{
  "displayName": "Updated Name"
}
```

URL ထဲရှိ 42 သည် ပြင်လိုသော Resource ID ဖြစ်ပြီး Caller သည် User 42 ဖြစ်ကြောင်း မသက်သေပြပါ။ Client က URL ကို /api/users/43 ဟု ပြောင်းနိုင်သည်။

| အချက် | ရရှိသည့်နေရာ |
| --- | --- |
| Caller User ID | Server က Validate လုပ်ထားသော Identity |
| ပြင်လိုသည့် User ID | Route Parameter |

Ownership စစ်ရာတွင် နှစ်ခုကို နှိုင်းယှဉ်ပြီး Admin Override ကဲ့သို့ Rules ကို သီးခြားသတ်မှတ်မည်။

အောက်ပါ Client Headers ကိုလည်း အထောက်အထားအဖြစ် တိုက်ရိုက်မယူရပါ။

```http
X-User-Id: 42
X-Role: Admin
```

Client က စာသားပြောင်းပို့နိုင်သောကြောင့် ဖြစ်သည်။

### ၃၅.၉။ Request Flow

```mermaid
flowchart TD
    A["Protected API Request"] --> B{"Identity ကို အတည်ပြုနိုင်သလား"}
    B -->|"မရ"| C["Authentication Challenge"]
    B -->|"ရ"| D{"Access Rule ပြည့်စုံသလား"}
    D -->|"မပြည့်စုံ"| E["Access ငြင်းပယ်"]
    D -->|"ပြည့်စုံ"| F["လုပ်ဆောင်မှု ဆက်လုပ်"]
```

Bearer Token API တွင် Authentication မအောင်မြင်လျှင် ပုံမှန်အားဖြင့် 401 Unauthorized၊ Authentication အောင်မြင်ပြီး Access Rule မပြည့်စုံလျှင် 403 Forbidden ပြန်သည်။

Challenge နှင့် Forbid Behavior သည် Authentication Scheme နှင့် ဆက်စပ်သည်။ Chapter 43 တွင် အသေးစိတ် လေ့လာမည်။ Resource ရှိမရှိ မဖော်ပြလို၍ 404 ရွေးချယ်ခြင်းကဲ့သို့ Design Decisions များလည်း ရှိနိုင်သည်။

### ၃၅.၁၀။ လက်တွေ့လေ့ကျင့်ခြင်း — Access Rules

ယခုအခန်းတွင် JWT Configuration မထည့်သေးပါ။ Implementation မစမီ Endpoint တစ်ခုကို မည်သူသုံးနိုင်မည်ကို သတ်မှတ်မည်။ အောက်ပါဇယားသည် ဥပမာဖြစ်ပြီး Endpoints အားလုံး ရေးပြီးဖြစ်ကြောင်း မဆိုလိုပါ။

| Endpoint | Access Rule |
| --- | --- |
| POST /api/auth/login | Login မဝင်ရသေးသူလည်း သုံးနိုင်သည်။ |
| GET /api/users/me | Authentication အောင်မြင်ထားသူသာ သုံးနိုင်သည်။ |
| GET /api/admin/users | Admin သာ သုံးနိုင်သည်။ |
| PUT /api/users/{id} | Owner သို့မဟုတ် သတ်မှတ်ထားသော Admin ခွင့်ပြုချက်ရှိသူသာ သုံးနိုင်သည်။ |

Endpoint တစ်ခုစီအတွက် မေးပါ။

၁။ Anonymous Request လက်ခံမလား။  
၂။ Authentication လိုသလား။  
၃။ Role သို့မဟုတ် Permission လိုသလား။  
၄။ Ownership စစ်ရမလား။  
၅။ Account Status ကဲ့သို့ အခြား Rule ရှိသလား။

ကြိုတင်သတ်မှတ်ခြင်းက Controller တွင် လိုရာလိုရာ Conditions ထည့်သွားခြင်းကို လျော့စေသည်။

### ၃၅.၁၁။ ASP.NET Core Code Preview

အောက်ပါ Code သည် Concept Preview ဖြစ်သည်။ **လက်ရှိ Project ထဲ ယခုအတိုင်း မထည့်သေးပါနှင့်။** Scheme၊ Services နှင့် Middleware Configuration ကို နောက်အခန်းများတွင် တည်ဆောက်မည်။

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/access-example")]
public sealed class AccessExampleController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok(new
        {
            message = "Public endpoint"
        });
    }

    [Authorize]
    [HttpGet("member")]
    public IActionResult Member()
    {
        return Ok(new
        {
            message = "Authenticated users only"
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult Admin()
    {
        return Ok(new
        {
            message = "Admins only"
        });
    }
}
```

**[AllowAnonymous]** သည် Endpoint အတွက် Authorization Requirement ကို ကျော်ခွင့်ပြုသည်။ Public Endpoint ဖြစ်သော်လည်း Validation၊ Rate Limiting နှင့် Abuse Protection လိုအပ်နိုင်သည်။

**[Authorize]** သည် ပုံမှန် Configuration တွင် Authenticated User ကို လိုအပ်စေသည်။ Requirements သည် Default Authorization Policy နှင့် ဆက်စပ်သည်။

**[Authorize(Roles = "Admin")]** သည် Admin Role ပါသော Identity ကို လိုအပ်စေသည်။ Attribute က Database Role ကို မိမိဘာသာ သွားဖတ်ပေးမည်ဟု မယူဆပါနှင့်။ Identity ထဲ Role ရရှိပုံသည် Authentication Setup နှင့် ဆက်စပ်သည်။

### ၃၅.၁၂။ Authentication Setup ရှိရုံဖြင့် မလုံလောက်ခြင်း

Authentication Services နှင့် Middleware ထည့်ရုံဖြင့် Endpoints အားလုံး အလိုအလျောက် Protected မဖြစ်ပါ။ Authorization Metadata သို့မဟုတ် Application-wide Policy ကို သတ်မှတ်ရမည်။

အထောက်အထားကို စစ်နိုင်သော Authentication Setup ရှိမရှိနှင့် Endpoint Access Rule ရှိမရှိကို သီးခြားစဉ်းစားပါ။ Setup အပြည့်အစုံကို Chapter 41 နှင့် 42 တွင် ဆက်လုပ်မည်။

### ၃၅.၁၃။ လက်ရှိ Demo Controller နှင့် ဆက်စပ်ခြင်း

Chapter 34 Controller တွင် အောက်ပါ Check ရှိသည်။

```csharp
if (!environment.IsDevelopment())
{
    return TypedResults.NotFound();
}
```

ဤ Check သည် Environment အလိုက် Demo Endpoint ကို ထိန်းချုပ်ခြင်းဖြစ်ပြီး Caller သို့မဟုတ် Admin ဖြစ်မဖြစ် မစစ်ပါ။

| စစ်ဆေးမှု | မေးခွန်း |
| --- | --- |
| IsDevelopment() | Development Environment တွင် Run နေသလား။ |
| Authentication | Request Identity ကို အတည်ပြုနိုင်သလား။ |
| Authorization | ထို Identity ကို လုပ်ဆောင်ခွင့်ပေးထားသလား။ |

Demo ကို Production User Management အဖြစ် ပြောင်းသုံးမည်ဆိုပါက Access Rules ထပ်တည်ဆောက်ရမည်။

### ၃၅.၁၄။ Design Decisions နှင့် Best Practices

**Access Rule ကို Server တွင် စစ်ပါ။** Frontend Button ဖျောက်ခြင်းက User Experience ကို ကူညီသော်လည်း Client က Request တိုက်ရိုက်ပို့နိုင်သည်။

**Current User ကို Validated Identity မှ ရယူပါ။** Request Body ပါ userId ကို Caller Identity ဟု မယူဆပါနှင့်။

**လိုအပ်သော ခွင့်ပြုချက်သာ ပေးပါ။** Login ဝင်ထားသူတိုင်းကို Administrative Operations မပေးသင့်ပါ။

**Resource အလိုက် စစ်ပါ။** Profile ပြင်ခွင့်အပြင် မည်သည့် Profile ကို ပြင်နိုင်သလဲဆိုသော Ownership Rule လိုသည်။

**တူညီသော Rules စုစည်းပါ။** နောင် Policies နှင့် Application Logic တွင် တစ်သမတ်တည်း စီမံမည်။

### ၃၅.၁၅။ Common Mistakes

| အမှား | ပြင်ဆင်ရန် |
| --- | --- |
| Login ဝင်လျှင် အားလုံးလုပ်ခွင့်ရှိဟု ယူဆခြင်း | Operation တစ်ခုစီ၏ Rule စစ်ပါ။ |
| URL ID ကို Caller ID ဟု ယူဆခြင်း | Route ID နှင့် Identity ခွဲပါ။ |
| Client ပေးသော Role ယုံကြည်ခြင်း | Validated Identity သုံးပါ။ |
| Button ဖျောက်ရုံဖြင့် လုံခြုံဟု ယူဆခြင်း | Backend Authorization ထည့်ပါ။ |
| Environment Check ကို Authentication ဟု ယူဆခြင်း | Environment နှင့် Identity ခွဲပါ။ |
| Authentication Setup ဖြင့် အားလုံး Protected ဟု ယူဆခြင်း | Authorization Requirements သတ်မှတ်ပါ။ |
| Token ဖတ်ရုံဖြင့် ယုံကြည်ခြင်း | Validation ပြီးမှ Identity အဖြစ်သုံးပါ။ |

### ၃၅.၁၆။ Exercises

**Exercise 1 — ခွဲခြားပါ**

Password စစ်ခြင်း၊ Token Validate လုပ်ခြင်း၊ Admin Role စစ်ခြင်းနှင့် Profile Ownership စစ်ခြင်းတို့သည် Authentication သို့မဟုတ် Authorization မည်သည့်အမျိုးအစားဖြစ်သလဲ။

**Exercise 2 — Access Rules ရေးပါ**

ကိုယ့် Profile ကြည့်ခြင်း၊ User List အားလုံးကြည့်ခြင်း၊ ကိုယ့် Display Name ပြောင်းခြင်းနှင့် အခြား Account ကို Suspend လုပ်ခြင်းတို့အတွက် Rules ရေးပါ။

**Exercise 3 — Request သုံးသပ်ပါ**

```http
PUT /api/users/43
Authorization: Bearer <valid-token-for-user-42>
```

Authentication အောင်မြင်နိုင်သလား။ User 43 ကို ပြင်ခွင့် အလိုအလျောက် ရသလား။ ဘာထပ်စစ်ရမလဲ။

Token မှန်လျှင် Authentication အောင်မြင်နိုင်သော်လည်း Ownership သို့မဟုတ် Administrative Permission ဆက်စစ်ရမည်။

### ၃၅.၁၇။ Chapter Summary

Authentication သည် Identity ကို အတည်ပြုသည်။ Authorization သည် လုပ်ဆောင်ခွင့်ကို ဆုံးဖြတ်သည်။ Login အောင်မြင်ရုံဖြင့် Resources အားလုံးကို Access မရပါ။ Role၊ Permission၊ Ownership နှင့် အခြား Rules ကို Server တွင် စစ်ရမည်။

Controller Code သည် Concept Preview ဖြစ်ပြီး လက်ရှိ Project တွင် Build / Run စမ်းသပ်ထားခြင်း မရှိသေးပါ။ Authentication Configuration ကို နောက်အခန်းများတွင် အဆင့်ဆင့် တည်ဆောက်မည်။

နောက်သင်ခန်းစာမှာ **Chapter 36 — Password Hashing၊ Salt နဲ့ BCrypt** ဖြစ်သည်။

### References

- [Authentication Overview — .NET 10](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/?view=aspnetcore-10.0)
- [Authorization Introduction — .NET 10](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction?view=aspnetcore-10.0)

---

[ယခင်သင်ခန်းစာ — Docker Lab 02](./35-02-DockerLab%2002.md) | [Table of Contents](./00-Tableof_Contents.md)
