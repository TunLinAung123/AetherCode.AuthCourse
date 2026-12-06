## Lesson 26 — `DbSession + UnitOfWork` နဲ့ Connection၊ Transaction ကို စီမံခြင်း

လက်ရှိ Repository Method တစ်ခုစီမှာ Connection အသစ်ဖွင့်ထားတယ်။

```csharp
await using var connection =
    await dataSource.OpenConnectionAsync(ct);
```

Method တစ်ခုတည်းအတွက် အဆင်ပြေပေမယ့် နောက် Login Flow မှာ—

- Failed Attempts ပြင်ခြင်း
- Session ဖန်တီးခြင်း
- Refresh Token သိမ်းခြင်း

တို့ကို **Transaction တစ်ခုတည်းအတွင်း** လုပ်ချင်ရင် Shared Connection လိုလာမယ်။

ဒီနေ့ အဲဒီအခြေခံကို တည်ဆောက်မယ်။ Primary Constructor ပုံစံကိုပဲ ဆက်သုံးမယ်။

### 1. Concept — Connection နဲ့ Transaction မတူဘူး

**Connection** က Application နဲ့ Database ဆက်သွယ်ဖို့ အသုံးပြုတယ်။

**Transaction** က Database Operations တွေကို အစုလိုက် အောင်မြင်စေခြင်း၊ ပြန်ဖျက်ခြင်း စီမံတယ်။

ဥပမာ—

```sql
BEGIN;

-- Session ဖန်တီး
-- Refresh Token သိမ်း

COMMIT;
```

တစ်ဝက်မှာ Error ဖြစ်ရင်—

```sql
ROLLBACK;
```

လုပ်ပြီး Transaction ထဲက Changes ကို ပြန်ဖျက်မယ်။

Npgsql မှာ Local Transaction တစ်ခုထဲ ပါဝင်မယ့် Commands တွေက Connection တစ်ခုတည်းကို အသုံးပြုရမယ်။ [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html?utm_source=chatgpt.com)

### 2. တာဝန်တွေကို ဘယ်လိုခွဲမလဲ

| Component          | တာဝန်                                                         |
| ------------------ | ------------------------------------------------------------- |
| `NpgsqlDataSource` | Connection Pool နဲ့ Connection ဖန်တီးခြင်း                    |
| `DbSession`        | လက်ရှိ Scope ရဲ့ Connection နဲ့ Transaction ကို ထိန်းထားခြင်း |
| `UnitOfWork`       | Begin၊ Commit၊ Rollback လုပ်ခြင်း                             |
| Repository         | Shared Connection ပေါ်မှာ SQL Run ခြင်း                       |
| Service            | ဘယ် Operations တွေကို Transaction ထဲ စုမလဲ ဆုံးဖြတ်ခြင်း      |

**Repository က Transaction ကို Begin / Commit မလုပ်ရဘူး။**

Service က UnitOfWork ကိုခေါ်ပြီး လုပ်ဆောင်မှုအစီအစဉ်ကို ထိန်းမယ်။

### 3. လက်ရှိ Create Flow မှာ ဘာလိုချင်သလဲ

Controller က အရင်အတိုင်း—

```csharp
var result =
    await itemService.CreateAsync(request, ct);
```

ခေါ်မယ်။ Controller ပြောင်းစရာမလိုဘူး။

Service ထဲမှာတော့ နောက်ဆုံး—

```csharp
await unitOfWork.BeginTransactionAsync(ct);

try
{
    var item =
        await itemRepository.CreateAsync(
            name,
            request.IsEnabled,
            ct);

    await unitOfWork.CommitAsync(ct);

    return new CreateDemoItemResult.Success(
        ToResponse(item));
}
catch
{
    // Rollback လုပ်ပြီး မူလ Error ပြန်ပစ်မယ်
    throw;
}
```

ပုံစံလိုတယ်။

အခုက Preview ပါ။ Supporting Classes မရှိသေးလို့ Service ကို မပြောင်းသေးပါနဲ့။

