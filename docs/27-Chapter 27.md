## Lesson 27 — Repository နှစ်ခုကို Transaction တစ်ခုတည်းနဲ့ အသုံးပြုခြင်း

အရင် Lesson မှာ `DbSession + UnitOfWork` တည်ဆောက်ခဲ့တယ်။

ဒီနေ့ **Item တစ်ခုဖန်တီးပြီး အဲဒီလုပ်ဆောင်မှုအတွက် Audit Record တစ်ခု သိမ်းမယ်။**

သတ်မှတ်ချက်က—

> Item နဲ့ Audit Record နှစ်ခုလုံး သိမ်းနိုင်မှ Success ဖြစ်မယ်။ Audit သိမ်းမရရင် Item ပါ Rollback လုပ်မယ်။

လက်ရှိ Controller၊ Request နဲ့ Response ပုံစံကိုပဲ ဆက်အသုံးပြုမယ်။

### 1. Concept — Transaction မရှိရင် ဘာဖြစ်နိုင်သလဲ

ဒီ Operations နှစ်ခုရှိတယ်။

```csharp
await itemRepository.CreateAsync(...);

await auditRepository.CreateAsync(...);
```

တစ်ခုချင်း Autocommit နဲ့ Run ရင်—

| အဆင့်            | Result                     |
| ---------------- | -------------------------- |
| Item Insert      | အောင်မြင်ပြီး သိမ်းသွားတယ် |
| Audit Insert     | Error ဖြစ်တယ်              |
| နောက်ဆုံးအခြေအနေ | Item ရှိပြီး Audit မရှိဘူး |

တူညီတဲ့ Transaction အတွင်းမှာဆို—

| အဆင့်        | Result                                 |
| ------------ | -------------------------------------- |
| Begin        | Transaction စတယ်                       |
| Item Insert  | Transaction အတွင်း ယာယီပြောင်းလဲထားတယ် |
| Audit Insert | Error ဖြစ်တယ်                          |
| Rollback     | Item Insert ပါ ပြန်ဖျက်တယ်             |

