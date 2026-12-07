## သင်ခန်းစာ ၄ — .NET 10 Web API Project တည်ဆောက်ခြင်း

ဒီအခန်းပြီးရင် **Controllers သုံးတဲ့ .NET 10 Web API project တစ်ခုရှိပြီး ကိုယ်ရေးထားတဲ့ Endpoint ကို Browser ကနေ ခေါ်နိုင်မယ်။**

ဒီသင်ရိုးအတွက် Project အသစ်ကို **`AuthCourse.Api`** လို့ ခေါ်မယ်။ သင်ခန်းစာတွေကို အစဉ်လိုက် လေ့ကျင့်နိုင်ဖို့ သီးခြား `AuthCourse` Folder တစ်ခုမှာ တည်ဆောက်မယ်။

### ၁။ ဒီအခန်းမှာ တည်ဆောက်မယ့်အရာ

ပထမဆုံး ဒီ Endpoint ကို ရေးမယ်—

```http
GET /api/status
```

ရသင့်တဲ့ Response—

```json
{
  "application": "AuthCourse.Api",
  "status": "Running"
}
```

အခုအဆင့်မှာ Database နဲ့ Auth မထည့်သေးပါဘူး။ **Project တည်ဆောက်ခြင်း → Server Run ခြင်း → Request လက်ခံခြင်း → JSON ပြန်ပို့ခြင်း** ကို အရင်လုပ်မယ်။

### ၂။ .NET SDK စစ်ခြင်း

Windows Terminal သို့မဟုတ် PowerShell ဖွင့်ပြီး—

```powershell
dotnet --list-sdks
```

Run ပါ။

Output ထဲမှာ ဒီလို `10.0.xxx` တစ်ခု ပါရမယ်—

```text
10.0.xxx [C:\Program Files\dotnet\sdk]
```

`xxx` နေရာက Installed SDK Version အလိုက် ကွာမယ်။

လက်ရှိ Folder မှာ ဘယ် SDK ကို ရွေးအသုံးပြုနေလဲ စစ်ဖို့—

```powershell
dotnet --version
```

**SDK နဲ့ Runtime ကွာခြားချက်**

| အရာ     | တာဝန်                                            |
| ------- | ------------------------------------------------ |
| SDK     | Project ဖန်တီး၊ Build လုပ်၊ Development လုပ်ဖို့ |
| Runtime | Build လုပ်ပြီးသား App ကို Run ဖို့               |

ဒီ Course လိုက်ရေးဖို့ **.NET 10 SDK** လိုတယ်။ SDK 11 သို့မဟုတ် Runtime တစ်ခုတည်း ရှိရုံနဲ့ ဒီအခန်းရဲ့ Setup အတွက် မလုံလောက်ပါဘူး။ .NET 10 SDK မရှိသေးရင် [Microsoft ရဲ့ .NET 10 Download စာမျက်နှာ](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) ကနေ Windows အတွက် သင့်လျော်တဲ့ **SDK** ကို တပ်ဆင်ပါ။ တပ်ဆင်ပြီးရင် Terminal အသစ်ဖွင့်ပြီး `dotnet --list-sdks` နဲ့ ပြန်စစ်ပါ။

.NET SDK Versions များကို စက်တစ်လုံးတည်းမှာ တွဲတင်ထားနိုင်တယ်။ SDK 11 ရှိပြီးသားဖြစ်လည်း ဖယ်ရှားရန် မလိုပါဘူး။ သို့သော် `global.json` မရှိရင် CLI က ပုံမှန်အားဖြင့် Installed SDK များထဲက အမြင့်ဆုံး Version ကို ရွေးနိုင်တာကြောင့် Project Folder အတွက် SDK ကို နောက်အဆင့်မှာ သတ်မှတ်မယ်။

### ၃။ Project ဖန်တီးခြင်း

Visual Studio နဲ့လည်း Project ဖန်တီးနိုင်ပေမယ့် ဒီအခန်းမှာ **Terminal Commands နဲ့ တစ်သမတ်တည်း ဖန်တီးမယ်။** ပြီးရင် Visual Studio မှာ ဖွင့်မယ်။

သင့်စက်မှာ `D:\Developer` Folder ရှိတယ်ဆိုရင် အဲဒီ Folder အောက်မှာ စမယ်။ မရှိရင် ကိုယ်အဆင်ပြေတဲ့ Parent Folder ကို ရွေးပါ။