> လက်ရှိ Insert တစ်ကြောင်းတည်းက PostgreSQL မှာ Atomic ဖြစ်ပြီးသားပါ။ ဒီနေ့ Explicit Transaction ထည့်ခြင်းက နောက် Lesson ရဲ့ Operations အများကြီးကို စုပြီးလုပ်နိုင်ဖို့ အခြေခံလေ့ကျင့်ခြင်းဖြစ်တယ်။

---

### 4. `DbSession` ရေးမယ်

`Infrastructure/Database/DbSession.cs` ဖန်တီးပါ။

```csharp
using Npgsql;

namespace AuthCourse.Api.Infrastructure.Database;

public sealed class DbSession(
    NpgsqlDataSource dataSource) : IAsyncDisposable
{
    private NpgsqlConnection? connection;
    private bool disposed;

    public NpgsqlTransaction? Transaction
    {
        get;
        internal set;
    }

    public async Task<NpgsqlConnection> GetConnectionAsync(
        CancellationToken ct = default)
    {
        ObjectDisposedException.ThrowIf(disposed, this);

        if (connection is null)
        {
            connection =
                await dataSource.OpenConnectionAsync(ct);
        }

        return connection;
    }

    public async ValueTask DisposeAsync()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;

        try
        {
            if (Transaction is not null)
            {
                await Transaction.DisposeAsync();
            }
        }
        finally
        {
            Transaction = null;

            if (connection is not null)
            {
                await connection.DisposeAsync();
                connection = null;
            }
        }
    }
}
```

#### Connection ကို ပထမဆုံးလိုမှ ဖွင့်တယ်

```csharp
if (connection is null)
{
    connection =
        await dataSource.OpenConnectionAsync(ct);
}
```

ဒီပုံစံကို Lazy Initialization လို့ခေါ်တယ်။

Request ဝင်တာနဲ့ Connection မဖွင့်ဘူး။ Database ကို တကယ်အသုံးပြုမှ ဖွင့်တယ်။

တူညီတဲ့ Session ကို ထပ်ခေါ်ရင် ဖွင့်ထားပြီးသား Connection ကို ပြန်ပေးတယ်။

#### Session က Connection Owner ဖြစ်တယ်

ဒီနေ့ကစပြီး Repository က Session ဆီကရတဲ့ Connection ကို Dispose မလုပ်ရတော့ဘူး။

Session ကပဲ Scope ပြီးဆုံးတဲ့အချိန် Cleanup လုပ်မယ်။

Active Transaction ကို မပြီးဘဲ Dispose လုပ်မိရင် Rollback ဖြစ်နိုင်ပေမယ့် ဒါကို ပုံမှန် Flow အဖြစ် မမှီခိုဘူး။ Service မှာ Explicit Commit / Rollback လုပ်မယ်။

**ဒီ Session ကို Sequential Database Operations အတွက် ရေးထားတာပါ။ တူညီတဲ့ Session ပေါ်မှာ `Task.WhenAll` နဲ့ Queries ပြိုင်မ Run ပါနဲ့။**

---

### 5. UnitOfWork Interface ရေးမယ်

`Infrastructure/Database/IUnitOfWork.cs` ဖန်တီးပါ။

```csharp
namespace AuthCourse.Api.Infrastructure.Database;

public interface IUnitOfWork
{
    Task BeginTransactionAsync(
        CancellationToken ct = default);

    Task CommitAsync(
        CancellationToken ct = default);

    Task RollbackAsync(
        CancellationToken ct = default);
}
```

Interface ကိုကြည့်ရင် SQL Method မပါဘူး။

```csharp
CreateUserAsync(...)
CreateSessionAsync(...)
```

ဆိုတဲ့ Methods တွေက Repository တာဝန်ပဲဖြစ်တယ်။

UnitOfWork က Transaction Boundary ကိုပဲ စီမံမယ်။

### 6. UnitOfWork Implementation ရေးမယ်

