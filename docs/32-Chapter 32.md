## သင်ခန်းစာ ၃၂ — Logging နဲ့ Sensitive Data ကို ထိန်းသိမ်းခြင်း

အရင်အခန်းမှာ Client ဆီ Internal Error Details မပို့ဘဲ Problem Details ပြန်ပေးခဲ့တယ်။ ဒါပေမယ့် **Server Log ထဲမှာလည်း Password၊ Token နဲ့ ကိုယ်ရေးအချက်အလက်တွေ မတော်တဆ ပါသွားနိုင်တယ်။**

ဒီအခန်းမှာ Application ကို စစ်ဆေးနိုင်ဖို့ Logging ထည့်ပြီး မသိမ်းသင့်တဲ့ Data တွေကို ကန့်သတ်မယ်။ Chapter 31 အထိ Code ကို .NET 10 နဲ့ ဆက်အသုံးပြုမယ်။

### ၁။ ဒီအခန်းပြီးရင် ဘာလုပ်နိုင်မလဲ

- `ILogger<T>` နဲ့ Events မှတ်တမ်းတင်နိုင်မယ်။
- Log Levels နဲ့ Structured Logging ကို အသုံးပြုနိုင်မယ်။
- Environment အလိုက် Log Level သတ်မှတ်နိုင်မယ်။
- Sensitive Data ပါဝင်မှုကို စစ်ဆေးနိုင်မယ်။
- Client Error နဲ့ Log ကို Trace ID ဖြင့် ဆက်စပ်နိုင်မယ်။

### ၂။ Logging ဆိုတာဘာလဲ

Application အလုပ်လုပ်စဉ် ဖြစ်ပေါ်တဲ့ Events တွေကို မှတ်တမ်းတင်ခြင်းဖြစ်တယ်။

```text
Demo item created. ItemId: 42
```

က Item ဖန်တီးအောင်မြင်ကြောင်း ပြတယ်။ အသုံးဝင်တဲ့ Log က ဘာလုပ်ခဲ့သလဲ၊ ဘယ်အချိန်လဲ၊ အောင်မြင်သလား၊ ဘယ် Request / Record နဲ့ ဆက်စပ်သလဲဆိုတာ ဖြေနိုင်သင့်တယ်။ Input အားလုံးကို ကူးသိမ်းရန် မလိုဘူး။

### ၃။ Console.WriteLine အစား ILogger သုံးမယ်

```csharp
logger.LogInformation(
    "Demo item created. ItemId: {ItemId}",
    item.Id);
```

`ILogger<T>` က Levels၊ Categories၊ Structured Properties နဲ့ Provider-based Output တွေကို ပံ့ပိုးတယ်။ `WebApplication.CreateBuilder(args)` က Logging Services နဲ့ Default Providers ပြင်ဆင်ပေးပြီးသားဖြစ်လို့ Package အသစ်မလိုဘူး။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0)

### ၄။ Log Levels ကို နားလည်မယ်

| Level | အသုံးပြုပုံ |
| --- | --- |
| Trace | အသေးစိတ်ဆုံး Diagnostics |
| Debug | Development / Troubleshooting |
| Information | ပုံမှန်လုပ်ဆောင်မှုထဲက အသုံးဝင်သော Event |
| Warning | ပုံမှန်မဟုတ်ပေမယ့် ဆက်လုပ်နိုင်သော အခြေအနေ |
| Error | Operation တစ်ခု မအောင်မြင်ခြင်း |
| Critical | App တစ်ခုလုံးအပေါ် ပြင်းထန်သော Failure |
| None | Log ပိတ်ရန် Filter Setting |

Item Creation Success ကို Information၊ ပုံမှန် Input Failure ကို Debug၊ Unexpected Failure နဲ့ Rollback Failure ကို Error သုံးမယ်။ Validation Error တိုင်းက Server Bug မဟုတ်ဘူး။ Authentication Security Events အတွက် နောက်သက်ဆိုင်ရာ Flow မှာ သီးခြား Policy သတ်မှတ်မယ်။

### ၅။ Structured Logging ဆိုတာဘာလဲ

```csharp
// ရှောင်ရန်
logger.LogInformation(
    $"Demo item created. ItemId: {item.Id}");
```

အစား—

```csharp
logger.LogInformation(
    "Demo item created. ItemId: {ItemId}",
    item.Id);
```

