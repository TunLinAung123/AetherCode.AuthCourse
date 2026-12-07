## Lesson 24 — Database Code ကို Repository ထဲ ရွှေ့ခြင်း

အရင် Lesson တွေမှာ Controller ထဲကနေ SQL ကို တိုက်ရိုက် Run ခဲ့တယ်။

ဒီနေ့ **GetById နဲ့ Create Action နှစ်ခုရဲ့ Database Code ကို Repository ထဲ ရွှေ့မယ်။** Endpoint URL၊ Request နဲ့ Response ပုံစံတွေက အရင်အတိုင်းပဲ ဖြစ်မယ်။

ဒီအခန်းကို အောက်ပါအစီအစဉ်အတိုင်း တစ်ဆင့်ချင်း လေ့လာမယ်—

**Controller မှာ လိုအပ်ချက်ကြည့် → Repository Contract ရေး → Implementation ရေး → Controller ဆီပြန်လာ**

ဆိုတဲ့ အစီအစဉ်နဲ့ သွားမယ်။

### 1. Concept — Repository ဆိုတာဘာလဲ

Repository ဆိုတာ Database ဆီ Data ဖတ်ခြင်း၊ သိမ်းခြင်းတို့ကို တာဝန်ယူတဲ့ Class ပါ။

လက်ရှိ Controller က—

- HTTP Request လက်ခံတယ်။
- Input စစ်တယ်။
- SQL ရေးတယ်။
- Connection ဖွင့်တယ်။
- Dapper နဲ့ Query Run တယ်။
- HTTP Response ပြန်တယ်။

ဆိုပြီး တာဝန်များနေတယ်။

Repository ခွဲပြီးရင်—

| Component      | ဒီနေ့ တာဝန်                                  |
| -------------- | -------------------------------------------- |
| Controller     | Request လက်ခံ၊ Input စစ်၊ HTTP Response ပြန် |
| Repository     | SQL Run၊ Database Result ပြန်                |
| Database Model | Database ကဖတ်လာတဲ့ Data ကို ကိုယ်စားပြု      |
| Response DTO   | Client ဆီပြန်ပို့မယ့် Data ကို ကိုယ်စားပြု   |

Repository က `404`, `200`, `201` ဆိုတာတွေ သိစရာမလိုဘူး။

```csharp
return TypedResults.NotFound();
```

လို Code ကို Repository ထဲ မရေးဘူး။

Repository က—

```csharp
return null;
```

ဆိုပြီး Data မရှိကြောင်း ပြန်ပေးမယ်။ အဲဒါကို HTTP `404` ပြန်မလားဆိုတာ Controller က ဆုံးဖြတ်မယ်။

### 2. Architecture — ဒီနေ့အတွက် Flow

GetById Request ဝင်လာရင်—

1. Controller က Route ထဲက `id` ကို လက်ခံမယ်။
2. Repository ရဲ့ `GetByIdAsync` ကို ခေါ်မယ်။
3. Repository က PostgreSQL မှာ Query Run မယ်။
4. `DemoItem` သို့မဟုတ် `null` ပြန်ပေးမယ်။
5. Controller က `DemoItemResponse` အဖြစ်ပြောင်းပြီး `200` သို့မဟုတ် `404` ပြန်မယ်။

Service Layer နဲ့ Business Rules ကို နောက် Lesson 25 မှာ ဆက်ခွဲမယ်။

---

### 3. Controller မှာ ဘာလိုအပ်သလဲ အရင်ကြည့်မယ်

လက်ရှိ GetById Action ထဲက Database Code နေရာမှာ နောက်ဆုံး ဒီလိုရေးချင်တယ်။

```csharp
var item =
    await _itemRepository.GetByIdAsync(id, ct);
```

Create Action ထဲမှာတော့—

```csharp
var item =
    await _itemRepository.CreateAsync(
        name,
        request.IsEnabled,
        ct);
```

ဒါကြောင့် Repository မှာ Method နှစ်ခုလိုတယ်။

```csharp
GetByIdAsync(...)
CreateAsync(...)
```

ဒီ Code တွေက **လိုအပ်ချက်ကို အရင်ကြည့်တဲ့ Preview** ပါ။ `_itemRepository` မရှိသေးလို့ Controller ထဲ အခုချက်ချင်း မပြောင်းသေးပါနဲ့။