`Infrastructure/Database/UnitOfWork.cs` ဖန်တီးပါ။

```csharp
namespace AuthCourse.Api.Infrastructure.Database;

public sealed class UnitOfWork(
    DbSession dbSession) : IUnitOfWork
{
    public async Task BeginTransactionAsync(
        CancellationToken ct = default)
    {
        if (dbSession.Transaction is not null)
        {
            throw new InvalidOperationException(
                "A transaction is already active.");
        }

        var connection =
            await dbSession.GetConnectionAsync(ct);

        dbSession.Transaction =
            await connection.BeginTransactionAsync(ct);
    }

    public async Task CommitAsync(
        CancellationToken ct = default)
    {
        var transaction = dbSession.Transaction
            ?? throw new InvalidOperationException(
                "No active transaction to commit.");

        await transaction.CommitAsync(ct);

        dbSession.Transaction = null;

        await transaction.DisposeAsync();
    }

    public async Task RollbackAsync(
        CancellationToken ct = default)
    {
        var transaction = dbSession.Transaction;

        if (transaction is null)
        {
            return;
        }

        try
        {
            await transaction.RollbackAsync(ct);
        }
        finally
        {
            dbSession.Transaction = null;

            await transaction.DisposeAsync();
        }
    }
}
```

#### Begin နှစ်ခါလုပ်တာကို တားထားတယ်

```csharp
if (dbSession.Transaction is not null)
```

ရှိပြီးသား Transaction ကို ထပ် Begin မလုပ်စေဖို့ပါ။

Service က Begin လုပ်ထားပြီး Repository က ထပ် Begin လုပ်ရင် ပြဿနာတက်မယ်။ ဒါကြောင့် Repository မှာ Transaction Control မထည့်ဖို့ သတ်မှတ်ထားတာ။

#### Commit ပြီးရင် Transaction Reference ရှင်းတယ်

```csharp
await transaction.CommitAsync(ct);

dbSession.Transaction = null;
```

Commit အောင်မြင်ပြီးမှ Session ရဲ့ Active Transaction ကို ရှင်းထားတယ်။

Commit မအောင်မြင်ရင် Exception က Service ဆီ ရောက်မယ်။

#### Rollback မရှိရင် ဘာမှမလုပ်ဘူး

```csharp
if (transaction is null)
{
    return;
}
```

ဒါက Error Cleanup အဆင့်မှာ Rollback ခေါ်ရတာကို ရိုးရှင်းစေတယ်။

---

### 7. Repository ကို Shared Session သုံးအောင်ပြင်မယ်

လက်ရှိ `DemoItemRepository.cs` ကို အောက်က Code နဲ့ အစားထိုးပါ။

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoItemRepository(
    DbSession dbSession) : IDemoItemRepository
{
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

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new { Id = id },
            transaction: dbSession.Transaction,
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

        var connection =
            await dbSession.GetConnectionAsync(ct);

        var command = new CommandDefinition(
            commandText: sql,
            parameters: new
            {
                Name = name,
                IsEnabled = isEnabled
            },
            transaction: dbSession.Transaction,
            cancellationToken: ct);

        return await connection
            .QuerySingleAsync<DemoItem>(command);
    }
}
```

အဓိကပြောင်းတာ နှစ်ခုပါ။

**ပထမ — `await using` မပါတော့ဘူး။**

```csharp
var connection =
    await dbSession.GetConnectionAsync(ct);