ဒါက Transaction ရဲ့ **All-or-nothing** သဘောတရားပါ။ PostgreSQL မှာ Transaction ကို Rollback လုပ်ရင် အဲဒီ Transaction ထဲက Database Changes တွေကို ပယ်ဖျက်ပေးတယ်။ [postgresql.org](https://www.postgresql.org/docs/17/tutorial-transactions.html?utm_source=chatgpt.com)

ဒီ Lab မှာ Audit ကို Item Creation နဲ့ အတူ မဖြစ်မနေသိမ်းရမယ်လို့ သတ်မှတ်ထားတာပါ။ နောက် Security Logging အမျိုးအစားတိုင်းကို ဒီ Transaction ပုံစံတစ်မျိုးတည်းနဲ့ မကိုင်တွယ်ပါဘူး။

### 2. Architecture — ဘာကြောင့် Shared `DbSession` လိုသလဲ

ဒီနေ့ Dependency တွေက—

```mermaid
flowchart TD
    S["DemoItemService"] --> U["UnitOfWork"]
    S --> I["DemoItemRepository"]
    S --> A["DemoAuditRepository"]
    U --> D["Scoped DbSession"]
    I --> D
    A --> D
```

UnitOfWork နဲ့ Repository နှစ်ခုလုံးက **တူညီတဲ့ `DbSession` Instance** ကို ရမယ်။

အဲဒီ Session ထဲမှာ—

- Connection တစ်ခု
- Active Transaction တစ်ခု

ရှိမယ်။

Repository Class နှစ်ခု ဖြစ်နေလို့ Transaction နှစ်ခု ဖြစ်သွားတာမဟုတ်ဘူး။ အသုံးပြုတဲ့ Connection နဲ့ Transaction တူခြင်းက အဓိကပါ။

---

### 3. Controller နဲ့ Service လိုအပ်ချက်ကို အရင်ကြည့်မယ်

Controller က အရင်အတိုင်း—

```csharp
var result =
    await itemService.CreateAsync(request, ct);
```

ပဲ ခေါ်မယ်။

Service ရဲ့ Transaction အတွင်းမှာ ဒီလိုလိုလာမယ်။

```csharp
var item =
    await itemRepository.CreateAsync(
        name,
        request.IsEnabled,
        ct);

await auditRepository.CreateAsync(
    item.Id,
    "ITEM_CREATED",
    ct);
```

ဒါကြောင့် Audit Repository Method တစ်ခုလိုတယ်။

```csharp
CreateAsync(
    long itemId,
    string action,
    CancellationToken ct)
```

အခုက Preview ပါ။ Database နဲ့ Repository ကို အရင်တည်ဆောက်မယ်။

### 4. Audit Table ဖန်တီးမယ်

pgAdmin မှာ **Docker PostgreSQL၊ Port `5433`၊ Database `authcourse`** ကို Admin Account နဲ့ ချိတ်ပါ။

Existing Windows PostgreSQL `5432` ကို မပြင်ပါနဲ့။

အောက်က SQL ကို တစ်ကြိမ် Run ပါ။

```sql
CREATE TABLE public.dapper_demo_audits
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    item_id BIGINT NOT NULL,

    action TEXT NOT NULL,

    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_dapper_demo_audits_item
        FOREIGN KEY (item_id)
        REFERENCES public.dapper_demo_items(id)
        ON DELETE RESTRICT,

    CONSTRAINT ck_dapper_demo_audits_action
        CHECK (action IN ('ITEM_CREATED'))
);

CREATE INDEX ix_dapper_demo_audits_item_id
    ON public.dapper_demo_audits(item_id);

GRANT SELECT, INSERT
ON TABLE public.dapper_demo_audits
TO authcourse_app;
```

Table ရှိပြီးသားဆို `CREATE TABLE` ကို ထပ်မ Run ပါနဲ့။

#### Columns တွေရဲ့ ရည်ရွယ်ချက်

| Column       | အဓိပ္ပါယ်                 |
| ------------ | ------------------------- |
| `id`         | Audit Record ID           |
| `item_id`    | ဘယ် Item အတွက် Audit လဲ   |
| `action`     | ဘာလုပ်ဆောင်မှုလဲ          |
| `created_at` | ဘယ်အချိန်က လုပ်ဆောင်မှုလဲ |

`item_id` က Foreign Key ဖြစ်လို့ မရှိတဲ့ Item ID ကို Audit ထဲ သိမ်းလို့မရဘူး။

`action` ကို အခု Lab အတွက်—

```text
ITEM_CREATED
```

တစ်မျိုးပဲ ခွင့်ပြုထားတယ်။ နောက် Error Exercise မှာ ဒီ Constraint ကို အသုံးပြုမယ်။

API Connection String ကတော့ `authcourse_app` အတိုင်း ဆက်ထားပါ။

---

### 5. Audit Repository Interface ရေးမယ်

`Features/DapperDemo/IDemoAuditRepository.cs` ဖန်တီးပါ။

```csharp
namespace AuthCourse.Api.Features.DapperDemo;

public interface IDemoAuditRepository
{
    Task CreateAsync(
        long itemId,
        string action,
        CancellationToken ct = default);
}
```

Audit Record ကို လက်ရှိ API Response မှာ ပြန်ပေးဖို့မလိုလို့ ဒီ Method က Object မပြန်ဘူး။

Method အောင်မြင်စွာပြီးဆုံးရင် Insert အောင်မြင်တယ်။ SQL Error ရှိရင် Exception ထွက်မယ်။

### 6. Audit Repository Implementation ရေးမယ်

`Features/DapperDemo/DemoAuditRepository.cs` ဖန်တီးပါ။

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoAuditRepository(
    DbSession dbSession) : IDemoAuditRepository
{
    public async Task CreateAsync(
        long itemId,
        string action,
        CancellationToken ct = default)
    {
        const string sql = """
            INSERT INTO public.dapper_demo_audits (
                item_id,
                action
            )
            VALUES (
                @ItemId,
                @Action
            );
            """;

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new
            {
                ItemId = itemId,
                Action = action
            },
            transaction: dbSession.Transaction,
            cancellationToken: ct);

        await connection.ExecuteAsync(command);
    }
}
```

ဒီမှာ အရေးကြီးတဲ့ Code က—

```csharp
var connection =
    await dbSession.GetConnectionAsync(ct);
