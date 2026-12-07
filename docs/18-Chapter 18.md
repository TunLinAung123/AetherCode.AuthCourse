## သင်ခန်းစာ ၁၈ — ADO.NET၊ Npgsql နဲ့ Dapper တို့ရဲ့ တာဝန်

အရင် Docker Lab မှာ PostgreSQL ကို `127.0.0.1:5433` ကနေ ချိတ်နိုင်အောင် ပြင်ဆင်ခဲ့ပြီ။

အခု **C# Code က PostgreSQL ဆီ SQL ပို့ပြီး Result ယူတဲ့အခါ ADO.NET၊ Npgsql နဲ့ Dapper က ဘာလုပ်ပေးသလဲ** လေ့လာမယ်။

ဒီအခန်းက နည်းပညာသုံးခုရဲ့ တာဝန်ကို ခွဲနားလည်ဖို့ပါ။ Project ရဲ့ Connection Setup ကို သင်ခန်းစာ ၁၉ မှာ လက်တွေ့ရေးမယ်။

### ၁။ Concept — SQL သိတာနဲ့ C# က Database ချိတ်လို့ရပြီလား

ဒီ SQL ကို ရေးတတ်ပြီ—

```sql
SELECT id, display_name
FROM public.users
WHERE id = 15;
```

ဒါပေမယ့် C# Program မှာ ဒီအလုပ်တွေ လိုသေးတယ်—

1. PostgreSQL Server ဆီ Connection ရယူမယ်။
2. SQL နဲ့ Parameter Values ပို့မယ်။
3. Database အဖြေကို စောင့်မယ်။
4. Result Rows ကို ဖတ်မယ်။
5. C# Objects အဖြစ် ပြောင်းမယ်။
6. Connection ကို ပြန်လွှတ်မယ်။

ဒီအဆင့်တွေမှာ ADO.NET၊ Npgsql နဲ့ Dapper တို့ ပါဝင်တယ်။

### ၂။ တာဝန်သုံးခုကို အရင်ခွဲမယ်

| နည်းပညာ     | အဓိကတာဝန်                                                                 |
| ----------- | ------------------------------------------------------------------------- |
| **ADO.NET** | .NET Data Access အတွက် Types နဲ့ ပုံစံများ                                |
| **Npgsql**  | PostgreSQL နဲ့ ဆက်သွယ်နိုင်တဲ့ .NET Database Provider                     |
| **Dapper**  | Connection ပေါ်က SQL Execution နဲ့ Object Mapping ကို လွယ်ကူစေတဲ့ Library |

**Dapper က Npgsql အစားထိုး မဟုတ်ပါဘူး။** ကျွန်တော်တို့က Dapper ကို Npgsql Connection ပေါ်မှာ အသုံးပြုမယ်။

### ၃။ Architecture — အလုပ်လုပ်ပုံ

ကျွန်တော်တို့ Data Access Flow က—

1. Repository က SQL နဲ့ Parameters ပြင်ဆင်တယ်။
2. Dapper Method ကို Npgsql Connection ပေါ် ခေါ်တယ်။
3. Npgsql က PostgreSQL နဲ့ ဆက်သွယ်တယ်။
4. PostgreSQL က SQL အလုပ်လုပ်ပြီး Rows ပြန်ပေးတယ်။
5. Npgsql က Result ကို ဖတ်နိုင်အောင် ပေးတယ်။
6. Dapper က Rows ကို C# Objects အဖြစ် Map လုပ်တယ်။

ADO.NET က ဒီ Flow ကြားမှာ သီးခြား Server တစ်ခုလို ရှိနေတာ မဟုတ်ပါဘူး။ Npgsql က အကောင်အထည်ဖော်ထားတဲ့ .NET Data Access Abstractions တွေ ဖြစ်တယ်။

### ၄။ ADO.NET မှာ ဘာတွေပါလဲ

အဓိက Types တွေ—

| Type            | တာဝန်                            |
| --------------- | -------------------------------- |
| `DbConnection`  | Database Connection              |
| `DbCommand`     | အလုပ်လုပ်မယ့် SQL Command        |
| `DbParameter`   | SQL Parameter                    |
| `DbDataReader`  | Result Rows ကို ဖတ်ခြင်း         |
| `DbTransaction` | Transaction ကို ကိုယ်စားပြုခြင်း |

Npgsql မှာ အဲဒီပုံစံတွေကို PostgreSQL အတွက် Implement လုပ်ထားတယ်—