သုံးမယ်။ Message Template နဲ့ `ItemId` Value ကို ခွဲထားလို့ Structured Data ထိန်းသိမ်းတဲ့ Provider / Storage မှာ Property နဲ့ ရှာနိုင်တယ်။ Placeholder Name ကိုလည်း `Value` ထက် `ItemId` လို အဓိပ္ပာယ်ရှိအောင် ပေးပါ။

### ၆။ ဘယ် Data တွေကို မရေးသင့်ဘူးလဲ

| Data | ကိုင်တွယ်သင့်ပုံ |
| --- | --- |
| Password၊ Password Hash | မရေးရ |
| Access / Refresh / Reset Token | မရေးရ |
| Authorization Header၊ Auth Cookie | မရေးရ |
| Password ပါသော Connection String | မရေးရ |
| Request Object တစ်ခုလုံး | မစစ်ဆေးဘဲ မရေးရ |
| Phone၊ Email၊ ကိုယ်ရေးအချက်အလက် | လိုအပ်ချက်ရှိမှ ကန့်သတ်အသုံးပြု |

```csharp
// မသုံးရန်
logger.LogInformation("Login request: {Request}", request);

// မသုံးရန်
logger.LogInformation("Login password: {Password}", request.Password);
```

Object ကို Formatter က ဘယ်လိုထုတ်မလဲဆိုတာ Provider ပေါ်မူတည်တယ်။ Sensitive Object ကို Logger ဆီ မပို့ခြင်းကိုပဲ အခြေခံစည်းမျဉ်းထားပါ။ [OWASP Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)

### ၇။ Request အစား Event ကို ရေးမယ်

Item Name က နောက်ပိုင်း Customer Data ဖြစ်လာနိုင်လို့ Request Name ကို Log မရေးဘူး။ Generated ID ကိုပဲ ရေးမယ်။

```csharp
logger.LogInformation(
    "Demo item created. ItemId: {ItemId}",
    item.Id);
```

Internal Record ID ကိုလည်း Application အပြင် အကြောင်းမဲ့မဖြန့်သင့်ဘူး။ Log Access ကို ကန့်သတ်ရမယ်။

### ၈။ Service မှာ လိုအပ်မယ့် Logging ကို အရင်ကြည့်မယ်

လက်ရှိ `ILogger<DemoItemService> logger` ကိုပဲ ဆက်သုံးမယ်။ Dependency အသစ်မလိုဘူး။

```csharp
logger.LogDebug(
    "Demo item validation rejected. ErrorCount: {ErrorCount}",
    validationResult.Errors.Count);
```

Invalid Name အစား Error အရေအတွက်ကိုပဲ ရေးမယ်။ အောင်မြင်ရင် Item ID ပါတဲ့ Information Log ရေးမယ်။

### ၉။ Success Log ကို Commit ပြီးမှ ရေးမယ်

```csharp
await unitOfWork.CommitAsync(ct);

logger.LogInformation(
    "Demo item created. ItemId: {ItemId}",
    item.Id);
```

Commit မပြီးမီ Success Log ရေးမိရင် Commit Fail ဖြစ်တဲ့အခါ မှတ်တမ်းမှားနိုင်တယ်။ Log က အမှန်တကယ် ပြီးဆုံးတဲ့အဆင့်ကိုပဲ ဖော်ပြရမယ်။

### ၁၀။ Log Scope သုံးမယ်

`DemoItemService.cs` မှာ `using System.Diagnostics;` ထည့်ပါ။ Create Method အစမှာ—

```csharp
using var logScope =
    logger.BeginScope(new Dictionary<string, object?>
    {
        ["Operation"] = "CreateDemoItem",
        ["RequestTraceId"] = Activity.Current?.Id ?? "unavailable"
    });
```

Scope အသက်ဝင်နေစဉ် Logs တွေမှာ Supporting Provider က ဒီ Data ကို တွဲထည့်နိုင်တယ်။ Method ပြီးရင် Dispose လုပ်မယ်။ `RequestTraceId` က Chapter 31 ရဲ့ `Activity.Current?.Id` နဲ့ တူညီတဲ့ Value သုံးထားတယ်။ Activity မရှိရင် `unavailable` ပြမယ်။

### ၁၁။ Create Method ရဲ့ နောက်ဆုံး Code

