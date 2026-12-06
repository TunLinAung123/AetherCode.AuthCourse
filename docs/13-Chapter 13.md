## သင်ခန်းစာ ၁၃ — `SELECT`၊ `INSERT`၊ `UPDATE`၊ `DELETE`

Git Lab 01 ပြီးလို့ မူလ Course ကို ပြန်ဆက်မယ်။

ဒီအခန်းပြီးရင် **PostgreSQL ထဲမှာ User Data ထည့်ခြင်း၊ ရှာခြင်း၊ ပြင်ခြင်းနဲ့ ဖျက်ခြင်းကို SQL နဲ့ လုပ်နိုင်မယ်။** နောက် Dapper Repository ရေးတဲ့အခါ ဒီ SQL တွေကို C# ကနေ ခေါ်သွားမယ်။

### ၁။ Concept — CRUD ဆိုတာဘာလဲ

| CRUD   | SQL      | Auth Project ဥပမာ               |
| ------ | -------- | ------------------------------- |
| Create | `INSERT` | Account အသစ်သိမ်းခြင်း          |
| Read   | `SELECT` | Phone Number နဲ့ User ရှာခြင်း  |
| Update | `UPDATE` | Failed Login Attempts တိုးခြင်း |
| Delete | `DELETE` | သက်တမ်းကုန် Data ရှင်းခြင်း     |

**`CREATE TABLE` က Table ဖွဲ့စည်းပုံ ဖန်တီးတာ၊ `INSERT` က အဲဒီ Table ထဲ Row ထည့်တာပါ။**

### ၂။ Architecture — SQL က ဘယ်နေရာမှာ အလုပ်လုပ်မလဲ

ဒီအခန်းမှာ—

**pgAdmin Query Tool → PostgreSQL → Result**

ပုံစံနဲ့ စမ်းမယ်။

နောက် Dapper အခန်းတွေမှာ—

**Controller → Service → Repository → Dapper / Npgsql → PostgreSQL**

ဖြစ်လာမယ်။

SQL ကို ဘယ် Client က ပို့ပို့ Database က Query ကို အလုပ်လုပ်ပေးတာပါ။

### ၃။ လေ့ကျင့်ဖို့ Demo Table ဖန်တီးမယ်

pgAdmin မှာ **`authcourse` Database ရဲ့ Query Tool** ဖွင့်ပါ။

အရင်စစ်မယ်—

```sql
SELECT current_database();
```

Result က `authcourse` ဖြစ်ရမယ်။

ပြီးရင် ဒီ **Temporary Table** ကို ဖန်တီးပါ—

```sql
CREATE TEMP TABLE crud_users_demo
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    phone_number TEXT NOT NULL UNIQUE,
    display_name TEXT NOT NULL,
    role TEXT NOT NULL DEFAULT 'USER',
    status TEXT NOT NULL DEFAULT 'ACTIVE',
    failed_login_attempts INTEGER NOT NULL DEFAULT 0,
    locked_until TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

ဒီ Table က လက်ရှိ Database Connection အတွက်ပဲ ရှိမယ်။ Connection ပိတ်ပြီး အသစ်ချိတ်ရင် ပြန်ဖန်တီးရမယ်။

**တစ်ခန်းလုံးကို တူညီတဲ့ Query Tool Connection မှာ လုပ်ပါ။** ဒီ Demo မှာ Password မသိမ်းသေးပါဘူး။

### ၄။ `INSERT` — Row အသစ်ထည့်ခြင်း

ပထမ User ထည့်မယ်—

```sql
INSERT INTO crud_users_demo
(
    phone_number,
    display_name
)
VALUES
(
    '09111111111',
    'Aung'
)
RETURNING id, phone_number, display_name, role, status;
```

အစိတ်အပိုင်းတွေ—

| SQL           | အဓိပ္ပါယ်                            |
| ------------- | ------------------------------------ |
| `INSERT INTO` | ဒီ Table ထဲထည့်မယ်                   |
| Column List   | ဘယ် Columns တွေကို တန်ဖိုးပေးမလဲ     |
| `VALUES`      | ပေးမယ့်တန်ဖိုးတွေ                    |
| `RETURNING`   | ထည့်ပြီးသား Row က အချက်အလက်ပြန်ယူမယ် |

`phone_number`၊ `display_name` ပဲပေးထားလို့ ကျန် Columns တွေမှာ Default Values သို့မဟုတ် `NULL` ဝင်မယ်။

ပထမဆုံး Run ချိန်မှာ ဥပမာ—

| id  | phone_number | display_name | role | status |
| --- | ------------ | ------------ | ---- | ------ |
| 1   | 09111111111  | Aung         | USER | ACTIVE |

ရနိုင်တယ်။ **ID ကို `1` ဖြစ်မယ်လို့ နောက် Query တွေမှာ အမြဲမယူဆပါနဲ့။**

### ၅။ Rows အများကြီး တစ်ခါတည်းထည့်ခြင်း

```sql
INSERT INTO crud_users_demo
(
    phone_number,
    display_name,
    role,
    status
)
VALUES
    ('09222222222', 'Tun', 'STAFF', 'ACTIVE'),
    ('09333333333', 'Hla', 'USER', 'SUSPENDED'),
    ('09444444444', 'Su', 'USER', 'ACTIVE')
