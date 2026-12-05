## သင်ခန်းစာ ၅ — `Program.cs`၊ Configuration နဲ့ Request Pipeline

အရင်အခန်းမှာ `AuthCourse.Api` ကို ဖန်တီးပြီး `/api/status` ကို ခေါ်နိုင်ခဲ့ပြီ။

ဒီအခန်းမှာ **App စတင်ချိန် ဘာတွေလုပ်သလဲ၊ Request ဝင်လာတိုင်း ဘယ် Code တွေ အလုပ်လုပ်သလဲ၊ Settings တွေ ဘယ်ကနေဖတ်သလဲ** ဆိုတာ လက်တွေ့လေ့လာမယ်။

### ၁။ Startup နဲ့ Request Processing ကို ခွဲနားလည်မယ်

အရင်အခန်းက `Program.cs`—

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
```

ဒီ Code ကို အဓိက အဆင့်သုံးခု ခွဲနိုင်တယ်။

| အဆင့်          | လုပ်ဆောင်ချက်                                       |
| -------------- | --------------------------------------------------- |
| App Setup      | Configuration ဖတ်ပြီး Services Register လုပ်ခြင်း   |
| Pipeline Setup | Request ကို ဘယ်အစီအစဉ်နဲ့ ကိုင်တွယ်မလဲ သတ်မှတ်ခြင်း |
| App Run        | Server စတင်ပြီး Requests လက်ခံခြင်း                 |

**`Program.cs` တစ်ဖိုင်လုံးကို Request တစ်ခုဝင်တိုင်း ပြန် Run တာ မဟုတ်ပါဘူး။**

App စတင်ချိန်မှာ Setup လုပ်တယ်။ အဲဒီမှာ Register လုပ်ထားတဲ့ Middleware နဲ့ Endpoint Code တွေက Request ဝင်လာတဲ့အခါ အလုပ်လုပ်တယ်။

ဥပမာ—

```csharp
Console.WriteLine("Application starting");
```

ကို Startup မှာ ရေးထားရင် App စတင်တဲ့အခါ အလုပ်လုပ်မယ်။

Controller Action ထဲမှာ ရေးထားရင်တော့ အဲဒီ Endpoint ကို ခေါ်တိုင်း အလုပ်လုပ်မယ်။

### ၂။ `builder` နဲ့ `app` ကွာခြားချက်

```csharp
var builder = WebApplication.CreateBuilder(args);
```

`builder` က App မတည်ဆောက်ခင် ပြင်ဆင်ဖို့ ဖြစ်တယ်။

အဓိက Property တွေ—

| Property                | အသုံးပြုပုံ                 |
| ----------------------- | --------------------------- |
| `builder.Services`      | Services Register လုပ်ခြင်း |
| `builder.Configuration` | Settings ဖတ်ခြင်း           |
| `builder.Environment`   | လက်ရှိ Environment စစ်ခြင်း |
| `builder.Logging`       | Logging Setup ပြင်ခြင်း     |

နောက်—

```csharp
var app = builder.Build();
```

က ပြင်ဆင်ထားတဲ့အချက်တွေနဲ့ App တည်ဆောက်တယ်။

`app` ကို အသုံးပြုပြီး—

```csharp
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

လို Pipeline နဲ့ Endpoint Setup လုပ်မယ်။

**Services Register လုပ်ခြင်းကို `Build()` မတိုင်ခင် ပြီးအောင်လုပ်ရမယ်။** `Build()` ပြီးမှ `builder.Services` ထဲ Service ထပ်ထည့်ဖို့ မကြိုးစားပါနဲ့။

### ၃။ Configuration ဆိုတာဘာလဲ

**Configuration ဆိုတာ Code မပြင်ဘဲ ပြောင်းနိုင်အောင် သီးခြားထားတဲ့ App Settings တွေပါ။**

ဥပမာ—

- Application အမည်
- Database Connection String
- Access Token သက်တမ်း
- Logging Level

ဒီလို Code ထဲ တိုက်ရိုက်ရေးထားတာကို—

```csharp
var applicationName = "AuthCourse.Api";
```

Configuration ကနေ ဖတ်တဲ့ပုံစံ ပြောင်းနိုင်တယ်—

```csharp
var applicationName =
    builder.Configuration["Application:Name"];
```

