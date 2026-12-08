## သင်ခန်းစာ ၃၁ — Global Exception Handling နဲ့ Problem Details

အရင်အခန်းမှာ Request ကို Validator နဲ့ စစ်ပြီး Input မှားရင် `400 Bad Request` ပြန်နိုင်အောင် ချိတ်ဆက်ခဲ့တယ်။ ဒါပေမယ့် Database ချိတ်မရခြင်း၊ SQL မှားခြင်းနဲ့ Code ထဲ မမျှော်လင့်ထားတဲ့ Exception ဖြစ်ခြင်းတို့လည်း ရှိနိုင်တယ်။

ဒီအခန်းမှာ **Error တွေကို တစ်နေရာတည်းက ကိုင်တွယ်ပြီး Client ဆီ သင့်လျော်တဲ့ Problem Details Response ပြန်ပေးမယ်။** Chapter 30 အထိ Code ကို .NET 10 နဲ့ ဆက်အသုံးပြုမယ်။

### ၁။ ဒီအခန်းပြီးရင် ဘာလုပ်နိုင်မလဲ

- Expected Failure နဲ့ Unexpected Exception ကို ခွဲခြားနိုင်မယ်။
- Problem Details Response ကို ဖတ်ရှုနိုင်မယ်။
- `IExceptionHandler` နဲ့ Global Handler ရေးနိုင်မယ်။
- Error Handling Middleware ကို ချိတ်ဆက်နိုင်မယ်။
- Internal Error Details မပေးဘဲ Trace ID နဲ့ စစ်ဆေးနိုင်မယ်။

### ၂။ Error အားလုံးကို တစ်မျိုးတည်း မကိုင်သင့်ဘူး

| အခြေအနေ | အဓိပ္ပာယ် | တုံ့ပြန်သင့်ပုံ |
| --- | --- | --- |
| Name အလွတ် | Request Input မှား | `400 Bad Request` |
| Item မရှိ | Resource မရှိ | `404 Not Found` |
| Database ချိတ်မရ | Server က လုပ်ဆောင်မှု မပြီးမြောက် | လက်ရှိအဆင့်မှာ `500` |
| Code Bug | Unexpected Failure | `500 Internal Server Error` |

Input မှားခြင်းကို Service က `CreateDemoItemResult.Invalid` ပြန်နိုင်တယ်။ Database Error ကိုတော့ Name မှားတယ်ဆိုပြီး မပြောင်းရဘူး။ **Expected Failure ကို Result နဲ့ ဖော်ပြပြီး Unexpected Exception ကို Global Handler ဆီ ဆက်ပို့မယ်။**

### ၃။ Exception Message ကို Client ဆီ တိုက်ရိုက်မပေးသင့်ဘူး

```csharp
// မသုံးရန်
catch (Exception exception)
{
    return BadRequest(new
    {
        message = exception.Message
    });
}
```

ဒီ Code က Server Error ကို `400` ပြောင်းမိသလို Table Name၊ File Path နဲ့ Internal Details တွေ ပေါက်ကြားနိုင်တယ်။ Client အတွက် သင့်လျော်တဲ့ Message ပြန်ပြီး အသေးစိတ်ကို Server ဘက်မှာ စစ်ဆေးမယ်။

### ၄။ Problem Details ဆိုတာဘာလဲ

HTTP API Error ကို စနစ်တကျ ဖော်ပြဖို့ အသုံးပြုတဲ့ Response ပုံစံဖြစ်တယ်။

```json
{
  "type": "about:blank",
  "title": "An unexpected error occurred.",
  "status": 500,
  "detail": "Please try again later.",
  "traceId": "example-trace-id"
}
```

| Field | ရည်ရွယ်ချက် |
| --- | --- |
| `type` | Error အမျိုးအစားကို ရည်ညွှန်းတဲ့ URI |
| `title` | အကျဉ်းချုပ် |
| `status` | HTTP Status Code |
| `detail` | ထပ်မံရှင်းလင်းချက် |
| `instance` | Error ဖြစ်ပေါ်မှုကို ရည်ညွှန်းရန် Optional URI |

