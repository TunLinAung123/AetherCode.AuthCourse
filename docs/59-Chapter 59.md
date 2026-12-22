## Chapter 59 — Active၊ Suspended၊ Blocked Status

### ၅၉.၁။ Account ပိတ်လိုက်ရင် ဘာတွေ ပြောင်းသင့်သလဲ

Customer တစ်ယောက်ကို ခေတ္တဆိုင်းငံ့ပြီး နောက်နေ့ ပြန်ဖွင့်ပေးရမယ်လို့ ယူဆပါ။ Password မှားလို့ ခေတ္တ Lock ဖြစ်နေတာကိုပါ ရှင်းပေးရမလား။ ဒီအခန်းမှာ Chapter 52 ရဲ့ Login Lockout နဲ့ Admin က သတ်မှတ်တဲ့ Account Status ကို သီးခြားကိုင်တွယ်ပြီး Chapter 57 ရဲ့ UsersController မှာ PATCH Action ထည့်ပါမယ်။

`public.users` မှာ `status` နဲ့ `updated_at` (timestamptz) ရှိကြောင်း စစ်ပါ။ Chapter 55 ရဲ့ `AdminOnly` နဲ့ Chapter 58 က Actor / Target ခွဲစစ်ပုံကို အသုံးပြုပါမယ်။

| လက်ရှိ Status | ပြောင်းခွင့်ရှိတဲ့ Status | အဓိပ္ပာယ် |
|---|---|---|
| ACTIVE | SUSPENDED၊ BLOCKED | ပုံမှန်အသုံးပြုနေသူ |
| SUSPENDED | ACTIVE၊ BLOCKED | ခေတ္တဆိုင်းငံ့ထားသူ |
| BLOCKED | အခြား Status သို့ ပြောင်းခွင့်မရှိ | ဒီ Endpoint ကနေ ပြန်မဖွင့်နိုင်သူ |

လက်ရှိ Status ကို ထပ်ပို့ရင် အောင်မြင်ပြီး `changed` က false ဖြစ်ရပါမယ်။ ဒီစည်းမျဉ်းကြောင့် Response မရောက်လို့ တူညီတဲ့ Request ထပ်ပို့ရင် မလိုအပ်ဘဲ Timestamp အသစ် မရေးတော့ပါဘူး။

### ၅၉.၂။ API Contract

`Features/Users/ChangeUserStatusModels.cs`

```csharp
namespace AuthCourse.Api.Features.Users;

public sealed record ChangeUserStatusRequest(string? Status);
public sealed record ChangeUserStatusResponse(long UserId, string PreviousStatus,
    string CurrentStatus, bool Changed);

public enum ChangeUserStatusOutcome
{
    InvalidInput, Forbidden, NotFound, InvalidTransition, Conflict, Success
}

public sealed record ChangeUserStatusResult(ChangeUserStatusOutcome Outcome,
    ChangeUserStatusResponse? Response = null);

public sealed class UserStatusSnapshot
{
    public long Id { get; init; }
    public string Role { get; init; } = "";
    public string Status { get; init; } = "";
    public DateTime UpdatedAt { get; init; }
}

public sealed record UserStatusLookupResult(bool ActorAllowed, UserStatusSnapshot? Target);
```

Request Body မှာ Status တစ်ခုသာ လက်ခံပါတယ်။ Actor ID ကို Token ကနေ၊ Target ID ကို Route ကနေ ယူပါတယ်။

### ၅၉.၃။ UsersController ကို တိုးချဲ့ခြင်း

`Controllers/UsersController.cs` မှာ Chapter 57 ရဲ့ Attribute တွေ၊ using တွေနဲ့ Action အဟောင်းတွေ ထားပါ။ Constructor ကြေညာချက်ကို အောက်ပါအတိုင်း အစားထိုးပါ။

```csharp
public sealed class UsersController(
    UserProfileService userProfileService,
    CreateUserService createUserService,
    AccountFeatureService accountFeatureService,
    ChangeUserStatusService changeUserStatusService) : ControllerBase
```

