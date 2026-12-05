## သင်ခန်းစာ ၉ — Scalar နဲ့ API စမ်းသပ်ခြင်း

ဒီအခန်းပြီးရင် **ကိုယ့် API ရဲ့ Endpoints၊ Parameters နဲ့ Request Body တွေကို Browser UI မှာ ကြည့်ပြီး Request ပို့စမ်းနိုင်မယ်။**

အရင်အခန်းတွေက `AuthCourse.Api` Project ကိုပဲ ဆက်သုံးမယ်။

### ၁။ OpenAPI နဲ့ Scalar ကွာခြားချက်

**OpenAPI က API ရဲ့ ဆက်သွယ်ပုံကို စနစ်တကျ ဖော်ပြထားတဲ့ Specification ပါ။**

OpenAPI Document ထဲမှာ—

- ဘယ် Endpoints တွေရှိလဲ။
- ဘယ် HTTP Methods လက်ခံလဲ။
- ဘာ Parameters ပို့ရမလဲ။
- Request Body ပုံစံက ဘာလဲ။
- Response ပုံစံက ဘာလဲ။

ဆိုတဲ့ အချက်အလက်တွေ ပါတယ်။

**Scalar က အဲဒီ OpenAPI Document ကို ဖတ်ပြီး အသုံးပြုရလွယ်တဲ့ API Reference UI ပြပေးတဲ့ Tool ပါ။** UI ကနေ API ဆီ Request ပို့စမ်းနိုင်တယ်။ [scalar.com](https://scalar.com/products/api-references/integrations/aspnetcore/integration?utm_source=chatgpt.com)

| အရာ              | တာဝန်                                            |
| ---------------- | ------------------------------------------------ |
| Controller       | API လုပ်ဆောင်ချက် ရေးထားတဲ့နေရာ                  |
| OpenAPI Document | API Contract ကို ဖော်ပြထားတဲ့ Data               |
| Scalar           | Document ဖတ်ပြီး UI ပြခြင်းနဲ့ Request စမ်းခြင်း |

**Scalar ထည့်တာက Login System သို့မဟုတ် Endpoint အသစ်တွေကို အလိုအလျောက်ရေးပေးတာ မဟုတ်ပါဘူး။** ကိုယ်ရေးထားတဲ့ API ကို ကြည့်ပြီး ခေါ်စမ်းဖို့ပါ။

### ၂။ ဒီအခန်းမှာ သုံးမယ့် URLs

| URL                                      | ရမယ့်အရာ                    |
| ---------------------------------------- | --------------------------- |
| `https://localhost:7100/openapi/v1.json` | OpenAPI JSON Document       |
| `https://localhost:7100/scalar`          | Scalar UI                   |
| `https://localhost:7100/api/status`      | ကိုယ်ရေးထားတဲ့ API Response |

`/openapi/v1.json` က Default Document Endpoint ဖြစ်တယ်။ `v1` က Document အမည်ဖြစ်ပြီး API Routes အားလုံးကို `/v1` ပါအောင် ပြောင်းပေးတာ မဟုတ်ပါဘူး။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၃။ Packages ထည့်ခြင်း

API Run နေရင် `Ctrl + C` နဲ့ ရပ်ပါ။

Terminal ကို Project Folder ထဲ ရွှေ့ပါ—

```powershell
cd D:\Developer\AuthCourse\AuthCourse.Api
```

`AuthCourse.Api.csproj` ကို ဖွင့်ပြီး ဒီ Package ပါမပါ ကြည့်ပါ—

```xml
<PackageReference Include="Microsoft.AspNetCore.OpenApi" ... />
```

.NET 10 Template က ထည့်ပေးထားနိုင်တယ်။ ပါပြီး Version က `10.0.x` ဖြစ်ရင် ထပ်ထည့်စရာမလိုပါဘူး။

**မပါမှသာ** ဒီ Command နဲ့ .NET 10 Version အုပ်စုထဲက Package ထည့်ပါ—

```powershell
dotnet add package Microsoft.AspNetCore.OpenApi --version "10.0.*"
```

ပြီးရင် Scalar Package ထည့်ပါ—

```powershell
dotnet add package Scalar.AspNetCore
```

Microsoft OpenAPI Package က Document ထုတ်ဖို့၊ Scalar Package က UI ပြဖို့ အသုံးပြုမယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0&utm_source=chatgpt.com)

Package Restore အတွက် Internet Connection လိုတယ်။ Command ပြီးသွားရင် `.csproj` ထဲမှာ ရွေးချယ်ထားတဲ့ Package Versions တွေကို တွေ့ရမယ်။

