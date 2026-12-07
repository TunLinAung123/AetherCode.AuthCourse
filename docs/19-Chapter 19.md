## သင်ခန်းစာ ၁၉ — `NpgsqlDataSource` နဲ့ Connection Pooling

ဒီအခန်းမှာ **AuthCourse API ကို Docker PostgreSQL နဲ့ ပထမဆုံးချိတ်မယ်။**

ဒီအခန်းကို အောက်ပါအစီအစဉ်အတိုင်း တစ်ဆင့်ချင်း လေ့လာမယ်—

**Response DTO → Controller Action အကြမ်း → လိုအပ်တဲ့ Setup → Connection Code ဖြည့် → စမ်းသပ်ခြင်း**

အစဉ်နဲ့ သွားမယ်။ Database Connectivity စမ်းတာသာ ဖြစ်လို့ ဒီအခန်းမှာ Service / Repository သီးခြား မခွဲသေးပါဘူး။

### ၁။ Concept — Connection Pooling ဆိုတာဘာလဲ

Request ဝင်တိုင်း PostgreSQL ဆီ Physical Connection အသစ်ဖွင့်ပြီး Authentication အစကနေ လုပ်နေရင် ကုန်ကျစရိတ်ရှိတယ်။

**Connection Pool က ပြန်အသုံးပြုနိုင်တဲ့ Connections တွေကို စီမံပေးတယ်။**

လုပ်ဆောင်ပုံ—

1. App က Open Connection တောင်းတယ်။
2. Pool ထဲမှာ အသင့်ရှိရင် ပြန်သုံးတယ်။
3. လိုအပ်ရင် သတ်မှတ်ထားတဲ့ Limit အတွင်း Connection အသစ်ဖွင့်တယ်။
4. အသုံးပြုပြီး Dispose လုပ်ရင် Pool ဆီ ပြန်လွှတ်တယ်။

