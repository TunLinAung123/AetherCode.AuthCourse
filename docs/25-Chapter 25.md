## Lesson 25 — Controller၊ Service၊ Repository တာဝန်ခွဲခြင်း

Lesson 24 မှာ Controller ထဲက SQL ကို Repository ထဲ ရွှေ့ပြီးပြီ။

ဒီနေ့ **Controller နဲ့ Repository ကြား Service ထည့်မယ်။** အရင် GetById နဲ့ Create Endpoint တွေကိုပဲ ဆက်ပြင်မယ်။

ဒီအခန်းကစပြီး Controller၊ Service နဲ့ Repository တွေမှာ **Primary Constructor** ပုံစံကို အသုံးပြုမယ်။ Dependencies တွေကိုလည်း `itemService`၊ `itemRepository` လို Parameter Name တွေနဲ့ တိုက်ရိုက်အသုံးပြုမယ်။

### 1. Concept — Service ဘာကြောင့်လိုသလဲ

နောက် Login ရေးတဲ့အခါ လုပ်ရမယ့်အလုပ်တွေက—

- User ရှာမယ်။
- Account Status စစ်မယ်။
- Lockout စစ်မယ်။
- Password စစ်မယ်။
- Failed Attempts ပြင်မယ်။
- Session ဖန်တီးမယ်။
- Tokens ထုတ်မယ်။

ဒီအစီအစဉ်တစ်ခုလုံးကို Controller ထဲ ထည့်ထားရင် HTTP Handling နဲ့ Authentication Rules ရောသွားမယ်။

Repository ထဲ ထည့်ထားရင်လည်း SQL နဲ့ Login Flow ရောသွားမယ်။

အဲဒီ **Use Case တစ်ခုရဲ့ လုပ်ဆောင်မှုအစီအစဉ်** ကို Service က တာဝန်ယူမယ်။

| Layer      | တာဝန်                                                 |
| ---------- | ----------------------------------------------------- |
| Controller | HTTP Request လက်ခံ၊ Service ခေါ်၊ HTTP Response ပြန်  |
| Service    | Input Rules၊ Business Rules၊ လုပ်ဆောင်မှုအစီအစဉ် စီမံ |
| Repository | SQL နဲ့ Database ဖတ်/သိမ်း                            |
| Database   | Constraints နဲ့ Data Integrity ထိန်း                  |

Input Validation ကို နောက် FluentValidation သင်တဲ့အခါ သီးခြားခွဲမယ်။ ဒီနေ့တော့ လက်ရှိ Name Validation ကို Service ထဲ ရွှေ့ပြီး Flow ကို နားလည်အောင်လုပ်မယ်။

### 2. ဒီနေ့အတွက် Architecture

Create Request ဝင်လာရင်—

1. Controller က Request လက်ခံမယ်။
2. Service ကို ခေါ်မယ်။
3. Service က Name စစ်ပြီး Trim လုပ်မယ်။
4. မှန်ရင် Repository နဲ့ သိမ်းမယ်။
5. Service က Result ပြန်မယ်။
6. Controller က Result အလိုက် `400` သို့မဟုတ် `201` ပြန်မယ်။

Service က `TypedResults` မသုံးဘူး။ HTTP Status Code ကို Controller ကပဲ သတ်မှတ်မယ်။

---

### 3. Controller မှာ လိုချင်တဲ့ Code ကို အရင်ကြည့်မယ်

Create Action ထဲမှာ နောက်ဆုံး ဒီလိုရေးချင်တယ်။

```csharp
var result =
    await itemService.CreateAsync(request, ct);
```

GetById မှာတော့—

```csharp
var response =
    await itemService.GetByIdAsync(id, ct);
```

ဒါကြောင့် Service မှာ Method နှစ်ခုလိုတယ်။

အခုက **Preview** ပါ။ Service မရေးရသေးလို့ Controller ကို မပြောင်းသေးပါနဲ့။

### 4. Service Result ကို သတ်မှတ်မယ်

Create လုပ်တဲ့အခါ—

