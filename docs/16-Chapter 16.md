## သင်ခန်းစာ ၁၆ — Transactions၊ Commit နဲ့ Rollback

ဒီအခန်းမှာ **Database အလုပ်အဆင့်တွေကို အစုတစ်ခုအဖြစ် သတ်မှတ်ပြီး အားလုံးအောင်မြင်မှ သိမ်းခြင်း** ကို လေ့လာမယ်။

AuthCourse ဥပမာက—

> Login အောင်မြင်တဲ့အခါ Session ဖန်တီးမယ်။ အဲဒီ Session အတွက် Refresh Token သိမ်းမယ်။ နှစ်ခုလုံးအောင်မြင်မှ အတည်ပြုမယ်။

### ၁။ Concept — Transaction ဘာကြောင့်လိုသလဲ

ဒီအဆင့်နှစ်ခုကို စဉ်းစားပါ—

1. Session Insert အောင်မြင်တယ်။
2. Refresh Token Insert မှာ Error ဖြစ်တယ်။

Statement တစ်ခုချင်း သီးခြား Commit ဖြစ်နေရင် Session ရှိပေမယ့် Token မရှိတဲ့ အလယ်တန်းအခြေအနေ ကျန်နိုင်တယ်။

Transaction တစ်ခုထဲမှာ လုပ်ထားရင်—

| အခြေအနေ                               | လုပ်ဆောင်ချက် |
| ------------------------------------- | ------------- |
| Session နဲ့ Token နှစ်ခုလုံးအောင်မြင် | `COMMIT`      |
| တစ်ခုခုမအောင်မြင်                     | `ROLLBACK`    |

**Transaction က ဘယ်အလုပ်တွေ အတူအောင်မြင်ရမလဲဆိုတာ ကိုယ်စားမဆုံးဖြတ်ပေးပါဘူး။** အဲဒီ Business Boundary ကို ကိုယ်က သတ်မှတ်ပေးရတယ်။

### ၂။ Commands သုံးခု

```sql
BEGIN;
```

Transaction စတင်တယ်။

```sql
COMMIT;
```

Transaction ထဲက Changes တွေကို အတည်ပြုတယ်။

```sql
ROLLBACK;
```