`traceId` က မိမိထည့်ထားတဲ့ Extension ဖြစ်တယ်။ Content Type က ပုံမှန်အားဖြင့် `application/problem+json` ဖြစ်မယ်။ ASP.NET Core မှာ `AddProblemDetails()` နဲ့ သက်ဆိုင်ရာ Services တွေ Register လုပ်နိုင်တယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0)

### ၅။ ဒီအခန်းရဲ့ Error Flow

1. Repository က Exception ထွက်မယ်။
2. Service က Transaction Rollback လုပ်မယ်။
3. `throw;` နဲ့ မူလ Exception ဆက်ပို့မယ်။
4. Exception Middleware က ဖမ်းမယ်။
5. Handler က Log ရေးပြီး Generic Problem Details ပြန်မယ်။

**Global Handler က Transaction Rollback လုပ်ပေးမယ့်နေရာ မဟုတ်ပါဘူး။** Transaction Cleanup ကို Service က ဆက်တာဝန်ယူမယ်။

### ၆။ Program.cs မှာ လိုအပ်မယ့် Code ကို အရင်ကြည့်မယ်

```csharp
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
```

Middleware အပိုင်းမှာ—

```csharp
app.UseExceptionHandler();
```

လိုလာမယ်။ အခုက Preview ပါ။ Supporting Handler ကို အရင်ရေးမယ်။

### ၇။ Global Exception Handler ရေးမယ်

API Project အောက်က `Infrastructure/Errors/GlobalExceptionHandler.cs` ဖိုင်ကို ဖန်တီးပါ။

```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace AuthCourse.Api.Infrastructure.Errors;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (httpContext.Response.HasStarted)
        {
            return false;
        }

        var traceId =
            Activity.Current?.Id
            ?? httpContext.TraceIdentifier;

        var statusCode =
            exception is BadHttpRequestException badRequest
                ? badRequest.StatusCode
                : StatusCodes.Status500InternalServerError;

        var isServerError = statusCode >= 500;

        if (isServerError)
        {
            logger.LogError(
                exception,
                "Unhandled request failure. TraceId: {TraceId}",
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

        var result = TypedResults.Problem(
            statusCode: statusCode,
            title: isServerError
                ? "An unexpected error occurred."
                : "The request could not be processed.",
            detail: isServerError
                ? "Please try again later."
                : "Check the request format and try again.",
            extensions: new Dictionary<string, object?>
            {
                ["traceId"] = traceId
            });

        await result.ExecuteAsync(httpContext);

        return true;
    }
}
```

ဒီအဆင့်က Client Response ထဲ Internal Details မထည့်ဖို့ အဓိကပြထားတယ်။ Exception Object ကို Log ထဲရေးခြင်းကလည်း Sensitive Data ပါနိုင်လို့ Chapter 32 မှာ Logging Policy ကို ထပ်ပြင်မယ်။

### ၈။ Handler Code ကို တစ်ဆင့်ချင်း ဖတ်ကြည့်မယ်

`TryHandleAsync` က `true` ပြန်ရင် Exception ကို ကိုင်တွယ်ပြီးကြောင်း ဖော်ပြတယ်။ `false` ပြန်ရင် နောက် Handler သို့မဟုတ် Fallback ကို ဆက်သွားမယ်။

`Response.HasStarted` ဖြစ်ရင် Headers နဲ့ Body စပို့ပြီးသားဖြစ်လို့ Error JSON အသစ်နဲ့ အစားထိုးမရေးဘူး။ Middleware ကိုယ်တိုင်လည်း ဒီအခြေအနေကို စီမံထားတယ်။

```csharp
var traceId =
    Activity.Current?.Id
    ?? httpContext.TraceIdentifier;
```

Client Response နဲ့ Server Log ကို ဆက်စပ်ရှာဖွေဖို့ Trace ID အသုံးပြုတယ်။ ဒါက Authentication Token မဟုတ်ဘူး။

ပုံမှန် Unexpected Exception ကို `500` ပြန်တယ်။ `BadHttpRequestException` ဖြစ်ရင် ၎င်းရဲ့ HTTP Status ကို ဆက်ထိန်းထားပြီး Request Error ကို အကြောင်းမဲ့ `500` မပြောင်းဘူး။