Class ရဲ့ နောက်ဆုံး ပိတ်ကွင်းမတိုင်ခင် ဒီ Action ထည့်ပါ။

```csharp
[HttpPatch("{userId:long}/status")]
[Authorize(Policy = AuthorizationPolicies.AdminOnly)]
public async Task<IActionResult> ChangeStatus(long userId,
    [FromBody] ChangeUserStatusRequest request, CancellationToken cancellationToken)
{
    var result = await changeUserStatusService.ChangeAsync(userId, request, cancellationToken);
    return result.Outcome switch
    {
        ChangeUserStatusOutcome.InvalidInput => BadRequest("Invalid ID or status."),
        ChangeUserStatusOutcome.Forbidden => Forbid(),
        ChangeUserStatusOutcome.NotFound => NotFound("User not found."),
        ChangeUserStatusOutcome.InvalidTransition => Conflict("Status change not allowed."),
        ChangeUserStatusOutcome.Conflict => Conflict("Reload the account and check again."),
        ChangeUserStatusOutcome.Success => Ok(result.Response),
        _ => throw new InvalidOperationException("Unknown status outcome.")
    };
}
```

`PAUSED` လို မသတ်မှတ်ထားတဲ့ စာလုံးက 400 ဖြစ်ပါတယ်။ `ACTIVE` က လက်ခံတဲ့တန်ဖိုး ဖြစ်ပေမယ့် BLOCKED ကနေ ပြန်ပြောင်းခိုင်းရင် လက်ရှိအခြေအနေနဲ့ မကိုက်လို့ 409 ဖြစ်ပါတယ်။

### ၅၉.၄။ Status စည်းမျဉ်းကို သီးခြားရေးခြင်း

`Common/Accounts/AccountStatuses.cs`

```csharp
namespace AuthCourse.Api.Common.Accounts;

public static class AccountStatuses
{
    public const string Active = "ACTIVE";
    public const string Suspended = "SUSPENDED";
    public const string Blocked = "BLOCKED";

    public static bool IsKnown(string? value) => value is Active or Suspended or Blocked;
}

public static class AccountStatusRules
{
    public static bool CanTransition(string currentStatus, string newStatus)
    {
        if (!AccountStatuses.IsKnown(currentStatus) || !AccountStatuses.IsKnown(newStatus))
            return false;
        if (currentStatus == newStatus) return true;
        return currentStatus switch
        {
            AccountStatuses.Active => newStatus is AccountStatuses.Suspended
                or AccountStatuses.Blocked,
            AccountStatuses.Suspended => newStatus is AccountStatuses.Active
                or AccountStatuses.Blocked,
            _ => false
        };
    }
}
```

တန်ဖိုးနှစ်ခု မှန်ကန်ကြောင်း အရင်စစ်ပါတယ်။ တူမတူကို အရင်စစ်ရင် `UNKNOWN` နှစ်ခု တူနေတဲ့အတွက် မှားပြီး ခွင့်ပြုနိုင်ပါတယ်။

`LoginService.cs` နဲ့ `UserProfileService.cs` မှာ `using AuthCourse.Api.Common.Accounts;` ထည့်ပါ။ Status နှိုင်းယှဉ်တဲ့ `"ACTIVE"` ကို `AccountStatuses.Active` လို့ ပြောင်းပါ။ Login မှာ `user.IsLocked` စစ်တဲ့အပိုင်းကို ထားပါ။

### ၅၉.၅။ Service မှာ ဆုံးဖြတ်ခြင်း

`Features/Users/ChangeUserStatusService.cs`

