## သင်ခန်းစာ ၂၀ — Dapper Query / Execute Methods

အရင်အခန်းမှာ `NpgsqlDataSource` ကို Register လုပ်ပြီး PostgreSQL Connection စမ်းနိုင်ခဲ့ပြီ။

ဒီအခန်းမှာ **Dapper နဲ့ Rows ဖတ်ခြင်း၊ Row တစ်ခုရှာခြင်း၊ Count ယူခြင်းနဲ့ Update လုပ်ခြင်း** ကို လက်တွေ့ရေးမယ်။

**Controller Action အကြမ်းရေး → လိုအပ်တဲ့ SQL / Dapper Code ဖြည့် → လက်တွေ့စမ်းသပ်** ဆိုတဲ့အစဉ်နဲ့ တစ်ဆင့်ချင်း လေ့လာမယ်။

### ၁။ Concept — Method ကို Result ပေါ်မူတည်ပြီး ရွေးမယ်

| Method                           | လိုချင်တဲ့ Result                                       |
| -------------------------------- | ------------------------------------------------------- |
| `QueryAsync<T>()`                | Rows အများကြီး                                          |
| `QuerySingleOrDefaultAsync<T>()` | Zero သို့မဟုတ် တစ် Row                                  |
| `QuerySingleAsync<T>()`          | တစ် Row တိတိ                                            |
| `QueryFirstOrDefaultAsync<T>()`  | ရှိရင် ပထမ Row၊ မရှိရင် Default                         |
| `QueryFirstAsync<T>()`           | ပထမ Row၊ မရှိရင် Error                                  |
| `ExecuteScalarAsync<T>()`        | ပထမ Row ရဲ့ ပထမ Column                                  |
| `ExecuteAsync()`                 | ပုံမှန် INSERT / UPDATE / DELETE ရဲ့ Affected Row Count |

Dapper က ဒီ Operations တွေကို Connection ပေါ်က Extension Methods အဖြစ် ပေးထားပါတယ်။ [GitHub](https://github.com/DapperLib/Dapper/blob/main/Readme.md?utm_source=chatgpt.com)

**Method အမည်က SQL အမျိုးအစားထက် ပြန်လိုချင်တဲ့ Result ကို အခြေခံတယ်။**

ဥပမာ `INSERT ... RETURNING id` က INSERT ဖြစ်ပေမယ့် ID ပြန်လိုလို့ Query / Scalar Method သုံးရမယ်။

### ၂။ Architecture — ဒီအခန်းမှာ လေ့ကျင့်မယ့်ပုံစံ

**Controller → Npgsql Connection → Dapper → PostgreSQL**

လောလောဆယ် Dapper Methods ကို မြင်သာအောင် Controller ထဲမှာ တိုက်ရိုက်လေ့ကျင့်မယ်။ သင်ခန်းစာ ၂၄ မှာ Data Access Code ကို Repository ဆီ ခွဲမယ်။

Auth Accounts ကို Demo Update မလုပ်ဘဲ သီးခြား Table သုံးမယ်။

### ၃။ Demo Table ပြင်ဆင်မယ်

pgAdmin ရဲ့ **Docker PostgreSQL → `authcourse`** မှာ Admin Role နဲ့ Run ပါ—

```sql
CREATE TABLE public.dapper_demo_items
(
    id BIGINT PRIMARY KEY,
    name TEXT NOT NULL,
    is_enabled BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT ck_dapper_demo_items_name
        CHECK (char_length(btrim(name)) BETWEEN 1 AND 100)
);

INSERT INTO public.dapper_demo_items
(
    id,
    name,
    is_enabled
)
VALUES
    (1, 'Register Demo', TRUE),
    (2, 'Login Demo', TRUE),
    (3, 'Refresh Demo', FALSE);

GRANT SELECT, UPDATE
ON TABLE public.dapper_demo_items
TO authcourse_app;
```

တစ်ကြိမ်ပဲ Run ပါ။ ဒီ Table က Temporary မဟုတ်ပါဘူး။ API ရဲ့ Connection ကနေ ဖတ်နိုင်ဖို့ Persistent Demo Table သုံးထားတာပါ။

ဒီအခန်းအတွက် `SELECT` နဲ့ `UPDATE` ပဲလိုလို့ အဲဒီ Permissions နှစ်ခုပဲ ပေးထားတယ်။

### ၄။ Dapper Package ထည့်မယ်

API Project Folder မှာ—

```powershell
cd D:\Developer\AuthCourse\AuthCourse.Api
```

```powershell
dotnet add package Dapper
```

Run ပါ။

**Dapper အတွက် ဒီအဆင့်မှာ DI Registration သီးခြားမလိုပါဘူး။** ရှိပြီးသား `NpgsqlDataSource` နဲ့ Connections ပေါ် Dapper Extension Methods ကို ခေါ်မယ်။

### ၅။ Request နဲ့ Response Types ရေးမယ်

**`Contracts/DapperDemo/DemoItemResponse.cs`**

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed class DemoItemResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public bool IsEnabled { get; set; }
}
```

Dapper Mapping ကို ရိုးရှင်းစေဖို့ ဒီ Response ကို Properties ပါတဲ့ Class နဲ့ ရေးထားတယ်။

**`Contracts/DapperDemo/UpdateDemoItemRequest.cs`**

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed record UpdateDemoItemRequest(
    string Name);
```