Client ဆီ Exception Message၊ SQL နဲ့ Stack Trace မပို့ဘဲ Generic Title နဲ့ Detail ပြန်တယ်။

### ၉။ Handler Lifetime ကို သတိထားမယ်

`AddExceptionHandler<T>()` နဲ့ Register လုပ်တဲ့ Handler က Singleton ဖြစ်တယ်။ Scoped ဖြစ်တဲ့ `DbSession`၊ `IUnitOfWork`၊ Repository နဲ့ Service တွေကို Constructor ထဲ တိုက်ရိုက်မထည့်ရဘူး။ လက်ရှိမှာ Logger ကိုပဲ Inject လုပ်ထားတယ်။

### ၁၀။ Program.cs မှာ Services တွေ Register လုပ်မယ်

```csharp
using System.Diagnostics;
using AuthCourse.Api.Infrastructure.Errors;
```

`builder.Build()` မတိုင်မီ—

```csharp
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            Activity.Current?.Id
            ?? context.HttpContext.TraceIdentifier;
    };
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
```

Customization က Problem Details Service ကို ဖြတ်သန်းတဲ့ Responses တွေအတွက် ဖြစ်တယ်။ Custom JSON Error အားလုံးကို အလိုအလျောက် မပြောင်းပေးဘူး။

.NET 10 မှာ Handler က `true` ပြန်တဲ့အခါ Handled-exception Diagnostics အချို့ကို Default အနေနဲ့ Suppress လုပ်တယ်။ ဒါကြောင့် Handler မှာ Logging ကို တိတိကျကျ ထည့်ထားတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0)

### ၁၁။ Middleware ကို ချိတ်ဆက်မယ်

```csharp
var app = builder.Build();

app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapControllers();

app.Run();
```

ဒီ Block က Middleware အစီအစဉ်ဖြစ်တယ်။ Existing Service Registrations တွေကို မဖယ်ရဘူး။ Development မှာလည်း တူညီတဲ့ Error Format စမ်းနိုင်ဖို့ Exception Middleware ကို Environment Condition အပြင်မှာ ထားတယ်။

`UseStatusCodePages()` က Exception Catch လုပ်တာမဟုတ်ဘူး။ Body မပါသေးတဲ့ Error Status တွေကို Problem Details Body ရေးပေးနိုင်တယ်။ ရှိပြီးသား Body ကို မပြောင်းပေးဘူး။

### ၁၂။ Validation Error ကို Problem Details ပြောင်းမယ်

Service က `Invalid` Result ပြန်တဲ့ပုံစံကို ဆက်ထားမယ်။ Controller ရဲ့ Invalid Branch ကိုပဲ ပြောင်းမယ်။

```csharp
CreateDemoItemResult.Invalid invalid =>
    TypedResults.Problem(
        statusCode: StatusCodes.Status400BadRequest,
        title: "Validation failed.",
        detail: invalid.Message)
```

Input Failure ကို Exception အဖြစ် ပြောင်းခြင်း မဟုတ်ဘူး။ Controller က Result ကို HTTP Response ပြောင်းပေးခြင်းဖြစ်တယ်။

### ၁၃။ Create Action ရဲ့ နောက်ဆုံး Code

`using Microsoft.AspNetCore.Http.HttpResults;` ရှိကြောင်း စစ်ပြီး Action ကို အစားထိုးပါ။

```csharp
[HttpPost]
public async Task<Results<
    Created<DemoItemResponse>,
    NotFound,
    ProblemHttpResult>> Create(
        [FromBody] CreateDemoItemRequest request,
        CancellationToken ct)
{
    if (!environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    var result =
        await itemService.CreateAsync(request, ct);

    return result switch
    {
        CreateDemoItemResult.Success success =>
            TypedResults.Created(
                $"/api/dapper-demo/items/{success.Item.Id}",
                success.Item),

        CreateDemoItemResult.Invalid invalid =>
            TypedResults.Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Validation failed.",
                detail: invalid.Message),

        _ => throw new InvalidOperationException(
            "Unexpected create item result.")
    };
}
```