```csharp
using AuthCourse.Api.Common.Accounts;
using AuthCourse.Api.Common.Authentication;

namespace AuthCourse.Api.Features.Users;

public sealed class ChangeUserStatusService(ICurrentUser currentUser, UserStatusRepository users)
{
    public async Task<ChangeUserStatusResult> ChangeAsync(long userId,
        ChangeUserStatusRequest request, CancellationToken ct)
    {
        if (currentUser.UserId is not long actorId || currentUser.Role != AppRoles.Admin)
            return new(ChangeUserStatusOutcome.Forbidden);

        var newStatus = request.Status;
        if (userId <= 0 || newStatus is null || !AccountStatuses.IsKnown(newStatus))
            return new(ChangeUserStatusOutcome.InvalidInput);
        if (actorId == userId) return new(ChangeUserStatusOutcome.Forbidden);

        var lookup = await users.FindAsync(actorId, userId, ct);
        if (!lookup.ActorAllowed) return new(ChangeUserStatusOutcome.Forbidden);
        var target = lookup.Target;
        if (target is null) return new(ChangeUserStatusOutcome.NotFound);
        if (target.Role is not (AppRoles.User or AppRoles.Staff))
            return new(ChangeUserStatusOutcome.Forbidden);
        if (!AccountStatusRules.CanTransition(target.Status, newStatus))
            return new(ChangeUserStatusOutcome.InvalidTransition);

        if (!await users.TryChangeStatusAsync(actorId, target, newStatus, ct))
            return new(ChangeUserStatusOutcome.Conflict);

        return new(ChangeUserStatusOutcome.Success,
            new ChangeUserStatusResponse(target.Id, target.Status, newStatus,
                target.Status != newStatus));
    }
}
```

Admin က မိမိကိုယ်တိုင်နဲ့ တခြား Admin ကို ပြောင်းခွင့်မရှိပါဘူး။ Status တူနေရင်တောင် Repository ကို ခေါ်ပါတယ်။ ဖတ်ပြီးချိန်ကနေ Response ပြန်ချိန်အတွင်း တခြား Admin တစ်ယောက်က ပြောင်းထားနိုင်လို့ပါ။

### ၅၉.၆။ Repository မှာ ဖတ်ထားတဲ့အခြေအနေကို ပြန်တိုက်စစ်ခြင်း

`Features/Users/UserStatusRepository.cs`

```csharp
using AuthCourse.Api.Infrastructure.Database;
using Dapper;

namespace AuthCourse.Api.Features.Users;

public sealed class UserStatusRepository(DbSession dbSession)
{
    public async Task<UserStatusLookupResult> FindAsync(long actorId, long targetId,
        CancellationToken ct)
    {
        const string sql = """
            SELECT EXISTS (SELECT 1 FROM public.users
                WHERE id = @ActorId AND role = 'ADMIN' AND status = 'ACTIVE');
            SELECT id, role, status, updated_at AS "UpdatedAt"
            FROM public.users WHERE id = @TargetId AND EXISTS (
                SELECT 1 FROM public.users
                WHERE id = @ActorId AND role = 'ADMIN' AND status = 'ACTIVE');
            """;
        var connection = await dbSession.GetConnectionAsync(ct);
        var command = new CommandDefinition(sql, new { ActorId = actorId, TargetId = targetId },
            transaction: dbSession.Transaction, cancellationToken: ct);
        using var results = await connection.QueryMultipleAsync(command);
        var allowed = await results.ReadSingleAsync<bool>();
        var target = await results.ReadSingleOrDefaultAsync<UserStatusSnapshot>();
        return new(allowed, target);
    }

    public async Task<bool> TryChangeStatusAsync(long actorId, UserStatusSnapshot target,
        string newStatus, CancellationToken ct)
    {
        const string sql = """
            WITH authorized_actor AS (
                SELECT id FROM public.users
                WHERE id = @ActorId AND role = 'ADMIN' AND status = 'ACTIVE'
                FOR SHARE
            ), matched_target AS (
                SELECT u.id, u.status FROM public.users u CROSS JOIN authorized_actor a
                WHERE u.id = @TargetId AND u.id <> a.id
                  AND u.role IN ('USER', 'STAFF') AND u.role = @ExpectedRole
                  AND u.status = @ExpectedStatus AND u.updated_at = @ExpectedUpdatedAt
                  AND (u.status = @NewStatus
                    OR (u.status = 'ACTIVE' AND @NewStatus IN ('SUSPENDED', 'BLOCKED'))
                    OR (u.status = 'SUSPENDED' AND @NewStatus IN ('ACTIVE', 'BLOCKED')))
                FOR UPDATE OF u
            ), changed_target AS (
                UPDATE public.users u SET status = @NewStatus, updated_at = clock_timestamp()
                FROM matched_target t WHERE u.id = t.id AND t.status <> @NewStatus
                RETURNING u.id
            )
            SELECT EXISTS (SELECT 1 FROM changed_target)
                OR EXISTS (SELECT 1 FROM matched_target WHERE status = @NewStatus);
            """;
        var connection = await dbSession.GetConnectionAsync(ct);
        var command = new CommandDefinition(sql, new
        {
            ActorId = actorId, TargetId = target.Id, ExpectedRole = target.Role,
            ExpectedStatus = target.Status, ExpectedUpdatedAt = target.UpdatedAt,
            NewStatus = newStatus
        }, transaction: dbSession.Transaction, cancellationToken: ct);
        return await connection.QuerySingleAsync<bool>(command);
    }
}
```