ဒီမှာ `"Application:Name"` က Configuration Key ပါ။

### ၄။ `appsettings.json` ရေးခြင်း

`AuthCourse.Api` ထဲက `appsettings.json` ကို အောက်ပါအတိုင်း ပြင်ပါ—

```json
{
  "Application": {
    "Name": "AuthCourse.Api",
    "Version": "1.0.0"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

JSON ထဲက—

```json
"Application": {
  "Name": "AuthCourse.Api"
}
```

ကို C# ကနေ ဖတ်တဲ့အခါ—

```csharp
configuration["Application:Name"]
```

လို့ အသုံးပြုတယ်။

Nested Level တွေကို **colon `:`** နဲ့ ခွဲဖတ်တာပါ။

### ၅။ Environment အလိုက် Settings ပြောင်းခြင်း

ပုံမှန်အသုံးများတဲ့ Environment တွေက—

| Environment   | ရည်ရွယ်ချက်                        |
| ------------- | ---------------------------------- |
| `Development` | ကိုယ့်စက်မှာ Development လုပ်ခြင်း |
| `Staging`     | Production မတင်ခင် စမ်းသပ်ခြင်း    |
| `Production`  | တကယ်အသုံးပြုနေတဲ့ System           |

`appsettings.Development.json` ကို ဒီလို ပြင်ပါ—

```json
{
  "Application": {
    "Name": "AuthCourse.Api - Development"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

Development Environment မှာ—

1. `appsettings.json` က Settings တွေ ဖတ်တယ်။
2. `appsettings.Development.json` က တူညီတဲ့ Keys တွေကို Override လုပ်တယ်။

ဒါကြောင့် ရလာမယ့်တန်ဖိုးတွေက—

```text
Application:Name    = AuthCourse.Api - Development
Application:Version = 1.0.0
```

ဖြစ်မယ်။

**Development File က Main File တစ်ခုလုံးကို အစားထိုးတာ မဟုတ်ပါဘူး။ တူညီတဲ့ Configuration Keys တွေကို Override လုပ်တာပါ။** [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/index?tabs=basicconfiguration&utm_source=chatgpt.com)

### ၆။ Configuration Priority

Default App Configuration ကို အကြမ်းဖျင်း နိမ့်တဲ့ Priority ကနေ မြင့်တဲ့ Priority အထိ ဒီလိုစဉ်းစားနိုင်တယ်—

| အစဉ် | Configuration Source                       |
| ---- | ------------------------------------------ |
| ၁    | `appsettings.json`                         |
| ၂    | `appsettings.{Environment}.json`           |
| ၃    | Development မှာ သတ်မှတ်ထားတဲ့ User Secrets |
| ၄    | Environment Variables                      |
| ၅    | Command-line Arguments                     |

**Key တူရင် Priority မြင့်တဲ့ Source ရဲ့တန်ဖိုးကို အသုံးပြုမယ်။** ဒါက Default App Settings အတွက်ဖြစ်ပြီး Host Configuration မှာ သီးခြားစည်းမျဉ်းတွေ ရှိပါတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/index?tabs=basicconfiguration&utm_source=chatgpt.com)

ဥပမာ Environment Variable ကနေ Name ပြောင်းချင်ရင် PowerShell မှာ—

```powershell
$env:Application__Name = "AuthCourse.Api - Environment"
```

ပြီးမှ App Run ပါ—

```powershell
dotnet run --project AuthCourse.Api --launch-profile https
```

Environment Variable မှာ Nested Key ကို **double underscore `__`** နဲ့ ရေးတယ်။

```text
Application__Name
```

က Configuration ထဲမှာ—

```text
Application:Name
```

ဖြစ်လာတယ်။

စမ်းပြီးရင် API ကို ရပ်ပြီး လက်ရှိ Terminal ထဲက Variable ကို ဖယ်ပါ—

```powershell
Remove-Item Env:Application__Name
```

**Database Password နဲ့ JWT Signing Key လို Secrets တွေကို Shared `appsettings.json` ထဲ ထည့်ပြီး Git မှာ မသိမ်းရပါဘူး။** Secrets ကို နောက် Options နဲ့ Configuration အခန်းမှာ စနစ်တကျ စီမံမယ်။

### ၇။ Controller က Configuration ကို ဘယ်လိုယူမလဲ

`StatusController.cs` ကို ဒီအတိုင်း ပြင်ပါ—

```csharp
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public StatusController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Application = _configuration["Application:Name"],
            Status = "Running"
        });
    }

    [HttpGet("version")]
    public IActionResult GetVersion()
    {
        return Ok(new
        {
            Version = _configuration["Application:Version"]
        });
    }
}
```

ဒီ Constructor ကို ကြည့်ပါ—

```csharp
public StatusController(IConfiguration configuration)
```

ASP.NET Core က Controller ဖန်တီးတဲ့အခါ `IConfiguration` ကို ပေးတယ်။ ဒါကို **Constructor Injection** လို့ ခေါ်တယ်။

အခုအတွက်—

> Controller လိုအပ်တဲ့ Configuration ကို Framework က ထည့်ပေးတယ်။

လို့ နားလည်ထားပါ။ Dependency Injection ကို သင်ခန်းစာ ၇ မှာ အသေးစိတ်သင်မယ်။

မရှိတဲ့ Key ကို ဖတ်ရင်—

```csharp
_configuration["Application:Missing"]
```

`null` ရနိုင်တယ်။ Required Settings တွေကို Startup မှာ စစ်တဲ့ပုံစံကို နောက်ပိုင်း ထည့်မယ်။

### ၈။ Middleware ဆိုတာဘာလဲ

**Middleware ဆိုတာ Request Pipeline ထဲမှာ Request နဲ့ Response ကို ကိုင်တွယ်တဲ့ Component ပါ။**

Middleware တစ်ခုက—

- Request အချက်အလက် စစ်နိုင်တယ်။
- နောက် Middleware ကို ဆက်ပို့နိုင်တယ်။
- Response ပြန်လာပြီးနောက် Logging လုပ်နိုင်တယ်။
- နောက်အဆင့်မပို့ဘဲ Response ပြန်နိုင်တယ်။

ဥပမာ—

```csharp
app.UseHttpsRedirection();
```

က HTTP Request ကို HTTPS ဘက် Redirect လုပ်ပေးတဲ့ Middleware ပါ။

Auth ထည့်တဲ့အခါ—

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

တို့ကို တွေ့လာမယ်။

### ၉။ `HttpContext` ဆိုတာဘာလဲ

Request တစ်ခုချင်းနဲ့ဆိုင်တဲ့ အချက်အလက်တွေကို **`HttpContext`** ထဲမှာ ယူနိုင်တယ်။

| Property                 | ပါဝင်တဲ့အချက်                                    |
| ------------------------ | ------------------------------------------------ |
| `context.Request`        | Method၊ Path၊ Headers၊ Body                      |
| `context.Response`       | Status Code၊ Headers၊ Body                       |
| `context.User`           | လက်ရှိ Request ရဲ့ Identity                      |
| `context.RequestAborted` | Request ရပ်သွားမှုနဲ့ဆိုင်တဲ့ Cancellation Token |

ဥပမာ—

```csharp
context.Request.Method
```

က `GET` သို့မဟုတ် `POST` ကို ရနိုင်တယ်။

```csharp
context.Request.Path
```

က `/api/status` ကို ရနိုင်တယ်။

### ၁၀။ `next` ဆိုတာဘာလဲ

Middleware ကို ဒီလိုရေးနိုင်တယ်—

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("Before");

    await next(context);

    Console.WriteLine("After");
});
```

ဒီမှာ—

```csharp
await next(context);
```

က **နောက် Pipeline Component ကို အလုပ်ဆက်လုပ်စေပြီး ပြီးဆုံးတဲ့အထိ စောင့်တာ** ပါ။

ဒါကြောင့် ပုံမှန်အောင်မြင်တဲ့ Flow က—

1. `Before` အလုပ်လုပ်တယ်။
2. နောက် Middleware နဲ့ Endpoint အလုပ်လုပ်တယ်။
3. ပြီးသွားရင် `After` အလုပ်လုပ်တယ်။

Middleware များရင် Request ဘက်မှာ Register လုပ်ထားတဲ့အစဉ်အတိုင်း၊ Response ပြန်လာတဲ့အခါ ပြောင်းပြန်အစဉ်အတိုင်း အလုပ်လုပ်တယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/middleware?view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၁၁။ Middleware အစဉ်ကို လက်တွေ့စမ်းမယ်

`Program.cs` ကို ဒီ Code အပြည့်အစုံနဲ့ အစားထိုးပါ—

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.Logger.LogInformation(
    "Application started in {Environment}",
    app.Environment.EnvironmentName);

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    app.Logger.LogInformation(
        "A: Before {Method} {Path}",
        context.Request.Method,
        context.Request.Path);

    await next(context);

    app.Logger.LogInformation(
        "A: After {StatusCode}",
        context.Response.StatusCode);
});

app.Use(async (context, next) =>
{
    app.Logger.LogInformation("B: Before");

    await next(context);

    app.Logger.LogInformation("B: After");
});

app.MapControllers();

app.Run();
```

