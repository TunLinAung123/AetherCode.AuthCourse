## သင်ခန်းစာ ၈ — `async/await` နဲ့ `CancellationToken`

ဒီအခန်းမှာ **Database အဖြေကို စောင့်နေတဲ့အချိန် Thread ကို မပိတ်ထားဖို့နဲ့ Request ရပ်သွားတဲ့အခါ မလိုတော့တဲ့အလုပ်ကို ရပ်နိုင်ဖို့** လေ့လာမယ်။

နောက်ပိုင်း Controller → Service → Repository → PostgreSQL Flow တစ်လျှောက် ဒီပုံစံကို အသုံးပြုမယ်။

### ၁။ ဘာကြောင့် Async လိုတာလဲ

Login Request တစ်ခုမှာ API က Database ဆီ User ရှာခိုင်းတယ်။

Database အဖြေပြန်လာတဲ့အထိ API က စောင့်ရတယ်။ အဲဒီစောင့်ချိန်မှာ API ရဲ့ CPU က User Record ရှာနေခြင်း မဟုတ်ပါဘူး။ Database ဘက်က အလုပ်ပြီးတာကို စောင့်နေခြင်း ဖြစ်တယ်။

ဒီလို အပြင်ကအဖြေကို စောင့်ရတဲ့အလုပ်ကို **I/O-bound Operation** လို့ ခေါ်တယ်။

ဥပမာ—

- Database Query
- HTTP API Call
- File Read / Write

Async APIs ကို သုံးရင် စောင့်နေချိန် Thread ကို အဲဒီ Request အတွက် ပိတ်ထားဖို့ မလိုတော့ဘူး။ Thread က အခြားအလုပ်တွေ လုပ်နိုင်တယ်။

**Async က SQL Query ကို အလိုအလျောက် မြန်စေတာ မဟုတ်ပါဘူး။** Requests များတဲ့အခါ Server Resources ကို ပိုထိရောက်စွာ အသုံးပြုနိုင်စေတယ်။

### ၂။ Synchronous နဲ့ Asynchronous

Synchronous ပုံစံ—

```csharp
var user = repository.GetById(id);
```

ဒီ Method က Blocking Database Call ဖြစ်ရင် အဖြေရတဲ့အထိ ခေါ်ထားတဲ့ Thread က စောင့်နေမယ်။

Asynchronous ပုံစံ—

```csharp
var user = await repository.GetByIdAsync(id);
```

