## သင်ခန်းစာ ၁၂ — PostgreSQL Data Types နဲ့ `TIMESTAMPTZ`

ဒီအခန်းမှာ **Column တစ်ခုအတွက် ဘယ် Data Type ရွေးမလဲ၊ Login Time နဲ့ Token Expiry ကို ဘယ်လိုမှန်ကန်စွာ သိမ်းမလဲ** ဆိုတာ သင်မယ်။

အထူးအရေးကြီးတာက—

> **Auth System ရဲ့ အဖြစ်အပျက်အချိန်တွေကို `TIMESTAMPTZ` နဲ့ သိမ်းပြီး .NET ဘက်မှာ UTC ကို အသုံးပြုမယ်။**

### ၁။ Concept — Data Type ဘာကြောင့်လိုသလဲ

Column တစ်ခုရဲ့ Data Type က—

- ဘယ်လိုတန်ဖိုးတွေ လက်ခံမလဲ။
- ဘယ်လိုနှိုင်းယှဉ်မလဲ။
- ဘယ်လိုတွက်ချက်နိုင်မလဲ။

ဆိုတာ သတ်မှတ်ပေးတယ်။

ဥပမာ—

```text
failed_login_attempts = 3
```

က Number ဖြစ်လို့ တစ်တိုးနိုင်တယ်။

```text
phone_number = "09123456789"
```

က Identifier ဖြစ်လို့ Text နဲ့ သိမ်းမယ်။ Phone Number ကို ပေါင်း၊ နှုတ်လုပ်ဖို့ မရည်ရွယ်ပါဘူး။

### ၂။ AuthCourse မှာ အသုံးများမယ့် Types

| PostgreSQL Type | အသုံးပြုမယ့် Data                      | ပုံမှန် C# Type   |
| --------------- | -------------------------------------- | ----------------- |
| `BIGINT`        | User ID၊ Session ID                    | `long`            |
| `INTEGER`       | Failed Login Attempts                  | `int`             |
| `TEXT`          | Phone၊ Name၊ Password Hash             | `string`          |
| `BOOLEAN`       | Yes / No အခြေအနေ                       | `bool`            |
| `DATE`          | ရက်စွဲသက်သက်                           | `DateOnly`        |
| `TIMESTAMP`     | Time Zone မပါတဲ့ Date/Time             | `DateTime`        |
| `TIMESTAMPTZ`   | အချိန်တစ်ခုကို တိတိကျကျ ရည်ညွှန်းခြင်း | UTC `DateTime`    |
| `INTERVAL`      | အချိန်ကြာချိန်                         | အသုံးပြုပုံအလိုက် |
| `UUID`          | UUID Identifier                        | `Guid`            |
| `NUMERIC`       | တိကျတဲ့ Decimal တန်ဖိုး                | `decimal`         |

ဒီ Mapping တွေက အခြေခံနားလည်ဖို့ပါ။ Dapper နဲ့ Npgsql အသုံးပြုတဲ့အခါ Type Mapping ကို ဆက်လေ့လာမယ်။

### ၃။ Architecture — အချိန် Data စီးဆင်းပုံ

ကျွန်တော်တို့ Auth Project မှာ—

| နေရာ                     | အသုံးပြုမယ့်ပုံစံ                         |
| ------------------------ | ----------------------------------------- |
| .NET Server Logic        | UTC အချိန်                                |
| PostgreSQL Event Columns | `TIMESTAMPTZ`                             |
| API JSON                 | UTC / Explicit Offset ပါတဲ့ Date-Time     |
| React / Flutter UI       | User အတွက် သင့်တော်တဲ့ Local Time ပြခြင်း |

ဥပမာ Login အချိန်ကို Database ထဲ သိမ်းတာနဲ့ User Screen မှာ မြန်မာအချိန်ပြတာကို ခွဲစဉ်းစားမယ်။