```

Connection ကို Repository က မပိုင်လို့ Repository Method ပြီးတာနဲ့ Dispose မလုပ်ဘူး။

**ဒုတိယ — လက်ရှိ Transaction ကို Command ထဲပို့တယ်။**

```csharp
transaction: dbSession.Transaction
```

- Active Transaction ရှိ → အဲဒီ Transaction ထဲ ပါဝင်မယ်။
- `null` ဖြစ် → Explicit Transaction မရှိတဲ့ Statement အဖြစ် Run မယ်။

Npgsql က Connection ပေါ်က Active Transaction ကို Commands တွေအတွက် အသုံးပြုနိုင်ပေမယ့် ဒီ Course မှာ Command ထဲ Transaction ကို Explicit ထည့်ရေးမယ်။ [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html?utm_source=chatgpt.com)

---

### 8. DI Registration ပြင်မယ်

`Program.cs` မှာ—

```csharp
using AuthCourse.Api.Infrastructure.Database;
```

ထည့်ပါ။

ပြီးရင် Registrations ကို ဒီလိုထားပါ။

```csharp
builder.Services.AddScoped<DbSession>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<
    IDemoItemRepository,
    DemoItemRepository>();

builder.Services.AddScoped<
    IDemoItemService,
    DemoItemService>();
```

Existing Registrations ရှိပြီးသားဆို ထပ်မထည့်ဘဲ တစ်ကြိမ်စီပဲ ထားပါ။

Singleton `NpgsqlDataSource` Registration ကိုလည်း ဆက်ထားရမယ်။

| Dependency         | Lifetime  |
| ------------------ | --------- |
| `NpgsqlDataSource` | Singleton |
| `DbSession`        | Scoped    |
| `IUnitOfWork`      | Scoped    |
| Repository         | Scoped    |
| Service            | Scoped    |

တူညီတဲ့ Request Scope အတွင်း UnitOfWork နဲ့ Repository တို့က **တူညီတဲ့ `DbSession` Instance** ကို ရမယ်။

ဒါကြောင့် Service ထဲမှာ—

```csharp
new DbSession(...)
```

နဲ့ ကိုယ်တိုင်မဖန်တီးပါနဲ့။ Shared Session ကွဲသွားမယ်။

DI Container က ဖန်တီးထားတဲ့ Scoped Disposable Service ကို Scope ပြီးဆုံးချိန် Cleanup လုပ်ပေးတယ်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection-guidelines?utm_source=chatgpt.com)

---

### 9. Service ဆီ ပြန်လာမယ်

`DemoItemService.cs` ကို အောက်က Code နဲ့ အစားထိုးပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using AuthCourse.Api.Infrastructure.Database;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoItemService(
    IDemoItemRepository itemRepository,
    IUnitOfWork unitOfWork,
    ILogger<DemoItemService> logger) : IDemoItemService
{
    public async Task<DemoItemResponse?> GetByIdAsync(
        long id,
        CancellationToken ct = default)
    {
        var item =
            await itemRepository.GetByIdAsync(id, ct);

        return item is null
            ? null
            : ToResponse(item);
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

        await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var item =
                await itemRepository.CreateAsync(
                    name,
                    request.IsEnabled,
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

    private async Task RollbackSafelyAsync()
    {
        using var cleanupCts =
            new CancellationTokenSource(
                TimeSpan.FromSeconds(5));

        try
        {
            await unitOfWork.RollbackAsync(
                cleanupCts.Token);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to roll back the demo item transaction.");
        }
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

#### Validation ကို Transaction မဖွင့်ခင် စစ်တယ်

Invalid Request အတွက် Connection နဲ့ Transaction သုံးစရာမလိုဘူး။

```csharp
// Validation first

await unitOfWork.BeginTransactionAsync(ct);
```

#### Success ကို Commit ပြီးမှ ပြန်တယ်

```csharp
await unitOfWork.CommitAsync(ct);