Operation မပြီးသေးရင် `await` က Method ရဲ့ ဆက်လုပ်ရမယ့်အပိုင်းကို ခဏရပ်ထားပြီး Thread ကို မပိတ်ထားဘဲ ပြန်လွှတ်နိုင်တယ်။ Operation ပြီးမှ ဆက်လုပ်တယ်။ [Microsoft Learn](https://learn.microsoft.com/dotnet/csharp/asynchronous-programming/task-asynchronous-programming-model?utm_source=chatgpt.com)

**စောင့်တာကို ဖယ်ပစ်တာမဟုတ်ပါဘူး။ Thread ကို ပိတ်ထားပြီး စောင့်တာကို ရှောင်တာပါ။**

### ၃။ `Task` ဆိုတာဘာလဲ

**`Task` က လုပ်ဆောင်ချက်တစ်ခုရဲ့ ပြီးဆုံးမှုကို ကိုယ်စားပြုတဲ့ Object ပါ။ Thread တစ်ခုလို့ မယူဆပါနဲ့။**

| Return Type | အဓိပ္ပါယ်                                        |
| ----------- | ------------------------------------------------ |
| `Task`      | ပြီးဆုံးမှုကို စောင့်နိုင်တယ်၊ Result Value မရှိ |
| `Task<T>`   | ပြီးဆုံးမှုကို စောင့်ပြီး `T` Result ရနိုင်တယ်   |

ဥပမာ—

```csharp
Task SaveAsync()
```

က Save လုပ်ဆောင်ချက် ပြီးဆုံးမှုကို ကိုယ်စားပြုတယ်။

```csharp
Task<string> GetNameAsync()
```

က ပြီးဆုံးရင် `string` Result ရမယ်။

```csharp
Task<User?> GetByIdAsync(long id)
```

က User ရနိုင်သလို မရှိရင် `null` ရနိုင်တယ်။

### ၄။ `async` နဲ့ `await`

```csharp
public async Task<string> GetMessageAsync()
{
    await Task.Delay(1000);

    return "Completed";
}
```

တစ်ကြောင်းချင်း—

```csharp
async
```

က Method ထဲမှာ `await` အသုံးပြုနိုင်အောင် လုပ်ပေးတယ်။

```csharp
Task<string>
```

က စောင့်ပြီးရင် String Result ရမယ်လို့ ဖော်ပြတယ်။

```csharp
await Task.Delay(1000);
```

က တစ်စက္ကန့် Delay ပြီးတဲ့အထိ Thread ကို မပိတ်ထားဘဲ စောင့်တယ်။

```csharp
return "Completed";
```

က Operation ပြီးဆုံးတဲ့ Result ကို ပြန်ပေးတယ်။

**`async` ရေးထားရုံနဲ့ Method အကုန်ကို Background Thread ပေါ် ရွှေ့ပေးတာ မဟုတ်ပါဘူး။** Method က ပုံမှန်စတင်ပြီး မပြီးသေးတဲ့ Awaitable ကို `await` လုပ်တဲ့နေရာမှာ ခဏရပ်နိုင်တာပါ။

### ၅။ `await` ပြီးမှ နောက် Code အလုပ်လုပ်တယ်

```csharp
public async Task<string> GetMessageAsync()
{
    Console.WriteLine("Step 1");

    await Task.Delay(1000);

    Console.WriteLine("Step 2");

    return "Completed";
}
```

အစဉ်—

1. `Step 1` ထွက်မယ်။
2. တစ်စက္ကန့် စောင့်မယ်။
3. `Step 2` ထွက်မယ်။
4. Result ပြန်မယ်။

`await` လုပ်ထားတဲ့ Operation မပြီးခင် အောက်က `Step 2` ကို မကျော်သွားပါဘူး။

ဒါကြောင့် Login မှာ—

```csharp
var user = await repository.GetByPhoneAsync(phoneNumber);

// Database Result ရပြီးမှ ဒီနေရာကို ရောက်မယ်။
```

ပုံစံနဲ့ ဆက်စစ်နိုင်တယ်။

### ၆။ `Thread.Sleep()` နဲ့ `Task.Delay()`

| Code                     | စောင့်နေချိန်အပြုအမူ                       |
| ------------------------ | ------------------------------------------ |
| `Thread.Sleep(1000)`     | လက်ရှိ Thread ကို တစ်စက္ကန့်ပိတ်ထားတယ်     |
| `await Task.Delay(1000)` | Thread မပိတ်ထားဘဲ တစ်စက္ကန့်စောင့်နိုင်တယ် |

Web API မှာ စောင့်ချိန်လေ့ကျင့်ဖို့ `Task.Delay()` သုံးမယ်။

ဒါပေမယ့် **Database Query အစား Delay လုပ်တာ မဟုတ်ပါဘူး။** ဒီအခန်းမှာ Async နဲ့ Cancellation ကို လွယ်လွယ်ကူကူ စမ်းနိုင်ဖို့ Simulation အဖြစ် သုံးတာပါ။

### ၇။ Cancellation ဆိုတာဘာလဲ

User က Request ပို့ပြီးနောက်—

- Request ကို Cancel လုပ်တယ်။
- Client က Timeout ဖြစ်ပြီး Connection ပိတ်တယ်။
- Connection ပြတ်သွားတယ်။

ဆိုရင် အဲဒီ Client အတွက် Result ထုတ်ပေးဖို့ ဆက်လုပ်နေတဲ့အလုပ်ကို ရပ်ချင်နိုင်တယ်။

ဒီအတွက် **`CancellationToken`** ကို အသုံးပြုတယ်။

Token က—

> ဒီအလုပ်ကို ရပ်ဖို့ တောင်းဆိုထားပြီလား။

ဆိုတာ စစ်နိုင်တဲ့ Signal ပါ။

**Token က Thread ကို အတင်းသတ်တာ မဟုတ်ပါဘူး။** အလုပ်လုပ်နေတဲ့ Code သို့မဟုတ် Library က Signal ကို လက်ခံပြီး ရပ်ပေးရတယ်။ ဒါကို Cooperative Cancellation လို့ ခေါ်တယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/parallel-programming/task-cancellation?utm_source=chatgpt.com)

### ၈။ `CancellationToken` နဲ့ `CancellationTokenSource`

