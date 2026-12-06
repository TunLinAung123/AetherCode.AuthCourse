## Lesson 22 — PostgreSQL `RETURNING` နဲ့ Insert လုပ်ထားတဲ့ Data ကို ပြန်ယူခြင်း

အရင် Lesson မှာ SQL Parameters သုံးပြီး Query တွေကို လုံခြုံစွာရေးခဲ့တယ်။ ဒီနေ့ **Row အသစ်တစ်ခု Insert လုပ်ပြီး Database ထုတ်ပေးတဲ့ ID နဲ့ Data ကို API Response အဖြစ် ပြန်ပေးမယ်။**

လက်ရှိ `DapperDemoController` ကိုပဲ ဆက်အသုံးပြုမယ်။ Repository သင်ခန်းစာမရောက်သေးလို့ ဒီ Lesson မှာ Database Code ကို Controller ထဲမှာပဲ လေ့လာမယ်။

### 1. Concept — `RETURNING` ဘာကြောင့်လိုသလဲ

Client က ဒီ Request ပို့တယ်ဆိုပါစို့။

```http
POST /api/dapper-demo/items
Content-Type: application/json
```

```json
{
  "name": "Password Reset Demo",
  "isEnabled": true
}
```

Client က `id` မပို့ဘူး။ Database က ID ထုတ်ပေးမယ်။

Insert ပြီးရင် Client ကို ဒီလိုပြန်ပေးချင်တယ်။

```json
{
  "id": 4,
  "name": "Password Reset Demo",
  "isEnabled": true
}
```

ဒီမှာ `4` က ဥပမာပါ။ တကယ်ရမယ့် ID က Database ရဲ့ Sequence ပေါ်မူတည်မယ်။

သာမန် `INSERT` က Data သိမ်းပေးတယ်။

```sql
INSERT INTO public.dapper_demo_items (name, is_enabled)
VALUES ('Password Reset Demo', TRUE);
```

`RETURNING` ထည့်လိုက်ရင် သိမ်းထားတဲ့ Row ထဲက လိုချင်တဲ့ Columns တွေပါ ပြန်ရတယ်။

```sql
INSERT INTO public.dapper_demo_items (name, is_enabled)
VALUES ('Password Reset Demo', TRUE)
RETURNING id, name, is_enabled;
```