**သိမ်းထားတဲ့အချိန်တစ်ခုကို မြန်မာ၊ Singapore၊ UTC ပုံစံအမျိုးမျိုးနဲ့ ပြနိုင်တယ်။**

### ၄။ Integer Types

အသုံးများတဲ့ Integer Types—

| Type       | Storage | အသုံးများပုံ                   |
| ---------- | ------- | ------------------------------ |
| `SMALLINT` | 2 bytes | သေးငယ်တဲ့ ကိန်းပြည့်           |
| `INTEGER`  | 4 bytes | Counters နဲ့ ပုံမှန်ကိန်းပြည့် |
| `BIGINT`   | 8 bytes | ကြီးမားတဲ့ IDs                 |

AuthCourse မှာ—

```sql
id BIGINT
```

နဲ့—

```sql
failed_login_attempts INTEGER
```

သုံးမယ်။

**Data Type က Positive ဖြစ်ရမယ်ဆိုတဲ့ Rule မသတ်မှတ်ပေးပါဘူး။** `INTEGER` မှာ Negative Values လည်း ဝင်နိုင်တယ်။ Attempts မနုတ်စေချင်ရင် နောက် Constraints အခန်းမှာ `CHECK` ထည့်မယ်။

### ၅။ `TEXT` နဲ့ `VARCHAR(n)`

```sql
display_name TEXT
```

က Length Limit ကို ဒီ Type Declaration မှာ မသတ်မှတ်ထားဘူး။

```sql
display_name VARCHAR(100)
```

က Characters ၁၀၀ ထက် မကျော်စေဖို့ သတ်မှတ်ထားတယ်။

AuthCourse မှာ Phone၊ Name၊ Hash စတဲ့ Columns အတွက် `TEXT` ကို အသုံးပြုပြီး လိုအပ်တဲ့ Length Rules ကို Validation / Constraints နဲ့ ရှင်းလင်းစွာ ထိန်းနိုင်တယ်။

**Password Hash ကို မူရင်း Password အရှည်နဲ့ ချိတ်ပြီး Column Size မရွေးပါနဲ့။** Hash Format နဲ့ Algorithm အလိုက် သိမ်းမယ့် စာသားအရှည် ကွာနိုင်တယ်။

Phone Number—

```sql
phone_number TEXT
```

ပုံစံက ရှေ့ဆုံး `0` နဲ့ `+` တို့ကို ထိန်းထားနိုင်တယ်။

### ၆။ `BOOLEAN` နဲ့ `NULL`

```sql
is_active BOOLEAN
```

မှာ—

```sql
TRUE
FALSE
NULL
```

သုံးမျိုး ရှိနိုင်တယ်။ `NOT NULL` ထည့်ရင် `NULL` ကို တားနိုင်တယ်။

```sql
is_active BOOLEAN NOT NULL DEFAULT TRUE
```

ဒီမှာ—

- Value မပေးရင် Default `TRUE`
- `NULL` ပေးရင် Reject
- `FALSE` ပေးရင် လက်ခံ

**Default Value ရှိတာနဲ့ Explicit `NULL` ကို အလိုအလျောက် အစားထိုးပေးတာ မဟုတ်ပါဘူး။**

AuthCourse ရဲ့ Account Status က Active၊ Suspended၊ Blocked သုံးမျိုးရှိလို့ Boolean တစ်ခုတည်းထက် Status Field က ပိုရှင်းမယ်။

### ၇။ `NUMERIC` — တိကျတဲ့ Decimal

```sql
amount NUMERIC(12, 2)
```

ဆိုတာ—

- စုစုပေါင်း Digits ၁၂ လုံး
- Decimal နောက် ၂ လုံး

သတ်မှတ်တာပါ။

ဥပမာ—

```text
12345.67
```