အဲဒီ Method တွေ ပြန်ပေးမယ့် Model ကို အရင်ရေးမယ်။

### 4. Database Model ရေးမယ်

Project ထဲ `Features/DapperDemo` Folder ဖန်တီးပါ။

အဲဒီထဲ `DemoItem.cs` ဖိုင်ရေးပါ။

```csharp
namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoItem
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public bool IsEnabled { get; set; }
}
```

လက်ရှိ `DemoItemResponse` နဲ့ Properties တူနေတယ်။ ဒါပေမယ့် အသုံးပြုတဲ့ နေရာမတူဘူး။

| Class              | အသုံး                                             |
| ------------------ | ------------------------------------------------- |
| `DemoItem`         | Repository က Database Result ကို Mapping လုပ်ဖို့ |
| `DemoItemResponse` | API က Client ကို ပြန်ပေးဖို့                      |

Auth Feature တွေမှာ ဒီလိုခွဲထားတာ ပိုအရေးကြီးလာမယ်။

ဥပမာ Database Model မှာ `PasswordHash` လိုနိုင်ပေမယ့် Client Response မှာ မပါသင့်ဘူး။

### 5. Repository Interface ရေးမယ်

`Features/DapperDemo/IDemoItemRepository.cs` ဖိုင်ဖန်တီးပါ။

```csharp
namespace AuthCourse.Api.Features.DapperDemo;

public interface IDemoItemRepository
{
    Task<DemoItem?> GetByIdAsync(
        long id,
        CancellationToken ct = default);

    Task<DemoItem> CreateAsync(
        string name,
        bool isEnabled,
        CancellationToken ct = default);
}
```

#### `GetByIdAsync` က Nullable ဘာကြောင့်ဖြစ်သလဲ

```csharp
Task<DemoItem?>
```

ရှာတဲ့ ID မရှိနိုင်လို့ပါ။

#### `CreateAsync` က Nullable မဖြစ်တာ ဘာကြောင့်လဲ

```csharp
Task<DemoItem>
```

ဒီ Method က Insert အောင်မြင်ရင် Created Row ပြန်ပေးမယ်။

Database Error ဖြစ်ရင် Exception ထွက်မယ်။ အဲဒါကို `null` ပြန်ပြီး “Data မရှိဘူး” ဆိုတဲ့ အဓိပ္ပါယ်နဲ့ မရောဘူး။

#### Interface က ဘာလုပ်ပေးသလဲ

Interface က Method တွေရဲ့ Contract ကို သတ်မှတ်ပေးတယ်။

Controller က—

> “ဒီ ID နဲ့ Item ရှာပေးပါ”

ဆိုတဲ့ လိုအပ်ချက်ကိုပဲ သိမယ်။ SQL ဘယ်လိုရေးထားလဲဆိုတာ မသိရတော့ဘူး။

---

### 6. Repository Implementation ရေးမယ်

`Features/DapperDemo/DemoItemRepository.cs` ဖိုင်ဖန်တီးပါ။

```csharp
using Dapper;
using Npgsql;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoItemRepository : IDemoItemRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public DemoItemRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<DemoItem?> GetByIdAsync(
        long id,
        CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                id,
                name,
                is_enabled
            FROM public.dapper_demo_items
            WHERE id = @Id;
            """;

        var parameters = new
        {
            Id = id
        };

        await using var connection =
            await _dataSource.OpenConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: parameters,
            cancellationToken: ct);

        return await connection
            .QuerySingleOrDefaultAsync<DemoItem>(command);
    }

    public async Task<DemoItem> CreateAsync(
        string name,
        bool isEnabled,
        CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO public.dapper_demo_items (
                name,
                is_enabled
            )
            VALUES (
                @Name,
                @IsEnabled
            )
            RETURNING
                id,
                name,
                is_enabled;
            """;

        var parameters = new
        {
            Name = name,
            IsEnabled = isEnabled
        };

        await using var connection =
            await _dataSource.OpenConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: parameters,
            cancellationToken: ct);

        return await connection
            .QuerySingleAsync<DemoItem>(command);
    }
}
```

အရင် Lesson က Setting ကို ဆက်ထားရမယ်။

```csharp
DefaultTypeMap.MatchNamesWithUnderscores = true;
```

ဒါကြောင့်—

```sql
is_enabled
```

က—

```csharp
IsEnabled
```

ထဲကို Mapping လုပ်နိုင်တယ်။

