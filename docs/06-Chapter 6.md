## သင်ခန်းစာ ၆ — Controllers၊ Routing၊ Model Binding နဲ့ DTOs

ဒီအခန်းမှာ **URL နဲ့ JSON ထဲက Data ကို C# Method Parameters နဲ့ Objects အဖြစ် ဘယ်လိုလက်ခံမလဲ** ဆိုတာ သင်မယ်။

အရင်အခန်းက `StatusController` ကို ဆက်ထားပြီး လေ့ကျင့်ဖို့ `BindingDemoController` အသစ်ထည့်မယ်။

### ၁။ Request က Controller ဆီ ဘယ်လိုရောက်လာလဲ

ဒီ Request ကို ကြည့်ပါ—

```http
GET /api/binding-demo/users/15?page=2
```

အလုပ်လုပ်ပုံက—

1. **Routing** က Method နဲ့ Path ကိုကြည့်ပြီး Endpoint ရွေးတယ်။
2. **Model Binding** က Route၊ Query စတဲ့နေရာတွေက Data ကို C# Types အဖြစ် ပြောင်းတယ်။
3. **Validation** က လက်ခံထားတဲ့ Data ကို သတ်မှတ်ထားတဲ့ Rules နဲ့ စစ်တယ်။
4. အောင်မြင်ရင် **Controller Action** ကို ခေါ်တယ်။
5. Action ရဲ့ Result ကို HTTP Response အဖြစ် ပြန်ပို့တယ်။

Routing နဲ့ Binding က မတူပါဘူး—

> **Routing က ဘယ် Method ကို ခေါ်မလဲ ရွေးတယ်။ Binding က အဲဒီ Method ဆီ ဘာတန်ဖိုးတွေ ပေးမလဲ လုပ်ပေးတယ်။**

JSON Body ကိုတော့ Input Formatter က Deserialize လုပ်ပြီး Object အဖြစ် ပြောင်းပေးပါတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding?view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၂။ Controller နဲ့ Action

```csharp
[ApiController]
[Route("api/binding-demo")]
public sealed class BindingDemoController : ControllerBase
{
    [HttpGet("hello")]
    public IActionResult Hello()
    {
        return Ok(new
        {
            Message = "Hello"
        });
    }
}
```

ဒီမှာ—

| အရာ              | ဥပမာ                    | တာဝန်                           |
| ---------------- | ----------------------- | ------------------------------- |
| Controller       | `BindingDemoController` | ဆက်နွယ်တဲ့ Endpoints စုထားခြင်း |
| Action           | `Hello()`               | Request တစ်ခုကို ကိုင်တွယ်ခြင်း |
| Controller Route | `api/binding-demo`      | Base Route                      |
| Action Route     | `hello`                 | ထပ်ဆက်မယ့် Route                |
| HTTP Method      | `[HttpGet]`             | GET လက်ခံခြင်း                  |

Endpoint အပြည့်အစုံ—

```http
GET /api/binding-demo/hello
```

**Action Method အမည်ကို ပြောင်းရုံနဲ့ ဒီ Route မပြောင်းပါဘူး။** ဒီဥပမာမှာ Route ကို Attributes တွေနဲ့ သတ်မှတ်ထားလို့ပါ။

### ၃။ Model Binding Sources

Request ထဲက Data ကို ဘယ်နေရာက ယူမလဲ Attributes နဲ့ ရှင်းလင်းစွာ သတ်မှတ်နိုင်တယ်။

| Attribute        | Data ရယူမယ့်နေရာ              |
| ---------------- | ----------------------------- |
| `[FromRoute]`    | URL Path ထဲက Route Value      |
| `[FromQuery]`    | Query String                  |
| `[FromBody]`     | Request Body                  |
| `[FromHeader]`   | Request Header                |
| `[FromForm]`     | Form Data                     |
| `[FromServices]` | Dependency Injection Services |

