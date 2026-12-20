## Chapter 43 — `401 Unauthorized` နဲ့ `403 Forbidden`

### ၄၃.၁။ Chapter Introduction

Chapter 42 တွင် Token မပါဘဲ Protected Endpoint ခေါ်လျှင် 401 ရပြီး Valid JWT ပါလျှင် 200 ရပုံကို လေ့လာခဲ့သည်။ ယခု Endpoint တစ်ခုတွင် သီးခြား Permission တောင်းပြီး Request သုံးမျိုးကို နှိုင်းယှဉ်မည်။

| Status | Bearer API တွင် ဖြစ်ပုံ | Client က လုပ်ဆောင်ရန် |
| --- | --- | --- |
| 401 Unauthorized | လက်ခံနိုင်သော Credential မရရှိပါ။ | Credential စစ်ပါ။ သက်တမ်းကုန်လျှင် သတ်မှတ်ထားသော Refresh သို့မဟုတ် Login Flow သုံးပါ။ |
| 403 Forbidden | ဤ Lab တွင် Authentication အောင်ပြီး Endpoint Permission မပြည့်ပါ။ | လုပ်ဆောင်ခွင့်မရှိကြောင်း ပြပါ။ |

HTTP 403 သည် Server က Request ကို နားလည်ပြီး ဆောင်ရွက်ရန် ငြင်းပယ်ခြင်းကို ဖော်ပြသည်။ ဤ Lab တွင် Bearer Authentication အောင်ပြီး Authorization Rule မပြည့်သည့် အခြေအနေကို စမ်းမည်။

### ၄၃.၂။ Permission Policy သတ်မှတ်ခြင်း

Chapter 42 မှ labs/JwtBearerDemo Project ကို ဆက်သုံးပါ။ Program.cs ရှိ builder.Services.AddAuthorization(); ကို အောက်ပါအတိုင်း ပြောင်းပါ။

```csharp
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ReadReports", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("permission", "reports.read");
    });
});
```

ReadReports က Authenticated Principal နှင့် permission=reports.read Claim ကို တောင်းသည်။ Chapter 42 ရှိ MapInboundClaims = false ကို ဆက်သုံးမည်။

### ၄၃.၃။ Protected Action ထည့်ခြင်း

Controllers/AccessController.cs ထဲရှိ AccessController အတွင်း ထည့်ပါ။

```csharp
[Authorize(Policy = "ReadReports")]
[HttpGet("reports")]
public IActionResult Reports()
{
    return Ok(new
    {
        message = "Reports access granted"
    });
}
```

Route က GET /api/access/reports ဖြစ်သည်။ Policy ပြည့်မှ Action ဆီ ရောက်မည်။ Authorization က ရလဒ်အလိုက် Bearer Handler ကို Challenge သို့မဟုတ် Forbid ခေါ်ပေးသည်။

### ၄၃.၄။ Test Token နှစ်ခု ထုတ်ခြင်း

JwtBearerDemo.csproj ရှိသော Folder မှ PowerShell တွင် Run ပါ။

```powershell
$memberToken = dotnet user-jwts create --name DemoMember --audience jwt-bearer-demo --valid-for 15m --output token

$readerToken = dotnet user-jwts create --name DemoReader --audience jwt-bearer-demo --claim "permission=reports.read" --valid-for 15m --output token
```

နှစ်ခုလုံး Audience တူပြီး ဒုတိယ Token တွင်သာ reports.read ပါသည်။ --output token ဖြင့် JWT ကို Variable ထဲ တိုက်ရိုက်ယူသည်။ --claim သည် name=value ပုံစံ လက်ခံသည်။

အခြား PowerShell Window မှ API ပြန်စပါ။

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --no-launch-profile --urls https://localhost:7242
```

### ၄၃.၅။ Request သုံးမျိုးစမ်းခြင်း

Token Variables ရှိသော PowerShell Window မှ Run ပါ။

```powershell
$reportsUrl = 'https://localhost:7242/api/access/reports'

curl.exe -i $reportsUrl
curl.exe -i -H "Authorization: Bearer $memberToken" $reportsUrl
curl.exe -i -H "Authorization: Bearer $readerToken" $reportsUrl

Remove-Variable memberToken, readerToken
```

| Request | Authentication | Authorization | မျှော်မှန်းရလဒ် |
| --- | --- | --- | --- |
| Token မပါ | Principal မရ | Challenge | 401 Unauthorized |
| memberToken | အောင်မြင် | reports.read မရှိ၍ Forbid | 403 Forbidden |
| readerToken | အောင်မြင် | reports.read ရှိ၍ ခွင့်ပြု | 200 OK |

401 Response တွင် WWW-Authenticate: Bearer Header ကို ကြည့်ပါ။ ထို Header က သက်ဆိုင်ရာ Authentication Scheme ကို ဖော်ပြသည်။

### ၄၃.၆။ Debug လုပ်ခြင်း

Reports Action ထဲ Breakpoint ထားပါ။ 401 နှင့် 403 တွင် Action ဆီ မရောက်သင့်ဘဲ 200 ရသော Request တွင် Breakpoint ထိသင့်သည်။

- 401 တွင် Header၊ Lifetime၊ Issuer နှင့် Audience စစ်ပါ။
- 403 တွင် Policy နှင့် Validated Principal ရှိ Claim Type / Value စစ်ပါ။
- HTTPS Error တွင် API Port နှင့် Development Certificate ကို စစ်ပါ။

Response ကို စစ်ရာတွင် Status Code နှင့် Body ကို သီးခြားကြည့်ပါ။ Error Body သည် API Configuration အလိုက် ကွာနိုင်သည်။

### ၄၃.၇။ Exercises

၁။ Member Token ကို /api/access/member နှင့် /api/access/reports နှစ်ခုစလုံးမှာ စမ်းပြီး 200 နှင့် 403 ရနိုင်ပုံကို ရှင်းပြပါ။  
၂။ permission=reports.write ပါသော Test Token ဖြင့် Reports Policy ကို စမ်းပါ။  
၃။ reports.read ပါသော သက်တမ်းတို Token ကို မကုန်မီနှင့် ကုန်ပြီးနောက် ခေါ်၍ ရလဒ်နှိုင်းယှဉ်ပါ။

### ၄၃.၈။ Chapter Summary

401 မှာ Credential နှင့် Validation ကို စစ်ပါ။ ဤ Lab ၏ 403 မှာ Principal ရှိပြီးဖြစ်သဖြင့် Policy နှင့် Claims ကို ဆက်စစ်ပါ။

Commands နှင့် HTTP Results ကို ဤနေရာတွင် Run မစမ်းသပ်ရသေးပါ။ ဇယားသည် Local Lab အတွက် မျှော်မှန်းရလဒ်များ ဖြစ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 44 — Users Table နဲ့ Account Rules သတ်မှတ်ခြင်း** ဖြစ်သည်။

### References

- [RFC 6750 — Bearer Token Usage](https://www.rfc-editor.org/rfc/rfc6750)
- [Microsoft Learn — Claims-based Authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/claims?view=aspnetcore-10.0)
- [Microsoft Learn — dotnet user-jwts](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn?view=aspnetcore-10.0)

---

[ယခင်အခန်း — Chapter 42](./42-Chapter%2042.md) | [Table of Contents](./00-Tableof_Contents.md)