API ကို Restart လုပ်ပါ—

```powershell
dotnet run --project AuthCourse.Api --launch-profile https
```

ပြီးရင်—

```powershell
curl.exe -i https://localhost:7100/api/status
```

ခေါ်ပါ။

Response—

```json
{
  "application": "AuthCourse.Api - Development",
  "status": "Running"
}
```

Terminal Log ထဲမှာ အဓိက ဒီအစဉ်ကို တွေ့ရမယ်—

```text
A: Before GET /api/status
B: Before
B: After
A: After 200
```

ဒီအစဉ်ထဲက **`B: Before` နဲ့ `B: After` ကြားမှာ Controller Action အလုပ်လုပ်သွားတာ** ပါ။

ဒီ `After` Logs တွေက နောက် Pipeline အောင်မြင်စွာ ပြန်လာတဲ့အခါ အလုပ်လုပ်တယ်။ Exception တက်သွားရင် အမြဲအလုပ်လုပ်မယ်လို့ မယူဆရပါဘူး။ အဲဒီလိုအခြေအနေအတွက် `try/finally` နဲ့ Exception Handling ကို နောက်ပိုင်းသင်မယ်။

### ၁၂။ Startup Code နဲ့ Request Code ကို စမ်းကြည့်ခြင်း

ဒီ Code—