```csharp
public async Task<CreateDemoItemResult> CreateAsync(
    CreateDemoItemRequest request,
    CancellationToken ct = default)
{
    using var logScope =
        logger.BeginScope(new Dictionary<string, object?>
        {
            ["Operation"] = "CreateDemoItem",
            ["RequestTraceId"] =
                Activity.Current?.Id ?? "unavailable"
        });

    var validationResult =
        await createValidator.ValidateAsync(request, ct);

    if (!validationResult.IsValid)
    {
        logger.LogDebug(
            "Demo item validation rejected. ErrorCount: {ErrorCount}",
            validationResult.Errors.Count);

        return new CreateDemoItemResult.Invalid(
            validationResult.Errors[0].ErrorMessage);
    }

    var name = request.Name.Trim();

    await unitOfWork.BeginTransactionAsync(ct);

    try
    {
        var item =
            await itemRepository.CreateAsync(
                name,
                request.IsEnabled,
                ct);

        await auditRepository.CreateAsync(
            item.Id,
            "ITEM_CREATED",
            ct);

        var response = ToResponse(item);

        await unitOfWork.CommitAsync(ct);

        logger.LogInformation(
            "Demo item created. ItemId: {ItemId}",
            item.Id);

        return new CreateDemoItemResult.Success(response);
    }
    catch
    {
        await RollbackSafelyAsync();
        throw;
    }
}
```

မူလ GetById နဲ့ Mapping Methods တွေကို ဆက်ထားပါ။ Controller၊ Repository နဲ့ Transaction Rules မပြောင်းဘူး။

### ၁၂။ Exception တစ်ခုကို နေရာတိုင်း Log မရေးမိစေဖို့

Repository → Service → Controller → Global Handler အဆင့်တိုင်း Log ရေးပြီး ပြန်ပစ်ရင် Error တစ်ခုတည်းအတွက် မှတ်တမ်းများထွက်လာမယ်။

ဒီသင်ရိုးမှာ Unexpected Request Failure ကို Global Handler က Log ရေးမယ်။ Service က Cleanup လုပ်ပြီး Exception ဆက်ပို့မယ်။ Rollback ကိုယ်တိုင် Fail ဖြစ်ရင်တော့ သီးခြား Failure ဖြစ်လို့ Service မှာ Log ရေးမယ်။

### ၁၃။ Global Handler Logging ကို ကန့်သတ်မယ်

Chapter 31 မှာ Exception Object ကို Logger ဆီပေးထားလို့ Message၊ Stack Trace နဲ့ Inner Exceptions တွေ ထွက်နိုင်တယ်။ အသေးစိတ်ထဲ Sensitive Data ပါနိုင်လို့ လက်ရှိ Safe Default အဖြစ် Exception Type နဲ့ Trace ID ကိုသာ ရေးမယ်။ Handler ရဲ့ Logging Block ကို အစားထိုးပါ။

```csharp
if (isServerError)
{
    logger.LogError(
        "Unhandled request failure. "
        + "ExceptionType: {ExceptionType}. "
        + "TraceId: {TraceId}",
        exception.GetType().Name,
        traceId);
}
else
{
    logger.LogWarning(
        "Request rejected. StatusCode: {StatusCode}. "
        + "TraceId: {TraceId}",
        statusCode,
        traceId);
}
```

Problem Details Code ကို ဆက်ထားပါ။ ဒီရွေးချယ်မှုမှာ Stack Trace မရတော့တဲ့ Trade-off ရှိတယ်။ အသေးစိတ် Diagnostics လိုရင် Sanitization၊ Access Control နဲ့ Retention ရှိတဲ့ Pipeline ကို သီးခြားစီမံရမယ်။ Log Level နိမ့်ရုံနဲ့ Sensitive Data မပျောက်ဘူး။

### ၁၄။ Rollback Failure Log ကိုပါ ပြင်မယ်

`RollbackSafelyAsync` ရဲ့ Catch ကို ပြင်ပါ။

```csharp
catch (Exception exception)
{
    logger.LogError(
        "Failed to roll back the demo item transaction. "
        + "ExceptionType: {ExceptionType}",
        exception.GetType().Name);
}
```

မူလ Cleanup Token နဲ့ အစီအစဉ်ကို မပြောင်းပါနဲ့။ Create Operation ရဲ့ Active Scope Data ကို Supporting Provider မှာပါ မြင်နိုင်မယ်။

### ၁၅။ Console Output ကို JSON ပြောင်းမယ်

`Program.cs` မှာ builder ဖန်တီးပြီးနောက်၊ Build မတိုင်မီ—

```csharp
builder.Logging.AddJsonConsole(options =>
{
    options.IncludeScopes = true;
    options.UseUtcTimestamp = true;
    options.TimestampFormat = "yyyy-MM-ddTHH:mm:ss.fff'Z'";
});
```

