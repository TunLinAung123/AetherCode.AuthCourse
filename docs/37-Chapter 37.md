## Chapter 37 — Cookie Auth နဲ့ Bearer Token Auth

### ၃၇.၁။ Chapter Introduction

Chapter 36 တွင် Password Hash သိမ်းပြီး Login တွင် Verify လုပ်ပုံ လေ့လာခဲ့သည်။ Login အောင်မြင်ပြီးနောက် Requests များကို မည်သည့် Account နှင့် ဆက်စပ်ကြောင်း သိရန် Credential လိုသည်။ Request တိုင်း Phone Number နှင့် Password ပြန်ပို့မည့်အစား Login မှ ရသော Credential ကို သုံးနိုင်သည်။ ဤအခန်းတွင် Cookie Authentication နှင့် Bearer Token Authentication ကို လေ့လာမည်။

### ၃၇.၂။ Learning Objectives

- Cookie နှင့် Bearer Authentication အလုပ်လုပ်ပုံ။
- Set-Cookie၊ Cookie နှင့် Authorization Headers တာဝန်။
- Bearer နှင့် JWT ဆက်နွယ်မှု။
- Cookie အသုံးပြုရာတွင် CSRF စဉ်းစားရသည့်အကြောင်း။
- Refresh Token Cookie နှင့် Cookie Authentication ကွာခြားချက်။

### ၃၇.၃။ Login ပြီးနောက် Credential လိုအပ်ပုံ

HTTP Request တစ်ခုချင်းသည် သီးခြားဖြစ်သည်။ Login အောင်မြင်ခဲ့ခြင်းကို နောက် Request က မိမိဘာသာ အမွေဆက်ခံခြင်း မရှိပါ။

```http
POST /api/auth/login
```

ပြီးနောက်—

```http
GET /api/users/me
```

ပို့ရာတွင် စစ်ဆေးနိုင်သော Cookie သို့မဟုတ် Token ပါမှ Identity ပြန်သတ်မှတ်နိုင်မည်။ Credential ရပြီးလည်း Authorization ဆက်စစ်ရမည်။

### ၃၇.၄။ Cookie Authentication Flow

၁။ Client က Login Information ပို့သည်။  
၂။ Server က Password စစ်သည်။  
၃။ အောင်မြင်လျှင် Authentication Cookie ထုတ်သည်။  
၄။ Browser က သိမ်းသည်။  
၅။ Cookie Rules နှင့် ကိုက်သော Requests တွင် Browser က ထည့်ပို့သည်။  
၆။ Server က စစ်ပြီး Identity သတ်မှတ်သည်။

ASP.NET Core တွင် Authentication Ticket ကို Data Protection ဖြင့် ကာကွယ်ထားသော Cookie အဖြစ် ထုတ်နိုင်သည်။ Server-side Ticket Store ပုံစံလည်း ရှိနိုင်သည်။ Cookie Auth တိုင်း Database Session Row မဖြစ်မနေရှိရမည်ဟု မယူဆပါနှင့်။

### ၃၇.၅။ Set-Cookie နှင့် Cookie

အောက်ပါ Header သည် ပုံစံရှင်းလင်းရန် ဥပမာသာဖြစ်ပြီး လက်ရှိ Project Response မဟုတ်ပါ။

```http
HTTP/1.1 200 OK
Set-Cookie: authcourse_auth=<protected-ticket>; Path=/; HttpOnly; Secure; SameSite=Lax
```

နောက် Request—

```http
GET /api/users/me HTTP/1.1
Host: api.example.com
Cookie: authcourse_auth=<protected-ticket>
```

| Header | Direction | တာဝန် |
| --- | --- | --- |
| Set-Cookie | Server → Browser | Cookie သိမ်း / ပြင်ရန် |
| Cookie | Browser → Server | သိမ်းထားသော Cookie ပို့ရန် |

Cookie တိုင်း Request တိုင်းတွင် မပါပါ။ Domain၊ Path၊ Secure၊ SameSite နှင့် Request Context တို့အပေါ် မူတည်သည်။ Cross-origin JavaScript Requests တွင် Credentials Setting ကိုလည်း စဉ်းစားရသည်။

### ၃၇.၆။ Cookie Flags

| Setting | တာဝန် |
| --- | --- |
| HttpOnly | JavaScript မှ Value တိုက်ရိုက်ဖတ်ခြင်း ကန့်သတ်သည်။ |
| Secure | HTTPS မှသာ ပို့ရန် သတ်မှတ်သည်။ |
| SameSite | Cross-site Cookie ပို့ပုံ ထိန်းသည်။ |
| Path | URL Path Scope သတ်မှတ်သည်။ |
| Expires / Max-Age | Browser Storage သက်တမ်းနှင့် ဆက်စပ်သည်။ |