| အခြေခံ Type     | Npgsql Type         |
| --------------- | ------------------- |
| `DbConnection`  | `NpgsqlConnection`  |
| `DbCommand`     | `NpgsqlCommand`     |
| `DbParameter`   | `NpgsqlParameter`   |
| `DbDataReader`  | `NpgsqlDataReader`  |
| `DbTransaction` | `NpgsqlTransaction` |

ဒါကြောင့် Npgsql ကို တိုက်ရိုက်သုံးပြီး Dapper မပါဘဲ SQL လုပ်လို့ရတယ်။

### ၅။ Npgsql က ဘာလုပ်ပေးသလဲ

Npgsql က—

- PostgreSQL Server နဲ့ Connection ဖွင့်ခြင်း
- Authentication လုပ်ခြင်း
- SQL Commands နဲ့ Parameters ပို့ခြင်း
- PostgreSQL Types နဲ့ .NET Types ကြား ပြောင်းလဲခြင်း
- Results နဲ့ Database Errors လက်ခံခြင်း
- Connection Pooling စီမံခြင်း

တို့ကို လုပ်ပေးတယ်။

**ဒီမှာ Database Authentication ဆိုတာ `authcourse_admin` လို PostgreSQL Role နဲ့ ချိတ်တာပါ။** App User ရဲ့ Phone / Password Login နဲ့ မတူပါဘူး။

| Authentication                      | စစ်ပေးသူ                   |
| ----------------------------------- | -------------------------- |
| API → PostgreSQL Role Login         | PostgreSQL                 |
| Flutter / React → App Account Login | ကျွန်တော်တို့ Auth Service |

### ၆။ `NpgsqlDataSource` က ဘာလဲ

`NpgsqlDataSource` က Database Connections ရယူဖို့ Entry Point ပါ။

ပုံမှန်အားဖြင့် App တစ်ခုမှာ သင့်တော်တဲ့ Configuration နဲ့ Data Source တစ်ခုဖန်တီးပြီး ပြန်သုံးမယ်။ Data Source က Thread-safe ဖြစ်ပြီး ပုံမှန်အားဖြင့် Connection Pool တစ်ခုနဲ့ ဆက်နွယ်တယ်။ [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html?utm_source=chatgpt.com)

```csharp
await using var connection =
    await dataSource.OpenConnectionAsync(ct);
```

ဒီ Code က Data Source ဆီက Open Connection တစ်ခု ရယူတာပါ။

**Data Source တစ်ခုကို Share လုပ်တာနဲ့ Open Connection တစ်ခုတည်းကို Requests အားလုံး Share လုပ်တာ မတူပါဘူး။**

| Object             | Course မှာ အသုံးပြုမယ့်ပုံစံ                                 |
| ------------------ | ------------------------------------------------------------ |
| `NpgsqlDataSource` | App အတွက် ပြန်သုံး                                           |
| `NpgsqlConnection` | Database Operation / Transaction အတွက် ရယူပြီး ပြန်လွှတ်     |
| `DbSession`        | နောက်ပိုင်း Request အတွင်း Connection / Transaction ကို စီမံ |

Connection Pooling ကို နောက်အခန်းမှာ အသေးစိတ်သင်မယ်။

### ၇။ Example — C# Object တစ်ခု သတ်မှတ်မယ်

User အချက်အလက်အနည်းငယ် ယူမယ့် Model—

```csharp
public sealed class UserSummary
{
    public long Id { get; set; }

    public string DisplayName { get; set; } = "";
}
```

Query Result—

| Id  | DisplayName |
| --- | ----------- |
| 15  | Aung        |

ကို ဒီလို Object အဖြစ် လိုချင်တယ်—

```csharp
new UserSummary
{
    Id = 15,
    DisplayName = "Aung"
};
```

ဒီ Row → Object ပြောင်းခြင်းကို **Mapping** လို့ ခေါ်တယ်။

### ၈။ Npgsql တိုက်ရိုက်သုံးတဲ့ပုံစံ

အောက်က Code က **နှိုင်းယှဉ်လေ့လာဖို့ Method ဥပမာ** ပါ။ Project ထဲ Connection Setup မလုပ်ရသေးလို့ အခုတစ်ခါတည်း ထည့် Run ဖို့ မလိုသေးပါဘူး။