RETURNING id, phone_number, display_name;
```

Column List နဲ့ Values အစဉ် ကိုက်ရမယ်။

```text
phone_number → ပထမတန်ဖိုး
display_name → ဒုတိယတန်ဖိုး
role         → တတိယတန်ဖိုး
status       → စတုတ္ထတန်ဖိုး
```

**ဒီ Inserts တွေကို ထပ် Run ရင် Phone Number Unique Constraint ကြောင့် Error ရမယ်။** တစ်ကြိမ်ထည့်ပြီးရင် နောက် `SELECT` အဆင့်ကို ဆက်ပါ။

### ၆။ `RETURNING` ဘာကြောင့် အသုံးဝင်သလဲ

Account ဖန်တီးပြီး Database က ထုတ်ပေးတဲ့ ID ကို API က လိုတယ်။

```sql
INSERT INTO crud_users_demo
(
    phone_number,
    display_name
)
VALUES
(
    '09555555555',
    'Temporary User'
)
RETURNING id;
```

`RETURNING` သုံးရင် အဲဒီ Insert က ထုတ်ပေးတဲ့ ID ကို တိုက်ရိုက်ရတယ်။ ID ရဖို့ `SELECT MAX(id)` နဲ့ ထပ်ရှာစရာ မလိုဘူး။

`SELECT MAX(id)` က တစ်ခြား Request ထည့်လိုက်တဲ့ Row ကို ယူမိနိုင်လို့ ကိုယ့် Insert ID ရယူဖို့ မသုံးသင့်ပါဘူး။

PostgreSQL မှာ `INSERT`၊ `UPDATE` နဲ့ `DELETE` တို့က `RETURNING` သုံးနိုင်တယ်။ [postgresql.org](https://www.postgresql.org/docs/17/dml-returning.html?utm_source=chatgpt.com)

### ၇။ `SELECT` — Data ဖတ်ခြင်း

Rows အားလုံးကို ကြည့်မယ်—

```sql
SELECT
    id,
    phone_number,
    display_name,
    role,
    status
FROM crud_users_demo
ORDER BY id;
```

ဒီမှာ—

- `SELECT` → ဘယ် Columns ယူမလဲ
- `FROM` → ဘယ် Table က ယူမလဲ
- `ORDER BY` → ဘယ်အစဉ်နဲ့ စီမလဲ

Columns အားလုံးကို ယူချင်ရင်—

```sql
SELECT *
FROM crud_users_demo;
```

သုံးနိုင်တယ်။

ဒါပေမယ့် Application Queries မှာ **လိုအပ်တဲ့ Columns ကို ရွေးရေးတာ ပိုရှင်းတယ်။** နောက် User Table မှာ Password Hash ပါလာရင် API Response အတွက် အဲဒါကို မလိုအပ်ဘဲ မယူသင့်ပါဘူး။

### ၈။ `WHERE` — လိုအပ်တဲ့ Rows ရွေးခြင်း

Login မှာ Phone နဲ့ User ရှာသလို—

```sql
SELECT
    id,
    phone_number,
    display_name,
    status
FROM crud_users_demo
WHERE phone_number = '09111111111';
```

Unique Phone ဖြစ်လို့ ပုံမှန်အားဖြင့် Row တစ်ခု သို့မဟုတ် မရှိရင် Zero Rows ရမယ်။

**Zero Rows ရတာက SQL Error မဟုတ်ပါဘူး။** ရှာထားတဲ့အချက်နဲ့ ကိုက်ညီတဲ့ Data မရှိတာပါ။

Active Users—

```sql
SELECT id, display_name, role
FROM crud_users_demo
WHERE status = 'ACTIVE'
ORDER BY id;
```

Active User Role ပဲ ရွေးမယ်—

```sql
SELECT id, display_name
FROM crud_users_demo
WHERE status = 'ACTIVE'
  AND role = 'USER'
