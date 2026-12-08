## သင်ခန်းစာ ၃၃ — Configuration၊ Options Pattern နဲ့ Secrets

အရင်အခန်းတွေမှာ Non-secret Settings ကို appsettings.json နဲ့ Database Connection String ကို User Secrets မှာ သိမ်းခဲ့တယ်။ ယခု Settings တွေကို **Class ဖြင့် ကိုယ်စားပြုခြင်း၊ Startup မှာ စစ်ဆေးခြင်းနဲ့ လိုအပ်တဲ့ Settings ကိုသာ DI မှ ရယူခြင်း** တို့ကို လေ့လာမယ်။ Chapter 32 အထိ Code ကို .NET 10 နဲ့ ဆက်အသုံးပြုမယ်။

### ၁။ ဒီအခန်းပြီးရင် ဘာလုပ်နိုင်မလဲ

- Configuration Priority ကို နားလည်မယ်။
- Options Class နဲ့ Related Settings စုစည်းနိုင်မယ်။
- BindConfiguration နဲ့ ValidateOnStart ကို သုံးနိုင်မယ်။
- IOptions ကို DI မှ ရယူနိုင်မယ်။
- Development နဲ့ Production Secrets ကို ခွဲခြားနိုင်မယ်။

### ၂။ Configuration ဆိုတာဘာလဲ

Environment နဲ့ အသုံးပြုပုံအလိုက် ပြောင်းနိုင်တဲ့ Settings တွေဖြစ်တယ်။ Application Name၊ Version၊ Database Connection၊ Token Lifetime နဲ့ Logging Level တို့ ပါနိုင်တယ်။ Settings အားလုံးက Secret မဟုတ်ဘူး။ Application Name ကို Git မှာ သိမ်းနိုင်ပေမယ့် Database Password ကို မသိမ်းသင့်ဘူး။

### ၃။ Configuration Priority

Default WebApplication.CreateBuilder Setup ရဲ့ Application Configuration Priority ကို အမြင့်ဆုံးမှ အနိမ့်ဆုံးအထိ ကြည့်မယ်။

| Priority | Source |
| --- | --- |
| အမြင့်ဆုံး | Command-line Arguments |
| ↓ | Environment Variables |
| ↓ | User Secrets — Development |
| ↓ | appsettings.{Environment}.json |
| အခြေခံ | appsettings.json |

အပေါ်က Source က အောက်က Value ကို Override လုပ်နိုင်တယ်။ Custom Providers ထည့်ထားရင် Priority ပြန်စဉ်းစားရမယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0)

### ၄။ IConfiguration ကို တိုက်ရိုက်သုံးခြင်း

```csharp
var applicationName =
    configuration["Application:Name"];

var connectionString =
    configuration.GetConnectionString("AuthDatabase");
```

ဒီပုံစံကို သုံးနိုင်ပေမယ့် Related Settings များလာရင် String Keys နေရာများစွာမှာ ထပ်ရေးရနိုင်တယ်။ Options Pattern နဲ့ Class တစ်ခုအဖြစ် စုစည်းမယ်။

### ၅။ Options Pattern

```json
{
  "Application": {
    "Name": "AuthCourse.Api",
    "Version": "1.0.0"
  }
}
```

ကို ApplicationOptions Class နဲ့ ကိုယ်စားပြုပြီး options.Name နဲ့ options.Version အဖြစ် သုံးနိုင်မယ်။ Registration မှာ Settings Validation ကိုပါ သတ်မှတ်နိုင်တယ်။

### ၆။ Controller မှာ လိုအပ်မယ့် Code ကို အရင်ကြည့်မယ်

Development-only Endpoint တစ်ခုနဲ့ Public Application Info ကို ဖတ်စမ်းမယ်။

```http
GET /api/diagnostics/configuration
```

```json
{
  "name": "AuthCourse.Api",
  "version": "1.0.0"
}
```

Controller မှာ နောက်ဆုံး ဒီလိုလိုလာမယ်။

```csharp
var options = applicationOptions.Value;
```

