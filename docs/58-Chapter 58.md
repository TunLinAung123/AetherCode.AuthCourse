## Chapter 58 — ကိုယ့် Data ကိုသာ ဝင်ကြည့်နိုင်အောင် စစ်ခြင်း

### ၅၈.၁။ ဘယ်သူက ဘယ် Customer ကို ကြည့်ခွင့်ရှိသလဲ

Staff နှစ်ယောက်လုံးမှာ `CanReadUsers` ရှိပါတယ်။ Staff A က သူဖန်တီးထားတဲ့ Customer 10 ကို ကြည့်ပြီး URL ထဲမှာ 12 လို့ ပြောင်းလိုက်ရင် Staff B ရဲ့ Customer ကိုပါ မြင်သွားနိုင်သလား။ ဒီအခန်းမှာ Detail နဲ့ List နှစ်ခုလုံးအတွက် တူညီတဲ့ စည်းမျဉ်းကို SQL အထိ သယ်သွားပြီး Pagination ပါ စမ်းပါမယ်။

Chapter 55 ရဲ့ Policy၊ Chapter 56 ရဲ့ `ICurrentUser` နဲ့ `created_by`၊ Chapter 57 ရဲ့ Account Type တွေ ပြင်ဆင်ပြီးသား ဖြစ်ရပါမယ်။

| လက်ရှိ Actor | ဖတ်ခွင့်ရှိတဲ့ Customer |
|---|---|
| ACTIVE ADMIN | Self-register အပါအဝင် USER အားလုံး |
| ACTIVE STAFF | ကိုယ်တိုင်ဖန်တီးခဲ့တဲ့ USER များ |
| USER | ဒီ Endpoint မှာ ဖတ်ခွင့်မရှိ |

Customer ဘက်က SUSPENDED ဖြစ်နေရင်လည်း စီမံခန့်ခွဲဖို့ မြင်ရပါမယ်။ ADMIN နဲ့ STAFF ကို Customer အဖြစ် မပြပါဘူး။ ဒီသင်ခန်းစာမှာ ဖန်တီးသူကို အခြေခံပြီး ခွင့်ပေးထားပါတယ်။ တာဝန်လွှဲနိုင်တဲ့ လုပ်ငန်းမှာ `assigned_staff_id` သီးခြားထားပြီး မူလဖန်တီးသူ မှတ်တမ်းကို ထိန်းသိမ်းပါ။

### ၅၈.၂။ Controller ကနေ စကြမယ်

`Controllers/CustomersController.cs`

```csharp
using AuthCourse.Api.Common.Authorization;
using AuthCourse.Api.Features.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthCourse.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Policy = AuthorizationPolicies.CanReadUsers)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CustomersController(CustomerQueryService customerQueryService)
    : ControllerBase
{
    [HttpGet("{customerId:long}")]
    public async Task<IActionResult> GetById(long customerId, CancellationToken cancellationToken)
    {
        if (customerId <= 0) return BadRequest("Invalid customer ID.");
        var customer = await customerQueryService.GetByIdAsync(customerId, cancellationToken);
        if (customer is null) return NotFound("Customer not found.");
        return Ok(customer);
    }

    [HttpGet]
    public async Task<IActionResult> GetList(CancellationToken cancellationToken,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (page < 1 || pageSize is < 1 or > 100)
            return BadRequest("Invalid page or page size.");
        var result = await customerQueryService.GetListAsync(page, pageSize, cancellationToken);
        if (result is null) return Forbid();
        return Ok(result);
    }
}
```

Policy က Action ခေါ်ခွင့်ကို စစ်ပါတယ်။ ID တစ်ခုချင်းစီအတွက် ခွင့်ပြုချက် မစစ်ရင် Broken Object Level Authorization (BOLA) ဖြစ်နိုင်ပါတယ်။ တခြား Staff ရဲ့ Customer နဲ့ မရှိတဲ့ Customer နှစ်ခုစလုံးကို တူညီတဲ့ 404 ပြန်ပေးထားလို့ Response ကနေ Account ရှိမရှိ မခွဲနိုင်ပါဘူး။