```

နဲ့—

```csharp
transaction: dbSession.Transaction
```

ပါ။

`DemoItemRepository` ကလည်း အဲဒီ Session ကိုပဲ သုံးနေတယ်။

Audit Repository ထဲမှာ—

```csharp
BeginTransactionAsync(...)
CommitAsync(...)
RollbackAsync(...)
```

တစ်ခုမှ မပါဘူး။

Connection ကိုလည်း Repository က Dispose မလုပ်ဘူး။ `DbSession` က ပိုင်လို့ပါ။

### 7. DI Register လုပ်မယ်

`Program.cs` မှာ ထည့်ပါ။

```csharp
builder.Services.AddScoped<
    IDemoAuditRepository,
    DemoAuditRepository>();
```

အခု Database Flow အတွက် Registrations တွေက—

```csharp
builder.Services.AddScoped<DbSession>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<
    IDemoItemRepository,
    DemoItemRepository>();

builder.Services.AddScoped<
    IDemoAuditRepository,
    DemoAuditRepository>();

builder.Services.AddScoped<
    IDemoItemService,
    DemoItemService>();
```

ရှိပြီးသား Registration တွေကို ထပ်မထည့်ပါနဲ့။ အသစ်လိုတာ Audit Repository Registration တစ်ခုပဲ။

---

### 8. Service ဆီ ပြန်လာမယ်

`DemoItemService` ရဲ့ Primary Constructor မှာ Audit Repository ထည့်ပါ။

```csharp
public sealed class DemoItemService(
    IDemoItemRepository itemRepository,
    IDemoAuditRepository auditRepository,
    IUnitOfWork unitOfWork,
    ILogger<DemoItemService> logger) : IDemoItemService
```

ပြီးရင် `CreateAsync` Method ကို အောက်က Code နဲ့ အစားထိုးပါ။

```csharp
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

        return new CreateDemoItemResult.Success(response);
    }
    catch
    {
        await RollbackSafelyAsync();
        throw;
    }
}
```

လက်ရှိ—

```csharp
GetByIdAsync(...)
ToResponse(...)
RollbackSafelyAsync(...)
```

Methods တွေကို အရင်အတိုင်း ဆက်ထားပါ။

Lesson 26 က `ROLLBACK-DEMO` ယာယီ Error Code ရှိနေသေးရင် ဖယ်ထားပါ။

#### အစီအစဉ်ကို ဖတ်ကြည့်မယ်

```csharp
await unitOfWork.BeginTransactionAsync(ct);
```

Transaction စမယ်။

```csharp
var item =
    await itemRepository.CreateAsync(...);
```

Item Insert လုပ်ပြီး Generated ID ယူမယ်။

```csharp
await auditRepository.CreateAsync(
    item.Id,
    "ITEM_CREATED",
    ct);
```

အဲဒီ ID ကို သုံးပြီး Audit Insert လုပ်မယ်။

**Item ကို Commit မလုပ်ရသေးပေမယ့် တူညီတဲ့ Transaction ထဲက Audit Insert က အဲဒီ Item ကို အသုံးပြုနိုင်တယ်။**

```csharp
await unitOfWork.CommitAsync(ct);
```

နှစ်ခုလုံး အောင်မြင်မှ အတူသိမ်းမယ်။

### 9. Controller ကို စစ်မယ်

Controller က အရင်အတိုင်း Service ခေါ်နေမယ်။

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

ဒီနေ့ Controller မှာ Audit Repository ကို Inject မလုပ်ရဘူး။

**Item ဖန်တီးတဲ့ Use Case မှာ Audit ပါသိမ်းရမယ်ဆိုတဲ့ ဆုံးဖြတ်ချက်ကို Service က တာဝန်ယူထားတယ်။**

---

### 10. Practical Exercise A — နှစ်ခုလုံး Commit ဖြစ်ခြင်း

Project Folder မှာ—

```powershell
dotnet build
```

Run ပြီး API Restart လုပ်ပါ။

Scalar ကနေ—

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "Multi Repository Success",
  "isEnabled": true
}
```

ပို့ပါ။

မျှော်လင့်ချက်—

```http
201 Created
```

Response ID ကို မှတ်ထားပါ။

ဥပမာ ID `12` ရရင် pgAdmin မှာ—

```sql
SELECT id, name, is_enabled
FROM public.dapper_demo_items
WHERE id = 12;
```

ပြီးရင်—

```sql
SELECT id, item_id, action, created_at
FROM public.dapper_demo_audits
WHERE item_id = 12;
```

စစ်ပါ။

**Item တစ်ခုနဲ့ `ITEM_CREATED` Audit တစ်ခု ရှိရမယ်။** `12` နေရာမှာ ကိုယ်တကယ်ရတဲ့ ID ကို သုံးပါ။