ဒါကြောင့် IOptions<ApplicationOptions> လိုမယ်။ Supporting Types ကို အရင်ရေးမယ်။

### ၇။ Application Options Class

API Project အောက်မှာ Infrastructure/Configuration/ApplicationOptions.cs ဖန်တီးပါ။

```csharp
namespace AuthCourse.Api.Infrastructure.Configuration;

public sealed class ApplicationOptions
{
    public const string SectionName = "Application";

    public string Name { get; set; } = "";

    public string Version { get; set; } = "";
}
```

SectionName ကို တစ်နေရာတည်းမှာ သတ်မှတ်ထားတယ်။ Binder က Public Read/Write Properties တွေကို Configuration Values နဲ့ ဖြည့်မယ်။ Empty Defaults ကို Valid လို့ မယူဘဲ နောက်အဆင့်မှာ စစ်မယ်။

### ၈။ Non-secret Settings ထည့်ခြင်း

appsettings.json ရဲ့ Application Section ကို ဒီအတိုင်းထားပါ။ Existing Logging နဲ့ အခြား Sections မဖျက်ရဘူး။

```json
{
  "Application": {
    "Name": "AuthCourse.Api",
    "Version": "1.0.0"
  }
}
```

Name နဲ့ Version က Secret မဟုတ်လို့ Git မှာ သိမ်းနိုင်တယ်။

### ၉။ Bind နဲ့ Validate လုပ်ခြင်း

Program.cs အပေါ်မှာ—

```csharp
using AuthCourse.Api.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
```

Build မတိုင်မီ—

```csharp
builder.Services
    .AddOptions<ApplicationOptions>()
    .BindConfiguration(ApplicationOptions.SectionName)
    .Validate(
        options =>
            !string.IsNullOrWhiteSpace(options.Name)
            && options.Name.Length <= 100,
        "Application:Name is required and must not exceed 100 characters.")
    .Validate(
        options => Version.TryParse(options.Version, out _),
        "Application:Version must be a valid version.")
    .ValidateOnStart();
```

BindConfiguration က Priority အလိုက် ပေါင်းစည်းထားသော Values ကို Properties နဲ့ ချိတ်တယ်။ Name Required / Length နဲ့ Version Format ကို Validate လုပ်တယ်။ ဒီ Demo က .NET Version.TryParse ဖတ်နိုင်တဲ့ 1.0.0 ပုံစံကို လက်ခံပြီး 1.0.0-beta လို Semantic Version Labels ကို မရည်ရွယ်ဘူး။ ValidateOnStart ကြောင့် Host စတင်ချိန်မှာ မှားသော Settings ကို သိနိုင်မယ်။

### ၁၀။ Request Validation နဲ့ Options Validation

| အချက် | Request Validation | Options Validation |
| --- | --- | --- |
| Data | Client Request | App Settings |
| လက်ရှိနည်း | FluentValidation | Options Validate |
| အချိန် | Request အတွင်း | ဒီအခန်းမှာ Startup |
| Failure | 400 ပြန်နိုင် | Startup ရပ်နိုင် |

Startup OptionsValidationException က HTTP Request မရှိသေးချိန် ဖြစ်နိုင်လို့ Global Handler က Problem Details ပြန်မယ့်အခြေအနေ မဟုတ်ဘူး။

### ၁၁။ Response DTO

Contracts/Diagnostics/ApplicationInfoResponse.cs ဖန်တီးပါ။

```csharp
namespace AuthCourse.Api.Contracts.Diagnostics;

public sealed record ApplicationInfoResponse(
    string Name,
    string Version);
```

Options Object အကုန်မပြန်ဘဲ Public Fields ကိုသာ ရွေးထားတယ်။

### ၁၂။ Controller ဆီ ပြန်လာမယ်

Controllers/ConfigurationDemoController.cs ဖန်တီးပါ။