**`Contracts/DapperDemo/DemoCountResponse.cs`**

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed record DemoCountResponse(long Count);
```

**`Contracts/DapperDemo/DemoErrorResponse.cs`**

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed record DemoErrorResponse(string Message);
```

### ၆။ Controller အရင်ဖန်တီးမယ်

**`Controllers/DapperDemoController.cs`** ဖန်တီးပါ—

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/dapper-demo/items")]
public sealed class DapperDemoController : ControllerBase
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly IWebHostEnvironment _environment;

    public DapperDemoController(
        NpgsqlDataSource dataSource,
        IWebHostEnvironment environment)
    {
        _dataSource = dataSource;
        _environment = environment;
    }

    // အောက်က Actions တွေကို ဒီနေရာမှာ တစ်ခုချင်းထည့်မယ်။
}
```

Demo Endpoints တွေကို Development မှာပဲ အလုပ်လုပ်စေမယ်။ Development Environment Check က User Authentication မဟုတ်တာကို မှတ်ထားပါ။

### ၇။ List Action အကြမ်းရေးမယ်

Controller Class ထဲမှာ အရင်ဒီ Action ထည့်ပါ—

```csharp
[HttpGet]
public Results<Ok<DemoItemResponse[]>, NotFound> GetAll()
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    // ယာယီ Empty List
    return TypedResults.Ok(Array.Empty<DemoItemResponse>());
}
```

ဒီအဆင့်မှာ Endpoint ရှိပြီ။ Database မဖတ်သေးလို့ `[]` ပြန်မယ်။

အခု **ဒီ Action ကိုပဲ** အောက်က Async Version နဲ့ အစားထိုးမယ်။ နှစ်ခုလုံး ထပ်မထားပါနဲ့။

### ၈။ `QueryAsync<T>()` ဖြည့်မယ်

```csharp
[HttpGet]
public async Task<
    Results<Ok<DemoItemResponse[]>, NotFound>>
    GetAll(CancellationToken ct)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    const string sql = """
        SELECT
            id AS "Id",
            name AS "Name",
            is_enabled AS "IsEnabled"
        FROM public.dapper_demo_items
        ORDER BY id;
        """;

    await using var connection =
        await _dataSource.OpenConnectionAsync(ct);

    var command = new CommandDefinition(
        commandText: sql,
        cancellationToken: ct);

    var items =
        await connection.QueryAsync<DemoItemResponse>(command);

    return TypedResults.Ok(items.ToArray());
}
```

အဓိကတစ်ကြောင်းက—

```csharp
await connection.QueryAsync<DemoItemResponse>(command);
```

Dapper က Row တစ်ခုချင်းကို `DemoItemResponse` Object အဖြစ် ပြောင်းပေးတယ်။

ဒီ `QueryAsync` အသုံးပြုပုံမှာ Results ကို ပုံမှန်အားဖြင့် Buffer လုပ်ထားလို့ Method ပြန်လာချိန် Rows ဖတ်ပြီးသားဖြစ်တယ်။ `ToArray()` နဲ့ Response Type ကို တိတိကျကျ ပြောင်းထားတယ်။

**Rows မရှိရင် Exception မတက်ဘဲ Empty Collection ရမယ်။**

စမ်းဖို့—

```http
GET /api/dapper-demo/items
```

Result—

```json
[
  {
    "id": 1,
    "name": "Register Demo",
    "isEnabled": true
  },
  {
    "id": 2,
    "name": "Login Demo",
    "isEnabled": true
  },
  {
    "id": 3,
    "name": "Refresh Demo",
    "isEnabled": false
  }
]
```

### ၉။ Row တစ်ခုရှာတဲ့ Action ထည့်မယ်

အခု Controller ထဲမှာ Action အသစ် ထည့်ပါ—

```csharp
[HttpGet("{id:long}")]
public async Task<
    Results<Ok<DemoItemResponse>, NotFound>>
    GetById(
        [FromRoute] long id,
        CancellationToken ct)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    const string sql = """
        SELECT
            id AS "Id",
            name AS "Name",
            is_enabled AS "IsEnabled"
        FROM public.dapper_demo_items
        WHERE id = @Id;
        """;

    await using var connection =
        await _dataSource.OpenConnectionAsync(ct);

    var command = new CommandDefinition(
        commandText: sql,
        parameters: new { Id = id },
        cancellationToken: ct);

    var item = await connection
        .QuerySingleOrDefaultAsync<DemoItemResponse>(command);

    if (item is null)
    {
        return TypedResults.NotFound();
    }

    return TypedResults.Ok(item);
}
```

ဒီမှာ—

```sql
WHERE id = @Id
```

ရဲ့ `@Id` ကို—

```csharp
new { Id = id }
```

နဲ့ Value ပေးထားတယ်။

Cancellation ကို `CommandDefinition` ကနေ ဆက်ပို့ထားတယ်။ [GitHub](https://github.com/DapperLib/Dapper/blob/main/Dapper/CommandDefinition.cs?utm_source=chatgpt.com)

စမ်းပါ—

| Request                          | Result         |
| -------------------------------- | -------------- |
| `GET /api/dapper-demo/items/1`   | `200` နဲ့ Item |
| `GET /api/dapper-demo/items/999` | `404`          |

ဒီ Demo မှာ Negative / Zero ID ကိုလည်း မရှိတဲ့ Resource အဖြစ် `404` ပေးထားတယ်။ Business ID Validation ကို နောက် Validation အခန်းမှာ သီးခြားစီမံမယ်။

### ၁၀။ `Single` နဲ့ `First` ဘယ်လိုကွာသလဲ

| Method                         | Zero Rows | One Row | Multiple Rows |
| ------------------------------ | --------- | ------- | ------------- |
| `QuerySingleAsync<T>`          | Error     | Row     | Error         |
| `QuerySingleOrDefaultAsync<T>` | Default   | Row     | Error         |
| `QueryFirstAsync<T>`           | Error     | Row     | ပထမ Row       |
| `QueryFirstOrDefaultAsync<T>`  | Default   | Row     | ပထမ Row       |

အခု `T` က Class ဖြစ်လို့ Default က `null` ပါ။

Primary Key နဲ့ ရှာတာမှာ **တစ် Row ထက်ပိုမဖြစ်ရဘူး** ဆိုတဲ့ ရည်ရွယ်ချက်ကို `SingleOrDefault` နဲ့ ဖော်ပြထားတာပါ။

နောက်ဆုံးထည့်ထားတဲ့ Item တစ်ခုလိုချင်ရင်တော့—

```sql
SELECT ...
FROM ...
ORDER BY id DESC
LIMIT 1;
```

လို Explicit Query ရေးနိုင်တယ်။

**`First` သုံးတာနဲ့ SQL Result Order အလိုအလျောက် သတ်မှတ်ပေးတာ မဟုတ်ပါဘူး။**

### ၁၁။ `ExecuteScalarAsync<T>()` — Count ယူမယ်

Controller ထဲ Action အသစ်ထည့်ပါ—

```csharp
[HttpGet("count")]
public async Task<
    Results<Ok<DemoCountResponse>, NotFound>>
    GetCount(CancellationToken ct)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    const string sql = """
        SELECT COUNT(*)
        FROM public.dapper_demo_items;
        """;

    await using var connection =
        await _dataSource.OpenConnectionAsync(ct);

    var command = new CommandDefinition(
        commandText: sql,
        cancellationToken: ct);

    var count =
        await connection.ExecuteScalarAsync<long>(command);

    return TypedResults.Ok(new DemoCountResponse(count));
}
```

PostgreSQL `COUNT(*)` ရဲ့ Result က `BIGINT` ဖြစ်လို့ C# မှာ `long` သုံးထားတယ်။

စမ်းမယ်—

```http
GET /api/dapper-demo/items/count
```

Result—

```json
{
  "count": 3
}
```

ဒီ Route က `{id:long}` နဲ့ မရောပါဘူး။ `"count"` က `long` Constraint နဲ့ မကိုက်လို့ပါ။

### ၁၂။ `ExecuteAsync()` — Update လုပ်မယ်

ဒီအဆင့်မှာ Display Name ပြောင်းတဲ့ပုံစံနဲ့ ဆင်တူတဲ့ **Demo Item Name Update** ရေးမယ်။

Controller ထဲ Action အသစ်ထည့်ပါ—

```csharp
[HttpPatch("{id:long}/name")]
public async Task<
    Results<NoContent, NotFound, BadRequest<DemoErrorResponse>>>
    UpdateName(
        [FromRoute] long id,
        [FromBody] UpdateDemoItemRequest request,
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

    const string sql = """
        UPDATE public.dapper_demo_items
        SET name = @Name
        WHERE id = @Id;
        """;

    await using var connection =
        await _dataSource.OpenConnectionAsync(ct);

    var command = new CommandDefinition(
        commandText: sql,
        parameters: new
        {
            Id = id,
            Name = name
        },
        cancellationToken: ct);

    var affectedRows =
        await connection.ExecuteAsync(command);

    if (affectedRows == 0)
    {
        return TypedResults.NotFound();
    }

    return TypedResults.NoContent();
}
```

ဒီ Statement က Primary Key နဲ့ Update လုပ်တာဖြစ်လို့ Affected Rows က ပုံမှန်အားဖြင့် `0` သို့မဟုတ် `1` ဖြစ်မယ်။

| Result | အဓိပ္ပါယ်                |
| ------ | ------------------------ |
| `0`    | Target မရှိ              |
| `1`    | Row တစ်ခု Update လုပ်ခဲ့ |

ဒီပုံစံက ရိုးရိုး UPDATE Statement အတွက်ပါ။ Complex Batches နဲ့ Triggers ပါလာရင် Affected Rows အဓိပ္ပါယ်ကို သက်ဆိုင်ရာ Operation အလိုက် ပြန်စဉ်းစားရမယ်။

**Name အသစ်က အရင် Name နဲ့ တူနေလည်း PostgreSQL က Match ဖြစ်တဲ့ Row ကို Update Count ထဲ ထည့်နိုင်တယ်။** `1` ဆိုတာ Value တကယ်မတူဘူးလို့ အာမခံတာ မဟုတ်ပါဘူး။

### ၁၃။ Update ကို စမ်းမယ်

Scalar မှာ—

```http
PATCH /api/dapper-demo/items/1/name
```

Body—

```json
{
  "name": "Register Validation Demo"
}
```

ပို့ပါ။

ရသင့်တဲ့ Status—

```http
204 No Content
```

Body မရှိပါဘူး။

ပြီးရင်—

```http
GET /api/dapper-demo/items/1
```

ပြန်ခေါ်ပါ။

```json
{
  "id": 1,
  "name": "Register Validation Demo",
  "isEnabled": true
}
```

**ဒီ Update က Database မှာ တကယ်သိမ်းသွားတာပါ။** ဒီ Action မှာ Explicit Transaction မဖွင့်ထားလို့ အောင်မြင်တဲ့ Statement က Commit ဖြစ်မယ်။

ဆက်စမ်းပါ—

| Input                   | ရသင့်တဲ့ Result |
| ----------------------- | --------------- |
| Name က Spaces သက်သက်    | `400`           |
| Name အရှည် ၁၀၀ ကျော်    | `400`           |
| ID `999` နဲ့ Valid Name | `404`           |
| ID `1` နဲ့ Valid Name   | `204`           |

### ၁၄။ `QuerySingleAsync<T>()` ကို ဘယ်အချိန်သုံးမလဲ

ဥပမာ နောက်အခန်းမှာ—

```sql
INSERT INTO ...
VALUES (...)
RETURNING id;
```

က **တစ် Row မဖြစ်မနေပြန်ရမယ်** ဆိုရင်—

```csharp
var id = await connection.QuerySingleAsync<long>(command);
```

သုံးနိုင်တယ်။

ဒီအခန်းမှာ Insert Endpoint မထည့်သေးပါဘူး။ PostgreSQL `RETURNING` ကို သင်ခန်းစာ ၂၂ မှာ တိုက်ရိုက်ဆက်ရေးမယ်။

**`ExecuteAsync()` က Generated ID မပြန်ပေးပါဘူး။**

```csharp
var affectedRows = await connection.ExecuteAsync(command);
```

ကို Insert ID လို့ အဓိပ္ပါယ်မယူရပါဘူး။

### ၁၅။ Controller ရဲ့ နောက်ဆုံးအခြေအနေ

`DapperDemoController` ထဲမှာ Constructor နဲ့ Actions လေးခု ရှိရမယ်—

| Action       | Endpoint                                 | Dapper Method                  |
| ------------ | ---------------------------------------- | ------------------------------ |
| `GetAll`     | `GET /api/dapper-demo/items`             | `QueryAsync<T>`                |
| `GetById`    | `GET /api/dapper-demo/items/{id}`        | `QuerySingleOrDefaultAsync<T>` |
| `GetCount`   | `GET /api/dapper-demo/items/count`       | `ExecuteScalarAsync<long>`     |
| `UpdateName` | `PATCH /api/dapper-demo/items/{id}/name` | `ExecuteAsync`                 |

အရင်ယာယီ `GetAll()` ကို အစားထိုးပြီးသားဖြစ်ရမယ်။ နှစ်ခုထပ်မထားပါနဲ့။

Build နဲ့ Run—

```powershell
dotnet build
```

```powershell
dotnet run --launch-profile https
```

Connection String နဲ့ `NpgsqlDataSource` Registration က အရင်အခန်းအတိုင်း ဆက်သုံးမယ်။

### ၁၆။ Common Mistakes

| ပြဿနာ                                      | စစ်ရန်                                          |
| ------------------------------------------ | ----------------------------------------------- |
| `QueryAsync` Method မတွေ့                  | Dapper Package နဲ့ `using Dapper;`              |
| Table does not exist                       | Docker `authcourse` မှာ Demo Table ဖန်တီးထားလား |
| Permission denied                          | `authcourse_app` ကို Grants ပေးထားလား           |
| `IsEnabled` အမြဲ `false` ဖြစ်              | `is_enabled AS "IsEnabled"` Mapping မှန်လား     |
| Result မရှိတာကို Exception ထင်             | `SingleOrDefault` မှာ Class အတွက် `null` ရနိုင် |
| `Single` Query မှာ Multiple Rows Error     | Query က တစ် Row တိတိပဲ ရမယ့် Condition လား      |
| `204` ကို JSON ဖတ်လို့ Error               | `204` မှာ Body မရှိ                             |
| Update လုပ်ပြီး Object ပြင်ရုံနဲ့ Save ထင် | SQL Execute ပြီးမှ Database ပြောင်း             |

ဒီ Demo က Manual Validation သုံးထားသေးတယ်။ နောက် FluentValidation အခန်းမှာ Rules တွေကို Controller ကနေ ခွဲမယ်။

### ၁၇။ Practical Exercises

**လေ့ကျင့်ခန်း ၁**

`GetAll` ရဲ့ SQL မှာ—

```sql
WHERE is_enabled = TRUE
```

ထည့်ပြီး Enabled Items တွေပဲ ပြန်လာမလာ စမ်းပါ။ စမ်းပြီး မူလ Query ပြန်ထားပါ။

**လေ့ကျင့်ခန်း ၂**

မရှိတဲ့ ID နဲ့ `GetById` ခေါ်ရင် Database Error မဟုတ်ဘဲ `404` ဖြစ်လာပုံကို Breakpoint နဲ့ ကြည့်ပါ။

**လေ့ကျင့်ခန်း ၃**

`GetById` မှာ ID Filter ဖယ်လိုက်ရင် `QuerySingleOrDefaultAsync` ဘာဖြစ်မလဲ ခန့်မှန်းပါ။

**လေ့ကျင့်ခန်း ၄**

Name Update လုပ်ပြီး Count Endpoint ပြန်ခေါ်ပါ။ Count ဘာကြောင့် မပြောင်းသလဲ ရှင်းပြပါ။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

1. မူလ Data မှာ Enabled Items နှစ်ခု ရမယ်။
2. Dapper က `null` ပြန်ပြီး Controller က `NotFound()` ပြောင်းပေးတယ်။
3. Demo Rows အများကြီးရှိလို့ Multiple Rows Error ဖြစ်မယ်။ Filter ကို ပြန်ထားရမယ်။
4. Update က Row အသစ်မထည့်ဘဲ ရှိပြီးသား Row ကို ပြင်တာကြောင့် Count ဆက် `3` ဖြစ်တယ်။

</details>