ORDER BY id;
```

### ၉။ `AND`၊ `OR` နဲ့ Parentheses

```sql
WHERE status = 'ACTIVE'
  AND role = 'USER'
```

က နှစ်ချက်လုံး မှန်ရမယ်။

```sql
WHERE role = 'USER'
   OR role = 'STAFF'
```

က တစ်ချက်ချက် မှန်ရင်ရတယ်။

ရောသုံးတဲ့အခါ Parentheses နဲ့ ရည်ရွယ်ချက်ရှင်းအောင် ရေးပါ—

```sql
SELECT id, display_name, role, status
FROM crud_users_demo
WHERE status = 'ACTIVE'
  AND (role = 'USER' OR role = 'STAFF')
ORDER BY id;
```

ဒီ Query က—

> Active ဖြစ်ပြီး Role က USER သို့မဟုတ် STAFF ဖြစ်ရမယ်။

လို့ ဆိုလိုတယ်။

ဒီလိုလည်း ရေးနိုင်တယ်—

```sql
WHERE status = 'ACTIVE'
  AND role IN ('USER', 'STAFF')
```

### ၁၀။ Search၊ Sort နဲ့ Limit

Display Name ထဲမှာ `u` ပါတဲ့ Users ရှာမယ်—

```sql
SELECT id, display_name
FROM crud_users_demo
WHERE display_name ILIKE '%u%'
ORDER BY display_name, id;
```

| Pattern  | အဓိပ္ပါယ်     |
| -------- | ------------- |
| `'Au%'`  | `Au` နဲ့ စ    |
| `'%ng'`  | `ng` နဲ့ ဆုံး |
| `'%un%'` | `un` ပါ       |

`ILIKE` က Case-insensitive Pattern Matching အတွက် အသုံးပြုတယ်။

နောက်ဆုံးထည့်ထားတဲ့ Users နှစ်ယောက်—

```sql
SELECT id, display_name, created_at
FROM crud_users_demo
ORDER BY created_at DESC, id DESC
LIMIT 2;
```

**`ORDER BY` မပါရင် Rows ပြန်လာတဲ့အစဉ်ကို အာမခံမထားပါဘူး။** `LIMIT` နဲ့ အတိအကျတည်ငြိမ်တဲ့ Result လိုရင် Tie-breaker ဖြစ်တဲ့ `id` လို Column ပါ စီပါ။

### ၁၁။ `NULL` စစ်ခြင်း

Lock မဖြစ်ထားတဲ့ Users—

```sql
SELECT id, display_name, locked_until
FROM crud_users_demo
WHERE locked_until IS NULL
ORDER BY id;
```

Lock End Time ရှိတဲ့ Users—

```sql
SELECT id, display_name, locked_until
FROM crud_users_demo
WHERE locked_until IS NOT NULL
ORDER BY id;
```

ဒီလို မရေးပါနဲ့—

```sql
WHERE locked_until = NULL
```

`NULL` အတွက် `IS NULL` / `IS NOT NULL` သုံးမယ်။

သတိထားဖို့က **`locked_until` တန်ဖိုးရှိတာနဲ့ လက်ရှိ Lock ဖြစ်နေတယ်လို့ မဆိုနိုင်ပါဘူး။** အချိန်ကျော်ပြီးသားလည်း ဖြစ်နိုင်တယ်။

လက်ရှိ Lock ဖြစ်နေတာ ရှာချင်ရင်—

```sql
SELECT id, display_name, locked_until
FROM crud_users_demo
WHERE locked_until > CURRENT_TIMESTAMP;
```

### ၁၂။ `UPDATE` — ရှိပြီးသား Data ပြင်ခြင်း

Aung ရဲ့ Display Name ပြင်မယ်။

အရင် Target စစ်ပါ—

```sql
SELECT id, phone_number, display_name
FROM crud_users_demo
WHERE phone_number = '09111111111';
```

ပြီးမှ—

```sql
UPDATE crud_users_demo
SET
    display_name = 'Aung Updated',
    updated_at = CURRENT_TIMESTAMP
