## Lesson 23 — PostgreSQL Columns နဲ့ C# Properties ကို Mapping လုပ်ခြင်း

အရင် Lesson မှာ `INSERT ... RETURNING` နဲ့ သိမ်းထားတဲ့ Row ကို ပြန်ယူခဲ့တယ်။

```csharp
var item =
    await connection.QuerySingleAsync<DemoItemResponse>(
        command);
```

ဒီ Code မှာ Database ပြန်ပေးတဲ့ Columns တွေကို `DemoItemResponse` ထဲ ဘယ်လိုထည့်ပေးသလဲဆိုတာ ဒီနေ့ အသေးစိတ်လေ့လာမယ်။

**ဒီ Lesson မှာ Database Schema မပြောင်းပါဘူး။ လက်ရှိ Demo Controller နဲ့ Model ကိုပဲ အသုံးပြုမယ်။**

### 1. Concept — Mapping ဆိုတာဘာလဲ

PostgreSQL က Row တစ်ခု ပြန်ပေးတယ်ဆိုပါစို့။

| id  | name          | is_enabled |
| --- | ------------- | ---------- |
| 1   | Register Demo | true       |

C# ဘက်မှာတော့—

```csharp
public sealed class DemoItemResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public bool IsEnabled { get; set; }
}
```

ဆိုတဲ့ Class ရှိတယ်။

Database Row ကို ဒီလို Object ဖြစ်အောင် ပြောင်းပေးခြင်းကို **Mapping** လို့ ခေါ်တယ်။

```csharp
var item = new DemoItemResponse
{
    Id = 1,
    Name = "Register Demo",
    IsEnabled = true
};
```

Dapper က ဒီ Property Assignment တွေကို ကိုယ့်အစား လုပ်ပေးတယ်။

ဒါပေမယ့် အချက်နှစ်ခုကို မှန်အောင်စီစဉ်ပေးရမယ်။

1. Column Name နဲ့ Property Name ကိုက်ရမယ်။
2. Database Value နဲ့ C# Type ကိုက်ရမယ်။

### 2. Architecture — တစ်ဆင့်ချင်း ဘာဖြစ်သလဲ

ဒီ Code ကို ကြည့်ပါ။

```csharp
var item =
    await connection.QuerySingleOrDefaultAsync<DemoItemResponse>(
        command);
```

အလုပ်လုပ်ပုံက—

1. Npgsql က PostgreSQL ဆီ SQL ပို့တယ်။
2. PostgreSQL က Result Columns နဲ့ Values ပြန်ပေးတယ်။
3. Npgsql က Values တွေကို .NET Types အဖြစ် ဖတ်ပေးတယ်။
4. Dapper က Column Names နဲ့ Properties ကို တိုက်ပြီး Object ထဲ ထည့်ပေးတယ်။
5. ASP.NET Core က Object ကို JSON အဖြစ် ပြန်ပေးတယ်။

ဒီမှာ Mapping နှစ်မျိုး သီးခြားရှိတယ်။

| အဆင့်         | ဥပမာ                       |
| ------------- | -------------------------- |
| Database → C# | `is_enabled` → `IsEnabled` |
| C# → JSON     | `IsEnabled` → `isEnabled`  |

**JSON Naming Setting ပြင်တာနဲ့ Dapper Mapping မပြောင်းဘူး။**

---

### 3. အရင် SQL Aliases တွေကို ပြန်ကြည့်မယ်

လက်ရှိ Query တွေမှာ ဒီလိုရေးထားတယ်။

```sql
SELECT
    id AS "Id",
    name AS "Name",
    is_enabled AS "IsEnabled"
FROM public.dapper_demo_items
WHERE id = @Id;
```

Database က Result Column Names ကို—

```text
Id
Name
IsEnabled
```

လို့ ပြန်ပေးမယ်။

ဒါကြောင့် `DemoItemResponse` ရဲ့ Properties နဲ့ တိုက်ရိုက်ကိုက်သွားတယ်။

```csharp
public long Id { get; set; }

public string Name { get; set; } = "";

public bool IsEnabled { get; set; }
```