```csharp
app.Logger.LogInformation(
    "Application started in {Environment}",
    app.Environment.EnvironmentName);
```

က App Startup မှာ အလုပ်လုပ်တယ်။

ဒါပေမယ့် `app.Use(...)` ထဲက—

```csharp
app.Logger.LogInformation("B: Before");
```

က Request ဝင်တိုင်း အလုပ်လုပ်တယ်။

`/api/status` ကို သုံးခါခေါ်ကြည့်ပါ။

- Startup Log က App Run တစ်ခါအတွက် တစ်ခါပဲ ထွက်မယ်။
- A နဲ့ B Logs က Request တစ်ခုစီအတွက် ထွက်မယ်။

**Lambda ထဲက Code ကို Startup မှာ ချက်ချင်း Run တာမဟုတ်ဘဲ Request အတွက် Register လုပ်ထားတာ** ဆိုတာ ဒီနေရာမှာ သဘောပေါက်ဖို့ အရေးကြီးတယ်။

### ၁၃။ Short-circuit ဆိုတာဘာလဲ

**နောက် Middleware ကို မပို့ဘဲ လက်ရှိ Middleware က Response ပြန်ပေးလိုက်တာကို Short-circuit လို့ ခေါ်တယ်။**

အခုစမ်းဖို့ B Middleware ကို ဒီလို ပြင်ပါ—

```csharp
app.Use(async (context, next) =>
{
    app.Logger.LogInformation("B: Before");

    if (context.Request.Path == "/api/status")
    {
        context.Response.StatusCode =
            StatusCodes.Status503ServiceUnavailable;

        await context.Response.WriteAsJsonAsync(new
        {
            Message = "Temporarily unavailable"
        });

        app.Logger.LogInformation("B: Request stopped");

        return;
    }

    await next(context);

    app.Logger.LogInformation("B: After");
});
```

Restart လုပ်ပြီး—

```powershell
curl.exe -i https://localhost:7100/api/status
```

ခေါ်ပါ။

ရသင့်တဲ့ Response—

```http
HTTP/1.1 503 Service Unavailable
Content-Type: application/json; charset=utf-8

{"message":"Temporarily unavailable"}
```