Insert ပြီးနောက် သီးခြား `SELECT` ထပ်မရေးဘဲ Database ထုတ်ပေးတဲ့ ID၊ Default Values တွေကို ပြန်ယူနိုင်တယ်။ [postgresql.org](https://www.postgresql.org/docs/current/dml-returning.html?utm_source=chatgpt.com)

**AuthCourse မှာလည်း Register လုပ်ပြီး User ID ပြန်ယူဖို့ ဒီနည်းကို သုံးမယ်။**

### 2. ဒီနေ့ရေးမယ့် Flow

လုပ်ဆောင်မယ့် အစီအစဉ်က—

1. Request DTO ရေးမယ်။
2. Controller Action အကြမ်းရေးမယ်။
3. လက်ရှိ Demo Table ကို Auto-generated ID ထုတ်နိုင်အောင်ပြင်မယ်။
4. SQL နဲ့ Dapper Code ဖြည့်မယ်။
5. Controller က `201 Created` ပြန်ပေးမယ်။
6. Scalar ကနေ စမ်းမယ်။

---

### 3. Request DTO အရင်ရေးမယ်

`Contracts/DapperDemo/CreateDemoItemRequest.cs` ဖိုင်အသစ်ဖန်တီးပါ။

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed record CreateDemoItemRequest(
    string Name,
    bool IsEnabled = true);
```

ဒီ DTO မှာ—

| Property      | အဓိပ္ပါယ်                       |
| ------------- | ------------------------------- |
| `Name`        | ဖန်တီးမယ့် Item အမည်            |
| `IsEnabled`   | Item ကို အသုံးပြုနိုင်/မနိုင်   |
| `Id` မပါခြင်း | ID ကို Database က သတ်မှတ်ပေးမယ် |

`IsEnabled = true` ကြောင့် Client က Property ကို မပို့ရင် `true` ကို အသုံးပြုမယ်။

```json
{
  "name": "Password Reset Demo"
}
```

`false` လို့ ပို့ရင်တော့ ပို့ထားတဲ့ `false` ကိုပဲ အသုံးပြုမယ်။

### 4. Controller Action ကို အကြမ်းရေးမယ်

လက်ရှိ `DapperDemoController` ထဲ ဒီ Action ထည့်ပါ။

```csharp
[HttpPost]
public IActionResult Create(
    [FromBody] CreateDemoItemRequest request,
    CancellationToken ct)
{
    // Temporary: Database implementation ဖြည့်ရန်
    return StatusCode(StatusCodes.Status501NotImplemented);
}
```

ဒီအဆင့်မှာ Request လက်ခံမယ့် နေရာကို အရင်တည်ဆောက်ထားတာပါ။

`501` က **ယာယီ Placeholder** ဖြစ်တယ်။ နောက်မှာ Action တစ်ခုလုံးကို အစားထိုးမယ်။

ဒီ Method မှာ `await` မသုံးသေးလို့ `async` မထည့်ထားဘူး။

> အရင် Action တွေကို မဖျက်ပါနဲ့။ `Create` Action အသစ်ကိုပဲ ထည့်တာပါ။

---

### 5. Database — လက်ရှိ ID Column ကို ပြင်ဆင်မယ်

အရင် Demo Table မှာ—

```sql
id BIGINT PRIMARY KEY
```

ဆိုပြီး ID ကို ကိုယ်တိုင်ထည့်ခဲ့တယ်။

```sql
INSERT INTO public.dapper_demo_items (id, name, is_enabled)
VALUES
    (1, 'Register Demo', TRUE),
    (2, 'Login Demo', TRUE),
    (3, 'Refresh Demo', FALSE);
```

**`PRIMARY KEY` ဖြစ်ရုံနဲ့ ID အလိုအလျောက် မထုတ်ပေးဘူး။**

အခု `id` မပို့ဘဲ Insert လုပ်နိုင်ဖို့ Identity ထည့်ရမယ်။

#### 5.1 မှန်တဲ့ Database ကို ချိတ်ပါ

pgAdmin မှာ—

- Server: Docker PostgreSQL
- Port: `5433`
- Database: `authcourse`
- User: `authcourse_admin`

ကို အသုံးပြုပါ။

လက်ရှိ Windows PostgreSQL ရဲ့ `5432` Connection မှာ ဒီ Script ကို မ Run ပါနဲ့။

#### 5.2 လက်ရှိ Column ကို စစ်ပါ

```sql
SELECT
    column_name,
    data_type,
    is_identity,
    identity_generation
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'dapper_demo_items'
  AND column_name = 'id';
```

အရင် Lesson အတိုင်းဆို `is_identity` က `NO` ဖြစ်မယ်။

#### 5.3 Identity ထည့်ပါ

Local API ကို ခဏရပ်ထားပြီး အောက်က SQL ကို Admin Connection မှာ Run ပါ။

```sql
ALTER TABLE public.dapper_demo_items
ALTER COLUMN id
ADD GENERATED ALWAYS AS IDENTITY;
```

ဒီ Command က **ရှိပြီးသား Row တွေရဲ့ ID ကို မပြောင်းဘဲ** နောက် Insert တွေအတွက် Identity Generation ထည့်ပေးတယ်။ PostgreSQL က Existing Column မှာ ဒီလို Identity ထည့်နိုင်တယ်။ [postgresql.org](https://www.postgresql.org/docs/current/sql-altertable.html?utm_source=chatgpt.com)

`is_identity = YES` ဖြစ်ပြီးသားဆို ဒီ Command ကို ထပ်မ Run ပါနဲ့။

#### 5.4 Sequence ကို Existing IDs နဲ့ ချိန်ပါ

Table မှာ `1, 2, 3` ရှိပြီးသားဖြစ်လို့ အသစ်ထုတ်မယ့် ID က Existing ID နဲ့ မတိုက်အောင် Sequence ကို ချိန်ပေးမယ်။

```sql
SELECT setval(
    pg_get_serial_sequence(
        'public.dapper_demo_items',
        'id'
    ),
    COALESCE(MAX(id), 1),
    MAX(id) IS NOT NULL
)
FROM public.dapper_demo_items;
```

ဒီ SQL ကို အပိုင်းလိုက်ကြည့်မယ်။

| Expression                    | အလုပ်                                                                        |
| ----------------------------- | ---------------------------------------------------------------------------- |
| `pg_get_serial_sequence(...)` | `id` နဲ့ဆက်ထားတဲ့ Sequence အမည်ကို ရှာတယ်                                    |
| `MAX(id)`                     | လက်ရှိ အကြီးဆုံး ID ကို ရှာတယ်                                               |
| `COALESCE(MAX(id), 1)`        | Table အလွတ်ဆို `1` ကို အသုံးပြုတယ်                                           |
| `MAX(id) IS NOT NULL`         | Existing Row ရှိရင် နောက် Sequence Value က အဲဒီတန်ဖိုးကို ကျော်ပြီးထွက်စေတယ် |

ဒီဟာက **လက်ရှိ Local Demo Table ကို Migration လုပ်တဲ့အချိန် တစ်ကြိမ်လုပ်တာ** ပါ။ API Request တိုင်းမှာ Run ရမယ့် Query မဟုတ်ဘူး။

#### 5.5 App Role ကို Insert Permission ပေးပါ

အရင်က Demo Table အတွက် `SELECT`, `UPDATE` ပဲ ပေးထားတယ်။

အခု `INSERT` ထပ်ပေးမယ်။

```sql
GRANT INSERT
ON TABLE public.dapper_demo_items
TO authcourse_app;
```

API Connection String ကတော့ `authcourse_app` ကိုပဲ ဆက်သုံးပါ။ Admin Account ကို API ထဲ မပြောင်းပါနဲ့။

---

### 6. အရင် SQL ကို နားလည်မယ်

API မှာ အသုံးပြုမယ့် SQL က—

```sql
INSERT INTO public.dapper_demo_items (
    name,
    is_enabled
)
VALUES (
    @Name,
    @IsEnabled
)
RETURNING
    id AS "Id",
    name AS "Name",
    is_enabled AS "IsEnabled";
```

ဒီ Query မှာ အပိုင်းသုံးပိုင်းရှိတယ်။

**ပထမ — ဘယ် Columns ထဲ သိမ်းမလဲ**

```sql
INSERT INTO public.dapper_demo_items (
    name,
    is_enabled
)
```

`id` မပါဘူး။ Database က ထုတ်ပေးမယ်။

**ဒုတိယ — ဘယ် Values ကို သိမ်းမလဲ**

```sql
VALUES (
    @Name,
    @IsEnabled
)
```

အရင် Lesson က Parameterized Query ပုံစံကိုပဲ သုံးထားတယ်။

**တတိယ — ဘာပြန်ယူမလဲ**

```sql
RETURNING
    id AS "Id",
    name AS "Name",
    is_enabled AS "IsEnabled";
```

Aliases တွေက လက်ရှိ `DemoItemResponse` ရဲ့ Properties နဲ့ ကိုက်အောင် ရေးထားတာပါ။

```csharp
public sealed class DemoItemResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public bool IsEnabled { get; set; }
}
```

ဒီ Response Class ရှိပြီးသားဆို အသစ်ထပ်မဖန်တီးပါနဲ့။

---

### 7. Controller Action ကို အပြီးသတ်မယ်

အပေါ်က ယာယီ `Create` Action ကို အောက်က Code နဲ့ **အစားထိုးပါ**။

လိုအပ်တဲ့ `using` တွေ ရှိကြောင်းစစ်ပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
```