မပြီးသေးတဲ့ Transaction ထဲက Changes တွေကို ပယ်ဖျက်တယ်။ [postgresql.org](https://www.postgresql.org/docs/current/sql-rollback.html?utm_source=chatgpt.com)

အခြေခံပုံစံ—

```sql
BEGIN;

-- Related database operations

COMMIT;
```

မအောင်မြင်ရင် `COMMIT` အစား `ROLLBACK` လုပ်မယ်။

### ၃။ ACID ကို အခြေခံနားလည်မယ်

| အချက်           | အဓိပ္ပါယ်                                                                                            |
| --------------- | ---------------------------------------------------------------------------------------------------- |
| **Atomicity**   | Transaction တစ်ခုအဖြစ် Changes အားလုံးအတည်ပြု၊ သို့မဟုတ် ပယ်ဖျက်                                     |
| **Consistency** | သတ်မှတ်ထားတဲ့ Data Rules တွေ မချိုးဖောက်တဲ့အခြေအနေကို ထိန်း                                          |
| **Isolation**   | Concurrent Transactions တွေကြား မြင်ရပုံနဲ့ ထိတွေ့မှုကို စီမံ                                        |
| **Durability**  | အောင်မြင်စွာ Commit လုပ်ထားတဲ့ Changes ကို သတ်မှတ်ထားတဲ့ Durability Configuration အတိုင်း ထိန်းသိမ်း |

Consistency ဆိုတာ Database က Business Rules အားလုံးကို အလိုအလျောက်သိတယ်လို့ မဆိုလိုပါဘူး။ Constraints နဲ့ Application Logic မှန်ဖို့ လိုတယ်။

### ၄။ Architecture — Transaction က Connection နဲ့ ဆက်နေတယ်

ဒီအခန်းမှာ—

**pgAdmin Connection တစ်ခု → Transaction တစ်ခု → SQL Statements အများကြီး**

ပုံစံနဲ့ လုပ်မယ်။

နောက် Dapper မှာလည်း Transaction ထဲပါမယ့် Commands တွေက **တူညီတဲ့ Connection နဲ့ Transaction** ကို အသုံးပြုရမယ်။

Repository တစ်ခုစီက Connection အသစ်ဖွင့်ပြီး ကိုယ့်ဘာသာ Commit လုပ်နေရင် Service က လိုချင်တဲ့ Atomic Operation မဖြစ်နိုင်တော့ဘူး။

ဒါကြောင့် နောက်ပိုင်း—

- `DbSession` က Shared Connection / Transaction ကို ထိန်းမယ်။
- Unit of Work က Begin / Commit / Rollback ကို စီမံမယ်။
- Repositories က SQL အလုပ်လုပ်ပေးမယ်။

### ၅။ Autocommit ဆိုတာဘာလဲ

Explicit Transaction မစဘဲ Statements တွေကို တစ်ခုချင်း Run တဲ့ ပုံမှန် Autocommit အခြေအနေမှာ Statement တစ်ခုအောင်မြင်ပြီးတိုင်း Commit ဖြစ်တယ်။

ဥပမာ သီးခြား Execute လုပ်ထားတဲ့—

```sql
INSERT INTO ...;
```

နဲ့—

```sql
INSERT INTO ...;
```

နှစ်ခုထဲက ဒုတိယတစ်ခု Error ဖြစ်လည်း ပထမတစ်ခု Commit ပြီးသားဆို ပြန်မပျောက်ဘူး။

**ဒီ Lab မှာ pgAdmin Autocommit ကို ဖွင့်ထားပြီး `BEGIN` / `COMMIT` / `ROLLBACK` ကို Explicit အသုံးပြုမယ်။** Statements တွေကို ပြထားတဲ့အစဉ်အတိုင်း တစ်ခုချင်းရွေး Run ပါ။

### ၆။ Demo Tables ပြင်ဆင်မယ်

`authcourse` Database ရဲ့ Query Tool အသစ်တစ်ခုဖွင့်ပါ။ တစ်ခန်းလုံး တူညီတဲ့ Connection သုံးမယ်။

အောက်က Setup ကို **Transaction Demo မစခင် သီးခြား Run** ပါ—

```sql
CREATE TEMP TABLE tx_sessions_demo
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    device_name TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TEMP TABLE tx_refresh_tokens_demo
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    session_id BIGINT NOT NULL
        REFERENCES tx_sessions_demo(id),
    token_hash TEXT NOT NULL UNIQUE,
    expires_at TIMESTAMPTZ NOT NULL
);
```

ဒီ Schema က Transaction လေ့ကျင့်ဖို့ အရိုးရှင်းဆုံးပုံစံပါ။ Final Session Table ရဲ့ `user_id` စတဲ့ Fields မထည့်သေးပါဘူး။

`token_hash` ထဲမှာလည်း **တကယ့် Token Hash မဟုတ်တဲ့ Demo Labels** သုံးမယ်။

### ၇။ ပထမဆုံး `ROLLBACK` စမ်းမယ်

**အဆင့် ၁ — Transaction စပါ**

```sql
BEGIN;
```

**အဆင့် ၂ — Session ထည့်ပါ**

```sql
INSERT INTO tx_sessions_demo (device_name)
VALUES ('Rollback Demo')
RETURNING id, device_name;
```

**အဆင့် ၃ — Transaction အတွင်း ပြန်ဖတ်ပါ**

```sql
SELECT id, device_name
FROM tx_sessions_demo
WHERE device_name = 'Rollback Demo';
```

Row ကို မြင်ရမယ်။ **ကိုယ့် Transaction ထဲမှာ ကိုယ်ရေးထားတဲ့ Changes ကို ကိုယ်ဖတ်နိုင်တယ်။**

ဒါပေမယ့် Row မြင်ရတာနဲ့ Commit ဖြစ်ပြီးပြီလို့ မဆိုနိုင်ပါဘူး။

**အဆင့် ၄ — ပယ်ဖျက်ပါ**

```sql
ROLLBACK;
```

**အဆင့် ၅ — ပြန်စစ်ပါ**

```sql
SELECT id, device_name
FROM tx_sessions_demo
WHERE device_name = 'Rollback Demo';
```

Zero Rows ဖြစ်ရမယ်။

### ၈။ `COMMIT` စမ်းမယ်

တစ်ဆင့်ချင်း Run ပါ—

```sql
BEGIN;
```

```sql
INSERT INTO tx_sessions_demo (device_name)
VALUES ('Commit Demo')
RETURNING id, device_name;
```

```sql
COMMIT;
```

ပြီးရင်—

```sql
SELECT id, device_name
FROM tx_sessions_demo
WHERE device_name = 'Commit Demo';
```

Row ဆက်ရှိမယ်။

ဒီနေရာမှာ Temporary Table ဖြစ်လို့ Connection ပိတ်ရင် Table ကိုယ်တိုင် ပျောက်မယ်။ ဒါက `COMMIT` မအောင်မြင်တာ မဟုတ်ပါဘူး။ **Temporary Table Lifetime နဲ့ Transaction Commit က သီးခြားအရာတွေပါ။**

### ၉။ Session နဲ့ Token ကို Transaction တစ်ခုထဲ သိမ်းမယ်

Session Insert က ရလာတဲ့ ID ကို Token Insert မှာ သုံးရမယ်။

pgAdmin မှာ Variables မလိုဘဲ စမ်းနိုင်ဖို့ `WITH ... RETURNING` သုံးမယ်—

```sql
BEGIN;
```

```sql
WITH new_session AS
(
    INSERT INTO tx_sessions_demo (device_name)
    VALUES ('Android Login')
    RETURNING id
)
INSERT INTO tx_refresh_tokens_demo
(
    session_id,
    token_hash,
    expires_at
)
SELECT
    id,
    'demo-hash-success-01',
    CURRENT_TIMESTAMP + INTERVAL '7 days'
FROM new_session
RETURNING id, session_id, token_hash;
```

```sql
COMMIT;
```

ဒီမှာ—

1. `new_session` က Session ထည့်ပြီး ID ပြန်ပေးတယ်။
2. အဲဒီ ID ကို Token ရဲ့ `session_id` အဖြစ် သုံးတယ်။
3. ပြီးရင် Commit လုပ်တယ်။

အဲဒီ `WITH` Statement ကိုယ်တိုင်ကလည်း Statement တစ်ခုအဖြစ် Atomic ဖြစ်တယ်။ နောက် C# မှာတော့ Session Insert နဲ့ Token Insert ကို Methods သီးခြားခေါ်ပြီး Transaction တစ်ခု Share လုပ်တဲ့ပုံစံ သင်မယ်။

စစ်မယ်—

```sql
SELECT
    s.id AS session_id,
    s.device_name,
    t.id AS token_id,
    t.token_hash
FROM tx_sessions_demo AS s
INNER JOIN tx_refresh_tokens_demo AS t
    ON t.session_id = s.id
WHERE t.token_hash = 'demo-hash-success-01';
```

Session နဲ့ Token နှစ်ခုလုံး တွေ့ရမယ်။

### ၁၀။ Transaction အတွင်း Error ဖြစ်အောင် စမ်းမယ်

အခု **Session Insert အောင်မြင်ပြီး နောက် Statement Error ဖြစ်တဲ့အခါ** ကို စမ်းမယ်။

**အဆင့် ၁**

```sql
BEGIN;
```

**အဆင့် ၂ — Session အရင်ထည့်ပါ**

```sql
INSERT INTO tx_sessions_demo (device_name)
VALUES ('Failed Login Demo')
RETURNING id;
```

**အဆင့် ၃ — ရည်ရွယ်ချက်ရှိရှိ Error ဖန်တီးပါ**

```sql
INSERT INTO tx_refresh_tokens_demo
(
    session_id,
    token_hash,
    expires_at
)
VALUES
(
    NULL,
    'demo-invalid-token',
    CURRENT_TIMESTAMP + INTERVAL '7 days'
);
```

`session_id` က `NOT NULL` ဖြစ်လို့ Error တက်မယ်။

**အဆင့် ၄ — Error ပြီးနောက် Query စမ်းပါ**

```sql
SELECT COUNT(*)
FROM tx_sessions_demo;
```

ဒီလို Error ရနိုင်တယ်—

```text
current transaction is aborted,
commands ignored until end of transaction block
```

PostgreSQL Transaction က **Failed / Aborted State** ဝင်နေလို့ပါ။

**အဆင့် ၅ — Transaction ကို ရှင်းပါ**

```sql
ROLLBACK;
```

**အဆင့် ၆ — အရင် Session ပါ ပျောက်မပျောက် စစ်ပါ**

```sql
SELECT id, device_name
FROM tx_sessions_demo
WHERE device_name = 'Failed Login Demo';
```

Zero Rows ဖြစ်ရမယ်။

**Error ဖြစ်တဲ့ Statement တစ်ခုတည်းကို ပယ်ဖျက်ပြီး ရှေ့က Changes ကို Commit ဆက်လုပ်နိုင်တာ မဟုတ်ပါဘူး။** ပုံမှန် Error ဖြစ်ပြီးနောက် Full Rollback သို့မဟုတ် သင့်တော်တဲ့ Savepoint Recovery လိုတယ်။ [postgresql.org](https://www.postgresql.org/docs/18/tutorial-transactions.html?utm_source=chatgpt.com)

### ၁၁။ Zero Rows က Transaction ကို Fail မဖြစ်စေဘူး

ဒီ Statement—

```sql
UPDATE tx_sessions_demo
SET device_name = 'Changed'
WHERE id = -1;
```

က Row မရှိလို့ `UPDATE 0` ဖြစ်နိုင်တယ်။ ဒါက SQL Error မဟုတ်လို့ Transaction က ဆက်အလုပ်လုပ်နိုင်တယ်။

အလားတူ—

```sql
INSERT INTO ...
SELECT ...
WHERE ...;
```

မှာ `SELECT` က Zero Rows ရရင် Insert မဖြစ်ဘဲ Statement အောင်မြင်နိုင်တယ်။

ဒါကြောင့် Service မှာ—

- Row တစ်ခု မဖြစ်မနေ Update ဖြစ်ရမလား။
- Token တစ်ခု မဖြစ်မနေ ရရမလား။
- Zero Rows ကို Business Failure လို့ သတ်မှတ်မလား။

ဆိုတာ စစ်ပေးရမယ်။

**Transaction က Business Failure ကို အလိုအလျောက်မသိပါဘူး။**

### ၁၂။ `SAVEPOINT` — Transaction တစ်စိတ်တစ်ပိုင်း ပြန်ပယ်ခြင်း

Savepoint က Transaction အတွင်း ပြန်သွားနိုင်တဲ့ Mark ပါ။

ဥပမာ—

```sql
BEGIN;
```

```sql
INSERT INTO tx_sessions_demo (device_name)
VALUES ('Savepoint Original');
```

```sql
SAVEPOINT before_name_change;
```

```sql
UPDATE tx_sessions_demo
SET device_name = 'Savepoint Changed'
WHERE device_name = 'Savepoint Original';
```

အဲဒီ Rename ကို မလိုချင်တော့ဘူးဆိုရင်—

```sql
ROLLBACK TO SAVEPOINT before_name_change;
```

ပြီးရင်—

```sql
COMMIT;
```

Result စစ်ပါ—

```sql
SELECT id, device_name
FROM tx_sessions_demo
WHERE device_name IN
(
    'Savepoint Original',
    'Savepoint Changed'
);
```

`Savepoint Original` Row ဆက်ရှိမယ်။ Savepoint နောက်က Rename ကိုပဲ ပယ်ဖျက်ထားတာပါ။

**Savepoint က သီးခြား Commit မဟုတ်ပါဘူး။** နောက်ဆုံး Full Transaction ကို `ROLLBACK` လုပ်ရင် Savepoint မတိုင်ခင် Changes တွေပါ ပျောက်မယ်။

Auth Login လို Session နဲ့ Token နှစ်ခုလုံးလိုတဲ့ Flow မှာ Token Error ကို Savepoint နဲ့ကျော်ပြီး Session ပဲ Commit လုပ်ဖို့ မသုံးသင့်ပါဘူး။ Business Requirement အတိုင်း Atomic Boundary ထိန်းမယ်။

### ၁၃။ Isolation — တစ်ခြား Request တွေနဲ့ ဘယ်လိုဆက်နွယ်သလဲ

Transaction ရှိတာနဲ့ Requests အားလုံး တစ်ခုချင်းစီ အလိုအလျောက်အလှည့်ကျလုပ်တယ်လို့ မဆိုနိုင်ပါဘူး။

PostgreSQL ရဲ့ ပုံမှန် `Read Committed` မှာ—

- အခြား Transaction ရဲ့ Uncommitted Changes ကို မဖတ်ဘူး။
- Statement တစ်ခုချင်းစီက စတင်ချိန်မှာ Commit ဖြစ်ပြီးသား Data ကို မြင်တယ်။
- Transaction တစ်ခုအတွင်း SELECT နှစ်ကြိမ်ကြား အခြားသူ Commit လုပ်လိုက်ရင် Result ပြောင်းနိုင်တယ်။

AuthCourse မှာ နောက်တွေ့မယ့်ပြဿနာက—

> Refresh Token တစ်ခုကို Requests နှစ်ခုက တစ်ပြိုင်နက် သုံးလာရင် ဘယ်သူတစ်ယောက်ပဲ အောင်မြင်စေမလဲ။

ဒါကို **Transaction တစ်ခုထည့်ရုံနဲ့ အမြဲမလုံလောက်ပါဘူး။** Row Locks၊ Conditional Updates နဲ့ Affected Rows စစ်ခြင်းတို့ကို တွဲသုံးရမယ်။

### ၁၄။ Rollback လုပ်ပြီး ID က ဘာကြောင့်ကျော်သွားသလဲ

Identity IDs ထုတ်ပေးရာမှာ အသုံးပြုတဲ့ Sequence တန်ဖိုးတွေက Rollback လုပ်လို့ အရင်တန်ဖိုးကို မပြန်သွားနိုင်ပါဘူး။

ဥပမာ—

1. Session ID `10` ထွက်တယ်။
2. Transaction Rollback လုပ်တယ်။
3. နောက် Insert မှာ `11` ထွက်နိုင်တယ်။

ဒါက ပုံမှန်ပါ။

**ID Gaps က Transaction Failure အထောက်အထား မဟုတ်သလို Row Count လည်း မဟုတ်ပါဘူး။**

### ၁၅။ Database Transaction က ဘာတွေကို မပယ်ဖျက်နိုင်ဘူးလဲ

ဒီ Flow ကို ကြည့်ပါ—

1. Database Update လုပ်တယ်။
2. Email ပို့တယ်။
3. နောက် Database Statement Error ဖြစ်တယ်။
4. Rollback လုပ်တယ်။

Database Changes ကို ပယ်ဖျက်နိုင်ပေမယ့် **ပို့ပြီးသား Email ကို မပြန်ယူနိုင်ပါဘူး။**

အလားတူ—

- HTTP API Calls
- File Writes
- Client ဆီ ပို့ပြီးသား Response
- ပြင်ပ Payment Operations

တို့ကို Local Database Rollback က အလိုအလျောက် Undo မလုပ်ပေးပါဘူး။

နောက် Email / Background Work ပါလာရင် Commit နဲ့ ပြင်ပ Side Effects ကို ချိတ်ဆက်စီမံမယ်။

### ၁၆။ Transaction ကို တိုတိုထားမယ်

Transaction ထဲမှာ—

- User Input စောင့်ခြင်း
- အချိန်ကြာတဲ့ ပြင်ပ HTTP Call
- မလိုအပ်တဲ့ Delay
- မဆိုင်တဲ့ အလုပ်အများကြီး

မထည့်သင့်ပါဘူး။

ကြာလေလေ Connection နဲ့ Locks တွေ ပိုကြာကြာကိုင်ထားနိုင်ပြီး အခြား Requests ကို ထိခိုက်နိုင်တယ်။

နောက် Auth Implementation မှာ Expensive Password Verification လိုအလုပ်ကို ဘယ်နေရာထားမလဲနဲ့ Account State ပြန်စစ်ဖို့လိုမလိုကို သီးခြားစီမံမယ်။

### ၁၇။ C# မှာ သုံးမယ့် Flow

အောက်က Code က **နောက်ပိုင်းရေးမယ့် Flow ကို မြင်ဖို့ အကြမ်းပုံစံ** ဖြစ်တယ်။ အခု Project ထဲ ထည့်ဖို့ မလိုသေးပါဘူး။

```csharp
await unitOfWork.BeginTransactionAsync(cancellationToken);

try
{
    var sessionId = await sessionRepository.CreateAsync(
        session,
        cancellationToken);

    await refreshTokenRepository.CreateAsync(
        sessionId,
        tokenHash,
        cancellationToken);

    await unitOfWork.CommitAsync(cancellationToken);
}
catch
{
    // Request token Cancel ဖြစ်နေလည်း Cleanup လုပ်နိုင်ဖို့
    // Rollback ကို သီးခြား Cleanup Policy နဲ့ လုပ်မယ်။
    await RollbackSafelyAsync();

    throw;
}
```

နောက် Unit of Work အခန်းမှာ—

- Same Connection / Transaction Share လုပ်ပုံ
- Rollback Fail ဖြစ်တဲ့အခါ Original Error မပျောက်စေပုံ
- Disposal နဲ့ Cancellation Handling

ကို အပြည့်အစုံရေးမယ်။

**Commit အောင်မြင်ပြီးမှ Client ဆီ Success Result ပြန်ပို့မယ်။** ဒါပေမယ့် Commit အချိန် Connection ပြတ်ရင် Outcome မသေချာနိုင်တဲ့ အခြေအနေရှိလို့ Blind Retry မလုပ်ရပါဘူး။

### ၁၈။ Practical Exercises

**လေ့ကျင့်ခန်း ၁**

Session တစ်ခုကို Transaction အတွင်းထည့်၊ SELECT နဲ့မြင်ကြောင်းစစ်၊ Rollback လုပ်ပြီး မရှိတော့ကြောင်းစစ်ပါ။

**လေ့ကျင့်ခန်း ၂**

Session တစ်ခု ထည့်ပြီးနောက် `SELECT 1 / 0;` နဲ့ Error ဖန်တီးပါ။ နောက် Query ဘာကြောင့် Run မရသလဲ စစ်ပြီး `ROLLBACK` နဲ့ ပြန်ရှင်းပါ။

**လေ့ကျင့်ခန်း ၃**

Transaction တစ်ခုထဲမှာ မရှိတဲ့ ID ကို UPDATE လုပ်လို့ Zero Rows ဖြစ်တယ်။ Database က အလိုအလျောက် Rollback လုပ်မလား။

**လေ့ကျင့်ခန်း ၄**

Database Rollback က ပို့ပြီးသား Email ကို ပြန်ပယ်ဖျက်နိုင်သလား။

### ၁၉။ Common Mistakes

| မှားလေ့ရှိတာ                                   | မှန်ကန်တဲ့နားလည်မှု                                        |
| ---------------------------------------------- | ---------------------------------------------------------- |
| `RETURNING` Result ရရင် Commit ပြီးပြီထင်      | Explicit Transaction မှာ Commit မလုပ်ရသေးနိုင်             |
| Error ပြီး SELECT ဆက် Run                      | Aborted Transaction ကို Rollback နဲ့ရှင်း                  |
| Zero Affected Rows ကို SQL Error ထင်           | Service က Business Meaning စစ်ရမယ်                         |
| Repository တစ်ခုစီ ကိုယ့်ဘာသာ Commit           | Service Operation တစ်ခုရဲ့ Transaction ကို Share           |
| Rollback က ID Sequence ပြန်လျှော့              | IDs ကျော်နိုင်                                             |
| Transaction ရှိရင် Race Conditions အကုန်ပျောက် | Locks / Conditional Writes လိုနိုင်                        |
| Commit ပြီးမှ Rollback လုပ်ရင် ပြန်ရမယ်ထင်     | Commit ပြီးသား Changes ကို အဲဒီ Rollback နဲ့ ပြန်မပယ်နိုင် |
| Query Tool မှာ `BEGIN` ဖွင့်ထားပြီး မေ့        | စမ်းပြီးတိုင်း Commit / Rollback နဲ့ အဆုံးသတ်              |

လေ့ကျင့်ခန်း ၃ ရဲ့အဖြေက **အလိုအလျောက် Rollback မလုပ်ဘူး** ဖြစ်တယ်။ လေ့ကျင့်ခန်း ၄ ကတော့ **Email ကို မပယ်ဖျက်နိုင်ဘူး** ဖြစ်တယ်။