Log အစဉ်—

```text
A: Before GET /api/status
B: Before
B: Request stopped
A: After 503
```

ဒီ Request အတွက်—

- B က Response ပြန်ပေးတယ်။
- B က `next(context)` မခေါ်ဘူး။
- Controller Action ကို မရောက်ဘူး။
- အပြင်က A Middleware ဆီတော့ ပြန်ရောက်တယ်။

ဒါက Middleware တစ်ခုက Request Flow ကို ရပ်နိုင်ပုံပါ။

**စမ်းပြီးရင် B ကို အရင် Before / After ပုံစံ ပြန်ထားပါ။** နောက်သင်ခန်းစာအတွက် `/api/status` က `200` ပြန်ပေးနေစေရမယ်။

### ၁၄။ Middleware Order ဘာကြောင့် အရေးကြီးလဲ

Auth ထည့်တဲ့အခါ ဒီအစဉ်ကို အသုံးပြုမယ်—

```csharp
app.UseAuthentication();
app.UseAuthorization();
```

အဓိကအကြောင်းရင်းက—

1. Authentication က Request ပို့သူရဲ့ Identity ကို သတ်မှတ်တယ်။
2. Authorization က အဲဒီ Identity နဲ့ Endpoint Permission ကို စစ်တယ်။

ပုံမှန် Pipeline မှာ CORS၊ Authentication၊ Authorization ကို အဲဒီအစဉ်နဲ့ စီရတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/middleware?view=aspnetcore-10.0&utm_source=chatgpt.com)

ဒါပေမယ့် **အခု Project မှာ Auth Services မထည့်ရသေးလို့ ဒီ Code နှစ်ကြောင်းကို မထည့်သေးပါနဲ့။** အခုက Order ရဲ့ အကြောင်းရင်းကို နားလည်ဖို့ ရှင်းပြတာပါ။

Exception Handling Middleware ကလည်း ကိုယ်ဖမ်းချင်တဲ့ နောက် Middleware တွေရဲ့ Exceptions ကို ဖမ်းနိုင်အောင် ရှေ့မှာ ရှိဖို့လိုတယ်။

### ၁၅။ `MapControllers()` နဲ့ Routing

```csharp
app.MapControllers();
```

က Controller Routes တွေကို Register လုပ်တယ်။ **ဒီတစ်ကြောင်း Run ချိန်မှာ Controller Actions အကုန်ကို ခေါ်တာမဟုတ်ပါဘူး။**

Request ဝင်လာတဲ့အခါ Framework က သင့်တော်တဲ့ Endpoint ရွေးပြီး Action ကို Execute လုပ်တယ်။

အခု `WebApplication` ပုံစံမှာ လိုအပ်တဲ့ Routing နဲ့ Endpoint Middleware ကို Framework က ထည့်ပေးနိုင်တာကြောင့် အခြေခံ Project မှာ `UseRouting()` ကို Explicit မရေးထားလည်း အလုပ်လုပ်တယ်။ Endpoint Metadata ကို အသုံးပြုတဲ့ Middleware တွေ ထည့်လာတဲ့အခါ Placement ကို ပိုအသေးစိတ်စီမံမယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/webapplication?view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၁၆။ `app.Run()` နှစ်မျိုး မရောပါနဲ့

အခုသုံးနေတာ—

```csharp
app.Run();
```

က **Application ကို စတင် Run ဖို့** ဖြစ်တယ်။

ဒါနဲ့မတူတဲ့—

```csharp
app.Run(async context =>
{
    await context.Response.WriteAsync("Hello");
});
```

က **နောက် Component ကို ဆက်မပို့တဲ့ Terminal Request Handler ကို Register လုပ်တာ** ပါ။

ဒီအခန်းရဲ့ Project မှာ အောက်ဆုံးမှာ Argument မပါတဲ့—

```csharp
app.Run();
```

ကိုပဲ ထားမယ်။

### ၁၇။ Response ပြန်လာပြီးမှ Headers ပြင်လို့ရသလား

ဒီလိုရေးတာကို သတိထားရမယ်—

```csharp
await next(context);

context.Response.Headers["X-App-Name"] = "AuthCourse.Api";
```