Scope Data၊ UTC Timestamp နဲ့ JSON Output ရရှိမယ်။ `ClearProviders()` နဲ့ Providers အားလုံး ဖယ်ရန် မလိုဘူး။ JSON Formatter က Sensitive Data ကို အလိုအလျောက် Redact မလုပ်ပေးဘူး။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/console-log-formatter)

### ၁၆။ Log Level ကို Configuration မှာ သတ်မှတ်မယ်

`appsettings.json` ရဲ့ Logging Section ကို ပြင်ပါ။ အခြား Sections မဖျက်ရဘူး။

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "AuthCourse.Api": "Information"
    }
  }
}
```

`ILogger<DemoItemService>` ရဲ့ Category က `AuthCourse.Api.Features.DapperDemo.DemoItemService` ဖြစ်လို့ `AuthCourse.Api` Rule နဲ့ ကိုက်ညီတယ်။ သတ်မှတ်ထားတဲ့ Level နဲ့အထက်ကိုသာ ရေးမယ်။

### ၁၇။ Development မှာ Debug ဖွင့်မယ်

`appsettings.Development.json` ရဲ့ Logging Section ကို ပြင်ပါ။

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "AuthCourse.Api": "Debug"
    }
  }
}
```

Development မှာ Validation Rejected Debug Log ပေါ်မယ်။ Information Minimum နဲ့ဆို ဒီ Debug Event မပေါ်ဘူး။

### ၁၈။ လက်တွေ့စမ်းမယ်

```powershell
dotnet build
```

```powershell
dotnet run --project src/AuthCourse.Api --launch-profile https
```