Npgsql မှာ Pooling ကို Default အနေနဲ့ ဖွင့်ထားပါတယ်။ [Npgsql Documentation](https://www.npgsql.org/doc/connection-string-parameters?utm_source=chatgpt.com)

**Pooling ဆိုတာ Connection တစ်ခုတည်းကို Requests အားလုံး တစ်ပြိုင်နက်မျှဝေတာ မဟုတ်ပါဘူး။**

### ၂။ Architecture — App မှာ ဘာတွေထားမလဲ

| အရာ                | Lifetime / တာဝန်                        |
| ------------------ | --------------------------------------- |
| `NpgsqlDataSource` | Singleton၊ Configuration နဲ့ Pool စီမံ  |
| `NpgsqlConnection` | လိုအပ်ချိန် ရယူပြီး အသုံးပြု၊ ပြန်လွှတ် |
| Controller Action  | ဒီအခန်းမှာ Connectivity စမ်း            |

Npgsql က Data Source တစ်ခုကို App အတွင်း ပြန်သုံးဖို့ အကြံပြုထားပြီး Data Source ကို Thread-safe အဖြစ် အသုံးပြုနိုင်တယ်။ [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html?utm_source=chatgpt.com)

ကျွန်တော်တို့ ချိတ်မယ့်နေရာ—

```text
Windows AuthCourse API
        ↓
127.0.0.1:5433
        ↓
Docker PostgreSQL:5432
```

### ၃။ PostgreSQL Container စစ်မယ်

PowerShell မှာ—

```powershell
docker ps -a
```

`authcourse-postgres` ရပ်နေရင်—

```powershell
docker start authcourse-postgres
```

Ready ဖြစ်မဖြစ်—

```powershell
docker exec authcourse-postgres pg_isready -U authcourse_admin -d authcourse
```

စစ်ပါ။

### ၄။ API အတွက် Database Role သီးခြားဖန်တီးမယ်

pgAdmin ရဲ့ **Docker 5433 Connection → `authcourse` Query Tool** မှာ Admin Role နဲ့ လုပ်ပါ။

API ကို Database Superuser နဲ့ မချိတ်ဘဲ—

```text
authcourse_app
```

Role အသစ်သုံးမယ်။

အောက်က Password Placeholder ကို ကိုယ့် Local Password နဲ့ အစားထိုးပြီး Run ပါ။ ဒီ Password ပါတဲ့ Statement ကို Git Script ထဲ မသိမ်းပါနဲ့။

```sql
CREATE ROLE authcourse_app
WITH
    LOGIN
    PASSWORD 'REPLACE_WITH_LOCAL_APP_PASSWORD'
    NOSUPERUSER
    NOCREATEDB
    NOCREATEROLE
    NOREPLICATION
    NOBYPASSRLS;
```

Role ရှိပြီးသားဆို ထပ်မဖန်တီးပါနဲ့။ အဲဒီ Role ရဲ့ Settings နဲ့ Password ကို စစ်ပြီး ဆက်သုံးပါ။

သင်ခန်းစာ ၁၇ က Tables လေးခုအတွက် Permissions ပေးမယ်—

```sql
GRANT CONNECT ON DATABASE authcourse
TO authcourse_app;

GRANT USAGE ON SCHEMA public
TO authcourse_app;

GRANT SELECT, INSERT, UPDATE
ON TABLE
    public.users,
    public.user_sessions,
    public.refresh_tokens,
    public.password_reset_tokens
TO authcourse_app;
```

ဒီအဆင့်မှာ API အတွက် `DELETE`၊ Schema Ownership နဲ့ Table Creation Permission မပေးသေးပါဘူး။ Cleanup လုပ်ငန်းတကယ်ရေးတဲ့အခါ လိုအပ်တဲ့ခွင့်ကို ထပ်ဆုံးဖြတ်မယ်။

**Table Permissions က User-level Authorization အစားမထိုးပါဘူး။** API App Role က Tables ထဲ Data ဖတ်နိုင်တာဖြစ်ပြီး Login ဝင်သူတစ်ယောက် ဘယ် Data ကြည့်ခွင့်ရှိလဲ API က စစ်ရမယ်။

နောက်ဖန်တီးမယ့် Tables တွေအတွက် ဒီ Grants အလိုအလျောက်မရပါဘူး။ Migration တစ်ခုချင်းမှာ Permissions ကိုပါ စီမံမယ်။

### ၅။ Npgsql Package ထည့်မယ်

Terminal ကို API Project Folder ဆီ သွားပါ—

```powershell
cd D:\Developer\AuthCourse\AuthCourse.Api
```

.NET 10 Course အတွက် Npgsql 10 Major Version ကို သုံးမယ်—

```powershell
dotnet add package Npgsql --version "10.*"
```

ပြီးရင်—

```powershell
dotnet build
```

Run ပါ။

Dapper ကို ဒီအခန်းမှာ မထည့်သေးပါဘူး။ နောက်သင်ခန်းစာမှာ ထည့်မယ်။

### ၆။ Response DTO အရင်ရေးမယ်

Project ထဲမှာ **`Contracts/Diagnostics/DatabaseStatusResponse.cs`** ဖန်တီးပါ—

```csharp
namespace AuthCourse.Api.Contracts.Diagnostics;

public sealed record DatabaseStatusResponse(
    bool Connected);
```

ဒီ Endpoint က Database ချိတ်နိုင်မနိုင်ပဲ ပြန်ပေးမယ်။ Connection String၊ Password နဲ့ Database Version ကို Client ဆီ မပို့ပါဘူး။

### ၇။ Controller Action အကြမ်းရေးမယ်

**`Controllers/DatabaseDiagnosticsController.cs`** ဖန်တီးပြီး အရင်ဆုံး ဒီအကြမ်းကို ကြည့်မယ်—

```csharp
using AuthCourse.Api.Contracts.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/diagnostics/database")]
public sealed class DatabaseDiagnosticsController : ControllerBase
{
    [HttpGet]
    public Ok<DatabaseStatusResponse> Get()
    {
        // နောက်အဆင့်မှာ Database ကို တကယ်ချိတ်မယ်။
        return TypedResults.Ok(
            new DatabaseStatusResponse(false));
    }
}
```

ဒီအဆင့်မှာ Compile လုပ်လို့ရတယ်။ ဒါပေမယ့် Database မစမ်းသေးဘဲ ယာယီ `false` ပြန်ထားတာပါ။

နောက်ဆုံးမှာ Async Connection Code နဲ့ အစားထိုးမယ်။

### ၈။ Connection String ကို User Secrets မှာ ထည့်မယ်

Project Folder မှာ—

```powershell
dotnet user-secrets init
```

Run ပါ။ `.csproj` ထဲမှာ `UserSecretsId` ထည့်ပေးမယ်။

ဒီ ID က Password မဟုတ်လို့ `.csproj` နဲ့အတူ Commit လုပ်နိုင်တယ်။

Visual Studio မှာ **Project ကို Right-click → Manage User Secrets** ရွေးပါ။ ပွင့်လာတဲ့ Secrets File ထဲမှာ—

```json
{
  "ConnectionStrings": {
    "AuthDatabase": "Host=127.0.0.1;Port=5433;Database=authcourse;Username=authcourse_app;Password=REPLACE_WITH_LOCAL_APP_PASSWORD;Pooling=true;Maximum Pool Size=20;Timeout=5;Command Timeout=10"
  }
}
```

ထည့်ပါ။ Password ကို Role ဖန်တီးချိန်က Password နဲ့ တူအောင် အစားထိုးပါ။

VS Code မှာတော့ CLI နဲ့လည်း သိမ်းနိုင်တယ်—

```powershell
dotnet user-secrets set "ConnectionStrings:AuthDatabase" "Host=127.0.0.1;Port=5433;Database=authcourse;Username=authcourse_app;Password=REPLACE_WITH_LOCAL_APP_PASSWORD;Pooling=true;Maximum Pool Size=20;Timeout=5;Command Timeout=10"
```

CLI Command ထဲ Password ပါနိုင်လို့ Terminal History ထဲ ကျန်နိုင်တာကို သတိထားပါ။ Password မှာ Connection String Special Characters ပါရင် သင့်တော်တဲ့ Quoting လိုတယ်။

**User Secrets က Project Tree အပြင်မှာ သိမ်းပေးတဲ့ Development Tool ဖြစ်ပြီး Encrypted Production Secret Store မဟုတ်ပါဘူး။** [Microsoft Learn](https://learn.microsoft.com/en-au/aspnet/core/security/app-secrets?tabs=windows&view=aspnetcore-10.0&utm_source=chatgpt.com)

### ၉။ Connection String Settings ကို ဖတ်ကြည့်မယ်

| Setting                   | ဒီအခန်းမှာ အဓိပ္ပါယ်                   |
| ------------------------- | -------------------------------------- |
| `Host=127.0.0.1`          | ကိုယ့် Windows စက်                     |
| `Port=5433`               | Docker Published Port                  |
| `Database=authcourse`     | ချိတ်မယ့် Database                     |
| `Username=authcourse_app` | API App Role                           |
| `Pooling=true`            | Pooling ဖွင့်                          |
| `Maximum Pool Size=20`    | ဒီ Pool အတွက် Connection Limit         |
| `Timeout=5`               | Connection ရယူ/ဖွင့်ခြင်းအတွက် Timeout |
| `Command Timeout=10`      | SQL Command Execution Timeout          |

`20` က ဒီ Local Course အတွက် စတင်ထားတဲ့တန်ဖိုးပါ။ Production အတွက် အကြံပြုထားတဲ့ အမြဲတမ်းတန်ဖိုး မဟုတ်ပါဘူး။

API Instances အများကြီး Run ရင် Instance တစ်ခုစီမှာ Pool ရှိနိုင်လို့ Total Database Connections ကိုပါ တွက်ရမယ်။

ဒီ Local Setup က TLS ကို သီးခြားမပြင်ထားသေးပါဘူး။ Remote Production Database မှာ Certificate Validation ပါတဲ့ သင့်တော်တဲ့ TLS Configuration ကို သုံးမယ်။

### ၁၀။ `NpgsqlDataSource` ကို DI မှာ Register လုပ်မယ်

`Program.cs` အပေါ်မှာ—

```csharp
using Npgsql;
```

ထည့်ပါ။

`builder.Build()` **မတိုင်ခင်** အောက်ပါ Code ထည့်ပါ—

```csharp
var connectionString =
    builder.Configuration.GetConnectionString("AuthDatabase");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "ConnectionStrings:AuthDatabase is not configured.");
}

builder.Services.AddSingleton<NpgsqlDataSource>(_ =>
{
    var dataSourceBuilder =
        new NpgsqlDataSourceBuilder(connectionString);

    return dataSourceBuilder.Build();
});
```

အရင် Service Registrations တွေကို ဆက်ထားပါ။

ဒီ Code က—

1. Configuration က Connection String ဖတ်တယ်။
2. မရှိရင် Startup Error နဲ့ ရှင်းရှင်းလင်းလင်း ရပ်တယ်။
3. Data Source ကို Singleton Register လုပ်တယ်။
4. DI Container က ဖန်တီးထားတဲ့ Data Source ကို App Shutdown မှာ Dispose လုပ်ပေးမယ်။

**Data Source `Build()` အောင်မြင်တာနဲ့ Database ချိတ်နိုင်ပြီလို့ မဆိုနိုင်ပါဘူး။** တကယ့် Connection ဖွင့်တဲ့အခါမှ Network / Credentials ပြဿနာကို သိနိုင်တယ်။

### ၁၁။ Controller ဆီပြန်လာပြီး Connection ဖြည့်မယ်

အခု `DatabaseDiagnosticsController.cs` ကို ဒီ Code အပြည့်အစုံနဲ့ ပြောင်းပါ—

```csharp
using AuthCourse.Api.Contracts.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/diagnostics/database")]
public sealed class DatabaseDiagnosticsController : ControllerBase
{
    private readonly NpgsqlDataSource _dataSource;
    private readonly IWebHostEnvironment _environment;

    public DatabaseDiagnosticsController(
        NpgsqlDataSource dataSource,
        IWebHostEnvironment environment)
    {
        _dataSource = dataSource;
        _environment = environment;
    }

    [HttpGet]
    public async Task<
        Results<Ok<DatabaseStatusResponse>, NotFound>>
        Get(CancellationToken ct)
    {
        if (!_environment.IsDevelopment())
        {
            return TypedResults.NotFound();
        }

        await using var connection =
            await _dataSource.OpenConnectionAsync(ct);

        await using var command =
            new NpgsqlCommand("SELECT 1;", connection);

        var result = await command.ExecuteScalarAsync(ct);

        var connected = result is int value && value == 1;

        return TypedResults.Ok(
            new DatabaseStatusResponse(connected));
    }
}
```

ဒီ Endpoint က Development မှာသာ Connection စမ်းမယ်။ Production မှာ `404` ပြန်မယ်။

`[ApiController]`၊ Routing နဲ့ Typed Results ပုံစံကို အရင်အခန်းတွေအတိုင်း ဆက်သုံးထားတယ်။

### ၁၂။ Connection Code တစ်ဆင့်ချင်း

**Connection ရယူခြင်း**

```csharp
await using var connection =
    await _dataSource.OpenConnectionAsync(ct);
```

Pool ကနေ Connection ရယူတယ်။ မရှိရင် Limit အတွင်း Connection အသစ်ဖွင့်နိုင်တယ်။

**Command ဖန်တီးခြင်း**

```csharp
await using var command =
    new NpgsqlCommand("SELECT 1;", connection);
```

ဒီ Connection ပေါ်မှာ SQL Run ဖို့ Command ပြင်တယ်။

**Scalar Result ယူခြင်း**

```csharp
var result = await command.ExecuteScalarAsync(ct);
```

ပထမ Row ရဲ့ ပထမ Column ကို ယူတယ်။ `SELECT 1` ဆို PostgreSQL Integer `1` ရမယ်။

**Result စစ်ခြင်း**

```csharp
var connected = result is int value && value == 1;
```

မျှော်လင့်ထားတဲ့ Result ရမရ စစ်တယ်။

**Cleanup**

Method ပြီးသွားရင် `await using` က Command နဲ့ Connection ကို Dispose လုပ်ပေးတယ်။ ပုံမှန် Pooling အခြေအနေမှာ Connection ကို Pool ဆီ ပြန်လွှတ်တယ်။

Injected Singleton `_dataSource` ကို Controller က Dispose မလုပ်ပါဘူး။

### ၁၃။ Build နဲ့ စမ်းသပ်ခြင်း

လက်ရှိ Terminal က API Project Folder ထဲမှာ ရှိလို့—

```powershell
dotnet build
```

```powershell
dotnet run --launch-profile https
```

Run ပါ။

Scalar ဖွင့်ပြီး—

```http
GET /api/diagnostics/database
```

ကို ခေါ်ပါ။

သို့မဟုတ်—

```powershell
curl.exe -i https://localhost:7100/api/diagnostics/database
```

ရသင့်တဲ့ Result—

```http
200 OK
```

```json
{
  "connected": true
}
```

**ဒီ Result က Network Connection၊ Database Authentication နဲ့ ရိုးရိုး Query အလုပ်လုပ်ကြောင်း စစ်တာပါ။** Tables လေးခုရဲ့ Permissions အကုန် မှန်ကြောင်း မစစ်သေးပါဘူး။

### ၁၄။ Table Permission ကိုပါ စမ်းချင်ရင်

Controller ထဲက SQL ကို ယာယီ—

```csharp
new NpgsqlCommand(
    "SELECT COUNT(*) FROM public.users;",
    connection);
```

လို့ပြောင်းရင် Scalar Result က `long` ဖြစ်လာမယ်။ အရင် `int == 1` Check နဲ့ မကိုက်တော့ပါဘူး။

ဒါကြောင့် ဒီအခန်းမှာ အကြောင်းမဲ့ Query ပဲပြောင်းပြီး Result Check ကို မမေ့ပါနဲ့။ **SQL Result Type နဲ့ C# Type ကို တွဲစဉ်းစားရတယ်။**

နောက် Dapper အခန်းမှာ Table Queries ကို Typed Results နဲ့ ရှင်းလင်းစွာ စမ်းမယ်။ အခု Endpoint ကို `SELECT 1` ပုံစံအတိုင်း ထားပါ။

### ၁၅။ Pool အတွက် မလုပ်သင့်တဲ့အရာများ

**Request တိုင်း Data Source အသစ် မဖန်တီးပါနဲ့**

```csharp
// ဒီ Course မှာ မသုံးမယ့်ပုံစံ
var dataSource = NpgsqlDataSource.Create(connectionString);
```

ကို Action တိုင်းမှာ ရေးနေရင် မလိုအပ်တဲ့ Data Sources / Pools ဖန်တီးမိနိုင်တယ်။

**Open Connection ကို Singleton မလုပ်ပါနဲ့**

Data Source ကို Share လုပ်တာ မှန်ပေမယ့် Requests အားလုံးကို `NpgsqlConnection` တစ်ခုတည်း ပေးတာ မလုပ်ပါဘူး။

**Connection မပြန်လွှတ်ဘဲ မထားပါနဲ့**

Connections တွေကို ကိုင်ထားလွန်းရင် Pool Limit ပြည့်ပြီး နောက် Requests တွေ စောင့်ရနိုင်တယ်။

**Database Connection ကို User Login Session နဲ့ မချိတ်ပါနဲ့**

User Login ဝင်ထားတဲ့ ရက်တွေတစ်လျှောက် Connection တစ်ခုဖွင့်ထားတာ မဟုတ်ပါဘူး။ Operation အတွက် ရယူပြီး ပြန်လွှတ်မယ်။

### ၁၆။ Common Errors

| Error                            | စစ်ရန်                                                   |
| -------------------------------- | -------------------------------------------------------- |
| Connection String not configured | API Project ရဲ့ User Secrets ထဲ Key မှန်လား              |
| User Secrets မဖတ်                | `Development` Profile နဲ့ Run နေလား                      |
| Connection refused               | Docker Container Running လား၊ Port `5433` မှန်လား        |
| Password authentication failed   | `authcourse_app` Role Password နဲ့ ကိုက်လား              |
| Role does not exist              | Windows DB မှာ Role ဖန်တီးမိပြီး Docker DB ဆီ ချိတ်နေလား |
| Database does not exist          | `authcourse` အမည်နဲ့ Server မှန်လား                      |
| Permission denied for table      | Table Grants ပေးပြီးလား                                  |
| Pool / Connection Timeout        | Connections ပြန်လွှတ်ထားလား၊ DB Ready လား                |

Database Error ဖြစ်တဲ့အခါ Exception Message ကို Client ဆီ ကိုယ်တိုင်ပြန်ပို့မယ့် `catch` မထည့်သေးပါဘူး။ နောက် Global Exception Handling အခန်းမှာ စနစ်တကျ ကိုင်တွယ်မယ်။

### ၁၇။ Git Checkpoint

ပြင်ထားတဲ့ Files—

- `AuthCourse.Api.csproj`
- `Program.cs`
- `Contracts/Diagnostics/DatabaseStatusResponse.cs`
- `Controllers/DatabaseDiagnosticsController.cs`

Project Root ကို ပြန်သွားပြီး—

```powershell
cd D:\Developer\AuthCourse
```

```powershell
git status
```

Secrets မပါကြောင်း စစ်ပြီး လိုအပ်တဲ့ Files ကို Stage / Review / Commit လုပ်ပါ။

Commit Message ဥပမာ—

```text
feat: configure PostgreSQL data source and connection check
```

Role Password ပါတဲ့ SQL နဲ့ User Secrets Content ကို မထည့်ပါနဲ့။

### ၁၈။ Practical Exercises

1. Endpoint ကို သုံးကြိမ်ခေါ်ပြီး `connected: true` ရမရ စစ်ပါ။
2. Connection ကို Dispose လုပ်တာနဲ့ Data Source ကို Dispose လုပ်တာ ဘာကွာသလဲ ရှင်းပြပါ။
3. Data Source Singleton ဖြစ်လို့ Requests အားလုံး Physical Connection တစ်ခုတည်း သုံးတာလား။
4. `SELECT 1` အောင်မြင်တာနဲ့ `users` Table ကို Update လုပ်ခွင့်ရှိပြီလား။
5. App Instances သုံးခုမှာ Pool Limit တစ်ခုစီ `20` သတ်မှတ်ထားရင် ဘာကြောင့် Database Total Connections ကို ပြန်တွက်ရမလဲ။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

- Connection Dispose က အသုံးပြုပြီး Connection ကို ပြန်လွှတ်တာပါ။ Data Source Dispose က Pool တစ်ခုလုံးရဲ့ Lifecycle အဆုံးနဲ့ ဆက်နွယ်တယ်။
- Singleton Data Source ဖြစ်လည်း Connections အများကြီး ရယူနိုင်တယ်။
- `SELECT 1` က Table Update Permission ကို မစစ်ပါဘူး။
- Instances တစ်ခုစီမှာ Pool ရှိနိုင်လို့ သုံးခုစုရင် ဒီ Pools က Connections `60` အထိ အသုံးပြုနိုင်ပြီး Admin / အခြား Apps Connections တွေလည်း ထည့်တွက်ရမယ်။

</details>