| အရာ                       | တာဝန်                             |
| ------------------------- | --------------------------------- |
| `CancellationTokenSource` | Cancellation တောင်းဆိုနိုင်တဲ့ဘက် |
| `CancellationToken`       | Cancellation Signal လက်ခံတဲ့ဘက်   |

ဥပမာ—

```csharp
using var source = new CancellationTokenSource();

source.CancelAfter(TimeSpan.FromSeconds(2));

await Task.Delay(
    TimeSpan.FromSeconds(10),
    source.Token);
```

ဒီမှာ—

1. ၁၀ စက္ကန့် Delay စတယ်။
2. Source က ၂ စက္ကန့်ခန့်အကြာ Cancellation တောင်းဆိုတယ်။
3. `Task.Delay()` က Token ကို စောင့်ကြည့်နေလို့ Cancel ဖြစ်တယ်။
4. `await` မှာ `OperationCanceledException` အမျိုးအစား Exception ရနိုင်တယ်။

၁၀ စက္ကန့်အပြည့် ဆက်စောင့်မနေတော့ဘူး။

### ၉။ Web API Request ရဲ့ Token

ASP.NET Core မှာ—

```csharp
HttpContext.RequestAborted
```

က Request ရပ်သွားမှုကို ဖော်ပြတဲ့ Token ပါ။ Request Aborted ဖြစ်ကြောင်း Server က သိတဲ့အခါ Cancellation Signal ပေးတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpcontext.requestaborted?view=aspnetcore-10.0&utm_source=chatgpt.com)

Controller Action မှာ ဒီလို လက်ခံနိုင်တယ်—

```csharp
public async Task<IActionResult> Get(
    CancellationToken cancellationToken)
```

Framework က Request Cancellation Token ကို ထည့်ပေးတယ်။

**Client က Query String ထဲမှာ Token Value ပို့စရာ မလိုပါဘူး။** `CancellationToken` က Phone Number လို User Input မဟုတ်ပါဘူး။

### ၁၀။ Async Service လက်တွေ့ရေးမယ်

`Services` Folder ထဲမှာ Files နှစ်ခု ဖန်တီးပါ။

**`IAsyncDemoService.cs`**

```csharp
namespace AuthCourse.Api.Services;

public interface IAsyncDemoService
{
    Task<string> GetMessageAsync(
        int seconds,
        CancellationToken cancellationToken = default);
}
```

**`AsyncDemoService.cs`**

```csharp
namespace AuthCourse.Api.Services;

public sealed class AsyncDemoService : IAsyncDemoService
{
    private readonly ILogger<AsyncDemoService> _logger;

    public AsyncDemoService(
        ILogger<AsyncDemoService> logger)
    {
        _logger = logger;
    }

    public async Task<string> GetMessageAsync(
        int seconds,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Demo operation started. Delay: {Seconds} seconds",
            seconds);

        try
        {
            await Task.Delay(
                TimeSpan.FromSeconds(seconds),
                cancellationToken);

            _logger.LogInformation(
                "Demo operation completed");

            return $"Completed after {seconds} seconds.";
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Demo operation was canceled");

            throw;
        }
    }
}
```

ဒီမှာ—

```csharp
await Task.Delay(..., cancellationToken);
```

က Delay ဆီ Token ကို ဆက်ပို့တာပါ။

`catch` က Cancel ဖြစ်တာကို Log ရေးပြီး—

```csharp
throw;
```

နဲ့ Cancellation ကို Caller ဆီ ဆက်ပို့တယ်။

**Cancel ဖြစ်တာကို Success Result အဖြစ် ပြန်မပေးထားပါဘူး။**

### ၁၁။ Controller ရေးမယ်

`Controllers/AsyncDemoController.cs` ဖန်တီးပါ—

```csharp
using AuthCourse.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/async-demo")]
public sealed class AsyncDemoController : ControllerBase
{
    private readonly IAsyncDemoService _service;

    public AsyncDemoController(IAsyncDemoService service)
    {
        _service = service;
    }

    [HttpGet("wait")]
    public async Task<IActionResult> Wait(
        [FromQuery] int seconds = 3,
        CancellationToken cancellationToken = default)
    {
        if (seconds < 1 || seconds > 30)
        {
            return BadRequest(new
            {
                Message = "Seconds must be between 1 and 30."
            });
        }

        var message = await _service.GetMessageAsync(
            seconds,
            cancellationToken);

        return Ok(new
        {
            Message = message
        });
    }
}
```