Endpoint က Response ပို့ပြီးသားဖြစ်ရင် Headers ပြင်လို့ မရတော့နိုင်ဘူး။

နောက် Pipeline မခေါ်ခင် Header ထည့်နိုင်တယ်—

```csharp
context.Response.Headers["X-App-Name"] = "AuthCourse.Api";

await next(context);
```

သို့မဟုတ် Response စပို့ခါနီး အလုပ်လုပ်စေချင်ရင် `Response.OnStarting(...)` ကို အသုံးပြုနိုင်တယ်။ အခုအတွက် **Response စပို့ပြီးနောက် Status Code နဲ့ Headers ကို အလွယ်တကူ ပြင်လို့မရတော့ဘူး** ဆိုတာ မှတ်ထားပါ။

### ၁၈။ ဒီအခန်းပြီးရင် ရှိသင့်တဲ့ Project အခြေအနေ

| File                           | ရှိသင့်တဲ့အရာ                             |
| ------------------------------ | ----------------------------------------- |
| `appsettings.json`             | Application Name နဲ့ Version              |
| `appsettings.Development.json` | Development Name Override                 |
| `StatusController.cs`          | Configuration ကနေ Name / Version ဖတ်ခြင်း |
| `Program.cs`                   | A၊ B Middleware Logs၊ Controllers Setup   |

Endpoint Results—

| Request                   | ရသင့်တဲ့ Result                |
| ------------------------- | ------------------------------ |
| `GET /api/status`         | `200` နဲ့ Development App Name |
| `GET /api/status/version` | `200` နဲ့ `1.0.0`              |
| `GET /api/unknown`        | `404`                          |
| `POST /api/status`        | `405`                          |

### ၁၉။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁ — Configuration**

`appsettings.json` ထဲမှာ—

```json
"Version": "1.0.0"
```

နဲ့ `appsettings.Development.json` ထဲမှာ—

```json
"Version": "1.1.0-dev"
```

ရှိတယ်ဆိုရင် Development မှာ ဘာတန်ဖိုးရမလဲ။

**လေ့ကျင့်ခန်း ၂ — Pipeline Order**

Middleware C ကို B အောက်မှာ ထပ်ထည့်ပါ—

```csharp
app.Use(async (context, next) =>
{
    app.Logger.LogInformation("C: Before");

    await next(context);

    app.Logger.LogInformation("C: After");
});
```

A၊ B၊ C တို့ရဲ့ Log အစဉ်ကို အရင်ခန့်မှန်းပြီး `/api/status` ခေါ်စမ်းပါ။

**လေ့ကျင့်ခန်း ၃ — Short-circuit**

B Middleware က `next(context)` မခေါ်ဘဲ Response ပြန်လိုက်ရင်—

1. C အလုပ်လုပ်မလား။
2. Controller Action အလုပ်လုပ်မလား။
3. A ရဲ့ `After` Code အလုပ်လုပ်မလား။

**လေ့ကျင့်ခန်း ၄ — Startup**

Startup နေရာမှာရေးထားတဲ့ Log က Browser Refresh လုပ်တိုင်း ထွက်မလား။ ဘာကြောင့်လဲ။

### လေ့ကျင့်ခန်း အဖြေများ

**၁။** `1.1.0-dev` ရမယ်။ Environment-specific Configuration က တူညီတဲ့ Key ကို Override လုပ်လို့ပါ။

**၂။** ပုံမှန်အောင်မြင်တဲ့ Request မှာ—

```text
A: Before
B: Before
C: Before
C: After
B: After
A: After
```

**၃။**

- C မအလုပ်လုပ်ဘူး။
- Controller Action မအလုပ်လုပ်ဘူး။
- B က ပုံမှန်ပြီးဆုံးပြန်လာရင် A ရဲ့ `After` အလုပ်လုပ်တယ်။

**၄။** မထွက်ပါဘူး။ Startup Code က App စတင်ချိန်မှာ အလုပ်လုပ်ပြီး Browser Refresh က Request အသစ်ပို့တာ ဖြစ်လို့ပါ။

နောက် **“Next”** ဆိုရင် **သင်ခန်းစာ ၆ — Controllers၊ Routing၊ Model Binding နဲ့ DTOs** ကို ဆက်သင်မယ်။