HttpOnly သည် XSS အားလုံး မဖြေရှင်းပါ။ Script က Value မဖတ်နိုင်သော်လည်း Browser မှ Requests ပို့နိုင်သေးသည်။ Flags၊ CORS နှင့် CSRF ကို Chapter 82 တွင် ဆက်လုပ်မည်။

### ၃၇.၇။ Bearer Token Flow

၁။ Login Information ပို့သည်။  
၂။ Server က Password စစ်သည်။  
၃။ Access Token ထုတ်သည်။  
၄။ Client က နောက် Requests တွင် ထည့်ပို့သည်။  
၅။ Server က စစ်ပြီး Identity သတ်မှတ်သည်။

```http
Authorization: Bearer <access-token>
```

Bearer Token ကို ပိုင်ဆိုင်သူက သတ်မှတ်ထားသော Scope နှင့် သက်တမ်းအတွင်း အသုံးပြုနိုင်သည်။ Storage နှင့် Transport နှစ်နေရာလုံးတွင် ပေါက်ကြားမှုမှ ကာကွယ်ရမည်။

### ၃၇.၈။ Bearer Request ဥပမာ

အောက်ပါ Login Response သည် ဥပမာ Contract သာဖြစ်သည်။ Implementation အချိန်တွင် အတည်ပြုမည်။

```json
{
  "accessToken": "<access-token>",
  "tokenType": "Bearer",
  "expiresIn": 900
}
```

```http
GET /api/users/me HTTP/1.1
Host: api.example.com
Authorization: Bearer <access-token>
```

Browser က JSON ထဲ Token တွေ့ရုံဖြင့် Header အလိုအလျောက် မထည့်ပါ။ Client Code က ထည့်ရသည်။

### ၃၇.၉။ Bearer တိုင်း JWT မဟုတ်ပါ

| အရာ | အဓိပ္ပာယ် |
| --- | --- |
| Bearer | Credential ပိုင်ဆိုင်သူက အသုံးပြုနိုင်သောပုံစံ |
| JWT | Token Data Format |

Bearer သည် JWT သို့မဟုတ် Opaque Random Reference Token ဖြစ်နိုင်သည်။ ဤသင်ရိုးတွင် Access Token အတွက် JWT သုံးမည်။ Structure ကို Chapter 38၊ Reading နှင့် Validation ကွာခြားမှုကို Chapter 39 တွင် လေ့လာမည်။

### ၃၇.၁၀။ နှိုင်းယှဉ်ခြင်း

| အချက် | Cookie Auth | Bearer Auth |
| --- | --- | --- |
| ပုံမှန် Header | Cookie | Authorization |
| Browser Behavior | Rules အရ အလိုအလျောက် ပို့နိုင် | Client Code က Header ထည့် |
| စစ်ဆေးမှု | Cookie Handler | သက်ဆိုင်ရာ Bearer Handler |
| အသုံးများမှု | Browser Web Apps | Mobile၊ API Clients နှင့် Web Architectures |
| Browser Security | CSRF နှင့် Cookie Settings | Storage နှင့် XSS Token Leakage |
| Logout | Cookie Removal နှင့် Invalidation Design | Token Removal နှင့် Revocation Design |

Browser API တိုင်း Bearer သုံးရမည်ဟု မဆိုလိုပါ။ Server-rendered App သို့မဟုတ် Backend for Frontend တွင် Cookie Auth သုံးနိုင်သည်။

### ၃၇.၁၁။ Cookie နှင့် CSRF

Browser က Cookie ကို ပို့ပေးနိုင်သောအပြုအမူကို အလွဲသုံးစားလုပ်၍ မလိုလားသော Request ပို့စေရန် ကြိုးစားခြင်းသည် CSRF ၏ အခြေခံဖြစ်သည်။

User Login ဝင်ထားစဉ် အခြား Website က မူလ Application သို့ State-changing Request ပို့ရန် ကြိုးစားနိုင်သည်။ ခွင့်ပြုထားသော Context ဖြစ်ပါက Cookie ပါနိုင်သည်။ ထို့ကြောင့် Cookie Credential အသုံးပြုသော State-changing Operations တွင် သင့်တော်သော CSRF Protection လိုသည်။ SameSite တစ်ခုတည်းဖြင့် Architecture မစစ်ဘဲ ပြည့်စုံပြီဟု မယူဆပါနှင့်။

### ၃၇.၁၂။ Bearer တွင် အန္တရာယ်မရှိတော့ဘူးလား

Client Code က Authorization Header ထည့်ပို့ခြင်းသည် Cookie အလိုအလျောက် ပို့မှုအခြေခံ CSRF နှင့် မတူပါ။ သို့သော် JavaScript ဖတ်နိုင်သော Storage တွင် Token ရှိပါက XSS ကြောင့် ပေါက်ကြားနိုင်သည်။