### 11. Practical Exercise B — ဒုတိယ Repository မှာ Error ဖန်တီးမယ်

ဒီတစ်ခါ C# မှာ ကိုယ်တိုင် Exception ပစ်တာမဟုတ်ဘဲ Audit Insert ကို Database Constraint နဲ့ Reject လုပ်စေမယ်။

Service ထဲက Audit Call ကို ယာယီ ဒီလိုပြောင်းပါ။

```csharp
// Temporary: Local rollback exercise only
var auditAction = name == "AUDIT-FAIL-DEMO"
    ? "INVALID_ACTION"
    : "ITEM_CREATED";

await auditRepository.CreateAsync(
    item.Id,
    auditAction,
    ct);
```

ပုံမှန် Audit Call နေရာမှာ **အစားထိုးတာ** ပါ။ နှစ်ခါမခေါ်ပါနဲ့။

ပြီးရင်—

```json
{
  "name": "AUDIT-FAIL-DEMO",
  "isEnabled": true
}
```

ပို့ပါ။

ဖြစ်မယ့် အစီအစဉ်—

1. Item Insert အောင်မြင်တယ်။
2. Generated Item ID ပြန်ရတယ်။
3. Audit Insert မှာ `INVALID_ACTION` ပို့တယ်။
4. Database Check Constraint က Reject လုပ်တယ်။
5. Exception က Service ဆီရောက်တယ်။
6. Catch က Transaction ကို Rollback လုပ်တယ်။
7. Item Insert ပါ ပယ်ဖျက်သွားတယ်။

မျှော်လင့်ရမယ့် Database Error က Check Violation ဖြစ်ပြီး SQLSTATE က—

```text
23514
```

ဖြစ်မယ်။ ဒါက လက်တွေ့ဖန်တီးထားတဲ့ Server-side Error ဖြစ်လို့ `400` ပြောင်းမပေးဘူး။

#### Database မှာ စစ်မယ်

အရင်က အဲဒီ Name နဲ့ Row မရှိကြောင်း စစ်ထားပြီးနောက်—

```sql
SELECT id, name, is_enabled
FROM public.dapper_demo_items
WHERE name = 'AUDIT-FAIL-DEMO';
```

Run ပါ။

မျှော်လင့်ချက်က **သုည Row** ဖြစ်တယ်။

Audit Table မှာလည်း—

```sql
SELECT id, item_id, action
FROM public.dapper_demo_audits
WHERE action = 'INVALID_ACTION';
```

သုည Row ဖြစ်ရမယ်။

**ပထမ Insert က ID ပြန်ပေးပြီးသားဖြစ်တာနဲ့ အပြီးသိမ်းပြီးပြီလို့ မဆိုလိုဘူး။ Commit မပြီးသေးရင် Rollback လုပ်နိုင်တယ်။**

### 12. Exercise ပြီးရင် Final Code ပြန်ထားပါ

ယာယီ `auditAction` Logic ကို ဖယ်ပြီး—

```csharp
await auditRepository.CreateAsync(
    item.Id,
    "ITEM_CREATED",
    ct);
```

ပုံစံပြန်ထားပါ။

ပြီးရင် Request အသစ်တစ်ခု ပို့ပြီး Success Flow ပြန်စစ်ပါ။

```json
{
  "name": "Multi Repository Final Check",
  "isEnabled": true
}
```

ဒီတစ်ခါ Item နဲ့ Audit နှစ်ခုလုံး ရှိရမယ်။

---

### 13. Debugger နဲ့ Shared Session ကို ကြည့်မယ်

Breakpoints သုံးနေရာထားပါ။

1. `UnitOfWork.BeginTransactionAsync`
2. `DemoItemRepository.CreateAsync`
3. `DemoAuditRepository.CreateAsync`

ကြည့်ရမယ့်အချက်တွေက—

- Repository နှစ်ခုလုံးရဲ့ `dbSession.Transaction` က `null` မဟုတ်ဘူး။
- နှစ်ခုလုံးက Session ထဲက Connection ကိုပဲ ရတယ်။
- Audit Insert မပြီးခင် Commit မရောက်သေးဘူး။
- Error Case မှာ Commit မရောက်ဘဲ Rollback ကို သွားတယ်။

ဒီ Flow ကို Sequential `await` နဲ့ပဲ လုပ်ပါ။