`BadRequest<DemoErrorResponse>` ကို `ProblemHttpResult` ပြောင်းထားတယ်။ အခြား Actions တွေက `DemoErrorResponse` သုံးနေသေးရင် File ကို မဖျက်ရဘူး။

Handler က ပြန်တဲ့ `500` ဟာ Action ရဲ့ Return Branch မဟုတ်ဘဲ Pipeline Response ဖြစ်တယ်။ Method Return Type တစ်ခုတည်းက Pipeline Responses အားလုံးကို မဖော်ပြဘူး။

### ၁၄။ Server Error ကို ယာယီဖန်တီးပြီး စမ်းမယ်

လက်ရှိ `DapperDemoController` ထဲမှာ ယာယီ Action ထည့်ပါ။

```csharp
[HttpGet("throw-demo")]
public NotFound ThrowDemo()
{
    if (!environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    throw new InvalidOperationException(
        "Intentional exception handling exercise.");
}
```

Build လုပ်ပြီး Development API ကို Restart လုပ်ပါ။

```powershell
dotnet build
```

```http
GET /api/dapper-demo/items/throw-demo
Accept: application/json
```

`500 Internal Server Error` နဲ့ `application/problem+json` ရရမယ်။ Body မှာ အောက်ပါ Fields ပါရမယ်။

```json
{
  "title": "An unexpected error occurred.",
  "status": 500,
  "detail": "Please try again later.",
  "traceId": "request-specific-trace-id"
}
```

`type` လို Fields ထပ်ပါနိုင်တယ်။ Response ထဲ Intentional Exception Message မပါရဘူး။ Server Log မှာ Trace ID နဲ့ Error ကို ရှာပါ။ စမ်းပြီးရင် ယာယီ `ThrowDemo` Action ပြန်ဖယ်ပါ။