`AS "IsEnabled"` က **Result Column အမည်ကိုပဲ ပြောင်းတာ** ပါ။ Table ထဲက `is_enabled` Column အမည်ကို ပြောင်းတာမဟုတ်ဘူး။

### 4. Alias မပါရင် ဘာဖြစ်မလဲ

ဒီ Query ကို ကြည့်ပါ။

```sql
SELECT
    id,
    name,
    is_enabled
FROM public.dapper_demo_items
WHERE id = @Id;
```

Dapper ရဲ့ Default Mapping မှာ အကြီးအသေးမတူတာကို ခွင့်ပြုတယ်။ ဒါပေမယ့် Underscore ကို အလိုအလျောက်ဖယ်ပြီး Match လုပ်ဖို့ သီးခြား Setting လိုတယ်။ [GitHub](https://github.com/DapperLib/Dapper/blob/main/Dapper/DefaultTypeMap.cs?utm_source=chatgpt.com)

ဒီကြောင့် Default Setting နဲ့ဆို—

| Result Column | C# Property | Mapping   |
| ------------- | ----------- | --------- |
| `id`          | `Id`        | ရတယ်      |
| `name`        | `Name`      | ရတယ်      |
| `is_enabled`  | `IsEnabled` | မကိုက်ဘူး |

လက်ရှိလို Parameterless Constructor နဲ့ Settable Properties ပါတဲ့ Class မှာ `IsEnabled` ကို Mapping မလုပ်နိုင်ရင် Property ရဲ့ Default Value ဖြစ်တဲ့ `false` နဲ့ပဲ ကျန်နေနိုင်တယ်။

Database မှာ `true` ဖြစ်နေပေမယ့် API မှာ—

```json
{
  "id": 1,
  "name": "Register Demo",
  "isEnabled": false
}
```

ဖြစ်သွားနိုင်တယ်။

**Query အောင်မြင်ပြီး `200 OK` ရတာနဲ့ Data Mapping မှန်တယ်လို့ မယူဆရဘူး။**

---

### 5. လက်တွေ့စမ်းဖို့ Controller Action အရင်ရေးမယ်

လက်ရှိ `DapperDemoController` ထဲ Action အသစ်ထည့်မယ်။

ဒီနေ့ GET Endpoint ဖြစ်လို့ Request Body DTO အသစ်မလိုဘူး။ Existing `DemoItemResponse` ကိုပဲ သုံးမယ်။

အရင် Skeleton ရေးပါ။

```csharp
[HttpGet("mapping/{id:long}")]
public IActionResult GetMappingDemo(
    [FromRoute] long id,
    CancellationToken ct)
{
    // Temporary: Mapping Demo ဖြည့်ရန်
    return StatusCode(StatusCodes.Status501NotImplemented);
}
```

ဒီအဆင့်မှာ Compile ရတယ်။ Database မဖတ်သေးဘူး။

#### Action ကို ဖြည့်မယ်

အပေါ်က Skeleton ကို အောက်က Code နဲ့ အစားထိုးပါ။

```csharp
[HttpGet("mapping/{id:long}")]
public async Task<Results<
    Ok<DemoItemResponse>,
    NotFound>> GetMappingDemo(
        [FromRoute] long id,
        CancellationToken ct)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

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

    var item =
        await connection.QuerySingleOrDefaultAsync<DemoItemResponse>(
            command);

    if (item is null)
    {
        return TypedResults.NotFound();
    }

    return TypedResults.Ok(item);
}
```

လိုအပ်တဲ့ Usings က လက်ရှိ Controller မှာ ရှိပြီးသားဖြစ်သင့်တယ်။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
```

### 6. Setting မထည့်မီ Result စစ်မယ်

အရင် pgAdmin မှာ `true` ဖြစ်တဲ့ Row ID ကို ရှာပါ။

```sql
SELECT id, name, is_enabled
FROM public.dapper_demo_items
WHERE is_enabled = TRUE
ORDER BY id;
```

ဥပမာ ID `1` ဖြစ်ရင် Scalar မှာ—

```http
GET /api/dapper-demo/items/mapping/1
```

ကို ခေါ်ပါ။

`MatchNamesWithUnderscores` ကို မဖွင့်ထားသေးရင် `isEnabled` က `false` ဖြစ်နေနိုင်တယ်။

တစ်ဖက်မှာ အရင် Aliases ပါတဲ့ Endpoint—

```http
GET /api/dapper-demo/items/1
```

ကတော့ `true` ပြန်ပေးမယ်။

**တူညီတဲ့ Row ကိုဖတ်ပေမယ့် Result Column Names မတူလို့ Mapping Result ကွာသွားတာပါ။**

Setting ကို ဖွင့်ထားပြီးသားဆို Endpoint နှစ်ခုစလုံး မှန်ပြီးသားဖြစ်မယ်။ စမ်းဖို့အတွက် Working Setting ကို ပိတ်စရာမလိုပါဘူး။

---

### 7. `MatchNamesWithUnderscores` ဖွင့်မယ်

`Program.cs` အပေါ်မှာ—

```csharp
using Dapper;
```

ထည့်ပါ။

ပြီးရင် `WebApplication.CreateBuilder(args)` မတိုင်မီ ဒီ Setting ထည့်ပါ။

```csharp
using Dapper;

// Other existing using statements...

DefaultTypeMap.MatchNamesWithUnderscores = true;

var builder = WebApplication.CreateBuilder(args);
```

အောက်က Existing Registrations တွေကို အတိုင်းဆက်ထားပါ။

```csharp
builder.Services.AddControllers();

// Existing OpenAPI, NpgsqlDataSource
// and other service registrations...
```

**`Program.cs` တစ်ဖိုင်လုံးကို ဒီ Code နဲ့ အစားမထိုးပါနဲ့။ Setting တစ်ကြောင်း ထည့်တာပါ။**

ဒီ Setting က—

```text
is_enabled  → IsEnabled
phone_number → PhoneNumber
created_at   → CreatedAt
user_id      → UserId
```

လို Mapping လုပ်နိုင်အောင် ကူညီပေးတယ်။

Application တစ်ခုလုံးအတွက် Static Setting ဖြစ်လို့ Startup မှာ တစ်ကြိမ်ပဲ သတ်မှတ်မယ်။ Controller Action တစ်ခုချင်းအတွင်း On/Off မလုပ်ပါနဲ့။

Dapper က Mapping ကို Cache လုပ်ထားနိုင်တဲ့အတွက် Setting ပြင်ပြီး **API ကို အပြည့် Stop / Start ပြန်လုပ်ပါ**။

ပြီးရင်—

```http
GET /api/dapper-demo/items/mapping/1
```

ကို ပြန်ခေါ်ပါ။

Database မှာ `true` ဖြစ်တဲ့ Row ဆို—

```json
{
  "id": 1,
  "name": "Register Demo",
  "isEnabled": true
}
```

ပြန်ရမယ်။ `name` က ကိုယ်အရင်ပြင်ထားတဲ့ Value ဖြစ်နိုင်တယ်။

---

### 8. SQL Aliases နဲ့ Global Setting ဘယ်ဟာသုံးမလဲ

နှစ်မျိုးလုံး အသုံးဝင်တယ်။

| အခြေအနေ                          | အသုံးပြုမယ့်ပုံစံ  |
| -------------------------------- | ------------------ |
| `phone_number` → `PhoneNumber`   | Underscore Setting |
| `created_at` → `CreatedAt`       | Underscore Setting |
| `name` → `DisplayName`           | SQL Alias          |
| `COUNT(*)` → `TotalCount`        | SQL Alias          |
| Join ထဲက မတူတဲ့ IDs ခွဲချင်ခြင်း | SQL Aliases        |

ဒီ Course မှာ—

```csharp
DefaultTypeMap.MatchNamesWithUnderscores = true;
```

ကို ဆက်ထားမယ်။

ပုံမှန် `snake_case` Columns တွေအတွက် Alias ထပ်ရေးဖို့ မလိုတော့ဘူး။ အမည်ရည်ရွယ်ချက် ပြောင်းတဲ့အချိန်မှာတော့ Alias သုံးမယ်။

ဥပမာ—

```sql
SELECT
    id,
    name AS "DisplayName",
    is_enabled
FROM public.dapper_demo_items;
```

ဒီ Query ကို လက်ရှိ `DemoItemResponse` နဲ့တော့ မကိုက်ဘူး။ အဲဒီ Class မှာ `DisplayName` မရှိဘဲ `Name` ပဲ ရှိနေလို့ပါ။

**Setting က Naming Convention ကို ကူညီတာပဲ။ `name` နဲ့ `DisplayName` က အဓိပ္ပါယ်တူတယ်ဆိုပြီး ခန့်မှန်းမပေးဘူး။**

အရင် Endpoint တွေမှာ ရှိပြီးသား Aliases တွေကို အခုချက်ချင်း လိုက်ဖျက်စရာမလိုဘူး။ Setting ဖွင့်ထားလည်း အဲဒီ Queries တွေ ဆက်အလုပ်လုပ်တယ်။

---

### 9. Name ကိုက်ရုံနဲ့ မပြီးဘူး — Type လည်းကိုက်ရမယ်

AuthCourse မှာ အသုံးများမယ့် Types တွေက—

| PostgreSQL                 | C#             |
| -------------------------- | -------------- |
| `bigint`                   | `long`         |
| `integer`                  | `int`          |
| `boolean`                  | `bool`         |
| `text`                     | `string`       |
| `uuid`                     | `Guid`         |
| `numeric`                  | `decimal`      |
| `timestamp with time zone` | UTC `DateTime` |

ဒါတွေက Npgsql ရဲ့ ပုံမှန် Read Mappings တွေပါ။ [Npgsql Documentation](https://www.npgsql.org/doc/types/basic.html?utm_source=chatgpt.com)

ကျွန်တော်တို့ Demo Table က—

```sql
id BIGINT
name TEXT
is_enabled BOOLEAN
```

ဖြစ်လို့—

```csharp
public long Id { get; set; }

public string Name { get; set; } = "";

public bool IsEnabled { get; set; }
```

ဆိုပြီး ရေးထားတာပါ။

`BIGINT` ကို `int` သုံးရင် လက်ရှိ ID သေးသေးမှာ အလုပ်လုပ်နေနိုင်ပေမယ့် ID ကြီးလာတဲ့အချိန် Range ကျော်နိုင်တယ်။

**Database ID က `BIGINT` ဆို Course တစ်လျှောက် `long` ကို ဆက်သုံးမယ်။**

### 10. Nullable Columns ကို Nullable Properties နဲ့ ကိုယ်စားပြုမယ်

နောက် Auth Models မှာ—

```sql
locked_until TIMESTAMPTZ NULL
```

လို Column ရှိတယ်။

Account မပိတ်ထားရင် `NULL` ဖြစ်နိုင်တယ်။

C# မှာ—

```csharp
public DateTime? LockedUntil { get; set; }
```

လို့ ရေးမယ်။

အလားတူ—

```sql
created_by BIGINT NULL
```

အတွက်—

```csharp
public long? CreatedBy { get; set; }
```

ဖြစ်မယ်။

Nullable Text အတွက်—

```csharp
public string? ProfileUrl { get; set; }
```

ဖြစ်မယ်။

| Database အဓိပ္ပါယ် | C# ပုံစံ                      |
| ------------------ | ----------------------------- |
| Value အမြဲရှိမယ်   | `long`, `bool`, `DateTime`    |
| Value မရှိနိုင်ဘူး | `long?`, `bool?`, `DateTime?` |
| Text မရှိနိုင်ဘူး  | `string?`                     |

Database `NULL` ကို `false`, `0` သို့မဟုတ် Empty String နဲ့ အစားထိုးလိုက်ရင် မူလအဓိပ္ပါယ် ပျောက်နိုင်တယ်။

ဥပမာ `LockedUntil = null` ဆိုတာနဲ့ အတိတ်ရက်စွဲတစ်ခု သတ်မှတ်ထားတာ မတူဘူး။

---

### 11. Request Record နဲ့ Database Model ကို ခွဲနားလည်မယ်

Request DTO ကိုတော့ အရင်လို Record နဲ့ ဆက်ရေးမယ်။

```csharp
public sealed record CreateDemoItemRequest(
    string Name,
    bool IsEnabled = true);
```

လက်ရှိ Database Result ကိုတော့ Settable Class နဲ့ ဖတ်နေတယ်။

```csharp
public sealed class DemoItemResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public bool IsEnabled { get; set; }
}
```

Dapper က Constructor Mapping နဲ့ Positional Records ကိုလည်း အသုံးပြုနိုင်တယ်။ ဒါပေမယ့် Constructor Parameters နဲ့ Result Columns ရဲ့ Names၊ Types၊ Order ကို ပိုဂရုစိုက်ရတယ်။

ဒီအဆင့်မှာ Database Mapping ကို ရှင်းရှင်းလင်းလင်း လေ့လာနိုင်ဖို့ လက်ရှိ Class ကိုပဲ ဆက်သုံးမယ်။ Request Records တွေကို ပြောင်းစရာမလိုဘူး။

နောက် Repository Lesson မှာ Database Model နဲ့ API Response ကို ခွဲသုံးပုံ ဆက်သင်မယ်။

---

### 12. Mapping က Validation မဟုတ်ဘူး

ဒီ Property ကို ကြည့်ပါ။

```csharp
public string Name { get; set; } = "";
```

`= ""` ထည့်ထားတာက Property Initial Value သတ်မှတ်တာပါ။

ဒါကြောင့်—

- Query က `name` Column မယူလာတာကို မတားဘူး။
- Name အလွတ်ဖြစ်တာကို မစစ်ဘူး။
- SQL Alias မှားတာကို မပြင်ပေးဘူး။

ဥပမာ—

```sql
SELECT
    id,
    is_enabled
