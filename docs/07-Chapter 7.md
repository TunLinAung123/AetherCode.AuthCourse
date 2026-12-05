## သင်ခန်းစာ ၇ — Dependency Injection နဲ့ Service Lifetimes

ဒီအခန်းမှာ **Controller လိုအပ်တဲ့ Objects တွေကို ဘယ်သူဖန်တီးပေးသလဲ၊ ဘယ်အချိန် အသစ်ဖန်တီးသလဲ၊ ဘယ်အချိန် အတူတူပြန်သုံးသလဲ** ဆိုတာ သင်မယ်။

နောက်ပိုင်း Auth Service၊ Repositories နဲ့ Database Transaction တွေ ရေးတဲ့အခါ ဒီအခန်းက အရေးကြီးပါတယ်။

### ၁။ Dependency ဆိုတာဘာလဲ

**Class တစ်ခု အလုပ်လုပ်ဖို့ လိုအပ်တဲ့ အခြား Object ကို Dependency လို့ ခေါ်တယ်။**

ဥပမာ—

```csharp
public sealed class AuthService
{
    private readonly UserRepository _userRepository;

    public AuthService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }
}
```

ဒီမှာ `AuthService` အတွက် `UserRepository` က Dependency ပါ။

နောက်ပိုင်း Login Flow မှာ—

- Controller က Auth Service ကို လိုမယ်။
- Auth Service က User Repository ကို လိုမယ်။
- Repository က Database Session ကို လိုမယ်။

ဒီ Objects တွေကို ချိတ်ဆက်ပေးဖို့ လိုလာတယ်။

### ၂။ Dependency Injection မသုံးရင်

Controller ထဲမှာ ကိုယ်တိုင် Object ဖန်တီးနိုင်တယ်—

```csharp
public sealed class GreetingController : ControllerBase
{
    private readonly GreetingService _service =
        new GreetingService();
}
```

အရိုးရှင်းဆုံးအခြေအနေမှာ အလုပ်လုပ်တယ်။ ဒါပေမယ့် `GreetingService` က Configuration နဲ့ Repository လိုလာရင်—

```csharp
var repository = new UserRepository(...);
var service = new GreetingService(repository, ...);
```

လို Controller က Dependencies တွေပါ ဖန်တီးပေးရတော့မယ်။

ရလာတဲ့ပြဿနာတွေက—

- Controller က Object တည်ဆောက်ပုံကိုပါ သိနေရတယ်။
- Service Implementation ပြောင်းရင် Controller ကို ပြင်ရနိုင်တယ်။
- Object Lifetime စီမံရခက်တယ်။
- စမ်းသပ်ဖို့ Dependency အစားထိုးရခက်တယ်။

### ၃။ Dependency Injection ဆိုတာဘာလဲ

**Dependency Injection — DI ဆိုတာ Class လိုအပ်တဲ့ Dependency ကို အပြင်ကနေ ထည့်ပေးတဲ့ပုံစံပါ။**

```csharp
public sealed class GreetingController : ControllerBase
{
    private readonly IGreetingService _service;

    public GreetingController(IGreetingService service)
    {
        _service = service;
    }
}
```

Controller က Service ကို ကိုယ်တိုင် `new` မလုပ်တော့ဘူး။ Constructor ကနေ လက်ခံတယ်။

ASP.NET Core မှာ Built-in DI Container ရှိတယ်။ Container က—

1. Registered Services တွေကို သိထားတယ်။
2. လိုအပ်တဲ့ Objects တွေ ဖန်တီးတယ်။
3. Dependencies တွေ ချိတ်ဆက်ပေးတယ်။
4. Lifetime အတိုင်း ပြန်သုံးပေးတယ်။
5. ကိုယ်စီမံဖန်တီးထားတဲ့ Disposable Services တွေကို သင့်တော်တဲ့အချိန် Dispose လုပ်ပေးတယ်။

**DI ကို Interface မပါဘဲလည်း သုံးနိုင်ပါတယ်။** Interface က Implementation အစားထိုးဖို့နဲ့ Contract သတ်မှတ်ဖို့ အသုံးဝင်တာပါ။

### ၄။ Interface နဲ့ Implementation

Interface က **ဘာလုပ်နိုင်ရမလဲ** ဆိုတာ သတ်မှတ်တယ်—

```csharp
public interface IGreetingService
{
    string Greet(string name);
}
```

Implementation က **ဘယ်လိုလုပ်မလဲ** ဆိုတာ ရေးတယ်—