```csharp
using Npgsql;

public static async Task<UserSummary?> ReadWithNpgsqlAsync(
    NpgsqlDataSource dataSource,
    long id,
    CancellationToken ct)
{
    await using var connection =
        await dataSource.OpenConnectionAsync(ct);

    const string sql = """
        SELECT id, display_name
        FROM public.users
        WHERE id = $1;
        """;

    await using var command =
        new NpgsqlCommand(sql, connection);

    command.Parameters.AddWithValue(id);

    await using var reader =
        await command.ExecuteReaderAsync(ct);

    if (!await reader.ReadAsync(ct))
    {
        return null;
    }

    return new UserSummary
    {
        Id = reader.GetInt64(0),
        DisplayName = reader.GetString(1)
    };
}
```

အဓိကလုပ်ထားတာ—

1. Connection ရယူတယ်။
2. Command ဖန်တီးတယ်။
3. Parameter ထည့်တယ်။
4. Query Run တယ်။
5. Row ရှိမရှိစစ်တယ်။
6. Column Values ကိုဖတ်ပြီး Object ဖန်တီးတယ်။

ဒီမှာ—

```csharp
reader.GetInt64(0)
```

က Result ရဲ့ ပထမ Column ကို ဖတ်တာပါ။

```csharp
reader.GetString(1)
```

က ဒုတိယ Column ကို ဖတ်တာပါ။

**ကိုယ်တိုင် Column ဖတ်ပြီး Object ဖြည့်နေရတာ** ကို သတိထားပါ။

### ၉။ Dapper သုံးတဲ့ပုံစံ

တူညီတဲ့အလုပ်ကို Dapper နဲ့—

```csharp
using Dapper;
using Npgsql;

public static async Task<UserSummary?> ReadWithDapperAsync(
    NpgsqlDataSource dataSource,
    long id,
    CancellationToken ct)
{
    await using var connection =
        await dataSource.OpenConnectionAsync(ct);

    const string sql = """
        SELECT
            id AS "Id",
            display_name AS "DisplayName"
        FROM public.users
        WHERE id = @Id;
        """;

    var command = new CommandDefinition(
        commandText: sql,
        parameters: new { Id = id },
        cancellationToken: ct);

    return await connection
        .QuerySingleOrDefaultAsync<UserSummary>(command);
}
```

ဒီ Code မှာ Dapper က—

- Parameters ကို Command ဆီ ချိတ်ပေးတယ်။
- Query Result ကို ဖတ်တယ်။
- `UserSummary` Object အဖြစ် Map လုပ်ပေးတယ်။