Cookie တွင် CSRF၊ Bearer တွင် Storage နှင့် နှစ်မျိုးလုံးတွင် HTTPS၊ XSS Prevention၊ Credential Leakage စဉ်းစားရမည်။ Storage ကို Chapter 80 တွင် ဆက်လုပ်မည်။ ယခု localStorage ကို Default ရွေးချယ်မှု မချသေးပါ။

### ၃၇.၁၃။ CORS သည် Authentication မဟုတ်ပါ

CORS က Browser Cross-origin Responses ကို Script ဖတ်ခွင့် ထိန်းသည်။ Identity အတည်ပြုခြင်း၊ Permission စစ်ခြင်းနှင့် Non-browser Clients တားခြင်း မလုပ်ပေးပါ။ Browser Access မရသော်လည်း အခြား HTTP Client မှ Request ပို့နိုင်သည်။ Server-side Auth ဆက်လိုသည်။

### ၃၇.၁၄။ Refresh Token Cookie နှင့် Cookie Auth

| Endpoint | Credential |
| --- | --- |
| Protected API | Bearer Access Token |
| Refresh Endpoint | Refresh Token |
| Web Refresh Transport | သတ်မှတ်ထားသော HttpOnly Cookie |

Refresh Token ကို Cookie ထဲသိမ်းရုံဖြင့် API အားလုံး Cookie Authentication မဖြစ်ပါ။

```http
GET /api/users/me
Authorization: Bearer <access-token>
```

```http
POST /api/auth/refresh
Cookie: authcourse_refresh_token=<refresh-token>
```

Refresh Cookie သည် ASP.NET Core Authentication Ticket နှင့် သီးခြားဖြစ်သည်။ Refresh Endpoint က Token Hash၊ Session နှင့် Expiry စစ်ပြီး Access Token အသစ်ထုတ်မည်။ Cookie သုံးသော Endpoint ဖြစ်၍ Browser Security နှင့် CSRF သီးခြားစဉ်းစားရသည်။

### ၃၇.၁၅။ Logout

Client Credential ဖျက်ခြင်းနှင့် Server က လက်မခံတော့အောင် လုပ်ခြင်းသည် သီးခြားဖြစ်သည်။

**Cookie Auth** — Browser Cookie ဖယ်လိုက်လျှင် ထို Browser က မပို့တော့ပါ။ ခိုးထားသော Copy ကို ချက်ချင်းပယ်နိုင်မနိုင်သည် Ticket Validation၊ Store နှင့် Revocation Design အပေါ် မူတည်သည်။

**Bearer** — Client Token ဖျက်သော်လည်း အခြား Copy ရှိပါက သက်တမ်းမကုန်မီ အသုံးပြုနိုင်သေးသည်။ Server Revocation Check ရှိမရှိအပေါ်လည်း မူတည်သည်။ Session / Logout အခန်းများတွင် ဆက်ဖြေရှင်းမည်။

### ၃၇.၁၆။ လက်တွေ့လေ့ကျင့်ခြင်း — Requests ဖတ်ခြင်း

Authentication Setup မထည့်သေးဘဲ Credentials ကို ခွဲခြားမည်။

**Request A**

```http
GET /api/users/me
Cookie: authcourse_auth=<protected-ticket>
```

Cookie Handler စစ်ရန် ရည်ရွယ်သော Authentication Cookie ဖြစ်နိုင်သည်။

**Request B**

```http
GET /api/users/me
Authorization: Bearer <access-token>
```

Bearer Credential ဖြစ်သည်။ Bearer ဟူသောစာသားတစ်ခုတည်းဖြင့် JWT ဟု မဆုံးဖြတ်နိုင်ပါ။

**Request C**

```http
GET /api/users/me
X-User-Id: 42
```

Client ကြေညာထားသော User ID သာဖြစ်ပြီး Authentication အထောက်အထား မဟုတ်ပါ။

**Request D**

```http
GET /api/users/me
Cookie: theme=dark
```

Cookie ရှိသော်လည်း Authentication Cookie မဟုတ်ပါ။

### ၃၇.၁၇။ Client Code Preview

အောက်ပါ JavaScript ကို လက်ရှိ .NET Project ထဲ မထည့်ရပါ။

**Cookie Request**

```javascript
const response = await fetch(
  "https://api.example.com/api/users/me",
  {
    credentials: "include"
  }
);
```

Cookies ပို့ခွင့်ပေးသော Client Setting ဖြစ်သည်။ Browser Policy နှင့် Server CORS မှန်ရန် လိုသေးသည်။

**Bearer Request**

```javascript
const response = await fetch(
  "https://api.example.com/api/users/me",
  {
    headers: {
      Authorization: `Bearer ${accessToken}`
    }
  }
);
```