- အောင်မြင်နိုင်တယ်။
- Name အလွတ်ဖြစ်နိုင်တယ်။
- Name ရှည်လွန်းနိုင်တယ်။

ဒီရလဒ်တွေကို HTTP နဲ့မချိတ်ဘဲ ကိုယ်စားပြုဖို့ Result Types ရေးမယ်။

`Features/DapperDemo/CreateDemoItemResult.cs` ဖန်တီးပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;

namespace AuthCourse.Api.Features.DapperDemo;

public abstract record CreateDemoItemResult
{
    public sealed record Success(
        DemoItemResponse Item) : CreateDemoItemResult;

    public sealed record Invalid(
        string Message) : CreateDemoItemResult;
}
```

ဒီပုံစံမှာ Result က—

```csharp
CreateDemoItemResult.Success
```

သို့မဟုတ်—

```csharp
CreateDemoItemResult.Invalid
```

တစ်မျိုးမျိုး ဖြစ်မယ်။

အောင်မြင်တဲ့ Result မှာ `Item` ပါမယ်။ Invalid ဖြစ်ရင် `Message` ပါမယ်။

`Success = true` ဖြစ်ပေမယ့် `Item = null` ဖြစ်နေတဲ့ Result မျိုး မတည်ဆောက်ရအောင် ခွဲထားတာပါ။

### 5. Service Interface ရေးမယ်

`Features/DapperDemo/IDemoItemService.cs` ဖန်တီးပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;

namespace AuthCourse.Api.Features.DapperDemo;

public interface IDemoItemService
{
    Task<DemoItemResponse?> GetByIdAsync(
        long id,
        CancellationToken ct = default);

    Task<CreateDemoItemResult> CreateAsync(
        CreateDemoItemRequest request,
        CancellationToken ct = default);
}
```

ဒီ Course ရဲ့ လက်ရှိပုံစံမှာ Service က Request DTO လက်ခံပြီး Response DTO ပြန်ပေးမယ်။

Repository ကတော့ အရင်လို Database Model နဲ့ပဲ ဆက်အလုပ်လုပ်မယ်။

```csharp
Task<DemoItem?> GetByIdAsync(...);

Task<DemoItem> CreateAsync(...);
```

### 6. Service အကြမ်းရေးမယ်