FROM public.dapper_demo_items
WHERE id = @Id;
```

မှာ `name` မပါဘူး။

လက်ရှိ Class ပုံစံမှာ `Name` က `""` နဲ့ ကျန်နေနိုင်တယ်။ အဲဒါကို Database ထဲက Name အလွတ်လို့ အဓိပ္ပါယ်မကောက်ရဘူး။

**Response မှာ Value မှားရင် Database Data အပြင် SELECT Columns နဲ့ Mapping ကိုပါ စစ်ရမယ်။**

### 13. `[Column]` Attribute အကြောင်း

ဒီလို ရေးရင်—

```csharp
[Column("is_enabled")]
public bool IsEnabled { get; set; }
```

Dapper ရဲ့ Default Mapper က ဒီ Attribute ကို အလိုအလျောက် အသုံးပြုပေးမယ်လို့ မယူဆပါနဲ့။

ဒီ Course မှာ Column Mapping အတွက်—

- `MatchNamesWithUnderscores`
- SQL Aliases

ကိုပဲ သုံးမယ်။ Custom Mapping Library ထပ်မထည့်သေးဘူး။

အလားတူ—

```csharp
[JsonPropertyName("is_enabled")]
```

က JSON Serialization အတွက်ဖြစ်ပြီး Dapper Column Mapping အတွက် မဟုတ်ဘူး။

---

### 14. Practical Exercises

#### Exercise A — Endpoint နှစ်ခုကို နှိုင်းယှဉ်ပါ

`true` ဖြစ်တဲ့ Existing ID တစ်ခုရွေးပြီး—

```http
GET /api/dapper-demo/items/1
```

နဲ့—

```http
GET /api/dapper-demo/items/mapping/1
```

ကို ခေါ်ပါ။

Startup Setting ဖွင့်ပြီး Restart လုပ်ထားရင် Responses နှစ်ခု တူရမယ်။

#### Exercise B — `false` ဖြစ်တဲ့ Row ကိုလည်း စစ်ပါ

Database မှာ—

```sql
SELECT id, name, is_enabled
FROM public.dapper_demo_items
WHERE is_enabled = FALSE;
```

နဲ့ ID ရှာပါ။

အဲဒီ ID ကို Mapping Endpoint နဲ့ ဖတ်ရင် `false` ပြန်ရမယ်။

`true` နဲ့ `false` နှစ်မျိုးလုံး စစ်တာက Default Value ကြောင့် မှားနေတာကို ရှာနိုင်ဖို့ပါ။

#### Exercise C — မရှိတဲ့ ID

Database မှာ မရှိကြောင်းစစ်ပြီး အဲဒီ ID နဲ့ ခေါ်ပါ။

```http
GET /api/dapper-demo/items/mapping/999999
```

မျှော်လင့်ချက်က—

```http
404 Not Found
```

Row မရှိတာနဲ့ Property Mapping မကိုက်တာက မတူဘူး။

- Row မရှိ → `item is null`
- Row ရှိပြီး Property မကိုက် → Object ရှိပေမယ့် Property Value မှားနေနိုင်တယ်

#### Exercise D — Build စစ်ပါ

`D:\Developer\AuthCourse` မှာ—

```powershell
dotnet build
```

Run ပါ။

ဒီ Lesson မှာ စစ်ရမယ့်အဓိကအချက်က Build အောင်ခြင်းအပြင် **Database Value နဲ့ Response Value တကယ်တူခြင်း** ပါ။

### 15. Common Mistakes

| Mistake                                                  | ဖြေရှင်းနည်း                                        |
| -------------------------------------------------------- | --------------------------------------------------- |
| Database မှာ `true`၊ API မှာ `false`                     | Result Column Name နဲ့ `IsEnabled` Mapping စစ်ပါ    |
| Setting ထည့်ပြီး Result မပြောင်း                         | API ကို Stop / Start ပြန်လုပ်ပါ                     |
| Action ထဲမှာ Setting On/Off လုပ်ခြင်း                    | Startup မှာ တစ်ကြိမ်ပဲ သတ်မှတ်ပါ                    |
| `name` → `DisplayName` အလိုအလျောက် Match မျှော်လင့်ခြင်း | Explicit Alias သုံးပါ                               |
| JSON Attribute နဲ့ Dapper Mapping ပြင်ခြင်း              | Mapping အဆင့်နှစ်ခုကို ခွဲစစ်ပါ                     |
| `BIGINT` အတွက် `int` သုံးခြင်း                           | `long` သုံးပါ                                       |
| Nullable Column ကို Non-nullable Property သုံးခြင်း      | Database အဓိပ္ပါယ်နဲ့ ကိုက်တဲ့ Nullable Type သုံးပါ |
| `SELECT *` နဲ့ Model အကုန်အလိုအလျောက်ကိုက်မယ်ထင်ခြင်း    | လိုတဲ့ Columns ကို Explicit ရွေးပါ                  |

### 16. Lesson ပြီးဆုံးမှု Checklist

- [ ] SQL Result Column Names နဲ့ Table Column Names ကို ခွဲသိပြီ။
- [ ] `is_enabled` → `IsEnabled` အတွက် Setting လိုပုံကို နားလည်ပြီ။
- [ ] `MatchNamesWithUnderscores` ကို Startup မှာ သတ်မှတ်ပြီးပြီ။
- [ ] Existing Aliases ပါတဲ့ Endpoints တွေ ဆက်အလုပ်လုပ်တယ်။
- [ ] Mapping Endpoint မှာ `true`, `false`, မရှိတဲ့ ID သုံးမျိုး စမ်းပြီးပြီ။
- [ ] Name Mapping နဲ့ Type Mapping နှစ်မျိုးလုံး စစ်တတ်ပြီ။
- [ ] Database Mapping နဲ့ JSON Serialization မတူကြောင်း နားလည်ပြီ။

**နောက် Lesson 24 မှာ Controller ထဲက Database Code ကို Repository ထဲ တစ်ဆင့်ချင်း ရွှေ့မယ်။**