- `authorized_actor` မှာ လက်ရှိ Admin ကို ထပ်စစ်ပြီး `FOR SHARE` နဲ့ Transaction ပြီးတဲ့အထိ အဲဒီ Row ကို တခြား Transaction က ပြောင်းမရေးနိုင်အောင် ထိန်းပါတယ်။
- `matched_target` မှာ Role၊ Status နဲ့ UpdatedAt တူမှ Target ကို Lock ယူပါတယ်။ Service မှာ စစ်ပြီး SQL မှာ ထပ်စစ်တာက ဖတ်ပြီးမှ တန်ဖိုးပြောင်းသွားနိုင်လို့ပါ။
- `changed_target` က Status တကယ်ပြောင်းမှ Timestamp ပါ ပြင်ပါတယ်။ Insert အတွက် သတ်မှတ်ထားတဲ့ Default က Update တိုင်း အလိုအလျောက် မပြောင်းပါဘူး။
- နောက်ဆုံး SELECT က ပြောင်းပြီးတာ သို့မဟုတ် လိုချင်တဲ့ Status ရှိပြီးသားဆိုရင် true ပေးပါတယ်။ Actor ခွင့်ဆုံးရှုံးတာ အပါအဝင် စစ်ချက် မကိုက်တော့ရင် false ဖြစ်လို့ 409 ပြန်ပါတယ်။

Write တစ်ခုလုံးကို Statement တစ်ခုတည်းနဲ့ လုပ်ပါတယ်။ Repository ထဲမှာ Commit မလုပ်ပါဘူး။ Timestamp ကို Writer အားလုံး မပြင်ရင် ပြောင်းလဲမှုတိုင်း ဖမ်းနိုင်မှာမဟုတ်ပါဘူး။ ဒီစစ်ချက်က Service ဖတ်တဲ့အချိန်ကစပြီးသာ ကာကွယ်ပါတယ်။ Client ရဲ့ အရင်ဖွင့်ထားတဲ့ Screen အထိ စစ်ချင်ရင် Version နဲ့ If-Match ကို ထပ်စဉ်းစားပါ။

### ၅၉.၇။ Registration နဲ့ လက်တွေ့စမ်းသပ်ခြင်း

`Program.cs` မှာ `using AuthCourse.Api.Features.Users;` ရှိကြောင်း စစ်ပြီး Build မတိုင်ခင် ထည့်ပါ။

```csharp
builder.Services.AddScoped<UserStatusRepository>();
builder.Services.AddScoped<ChangeUserStatusService>();
```

Admin Token နဲ့ `PATCH /api/users/10/status` ကို စမ်းပါ။ 10 နေရာမှာ Lab အတွက် ဖန်တီးထားတဲ့ ACTIVE USER ID သုံးပါ။

```json
{ "status": "SUSPENDED" }
```

ပထမအကြိမ်မှာ 200 နဲ့ အောက်ပါ Response ရသင့်ပါတယ်။

```json
{ "userId": 10, "previousStatus": "ACTIVE", "currentStatus": "SUSPENDED", "changed": true }
```