### ၄။ `Program.cs` အပြည့်အစုံ

အရင်အခန်းတွေက Service Registrations တွေကို ဆက်ထားပြီး `Program.cs` ကို ဒီလို ပြင်ပါ—

```csharp
using AuthCourse.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddScoped<IGreetingService, GreetingService>();

builder.Services.AddTransient<TransientProbe>();
builder.Services.AddScoped<ScopedProbe>();
builder.Services.AddSingleton<SingletonProbe>();

builder.Services.AddScoped<IAsyncDemoService, AsyncDemoService>();

var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
```

Scalar ရဲ့ Official Integration ကလည်း `AddOpenApi()`၊ `MapOpenApi()` နဲ့ `MapScalarApiReference()` ကို အသုံးပြုတဲ့ Setup ပေးထားပါတယ်။ [scalar.com](https://scalar.com/docs-for/dotnet?utm_source=chatgpt.com)

### ၅။ အသစ်ထည့်ထားတဲ့ Code ကို နားလည်မယ်

**`using Scalar.AspNetCore;`**

```csharp
using Scalar.AspNetCore;
```

Scalar ရဲ့ Extension Methods အသုံးပြုနိုင်ဖို့ Namespace ထည့်တာပါ။

**`AddOpenApi()`**

```csharp
builder.Services.AddOpenApi();
```

OpenAPI Document ထုတ်ဖို့ လိုအပ်တဲ့ Services တွေကို DI Container မှာ Register လုပ်တယ်။

**`MapOpenApi()`**

```csharp
app.MapOpenApi();
```

ထုတ်ထားတဲ့ Document ကို HTTP ကနေ ကြည့်နိုင်ဖို့ Endpoint ချိတ်တယ်။

**`MapScalarApiReference()`**

```csharp
app.MapScalarApiReference();
```

OpenAPI Document ကို ဖတ်ပြမယ့် Scalar UI Endpoint ချိတ်တယ်။

**Environment Check**

```csharp
if (app.Environment.IsDevelopment())
```

ဒီ Project မှာ Document နဲ့ Scalar UI ကို Development Environment မှာပဲ ဖွင့်ထားမယ်။

ဒါကြောင့် Production Environment မှာ `/scalar` နဲ့ `/openapi/v1.json` က `404` ဖြစ်နိုင်တယ်။ ဒါပေမယ့် `MapControllers()` က `if` အပြင်မှာရှိလို့ API Controllers က ဆက်ရှိမယ်။

### ၆။ Build နဲ့ Run

လက်ရှိ Terminal က `AuthCourse.Api` Folder ထဲမှာရှိတာကြောင့်—

```powershell
dotnet build
```

ပြီးရင်—

```powershell
dotnet run --launch-profile https
```

Run ပါ။

အရင်အခန်းကလို Solution Folder မှာရှိရင်တော့—

```powershell
dotnet run --project AuthCourse.Api --launch-profile https
```

အသုံးပြုရမယ်။

### ၇။ OpenAPI Document ကို အရင်စစ်မယ်

Browser မှာ—

```text
https://localhost:7100/openapi/v1.json
```

ဖွင့်ပါ။

JSON Document ရသင့်တယ်။ အဲဒီထဲမှာ—

```json
"paths": {
  "/api/status": {
    "get": {
      ...
    }
  }
}
```

လို Endpoint အချက်အလက်တွေ တွေ့ရမယ်။ အပေါ်က `...` က ရှင်းပြဖို့ ချန်ထားတာပါ။

`components` နဲ့ `schemas` အပိုင်းတွေမှာ DTO ပုံစံတွေ ပါနိုင်တယ်—

```text
UpdateProfileRequest
ProfileResponse
```

**အခုအဆင့်မှာ Document တစ်ခုလုံးကို အလွတ်ကျက်ဖို့ မလိုပါဘူး။** Controller နဲ့ DTO တွေကနေ API Contract ထွက်လာတယ်ဆိုတာ နားလည်ဖို့ပါ။

### ၈။ Scalar UI ဖွင့်မယ်

Browser မှာ—

```text
https://localhost:7100/scalar
```

ဖွင့်ပါ။

UI ထဲမှာ အရင်ရေးထားတဲ့ Endpoints တွေကို တွေ့ရမယ်—

- Status
- Binding Demo
- Greetings
- Lifetime Demo
- Async Demo

UI Version အလိုက် Group အမည်၊ Layout နဲ့ Buttons အနည်းငယ် ကွာနိုင်တယ်။

Endpoint တစ်ခုရွေးပြီး **Request ပို့တဲ့ Panel** ကို ဖွင့်ပါ။ Version အလိုက် `Test Request`၊ `Send` စတဲ့ Label တွေကို တွေ့နိုင်တယ်။

Request ပို့မယ့် Server Address က—

```text
https://localhost:7100
```

ဖြစ်ကြောင်း စစ်ပါ။

### ၉။ ရိုးရိုး GET Request စမ်းမယ်

ဒီ Endpoint ရွေးပါ—

```http
GET /api/status
```

Parameters နဲ့ Body မလိုပါဘူး။ Request ပို့ပါ။

ရသင့်တဲ့ Result—

```http
200 OK
```

```json
{
  "application": "AuthCourse.Api - Development",
  "status": "Running"
}
```

Configuration Override ပြောင်းထားရင် Application အမည် ကွာနိုင်တယ်။

**ဒီ Response က Scalar ဖန်တီးထားတဲ့ Sample မဟုတ်ပါဘူး။** Request တကယ်ပို့ပြီး ကိုယ့် API က ပြန်လာတဲ့ Result ဖြစ်တယ်။

### ၁၀။ Route Parameter စမ်းမယ်

ဒီ Endpoint ရွေးပါ—

```http
GET /api/binding-demo/users/{id}
```

`id` မှာ—

```text
15
```

ထည့်ပြီး Request ပို့ပါ။

Request URL က—

```text
https://localhost:7100/api/binding-demo/users/15
```

ဖြစ်ရမယ်။

Response—

```json
{
  "userId": 15
}
```

ပြီးရင် `id` ကို—

```text
-5
```

ပြောင်းစမ်းပါ။

ရသင့်တဲ့ Result—

```http
400 Bad Request
```

```json
{
  "message": "User ID must be greater than zero."
}
```

ဒီ Error က အရင်ရေးထားတဲ့ Controller ထဲက `if (id <= 0)` Check ကြောင့် ဖြစ်တယ်။

### ၁၁။ Query Parameters စမ်းမယ်

ဒီ Endpoint ရွေးပါ—

```http
GET /api/binding-demo/search
```

အောက်ပါ Values ထည့်ပါ—

| Parameter  | Value  |
| ---------- | ------ |
| `search`   | `aung` |
| `page`     | `2`    |
| `pageSize` | `10`   |

Request URL က ဒီလိုဖြစ်မယ်—

```text
https://localhost:7100/api/binding-demo/search?search=aung&page=2&pageSize=10
```

Response—

```json
{
  "search": "aung",
  "page": 2,
  "pageSize": 10
}
```

ပြီးရင် `pageSize` ကို `101` ပြောင်းစမ်းပါ။

```http
400 Bad Request
```

နဲ့—

```json
{
  "message": "Page size must be between 1 and 100."
}
```

ရသင့်တယ်။

Scalar UI မှာ Parameters တွေ မြင်ရတာနဲ့ Values အားလုံးကို API က လက်ခံမယ်လို့ မဆိုလိုပါဘူး။ API ရဲ့ Validation က ဆုံးဖြတ်မှာပါ။

### ၁၂။ JSON Body စမ်းမယ်

ဒီ Endpoint ရွေးပါ—

```http
POST /api/binding-demo/users/{id}/profile-preview
```

Route Parameter—

```text
id = 15
```

Request Body—

```json
{
  "displayName": "Tun Lin Aung"
}
```

Body Format / Content Type က—

```text
application/json
```

ဖြစ်ကြောင်း စစ်ပြီး Request ပို့ပါ။

Response—

```json
{
  "userId": 15,
  "displayName": "Tun Lin Aung"
}
```

ပြီးရင် ဒီ Body နဲ့ ပြန်စမ်းပါ—

```json
{
  "displayName": "   "
}
```

Result—

```http
400 Bad Request
```

```json
{
  "message": "Display name is required."
}
```

**Profile Preview Endpoint က Database မှာ Data မသိမ်းပါဘူး။** Request Body လက်ခံပြီး Result ပြန်ပေးတာကို စမ်းနေတာပါ။

### ၁၃။ Header စမ်းမယ်

ဒီ Endpoint ရွေးပါ—

```http
GET /api/binding-demo/header
```

Header Parameter မှာ—

```text
X-Client-Name = Flutter
```

ထည့်ပါ။

Response—

```json
{
  "clientName": "Flutter"
}
```

Header မပို့ရင်—

```json
{
  "clientName": "Unknown"
}
```

ရမယ်။

နောက် Auth အခန်းမှာ ဒီလိုပုံစံနဲ့—

```http
Authorization: Bearer <access-token>
```

ကို ပို့စမ်းမယ်။ လက်ရှိ Project မှာ Authentication မထည့်ရသေးပါဘူး။

### ၁၄။ Lifetime နဲ့ Async Endpoint စမ်းမယ်

**Lifetime**

```http
GET /api/lifetime-demo
```

Request နှစ်ခါပို့ပြီး—

- Transient IDs ပြောင်းသလား။
- Scoped IDs က Request တစ်ခုအတွင်း တူပြီး နောက် Request မှာ ပြောင်းသလား။
- Singleton IDs က ဆက်တူသလား။

စစ်ပါ။

**Async**

```http
GET /api/async-demo/wait?seconds=3
```

၃ စက္ကန့်ခန့် စောင့်ပြီး—

```json
{
  "message": "Completed after 3 seconds."
}
```

ရမယ်။

Cancellation ကို ပြန်စမ်းချင်ရင်တော့ အရင်အခန်းက `curl.exe --max-time 2` ပုံစံကို သုံးပါ။ UI က Request ရပ်လိုက်တာနဲ့ Server Cancellation Signal ရပုံက Client အပြုအမူအပေါ် မူတည်နိုင်တယ်။

### ၁၅။ Response Documentation ပိုရှင်းအောင်လုပ်မယ်

Controller က—

```csharp
public IActionResult Get()
```

နဲ့ Anonymous Object ပြန်ပေးထားရင် Generated Document မှာ Response Schema အတိအကျ မမြင်ရနိုင်ပါဘူး။

အရင်အခန်းက—

```csharp
public ActionResult<ProfileResponse> PreviewProfile(...)
```

လို Typed Result က Response Type ဖော်ပြဖို့ ကူညီတယ်။

Status Codes တွေကိုပါ ရှင်းလင်းစေချင်ရင် `PreviewProfile` Action အပေါ်မှာ ဒီ Attributes ထည့်နိုင်တယ်—

```csharp
[HttpPost("users/{id:long}/profile-preview")]
[ProducesResponseType(
    typeof(ProfileResponse),
    StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public ActionResult<ProfileResponse> PreviewProfile(
    [FromRoute] long id,
    [FromBody] UpdateProfileRequest request)
{
    // အရင်အခန်းက Method Body ကို ဆက်ထားပါ။
}
```

ဒီ Attributes တွေက—

> ဒီ Action က `200` နဲ့ `ProfileResponse` ပြန်နိုင်တယ်။ `400` လည်း ပြန်နိုင်တယ်။

လို့ Documentation Metadata ပေးတာပါ။

**Attribute ရေးထားရုံနဲ့ Runtime မှာ `400` အလိုအလျောက် ပြန်ပေးတာ မဟုတ်ပါဘူး။** တကယ့်အပြုအမူက Controller နဲ့ Framework Code ပေါ် မူတည်တယ်။

ဒီဥပမာမှာ `400` Body Type မသတ်မှတ်ထားတာက Manual Error Response နဲ့ Framework Validation Error Response ပုံစံတွေ မတူသေးလို့ပါ။ နောက် Error Handling အခန်းမှာ စနစ်တကျ ပြင်မယ်။

### ၁၆။ Scalar ကနေ Request ပို့တဲ့အခါ တကယ်အလုပ်လုပ်တယ်

Scalar က Request ပို့စမ်းတဲ့ Tool ဖြစ်လို့—

```http
POST /api/users
DELETE /api/users/15
```

လို Endpoints ရေးပြီးသားဆိုရင် အဲဒီလုပ်ဆောင်ချက်တွေ တကယ်ဖြစ်နိုင်တယ်။

ဒါကြောင့် နောက် Database ပါလာတဲ့အခါ **Course Test Database နဲ့ Test Data** ပေါ်မှာ စမ်းမယ်။

အခု Demo Endpoints တွေက Data သိမ်း၊ ဖျက်ခြင်း မလုပ်သေးလို့ Results ကို ကြည့်ပြီး လေ့ကျင့်နိုင်တယ်။

### ၁၇။ UI ရပေမယ့် Request ပို့မရရင်

အောက်ပါအတိုင်း ခွဲစစ်ပါ—

| ပြဿနာ                           | စစ်ရမယ့်အချက်                                                          |
| ------------------------------- | ---------------------------------------------------------------------- |
| `/scalar` က `404`               | Development Environment လား၊ `MapScalarApiReference()` ပါလား           |
| UI ရပေမယ့် Document မရ          | `/openapi/v1.json` ကို တိုက်ရိုက်ဖွင့်စစ်ပါ                            |
| `AddOpenApi()` မတွေ့            | OpenAPI Package Reference နဲ့ Restore စစ်ပါ                            |
| `MapScalarApiReference()` မတွေ့ | Scalar Package နဲ့ `using Scalar.AspNetCore;` စစ်ပါ                    |
| Endpoints မပေါ်                 | Controller Route / HTTP Method Attributes နဲ့ `MapControllers()` စစ်ပါ |
| Request Connection Error        | API Run နေလား၊ Server Address နဲ့ HTTPS Certificate မှန်လား            |
| Body ပို့တာ `415`               | `Content-Type: application/json` စစ်ပါ                                 |
| Code ပြင်ပေမယ့် UI မပြောင်း     | API Restart လုပ်ပြီး Browser Refresh လုပ်ပါ                            |

Scalar နဲ့ API နှစ်ခုလုံးကို အခုလို **တူညီတဲ့ Scheme၊ Host၊ Port** ကနေ အသုံးပြုရင် Same Origin ဖြစ်တယ်—

```text
https://localhost:7100
```

ဒီ Setup အတွက် CORS ကို အကြောင်းမဲ့ ဖွင့်စရာ မလိုပါဘူး။ နောက် React App ကို သီးခြား Port ကနေ ခေါ်တဲ့အခါ CORS ကို သင်မယ်။

### ၁၈။ ဒီအခန်းရဲ့ လက်တွေ့စစ်ဆေးစာရင်း

| စမ်းသပ်မှု                      | ရသင့်တဲ့ရလဒ်            |
| ------------------------------- | ----------------------- |
| OpenAPI URL ဖွင့်ခြင်း          | JSON Document           |
| Scalar URL ဖွင့်ခြင်း           | API Reference UI        |
| Status GET                      | `200`                   |
| Route ID `15`                   | `200`                   |
| Route ID `-5`                   | `400`                   |
| Search `pageSize=101`           | `400`                   |
| Profile Preview Valid Body      | `200`                   |
| Profile Preview Spaces Only     | `400`                   |
| Header `X-Client-Name: Flutter` | `"Flutter"`             |
| Async `seconds=3`               | ၃ စက္ကန့်ခန့်ပြီး `200` |

### ၁၉။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁**

`AddOpenApi()`၊ `MapOpenApi()` နဲ့ `MapScalarApiReference()` တို့ရဲ့ တာဝန်ကို ကိုယ့်စကားနဲ့ ရှင်းပြပါ။

**လေ့ကျင့်ခန်း ၂**

Scalar မှာ `/api/greetings` ကို ရွေးပြီး—

```text
name = Aung
```

နဲ့ Request ပို့ပါ။ ရလာတဲ့ JSON ကို ကြည့်ပါ။

**လေ့ကျင့်ခန်း ၃**

Profile Preview Action မှာ `ProducesResponseType` Attributes ထည့်ပြီး API Restart လုပ်ပါ။ Scalar မှာ `200` Response Schema ပိုရှင်းလာမလာ စစ်ပါ။

**လေ့ကျင့်ခန်း ၄**

Production Environment မှာ `/scalar` က `404` ဖြစ်ပေမယ့် `/api/status` က အလုပ်လုပ်နေတယ်။ ဘာကြောင့်လဲ။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၁။**

- `AddOpenApi()` → Document Generation Services Register လုပ်တယ်။
- `MapOpenApi()` → Document ကို HTTP Endpoint အဖြစ် ဖွင့်တယ်။
- `MapScalarApiReference()` → Document ဖတ်ပြတဲ့ UI Endpoint ဖွင့်တယ်။

**၂။**

```json
{
  "message": "Hello, Aung!"
}
```

**၃။** `200` Response အတွက် `ProfileResponse` ရဲ့ `userId` နဲ့ `displayName` Fields ကို Schema မှာ မြင်နိုင်မယ်။

**၄။** Scalar နဲ့ OpenAPI Mapping ကို Development-only `if` ထဲမှာ ထားပြီး Controllers Mapping ကို အပြင်မှာထားလို့ပါ။

</details>

နောက်ထပ် **အပိုင်း ၂၊ သင်ခန်းစာ ၁၀ — Database၊ Table၊ Primary Key နဲ့ Foreign Key** ကို စမယ်။ PostgreSQL မချိတ်ခင် Database ဖွဲ့စည်းပုံကို User နဲ့ Session ဥပမာတွေဖြင့် လေ့လာမယ်။