ငွေကြေးလို တိကျတဲ့ Decimal Arithmetic လိုတဲ့နေရာမှာ `NUMERIC` အသုံးဝင်တယ်။ AuthCourse အဓိက Schema မှာ Amount မပါသေးပေမယ့် နောက် Business API ရေးတဲ့အခါ အသုံးဝင်မယ်။

### ၈။ `DATE`၊ `TIMESTAMP` နဲ့ `TIMESTAMPTZ`

| Type          | ကိုယ်စားပြုတာ                      | ဥပမာ                  |
| ------------- | ---------------------------------- | --------------------- |
| `DATE`        | ရက်စွဲသက်သက်                       | မွေးနေ့               |
| `TIMESTAMP`   | Time Zone မသတ်မှတ်ထားတဲ့ Date/Time | Local Wall-clock Time |
| `TIMESTAMPTZ` | တိကျတဲ့ အချိန်တစ်ခု — Instant      | Login ဖြစ်တဲ့အချိန်   |

ဥပမာ မွေးနေ့—

```sql
DATE '1992-11-21'
```

မှာ နာရီနဲ့ Time Zone မလိုပါဘူး။

ဒါပေမယ့်—

> ဒီ Refresh Token ဘယ်အချိန် Expire ဖြစ်မလဲ။

ဆိုတာက Time Zone ကွာတဲ့စက်တွေမှာလည်း တူညီတဲ့ အချိန်ကို ရည်ညွှန်းရမယ်။ ဒါကြောင့် `TIMESTAMPTZ` သုံးမယ်။

`TIMESTAMPTZ` က `TIMESTAMP WITH TIME ZONE` ရဲ့ အတိုကောက်ဖြစ်တယ်။

### ၉။ `TIMESTAMPTZ` က မူရင်း Time Zone သိမ်းပေးသလား

**မူရင်း Time Zone အမည်နဲ့ Offset ကို ဆက်မသိမ်းပါဘူး။**