**A. Valid Request**

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "Logging Success Demo",
  "isEnabled": true
}
```

`201` ရပြီး Item နဲ့ Audit သိမ်းရမယ်။ Log မှာ Item ID၊ Operation နဲ့ Request Trace ID ပါပြီး Name မပါရဘူး။

**B. Invalid Request**

```json
{
  "name": "   ",
  "isEnabled": true
}
```

`400` ရပြီး Development မှာ Debug Log ပေါ်ရမယ်။ Item Created Log မပေါ်ရဘူး။ Transaction မစရဘူး။

**C. Unexpected Exception**

Chapter 31 ယာယီ Error Exercise ကို ပြန်စမ်းပါ။ Client က Generic `500` ရပြီး ပြင်ထားတဲ့ Handler Log Entry မှာ Type နဲ့ Trace ID သာ ပါရမယ်။ Raw Message နဲ့ Stack Trace မပါရဘူး။ စမ်းပြီး ယာယီ Code ပြန်ဖယ်ပါ။

### ၁၉။ Sensitive Data စမ်းသပ်မှု

```json
{
  "name": "SENSITIVE-MARKER-DO-NOT-LOG",
  "isEnabled": true
}
```

Application Logs ထဲ Marker မပါရဘူး။ Generated ID ပဲ ရေးရမယ်။ Marker ပေါ်နေရင် Body Logging၊ Request Object Logging၊ Database Parameter Logging နဲ့ အခြား Middleware တွေကို စစ်ပါ။ ဒီတစ်ကြိမ် မတွေ့ရုံနဲ့ Sensitive Data အားလုံး ကင်းရှင်းပြီလို့ မဆုံးဖြတ်ပါနဲ့။ Logging နေရာအားလုံးကို ပြန်စစ်ရမယ်။

### ၂၀။ HTTP Body Logging ကို သတိထားမယ်

HTTP Logging Middleware က Headers နဲ့ Body ကို မှတ်တမ်းတင်နိုင်တယ်။ Login၊ Refresh နဲ့ Reset Endpoints မှာ Password နဲ့ Token ပေါက်ကြားနိုင်လို့ မဆင်မခြင် မဖွင့်ရဘူး။ Body Logging က Performance Cost လည်း တိုးနိုင်တယ်။ ဒီအခန်းမှာ Body Logging မဖွင့်ဘဲ ရွေးချယ်ထားသော Application Events ကိုသာ ရေးမယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-logging/?view=aspnetcore-10.0)

### ၂၁။ Application Log နဲ့ Audit Record မတူဘူး

| အချက် | Application Log | Audit Record |
| --- | --- | --- |
| ရည်ရွယ်ချက် | Monitoring / Troubleshooting | လုပ်ဆောင်မှုမှတ်တမ်း |
| လက်ရှိနေရာ | Console | Database Audit Table |
| Transaction | Database Rollback နဲ့ မပယ်နိုင် | လက်ရှိ Demo မှာ Item နဲ့ Transaction တူ |
| Level Filter | ရှိ | လက်ရှိ Table မှာ မရှိ |

Logger ရှိလို့ Audit Repository ကို မဖယ်ရဘူး။ Console Log က Durable Audit Trail မဟုတ်ဘူး။ Output ကို အမြဲသိမ်းဖို့ သီးခြား Infrastructure လိုတယ်။

### ၂၂။ Production မှာ စီမံရမယ့်အချက်များ

Log Access၊ Retention၊ Storage Limit၊ Log ပို့မယ့်နေရာနဲ့ Sensitive Data ပါသွားရင် ကိုင်တွယ်နည်းတို့ကို သတ်မှတ်ရမယ်။ Data ကို Hash လုပ်ထားရုံနဲ့ အမြဲလုံခြုံသွားတာ မဟုတ်ဘူး။ မလိုအပ်တဲ့ Data ကို မရေးခြင်းက ပထမရွေးချယ်မှုဖြစ်သင့်တယ်။

### ၂၃။ Common Mistakes

| အမှား | ပြင်ဆင်ရန် |
| --- | --- |
| Request Object အကုန်ရေး | လိုအပ်တဲ့ Properties သာရွေး |
| Password ကို Debug မှာရေး | Level ဘာဖြစ်ဖြစ် မရေးရ |
| Interpolation သာသုံး | Message Template သုံး |
| Commit မပြီးခင် Success ရေး | Commit ပြီးမှရေး |
| Layer တိုင်း Error ရေး | Ownership သတ်မှတ် |
| JSON က Redact ပေးတယ်ထင် | Sensitive Data ကို Logger ဆီ မပို့ |
| Console ကို Audit လို့ယူဆ | Storage နဲ့ ရည်ရွယ်ချက်ခွဲ |
| Production Debug အားလုံးဖွင့် | Category နဲ့ အချိန်အတိုင်းအတာ ကန့်သတ် |

### ၂၄။ လေ့ကျင့်ခန်းများ

1. Development Category ကို Debug မှ Information ပြောင်းပြီး Invalid Request ပို့ပါ။ Debug Event မပေါ်တော့ကြောင်း စစ်ပါ။
2. Valid Create လုပ်ပြီး JSON Log မှာ ItemId Property ပါမပါ စစ်ပါ။
3. `LogInformation`၊ `LogDebug`၊ `LogWarning`၊ `LogError` နဲ့ `Console.WriteLine` တို့ကို Project မှာ ရှာပြီး Sensitive Values ပါမပါ စစ်ပါ။

### ၂၅။ ပြီးဆုံးမှု Checklist

- [ ] Message Templates သုံးထားတယ်။
- [ ] Validation ကို Debug၊ Success ကို Information သုံးတယ်။
- [ ] Success Log ကို Commit ပြီးမှ ရေးတယ်။
- [ ] Name နဲ့ Request Object မရေးဘူး။
- [ ] Handler နဲ့ Rollback Log မှာ Raw Exception Details မရေးတော့ဘူး။
- [ ] JSON Console နဲ့ Scope ကို စမ်းထားတယ်။
- [ ] Environment Log Levels စမ်းထားတယ်။
- [ ] Response နဲ့ Log ကို Trace ID ဖြင့် ဆက်စပ်နိုင်တယ်။
- [ ] Audit နဲ့ Application Log ကွာခြားချက် နားလည်တယ်။

Logging ကို Data အကုန်သိမ်းဖို့ထက် လိုအပ်တဲ့ Event ကို ရှာဖွေစစ်ဆေးနိုင်ပြီး Sensitive Data မသိမ်းမိစေဖို့ ရေးသားခဲ့တယ်။

ဤ Code ကို လက်ရှိ Project ပေါ်တွင် Build/Run စမ်းသပ်ထားခြင်း မရှိသေးပါ။ ဖော်ပြထားသော Cases များအတိုင်း လက်တွေ့အတည်ပြုရန် လိုအပ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 33 — Configuration၊ Options Pattern နဲ့ Secrets** ကို ဆက်လေ့လာမယ်။

### References

- [Microsoft Learn — Logging](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0)
- [Microsoft Learn — Console Formatting](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/console-log-formatter)
- [Microsoft Learn — HTTP Logging](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-logging/?view=aspnetcore-10.0)
- [OWASP — Logging](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)

[သင်ရိုးစာရင်း](./00-Tableof_Contents.md) · [အရင်အခန်း — Chapter 31](./31-Chapter%2031.md)