```csharp
using AuthCourse.Api.Contracts.Diagnostics;
using AuthCourse.Api.Infrastructure.Configuration;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/diagnostics/configuration")]
public sealed class ConfigurationDemoController(
    IOptions<ApplicationOptions> applicationOptions,
    IWebHostEnvironment environment) : ControllerBase
{
    [HttpGet]
    public Results<
        Ok<ApplicationInfoResponse>,
        NotFound> Get()
    {
        if (!environment.IsDevelopment())
        {
            return TypedResults.NotFound();
        }

        var options = applicationOptions.Value;

        var response = new ApplicationInfoResponse(
            options.Name,
            options.Version);

        return TypedResults.Ok(response);
    }
}
```

ဒီ Diagnostic မှာ Business Use Case မရှိလို့ Service / Repository အသစ် မခွဲထားဘူး။ Connection String နဲ့ Secrets မပြန်ရဘူး။

### ၁၃။ Database Options

Infrastructure/Configuration/DatabaseConnectionOptions.cs ဖန်တီးပါ။ Chapter 19 ရဲ့ Key အမည်ကို မပြောင်းဘူး။

```csharp
namespace AuthCourse.Api.Infrastructure.Configuration;

public sealed class DatabaseConnectionOptions
{
    public const string SectionName = "ConnectionStrings";

    public string AuthDatabase { get; set; } = "";
}
```

ConnectionStrings:AuthDatabase က AuthDatabase Property နဲ့ ချိတ်မယ်။ Class ဖြစ်သွားလည်း Value က Secret ဖြစ်နေဆဲပါ။

### ၁၄။ Database Options Registration

```csharp
builder.Services
    .AddOptions<DatabaseConnectionOptions>()
    .BindConfiguration(DatabaseConnectionOptions.SectionName)
    .Validate(
        options =>
            !string.IsNullOrWhiteSpace(options.AuthDatabase),
        "ConnectionStrings:AuthDatabase is required.")
    .ValidateOnStart();
```

Validation Message ထဲ Connection String Value မထည့်ရဘူး။ Message ကနေ Startup Output နဲ့ Log ထဲ Secret မပေါက်ကြားစေဖို့ပါ။

### ၁၅။ NpgsqlDataSource Registration ပြင်ခြင်း

Chapter 19 မှ GetConnectionString နဲ့ဖတ်တဲ့ Block၊ Blank Check နဲ့ Data Source Registration ကို အောက်ပါ Block နဲ့ အစားထိုးပါ။ using Npgsql ရှိရမယ်။

```csharp
builder.Services.AddSingleton<NpgsqlDataSource>(
    serviceProvider =>
    {
        var options = serviceProvider
            .GetRequiredService<
                IOptions<DatabaseConnectionOptions>>()
            .Value;

        var dataSourceBuilder =
            new NpgsqlDataSourceBuilder(
                options.AuthDatabase);

        return dataSourceBuilder.Build();
    });
```

အဟောင်းနဲ့ အသစ် နှစ်ခုမကျန်ရဘူး။ Providers က Values ရယူ၊ Binder က Class ဖြည့်၊ Validator က Rules စစ်၊ Factory က Data Source ဆောက်၊ DbSession က Connection ရယူမယ်။ Value ရှိရုံနဲ့ Database ချိတ်နိုင်ပြီလို့ မဆိုလိုဘူး။ Network၊ Password နဲ့ Permission ကို တကယ့် Connection ဖွင့်ချိန်မှာ စစ်ရမယ်။

### ၁၆။ Development Secrets

Repository Root မှာ—

```powershell
dotnet user-secrets init --project src/AuthCourse.Api
```

UserSecretsId ရှိပြီးသားဆို ထပ်ဖန်တီးရန် မလိုဘူး။ မူလ Key ကိုပဲ သုံးမယ်။

```powershell
dotnet user-secrets set "ConnectionStrings:AuthDatabase" 'Host=127.0.0.1;Port=5433;Database=authcourse;Username=authcourse_app;Password=REPLACE_WITH_LOCAL_APP_PASSWORD;Pooling=true;Maximum Pool Size=20;Timeout=5;Command Timeout=10' --project src/AuthCourse.Api
```