### ၅၈.၃။ Response နဲ့ Access Scope

`Features/Customers/CustomerResponse.cs` မှာ အောက်ပါ Type သုံးခု ထည့်ပါ။

```csharp
namespace AuthCourse.Api.Features.Customers;

public sealed class CustomerResponse
{
    public long Id { get; init; }
    public string PhoneNumber { get; init; } = "";
    public string DisplayName { get; init; } = "";
    public string AccountType { get; init; } = "";
    public string Status { get; init; } = "";
    public long? CreatedBy { get; init; }
}

public sealed record CustomerListResponse(IReadOnlyList<CustomerResponse> Items,
    int Page, int PageSize, bool HasNextPage);

public sealed record CustomerAccessScope(long ActorId, string ActorRole);
```

Self-register လုပ်သူမှာ Creator မရှိနိုင်လို့ `long?` သုံးပါတယ်။ Scope ကို Server က တည်ဆောက်ပါတယ်။ Client ဆီက Staff ID မတောင်းပါဘူး။

### ၅၈.၄။ Service မှာ Scope တည်ဆောက်ခြင်း

`Features/Customers/CustomerQueryService.cs`

```csharp
using AuthCourse.Api.Common.Authentication;
using AuthCourse.Api.Common.Authorization;

namespace AuthCourse.Api.Features.Customers;

public sealed class CustomerQueryService(ICurrentUser currentUser,
    ICurrentUserAuthorization authorization, CustomerQueryRepository customers)
{
    private async Task<CustomerAccessScope?> GetAccessScopeAsync()
    {
        var role = currentUser.Role;
        if (currentUser.UserId is not long id ||
            role is not (AppRoles.Admin or AppRoles.Staff)) return null;
        if (!await authorization.IsAllowedAsync(AuthorizationPolicies.CanReadUsers))
            return null;
        return new(id, role);
    }

    public async Task<CustomerResponse?> GetByIdAsync(long customerId, CancellationToken ct)
    {
        if (customerId <= 0) throw new ArgumentOutOfRangeException(nameof(customerId));
        var scope = await GetAccessScopeAsync();
        if (scope is null) return null;
        return await customers.FindByIdAsync(scope, customerId, ct);
    }

    public async Task<CustomerListResponse?> GetListAsync(int page, int pageSize,
        CancellationToken ct)
    {
        if (page < 1) throw new ArgumentOutOfRangeException(nameof(page));
        if (pageSize is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(pageSize));
        var scope = await GetAccessScopeAsync();
        if (scope is null) return null;
        var rows = await customers.GetListAsync(scope, ((long)page - 1) * pageSize,
            pageSize + 1, ct);
        if (rows is null) return null;
        return new(rows.Take(pageSize).ToArray(), page, pageSize, rows.Count > pageSize);
    }
}
```

Page 2 မှာ PageSize 20 ဆိုရင် ပထမ 20 ကျော်ပြီး 21 ကြောင်းအထိ ယူပါတယ်။ 21 ကြောင်းရရင် ပထမ 20 ပဲ ပြန်ပေးပြီး `HasNextPage` ကို true ထားပါတယ်။ Offset တွက်တဲ့အခါ မမြှောက်ခင် long ပြောင်းထားလို့ int အကန့်အသတ်ကို မကျော်လွန်စေပါဘူး။

### ၅၈.၅။ Database မှာ ခွင့်ရှိတဲ့ Row ကိုသာ ရွေးခြင်း

`Features/Customers/CustomerQueryRepository.cs`

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Customers;

public sealed class CustomerQueryRepository(DbSession dbSession)
{
    private const string ActorSql = """
        SELECT id, role FROM public.users
        WHERE id = @ActorId AND role = @ActorRole
          AND role IN ('ADMIN', 'STAFF') AND status = 'ACTIVE'
        """;

    private const string CustomerFilterSql = """
        customer.role = 'USER' AND
        (actor.role = 'ADMIN' OR
         (actor.role = 'STAFF' AND customer.created_by = actor.id))
        """;