#### Connection ကို Repository က တာဝန်ယူတယ်

ဒီနေ့ Repository Method တစ်ခုစီက ကိုယ်ဖွင့်တဲ့ Connection ကို—

```csharp
await using var connection =
    await _dataSource.OpenConnectionAsync(ct);
```

နဲ့ ပြန် Dispose လုပ်တယ်။

ပုံမှန် Pooling ဖွင့်ထားရင် Dispose လုပ်တာက Physical Connection ကို အမြဲပိတ်ပစ်တာမဟုတ်ဘဲ Pool ဆီ ပြန်ပေးတာဖြစ်တယ်။ Shared `NpgsqlDataSource` တစ်ခုကို Application တစ်လျှောက် အသုံးပြုနိုင်တယ်။ [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html?utm_source=chatgpt.com)

**ဒီ Implementation မှာ Method တစ်ခုစီ Connection သီးခြားဖွင့်တယ်။** ဒါကြောင့် Method အများကြီးကို Transaction တစ်ခုတည်းအောက်မှာ အလိုအလျောက် မစုနိုင်သေးဘူး။

Lesson 26 မှာ `DbSession + UnitOfWork` သင်တဲ့အချိန် Shared Connection နဲ့ Transaction ကို ဆက်တည်ဆောက်မယ်။

---

### 7. Dependency Injection မှာ Register လုပ်မယ်

`Program.cs` မှာ—

```csharp
using AuthCourse.Api.Features.DapperDemo;
```

ထည့်ပါ။

ပြီးရင် `builder.Build()` မတိုင်မီ—

```csharp
builder.Services.AddScoped<
    IDemoItemRepository,
    DemoItemRepository>();
```

ထည့်ပါ။

အဓိပ္ပါယ်က—

> `IDemoItemRepository` လိုတဲ့အချိန် `DemoItemRepository` Instance ကို ပေးပါ။

ဆိုတာပါ။

`AddScoped` က Web Request တစ်ခုရဲ့ Scope အတွင်း Instance တစ်ခုကို အသုံးပြုစေတယ်။ လက်ရှိ Singleton `NpgsqlDataSource` Registration ကိုလည်း ဆက်ထားမယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection?utm_source=chatgpt.com)

**Scoped Repository ဖြစ်တာနဲ့ Connection သို့မဟုတ် Transaction ကို Request တစ်ခုလုံးအတွက် အလိုအလျောက် Share လုပ်ပေးတာ မဟုတ်ဘူး။** Connection Lifetime က Repository ထဲရေးထားတဲ့ Code ပေါ်မူတည်တယ်။

### 8. Controller ဆီ ပြန်လာမယ်

`DapperDemoController` အပေါ်မှာ—

```csharp
using AuthCourse.Api.Features.DapperDemo;
```

ထည့်ပါ။

Field အသစ်ထည့်မယ်။

```csharp
private readonly IDemoItemRepository _itemRepository;
```

လက်ရှိ Constructor ကို အောက်ပါပုံစံနဲ့ ပြင်ပါ။

```csharp
public DapperDemoController(
    NpgsqlDataSource dataSource,
    IWebHostEnvironment environment,
    IDemoItemRepository itemRepository)
{
    _dataSource = dataSource;
    _environment = environment;
    _itemRepository = itemRepository;
}
```

`_dataSource` နဲ့ `_environment` Fields တွေ ရှိပြီးသားဆို ထပ်မကြေညာပါနဲ့။

ဒီနေ့ GetAll၊ Search၊ Count၊ UpdateName နဲ့ Mapping Demo Action တွေမှာ Existing Database Code ရှိနေသေးလို့ `_dataSource` ကို ဆက်လိုတယ်။

---

### 9. GetById Action ကို ပြောင်းမယ်

လက်ရှိ `[HttpGet("{id:long}")]` Action ကို ဒီ Code နဲ့ **အစားထိုးပါ**။

```csharp
[HttpGet("{id:long}")]
public async Task<Results<
    Ok<DemoItemResponse>,
    NotFound>> GetById(
        [FromRoute] long id,
        CancellationToken ct)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    var item =
        await _itemRepository.GetByIdAsync(id, ct);

    if (item is null)
    {
        return TypedResults.NotFound();
    }

    var response = new DemoItemResponse
    {
        Id = item.Id,
        Name = item.Name,
        IsEnabled = item.IsEnabled
    };

    return TypedResults.Ok(response);
}
```