Placeholder ကို Local App Role Password နဲ့ အစားထိုးရမယ်။ တကယ့် Password ထည့်ချိန် Screen Recording မလုပ်ပါနဲ့။ Visual Studio Project ရဲ့ Manage User Secrets ကနေပါ ပြင်နိုင်တယ်။

### ၁၇။ User Secrets ရဲ့ အကန့်အသတ်

Project Folder အပြင်မှာ သိမ်းပြီး UserSecretsId နဲ့ ချိတ်ထားတယ်။ Default Setup မှာ Development အတွက် Load လုပ်တယ်။ Values တွေ Git ထဲ မပါဘူး။ ဒါပေမယ့် Encrypted Production Secret Store မဟုတ်ဘူး။ UserSecretsId ကို .csproj မှာ Commit လုပ်နိုင်ပြီး Secret Values တွေကိုတော့ မတင်ရဘူး။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0)

### ၁၈။ Environment Variable Override

Secret မဟုတ်တဲ့ Name ကိုပဲ စမ်းမယ်။ PowerShell တစ်ခုတည်းမှာ—

```powershell
$env:Application__Name = "AuthCourse Environment Demo"
```

```powershell
dotnet run --project src/AuthCourse.Api --launch-profile https
```

```http
GET /api/diagnostics/configuration
```

မှာ Name အသစ် ရရမယ်။ Application__Name က Application:Name နဲ့ ဆက်စပ်တယ်။ စမ်းပြီး API ကို Ctrl+C နဲ့ရပ်၊ ပြီးမှ—

```powershell
Remove-Item Env:Application__Name
```

လုပ်ပြီး ပြန် Run ပါ။ File ထဲက Name ကို ပြန်ရမယ်။

### ၁၉။ Production Secrets

Production မှာ User Secrets ကို အားမကိုးဘဲ Platform Secret Management သို့မဟုတ် Controlled Secret Store သုံးမယ်။ Environment Key က ConnectionStrings__AuthDatabase ဖြစ်နိုင်တယ်။ Environment Variable က အလိုအလျောက် Encryption မပေးဘူး။ Platform Access Control နဲ့ Secret Injection ကိုပါ စဉ်းစားရမယ်။ Production Secret ကို Development မှာ မသုံးရဘူး။

### ၂၀။ .env ကို အလိုအလျောက် ဖတ်သလား

Default ASP.NET Core က .env File ရှိရုံနဲ့ မဖတ်ဘူး။ Docker Compose ရဲ့ .env အသုံးပြုပုံနဲ့ Application Environment Variables ဖတ်ပုံကို မရောရဘူး။ Compose က Values ကို Container Environment ထဲ ပို့ပေးမှ App က Environment Variables အဖြစ် ဖတ်နိုင်မယ်။ ဒီသင်ရိုးမှာ Non-secret ကို appsettings၊ Local Secrets ကို User Secrets မှာ ဆက်ထားမယ်။

### ၂၁။ IOptions Types နှိုင်းယှဉ်ခြင်း

| Type | Lifetime | အသုံး |
| --- | --- | --- |
| IOptions<T> | Singleton | Cached Value |
| IOptionsSnapshot<T> | Scoped | Scope အတွက် Snapshot |
| IOptionsMonitor<T> | Singleton | Current Value နဲ့ Change Notifications |

Reload က Provider ပေါ်မူတည်တယ်။ ဒီအခန်းမှာ IOptions သုံးပြီး Settings ပြောင်းရင် API Restart လုပ်မယ်။ Singleton NpgsqlDataSource က Options Monitor ထည့်ရုံနဲ့ Pool ပြန်မဆောက်ဘူး။ Database Credentials ပြောင်းခြင်းအတွက် Lifecycle ကို သီးခြားစီမံရမယ်။

### ၂၂။ Startup Validation စမ်းခြင်း

Name ကို Higher-priority Source တစ်ခုက Override မလုပ်ထားကြောင်း စစ်ပြီး appsettings ရဲ့ Name ကို ယာယီ အလွတ်ထားပါ။

```json
{
  "Application": {
    "Name": "",
    "Version": "1.0.0"
  }
}
```