```csharp
var item = await itemRepository.CreateAsync(...);

await auditRepository.CreateAsync(item.Id, ...);
```

Audit က Item ID လိုသလို Shared Connection ကိုလည်း သုံးနေတာကြောင့် Queries တွေကို Parallel မလုပ်ရဘူး။

### 14. AuthCourse နဲ့ ဘယ်လိုဆက်စပ်မလဲ

နောက် Login မှာ—

```csharp
// Concept preview
var sessionId =
    await userSessionRepository.CreateAsync(...);

await refreshTokenRepository.CreateAsync(
    sessionId,
    ...);
```

ဆိုတဲ့ Repository နှစ်ခုကို Transaction တစ်ခုတည်းထဲ စုမယ်။

Refresh Token သိမ်းမရရင် Session တစ်ခုတည်း ကျန်မနေစေချင်ဘူး။

ဒီနေ့ Lab က အဲဒီ Flow ကို နားလည်ဖို့ Demo Tables နဲ့ အရင်လေ့ကျင့်ထားတာပါ။

Transaction က တူညီတဲ့ Database Changes တွေကို စုပေးတာဖြစ်တယ်။ Email ပို့ပြီးသား၊ External API Call လုပ်ပြီးသားတို့ကို Database Rollback နဲ့ ပြန်ဖျက်လို့ မရဘူး။ အဲဒီလို Side Effects တွေကို နောက် သက်ဆိုင်ရာ Flow မှာ သီးခြားစီမံမယ်။

### 15. Common Mistakes

| Mistake                                                 | ဖြစ်နိုင်တဲ့ပြဿနာ                                                             |
| ------------------------------------------------------- | ----------------------------------------------------------------------------- |
| Audit Repository က Connection အသစ်ဖွင့်ခြင်း            | Shared Transaction ထဲ မပါနိုင်ဘူး                                             |
| Item Repository က Commit လုပ်ခြင်း                      | Audit မအောင်မြင်ခင် Item သိမ်းသွားနိုင်တယ်                                    |
| Repository တစ်ခုစီ `new DbSession(...)` လုပ်ခြင်း       | Connection နဲ့ Transaction ကွဲသွားတယ်                                         |
| Audit Exception ကို Catch လုပ်ပြီး Success ဆက်ပြန်ခြင်း | ဒီ Lab ရဲ့ All-or-nothing Rule ပျက်တယ်                                        |
| Database Error ပြီးနောက် Query ဆက် Run ခြင်း            | Transaction က Aborted State ဖြစ်နေနိုင်တယ်။ Rollback လုပ်ပြီး Error ပြန်ပစ်ပါ |
| Audit ထဲ Password / Token ထည့်သိမ်းခြင်း                | Sensitive Data ပေါက်ကြားနိုင်တယ်                                              |
| ယာယီ Failure Code မဖယ်ခြင်း                             | Normal Flow မှာ ရည်ရွယ်ချက်မရှိတဲ့ Failure ကျန်မယ်                            |
| Rollback ဖြစ်ပြီး ID Gap မြင်လို့ Error ထင်ခြင်း        | Identity Sequence နံပါတ်တွေ Gap ရှိနိုင်တယ်                                   |

### 16. ပြီးဆုံးမှု Checklist

- [ ] Audit Table နဲ့ App Role Permissions ရှိပြီ။
- [ ] Audit Repository က Shared `DbSession` ကို သုံးတယ်။
- [ ] Service က Repository နှစ်ခုလုံးကို ခေါ်တယ်။
- [ ] Begin နဲ့ Commit က Service Flow အပြင်ဘက် Boundary မှာရှိတယ်။
- [ ] Success Case မှာ Item နဲ့ Audit နှစ်ခုလုံး သိမ်းတယ်။
- [ ] Audit Constraint Failure မှာ Item ပါ Rollback ဖြစ်တယ်။
- [ ] ယာယီ Failure Code ကို ပြန်ဖယ်ပြီးပြီ။
- [ ] Repository တွေက Transaction ကို ကိုယ်တိုင်မဆုံးဖြတ်ဘူး။

**နောက် `next` မှာ Curriculum ထဲ သတ်မှတ်ထားတဲ့ Git Lab 02 — Daily Team Workflow ကို ဆက်မယ်။ Chapter 27 အထိ ရေးထားတဲ့ AuthCourse Project ကိုပဲ အသုံးပြုမယ်။**