Command တစ်ခုချင်း Run ပါ—

```powershell
cd D:\Developer
```

```powershell
mkdir AuthCourse
```

```powershell
cd AuthCourse
```

#### Project အတွက် .NET 10 SDK ကို သတ်မှတ်မယ်

Solution မဖန်တီးခင် `AuthCourse` Folder အတွင်း `global.json` ဖိုင် ဖန်တီးပြီး အောက်ပါ Content ကို ထည့်ပါ—

```json
{
  "sdk": {
    "version": "10.0.100",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
```

| Setting | အဓိပ္ပါယ် |
| --- | --- |
| `version: 10.0.100` | .NET 10 SDK အတွက် အနည်းဆုံး အခြေခံ Version ကို သတ်မှတ်တယ် |
| `rollForward: latestFeature` | စက်မှာရှိတဲ့ 10.0 SDK များထဲက သင့်လျော်သော နောက်ဆုံး Feature Band နဲ့ Patch ကို ရွေးခွင့်ပြုတယ်။ SDK 11 ကို မရွေးဘူး |
| `allowPrerelease: false` | Preview / Prerelease SDK များကို မရွေးဘူး |

`10.0.100` ကို တိတိကျကျ တပ်ဆင်ထားဖို့ မလိုပါဘူး။ ဒီ Policy နဲ့ ကိုက်ညီတဲ့ ပိုသစ်သော Stable `10.0.xxx` SDK ရှိရင် အသုံးပြုနိုင်တယ်။ SDK Version ကို ရွေးတာဖြစ်ပြီး Project ရဲ့ Target Framework ကို အစားမထိုးပါဘူး။ [Microsoft Learn — global.json](https://learn.microsoft.com/en-us/dotnet/core/tools/global-json)

`AuthCourse` Folder အတွင်းကနေ ထပ်စစ်ပါ—

```powershell
dotnet --version
```

Output က `10.0.xxx` ဖြစ်ရမယ်။ `A compatible .NET SDK was not found` လို Error ပြရင် Stable .NET 10 SDK တပ်ဆင်ထားမထား စစ်ပါ။ `global.json` က SDK ကို Download သို့မဟုတ် Install လုပ်မပေးပါဘူး။

ဒီဖိုင်ကို Solution နဲ့အတူ ထားမယ်။ နောက် Git Lab မှာလည်း Commit လုပ်ထားမယ်။ ဒါမှ Project ကို လေ့လာသူများက တူညီတဲ့ SDK Major/Minor Version ကို အသုံးပြုနိုင်မယ်။

Solution ဖန်တီးမယ်—

```powershell
dotnet new sln -n AuthCourse
```

.NET 10 SDK မှာ ဒီ Command က Default အနေနဲ့ **`AuthCourse.slnx`** ဖန်တီးပေးတယ်။ Solution က Projects တွေကို စုစည်းထားတဲ့ File ပါ။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/10.0/dotnet-new-sln-slnx-default?utm_source=chatgpt.com)

Controllers သုံးတဲ့ Web API Project ဖန်တီးမယ်—

```powershell
dotnet new webapi --use-controllers -f net10.0 -n AuthCourse.Api
```

`--use-controllers` က Controllers ပုံစံ Project ဖန်တီးဖို့ဖြစ်တယ်။ Microsoft ရဲ့ Controller-based API Tutorial မှာလည်း ဒီ Option သုံးထားပါတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-10.0&utm_source=chatgpt.com)

Command ထဲက အစိတ်အပိုင်းတွေ—

| အစိတ်အပိုင်း        | အဓိပ္ပါယ်                  |
| ------------------- | -------------------------- |
| `dotnet new`        | Template ကနေ အသစ်ဖန်တီးမယ် |
| `webapi`            | Web API Template သုံးမယ်   |
| `--use-controllers` | Controllers သုံးမယ်        |
| `-f net10.0`        | .NET 10 ကို Target လုပ်မယ် |
| `-n AuthCourse.Api` | Project အမည်သတ်မှတ်မယ်     |

Project ကို Solution ထဲ ထည့်မယ်—

```powershell
dotnet sln AuthCourse.slnx add AuthCourse.Api/AuthCourse.Api.csproj
```