Restart လုပ်ရင် Startup Validation မအောင်မြင်ရဘူး။ ဒါက HTTP 400 မဟုတ်ဘဲ Host စတင်မရခြင်းဖြစ်တယ်။ စမ်းပြီး AuthCourse.Api ကို ပြန်ထားပါ။

### ၂၃။ Database Flow ပြန်စမ်းခြင်း

```http
GET /api/diagnostics/database
```

ကို ခေါ်ပြီး Connection စစ်ပါ။ ပြီးရင် Item Create လုပ်ပါ။

```json
{
  "name": "Options Configuration Demo",
  "isEnabled": true
}
```

201 ရခြင်း၊ Item နဲ့ Audit သိမ်းခြင်း၊ Log ထဲ Connection String မပါခြင်းနဲ့ Transaction Flow မပျက်ခြင်းတို့ကို စစ်ပါ။

### ၂၄။ Common Mistakes

| ပြဿနာ | စစ်ရန် |
| --- | --- |
| Properties အလွတ် | Section / Property Names ကိုက်သလား |
| Options Resolve မရ | Registration ရှိသလား |
| Connection String မရှိ | User Secrets Key နဲ့ Environment မှန်သလား |
| JSON ပြင်လည်း မပြောင်း | Higher-priority Override ရှိသလား |
| Data Source နှစ်ခု | အဟောင်းကို အစားထိုးပြီးပြီလား |
| Secret Response ပါ | DTO က Public Fields ပဲလား |
| .env မဖတ် | Provider / Container Environment ချိတ်သလား |
| Global Handler မရောက် | Startup အချိန် Failure လား |
| Error ထဲ Password ပါ | Validation Message မှာ Value ထည့်မိသလား |

### ၂၅။ လေ့ကျင့်ခန်းများ

1. Application__Name Override ကို စမ်းပြီး ပြန်ဖယ်ပါ။
2. Version ကို not-a-version လို့ ယာယီပြောင်းပြီး Startup Validation စမ်းပါ။ ပြီးရင် ပြန်ပြင်ပါ။
3. Repo မှာ Password=၊ SecretKey၊ Authorization နဲ့ ConnectionStrings ကို ရှာပြီး တကယ့် Values ပါမပါ စစ်ပါ။ Key အမည်ရှိခြင်းနဲ့ Secret Value ပါခြင်းကို ခွဲပါ။

### ၂၆။ ပြီးဆုံးမှု Checklist

- [ ] Application နဲ့ Database Options ရှိပြီ။
- [ ] BindConfiguration နဲ့ ValidateOnStart ချိတ်ထားတယ်။
- [ ] Public Diagnostic Endpoint အလုပ်လုပ်တယ်။
- [ ] Data Source Registration အဟောင်းကို အစားထိုးထားတယ်။
- [ ] Connection String ကို User Secrets မှာ ထားတယ်။
- [ ] Override နဲ့ Invalid Settings ကို စမ်းပြီးပြီ။
- [ ] Database / Item / Audit Flow ဆက်အလုပ်လုပ်တယ်။
- [ ] Secrets ကို Response၊ Log နဲ့ Git ထဲ မထည့်ထားဘူး။

Settings တွေကို Typed Options နဲ့ စုစည်း၊ Startup မှာ စစ်ဆေးပြီး Secrets ကို Source နဲ့ ခွဲထားနိုင်ပြီ။ ဤ Code ကို လက်ရှိ Project ပေါ်တွင် Build/Run စမ်းသပ်ထားခြင်း မရှိသေးပါ။ လေ့ကျင့်ခန်းများအတိုင်း အတည်ပြုရန် လိုအပ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 34 — User CRUD ကို အရင်တည်ဆောက်ပြီး Data Flow နားလည်ခြင်း** ကို ဆက်လေ့လာမယ်။

### References

- [Microsoft Learn — Options](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0)
- [Microsoft Learn — Configuration](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0)
- [Microsoft Learn — Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0)

[သင်ရိုးစာရင်း](./00-Tableof_Contents.md) · [အရင်အခန်း — Chapter 32](./32-Chapter%2032.md)