WHERE phone_number = '09111111111'
RETURNING id, phone_number, display_name, updated_at;
```

`UPDATE ... RETURNING` က ပုံမှန်အားဖြင့် **ပြင်ပြီးသား Row Values** ကို ပြန်ပေးတယ်။ [postgresql.org](https://www.postgresql.org/docs/17/dml-returning.html?utm_source=chatgpt.com)

ဒီ Demo မှာ Phone က Unique ဖြစ်လို့ Row တစ်ခုကို ရွေးနိုင်တယ်။ နောက် API မှာတော့ ရရှိထားတဲ့ User ID နဲ့ Update လုပ်တာ များမယ်။

**`updated_at` မှာ Default ရှိရုံနဲ့ Update တိုင်း အလိုအလျောက် မပြောင်းပါဘူး။** ဒီ Query မှာ ကိုယ်တိုင် Set လုပ်ထားတာပါ။

### ၁၃။ Counter တစ်တိုးခြင်း

Failed Login တစ်ကြိမ်ဖြစ်တယ်ဆိုပါစို့—

```sql
UPDATE crud_users_demo
SET
    failed_login_attempts = failed_login_attempts + 1,
    updated_at = CURRENT_TIMESTAMP
WHERE phone_number = '09111111111'
RETURNING id, failed_login_attempts;
```

လက်ရှိ `0` ဆို `1` ဖြစ်မယ်။ ထပ် Run ရင် `2` ဖြစ်မယ်။

ဒီပုံစံက Counter တိုးခြင်းကို Database Statement တစ်ခုအဖြစ် လုပ်တာပါ။ App က အရင်ဖတ်၊ တစ်တိုး၊ ပြန်သိမ်းတဲ့အကြား Changes ပျောက်နိုင်တဲ့ ပြဿနာကို ရှောင်ဖို့ ကူညီတယ်။

**Final Lockout Logic က ဒီ Query တစ်ခုတည်း မဟုတ်သေးပါဘူး။** Attempts Threshold၊ Lock Time နဲ့ Concurrent Login Requests ကို Auth အခန်းမှာ တွဲစီမံမယ်။

### ၁၄။ Lock Time သတ်မှတ်ခြင်းနဲ့ Reset

၁၅ မိနစ် Lock သတ်မှတ်စမ်းမယ်—

```sql
UPDATE crud_users_demo
SET
    locked_until = CURRENT_TIMESTAMP + INTERVAL '15 minutes',
    updated_at = CURRENT_TIMESTAMP
WHERE phone_number = '09111111111'
RETURNING id, failed_login_attempts, locked_until;
```

Reset လုပ်မယ်—

```sql
UPDATE crud_users_demo
SET
    failed_login_attempts = 0,
    locked_until = NULL,
    updated_at = CURRENT_TIMESTAMP
WHERE phone_number = '09111111111'
RETURNING id, failed_login_attempts, locked_until;
```

ဒီ Query က Data ပြင်ပုံလေ့ကျင့်တာပါ။ **တကယ့် System မှာ ဘယ်အခြေအနေမှာ Reset ခွင့်ပေးမလဲဆိုတာ Service Logic က ဆုံးဖြတ်မယ်။**

### ၁၅။ `WHERE` မပါရင် ဘာဖြစ်မလဲ

ဒီ Code ကို **Run မလုပ်ဘဲ ဖတ်ကြည့်ပါ—**

```sql
UPDATE crud_users_demo
SET status = 'BLOCKED';
```

`WHERE` မပါလို့ Table ထဲက Rows အားလုံးအပေါ် သက်ရောက်မယ်။

ဒါကြောင့် Update မတိုင်ခင်—

```sql
SELECT id, display_name, status
FROM crud_users_demo
WHERE phone_number = '09333333333';
```

နဲ့ Target ကို စစ်ပြီး တူညီတဲ့ Condition နဲ့ ပြင်မယ်—

```sql
UPDATE crud_users_demo
SET
    status = 'BLOCKED',
    updated_at = CURRENT_TIMESTAMP