`Features/DapperDemo/DemoItemService.cs` မှာ အရင်ဒီလိုရေးနိုင်တယ်။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoItemService(
    IDemoItemRepository itemRepository) : IDemoItemService
{
    public Task<DemoItemResponse?> GetByIdAsync(
        long id,
        CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public Task<CreateDemoItemResult> CreateAsync(
        CreateDemoItemRequest request,
        CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
```

ဒီအဆင့်မှာ Compile ရတယ်။ ခေါ်ရင်တော့ `NotImplementedException` ထွက်မယ်။

Primary Constructor ထဲက—

```csharp
IDemoItemRepository itemRepository
```

ကို Class ရဲ့ Methods တွေမှာ တိုက်ရိုက်အသုံးပြုနိုင်တယ်။ Class Primary Constructor Parameters တွေက Record လို Public Properties အလိုအလျောက် ဖြစ်မလာဘူး။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/primary-constructors?utm_source=chatgpt.com)

---

### 7. Service Implementation ကို ဖြည့်မယ်

အပေါ်က Skeleton ကို အောက်က Code နဲ့ အစားထိုးပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoItemService(
    IDemoItemRepository itemRepository) : IDemoItemService
{
    public async Task<DemoItemResponse?> GetByIdAsync(
        long id,
        CancellationToken ct = default)
    {
        var item =
            await itemRepository.GetByIdAsync(id, ct);

        if (item is null)
        {
            return null;
        }

        return ToResponse(item);
    }

    public async Task<CreateDemoItemResult> CreateAsync(
        CreateDemoItemRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return new CreateDemoItemResult.Invalid(
                "Name is required.");
        }

        var name = request.Name.Trim();

        if (name.Length > 100)
        {
            return new CreateDemoItemResult.Invalid(
                "Name must not exceed 100 characters.");
        }

        var item =
            await itemRepository.CreateAsync(
                name,
                request.IsEnabled,
                ct);

        var response = ToResponse(item);

        return new CreateDemoItemResult.Success(response);
    }

    private static DemoItemResponse ToResponse(DemoItem item)
    {
        return new DemoItemResponse
        {
            Id = item.Id,
            Name = item.Name,
            IsEnabled = item.IsEnabled
        };
    }
}
```

#### GetById မှာ

```csharp
var item =
    await itemRepository.GetByIdAsync(id, ct);
```

Repository က `DemoItem` ပြန်ပေးတယ်။

Service က—

```csharp
return ToResponse(item);
```

နဲ့ `DemoItemResponse` ပြောင်းပေးတယ်။

Row မရှိရင် `null` ပြန်တယ်။ `404` ကိုတော့ Service က မဆုံးဖြတ်ဘူး။

#### Create မှာ

Validation မအောင်ရင်—

```csharp
return new CreateDemoItemResult.Invalid(
    "Name is required.");
```

ဒီမှာပဲ ပြန်ထွက်လို့ Repository ကို မခေါ်တော့ဘူး။

အောင်ရင်—

```csharp
await itemRepository.CreateAsync(...);
```

နဲ့ သိမ်းပြီး Success Result ပြန်ပေးတယ်။

#### `ToResponse` ကို ဘာကြောင့်ခွဲသလဲ

Methods နှစ်ခုလုံးမှာ Mapping Code ထပ်နေတဲ့အတွက် သေးငယ်တဲ့ Private Method ခွဲထားတာပါ။

ဒီနေရာမှာ AutoMapper လို Library ထပ်ထည့်ဖို့ မလိုသေးဘူး။

---

### 8. Repository ကို Primary Constructor ပြောင်းမယ်

လက်ရှိ `DemoItemRepository` ရဲ့ Class Declaration၊ Field နဲ့ Constructor အပိုင်းကို ပြောင်းမယ်။

အရင်—

```csharp
public sealed class DemoItemRepository : IDemoItemRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public DemoItemRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    // Methods...
}
```

အစား—

```csharp
public sealed class DemoItemRepository(
    NpgsqlDataSource dataSource) : IDemoItemRepository
{
    // Existing methods...
}
```

သုံးပါ။

Methods နှစ်ခုထဲက—

```csharp
await _dataSource.OpenConnectionAsync(ct);
```

ကို—

```csharp
await dataSource.OpenConnectionAsync(ct);
```

ပြောင်းပါ။

**SQL၊ Parameters နဲ့ Method Signatures တွေကို ပြောင်းစရာမလိုဘူး။**

Repository ထဲ Name Validation ကို ထပ်ကူးမထည့်ပါနဲ့။ Database Constraint ကိုတော့ ဆက်ထားမယ်။ Service Rule နဲ့ Database Integrity Check နှစ်ခုလုံးမှာ ကိုယ်ပိုင်တာဝန်ရှိတယ်။

### 9. DI မှာ Service Register လုပ်မယ်

`Program.cs` မှာ ရှိပြီးသား Repository Registration အနီးမှာ ထည့်ပါ။

```csharp
builder.Services.AddScoped<
    IDemoItemRepository,
    DemoItemRepository>();

builder.Services.AddScoped<
    IDemoItemService,
    DemoItemService>();
```

နှစ်ခုလုံး `builder.Build()` မတိုင်မီ ရှိရမယ်။

DI က Dependency တွေကို ဒီအတိုင်း တည်ဆောက်ပေးမယ်။

- Controller လိုတဲ့ Service ကို ရှာမယ်။
- Service လိုတဲ့ Repository ကို ရှာမယ်။
- Repository လိုတဲ့ `NpgsqlDataSource` ကို ပေးမယ်။

---

### 10. Controller ဆီ ပြန်လာမယ်

Controller ကို Primary Constructor ပုံစံသုံးမယ်။

```csharp
[ApiController]
[Route("api/dapper-demo/items")]
public sealed class DapperDemoController(
    NpgsqlDataSource dataSource,
    IDemoItemService itemService,
    IWebHostEnvironment environment) : ControllerBase
{
    // Actions...
}
```

ဒီနေ့ပြောင်းပြီးတဲ့ GetById နဲ့ Create က Service ကိုပဲ ခေါ်တော့မှာဖြစ်လို့ Controller မှာ `IDemoItemRepository` မလိုတော့ဘူး။

လက်ရှိ တခြား Actions တွေအတွက် `dataSource` ကို ဆက်ထားတယ်။

Primary Constructor ပြောင်းတဲ့အခါ အရင် Explicit Constructor နဲ့ Fields ကို ဖယ်ပါ။ မပြောင်းရသေးတဲ့ Actions ထဲမှာလည်း—

```csharp
_dataSource
```

ကို—

```csharp
dataSource
```

ပြောင်းပြီး—

```csharp
_environment
```

ကို—

```csharp
environment
```

ပြောင်းပါ။

### 11. GetById Action အပြီးသတ်

လက်ရှိ GetById Action ကို အစားထိုးပါ။

```csharp
[HttpGet("{id:long}")]
public async Task<Results<
    Ok<DemoItemResponse>,
    NotFound>> GetById(
        [FromRoute] long id,
        CancellationToken ct)
{
    if (!environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    var response =
        await itemService.GetByIdAsync(id, ct);

    if (response is null)
    {
        return TypedResults.NotFound();
    }

    return TypedResults.Ok(response);
}
```

Controller မှာ Mapping Code မရှိတော့ဘူး။ Service က Response အဆင်သင့် ပြန်ပေးတယ်။

### 12. Create Action အပြီးသတ်

လက်ရှိ Create Action ကို အစားထိုးပါ။

```csharp
[HttpPost]
public async Task<Results<
    Created<DemoItemResponse>,
    NotFound,
    BadRequest<DemoErrorResponse>>> Create(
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
            TypedResults.BadRequest(
                new DemoErrorResponse(invalid.Message)),

        _ => throw new InvalidOperationException(
            "Unexpected create item result.")
    };
}
```

`switch` က Result Type အလိုက် HTTP Response ပြောင်းပေးတာပါ။

| Service Result | Controller Response |
| -------------- | ------------------- |
| `Success`      | `201 Created`       |
| `Invalid`      | `400 Bad Request`   |

နောက် Result Type အသစ်တိုးပြီး Controller မှာ Handling မဖြည့်မိရင် နောက်ဆုံး Branch က အမှားကို ထင်ရှားစေမယ်။

ဒီနေရာမှာ Database Exception ကို `400` ပြောင်းမထားဘူး။ Database ပိတ်နေခြင်းက Client Input မှားတာနဲ့ အဓိပ္ပါယ်မတူဘူး။

---

### 13. ဘယ် Code ကို ဘယ်မှာထားမလဲ

Auth Feature တွေ ရေးတဲ့အချိန် ဒီခွဲခြားပုံကို ဆက်သုံးမယ်။

| လုပ်ဆောင်ချက်                          | နေရာ       |
| -------------------------------------- | ---------- |
| `[HttpPost("login")]`                  | Controller |
| `TypedResults.Unauthorized()`          | Controller |
| Login Flow အစီအစဉ်                     | Service    |
| Account Status / Lockout Rule စစ်ခြင်း | Service    |
| Password Verification ခေါ်ခြင်း        | Service    |
| User ရှာတဲ့ SQL                        | Repository |
| Failed Attempts ပြင်တဲ့ SQL            | Repository |
| Unique Phone Number Constraint         | Database   |

Service ရှိလာတာနဲ့ Security အလိုအလျောက်ပြည့်စုံသွားတာ မဟုတ်ဘူး။ Authentication Rules ကို မှန်အောင်ရေးပြီး Layer တစ်ခုစီက တာဝန်ကို ရှင်းအောင်ထားတာပါ။

ဒီနေ့ `IsDevelopment()` စစ်တာက Demo Endpoint ရဲ့ Environment Gate ဖြစ်လို့ Controller မှာပဲ ဆက်ထားတယ်။

### 14. Practical Exercise

`D:\Developer\AuthCourse` မှာ—

```powershell
dotnet build
```

Run ပြီး API ကို Restart လုပ်ပါ။

#### A. ပုံမှန် Create

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "Service Layer Demo",
  "isEnabled": true
}
```

မျှော်လင့်ချက်—

- `201 Created`
- Generated ID ပါမယ်။
- `Location` Header ပါမယ်။
- ID နဲ့ GET ခေါ်ရင် အဲဒီ Item ပြန်ရမယ်။

#### B. Trim စစ်ခြင်း

```json
{
  "name": "   Service Layer Demo   ",
  "isEnabled": true
}
```

Response နဲ့ Database ထဲ Name က—

```text
Service Layer Demo
```

ဖြစ်ရမယ်။

#### C. Invalid Input

```json
{
  "name": "   ",
  "isEnabled": true
}
```

မျှော်လင့်ချက်—

```http
400 Bad Request
```

```json
{
  "message": "Name is required."
}
```

Database Row မတိုးရဘူး။

#### D. Debugger နဲ့ Flow စစ်ခြင်း

Breakpoint သုံးနေရာထားပါ။

1. Controller — `itemService.CreateAsync(...)`
2. Service — `itemRepository.CreateAsync(...)`
3. Repository — `QuerySingleAsync<DemoItem>(...)`

Valid Request ပို့ရင် သုံးနေရာလုံးကို ဖြတ်သွားမယ်။

Whitespace Name ပို့ရင် Service မှာပဲ Invalid Result ပြန်ပြီး Repository Breakpoint ကို မရောက်ရဘူး။

### 15. Common Mistakes

| ပြဿနာ                                             | စစ်ရန်                                                   |
| ------------------------------------------------- | -------------------------------------------------------- |
| Service Resolve မရ                                | `AddScoped<IDemoItemService, DemoItemService>()` ရှိသလား |
| `_environment` မရှိတော့ဘူးလို့ Error              | `environment` လို့ ပြောင်းပြီးပြီလား                     |
| `_dataSource` မရှိတော့ဘူးလို့ Error               | Existing Actions ထဲ `dataSource` လို့ ပြောင်းပြီးပြီလား  |
| Primary Constructor နဲ့ Constructor အဟောင်း ရောနေ | Constructor အဟောင်းနဲ့ မလိုတဲ့ Fields ဖယ်ပါ              |
| Controller နဲ့ Service နှစ်နေရာ Validation ထပ်နေ  | GetById / Create ကို အထက်က Final Code နဲ့ အစားထိုးပါ     |
| Repository ထဲ HTTP Result ပြန်နေ                  | Repository က `DemoItem` သို့မဟုတ် `null` ပြန်မယ်         |
| Service ထဲ SQL ရေးနေ                              | SQL ကို Repository ထဲထားပါ                               |
| Error အားလုံးကို Invalid Result ပြောင်းနေ         | Expected Input Failure နဲ့ Unexpected Exception ခွဲပါ    |

### 16. ပြီးဆုံးမှု Checklist

- [ ] Primary Constructor ပုံစံပြောင်းပြီးပြီ။
- [ ] `IDemoItemService` နဲ့ `DemoItemService` ရှိပြီ။
- [ ] Service က Repository ကို ခေါ်တယ်။
- [ ] GetById နဲ့ Create Controller Actions က Service ကို ခေါ်တယ်။
- [ ] Service ထဲ `TypedResults` မပါဘူး။
- [ ] Repository ထဲ SQL ပဲရှိပြီး HTTP Handling မပါဘူး။
- [ ] Valid၊ Invalid၊ Trim နဲ့ GetById စမ်းပြီးပြီ။
- [ ] Invalid Request က Repository ကို မရောက်ကြောင်း စစ်ပြီးပြီ။

**နောက် Lesson 26 မှာ `DbSession + UnitOfWork` နဲ့ Connection၊ Transaction Lifetime ကို စနစ်တကျ ထိန်းမယ်။**