ဒီ Action မှာ—

- `seconds` ကို Query String ကနေ ယူတယ်။
- `cancellationToken` ကို Framework က ထည့်ပေးတယ်။
- Service ကို `await` လုပ်တယ်။
- Service ပြီးမှ `200 OK` ပြန်တယ်။

### ၁၂။ Service Register လုပ်မယ်

`Program.cs` ထဲမှာ `builder.Build()` မတိုင်ခင်—

```csharp
builder.Services.AddScoped<IAsyncDemoService, AsyncDemoService>();
```

ထည့်ပါ။

အရင်အခန်းက—

```csharp
using AuthCourse.Api.Services;
```

ရှိနေမယ်ဆိုရင် ထပ်ထည့်စရာ မလိုပါဘူး။

နောက် Build နဲ့ Run ပါ—

```powershell
dotnet build
```

```powershell
dotnet run --project AuthCourse.Api --launch-profile https
```

### ၁၃။ ပုံမှန်ပြီးဆုံးတဲ့ Request စမ်းမယ်

နောက် Terminal တစ်ခုမှာ—

```powershell
curl.exe -i "https://localhost:7100/api/async-demo/wait?seconds=3"
```

ခေါ်ပါ။

၃ စက္ကန့်ခန့်အကြာ—

```http
HTTP/1.1 200 OK
```

နဲ့—

```json
{
  "message": "Completed after 3 seconds."
}
```

ရမယ်။

Server Log—

```text
Demo operation started. Delay: 3 seconds
Demo operation completed
```

ဒီ ၃ စက္ကန့်မှာ Request မပြီးသေးဘူး။ ဒါပေမယ့် Delay အတွက် Thread တစ်ခုကို အချိန်ပြည့် ပိတ်မထားဘူး။

### ၁၄။ Request Cancellation စမ်းမယ်

Server ကို ၁၀ စက္ကန့်စောင့်ခိုင်းပြီး Client ကို ၂ စက္ကန့်မှာ Timeout ဖြစ်စေမယ်—

```powershell
curl.exe -i --max-time 2 "https://localhost:7100/api/async-demo/wait?seconds=10"
```

Client မှာ Timeout Message ရမယ်။

Server က Disconnect ကို သိပြီး Token Cancel ဖြစ်တဲ့အခါ Log မှာ—

```text
Demo operation started. Delay: 10 seconds
Demo operation was canceled
```

တွေ့ရမယ်။

ဒီနေရာမှာ Client က Connection ပိတ်ပြီးသားဖြစ်လို့ **JSON Error Response တစ်ခု ရရမယ်လို့ မမျှော်လင့်ရပါဘူး။**

Cancellation သိရှိချိန်က Network၊ Hosting နဲ့ ကြားခံ Proxy အပေါ် မူတည်နိုင်လို့ ချက်ချင်းအမြဲရပ်မယ်လို့ မယူဆပါနဲ့။

### ၁၅။ Token ကို အဆင့်တိုင်း ဆက်ပို့ရမယ်

နောက်ပိုင်း Database Flow မှာ—

```csharp
// Controller
await authService.LoginAsync(
    request,
    cancellationToken);
```

```csharp
// Service
await userRepository.GetByPhoneAsync(
    request.PhoneNumber,
    cancellationToken);
```

```csharp
// Repository
// Database operation ဆီ cancellationToken ဆက်ပို့မယ်။
```

ပုံစံနဲ့ သွားမယ်။

Controller မှာ Token လက်ခံပြီး Service ဆီ မပို့ရင် အောက်ကအလုပ်တွေက Request Cancellation ကို မသိနိုင်တော့ဘူး။

ဒီလိုရေးထားတာကို ကြည့်ပါ—

```csharp
await Task.Delay(TimeSpan.FromSeconds(10));
```

Token မပို့ထားလို့ Request Cancel ဖြစ်လည်း ဒီ Delay က သူ့ဘာသာ ဆက်ပြီးဆုံးနိုင်တယ်။

### ၁၆။ Token ကို Code ကနေ စစ်ခြင်း

ကိုယ်ရေးထားတဲ့ Loop ထဲမှာလည်း စစ်နိုင်တယ်—

```csharp
foreach (var item in items)
{
    cancellationToken.ThrowIfCancellationRequested();

    ProcessItem(item);
}
```

Cancellation တောင်းဆိုထားရင်—

```csharp
ThrowIfCancellationRequested()
```