```csharp
public sealed class GreetingService : IGreetingService
{
    public string Greet(string name)
    {
        return $"Hello, {name}!";
    }
}
```

DI Registration က နှစ်ခုကို ချိတ်တယ်—

```csharp
builder.Services.AddScoped<IGreetingService, GreetingService>();
```

အဓိပ္ပါယ်က—

> `IGreetingService` လိုလာရင် `GreetingService` ကို အသုံးပြုပေးပါ။ Lifetime က Scoped ဖြစ်တယ်။

### ၅။ Greeting Service လက်တွေ့ရေးမယ်

`AuthCourse.Api` ထဲမှာ **`Services`** Folder ဖန်တီးပါ။

**`Services/IGreetingService.cs`**

```csharp
namespace AuthCourse.Api.Services;

public interface IGreetingService
{
    string Greet(string name);
}
```

**`Services/GreetingService.cs`**

```csharp
namespace AuthCourse.Api.Services;

public sealed class GreetingService : IGreetingService
{
    public string Greet(string name)
    {
        return $"Hello, {name.Trim()}!";
    }
}
```

**`Controllers/GreetingController.cs`**

```csharp
using AuthCourse.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/greetings")]
public sealed class GreetingController : ControllerBase
{
    private readonly IGreetingService _service;

    public GreetingController(IGreetingService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Get([FromQuery] string name = "Developer")
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest(new
            {
                Message = "Name is required."
            });
        }

        return Ok(new
        {
            Message = _service.Greet(name)
        });
    }
}
```

`Program.cs` ရဲ့ အပေါ်မှာ—

```csharp
using AuthCourse.Api.Services;
```

ထည့်ပါ။

`builder.Build()` မတိုင်ခင် Register လုပ်ပါ—

```csharp
builder.Services.AddScoped<IGreetingService, GreetingService>();
```

API Restart လုပ်ပြီး—

```powershell
curl.exe -i "https://localhost:7100/api/greetings?name=Aung"
```

ခေါ်ပါ။

Result—

```json
{
  "message": "Hello, Aung!"
}
```

ဒီမှာ Framework က `GreetingController` ဖန်တီးတဲ့အခါ Constructor အတွက် `IGreetingService` လိုတာကို သိပြီး Registered `GreetingService` ထည့်ပေးတယ်။

### ၆။ Service Lifetime ဆိုတာဘာလဲ

**Lifetime က DI Container က Service Instance တစ်ခုကို ဘယ်လောက်ကြာ ပြန်သုံးမလဲ သတ်မှတ်တာပါ။**

သုံးမျိုးရှိတယ်—

| Lifetime    | Instance ဖန်တီးပုံ                              |
| ----------- | ----------------------------------------------- |
| `Transient` | Container က Resolve လုပ်ပေးတဲ့အကြိမ်တိုင်း အသစ် |
| `Scoped`    | Scope တစ်ခုအတွင်း Instance တစ်ခု                |
| `Singleton` | Container တစ်ခုအတွက် Instance တစ်ခု             |