Build လုပ်မယ်—

```powershell
dotnet build
```

အောင်မြင်ရင် Output ထဲမှာ—

```text
Build succeeded.
```

တွေ့ရမယ်။

### ၄။ Solution နဲ့ Project ကွာခြားချက်

ဒီအချိန်မှာ အရေးကြီးတဲ့ File နှစ်ခုရှိတယ်—

| File                    | တာဝန်                                                 |
| ----------------------- | ----------------------------------------------------- |
| `AuthCourse.slnx`       | Solution ထဲက Projects တွေကို စုစည်းထားခြင်း           |
| `AuthCourse.Api.csproj` | API Project ရဲ့ Framework၊ Package နဲ့ Build Settings |

Solution တစ်ခုထဲမှာ Projects အများကြီး ပါနိုင်တယ်။ ဥပမာ နောက်ပိုင်း Test Project ထပ်ထည့်နိုင်တယ်။

`AuthCourse.Api/AuthCourse.Api.csproj` ကို ဖွင့်ပြီး Target Framework ကိုလည်း စစ်ပါ—

```xml
<TargetFramework>net10.0</TargetFramework>
```

`global.json` က **Build Tools အတွက် SDK Version** ကို ရွေးပေးပြီး `TargetFramework` က **Project က Target လုပ်မယ့် .NET Version** ကို သတ်မှတ်ပေးတယ်။ ဒီသင်ရိုးမှာ နှစ်ခုလုံးကို .NET 10 အပေါ် အခြေခံထားမယ်။

အခုတော့ **API Project တစ်ခုတည်းနဲ့ စမယ်။** Service၊ Repository စတာတွေကို ဒီ Project အတွင်းမှာ တာဝန်ခွဲပြီး ရေးသွားမယ်။

### ၅။ Visual Studio မှာ ဖွင့်ခြင်း

Visual Studio ကနေ—

1. **Open a project or solution** ကို ရွေးပါ။
2. `D:\Developer\AuthCourse\AuthCourse.slnx` ကို ဖွင့်ပါ။
3. Solution Explorer ထဲမှာ `AuthCourse.Api` ကို တွေ့ရမယ်။

ဒီအခန်းက Command တွေကို Visual Studio သို့မဟုတ် VS Code သုံးသုံး Terminal ကနေ လိုက်လုပ်နိုင်ပါတယ်။

### ၆။ Project ထဲက အရေးကြီးတဲ့ Files

Template Version အလိုက် Files အနည်းငယ် ကွာနိုင်ပေမယ့် အဓိကတွေက—

| File / Folder                    | တာဝန်                                  |
| -------------------------------- | -------------------------------------- |
| `Program.cs`                     | App Configuration နဲ့ Request Pipeline |
| `Controllers`                    | Request လက်ခံတဲ့ Controller Classes    |
| `appsettings.json`               | App Configuration                      |
| `appsettings.Development.json`   | Development အတွက် Configuration        |
| `Properties/launchSettings.json` | Local Run Profile နဲ့ Port Settings    |
| `AuthCourse.Api.csproj`          | Project Settings နဲ့ Packages          |

Weather Forecast Sample ပါလာရင်—

- `Controllers/WeatherForecastController.cs`
- `WeatherForecast.cs`

တို့ကို ဖျက်နိုင်တယ်။ ဒီ Course မှာ ကိုယ်ရေးတဲ့ Controller နဲ့ စမယ်။

### ၇။ `Program.cs` ကို ရေးခြင်း