return new CreateDemoItemResult.Success(response);
```

Database သိမ်းခြင်း မပြီးသေးခင် Client ဆီ Success မပြန်စေဖို့ပါ။

#### Rollback မှာ Request Token ကို ဘာကြောင့်မသုံးသလဲ

Request Cancel ဖြစ်ပြီးသားဆို—

```csharp
await unitOfWork.RollbackAsync(ct);
```

က Cleanup မလုပ်နိုင်ဘဲ ချက်ချင်း Cancel ဖြစ်နိုင်တယ်။

ဒါကြောင့် Rollback အတွက် သီးခြား Token နဲ့ အများဆုံး ငါးစက္ကန့်ပေးထားတယ်။

Rollback ကိုယ်တိုင် မအောင်မြင်ရင် Log ရေးပြီး မူလ Error ကို—

```csharp
throw;
```

နဲ့ ဆက်ပြန်ပစ်တယ်။ Rollback Error ကြောင့် မူလ Query Error ပျောက်မသွားစေဖို့ပါ။

**Transaction Failure ဖြစ်ပြီးရင် အဲဒီ Use Case ကို ဆက်မလုပ်ဘူး။ Error ပြန်ပစ်ပြီး Scope Cleanup ကို ဆက်လုပ်စေမယ်။**

---

### 10. Controller က ပြောင်းစရာမလိုဘူး

လက်ရှိ Primary Constructor ကို ဆက်ထားပါ။

```csharp
public sealed class DapperDemoController(
    NpgsqlDataSource dataSource,
    IDemoItemService itemService,
    IWebHostEnvironment environment) : ControllerBase
```

GetById နဲ့ Create က အရင်လို Service ခေါ်နေမယ်။

မရွှေ့ရသေးတဲ့ Demo Actions တွေကတော့ `dataSource` ကို ဆက်သုံးနေသေးတယ်။

**အဲဒီ Actions တွေက `DbSession` Transaction ထဲ အလိုအလျောက် မပါဘူး။** Transaction ထဲ ပေါင်းချင်တဲ့ Operations တွေက Shared Session သုံးတဲ့ Repository Methods ဖြစ်ရမယ်။

### 11. Practical Exercise — Commit အောင်မြင်ခြင်း

`D:\Developer\AuthCourse` မှာ—

```powershell
dotnet build
```

Run ပါ။ ပြီးရင် API Restart လုပ်ပါ။

Scalar ကနေ—

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "UnitOfWork Commit Demo",
  "isEnabled": true
}
```

ပို့ပါ။

မျှော်လင့်ချက်—

- `201 Created`
- Response ID နဲ့ GET ခေါ်ရင် Row ပြန်ရမယ်။
- pgAdmin မှာလည်း Row ရှိရမယ်။

### 12. Practical Exercise — Rollback ကို သက်သေပြမယ်

Local Development မှာပဲ Service ရဲ့ Create Method ထဲ ယာယီ Failure ထည့်မယ်။

ဒီနေရာ—

```csharp
var response = ToResponse(item);

await unitOfWork.CommitAsync(ct);
```

ကြားမှာ အောက်က Code ထည့်ပါ။

```csharp
// Temporary rollback exercise
if (name == "ROLLBACK-DEMO")
{
    throw new InvalidOperationException(
        "Intentional rollback exercise.");
}
```

ပြီးရင် Request ပို့ပါ။

```json
{
  "name": "ROLLBACK-DEMO",
  "isEnabled": true
}
```

ဒီ Request မှာ—

1. Insert Run ပြီးပြီ။
2. Commit မရောက်ခင် Exception ထွက်မယ်။
3. Catch က Rollback လုပ်မယ်။
4. Success Response မရဘူး။

Global Exception Handler မသင်ရသေးလို့ Development Error Response မြင်ရနိုင်တယ်။

pgAdmin မှာ စစ်ပါ။

```sql
SELECT id, name, is_enabled
FROM public.dapper_demo_items
WHERE name = 'ROLLBACK-DEMO';
```

အဲဒီ Name နဲ့ Row မရှိခဲ့ဘူးဆို **သုည Row** ပြန်ရမယ်။

စမ်းပြီးရင် ယာယီ `if` Block ကို ဖယ်ပါ။

> Rollback လုပ်ပေမယ့် Identity Sequence နံပါတ် ပြန်လျော့မသွားနိုင်ဘူး။ နောက် ID မှာ Gap ရှိတာက Rollback မအောင်မြင်ဘူးလို့ မဆိုလိုဘူး။

---