### ၁၅။ Validation Error ကို ပြန်စမ်းမယ်

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "   ",
  "isEnabled": true
}
```

`400 Bad Request` နဲ့ `application/problem+json` ရရမယ်။

```json
{
  "title": "Validation failed.",
  "status": 400,
  "detail": "Name is required."
}
```

`type` နဲ့ `traceId` ထပ်ပါနိုင်တယ်။ ဒီ Request က Global Exception Handler ကို မရောက်ရဘူး။ Transaction နဲ့ Insert လည်း မလုပ်ရဘူး။ Validation Failure က ပုံမှန် Return Result ဖြစ်လို့ပါ။

### ၁၆။ 404 နဲ့ Framework Validation ကို စမ်းမယ်

```http
GET /api/route-that-does-not-exist
Accept: application/json
```

`404` နဲ့ Problem Details Body ရသင့်တယ်။ ဒီနေရာမှာ Status Code Pages အလုပ်လုပ်တာဖြစ်တယ်။

```json
{
  "name": "Notebook",
  "isEnabled": "not-a-boolean"
}
```

ပို့ရင် Framework က `400` ပြန်ပြီး `errors` Dictionary ပါတဲ့ Validation Problem Details ဖြစ်နိုင်တယ်။ Service Validator မခေါ်မီ Framework က ကိုင်တွယ်ထားတာပါ။

Common Problem Details Structure တူပေမယ့် Error အမျိုးအစားအလိုက် `detail`၊ `errors` နဲ့ Extensions ကွာနိုင်တယ်။ လက်ရှိ FluentValidation Result က ပထမ Message တစ်ခုသာ ပြန်နေသေးတယ်။ Field Errors အားလုံး ပြန်ဖို့ဆိုရင် Service Result Contract ကိုပါ တိုးချဲ့ရမယ်။

### ၁၇။ Transaction Rollback မပျက်ကြောင်း စစ်မယ်

Chapter 27 ရဲ့ Audit Failure Exercise ကို Local Development မှာ ပြန်စမ်းပါ။ Item Insert ပြီး Audit မအောင်မြင်ရင် Service က Rollback လုပ်ပြီး Exception ဆက်ပို့မယ်။ Global Handler က `500` Problem Details ပြန်ရမယ်။ Database ထဲ Item အသစ် မကျန်ရဘူး။

Failure Code ပြန်ဖယ်ပြီး Valid Request တစ်ခုမှာ Item နဲ့ Audit နှစ်ခုလုံး သိမ်းနိုင်ကြောင်း အတည်ပြုပါ။

### ၁၈။ Global Handler ရဲ့ အကန့်အသတ်

App Startup Error၊ Background Task Error၊ Response စပို့ပြီးနောက် Error နဲ့ Client Disconnect တို့အတွက် ဒီ HTTP Request Handler တစ်ခုတည်းနဲ့ မလုံလောက်ဘူး။ Client Disconnect နဲ့ Request Cancellation ကိုလည်း ပုံမှန် Server Bug လို့ တန်းမသတ်မှတ်သင့်ဘူး။

### ၁၉။ Common Mistakes

| ပြဿနာ | စစ်ရန် |
| --- | --- |
| Handler မခေါ် | `UseExceptionHandler()` ရှိသလား |
| Startup Configuration Error | `AddProblemDetails()` ရှိသလား |
| Error မဖမ်း | Middleware အစောပိုင်းမှာ ရှိသလား |
| SQL / Stack Trace ပေါက်ကြား | Exception Details ကို Response ထဲ ထည့်မိသလား |
| Input မှားတာ `500` ရ | Expected Failure ကို Exception ပြောင်းမိသလား |
| Error Log မရှိ | Handler မှာ Logging ရှိသလား |
| Singleton / Scoped Lifetime Error | Handler ထဲ Database Services Inject လုပ်မိသလား |
| Validation Body အဟောင်းပဲ | Controller Invalid Branch ပြောင်းပြီးပြီလား |

### ၂၀။ လေ့ကျင့်ခန်းများ

1. Error Endpoint ကို နှစ်ကြိမ်ခေါ်ပြီး Trace ID နှစ်ခုကို နှိုင်းယှဉ်ပါ။ Log မှာလည်း ရှာပါ။
2. Name အလွတ်၊ Item မရှိ၊ Database Password မှား၊ SQL Syntax မှားတို့ကို Expected / Unexpected ခွဲပါ။
3. `400`၊ `404` နဲ့ `500` တစ်မျိုးစီအတွက် Status၊ Content Type၊ Body နဲ့ Log ကို မှတ်တမ်းတင်ပါ။

### ၂၁။ ပြီးဆုံးမှု Checklist

- [ ] Global Handler ရေးပြီးပြီ။
- [ ] Handler ထဲ Scoped Database Services မပါဘူး။
- [ ] Problem Details နဲ့ Handler ကို Register လုပ်ပြီးပြီ။
- [ ] Middleware ကို အစောပိုင်းမှာ ထည့်ထားတယ်။
- [ ] Validation Error ကို Problem Details ပြောင်းပြီးပြီ။
- [ ] `500` Response မှာ Internal Exception Message မပါဘူး။
- [ ] Trace ID နဲ့ Log ကို ဆက်စပ်နိုင်တယ်။
- [ ] Rollback Behavior မပျက်ဘူး။
- [ ] ယာယီ Failure Code တွေကို ဖယ်ပြီးပြီ။

Unexpected Exceptions တွေကို တစ်နေရာတည်းက ကိုင်တွယ်ပြီး Client အတွက် သင့်လျော်တဲ့ Problem Details ပြန်ပေးနိုင်ပြီ။ Expected Failure နဲ့ Server Error ကိုလည်း ခွဲခြားထားတယ်။

ဤ Code ကို လက်ရှိ Project ပေါ်တွင် Build/Run စမ်းသပ်ထားခြင်း မရှိသေးပါ။ Success နဲ့ Failure Cases များအတိုင်း လက်တွေ့အတည်ပြုရန် လိုအပ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 32 — Logging နဲ့ Sensitive Data ကို ထိန်းသိမ်းခြင်း** ကို ဆက်လေ့လာမယ်။

### References

- [Microsoft Learn — Error Handling](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0)
- [Microsoft Learn — API Error Handling](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0)
- [RFC 9457 — Problem Details](https://www.rfc-editor.org/rfc/rfc9457.html)

[သင်ရိုးစာရင်း](./00-Tableof_Contents.md) · [အရင်အခန်း — Chapter 30](./30-Chapter%2030.md)