`[ApiController]` သုံးထားရင် Framework က Binding Source အချို့ကို ခန့်မှန်းပေးနိုင်တယ်။ ဒီအခန်းမှာတော့ **ဘယ်ကယူတာလဲ မြင်သာအောင် Explicit Attributes ရေးမယ်။** [Microsoft Learn](https://learn.microsoft.com/is-is/aspnet/core/web-api/?view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၄။ `[FromRoute]` — Path ထဲက Data

```csharp
[HttpGet("users/{id:long}")]
public IActionResult GetUser([FromRoute] long id)
{
    return Ok(new
    {
        UserId = id
    });
}
```

ဒီ Request ပို့ရင်—

```http
GET /api/binding-demo/users/15
```

Action ထဲမှာ—

```csharp
id == 15
```

ဖြစ်မယ်။

`{id:long}` ထဲက—

- `id` က Route Parameter အမည်။
- `long` က Route Constraint ဖြစ်တယ်။

ဒီ Request—

```http
GET /api/binding-demo/users/abc
```

က `long` Constraint နဲ့ မကိုက်လို့ အခြား Route မရှိရင် `404` ရမယ်။

Constraint မပါတဲ့—

```csharp
[HttpGet("users/{id}")]
```

မှာ `[FromRoute] long id` ကို ဆက်သုံးရင် `abc` ကို `long` အဖြစ် ပြောင်းမရတာကြောင့် `[ApiController]` က `400` ပြန်နိုင်တယ်။

**Route Constraint က Business Validation မဟုတ်ပါဘူး။** `long` ဖြစ်တယ်ဆိုတာနဲ့ ID က Positive ဖြစ်တယ်၊ User တကယ်ရှိတယ်လို့ မဆိုနိုင်ပါဘူး။ Constraints ကို Routes ခွဲခြားဖို့ သုံးပြီး Input Rules ကို Validation နဲ့ စစ်ရမယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?preserve-view=true&view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၅။ `[FromQuery]` — Query String ထဲက Data

```csharp
[HttpGet("search")]
public IActionResult Search(
    [FromQuery] string? search,
    [FromQuery] int page = 1)
{
    return Ok(new
    {
        Search = search,
        Page = page
    });
}
```

Request—

```http
GET /api/binding-demo/search?search=aung&page=2
```

ရလာမယ့်တန်ဖိုး—

```text
search = "aung"
page   = 2
```

`page` မပို့ရင်—

```http
GET /api/binding-demo/search
```

Default `1` ရမယ်။ `search` က Optional ဖြစ်လို့ `null` ရနိုင်တယ်။

ဒီလို ပို့ရင်—

```http
GET /api/binding-demo/search?page=abc
```

`abc` ကို `int` ပြောင်းမရလို့ `400` ရမယ်။

ဒါပေမယ့်—

```http
GET /api/binding-demo/search?page=-5
```

မှာ `-5` က `int` အဖြစ် ပြောင်းလို့ရတယ်။ **Type ပြောင်းလို့ရခြင်းနဲ့ လုပ်ငန်းအတွက် မှန်ကန်ခြင်းက မတူပါဘူး။** Page Positive ဖြစ်မဖြစ်ကို ထပ်စစ်ရမယ်။

### ၆။ DTO ဆိုတာဘာလဲ

**DTO — Data Transfer Object ဆိုတာ အချက်အလက်ပေးပို့လက်ခံဖို့ သတ်မှတ်ထားတဲ့ Object ပါ။**

API မှာ အဓိက နှစ်မျိုးသုံးမယ်—

| DTO          | ရည်ရွယ်ချက်          |
| ------------ | -------------------- |
| Request DTO  | Client ပို့မယ့် Data |
| Response DTO | API ပြန်ပေးမယ့် Data |

ဥပမာ Profile ပြင်ဖို့ Client က—

```json
{
  "displayName": "Tun Lin Aung"
}
```

ပို့မယ်။

Request DTO—

```csharp
public sealed class UpdateProfileRequest
{
    public string DisplayName { get; init; } = "";
}
```

Response DTO—

```csharp
public sealed class ProfileResponse
{
    public long UserId { get; init; }
    public string DisplayName { get; init; } = "";
}
```

Request နဲ့ Response က Fields တူဖို့ မလိုပါဘူး။

### ၇။ Database Model ကို တိုက်ရိုက် လက်မခံသင့်တဲ့အကြောင်း

Database User Model မှာ—

```text
Id
PhoneNumber
DisplayName
PasswordHash
Role
Status
```

တို့ ရှိနိုင်တယ်။

Profile ပြင်တဲ့ Endpoint က အဲဒီ Model တစ်ခုလုံးကို လက်ခံလိုက်ရင် Client က—

```json
{
  "displayName": "Demo",
  "role": "Admin",
  "status": "Active"
}
```

လို မပြင်ခွင့်ရှိတဲ့ Fields တွေ ပို့လာနိုင်တယ်။

**Request DTO ထဲမှာ ပြင်ခွင့်ပေးမယ့် Fields တွေကိုပဲ ထည့်မယ်။**

ဒါကို Overposting ဖြစ်နိုင်ခြေ လျှော့ချဖို့ အသုံးပြုတယ်။ DTO သီးခြားထားခြင်းအပြင် Server က Permission နဲ့ Business Rules ကိုလည်း စစ်ရမယ်။

Response DTO မှာလည်း `PasswordHash` လို အချက်အလက်တွေ မပါစေဖို့ စနစ်တကျ ထိန်းနိုင်တယ်။

### ၈။ လက်တွေ့အတွက် DTO Files ရေးမယ်

`AuthCourse.Api` ထဲမှာ **`Contracts/BindingDemo`** Folder ဖန်တီးပါ။

ဒီအခန်းက DTO တွေကို Demo အတွက်ပဲ သုံးမယ်။

**`UserSearchRequest.cs`**

```csharp
namespace AuthCourse.Api.Contracts.BindingDemo;

public sealed class UserSearchRequest
{
    public string? Search { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
```

**`UpdateProfileRequest.cs`**

```csharp
namespace AuthCourse.Api.Contracts.BindingDemo;

public sealed class UpdateProfileRequest
{
    public string DisplayName { get; init; } = "";
}
```

**`ProfileResponse.cs`**

```csharp
namespace AuthCourse.Api.Contracts.BindingDemo;

public sealed class ProfileResponse
{
    public long UserId { get; init; }
    public string DisplayName { get; init; } = "";
}
```

`init` က Object ဖန်တီးချိန်မှာ Property တန်ဖိုး သတ်မှတ်နိုင်အောင် လုပ်ပေးတယ်။ ဒီ Class ပုံစံကို JSON Deserialization နဲ့ အသုံးပြုနိုင်တယ်။

**`init` နဲ့ `= ""` က Input Validation မဟုတ်ပါဘူး။** Empty String လက်ခံမလားဆိုတာ သီးခြားစစ်ရမယ်။

### ၉။ Controller အပြည့်အစုံ ရေးမယ်

`Controllers` Folder ထဲမှာ **`BindingDemoController.cs`** ဖန်တီးပါ—

```csharp
using AuthCourse.Api.Contracts.BindingDemo;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/binding-demo")]
public sealed class BindingDemoController : ControllerBase
{
    [HttpGet("users/{id:long}")]
    public IActionResult GetUser([FromRoute] long id)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                Message = "User ID must be greater than zero."
            });
        }

        return Ok(new
        {
            UserId = id
        });
    }

    [HttpGet("search")]
    public IActionResult Search(
        [FromQuery] UserSearchRequest request)
    {
        if (request.Page < 1)
        {
            return BadRequest(new
            {
                Message = "Page must be at least 1."
            });
        }

        if (request.PageSize < 1 || request.PageSize > 100)
        {
            return BadRequest(new
            {
                Message = "Page size must be between 1 and 100."
            });
        }

        return Ok(new
        {
            request.Search,
            request.Page,
            request.PageSize
        });
    }

    [HttpPost("users/{id:long}/profile-preview")]
    public ActionResult<ProfileResponse> PreviewProfile(
        [FromRoute] long id,
        [FromBody] UpdateProfileRequest request)
    {
        if (id <= 0)
        {
            return BadRequest(new
            {
                Message = "User ID must be greater than zero."
            });
        }

        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            return BadRequest(new
            {
                Message = "Display name is required."
            });
        }

        var response = new ProfileResponse
        {
            UserId = id,
            DisplayName = request.DisplayName.Trim()
        };

        return Ok(response);
    }

    [HttpGet("header")]
    public IActionResult ReadHeader(
        [FromHeader(Name = "X-Client-Name")] string? clientName)
    {
        return Ok(new
        {
            ClientName = clientName ?? "Unknown"
        });
    }
}
```

**ဒီ Controller က Binding လေ့ကျင့်ဖို့ပါ။ Database ထဲ User ရှာခြင်း၊ Profile သိမ်းခြင်းနဲ့ Auth စစ်ခြင်း မလုပ်သေးပါဘူး။**

`profile-preview` က ပို့ထားတဲ့ Data ကို စစ်ပြီး Response ပုံစံပြန်ပေးတဲ့ Action ဖြစ်လို့ `POST` သုံးထားတယ်။

အခု Manual `if` Checks တွေက Validation သဘောတရားမြင်ဖို့ ဖြစ်တယ်။ FluentValidation အခန်းမှာ Rules တွေကို သီးခြားခွဲရေးမယ်။

### ၁၀။ Query DTO Binding

ဒီ Action—

```csharp
public IActionResult Search(
    [FromQuery] UserSearchRequest request)
```

ကို ဒီ URL နဲ့ခေါ်ရင်—

```http
GET /api/binding-demo/search?search=aung&page=2&pageSize=10
```

Framework က DTO ကို ဒီလိုတန်ဖိုးတွေ ထည့်ပေးမယ်—

```csharp
new UserSearchRequest
{
    Search = "aung",
    Page = 2,
    PageSize = 10
}
```

Parameters အများကြီးဖြစ်လာရင် DTO တစ်ခုထဲ စုထားတာက ပိုဖတ်ရလွယ်တယ်။

Query Parameter မပါရင် DTO ရဲ့ Default Values ကို အသုံးပြုမယ်—

```text
Search   = null
Page     = 1
PageSize = 20
```

### ၁၁။ JSON Body က C# Object ဖြစ်လာပုံ

Request—

```http
POST /api/binding-demo/users/15/profile-preview
Content-Type: application/json

{
  "displayName": "Tun Lin Aung"
}
```

Action Parameters—

```csharp
[FromRoute] long id,
[FromBody] UpdateProfileRequest request
```

မှာ—

```text
id                  = 15
request.DisplayName = "Tun Lin Aung"
```

ဖြစ်မယ်။

Body က JSON စာသားဖြစ်ပြီး Input Formatter က `UpdateProfileRequest` Object အဖြစ် Deserialize လုပ်ပေးတာပါ။

**Action တစ်ခုမှာ `[FromBody]` Parameters နှစ်ခု မရေးပါနဲ့။** Data နှစ်ခုလုံးကို Request DTO တစ်ခုထဲ စုပါ။

ဥပမာ နောက် Login Request မှာ—

```csharp
public sealed class LoginRequest
{
    public string PhoneNumber { get; init; } = "";
    public string Password { get; init; } = "";
}
```

လို Object တစ်ခုနဲ့ လက်ခံမယ်။

### ၁၂။ `IActionResult` နဲ့ `ActionResult<T>`

အရင်အသုံးပြုတာ—

```csharp
public IActionResult GetUser(...)
```

က HTTP Result အမျိုးမျိုး ပြန်ပေးနိုင်တယ်။

ဒီအခန်းမှာ—

```csharp
public ActionResult<ProfileResponse> PreviewProfile(...)
```

ကိုလည်း သုံးထားတယ်။

ဒီ Return Type က—

> အောင်မြင်တဲ့ Result ရဲ့ Body Type က `ProfileResponse` ဖြစ်နိုင်တယ်။

ဆိုတာ Code မှာ မြင်သာစေတယ်။ အဲဒီအပြင်—

```csharp
return BadRequest(...);
```

လို Error Result လည်း ပြန်နိုင်တယ်။

သို့သော် `ActionResult<T>` ရေးထားရုံနဲ့ Response အားလုံးရဲ့ Body ကို `T` အဖြစ် အတင်းပြောင်းပေးတာ မဟုတ်ပါဘူး။

### ၁၃။ လက်တွေ့ Request ပို့စမ်းမယ်

API Restart လုပ်ပါ—

```powershell
dotnet run --project AuthCourse.Api --launch-profile https
```

နောက် PowerShell Terminal တစ်ခုမှာ အောက်ပါ Requests စမ်းပါ။

**Route Binding**

```powershell
curl.exe -i https://localhost:7100/api/binding-demo/users/15
```

Result—

```json
{
  "userId": 15
}
```

**Query Binding**

URL မှာ `&` ပါလို့ Quotes နဲ့ ပတ်ရေးပါ—

```powershell
curl.exe -i "https://localhost:7100/api/binding-demo/search?search=aung&page=2&pageSize=10"
```

Result—

```json
{
  "search": "aung",
  "page": 2,
  "pageSize": 10
}
```

**Default Values**

```powershell
curl.exe -i https://localhost:7100/api/binding-demo/search
```

Result—

```json
{
  "search": null,
  "page": 1,
  "pageSize": 20
}
```

**Header Binding**

```powershell
curl.exe -i -H "X-Client-Name: Flutter" https://localhost:7100/api/binding-demo/header
```

Result—

```json
{
  "clientName": "Flutter"
}
```

ဒီ Header က Client ပို့ထားတဲ့ စာသားသာ ဖြစ်တယ်။ `"Flutter"` လို့ ပါလာရုံနဲ့ တကယ် Flutter App က ပို့တယ်လို့ ယုံကြည်လို့ မရပါဘူး။

**Body Binding**

PowerShell က JSON Body ပို့ဖို့—

```powershell
$profileBody = @{
    displayName = "Tun Lin Aung"
} | ConvertTo-Json
```

```powershell
Invoke-RestMethod `
    -Method Post `
    -Uri "https://localhost:7100/api/binding-demo/users/15/profile-preview" `
    -ContentType "application/json" `
    -Body $profileBody
```

PowerShell က Response ကို Object အဖြစ် ပြနိုင်တယ်—

```text
userId displayName
------ -----------
    15 Tun Lin Aung
```

JSON အဖြစ် ကြည့်ချင်ရင်—

```powershell
Invoke-RestMethod `
    -Method Post `
    -Uri "https://localhost:7100/api/binding-demo/users/15/profile-preview" `
    -ContentType "application/json" `
    -Body $profileBody |
    ConvertTo-Json
```

ဒီ Requests က Data သိမ်းတာ မဟုတ်လို့ API Restart ပြီးနောက် ဆက်ရှိမယ့် Profile Record မဖန်တီးပါဘူး။

### ၁၄။ Binding နဲ့ Validation Errors

| Request / Input                      | ရသင့်တဲ့ရလဒ်          | အကြောင်းရင်း                                       |
| ------------------------------------ | --------------------- | -------------------------------------------------- |
| `/users/15`                          | `200`                 | Route နဲ့ ID ကိုက်                                 |
| `/users/abc`                         | `404`                 | `long` Route Constraint မကိုက်                     |
| `/users/-5`                          | `400`                 | Action ထဲက Positive ID Check                       |
| `/search?page=abc`                   | `400`                 | `int` အဖြစ် Bind မလုပ်နိုင်                        |
| `/search?page=-5`                    | `400`                 | Bind ရပေမယ့် Business Check မအောင်မြင်             |
| Body `{"displayName":"Aung"}`        | `200`                 | JSON နဲ့ Input မှန်                                |
| Body `{}`                            | `400`                 | DTO မှာ Default `""` ရပြီး Manual Check မအောင်မြင် |
| JSON Format ပျက်နေခြင်း              | `400`                 | Deserialize မလုပ်နိုင်                             |
| JSON အတွက် မသင့်တော်တဲ့ Content Type | ပုံမှန်အားဖြင့် `415` | Input Formatter မကိုက်                             |

`[ApiController]` ရှိတဲ့အခါ Invalid Model State အတွက် Framework က Action မခေါ်ခင် `400` ပြန်ပေးနိုင်တယ်။ **ကျွန်တော်တို့ Action ထဲက `BadRequest()` နဲ့ ပြန်တာကတော့ Action အလုပ်လုပ်ပြီးမှ စစ်ထားတာပါ။** [Microsoft Learn](https://learn.microsoft.com/mt-mt/aspnet/core/web-api/?view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၁၅။ DTO ရှိတာနဲ့ Validation ပြီးပြီလား

မပြီးပါဘူး။

```csharp
public string DisplayName { get; init; } = "";
```

ဆိုတာ—

- Property Type က String ဖြစ်တယ်။
- Default Value က Empty String ဖြစ်တယ်။

ဆိုတာကိုပဲ သတ်မှတ်တယ်။

အောက်ပါတို့ကို သီးခြားစစ်ဖို့ လိုသေးတယ်—

- Empty ဖြစ်လို့ရလား။
- Spaces ပဲပါလို့ရလား။
- အရှည်အများဆုံး ဘယ်လောက်လဲ။
- User က ဒီ Field ကို ပြင်ခွင့်ရှိလား။

**DTO က Data ပုံစံကို သတ်မှတ်တယ်။ Validator က Input Rules စစ်တယ်။ Authorization က လုပ်ခွင့်ရှိမရှိ စစ်တယ်။**

ဒီသုံးခုကို မရောဖို့ အရေးကြီးတယ်။

### ၁၆။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁ — Binding Source ရွေးပါ**

ဒီ Request အတွက် `id`၊ `includeSessions` နဲ့ `X-Client-Name` ကို ဘယ် Attribute နဲ့ လက်ခံမလဲ။

```http
GET /api/binding-demo/users/15?includeSessions=true
X-Client-Name: React
```

**လေ့ကျင့်ခန်း ၂ — Action အသစ်ရေးပါ**

ဒီ Endpoint ကို ထည့်ပါ—

```http
GET /api/binding-demo/users/15/details?includeSessions=true
```

Response—

```json
{
  "userId": 15,
  "includeSessions": true
}
```

`includeSessions` မပါရင် Default `false` ဖြစ်ရမယ်။

**လေ့ကျင့်ခန်း ၃ — Input ကို ခန့်မှန်းပါ**

ဒီ Body ကို Profile Preview Endpoint ဆီပို့ရင် ဘာဖြစ်မလဲ။

```json
{
  "displayName": "   "
}
```

**လေ့ကျင့်ခန်း ၄ — DTO ဒီဇိုင်း**

User က ကိုယ့် Display Name ပဲ ပြင်ခွင့်ရှိတယ်ဆိုရင် Request DTO ထဲမှာ `Role` နဲ့ `Status` ထည့်သင့်သလား။ ဘာကြောင့်လဲ။

### လေ့ကျင့်ခန်း အဖြေများ

**၁။**

| Data              | Attribute                              |
| ----------------- | -------------------------------------- |
| `id`              | `[FromRoute]`                          |
| `includeSessions` | `[FromQuery]`                          |
| `X-Client-Name`   | `[FromHeader(Name = "X-Client-Name")]` |

**၂။** `BindingDemoController` ထဲမှာ—

```csharp
[HttpGet("users/{id:long}/details")]
public IActionResult GetDetails(
    [FromRoute] long id,
    [FromQuery] bool includeSessions = false)
{
    if (id <= 0)
    {
        return BadRequest(new
        {
            Message = "User ID must be greater than zero."
        });
    }

    return Ok(new
    {
        UserId = id,
        IncludeSessions = includeSessions
    });
}
```

**၃။** JSON ကို Object အဖြစ် ပြောင်းလို့ရတယ်။ ဒါပေမယ့် `IsNullOrWhiteSpace()` Check မအောင်မြင်လို့ `400` ပြန်မယ်။

**၄။** မထည့်သင့်ပါဘူး။ အဲဒီ Endpoint မှာ ပြင်ခွင့်ပေးမယ့် Field ကိုပဲ Request DTO ထဲ ထည့်သင့်တယ်။

နောက် **“Next”** ဆိုရင် **သင်ခန်းစာ ၇ — Dependency Injection နဲ့ Service Lifetimes** ကို ဆက်သင်မယ်။