ဒီမှာ အဓိကပြောင်းသွားတာက—

```csharp
var item =
    await _itemRepository.GetByIdAsync(id, ct);
```

ပါ။

Controller ထဲမှာ ဒီ Action အတွက်—

- SQL မရှိတော့ဘူး။
- Connection ဖွင့်တဲ့ Code မရှိတော့ဘူး။
- Dapper Query မရှိတော့ဘူး။

Repository Result ကို API Response အဖြစ် ပြောင်းပေးတဲ့အလုပ်တော့ ရှိတယ်။

```csharp
var response = new DemoItemResponse
{
    Id = item.Id,
    Name = item.Name,
    IsEnabled = item.IsEnabled
};
```

အခု Properties သုံးခုပဲရှိလို့ Manual Mapping နဲ့ ရှင်းရှင်းလင်းလင်းရေးမယ်။

### 10. Create Action ကို ပြောင်းမယ်

Request DTO က အရင်အတိုင်းပါ။

```csharp
public sealed record CreateDemoItemRequest(
    string Name,
    bool IsEnabled = true);
```

လက်ရှိ `[HttpPost]` Action ကို အောက်က Code နဲ့ **အစားထိုးပါ**။

```csharp
[HttpPost]
public async Task<Results<
    Created<DemoItemResponse>,
    NotFound,
    BadRequest<DemoErrorResponse>>> Create(
        [FromBody] CreateDemoItemRequest request,
        CancellationToken ct)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    if (string.IsNullOrWhiteSpace(request.Name))
    {
        return TypedResults.BadRequest(
            new DemoErrorResponse("Name is required."));
    }

    var name = request.Name.Trim();

    if (name.Length > 100)
    {
        return TypedResults.BadRequest(
            new DemoErrorResponse(
                "Name must not exceed 100 characters."));
    }

    var item =
        await _itemRepository.CreateAsync(
            name,
            request.IsEnabled,
            ct);

    var response = new DemoItemResponse
    {
        Id = item.Id,
        Name = item.Name,
        IsEnabled = item.IsEnabled
    };

    return TypedResults.Created(
        $"/api/dapper-demo/items/{item.Id}",
        response);
}
```

လက်ရှိ Input Validation နဲ့ `Trim()` ကို Controller မှာပဲ ထားထားတယ်။ Business Logic နဲ့ Service တာဝန်ခွဲခြင်းကို နောက် Lesson မှာ ဆက်မယ်။

Repository က `CreateDemoItemRequest` ကို တိုက်ရိုက်မယူဘဲ—

```csharp
string name,
bool isEnabled
```

ကိုပဲ လက်ခံထားတယ်။

အဲဒါကြောင့် Repository က HTTP Request DTO ပုံစံကို မှီခိုစရာမလိုဘူး။

---

### 11. Error ကို `null` နဲ့ မဖုံးထားပါနဲ့

Repository မှာ ဒီလိုမရေးပါနဲ့။

```csharp
// မသုံးရန်
try
{
    // Query database
}
catch
{
    return null;
}
```

ဒီလိုရေးရင်—

- Database ပိတ်နေခြင်း
- Permission မရှိခြင်း
- SQL မှားခြင်း

တို့ကို Controller က “Item မရှိဘူး” လို့ မှားပြီး `404` ပြန်ပေးနိုင်တယ်။

ကျွန်တော်တို့ Code မှာ—

- Query အောင်မြင်ပြီး Row မရှိ → `null`
- Database Operation မအောင်မြင် → Exception

ဆိုပြီး ခွဲထားတယ်။

နောက် Global Exception Handling Lesson မှာ Unexpected Errors တွေကို Response ပုံစံတစ်ခုတည်းနဲ့ ကိုင်တွယ်မယ်။

### 12. လက်တွေ့စမ်းမယ်

ပထမဆုံး `D:\Developer\AuthCourse` မှာ—

```powershell
dotnet build
```

Run ပါ။

ပြီးရင် API ကို Restart လုပ်ပြီး Scalar ဖွင့်ပါ။

```text
https://localhost:7100/scalar
```

#### Exercise A — Existing Item ဖတ်ခြင်း

```http
GET /api/dapper-demo/items/1
```

မျှော်လင့်ချက်—