က `OperationCanceledException` ပစ်ပြီး ဆက်မလုပ်စေတော့ဘူး။

ဒါပေမယ့် `ProcessItem()` တစ်ခုတည်းက အချိန်ကြာနေပြီး Token မစစ်ရင် အဲဒီအတွင်း အတင်းရပ်ပေးမှာ မဟုတ်ပါဘူး။

**Cancellation က Code က လက်ခံဆောင်ရွက်ပေးတဲ့ နေရာတွေမှာပဲ အကျိုးသက်ရောက်တယ်။**

### ၁၇။ `.Result` နဲ့ `.Wait()` ကို ရှောင်မယ်

မသင့်တော်တဲ့ပုံစံ—

```csharp
var result = _service.GetMessageAsync(3).Result;
```

သို့မဟုတ်—

```csharp
_service.GetMessageAsync(3).Wait();
```

ဒါတွေက Async Operation ကို Blocking Wait ပြန်လုပ်တာပါ။

Web API မှာ Requests များလာရင် Thread Pool အပေါ် ဖိအားဖြစ်စေနိုင်တယ်။ Environment အချို့မှာ Deadlock ပြဿနာလည်း ရှိနိုင်တယ်။

ဒီပုံစံသုံးမယ်—

```csharp
var result = await _service.GetMessageAsync(
    3,
    cancellationToken);
```

**Controller ကနေ Database အထိ Async Flow ကို ဆက်ထိန်းမယ်။**

### ၁၈။ Database Call ကို `Task.Run()` ထဲ ထည့်ရမလား

ဒီလို ပုံစံ မလိုပါဘူး—

```csharp
var user = await Task.Run(
    () => repository.GetById(id));
```

Blocking Database Call ကို Thread Pool Thread တစ်ခုဆီ ရွှေ့ထားတာသာ ဖြစ်တယ်။

Database Library က Async Method ပေးထားရင် တိုက်ရိုက်—

```csharp
var user = await repository.GetByIdAsync(
    id,
    cancellationToken);
```

သုံးမယ်။

I/O-bound Operations အတွက် Async APIs နဲ့ `await` ကို သုံးပြီး `Task.Run()` မလိုဘူးလို့ Microsoft ကလည်း ခွဲရှင်းထားပါတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/csharp/asynchronous-programming/async-scenarios?utm_source=chatgpt.com)

CPU-intensive Calculation က သီးခြားစဉ်းစားရမယ့်အရာပါ။ Web API မှာ `Task.Run()` သုံးရုံနဲ့ CPU အလုပ်ရဲ့ ကုန်ကျစရိတ် လျော့မသွားပါဘူး။

### ၁၉။ Async နဲ့ Parallel ကွာခြားချက်

ဒီ Code—

```csharp
var first = await GetFirstAsync();
var second = await GetSecondAsync();
```

က—

1. First ပြီးအောင်စောင့်တယ်။
2. ပြီးမှ Second စတယ်။

Async ဖြစ်ပေမယ့် Operations နှစ်ခုကို တစ်ပြိုင်နက်စထားတာ မဟုတ်ဘူး။

Independent Operations တွေဆို—

```csharp
var firstTask = GetFirstAsync();
var secondTask = GetSecondAsync();

await Task.WhenAll(firstTask, secondTask);
```

လို စတင်ပြီး Completion အားလုံးကို စောင့်နိုင်တယ်။

**ဒါပေမယ့် အလုပ်တွေ တစ်ပြိုင်နက်လုပ်လို့ လုံခြုံသလား အရင်စစ်ရမယ်။** အရင်အခန်းက Shared `DbSession` နဲ့ Connection တစ်ခုတည်းပေါ် Database Commands တွေကို အကြောင်းမဲ့ တစ်ပြိုင်နက် မလုပ်ရပါဘူး။

### ၂၀။ `async void` မသုံးပါနဲ့

Controller နဲ့ Service Methods တွေမှာ—

```csharp
public async void DoWork()
```

မရေးပါနဲ့။

Caller က Completion ကို `await` မလုပ်နိုင်တော့သလို Error Handling လည်း ခက်လာတယ်။

Result မရှိရင်—

```csharp
public async Task DoWorkAsync()
```

Result ရှိရင်—

```csharp
public async Task<string> DoWorkAsync()
```

သုံးမယ်။