Dapper က ADO.NET Connections ပေါ် Extension Methods ပေးတဲ့ Micro-ORM ဖြစ်ပါတယ်။ [GitHub](https://github.com/DapperLib/Dapper/blob/main/docs/readme.md?utm_source=chatgpt.com)

**Npgsql Connection ကတော့ ဆက်လိုနေတုန်းပါ။**

### ၁၀။ SQL Alias ဘာကြောင့်ရေးထားသလဲ

Database Column က—

```text
display_name
```

C# Property က—

```text
DisplayName
```

ဖြစ်တယ်။

ဒီအခန်းမှာ Mapping မြင်သာအောင်—

```sql
display_name AS "DisplayName"
```

လို့ ရေးထားတယ်။

နောက် Mapping အခန်းမှာ Course Project အတွက်—

```csharp
DefaultTypeMap.MatchNamesWithUnderscores = true;
```

ကို Configure လုပ်ပုံနဲ့ Explicit Aliases သုံးပုံကို ခွဲသင်မယ်။

**Database Column နဲ့ Property မကိုက်ရင် Data မှန်မှန်မဝင်နိုင်တာ** ကို အခုအတွက် မှတ်ထားပါ။

### ၁၁။ `CommandDefinition` ဘာကြောင့်သုံးတာလဲ

```csharp
var command = new CommandDefinition(
    commandText: sql,
    parameters: new { Id = id },
    cancellationToken: ct);
```

ဒီ Object ထဲမှာ—

| အချက်               | တာဝန်                 |
| ------------------- | --------------------- |
| `commandText`       | SQL                   |
| `parameters`        | SQL ထဲသုံးမယ့် Values |
| `cancellationToken` | Cancellation Signal   |

နောက်ပိုင်း Transaction နဲ့ Command Timeout ကိုပါ သတ်မှတ်နိုင်တယ်။

ဒီအခန်းမှာ `CancellationToken` ကို Database Operation အထိ ဆက်ပို့ဖို့ သုံးထားတာပါ။

### ၁၂။ Dapper Method တွေကို အကြမ်းသိထားမယ်

| Method                           | Result                                           |
| -------------------------------- | ------------------------------------------------ |
| `QueryAsync<T>()`                | Rows အများကြီး                                   |
| `QuerySingleOrDefaultAsync<T>()` | Zero သို့မဟုတ် တစ် Row၊ တစ်ခုထက်ပိုရင် Error     |
| `QuerySingleAsync<T>()`          | တစ် Row တိတိ၊ မရှိလည်း Error၊ ပိုလည်း Error      |
| `ExecuteAsync()`                 | ပုံမှန် Non-query Command ရဲ့ Affected Row Count |
| `ExecuteScalarAsync<T>()`        | ပထမ Row ရဲ့ ပထမ Column Value                     |

ဥပမာ Login မှာ Unique Phone နဲ့ User ရှာမယ်ဆို—

```csharp
QuerySingleOrDefaultAsync<User>()
```

က “မရှိနိုင်၊ ရှိရင် တစ်ယောက်ပဲ” ဆိုတဲ့ ရည်ရွယ်ချက်နဲ့ ကိုက်တယ်။

`INSERT ... RETURNING id` လို ID ပြန်လိုရင်တော့ Row / Scalar Result ရယူတဲ့ Method သုံးမယ်။ `ExecuteAsync()` ရဲ့ Return Value ကို Generated ID လို့ မယူဆပါနဲ့။

အသေးစိတ်ကို သင်ခန်းစာ ၂၀ မှာ ဆက်ရေးမယ်။

### ၁၃။ Dapper က ဘာတွေ မလုပ်ပေးသလဲ

| အရာ                          | ကိုယ်စီမံရမယ့်အပိုင်း               |
| ---------------------------- | ----------------------------------- |
| SQL ရေးခြင်း                 | Query ကို ကိုယ်ရေးမယ်               |
| Database Schema / Migrations | SQL Scripts နဲ့ စီမံမယ်             |
| Change Tracking              | Object ပြင်ရုံနဲ့ Database မပြောင်း |
| Business Rules               | Service မှာ ရေးမယ်                  |
| Authorization                | API Auth Layer မှာ စစ်မယ်           |
| Transaction Boundary         | Unit of Work နဲ့ စီမံမယ်            |
| Input Validation             | Validators နဲ့ စစ်မယ်               |

ဥပမာ—

```csharp
user.DisplayName = "New Name";
```

ရေးလိုက်တာနဲ့ Dapper က Database ကို အလိုအလျောက် UPDATE မလုပ်ပါဘူး။

```sql
UPDATE public.users
SET display_name = @DisplayName
WHERE id = @Id;
```

လို Query သီးခြား Run ရမယ်။

### ၁၄။ SQL Injection ကို Dapper က အလိုအလျောက်တားသလား

Dapper သုံးထားရုံနဲ့ မလုံလောက်ပါဘူး။ **Parameters ကို မှန်ကန်စွာသုံးရမယ်။**

မသင့်တော်တဲ့ပုံစံ—

```csharp
var sql = $"""
    SELECT id
    FROM public.users
    WHERE phone_number = '{phoneNumber}';
    """;
```

User Input ကို SQL စာသားထဲ တိုက်ရိုက်ပေါင်းထားတယ်။

သုံးမယ့်ပုံစံ—

```csharp
const string sql = """
    SELECT id
    FROM public.users
    WHERE phone_number = @PhoneNumber;
    """;
```

```csharp
new { PhoneNumber = phoneNumber }
```

နဲ့ Value သီးခြားပေးမယ်။

Parameters က Values အတွက်ဖြစ်တယ်။ Table Name၊ Column Name နဲ့ Sort Direction လို SQL Structure တွေကို ပုံမှန် Value Parameter နဲ့ အစားထိုးလို့ မရပါဘူး။ အဲဒီအကြောင်းကို SQL Injection အခန်းမှာ ဆက်သင်မယ်။

### ၁၅။ `await using` ရဲ့ တာဝန်

```csharp
await using var connection =
    await dataSource.OpenConnectionAsync(ct);
```

Method Scope ပြီးတဲ့အခါ Connection ကို Async Dispose လုပ်ပေးတယ်။

Pooling ဖွင့်ထားတဲ့ ပုံမှန်အခြေအနေမှာ Dispose လုပ်တာက အသုံးပြုပြီး Connection ကို Pool ဆီ ပြန်ပေးစေတယ်။ Request တိုင်း Physical Connection အစကနေ ပြန်ဖွင့်ရမယ်လို့ မဆိုလိုပါဘူး။

ဒါပေမယ့် **နောက် `DbSession` က ပိုင်ထားတဲ့ Shared Connection ကို Repository တစ်ခုစီက Dispose မလုပ်ရပါဘူး။**

ဒီအခန်းက Methods တွေမှာတော့ Connection ကို Method က ရယူပြီး ကိုယ်တိုင် Lifetime စီမံထားလို့ `await using` သုံးထားတာပါ။

### ၁၆။ နောက် Project မှာ ဘယ်လိုဆက်သွားမလဲ

နောက်အခန်းမှာ Code ကို အောက်ပါအစီအစဉ်အတိုင်း တစ်ဆင့်ချင်း ရေးသားမယ်—

1. သင်ခန်းစာ ၁၉ မှာ Configuration နဲ့ `NpgsqlDataSource` Register လုပ်မယ်။
2. Database Connectivity စမ်းတဲ့ Controller Action အသေးတစ်ခု စရေးမယ်။
3. လိုအပ်တဲ့ Data Access Code ကို ဆက်ဖြည့်မယ်။
4. နောက် Query Methods၊ Mapping နဲ့ Repositories ကို တဖြည်းဖြည်း ခွဲမယ်။
5. Login အခန်းရောက်မှ Request → Controller → Service → Repository အစဉ်နဲ့ ရေးမယ်။

Database ချိတ်တဲ့အခါ ဒီ Lab မှာအသုံးပြုခဲ့တဲ့ Docker Admin Role ကို API အတွက် တိုက်ရိုက်မသုံးဘဲ **Application Role နဲ့ လိုအပ်တဲ့ Permissions** ကို ပြင်ဆင်မယ်။

### ၁၇။ Practical Exercise

ဒီအခန်းမှာ Project Code မပြင်သေးဘဲ အောက်ကအချက်တွေကို ခွဲကြည့်ပါ။

**လေ့ကျင့်ခန်း ၁**

ဘယ်နည်းပညာရဲ့ အဓိကတာဝန်လဲ။

1. PostgreSQL Network Protocol နဲ့ ဆက်သွယ်ခြင်း။
2. Row ကို `UserSummary` Object အဖြစ် Map လုပ်ခြင်း။
3. `DbConnection` နဲ့ `DbCommand` လို Abstractions ပေးခြင်း။

**လေ့ကျင့်ခန်း ၂**

Dapper ကို ဖယ်ပြီး Npgsql နဲ့ပဲ Query Run လို့ရသလား။

**လေ့ကျင့်ခန်း ၃**

Npgsql Connection ကို သုံးနေတဲ့ Project မှာ Dapper ထည့်လိုက်ရင် Npgsql ကို ဖယ်လို့ရသလား။

**လေ့ကျင့်ခန်း ၄**

ဒီ Code က Database ကို Update လုပ်ပေးသလား။

```csharp
user.DisplayName = "Updated Name";
```

**လေ့ကျင့်ခန်း ၅**

Phone နဲ့ User ရှာတဲ့အခါ Zero သို့မဟုတ် တစ် Row ပဲမျှော်လင့်တယ်။ ဘယ် Dapper Method နဲ့ ကိုက်သလဲ။

### ၁၈။ Common Mistakes

| မှားလေ့ရှိတာ                              | မှန်ကန်တဲ့နားလည်မှု                           |
| ----------------------------------------- | --------------------------------------------- |
| Dapper နဲ့ Npgsql က ပြိုင်ဘက်ရွေးချယ်စရာ  | အတူသုံးမယ်                                    |
| ADO.NET က သီးခြား Database Server         | .NET Data Access ပုံစံနဲ့ Types တွေ           |
| Data Source တစ်ခုဆို Connection တစ်ခုတည်း | Pool ကနေ Connections ရယူနိုင်                 |
| Object ပြင်ရင် Dapper က Auto Save         | Explicit SQL လို                              |
| Dapper သုံးရင် SQL Injection မဖြစ်        | Parameters မှန်မှန်သုံးရမယ်                   |
| `ExecuteAsync()` Result က Generated ID    | Affected Row Count ဖြစ်တယ်                    |
| Shared Connection ကို နေရာတိုင်းက Dispose | Connection Ownership အတိုင်း Cleanup လုပ်ရမယ် |

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၁။**

1. Npgsql
2. Dapper
3. ADO.NET

**၂။** ရတယ်။ Command၊ Reader နဲ့ Mapping Code ကို ကိုယ်တိုင် ပိုရေးရမယ်။

**၃။** မရပါဘူး။ ဒီ Stack မှာ PostgreSQL Provider အဖြစ် Npgsql ဆက်လိုတယ်။

**၄။** မလုပ်ပေးပါဘူး။ Memory ထဲက Object ကိုပဲ ပြင်တာပါ။

**၅။**

```csharp
QuerySingleOrDefaultAsync<User>()
```

</details>