accessToken ကို Login မှ ရထားသည်ဟု ယူဆထားပြီး Storage ကို မသတ်မှတ်ထားပါ။

### ၃၇.၁၈။ .NET 10 API Behavior

Cookie Auth မအောင်မြင်တိုင်း Login Redirect ဖြစ်မည်ဟု မမှတ်ပါနှင့်။ .NET 10 တွင် ApiController ကဲ့သို့ Known API Endpoints များသည် ပုံမှန်အားဖြင့် 401 / 403 ပြန်သည်။ Web Pages တွင် Redirect ဆက်ရှိနိုင်သည်။ Cookie = Redirect၊ Bearer = Status Code ဟု အမြဲမခွဲနိုင်ပါ။

### ၃၇.၁၉။ Design Decisions နှင့် Best Practices

**Architecture အလိုက် ရွေးပါ။** Browser၊ Mobile နှင့် Server Clients ၏ Requirements ကွာသည်။

**HTTPS သုံးပါ။** နှစ်မျိုးလုံး Credential ပေါက်ကြားလျှင် Account Access ထိခိုက်နိုင်သည်။

**URL ထဲ Token မထည့်ပါနှင့်။** History နှင့် Logs တွင် ကျန်နိုင်သည်။

**Scheme ရှင်းလင်းပါ။** Cookie နှင့် Bearer နှစ်မျိုးရှိပါက Endpoint တစ်ခုစီ၏ Scheme သတ်မှတ်ပါ။ Chapter 41 တွင် ဆက်လုပ်မည်။

**Refresh နှင့် Access Credential ခွဲပါ။** Lifetime၊ Endpoint နှင့် Revocation Rules ကွာသည်။

### ၃၇.၂၀။ Common Mistakes

| အမှား | ပြင်ဆင်ရန် |
| --- | --- |
| Cookie ပါလျှင် Login ဝင်ထားဟု ယူဆ | Authentication Cookie Validate လုပ်ပါ။ |
| Bearer တိုင်း JWT ဟု ယူဆ | Usage နှင့် Format ခွဲပါ။ |
| JSON Token ကို Browser အလိုအလျောက် ပို့မည်ဟု ယူဆ | Client Header ထည့်ပါ။ |
| HttpOnly ဖြင့် XSS အားလုံးဖြေရှင်းဟု ယူဆ | XSS Prevention ဆက်လိုသည်။ |
| CORS ကို Access Control ဟု ယူဆ | Auth ဆက်လိုသည်။ |
| Refresh Cookie ဖြင့် အားလုံး Cookie Auth ဟု ယူဆ | Endpoint Credential ကြည့်ပါ။ |
| Logout ဖြင့် Copies အားလုံးပျက်ဟု ယူဆ | Expiry / Revocation စဉ်းစားပါ။ |

### ၃၇.၂၁။ Exercises

**Exercise 1** — Set-Cookie၊ Cookie နှင့် Authorization: Bearer တို့၏ Direction နှင့် တာဝန် ရှင်းပြပါ။

**Exercise 2** — Protected API တွင် Bearer၊ Refresh တွင် HttpOnly Cookie သုံးပါက Cookie Auth တစ်မျိုးတည်းဟု ပြောနိုင်သလား။ Refresh Security ကို ဘာကြောင့် ဆက်စဉ်းစားရသလဲ။

**Exercise 3** — Client Token ဖျက်ပြီးနောက် ခိုးထားသော Copy ကို Server က ချက်ချင်းငြင်းမည်ဟု ဘာကြောင့် မအာမခံနိုင်သလဲ။

### ၃၇.၂၂။ Chapter Summary

Cookie Auth တွင် Browser Rules အရ Credential ပို့နိုင်သည်။ ပုံမှန် Bearer Flow တွင် Client က Authorization Header ထည့်သည်။ JWT သည် Format ဖြစ်ပြီး Bearer သည် အသုံးပြုပုံဖြစ်သည်။ Refresh Cookie နှင့် Authentication Ticket သည်လည်း သီးခြားဖြစ်သည်။

HTTP နှင့် JavaScript သည် Concept Previews ဖြစ်ပြီး Running Authentication Implementation အဖြစ် မစမ်းသပ်ထားပါ။

နောက်သင်ခန်းစာမှာ **Chapter 38 — JWT Header၊ Payload၊ Signature** ဖြစ်သည်။

### References

- [Cookie Authentication — .NET 10](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-10.0)
- [API Endpoint Authentication Behavior](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/api-endpoint-auth?view=aspnetcore-10.0)
- [CSRF Protection](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0)
- [RFC 6750 — Bearer Token Usage](https://www.rfc-editor.org/rfc/rfc6750)

---

[ယခင်အခန်း — Chapter 36](./36-Chapter%2036.md) | [Table of Contents](./00-Tableof_Contents.md)