WHERE phone_number = '09333333333'
RETURNING id, display_name, status;
```

ကြိုတင် `SELECT` စစ်တာက ရေးထားတဲ့ Filter ကို နားလည်ဖို့ဖြစ်တယ်။ Concurrent System မှာ Data မပြောင်းတော့ဘူးလို့ အာမခံပေးတာ မဟုတ်ပါဘူး။ Transactions နဲ့ Concurrency ကို နောက်သင်မယ်။

### ၁၆။ `DELETE` — Row ဖျက်ခြင်း

အဆင့် ၆ မှာ ထည့်ခဲ့တဲ့ Temporary User ကို ဖျက်မယ်။

အရင် Target စစ်ပါ—

```sql
SELECT id, phone_number, display_name
FROM crud_users_demo
WHERE phone_number = '09555555555';
```

ပြီးမှ—

```sql
DELETE FROM crud_users_demo
WHERE phone_number = '09555555555'
RETURNING id, phone_number, display_name;
```

`RETURNING` က ဖျက်လိုက်တဲ့ Row ရဲ့ အချက်အလက်ကို ပြန်ပေးတယ်။

ထပ် Run ရင် Target မရှိတော့လို့ Zero Rows ဖြစ်မယ်။ ဒါက ပုံမှန်အခြေအနေပါ။

**`DELETE` မှာ `WHERE` မပါရင် Rows အားလုံး ဖျက်နိုင်တယ်။** Rows ဘယ်ဟာဖျက်မလဲဆိုတာ Condition က ရွေးပေးတာပါ။ [postgresql.org](https://www.postgresql.org/docs/current/dml-delete.html?utm_source=chatgpt.com)

`DELETE` က Rows ဖျက်တာဖြစ်ပြီး Table ဖွဲ့စည်းပုံကို ဆက်ထားတယ်။ Table ကိုပါ ဖယ်တာက `DROP TABLE` ဆိုတဲ့ သီးခြား Command ပါ။

### ၁၇။ Block လုပ်ခြင်းနဲ့ Delete လုပ်ခြင်း

| လုပ်ဆောင်ချက်                | Data အပေါ် သက်ရောက်မှု                              |
| ---------------------------- | --------------------------------------------------- |
| Status ကို `BLOCKED` ပြောင်း | User Row ဆက်ရှိ                                     |
| `DELETE` လုပ်                | User Row ဖယ်ရှား                                    |
| Session Revoke               | Session အသုံးပြုခွင့် ရုပ်သိမ်း၊ Record ဆက်ထားနိုင် |

Account ကို Login မဝင်စေချင်တာနဲ့ User Record ဖျက်တာ မတူပါဘူး။

နောက် AuthCourse မှာ—

- Account Status
- Session Revocation
- Refresh Token Revocation

တို့ကို သက်ဆိုင်ရာ Columns ပြောင်းပြီး စီမံမယ်။ History နဲ့ Relationships လိုအပ်ချက်ကို ကြည့်ပြီးမှ Row ဖျက်မယ်။

### ၁၈။ Rows အရေအတွက် စစ်ခြင်း

လက်ရှိ Demo Users ဘယ်နှယောက်ရှိလဲ—

```sql
SELECT COUNT(*) AS total_users
FROM crud_users_demo;
```

အစဉ်အတိုင်း Inserts လုပ်ပြီး Temporary User တစ်ယောက်ဖျက်ထားရင် `4` ရသင့်တယ်။

Active Users အရေအတွက်—

```sql
SELECT COUNT(*) AS active_users
FROM crud_users_demo
WHERE status = 'ACTIVE';
```

Affected Rows ကိုလည်း စစ်ရမယ်—

- Unique ID နဲ့ Update → ပုံမှန်အားဖြင့် `0` သို့မဟုတ် `1`
- Filter နဲ့ Bulk Update → Rows အများကြီး ဖြစ်နိုင်

**Zero Affected Rows က SQL Error မဟုတ်ပါဘူး။** မရှိတဲ့ User လား၊ မကိုက်တဲ့ Condition လား ဆိုတာ App က အဓိပ္ပါယ်ဖော်ရမယ်။

### ၁၉။ SQL စာသားရေးတဲ့အခါ

**String Values အတွက် Single Quotes သုံးမယ်—**

```sql
WHERE status = 'ACTIVE'
```

**Identifiers အတွက် Double Quotes ဖြစ်တယ်—**

```sql
SELECT display_name AS "DisplayName"
FROM crud_users_demo;
```

ဒီမှာ `"DisplayName"` က Result Column အမည်ပါ။

String ထဲ Apostrophe ပါရင် SQL Literal မှာ နှစ်ခါရေးတယ်—

```sql
SELECT 'O''Connor' AS display_name;
```

ဒါက pgAdmin မှာ SQL Literals ရေးပုံပါ။

**နောက် C# ကနေ User Input ပါတဲ့ SQL ရေးတဲ့အခါ String Concatenation / Interpolation မလုပ်ဘဲ Parameters သုံးမယ်။** ကိုယ်တိုင် Quotes Escape လုပ်တာကို လုံခြုံရေးနည်းလမ်းအဖြစ် အားမကိုးပါဘူး။

### ၂၀။ Practical Exercises

**လေ့ကျင့်ခန်း ၁ — Insert**

ဒီ User ထည့်ပြီး Generated ID ပြန်ယူပါ—

```text
Phone: 09666666666
Name: May
```

**လေ့ကျင့်ခန်း ၂ — Read**

`ACTIVE` ဖြစ်ပြီး `USER` Role ရှိတဲ့ Users ရဲ့—

```text
id, display_name, phone_number
```

ကို ID အငယ်ကနေ အကြီးစီပြီး ယူပါ။

**လေ့ကျင့်ခန်း ၃ — Update**

May ရဲ့ Display Name ကို `May Updated` ပြောင်းပြီး `updated_at` ပါ Update လုပ်ပါ။ ပြင်ပြီးသား ID နဲ့ Name ကို ပြန်ယူပါ။

**လေ့ကျင့်ခန်း ၄ — Counter**

May ရဲ့ Failed Login Attempts ကို `+1` လုပ်တဲ့ Statement ရေးပါ။ နှစ်ခါ Run ပြီး Result စစ်ပါ။

**လေ့ကျင့်ခန်း ၅ — Delete**

May ရဲ့ Row ကို Target စစ်ပြီး ဖျက်ပါ။ ဖျက်ပြီးနောက် Phone Number နဲ့ ပြန်ရှာပြီး Zero Rows ရမရ စစ်ပါ။

### ၂၁။ Common Mistakes

| မှားလေ့ရှိတာ                          | ပြင်ဆင်သင့်ပုံ                                              |
| ------------------------------------- | ----------------------------------------------------------- |
| Insert Column / Value အစဉ်မကိုက်      | Explicit Column List ရေး                                    |
| Insert ID ကို `MAX(id)` နဲ့ရှာ        | `RETURNING id` သုံး                                         |
| `UPDATE` / `DELETE` မှာ `WHERE` မပါ   | Target Condition ကို အရင်စစ်                                |
| `updated_at` အလိုအလျောက်ပြောင်းမယ်ထင် | Query မှာ Set လုပ်၊ သို့မဟုတ် နောက် Trigger ဒီဇိုင်းသတ်မှတ် |
| `= NULL` သုံး                         | `IS NULL` သုံး                                              |
| `LIMIT` ရှိလို့ အစဉ်တည်ငြိမ်မယ်ထင်    | `ORDER BY` ပါထည့်                                           |
| Zero Rows ကို SQL Error ထင်           | Query Result နဲ့ Business Meaning ခွဲ                       |
| SQL ထဲ Double Quotes နဲ့ String ရေး   | String အတွက် Single Quotes သုံး                             |
| Insert Script တစ်ခုလုံး ထပ် Run       | Unique Values ထပ်မထည့်မိအောင် Statement ရွေး Run            |

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၁။**

```sql
INSERT INTO crud_users_demo
(
    phone_number,
    display_name
)
VALUES
(
    '09666666666',
    'May'
)
RETURNING id;
```

**၂။**

```sql
SELECT id, display_name, phone_number
FROM crud_users_demo
WHERE status = 'ACTIVE'
  AND role = 'USER'
ORDER BY id;
```

**၃။**

```sql
UPDATE crud_users_demo
SET
    display_name = 'May Updated',
    updated_at = CURRENT_TIMESTAMP
WHERE phone_number = '09666666666'
RETURNING id, display_name;
```

**၄။**

```sql
UPDATE crud_users_demo
SET
    failed_login_attempts = failed_login_attempts + 1,
    updated_at = CURRENT_TIMESTAMP
WHERE phone_number = '09666666666'
RETURNING id, failed_login_attempts;
```

**၅။**

```sql
SELECT id, display_name
FROM crud_users_demo
WHERE phone_number = '09666666666';
```

```sql
DELETE FROM crud_users_demo
WHERE phone_number = '09666666666'
RETURNING id, display_name;
```

```sql
SELECT id, display_name
FROM crud_users_demo
WHERE phone_number = '09666666666';
```

</details>