### 13. Production အတွက် သိထားရမယ့် အချက်များ

**Transaction ကို တိုတိုထားမယ်။** နောက် Password Hashing၊ External API Call တွေကို Transaction ထဲ အကြာကြီးထားတာ ရှောင်မယ်။

**Connection တစ်ခုမှာ Operations တွေကို Sequential Run မယ်။**

```csharp
// Shared DbSession နဲ့ ဒီပုံစံ မသုံးရန်
await Task.WhenAll(
    repositoryA.SomeMethodAsync(ct),
    repositoryB.SomeMethodAsync(ct));
```

**Commit Error ဖြစ်တာနဲ့ Rollback အတိအကျဖြစ်ပြီးလို့ မယူဆရဘူး။** Network ပြတ်တဲ့ Timing ပေါ်မူတည်ပြီး Server က Commit ပြီးပေမယ့် Application က Confirmation မရတဲ့ အခြေအနေရှိနိုင်တယ်။ အဲဒီအတွက် Write Request ကို မဆင်မခြင် Automatic Retry မလုပ်သေးဘူး။

### 14. Common Mistakes

| Mistake                                                      | ပြဿနာ / ဖြေရှင်းနည်း                                               |
| ------------------------------------------------------------ | ------------------------------------------------------------------ |
| `DbSession` ကို Singleton Register လုပ်ခြင်း                 | Requests တွေကြား Connection/Transaction ရောနိုင်တယ်။ Scoped သုံးပါ |
| Repository မှာ Shared Connection ကို `await using` လုပ်ခြင်း | နောက် Operation မတိုင်ခင် Connection ပိတ်သွားနိုင်တယ်              |
| Repository က Commit လုပ်ခြင်း                                | Service ရဲ့ Operations အားလုံး မပြီးခင် သိမ်းသွားနိုင်တယ်          |
| `new DbSession(...)` ကို နေရာစုံဖန်တီးခြင်း                  | Shared Session ကွဲသွားတယ်                                          |
| `transaction:` မထည့်ဘဲ မေ့ထားခြင်း                           | Course ပုံစံအတိုင်း Explicit ထည့်ပါ                                |
| Rollback Error နဲ့ မူလ Error ဖုံးသွားခြင်း                   | Cleanup Error ကို Log ရေးပြီး မူလ Error ဆက်ပစ်ပါ                   |
| Transaction Begin လုပ်ပြီး Success ကို အရင်ပြန်ခြင်း         | Commit ပြီးမှ Success ပြန်ပါ                                       |
| Session တစ်ခုတည်းမှာ Queries ပြိုင် Run ခြင်း                | Sequential `await` သုံးပါ                                          |

### 15. ပြီးဆုံးမှု Checklist

- [ ] `DbSession` က Connection ကို ပိုင်ပြီး Cleanup လုပ်တယ်။
- [ ] UnitOfWork က Begin / Commit / Rollback လုပ်တယ်။
- [ ] Repository က Shared Connection နဲ့ Transaction ကို သုံးတယ်။
- [ ] Repository မှာ Begin / Commit မပါဘူး။
- [ ] Service က Transaction Boundary ကို ဆုံးဖြတ်တယ်။
- [ ] DI မှာ Session နဲ့ UnitOfWork ကို Scoped Register လုပ်ထားတယ်။
- [ ] Commit အောင်မြင်တဲ့ Row ကို ပြန်ဖတ်နိုင်တယ်။
- [ ] ယာယီ Failure နဲ့ Rollback ဖြစ်ကြောင်း စမ်းပြီးပြီ။
- [ ] Rollback Exercise Code ကို ပြန်ဖယ်ပြီးပြီ။

**နောက် Lesson 27 မှာ Repository နှစ်ခုရဲ့ Operations တွေကို Transaction တစ်ခုတည်းထဲ ပေါင်းပြီး တစ်ခုမအောင်မြင်ရင် အားလုံး Rollback ဖြစ်ပုံကို လက်တွေ့ရေးမယ်။**