`async void` က အဓိကအားဖြင့် Return Type `void` လိုတဲ့ Event Handlers အတွက်သာ အသုံးပြုတတ်တယ်။

### ၂၁။ Cancellation က Database အလုပ်ကို Undo လုပ်ပေးသလား

**မလုပ်ပေးပါဘူး။**

ဥပမာ Client က Timeout ဖြစ်တဲ့အချိန်မှာ Database Insert က Commit ဖြစ်ပြီးသား ဖြစ်နိုင်တယ်။

ဒါကြောင့်—

> Client က Response မရတာနဲ့ Server က အလုပ်မလုပ်ခဲ့ဘူးလို့ မဆိုနိုင်ပါဘူး။

ပြီးသားအလုပ်ကို ပြန်ဖျက်ဖို့လိုရင် Transactions၊ Rollback နဲ့ Business Rules တွေကို သီးခြားစီမံရမယ်။

Request Cancellation၊ Database Command Timeout နဲ့ Transaction Rollback သုံးခုက တစ်ခုတည်း မဟုတ်ပါဘူး။

### ၂၂။ မှားလေ့ရှိတဲ့အချက်တွေ

| အယူအဆ / Code                       | မှန်ကန်တဲ့နားလည်မှု                         |
| ---------------------------------- | ------------------------------------------- |
| `async` ဆို Background Thread အသစ် | အလိုအလျောက် Thread အသစ် မဖန်တီး             |
| `Task` ဆို Thread                  | Operation ရဲ့ Completion ကို ကိုယ်စားပြုတယ် |
| Async ဆို Result ပိုမြန်           | I/O စောင့်ချိန် Thread မပိတ်ဖို့ အဓိက       |
| Token လက်ခံထားရုံနဲ့ Cancel ရ      | အောက်က Operations ဆီ ဆက်ပို့ရမယ်            |
| Cancel ဆို အလုပ်ပြီးသားကို Undo    | Undo မလုပ်ပေး                               |
| `.Result` နဲ့ Async Result ယူ      | Web API မှာ `await` သုံးမယ်                 |
| Database Call ကို `Task.Run()` ပတ် | Native Async API သုံးမယ်                    |
| Async Method ဆို `async void`      | `Task` / `Task<T>` သုံးမယ်                  |

### ၂၃။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁**

ဒီ Method ရဲ့ Return Type က ဘာဖြစ်သင့်လဲ။

> Database ဆီ User ရှာမယ်။ User ရနိုင်သလို မရှိရင် `null` ရနိုင်တယ်။ Async ဖြစ်ရမယ်။

**လေ့ကျင့်ခန်း ၂**

ဒီ Code မှာ Request Cancel ဖြစ်ရင် Delay ရပ်မလား။

```csharp
public async Task WorkAsync(
    CancellationToken cancellationToken)
{
    await Task.Delay(10000);
}
```

ဘယ်လိုပြင်မလဲ။

**လေ့ကျင့်ခန်း ၃**

ဒီ Code ရဲ့ Message အစဉ်က ဘာလဲ။

```csharp
Console.WriteLine("A");

await Task.Delay(1000);

Console.WriteLine("B");
```

**လေ့ကျင့်ခန်း ၄**

Client က Timeout ဖြစ်သွားရင် Database Insert မဖြစ်ခဲ့ဘူးလို့ သတ်မှတ်လို့ရသလား။

### လေ့ကျင့်ခန်း အဖြေများ

**၁။**

```csharp
Task<User?>
```

ဥပမာ—

```csharp
Task<User?> GetByIdAsync(
    long id,
    CancellationToken cancellationToken = default);
```

**၂။** Token ကို Delay ဆီ မပို့ထားလို့ အဲဒီ Token ကြောင့် မရပ်ပါဘူး။

ပြင်ထားတဲ့ပုံစံ—

```csharp
await Task.Delay(10000, cancellationToken);
```

**၃။** `A` → တစ်စက္ကန့်ခန့်စောင့် → `B`။

**၄။** မရပါဘူး။ Response မရခင် Database အလုပ် ပြီးဆုံးပြီးသား ဖြစ်နိုင်တယ်။

နောက် **“Next”** ဆိုရင် **သင်ခန်းစာ ၉ — Scalar နဲ့ API စမ်းသပ်ခြင်း** ကို ဆက်သင်မယ်။ အရင်အခန်းတွေက Endpoints တွေကို Browser UI ကနေ Request ပို့စမ်းမယ်။