ASP.NET Core ရဲ့ ပုံမှန် HTTP Request တစ်ခုမှာ Request Scope တစ်ခုရှိလို့ **Scoped Service ကို Request တစ်ခုအတွင်း အတူတူပြန်သုံးပြီး နောက် Request မှာ အသစ်ရမယ်။** [Microsoft Learn](https://learn.microsoft.com/en-sg/dotnet/core/extensions/dependency-injection/service-lifetimes?utm_source=chatgpt.com)

### ၇။ `Transient` ကို သေချာနားလည်မယ်

```csharp
builder.Services.AddTransient<IGreetingService, GreetingService>();
```

Container က Service လိုအပ်လို့ Resolve လုပ်ပေးတဲ့အကြိမ်တိုင်း Instance အသစ် ဖန်တီးမယ်။

**Service Method ခေါ်တိုင်း အသစ်ဖြစ်တာ မဟုတ်ပါဘူး။**

```csharp
_service.Greet("Aung");
_service.Greet("Tun");
```

ဒီမှာ `_service` တစ်ခုတည်းပေါ် Method နှစ်ခါခေါ်တာ ဖြစ်တယ်။ Registration က Transient ဖြစ်လည်း Method ခေါ်တိုင်း Container က Object အသစ် မထည့်ပေးပါဘူး။

### ၈။ `Scoped` ကို သေချာနားလည်မယ်

```csharp
builder.Services.AddScoped<IGreetingService, GreetingService>();
```

Request တစ်ခုအတွင်း Controller နဲ့ အခြား Services တွေက **တူညီတဲ့ Registered Service** ကို လိုရင် Instance တစ်ခုတည်း ရနိုင်တယ်။

နောက် Request မှာတော့ Instance အသစ် ဖြစ်မယ်။

**Scoped ဆိုတာ Login Session တစ်ခုအတွက် တစ်ခု မဟုတ်ပါဘူး။**

User တစ်ယောက်က—

```http
GET /api/users/me
GET /api/users/me/sessions
```

ခေါ်ရင် Requests နှစ်ခုဖြစ်လို့ ပုံမှန်အားဖြင့် Scopes နှစ်ခု၊ Scoped Instances နှစ်ခု ဖြစ်မယ်။

### ၉။ `Singleton` ကို သေချာနားလည်မယ်

```csharp
builder.Services.AddSingleton<IGreetingService, GreetingService>();
```

Container တစ်ခုအတွင်း Service Instance တစ်ခုကို ပြန်သုံးမယ်။ ပုံမှန် Application မှာ App ပိတ်ပြီး ပြန်စမှ Instance အသစ် ဖြစ်လာတယ်။

ဒါပေမယ့်—

- API Instances နှစ်ခု Run ထားရင် တစ်ခုစီမှာ Singleton သီးခြားရှိမယ်။
- Singleton ဆိုတာ Distributed System တစ်ခုလုံးအတွက် တစ်ခုတည်း မဟုတ်ပါဘူး။

Singleton ကို Requests အများကြီးက တစ်ပြိုင်နက် အသုံးပြုနိုင်လို့ **Thread-safe ဖြစ်ရမယ်။** DI Container က Service ကို ဖန်တီးပေးနိုင်တာနဲ့ Service ထဲက Mutable State ကို အလိုအလျောက် Thread-safe လုပ်ပေးတာ မဟုတ်ပါဘူး။ [Microsoft Learn](https://learn.microsoft.com/en-sg/dotnet/core/extensions/dependency-injection-guidelines?utm_source=chatgpt.com)

### ၁၀။ Lifetimes ကို Object ID နဲ့ စမ်းမယ်

Object အသစ်ဖန်တီးတိုင်း `Guid` အသစ်ထုတ်မယ်။ Request တစ်ခုထဲမှာ Service တစ်မျိုးကို နှစ်ကြိမ် Inject လုပ်ပြီး IDs နှိုင်းယှဉ်မယ်။

**`Services/LifetimeDemoServices.cs`** ဖန်တီးပါ—

```csharp
namespace AuthCourse.Api.Services;

public sealed class TransientProbe
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed class ScopedProbe
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed class SingletonProbe
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}
```

ဒီ Classes တွေမှာ Object တည်ဆောက်ချိန် `InstanceId` သတ်မှတ်ပြီး နောက်မပြောင်းပါဘူး။

**`Controllers/LifetimeDemoController.cs`** ဖန်တီးပါ—

```csharp
using AuthCourse.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/lifetime-demo")]
public sealed class LifetimeDemoController : ControllerBase
{
    private readonly TransientProbe _transientFirst;
    private readonly TransientProbe _transientSecond;

    private readonly ScopedProbe _scopedFirst;
    private readonly ScopedProbe _scopedSecond;

    private readonly SingletonProbe _singletonFirst;
    private readonly SingletonProbe _singletonSecond;

    public LifetimeDemoController(
        TransientProbe transientFirst,
        TransientProbe transientSecond,
        ScopedProbe scopedFirst,
        ScopedProbe scopedSecond,
        SingletonProbe singletonFirst,
        SingletonProbe singletonSecond)
    {
        _transientFirst = transientFirst;
        _transientSecond = transientSecond;

        _scopedFirst = scopedFirst;
        _scopedSecond = scopedSecond;

        _singletonFirst = singletonFirst;
        _singletonSecond = singletonSecond;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Transient = new
            {
                First = _transientFirst.InstanceId,
                Second = _transientSecond.InstanceId,
                SameInstance =
                    ReferenceEquals(_transientFirst, _transientSecond)
            },
            Scoped = new
            {
                First = _scopedFirst.InstanceId,
                Second = _scopedSecond.InstanceId,
                SameInstance =
                    ReferenceEquals(_scopedFirst, _scopedSecond)
            },
            Singleton = new
            {
                First = _singletonFirst.InstanceId,
                Second = _singletonSecond.InstanceId,
                SameInstance =
                    ReferenceEquals(_singletonFirst, _singletonSecond)
            }
        });
    }
}
```

`ReferenceEquals()` က Variable နှစ်ခုက **Object တစ်ခုတည်းကို ရည်ညွှန်းနေလား** စစ်တာပါ။

### ၁၁။ `Program.cs` မှာ Register လုပ်မယ်

`builder.Build()` မတိုင်ခင် ဒီ Registrations ထည့်ပါ—

```csharp
builder.Services.AddTransient<TransientProbe>();
builder.Services.AddScoped<ScopedProbe>();
builder.Services.AddSingleton<SingletonProbe>();
```

ဒီအခန်းအတွက် `Program.cs` အပြည့်အစုံကို ဒီလိုထားနိုင်တယ်—

```csharp
using AuthCourse.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IGreetingService, GreetingService>();

builder.Services.AddTransient<TransientProbe>();
builder.Services.AddScoped<ScopedProbe>();
builder.Services.AddSingleton<SingletonProbe>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
```

အရင်အခန်းက A၊ B Middleware Logging လေ့ကျင့်ခန်းတွေကို ဒီအဆင့်မှာ ဖယ်ထားနိုင်တယ်။ `StatusController` နဲ့ `BindingDemoController` က ဆက်အလုပ်လုပ်မယ်။

### ၁၂။ Request နှစ်ခု ပို့စမ်းမယ်

API Restart လုပ်ပြီး—

```powershell
curl.exe -i https://localhost:7100/api/lifetime-demo
```

နှစ်ခါ ခေါ်ပါ။

တကယ့် Response မှာ IDs တွေက GUIDs ဖြစ်မယ်။ နှိုင်းယှဉ်ရလွယ်အောင် အောက်မှာ အမည်တိုနဲ့ ဖော်ပြထားတယ်—

| Lifetime  | Request ၁ — First / Second | Request ၂ — First / Second |
| --------- | -------------------------- | -------------------------- |
| Transient | `T1` / `T2`                | `T3` / `T4`                |
| Scoped    | `S1` / `S1`                | `S2` / `S2`                |
| Singleton | `G1` / `G1`                | `G1` / `G1`                |

Request တစ်ခုစီရဲ့—

```json
"sameInstance"
```

တန်ဖိုးက—

| Lifetime  | `sameInstance` |
| --------- | -------------- |
| Transient | `false`        |
| Scoped    | `true`         |
| Singleton | `true`         |

API ကို ရပ်ပြီး ပြန် Run လုပ်ရင် Singleton ID လည်း အသစ် ဖြစ်မယ်။

ဒီစမ်းသပ်မှုမှာ **Service Type တစ်ခုစီကို Registration တစ်ခုစီနဲ့ Register လုပ်ထားတာ** ဖြစ်တယ်။

### ၁၃။ Dependency Chain ကို Container က ဆောက်ပေးတယ်

နောက်ပိုင်း ဒီလိုဖြစ်လာမယ်—

```csharp
public AuthController(IAuthService authService)
```

```csharp
public AuthService(IUserRepository userRepository)
```

```csharp
public UserRepository(DbSession dbSession)
```

သင့်တော်တဲ့ Registrations ရှိရင် Container က—

1. `AuthController` အတွက် `IAuthService` ရှာတယ်။
2. `AuthService` ဖန်တီးဖို့ `IUserRepository` ရှာတယ်။
3. `UserRepository` ဖန်တီးဖို့ `DbSession` ရှာတယ်။
4. Dependencies ပြည့်သွားရင် Objects တွေကို ချိတ်ဆက်ပေးတယ်။

Controller က ဒီ Objects အကုန်ကို ကိုယ်တိုင် `new` လုပ်စရာ မလိုတော့ဘူး။

### ၁၄။ Scoped ကို Singleton ထဲ တိုက်ရိုက်မထည့်ရတဲ့အကြောင်း

ဒီလို Registration ရှိတယ်ဆိုပါစို့—

```csharp
builder.Services.AddScoped<DbSession>();
builder.Services.AddSingleton<ReportService>();
```

ပြီးတော့—

```csharp
public sealed class ReportService
{
    private readonly DbSession _dbSession;

    public ReportService(DbSession dbSession)
    {
        _dbSession = dbSession;
    }
}
```

ဒီလိုလုပ်ရင် အသက်ရှည်တဲ့ Singleton က Request အတွက် Scoped Dependency ကို ကိုင်ထားတော့မယ်။

ဒါက Lifetime မကိုက်တဲ့ **Captive Dependency** ဖြစ်တယ်။ Development Scope Validation က ဒီလို Scoped-to-Singleton Injection ကို Error နဲ့ ဖမ်းပေးနိုင်တယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/overview?WC.m_id=dapine&utm_source=chatgpt.com)

ပုံမှန်အားဖြင့် ဒီဥပမာမှာ `ReportService` ကို Scoped ပြောင်းဖို့ စဉ်းစားရမယ်—

```csharp
builder.Services.AddScoped<ReportService>();
```

Singleton Background Service လိုနေရာမှာ Scoped Service တကယ်လိုရင် `IServiceScopeFactory` နဲ့ Explicit Scope ဖန်တီးပြီး အသုံးပြုနိုင်တယ်။ အဲဒါကို Background Tasks ပါလာတဲ့အခါ ဆက်လေ့လာမယ်။

### ၁၅။ Scoped ဖြစ်တာနဲ့ Thread-safe ဖြစ်သလား

**မဖြစ်ပါဘူး။**

Scoped က Lifetime ကိုပဲ သတ်မှတ်တယ်။ Request တစ်ခုထဲမှာ Tasks တွေ တစ်ပြိုင်နက် Run လုပ်ပြီး Shared Object ကို အသုံးပြုရင် Concurrency ပြဿနာ ဖြစ်နိုင်တယ်။

ဥပမာ နောက်ပိုင်း Request တစ်ခုထဲမှာ Repositories အားလုံးက `DbSession` တစ်ခုတည်းကို အသုံးပြုမယ်ဆိုရင်—

- Connection တစ်ခု
- Transaction တစ်ခု

ကို Share လုပ်နိုင်တယ်။

အဲဒီ Connection ပေါ် Database Commands တွေကို အကြောင်းမဲ့ `Task.WhenAll()` နဲ့ တစ်ပြိုင်နက် မလုပ်ရပါဘူး။ Database Provider ရဲ့ Connection အသုံးပြုမှုစည်းမျဉ်းကို လိုက်နာရမယ်။

### ၁၆။ ကိုယ့် Project မှာ Lifetime ဘယ်လိုရွေးမလဲ

ဒီ Course အတွက် အခြေခံရွေးချယ်မှုက—

| Component                | သုံးမယ့် Lifetime | အကြောင်းရင်း                              |
| ------------------------ | ----------------- | ----------------------------------------- |
| Auth Service             | Scoped            | Request Scope နဲ့ Repositories သုံးမယ်    |
| User Repository          | Scoped            | Request ရဲ့ Database Session သုံးမယ်      |
| Refresh Token Repository | Scoped            | တူညီတဲ့ Transaction ထဲ ပါနိုင်မယ်         |
| `DbSession`              | Scoped            | Request တစ်ခုအတွင်း Session Share လုပ်မယ် |
| Unit of Work             | Scoped            | အဲဒီ Session ရဲ့ Transaction စီမံမယ်      |

**Lifetime ကို Class အမည်ကြည့်ပြီး မဆုံးဖြတ်ပါဘူး။** Dependencies၊ Mutable State၊ Thread Safety နဲ့ Sharing လိုအပ်ချက်အပေါ် ဆုံးဖြတ်တယ်။

ဒီအခန်းရဲ့ `GreetingService` လို ရိုးရိုး Stateless Service က Transient နဲ့လည်း သင့်တော်နိုင်တယ်။ ဒီနေရာမှာ Scoped သုံးတာက Registration နဲ့ Injection လေ့ကျင့်ဖို့ပါ။

### ၁၇။ Objects တွေကို ဘယ်သူ Dispose လုပ်မလဲ

Container က ဖန်တီးစီမံပေးထားတဲ့ Service က `IDisposable` သို့မဟုတ် `IAsyncDisposable` ဖြစ်ရင် သင့်တော်တဲ့ Lifetime အဆုံးမှာ Container က Cleanup လုပ်ပေးတယ်။

ဥပမာ Scoped Service ကို Request Scope အဆုံးမှာ Cleanup လုပ်ပေးတယ်။

ဒါကြောင့် Inject လုပ်ရထားတဲ့ Shared Service ကို ကိုယ်က အကြောင်းမဲ့—

```csharp
_service.Dispose();
```

မလုပ်ရပါဘူး။ အခြား Component က ဆက်အသုံးပြုနေသေးနိုင်တယ်။

ဒီစည်းမျဉ်းက Service က Method တစ်ခုအတွင်း ကိုယ်တိုင်ဖွင့်ထားတဲ့ Resource တွေကို မပိတ်ရဘူးလို့ ဆိုလိုတာတော့ မဟုတ်ပါဘူး။ **Resource ကို ဘယ်သူပိုင်ပြီး ဘယ်သူ Cleanup လုပ်ရမလဲ** ခွဲသတ်မှတ်ရမယ်။

### ၁၈။ ဖြစ်လေ့ရှိတဲ့ Errors

| Error / ပြဿနာ                                          | ဖြစ်နိုင်တဲ့အကြောင်း                                      |
| ------------------------------------------------------ | --------------------------------------------------------- |
| `Unable to resolve service for type ...`               | လိုအပ်တဲ့ Service Register မလုပ်ထား                       |
| `Cannot consume scoped service ... from singleton ...` | Lifetime မကိုက်                                           |
| Dependency ဆက်တိုက်ပြန်ပတ်နေခြင်း                      | Service A က B လို၊ B က A ပြန်လို                          |
| Singleton ထဲ User Data တွေ ရောနေခြင်း                  | Request-specific State ကို Singleton ထဲ သိမ်းထား          |
| Transient Method ခေါ်တိုင်း ID မပြောင်း                | Method ခေါ်တာနဲ့ Resolve လုပ်တာ မတူ                       |
| Request အားလုံး Scoped ID တူနေခြင်း                    | Scoped ကို Root / Singleton ကနေ မှား Resolve လုပ်ထားနိုင် |

Controller နဲ့ Business Services တွေမှာ Dependencies ကို Constructor Parameters နဲ့ ရှင်းလင်းစွာ လက်ခံတာကို ဦးစားပေးမယ်။ နေရာတိုင်းက `IServiceProvider` နဲ့ ကိုယ်တိုင် Service ရှာယူတဲ့ပုံစံ မသုံးပါဘူး။

### ၁၉။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁**

ဒီ Registration က ဘာပြောတာလဲ—

```csharp
builder.Services.AddScoped<IGreetingService, GreetingService>();
```

**လေ့ကျင့်ခန်း ၂**

Transient Service တစ်ခုကို Constructor ကနေ တစ်ခါ Inject လုပ်ထားပြီး Method ကို ငါးခါခေါ်ရင် Instance ငါးခု ဖြစ်မလား။

**လေ့ကျင့်ခန်း ၃**

User တစ်ယောက်က Login လုပ်ပြီး API Requests ဆယ်ခု ပို့တယ်။ Scoped Service က Login တစ်ခုလုံးအတွက် တစ်ခုတည်းလား၊ Request တစ်ခုစီအတွက် သီးခြားလား။

**လေ့ကျင့်ခန်း ၄**

`LifetimeDemoController` မှာ `ScopedProbe` ကို Registration ကနေ Transient ပြောင်းပါ—

```csharp
builder.Services.AddTransient<ScopedProbe>();
```

Request ထဲက `scoped.sameInstance` က ဘာဖြစ်မလဲ။ စမ်းပြီးနောက် `AddScoped` ပြန်ထားပါ။

### လေ့ကျင့်ခန်း အဖြေများ

**၁။** `IGreetingService` လိုတဲ့အခါ `GreetingService` ပေးမယ်။ Scope တစ်ခုအတွင်း Instance တစ်ခုကို ပြန်သုံးမယ်။

**၂။** မဖြစ်ပါဘူး။ Inject လုပ်ထားတဲ့ Instance တစ်ခုတည်းပေါ် Method ငါးခါခေါ်တာပါ။

**၃။** ပုံမှန် HTTP Requests တွေမှာ Request တစ်ခုစီအတွက် Scope သီးခြားဖြစ်တယ်။ Login Session နဲ့ DI Scope မတူပါဘူး။

**၄။** `false` ဖြစ်မယ်။ Class အမည်က `ScopedProbe` ဖြစ်နေလည်း Registration က Transient ဆိုတော့ Lifetime က Transient ဖြစ်တယ်။

နောက် **“Next”** ဆိုရင် **သင်ခန်းစာ ၈ — `async/await` နဲ့ `CancellationToken`** ကို ဆက်သင်မယ်။