- Row ရှိရင် `200 OK`
- `id`, `name`, `isEnabled` မှန်ရမယ်
- အရင် Endpoint Response Shape အတိုင်းဖြစ်ရမယ်

#### Exercise B — မရှိတဲ့ ID

Database မှာ မရှိတဲ့ ID နဲ့ ခေါ်ပါ။

```http
GET /api/dapper-demo/items/999999
```

မျှော်လင့်ချက်—

```http
404 Not Found
```

#### Exercise C — Create

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "Repository Demo",
  "isEnabled": true
}
```

မျှော်လင့်ချက်—

- `201 Created`
- Generated ID ပါမယ်
- `Location` Header ပါမယ်
- အဲဒီ ID နဲ့ GET ခေါ်ရင် Data ပြန်ရမယ်

#### Exercise D — Invalid Input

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

ဒီ Request မှာ Repository ကို မခေါ်ရဘူး။

#### Exercise E — Debugger နဲ့ Flow ကြည့်ခြင်း

Breakpoints နှစ်နေရာထားပါ။

Controller—

```csharp
var item =
    await _itemRepository.GetByIdAsync(id, ct);
```

Repository—

```csharp
return await connection
    .QuerySingleOrDefaultAsync<DemoItem>(command);
```

GET Request ပို့ပြီး Visual Studio / VS Code မှာ **Step Into** နဲ့ ကြည့်ပါ။

Controller က Repository ကိုဝင်သွားပုံ၊ Query Result ပြန်ရပြီး Controller ဆီ ပြန်ရောက်ပုံကို မြင်ရမယ်။

---

### 13. Common Mistakes

| Error / Mistake                                                  | ဖြေရှင်းနည်း                                                         |
| ---------------------------------------------------------------- | -------------------------------------------------------------------- |
| `Unable to resolve service for type IDemoItemRepository`         | `AddScoped` Registration နဲ့ Namespace စစ်ပါ                         |
| `DemoItemRepository does not implement interface member`         | Method Name၊ Parameters နဲ့ Return Type ကိုက်ကြောင်းစစ်ပါ            |
| `IsEnabled` က အမြဲ `false`                                       | Startup ရဲ့ Underscore Mapping Setting စစ်ပြီး Restart လုပ်ပါ        |
| Ambiguous Match ဖြစ်ခြင်း                                        | အရင် Action ကို အစားထိုးမယ့်အစား Route တူ Action ထပ်ထည့်မိသလား စစ်ပါ |
| Repository ထဲ `TypedResults` သုံးခြင်း                           | Repository က Data ပြန်မယ်၊ HTTP Result ကို Controller က ပြန်မယ်      |
| `_dataSource` ကို ဖျက်ပြီး အခြား Actions Error ဖြစ်ခြင်း         | မရွှေ့ရသေးတဲ့ Actions တွေအတွက် ဆက်ထားပါ                              |
| Repository ထဲ Shared Connection Field တစ်ခုကို မဆင်မခြင်ထားခြင်း | ဒီ Lesson မှာ Method Local Connection ကိုပဲ သုံးပါ                   |
| Scoped ဖြစ်လို့ Transaction Share ပြီလို့ယူဆခြင်း                | Transaction ကို Explicit စီမံရမယ်                                    |

### 14. ပြီးဆုံးမှု Checklist

- [ ] `DemoItem` Database Model ရေးပြီးပြီ။
- [ ] `IDemoItemRepository` Contract ရေးပြီးပြီ။
- [ ] `DemoItemRepository` မှာ GetById နဲ့ Create ရေးပြီးပြီ။
- [ ] DI မှာ `AddScoped` Register လုပ်ပြီးပြီ။
- [ ] Controller Constructor မှာ Repository Inject လုပ်ပြီးပြီ။
- [ ] GetById နဲ့ Create Action တွေမှာ SQL မရှိတော့ဘူး။
- [ ] API Response Shape က အရင်အတိုင်းပဲ။
- [ ] ရှိတဲ့ ID၊ မရှိတဲ့ ID၊ Create နဲ့ Invalid Input စမ်းပြီးပြီ။
- [ ] Repository က HTTP Status Code မဆုံးဖြတ်ဘူးဆိုတာ နားလည်ပြီ။

**နောက် Lesson 25 မှာ Service ထည့်ပြီး Controller၊ Service၊ Repository တို့ရဲ့ တာဝန်ကို လက်တွေ့ခွဲရေးမယ်။**