Request မပို့ခင်၊ ပထမအကြိမ်ပို့ပြီးနောက်နဲ့ ထပ်ပို့ပြီးနောက် နှိုင်းယှဉ်ပါ။

```sql
SELECT id, role, account_type, status, updated_at, failed_login_attempts, locked_until
FROM public.users WHERE id = 10;
```

| စမ်းသပ်ချက် | မျှော်မှန်းချက် |
|---|---|
| SUSPENDED ထပ်ပို့ | 200၊ changed false၊ updated_at တူ |
| ဆိုင်းငံ့ထားသူ Login ပြန်ဝင် | 401 |
| ACTIVE ပြန်ပို့ | 200၊ Lockout နဲ့ Account Type မပြောင်း |
| STAFF Token နဲ့ PATCH | 403 |
| ကိုယ်တိုင် သို့မဟုတ် အခြား Admin ကို ပြောင်း | 403 |
| မရှိတဲ့ Positive ID | 404 |
| Status null၊ PAUSED သို့မဟုတ် ID 0 | 400 |
| စမ်းသပ်အကောင့်သီးသန့်ကို BLOCKED လုပ်ပြီး ACTIVE ပြန်ပို့ | 200 ပြီးရင် 409 |

Concurrency စမ်းဖို့ `TryChangeStatusAsync` မခေါ်ခင် Breakpoint ထားပါ။ ACTIVE ကနေ SUSPENDED ပြောင်းမယ့် Request ရပ်နေချိန် သီးခြား SQL Session မှာ အောက်ပါ Statement ကို Run ပြီး Commit ဖြစ်ကြောင်း စစ်ပါ။

```sql
UPDATE public.users SET updated_at = clock_timestamp() WHERE id = 10;
```

Resume လုပ်ရင် 409 ရပြီး Status က ACTIVE ပဲ ကျန်သင့်ပါတယ်။ အမြဲ 409 ဖြစ်နေရင် `UpdatedAt` Mapping နဲ့ DB Timestamp ကို စစ်ပါ။

### ၅၉.၈။ လေ့ကျင့်ခန်းနဲ့ အနှစ်ချုပ်

Status သုံးမျိုးကို အတွဲ ၉ တွဲ စမ်းပြီး `UNKNOWN → UNKNOWN` ကိုပါ စမ်းပါ။ ခွင့်ပြုတဲ့အတွဲ ၇ တွဲ ရသင့်ပါတယ်။ BLOCKED ပြန်ဖွင့်ဖို့ လုပ်ငန်းက တောင်းဆိုရင် ဘယ်သူက အတည်ပြုပေးမလဲ၊ ဘာတွေ မှတ်တမ်းတင်မလဲ စဉ်းစားပါ။

Account Status ပြောင်းခြင်း၊ Login Lockout နဲ့ Token သက်တမ်းက သီးခြားအလုပ်လုပ်ပါတယ်။ Login အသစ်ကို ပိတ်ပြီးသော်လည်း ထုတ်ပြီးသား JWT ကို ဘယ်လိုစစ်မလဲဆိုတာ Chapter 60 မှာ ဆက်လုပ်ပါမယ်။

### ၅၉.၉။ ကိုးကားချက်

- [PostgreSQL — Row-level locks](https://www.postgresql.org/docs/current/explicit-locking.html)
- [PostgreSQL — WITH queries](https://www.postgresql.org/docs/current/queries-with.html)
- [RFC 9110 — Conflict](https://www.rfc-editor.org/rfc/rfc9110.html#section-15.5.10)

**စမ်းသပ်မှုမှတ်ချက်** — .NET 10 နဲ့ PostgreSQL မှာ Build / Run မစမ်းရသေးပါ။ Lab ရလဒ်တွေက မျှော်မှန်းချက်တွေ ဖြစ်ပါတယ်။

---

[Chapter 58](./58-Chapter%2058.md) | [Table of Contents](./00-Tableof_Contents.md) | [Chapter 60](./60-Chapter%2060.md)