    private const string ReadSql = $"""
        WITH authorized_actor AS ({ActorSql})
        SELECT customer.id, customer.phone_number AS "PhoneNumber",
               customer.display_name AS "DisplayName",
               customer.account_type AS "AccountType", customer.status,
               customer.created_by AS "CreatedBy"
        FROM authorized_actor AS actor
        JOIN public.users AS customer ON {CustomerFilterSql}
        """;

    public async Task<CustomerResponse?> FindByIdAsync(CustomerAccessScope scope,
        long customerId, CancellationToken ct)
    {
        const string sql = ReadSql + " WHERE customer.id = @CustomerId;";
        var connection = await dbSession.GetConnectionAsync(ct);
        var command = new CommandDefinition(sql,
            new { scope.ActorId, scope.ActorRole, CustomerId = customerId },
            transaction: dbSession.Transaction, cancellationToken: ct);
        return await connection.QuerySingleOrDefaultAsync<CustomerResponse>(command);
    }

    public async Task<IReadOnlyList<CustomerResponse>?> GetListAsync(
        CustomerAccessScope scope, long offset, int limit, CancellationToken ct)
    {
        const string sql = $"""
            WITH authorized_actor AS ({ActorSql})
            SELECT EXISTS (SELECT 1 FROM authorized_actor);
            {ReadSql}
            ORDER BY customer.id DESC LIMIT @Limit OFFSET @Offset;
            """;
        var connection = await dbSession.GetConnectionAsync(ct);
        var command = new CommandDefinition(sql,
            new { scope.ActorId, scope.ActorRole, Offset = offset, Limit = limit },
            transaction: dbSession.Transaction, cancellationToken: ct);
        using var results = await connection.QueryMultipleAsync(command);
        var allowed = await results.ReadSingleAsync<bool>();
        var rows = await results.ReadAsync<CustomerResponse>();
        return allowed ? rows.ToList() : null;
    }
}
```

1. `ActorSql` က Token ထဲက ID နဲ့ Role ကို လက်ရှိ ACTIVE Account နဲ့ တိုက်စစ်ပါတယ်။
2. `ReadSql` က Detail နဲ့ List နှစ်ခုလုံးမှာ Filter တစ်ခုတည်း သုံးပါတယ်။ SQL ထဲ တိုက်ရိုက်ထည့်တာက ကြိုသတ်မှတ်ထားတဲ့ SQL စာသားတွေပဲ ဖြစ်ပြီး တန်ဖိုးတွေကို Parameter နဲ့ ပို့ပါတယ်။
3. List မှာ ပထမ Result က Actor ခွင့်ရှိမရှိ၊ ဒုတိယ Result က Customer စာရင်းပါ။ ခွင့်ရှိပြီး Customer မရှိရင် `200` နဲ့ `items: []` ပြန်ပါတယ်။ Actor ခွင့်မရှိရင် Service က null ပြန်ပြီး Controller က 403 ပေးပါတယ်။
4. CTE တစ်ခုဟာ Statement တစ်ခုအတွက်ပဲ သက်ရောက်ပါတယ်။ READ COMMITTED မှာ Statement နှစ်ခုကြား Status ပြောင်းနိုင်လို့ ဒုတိယ Query မှာလည်း Actor ကို ထပ်စစ်ပါတယ်။ ကြားထဲမှာ ခွင့်ဆုံးရှုံးရင် 200 နဲ့ စာရင်းအလွတ် ရနိုင်ပါတယ်။

### ၅၈.၆။ Registration နဲ့ စွမ်းဆောင်ရည်

`Program.cs` အပေါ်မှာ `using AuthCourse.Api.Features.Customers;` ထည့်ပြီး `builder.Build()` မတိုင်ခင် မှတ်ပုံတင်ပါ။

```csharp
builder.Services.AddScoped<CustomerQueryRepository>();
builder.Services.AddScoped<CustomerQueryService>();
```

Staff တစ်ယောက်အတွက် Customer အများကြီးရှိရင် အောက်ပါ Partial Index ကို စမ်းနိုင်ပါတယ်။

```sql
CREATE INDEX IF NOT EXISTS ix_users_customer_creator_id
ON public.users (created_by, id DESC) WHERE role = 'USER';
```

စမ်းသပ် Database မှာ တူညီတဲ့ List Query ကို Parameter တန်ဖိုးတွေ အစားထိုးပြီး `EXPLAIN (ANALYZE, BUFFERS)` နဲ့ Index မထည့်မီနဲ့ ထည့်ပြီးနောက် နှိုင်းယှဉ်ပါ။ OR ပါတဲ့ Query မှာ Index ကို အမြဲသုံးမယ်လို့ မယူဆပါနဲ့။ Offset ကြီးလာရင် ကျော်သွားရတဲ့ Row များလာပါတယ်။

### ၅၈.၇။ Scalar Lab

သီးသန့် Lab မှာ Admin 1၊ Staff 2 နဲ့ 3 ကို သုံးပါ။ Chapter 56 ကနေ Staff 2 နဲ့ Customer 10၊ 11 ဖန်တီးပါ။ Staff 3 နဲ့ 12 ဖန်တီးပြီး 13 ကို Self-register လုပ်ပါ။ ID တွေက နမူနာဖြစ်လို့ တကယ်ရတဲ့ ID နဲ့ အစားထိုးပါ။ Actor ပြောင်းတိုင်း သက်ဆိုင်ရာ Bearer Token ပြောင်းပါ။

| Actor | GET Request | မျှော်မှန်းရလဒ် |
|---|---|---|
| Staff 2 | /api/customers/10 | 200 |
| Staff 2 | /api/customers/12 သို့မဟုတ် /13 | နှစ်ခုလုံး 404 |
| Staff 2 | /api/customers?page=1&pageSize=1 | 11၊ hasNextPage true |
| Staff 2 | /api/customers?page=2&pageSize=1 | 10၊ hasNextPage false |
| Staff 3 | /api/customers | 12 ပဲ ပါမယ် |
| Admin | /api/customers | 13၊ 12၊ 11၊ 10 |
| Admin | /api/customers/2 | 404 |
| Staff 2 | /api/customers?pageSize=101 | 400 |
| USER / Token မပါ | /api/customers | 403 / 401 |

တခြား Staff ရဲ့ Row ပါလာရင် SQL ထဲက AND၊ OR ကွင်းစဉ်နဲ့ `created_by` ကို အရင်ကြည့်ပါ။ List မှန်ပြီး Detail မှားရင် Detail ကလည်း `ReadSql` ကို တကယ်သုံးထားသလား စစ်ပါ။

### ၅၈.၈။ လေ့ကျင့်ခန်းနဲ့ အနှစ်ချုပ်

- Display Name နဲ့ ရှာနိုင်အောင် Parameter ထည့်ပါ။ တခြား Staff ရဲ့ Customer နာမည်နဲ့ ရှာရင် ဘာရမလဲ စမ်းပါ။
- Total Count ထည့်တဲ့အခါ Scope တူကြောင်း စမ်းပါ။ တာဝန်လွှဲရင် Creator နဲ့ လက်ရှိတာဝန်ခံ ဘယ်သူ့ကို ဖတ်ခွင့်ပေးမလဲ ရေးပါ။

Endpoint Policy နဲ့ Row ခွင့်ပြုချက်ကို တွဲစစ်ပြီးမှ Pagination လုပ်ပါတယ်။ Chapter 59 မှာ Account Status ပြောင်းခွင့်ကို သတ်မှတ်ပါမယ်။

### ၅၈.၉။ ကိုးကားချက်

- [Microsoft Learn — Resource-based authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0)
- [RFC 9110 — 403 and 404](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.4)
- [PostgreSQL — LIMIT and OFFSET](https://www.postgresql.org/docs/current/queries-limit.html)

**စမ်းသပ်မှုမှတ်ချက်** — .NET 10 နဲ့ PostgreSQL မှာ Build / Run မစမ်းရသေးပါ။ Lab ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

---

[Chapter 57](./57-Chapter%2057.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 59](./59-Chapter%2059.md)