PostgreSQL က Input ကို UTC အချိန်တစ်ခုအဖြစ် ပြောင်းသိမ်းပြီး Output ပြတဲ့အခါ လက်ရှိ Connection ရဲ့ `TimeZone` Setting အတိုင်း ပြန်ပြတယ်။ [postgresql.org](https://www.postgresql.org/docs/current/datatype-datetime.html?utm_source=chatgpt.com)

ဥပမာ—

```text
2026-10-12 09:00:00+06:30
```

နဲ့—

```text
2026-10-12 02:30:00+00:00
```

က **တူညီတဲ့ အချိန်တစ်ခု** ပါ။

| ပြသတဲ့ Time Zone | အချိန် |
| ---------------- | ------ |
| UTC              | 02:30  |
| Myanmar          | 09:00  |
| Singapore        | 10:30  |

User ရဲ့ မူရင်း Time Zone အမည်ကိုပါ သိမ်းချင်ရင် `Asia/Yangon` လို Value ကို သီးခြား Column မှာ ထားရမယ်။

### ၁၀။ Example — တူညီတဲ့ Instant ဖြစ်မဖြစ် စမ်းမယ်

pgAdmin မှာ `authcourse` Query Tool ဖွင့်ပြီး—

```sql
SELECT
    TIMESTAMPTZ '2026-10-12 09:00:00+06:30'
    =
    TIMESTAMPTZ '2026-10-12 02:30:00+00:00'
    AS same_instant;
```

Run ပါ။

ရသင့်တဲ့ Result—

| same_instant |
| ------------ |
| true         |

နာရီဂဏန်းတွေ မတူပေမယ့် UTC အဖြစ်တွက်လိုက်ရင် တူလို့ပါ။

### ၁၁။ Connection Time Zone ပြောင်းစမ်းမယ်

လက်ရှိ Setting စစ်ပါ—

```sql
SHOW TIME ZONE;
```

UTC ပြောင်းပြီး Query Run ပါ—

```sql
SET TIME ZONE 'UTC';
```

```sql
SELECT
    TIMESTAMPTZ '2026-10-12 09:00:00+06:30'
    AS login_time;
```

အချိန်တန်ဖိုးက—

```text
2026-10-12 02:30:00+00
```

ဖြစ်မယ်။

ပြီးရင် မြန်မာ Time Zone ပြောင်းပါ—

```sql
SET TIME ZONE 'Asia/Yangon';
```

တူညီတဲ့ Query ကို ပြန် Run ပါ—

```sql
SELECT
    TIMESTAMPTZ '2026-10-12 09:00:00+06:30'
    AS login_time;
```

အချိန်တန်ဖိုးက—

```text
2026-10-12 09:00:00+06:30
```

ဖြစ်မယ်။ pgAdmin Display Formatting အနည်းငယ် ကွာနိုင်တယ်။

**ဒီ `SET` က လက်ရှိ Database Connection ရဲ့ Setting ကို ပြောင်းတာပါ။** Windows Time Zone သို့မဟုတ် Server Connections အားလုံးကို ပြောင်းတာ မဟုတ်ပါဘူး။

စမ်းပြီးရင်—

```sql
RESET TIME ZONE;
```

နဲ့ Connection Default ကို ပြန်ထားပါ။

### ၁၂။ Offset မပါတဲ့ Input ရဲ့ ပြဿနာ

ဒီ Value—

```sql
TIMESTAMPTZ '2026-10-12 09:00:00'
```

မှာ Offset မပါဘူး။

PostgreSQL က လက်ရှိ Connection ရဲ့ Time Zone ကို အခြေခံပြီး အဓိပ္ပါယ်ဖော်မယ်။

ဒါကြောင့်—

- UTC Connection မှာ → UTC 09:00
- Myanmar Connection မှာ → Myanmar 09:00၊ UTC 02:30

ဖြစ်နိုင်တယ်။

**တူညီတဲ့စာသားပေမယ့် Instant မတူသွားနိုင်တယ်။**

Auth API က Time Data ပို့တဲ့အခါ UTC သို့မဟုတ် Explicit Offset ပါတဲ့ပုံစံ သုံးမယ်။

```text
2026-10-12T02:30:00Z
```

ဒီမှာ `Z` က UTC ကို ဖော်ပြတယ်။

### ၁၃။ `TIMESTAMP` က Offset ကို မတွက်ပေးဘူး

ဒီ Query ကို ကြည့်ပါ—

```sql
SELECT
    TIMESTAMP '2026-10-12 09:00:00+06:30'
    AS without_time_zone;
```

`TIMESTAMP` က `TIMESTAMP WITHOUT TIME ZONE` ဖြစ်လို့ Input ထဲက Offset ကို မသုံးဘဲ—

```text
2026-10-12 09:00:00
```

လို Date/Time Fields ကိုပဲ ထိန်းမယ်။

ဒါကြောင့် **Login Time၊ Token Expiry နဲ့ Lockout End Time** အတွက် `TIMESTAMP` ကို မရွေးဘဲ `TIMESTAMPTZ` သုံးမယ်။

### ၁၄။ `AT TIME ZONE` အသုံးပြုခြင်း

Instant တစ်ခုကို မြန်မာ Local Date/Time အဖြစ် ထုတ်ကြည့်ချင်ရင်—

```sql
SELECT
    TIMESTAMPTZ '2026-10-12 02:30:00+00'
        AT TIME ZONE 'Asia/Yangon'
    AS myanmar_local_time;
```

Result—

```text
2026-10-12 09:00:00
```

ဒီ Expression ရဲ့ Result Type က **Time Zone မပါတဲ့ `TIMESTAMP`** ဖြစ်တယ်။ Display / Reporting အတွက် Local Wall-clock Time ထုတ်ထားတာပါ။

ပြောင်းပြန်အနေနဲ့ Local Time ကို ဘယ် Zone မှာရှိသလဲ သတ်မှတ်ပေးနိုင်တယ်—

```sql
SELECT
    TIMESTAMP '2026-10-12 09:00:00'
        AT TIME ZONE 'Asia/Yangon'
    AS event_instant;
```

ဒီ Result က `TIMESTAMPTZ` ဖြစ်တယ်။

| Input         | `AT TIME ZONE` လုပ်ပေးတာ            | Result Type   |
| ------------- | ----------------------------------- | ------------- |
| `TIMESTAMPTZ` | Zone တစ်ခုရဲ့ Local Time ထုတ်       | `TIMESTAMP`   |
| `TIMESTAMP`   | ဒီ Local Time က ဘယ် Zone လဲ သတ်မှတ် | `TIMESTAMPTZ` |

### ၁၅။ `INTERVAL` နဲ့ Token Expiry

`INTERVAL` က အချိန်ကြာချိန်ကို ကိုယ်စားပြုတယ်—

```sql
INTERVAL '15 minutes'
```

```sql
INTERVAL '7 days'
```

အချိန်တစ်ခုကို ၁၅ မိနစ်တိုးချင်ရင်—

```sql
SELECT
    TIMESTAMPTZ '2026-10-12 02:30:00+00'
        + INTERVAL '15 minutes'
    AS expires_at;
```

UTC အနေနဲ့ နောက်ဆုံးအချိန်က—

```text
2026-10-12 02:45:00+00
```

ဖြစ်မယ်။ လက်ရှိ Session Time Zone အလိုက် ပြသတဲ့နာရီက ကွာနိုင်တယ်။

Lockout အတွက်လည်း—

```sql
CURRENT_TIMESTAMP + INTERVAL '15 minutes'
```

လို အသုံးပြုနိုင်တယ်။

Calendar Day နဲ့ ၂၄ နာရီအတိအကျက Daylight Saving သုံးတဲ့ Zones မှာ ကွာနိုင်လို့ Business Rule အလိုက် Duration ကို သတ်မှတ်ဖို့လိုတယ်။

### ၁၆။ `CURRENT_TIMESTAMP` နဲ့ `clock_timestamp()`

| Expression                    | အဓိပ္ပါယ်                              |
| ----------------------------- | -------------------------------------- |
| `CURRENT_TIMESTAMP` / `now()` | လက်ရှိ Transaction စတင်ချိန်           |
| `clock_timestamp()`           | Function ခေါ်နေတဲ့အချိန်ရဲ့ Clock Time |

ပုံမှန် Short Transaction မှာ ကွာခြားမှု နည်းနိုင်တယ်။ ဒါပေမယ့် Long Transaction အတွင်း `CURRENT_TIMESTAMP` က တစ်ကြိမ်နဲ့တစ်ကြိမ် မပြောင်းဘူး။

Created Time Default အတွက်—

```sql
created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
```

သုံးနိုင်တယ်။

Auth Expiry ကို Database နဲ့ App ဘက် နှိုင်းယှဉ်မယ်ဆိုရင် UTC သုံးခြင်းအပြင် Server Clocks တွေ မှန်နေဖို့လည်း လိုတယ်။

### ၁၇။ Code — Data Types ကို Table နဲ့စမ်းမယ်

အခု Final Auth Tables မဖန်တီးသေးဘဲ **Temporary Table** နဲ့ စမ်းမယ်။ ဒီ Table က လက်ရှိ Connection အတွက်သာ ဖြစ်ပြီး Connection ပိတ်ရင် ပျောက်မယ်။

```sql
CREATE TEMP TABLE auth_type_demo
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    phone_number TEXT NOT NULL,
    failed_login_attempts INTEGER NOT NULL DEFAULT 0,
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    birth_date DATE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    expires_at TIMESTAMPTZ NOT NULL,
    revoked_at TIMESTAMPTZ
);
```

ဒီ Columns တွေမှာ—

- ID → `BIGINT`
- Phone → `TEXT`
- Attempts → `INTEGER`
- Active Flag → `BOOLEAN`
- Birth Date → `DATE`
- Event Times → `TIMESTAMPTZ`

သုံးထားတယ်။

Row ထည့်မယ်—

```sql
INSERT INTO auth_type_demo
(
    phone_number,
    birth_date,
    expires_at
)
VALUES
(
    '09123456789',
    DATE '1992-11-21',
    CURRENT_TIMESTAMP + INTERVAL '15 minutes'
);
```

ပြီးရင်—

```sql
SELECT *
FROM auth_type_demo;
```

Run ပါ။

`failed_login_attempts`၊ `is_active` နဲ့ `created_at` ကို မပေးထားပေမယ့် Default Values ဝင်လာမယ်။ `revoked_at` က Nullable ဖြစ်ပြီး Default မရှိလို့ `NULL` ရမယ်။

တူညီတဲ့ Connection မှာ `CREATE TEMP TABLE` ကို ထပ် Run ရင် Table ရှိပြီးသား Error ရနိုင်တယ်။ ထပ်လေ့ကျင့်ချင်ရင် `INSERT` နဲ့ `SELECT` ကိုပဲ ဆက် Run ပါ။

### ၁၈။ .NET နဲ့ Npgsql မှာ အချိန်ကို ဘယ်လိုသုံးမလဲ

Auth Event Times အတွက်—

```csharp
var createdAt = DateTime.UtcNow;
var expiresAt = createdAt.AddMinutes(15);
```

သုံးမယ်။

Nullable Event Time—

```csharp
public DateTime? RevokedAt { get; set; }
```

ပုံစံနဲ့ ရေးနိုင်တယ်။

လက်ရှိ Npgsql Date/Time Behavior မှာ `TIMESTAMPTZ` အတွက် UTC `DateTime` သုံးရတယ်။ `DateTimeOffset` သုံးရင် Offset `0` ဖြစ်ဖို့လိုတယ်။ [Npgsql Documentation](https://www.npgsql.org/doc/types/datetime.html?utm_source=chatgpt.com)

ဒါကြောင့်—

```csharp
DateTime.Now
```

ကို Auth Event Time အဖြစ် Database ဆီ တိုက်ရိုက်ပို့တာထက်—

```csharp
DateTime.UtcNow
```

ကို သုံးမယ်။

**`DateTime.SpecifyKind(value, DateTimeKind.Utc)` က အချိန်ကို UTC အဖြစ် ပြောင်းတွက်တာ မဟုတ်ပါဘူး။** Kind Label ကိုပဲ ပြောင်းတာဖြစ်လို့ Local Time ကို အဲဒီလို Label ပြောင်းပြီး ပို့မိရင် အချိန်မှားနိုင်တယ်။

### ၁၉။ AuthCourse Columns အတွက် Type ရွေးချယ်မှု

| Column                  | Type                   | အကြောင်းရင်း                   |
| ----------------------- | ---------------------- | ------------------------------ |
| `users.id`              | `BIGINT`               | User Identifier                |
| `phone_number`          | `TEXT`                 | Identifier စာသား               |
| `password_hash`         | `TEXT`                 | Hash Format စာသား              |
| `failed_login_attempts` | `INTEGER`              | Counter                        |
| `locked_until`          | Nullable `TIMESTAMPTZ` | Lockout ပြီးဆုံးမယ့် Instant   |
| `created_at`            | `TIMESTAMPTZ`          | ဖန်တီးခဲ့တဲ့ Instant           |
| `expires_at`            | `TIMESTAMPTZ`          | Token သက်တမ်းကုန်မယ့် Instant  |
| `revoked_at`            | Nullable `TIMESTAMPTZ` | Revoke လုပ်ခဲ့တဲ့ Instant      |
| `used_at`               | Nullable `TIMESTAMPTZ` | Reset Token သုံးခဲ့တဲ့ Instant |

ဒီ Course မှာ `birth_date` ကို Auth Schema ထဲ မဖြစ်မနေထည့်မှာ မဟုတ်ပါဘူး။ `DATE` နားလည်ဖို့ Demo မှာ အသုံးပြုထားတာပါ။

### ၂၀။ Practical Exercises

**လေ့ကျင့်ခန်း ၁ — Type ရွေးပါ**

အောက်ပါ Data တွေအတွက် Type ရွေးပါ—

1. Phone Number
2. Failed Login Attempts
3. Refresh Token Expiry
4. မွေးနေ့
5. Password Hash

**လေ့ကျင့်ခန်း ၂ — Instant နှိုင်းယှဉ်ပါ**

```sql
SELECT
    TIMESTAMPTZ '2026-10-12 10:30:00+08'
    =
    TIMESTAMPTZ '2026-10-12 09:00:00+06:30'
    AS same_instant;
```

Result ကို အရင်ခန့်မှန်းပြီး Run ပါ။

**လေ့ကျင့်ခန်း ၃ — Expiry တွက်ပါ**

UTC `2026-10-12 02:30:00` ကနေ မိနစ် ၃၀ သက်တမ်းရှိတဲ့ Token ရဲ့ Expiry ကို SQL နဲ့ တွက်ပါ။

**လေ့ကျင့်ခန်း ၄ — Time Zone ပြောင်းပါ**

တူညီတဲ့ `TIMESTAMPTZ` Value ကို UTC နဲ့ Myanmar Session Settings နှစ်မျိုးမှာ ထုတ်ကြည့်ပါ။ Stored Instant ပြောင်းသလား၊ Display ပြောင်းသလား ဖြေပါ။

### ၂၁။ Common Mistakes

| မှားလေ့ရှိတာ                                    | ပြင်ဆင်သင့်ပုံ                                  |
| ----------------------------------------------- | ----------------------------------------------- |
| Phone ကို Number နဲ့ သိမ်း                      | `TEXT` သုံး                                     |
| Token Expiry ကို Date သက်သက်သိမ်း               | `TIMESTAMPTZ` သုံး                              |
| `TIMESTAMPTZ` က Original Zone သိမ်းတယ်လို့ ယူဆ  | Zone လိုရင် သီးခြား Column သိမ်း                |
| Offset မပါတဲ့ Date/Time ပို့                    | UTC သို့မဟုတ် Explicit Offset သုံး              |
| UTC ကို မြန်မာနာရီပေါင်းပြီး Database ပြန်သိမ်း | Instant ကို ထိန်းပြီး UI မှာ Local Time ပြ      |
| `DateTime.Now` ကို UTC လို့ Label ပြောင်း       | မှန်ကန်တဲ့ Conversion သို့မဟုတ် UTC Source သုံး |
| Default ရှိလို့ `NULL` ပေးလည်း Default ဝင်မယ်   | Omitted Value နဲ့ Explicit `NULL` ကို ခွဲ       |

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၁။**

| Data            | Type          |
| --------------- | ------------- |
| Phone           | `TEXT`        |
| Failed Attempts | `INTEGER`     |
| Token Expiry    | `TIMESTAMPTZ` |
| မွေးနေ့         | `DATE`        |
| Password Hash   | `TEXT`        |

**၂။** `true` ဖြစ်မယ်။ နှစ်ခုလုံး UTC `02:30` ကို ရည်ညွှန်းတယ်။

**၃။**

```sql
SELECT
    TIMESTAMPTZ '2026-10-12 02:30:00+00'
        + INTERVAL '30 minutes'
    AS expires_at;
```

UTC အနေနဲ့ `03:00` ရမယ်။

**၄။** Stored Instant မပြောင်းပါဘူး။ Connection Time Zone အလိုက် Display ပြောင်းတာပါ။

</details>