Action အပြည့်အစုံ—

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
            id AS "Id",
            name AS "Name",
            is_enabled AS "IsEnabled";
        """;

    var parameters = new
    {
        Name = name,
        IsEnabled = request.IsEnabled
    };

    await using var connection =
        await _dataSource.OpenConnectionAsync(ct);

    var command = new CommandDefinition(
        commandText: sql,
        parameters: parameters,
        cancellationToken: ct);

    var item =
        await connection.QuerySingleAsync<DemoItemResponse>(
            command);

    return TypedResults.Created(
        $"/api/dapper-demo/items/{item.Id}",
        item);
}
```

`_environment` နဲ့ `_dataSource` က လက်ရှိ Controller မှာ Inject လုပ်ထားပြီးသား Fields တွေပါ။

ဒီအဆင့်မှာ Build လုပ်ပါ။

```powershell
dotnet build
```

Solution Folder ဖြစ်တဲ့ `D:\Developer\AuthCourse` မှာ Run နိုင်တယ်။

### 8. Dapper Code ကို အပိုင်းလိုက်ရှင်းမယ်

#### `ExecuteAsync` အစား `QuerySingleAsync` ဘာကြောင့်သုံးသလဲ

အရင် Update Action မှာ—

```csharp
var affectedRows = await connection.ExecuteAsync(command);
```

သုံးခဲ့တယ်။

ဒီနေ့ လိုချင်တာက Row Count မဟုတ်ဘဲ **ပြန်လာတဲ့ Row Data** ပါ။

```csharp
var item =
    await connection.QuerySingleAsync<DemoItemResponse>(
        command);
```

| Method                               | ဒီနေရာမှာ ရမယ့် Result                            |
| ------------------------------------ | ------------------------------------------------- |
| `ExecuteAsync`                       | Affected Row Count                                |
| `QuerySingleAsync<long>`             | `RETURNING id` က ပြန်လာတဲ့ ID                     |
| `QuerySingleAsync<DemoItemResponse>` | `RETURNING` Columns ကနေ Mapping လုပ်ထားတဲ့ Object |

ကျွန်တော်တို့ Query က Row တစ်ခု Insert လုပ်ပြီး Row တစ်ခု ပြန်လာမယ်လို့ မျှော်လင့်ထားလို့ `QuerySingleAsync` သုံးတာပါ။

#### ID တစ်ခုပဲ လိုရင်

ဒီ SQL ပုံစံကို သုံးနိုင်တယ်။

```csharp
const string sql = """
    INSERT INTO public.dapper_demo_items (
        name,
        is_enabled
    )
    VALUES (
        @Name,
        @IsEnabled
    )
    RETURNING id;
    """;
```

ပြီးရင်—

```csharp
var id = await connection.QuerySingleAsync<long>(
    new CommandDefinition(
        commandText: sql,
        parameters: parameters,
        cancellationToken: ct));
```

ဒီ Code က **အစားထိုးနည်း ဥပမာ** ပါ။ လက်ရှိ Action ထဲ နှစ်မျိုးလုံး မထည့်ပါနဲ့။ နှစ်ခါ Insert ဖြစ်သွားမယ်။

#### `CancellationToken` ကို ဆက်ပို့ထားခြင်း

```csharp
await _dataSource.OpenConnectionAsync(ct);
```

Connection ဖွင့်တဲ့အဆင့်နဲ့—

```csharp
cancellationToken: ct
```

SQL Run တဲ့အဆင့် နှစ်ခုလုံးမှာ Cancellation ကို ဆက်ပို့ထားတယ်။

Cancellation ဖြစ်တာနဲ့ Insert မဖြစ်ခဲ့ဘူးလို့တော့ မယူဆရဘူး။ Database က Commit ပြီးပေမယ့် Response မရောက်ခဲ့တဲ့ အခြေအနေလည်း ဖြစ်နိုင်တယ်။

---

### 9. `201 Created` နဲ့ `Location`

နောက်ဆုံး Return က—

```csharp
return TypedResults.Created(
    $"/api/dapper-demo/items/{item.Id}",
    item);
```

ဥပမာ ID `4` ရရင်—

```http
HTTP/1.1 201 Created
Location: /api/dapper-demo/items/4
Content-Type: application/json
```

```json
{
  "id": 4,
  "name": "Password Reset Demo",
  "isEnabled": true
}
```

`Location` က အသစ်ဖန်တီးထားတဲ့ Resource ကို ပြန်ဖတ်နိုင်တဲ့ URL ပါ။

ကျွန်တော်တို့မှာ အရင်ရေးထားတဲ့—

```http
GET /api/dapper-demo/items/{id}
```

ရှိပြီးသားဖြစ်လို့ အဲဒီ URL ကို ပြန်သုံးနိုင်တယ်။

Return Type ကလည်း Action ရဲ့ ဖြစ်နိုင်တဲ့ Results ကို ပြထားတယ်။

```csharp
Results<
    Created<DemoItemResponse>,
    NotFound,
    BadRequest<DemoErrorResponse>>
```

ဒါက Action ကိုယ်တိုင် Explicit ပြန်ပေးတဲ့ Results တွေပါ။ Framework က JSON Binding Error ကြောင့် ပြန်ပေးနိုင်တဲ့ Response အားလုံးကို ကန့်သတ်ထားတာတော့ မဟုတ်ဘူး။

---

### 10. Scalar နဲ့ လက်တွေ့စမ်းမယ်

API ကို ပြန် Run ပြီး—

```text
https://localhost:7100/scalar
```

ကို ဖွင့်ပါ။

#### Exercise A — Row အသစ်ဖန်တီးခြင်း

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "Password Reset Demo",
  "isEnabled": true
}
```

မျှော်လင့်ရမယ့် Result—

- Status `201 Created`
- Response မှာ Database ထုတ်ပေးတဲ့ `id` ပါမယ်
- `Location` Header ပါမယ်
- အဲဒီ ID နဲ့ `GET` လုပ်ရင် Row ပြန်ရမယ်

#### Exercise B — Default Value

```json
{
  "name": "Session Management Demo"
}
```

မျှော်လင့်ချက်—

```json
{
  "id": 5,
  "name": "Session Management Demo",
  "isEnabled": true
}
```

ID က ဥပမာသာဖြစ်တယ်။

ဒီနေရာမှာ `true` ဖြစ်တာ **Request DTO ရဲ့ Default Value** ကြောင့်ပါ။ ကျွန်တော်တို့ SQL က `is_enabled` ကို Explicit ပို့နေတဲ့အတွက် Table ရဲ့ Default ကို အသုံးပြုနေတာ မဟုတ်ဘူး။

#### Exercise C — Validation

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

Database ထဲ Row အသစ် မတိုးရဘူး။

#### Exercise D — Parameters ဆက်အလုပ်လုပ်ကြောင်း စစ်ခြင်း

```json
{
  "name": "O'Connor Demo",
  "isEnabled": true
}
```

Single Quote ပါပေမယ့် Insert အောင်မြင်ရမယ်။

SQL String ထဲ Value ကို ဆက်ရေးထားတာမဟုတ်ဘဲ Parameter နဲ့ ပို့ထားလို့ပါ။

#### Exercise E — Database ထဲ ပြန်စစ်ခြင်း

pgAdmin မှာ—

```sql
SELECT id, name, is_enabled
FROM public.dapper_demo_items
ORDER BY id DESC;
```

API Response ထဲက ID နဲ့ Database Row ID တူကြောင်း စစ်ပါ။

> တူညီတဲ့ POST ကို ထပ်ပို့ရင် Row အသစ်ထပ်တိုးမယ်။ ဒီ Endpoint မှာ Duplicate Request ကို တားတဲ့ Logic မရေးရသေးဘူး။

---

### 11. `UPDATE ... RETURNING` လည်း ရတယ်

လက်ရှိ Update Action မှာ `204 No Content` ပြန်ပေးနေတယ်။ အဲဒီပုံစံကို ဆက်ထားနိုင်တယ်။

ပြင်ထားတဲ့ Row ကိုပါ ပြန်ပေးချင်ရင် SQL က—

```sql
UPDATE public.dapper_demo_items
SET name = @Name
WHERE id = @Id
RETURNING
    id AS "Id",
    name AS "Name",
    is_enabled AS "IsEnabled";
```

Dapper က—

```csharp
var item =
    await connection.QuerySingleOrDefaultAsync<DemoItemResponse>(
        command);
```

ဘာကြောင့် `OrDefault` ပါသလဲ?

`WHERE id = @Id` နဲ့ ကိုက်တဲ့ Row မရှိရင် Returned Row က သုညဖြစ်နိုင်တယ်။

```csharp
if (item is null)
{
    return TypedResults.NotFound();
}
```

`UPDATE ... RETURNING` က ပြင်ပြီးသား Row Values ကို ပြန်ပေးတယ်။ `DELETE ... RETURNING` ကတော့ ဖျက်လိုက်တဲ့ Row Values ကို ပြန်ပေးနိုင်တယ်။ [postgresql.org](https://www.postgresql.org/docs/current/dml-returning.html?utm_source=chatgpt.com)

ဒီအပိုင်းက အသုံးချပုံရှင်းပြတာပါ။ လက်ရှိ Update Action ကို ဒီနေ့ မပြောင်းလည်းရတယ်။

---

### 12. Auth Project မှာ ဘယ်လိုချိတ်ဆက်မလဲ

နောက် Register Feature ရေးတဲ့အချိန်—

```sql
INSERT INTO public.users (
    phone_number,
    display_name,
    password_hash
)
VALUES (
    @PhoneNumber,
    @DisplayName,
    @PasswordHash
)
RETURNING id;
```

ဒီပုံစံနဲ့ User ID ကို ရယူနိုင်မယ်။

ဒီနေရာမှာ အရေးကြီးတာက **Database ထဲသိမ်းထားသမျှကို Response ပြန်မပေးရဘူး** ဆိုတာပါ။

ဥပမာ—

```sql
RETURNING *;
```

ကို Auth Table မှာ အလွယ်တကူမသုံးပါနဲ့။ `password_hash` လို မပြန်ပေးသင့်တဲ့ Column တွေပါ ပါလာနိုင်တယ်။

လိုတဲ့ Columns ကိုပဲ Explicit ရေးမယ်။

```sql
RETURNING
    id,
    phone_number,
    display_name;
```

ဒါက နောက် Register Lesson နဲ့ ချိတ်ဆက်ပြတာပါ။ အခု `users` Table မှာ လက်တွေ့ Run စရာမလိုသေးဘူး။

---

### 13. တွေ့ရတတ်တဲ့ Mistakes

| ပြဿနာ                             | အကြောင်းရင်း / ဖြေရှင်းနည်း                                                                  |
| --------------------------------- | -------------------------------------------------------------------------------------------- |
| `null value in column "id"`       | Identity မထည့်ရသေးခြင်း။ Column Definition စစ်ပါ                                             |
| Duplicate Primary Key             | Identity Sequence က Existing IDs နောက်ကို မရောက်သေးခြင်း။ Local Migration အဆင့်ကို ပြန်စစ်ပါ |
| Column already an identity column | `ADD GENERATED` ကို ထပ် Run မိခြင်း                                                          |
| Permission denied                 | Admin Connection နဲ့ `authcourse_app` ကို `INSERT` Grant ပေးထားကြောင်း စစ်ပါ                 |
| `IsEnabled` မှားနေခြင်း           | `is_enabled AS "IsEnabled"` Alias စစ်ပါ                                                      |
| Insert အောင်မြင်ပေမယ့် ID မရခြင်း | `RETURNING` နဲ့ `QuerySingleAsync` သုံးထားကြောင်း စစ်ပါ                                      |
| တစ်ခါနှိပ်တိုင်း Row တိုးခြင်း    | POST တစ်ကြိမ်တိုင်း Insert အသစ်လုပ်နေခြင်း                                                   |
| ID တွေ အစဉ်မလိုက်ခြင်း            | Sequence ID တွေမှာ Gaps ရှိနိုင်တယ်။ Row Count အဖြစ် မသုံးပါနဲ့                              |

**Insert လုပ်ပြီး `SELECT MAX(id)` နဲ့ ကိုယ့် ID ကို မရှာပါနဲ့။** အခြား Request က Row ထပ်သိမ်းနေချိန်မှာ အခြားသူ့ ID ကို ရသွားနိုင်တယ်။

`RETURNING id` က ကိုယ့် Statement က ဖန်တီးလိုက်တဲ့ Row ရဲ့ ID ကို ပြန်ပေးတယ်။

နောက်တစ်ချက်—`RETURNING` က Data ပြန်ပေးတဲ့ Clause ပါ။ Explicit Transaction ထဲမှာ သုံးရင် Data အမြဲသိမ်းသွားဖို့ `COMMIT` လုပ်ရဦးမယ်။ ဒီနေ့ Action က Explicit Transaction မဖွင့်ထားလို့ Statement အတွက် ပုံမှန် Autocommit ကို အသုံးပြုနေတယ်။

### 14. ပြီးဆုံးမှု Checklist

- [ ] Docker PostgreSQL `5433` မှာပဲ Table ပြင်ခဲ့တယ်။
- [ ] Existing Demo Rows တွေရဲ့ ID မပြောင်းဘူး။
- [ ] `id` Column က Identity ဖြစ်ပြီ။
- [ ] `authcourse_app` နဲ့ Insert လုပ်နိုင်ပြီ။
- [ ] DTO → Controller အကြမ်း → Database → Controller အပြီးသတ် အစီအစဉ်အတိုင်း ရေးခဲ့တယ်။
- [ ] `POST` က `201 Created`, Body နဲ့ `Location` ပြန်ပေးတယ်။
- [ ] Response ID နဲ့ `GET` လုပ်ရင် Row ပြန်ရတယ်။
- [ ] Empty Name က `400` ပြန်ပြီး Row မတိုးဘူး။
- [ ] `ExecuteAsync` ရဲ့ Row Count နဲ့ `RETURNING` ရဲ့ Row Data ကို ခွဲသိပြီ။