`Program.cs` ရဲ့ Content ကို အောက်ပါအတိုင်း အစားထိုးပါ—

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
```

ဒီ Code က Controllers သုံးဖို့ လိုအပ်တဲ့ အခြေခံ App Setup ပါ။

**တစ်ကြောင်းချင်း နားလည်ကြည့်မယ်။**

#### `WebApplication.CreateBuilder(args)`

```csharp
var builder = WebApplication.CreateBuilder(args);
```

App တည်ဆောက်ဖို့ Builder ဖန်တီးတယ်။ Configuration၊ Logging နဲ့ Services စတာတွေ ပြင်ဆင်ဖို့ အသုံးပြုမယ်။

#### `AddControllers()`

```csharp
builder.Services.AddControllers();
```

Controller-based API အတွက် လိုအပ်တဲ့ Services တွေ Register လုပ်တယ်။

#### `Build()`

```csharp
var app = builder.Build();
```

ပြင်ဆင်ထားတဲ့ Builder ကနေ Web Application တည်ဆောက်တယ်။

#### `UseHttpsRedirection()`

```csharp
app.UseHttpsRedirection();
```

HTTP Request ကို HTTPS ဘက် Redirect လုပ်ပေးဖို့ Middleware ထည့်တယ်။ **HTTPS Certificate နဲ့ Listener ကို ဒီတစ်ကြောင်းက ဖန်တီးပေးတာမဟုတ်ပါဘူး။**

#### `MapControllers()`

```csharp
app.MapControllers();
```

Controller ထဲက Route သတ်မှတ်ချက်တွေကို App ရဲ့ Endpoints အဖြစ် ချိတ်ဆက်တယ်။

#### `Run()`

```csharp
app.Run();
```

App ကို စတင် Run ပြီး Requests တွေ လက်ခံစေတယ်။

နောက်သင်ခန်းစာမှာ `Program.cs` နဲ့ Pipeline ကို ပိုအသေးစိတ် လေ့လာမယ်။

### ၈။ ပထမဆုံး Controller ရေးခြင်း

`Controllers` Folder ထဲမှာ **`StatusController.cs`** ဖန်တီးပါ။

```csharp
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Application = "AuthCourse.Api",
            Status = "Running"
        });
    }
}
```

ဒီ Controller က—

```http
GET /api/status
```

ကို လက်ခံမယ်။

#### `ControllerBase`

```csharp
public sealed class StatusController : ControllerBase
```

API Controller အတွက် Base Class ပါ။ `Ok()`၊ `NotFound()`၊ `BadRequest()` လို Response Helpers တွေ ပေးတယ်။

HTML View ပြဖို့ မလိုတဲ့ API Controller မှာ `ControllerBase` ကို သုံးမယ်။

#### `[ApiController]`

```csharp
[ApiController]
```

API အတွက် အသုံးဝင်တဲ့ Model Binding နဲ့ Validation ဆိုင်ရာ Behaviors တွေ ပေးတယ်။ အသေးစိတ်ကို DTO နဲ့ Validation အခန်းမှာ သင်မယ်။

#### `[Route("api/status")]`

```csharp
[Route("api/status")]
```

ဒီ Controller ရဲ့ Route ကို သတ်မှတ်တယ်။

#### `[HttpGet]`

```csharp
[HttpGet]
```

အောက်က Method က GET Request ကို လက်ခံမယ်လို့ သတ်မှတ်တယ်။

Controller Route နဲ့ ပေါင်းလိုက်ရင်—

```http
GET /api/status
```

ဖြစ်တယ်။

#### `IActionResult`

```csharp
public IActionResult Get()
```

HTTP Result အမျိုးမျိုး ပြန်ပေးနိုင်တဲ့ Return Type ပါ။

#### `Ok(...)`

```csharp
return Ok(new
{
    Application = "AuthCourse.Api",
    Status = "Running"
});
```

`200 OK` နဲ့ Object ကို ပြန်ပေးတယ်။ Default JSON Settings အရ Response မှာ Property Names ကို camelCase နဲ့ ရမယ်—

```json
{
  "application": "AuthCourse.Api",
  "status": "Running"
}
```

ဒီမှာ `new { ... }` က **Anonymous Object** ဖန်တီးတာပါ။ နောက်ပိုင်း Business Endpoints တွေမှာ သတ်မှတ်ထားတဲ့ Response DTO Classes သုံးသွားမယ်။

### ၉။ Local HTTPS Settings သတ်မှတ်ခြင်း

`Properties/launchSettings.json` ကို ဒီအတိုင်း အစားထိုးပါ—

```json
{
  "profiles": {
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "https://localhost:7100;http://localhost:5100",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

ဒီ Settings မှာ—

| Setting                | အဓိပ္ပါယ်                            |
| ---------------------- | ------------------------------------ |
| `https`                | Run Profile အမည်                     |
| `launchBrowser: false` | Run ချိန် Browser အလိုအလျောက် မဖွင့် |
| `applicationUrl`       | Local HTTP / HTTPS Addresses         |
| `Development`          | Development Environment သုံးမယ်      |

`launchSettings.json` က **Local Development အတွက် Settings** ပါ။ Production Deployment Configuration အဖြစ် အသုံးမပြုပါဘူး။

**Port `7100` ကို အခြား API က အသုံးပြုနေပြီဆိုရင်** ဒီအခန်းအတွက် အဲဒီ API ကို ရပ်ထားပါ။ သို့မဟုတ် `7101` လို Port ပြောင်းပြီး အောက်က Test URL တွေကိုပါ လိုက်ပြောင်းပါ။

Development Certificate ကို Trust လုပ်ဖို့ Terminal မှာ—

```powershell
dotnet dev-certs https --trust
```

Run ပါ။ Windows က Certificate Trust Confirmation ပြရင် ကိုယ့် Local Development Certificate ဖြစ်ကြောင်း စစ်ပြီး လက်ခံပါ။

### ၁၀။ API ကို Run ခြင်း

Terminal က `AuthCourse` Folder မှာရှိနေတယ်ဆိုရင်—

```powershell
dotnet run --project AuthCourse.Api --launch-profile https
```

Run ပါ။

Output မှာ ဒီလို Addresses တွေ တွေ့ရမယ်—

```text
Now listening on: https://localhost:7100
Now listening on: http://localhost:5100
```

**အဲဒီ Terminal ကို ဖွင့်ထားရမယ်။** Process ရပ်သွားရင် API က Request လက်ခံတော့မှာ မဟုတ်ပါဘူး။

ရပ်ချင်ရင်—

```text
Ctrl + C
```

နှိပ်ပါ။

### ၁၁။ Browser ကနေ စမ်းခြင်း

Browser မှာ ဒီ URL ကို ဖွင့်ပါ—

```text
https://localhost:7100/api/status
```

ရသင့်တဲ့ Result—

```json
{
  "application": "AuthCourse.Api",
  "status": "Running"
}
```

Browser Address Bar ကနေ URL ဖွင့်တာဟာ ဒီနေရာမှာ **GET Request ပို့တာ** ဖြစ်တယ်။

Server က Request ကို Route နဲ့ Match လုပ်ပြီး `StatusController.Get()` ကို ခေါ်တယ်။ အဲဒီ Method က `200 OK` နဲ့ JSON ပြန်ပေးတယ်။

### ၁၂။ PowerShell ကနေ Status Code ပါ စမ်းခြင်း

API Run နေတဲ့ Terminal ကို မပိတ်ဘဲ **နောက် Terminal တစ်ခု** ဖွင့်ပါ။

```powershell
curl.exe -i https://localhost:7100/api/status
```

`-i` က Response Headers ကိုပါ ပြဖို့ ဖြစ်တယ်။

Output မှာ အဓိက ဒီအချက်တွေ တွေ့ရမယ်—

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8

{"application":"AuthCourse.Api","status":"Running"}
```

Headers နဲ့ JSON Formatting အနည်းငယ် ကွာနိုင်ပါတယ်။

`curl.exe` လို့ ရေးတာက Windows PowerShell ထဲမှာ `curl` ဆိုတဲ့ Alias နဲ့ မရောစေဖို့ပါ။

**Method မှားခေါ်ကြည့်မယ်—**

```powershell
curl.exe -i -X POST https://localhost:7100/api/status
```

ဒီ Route မှာ POST Endpoint မရှိလို့—

```http
405 Method Not Allowed
```

ရသင့်တယ်။

**မရှိတဲ့ Route ခေါ်ကြည့်မယ်—**

```powershell
curl.exe -i https://localhost:7100/api/not-found
```

ဒီ Route မရှိလို့—

```http
404 Not Found
```

ရသင့်တယ်။

အရင်အခန်းက **Method၊ Route နဲ့ Status Code** တွေကို အခု ကိုယ်ရေးထားတဲ့ API မှာ လက်တွေ့တွေ့ပြီ။

### ၁၃။ Root URL မှာ `404` ဖြစ်ရင်

ဒီ URL—

```text
https://localhost:7100/
```

မှာ `404` ရနိုင်တယ်။ အခု Project မှာ `/` Route အတွက် Endpoint မရေးထားလို့ပါ။

API ပျက်နေတာ မဟုတ်ပါဘူး။ ကိုယ်ရေးထားတဲ့—

```text
https://localhost:7100/api/status
```

ကို ခေါ်ရမယ်။

အခု `Program.cs` မှာ OpenAPI နဲ့ Scalar UI Setup မထည့်ထားသေးလို့ `/swagger` သို့မဟုတ် `/scalar` ကိုလည်း အသုံးပြုလို့ မရသေးပါဘူး။ Scalar ကို သင်ခန်းစာ ၉ မှာ ထည့်မယ်။

### ၁၄။ ဖြစ်လေ့ရှိတဲ့ Errors

| ပြဿနာ                          | စစ်ရမယ့်အချက်                                    |
| ------------------------------ | ------------------------------------------------ |
| `dotnet` Command မတွေ့         | SDK Installation နဲ့ Terminal အသစ်ဖွင့်ထားမထား   |
| `net10.0` ကို Build မလုပ်နိုင် | `dotnet --list-sdks` နဲ့ .NET 10 SDK ရှိမရှိ     |
| Address already in use         | Port `7100` / `5100` ကို တခြား App သုံးနေလား     |
| Connection refused             | API Process Run နေလား၊ URL / Port မှန်လား        |
| HTTPS Certificate Error        | `dotnet dev-certs https --trust` Run ပြီးလား     |
| `/api/status` က `404`          | Route၊ `[HttpGet]` နဲ့ `MapControllers()` ရှိလား |
| Root URL က `404`               | `/api/status` ကို ခေါ်ထားလား                     |

Code ပြင်ပြီး Result မပြောင်းရင် API ကို `Ctrl + C` နဲ့ ရပ်ပြီး `dotnet run` ပြန်လုပ်ပါ။

### ၁၅။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁ — Endpoint အသစ် ထည့်ပါ**

`StatusController` ထဲမှာ ဒီ Method ထည့်ပါ—

```csharp
[HttpGet("version")]
public IActionResult GetVersion()
{
    return Ok(new
    {
        Version = "1.0.0"
    });
}
```

Endpoint အပြည့်အစုံက ဘာဖြစ်မလဲ။

Browser နဲ့ ကိုယ်တိုင်စမ်းပြီး ဒီ Response ရမရ စစ်ပါ—

```json
{
  "version": "1.0.0"
}
```

**လေ့ကျင့်ခန်း ၂ — Code တာဝန်ကို ဖြေပါ**

1. `AddControllers()` က ဘာလုပ်ပေးလဲ။
2. `MapControllers()` က ဘာလုပ်ပေးလဲ။
3. `Ok(...)` က ဘယ် Status Code ပြန်ပေးလဲ။
4. `[HttpGet("version")]` ရဲ့ `"version"` က ဘယ် Route နဲ့ ပေါင်းသလဲ။

**လေ့ကျင့်ခန်း ၃ — Result ခန့်မှန်းပြီး စမ်းပါ**

```http
GET /api/status
POST /api/status
GET /api/status/version
GET /api/unknown
```

တစ်ခုစီရဲ့ Status Code ကို ခန့်မှန်းပြီး `curl.exe -i` နဲ့ စစ်ပါ။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**လေ့ကျင့်ခန်း ၁**

```http
GET /api/status/version
```

Controller ရဲ့ `api/status` နဲ့ Method ရဲ့ `version` ပေါင်းထားတာပါ။

**လေ့ကျင့်ခန်း ၂**

1. Controller အတွက် လိုအပ်တဲ့ Services တွေ Register လုပ်တယ်။
2. Controller Routes တွေကို Endpoints အဖြစ် ချိတ်ဆက်တယ်။
3. `200 OK`
4. Controller ရဲ့ `[Route("api/status")]` နဲ့ ပေါင်းတယ်။

**လေ့ကျင့်ခန်း ၃**

| Request                   | ရသင့်တဲ့ Status |
| ------------------------- | --------------- |
| `GET /api/status`         | `200`           |
| `POST /api/status`        | `405`           |
| `GET /api/status/version` | `200`           |
| `GET /api/unknown`        | `404`           |

ဒီအခန်းပြီးချိန်မှာ **Project Build အောင်မြင်ခြင်း၊ API Run နိုင်ခြင်းနဲ့ `/api/status` က JSON ပြန်ပေးခြင်း** သုံးခုကို ကိုယ်တိုင်စမ်းထားပါ။

</details>
