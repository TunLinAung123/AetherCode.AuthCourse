## သင်ခန်းစာ ၁၄ — Constraints၊ Unique Keys နဲ့ Indexes

အရင်အခန်းမှာ SQL CRUD လုပ်တတ်ခဲ့ပြီ။ ဒီအခန်းမှာ **Data မှားမဝင်အောင် Database က ဘယ်လိုတားပေးသလဲ၊ Data ရှာဖို့ Index က ဘယ်လိုကူညီသလဲ** လေ့လာမယ်။

ဒီနှစ်ခုကို အရင်ခွဲထားပါ—

| အရာ            | အဓိကရည်ရွယ်ချက်                                          |
| -------------- | -------------------------------------------------------- |
| **Constraint** | Data မှန်ကန်မှု ထိန်းခြင်း                               |
| **Index**      | သင့်တော်တဲ့ Queries တွေကို ပိုထိရောက်စွာ ရှာနိုင်စေခြင်း |

Unique Constraint ကို အကောင်အထည်ဖော်ဖို့ Unique Index သုံးတာလို နှစ်ခုဆက်နွယ်တဲ့နေရာတွေလည်း ရှိတယ်။

### ၁။ Concept — API မှာစစ်ထားရင် Database မှာ ဘာကြောင့်ထပ်စစ်ရမလဲ

Register Requests နှစ်ခုက Phone Number တူနဲ့ တစ်ပြိုင်နက် ဝင်လာတယ်ဆိုပါစို့။

1. Request A က Phone မရှိသေးကြောင်း စစ်တယ်။
2. Request B ကလည်း မရှိသေးကြောင်း စစ်တယ်။
3. နှစ်ခုလုံး Insert လုပ်ဖို့ ကြိုးစားတယ်။

**အရင် `SELECT` စစ်ထားရုံနဲ့ Duplicate မဖြစ်ဘူးလို့ အာမခံမရပါဘူး။**

Database မှာ `UNIQUE` Constraint ရှိမှ Duplicate Insert ကို နောက်ဆုံးကာကွယ်နိုင်တယ်။

| အလွှာ                   | တာဝန်                                           |
| ----------------------- | ----------------------------------------------- |
| Request Validation      | Input မှားတာကို ရှင်းလင်းတဲ့ Message နဲ့ Reject |
| Service / Authorization | လုပ်ငန်းစည်းမျဉ်းနဲ့ လုပ်ခွင့်စစ်               |
| Database Constraints    | သိမ်းထားတဲ့ Data ရဲ့ စည်းမျဉ်းတွေ မချိုးဖောက်စေ |

### ၂။ အသုံးများတဲ့ Constraints

| Constraint    | စစ်ပေးတာ                       | Auth ဥပမာ                  |
| ------------- | ------------------------------ | -------------------------- |
| `NOT NULL`    | တန်ဖိုးမရှိခြင်းကို တား        | Phone မဖြစ်မနေပါ           |
| `CHECK`       | သတ်မှတ် Expression ကို စစ်     | Attempts က Negative မဖြစ်ရ |
| `UNIQUE`      | တန်ဖိုးမထပ်စေ                  | Phone တစ်ခု Account တစ်ခု  |
| `PRIMARY KEY` | Row တစ်ခုချင်း ခွဲခြား         | User ID                    |
| `FOREIGN KEY` | ရည်ညွှန်းထားတဲ့ Row ရှိမရှိစစ် | Session ရဲ့ User ရှိရမယ်   |

`DEFAULT` က Constraint မဟုတ်ပါဘူး။ Value မပေးတဲ့အခါ ဘာထည့်မလဲ သတ်မှတ်တာပါ။

### ၃။ Architecture — ဒီအခန်းမှာ စမ်းမယ့်အရာ

pgAdmin ရဲ့ **`authcourse` Query Tool** မှာ သီးခြား Temporary Tables နှစ်ခု ဖန်တီးမယ်—

- `constraint_users_demo`
- `constraint_sessions_demo`

ဒီအခန်းတစ်လျှောက် **တူညီတဲ့ Query Tool Connection** ကို သုံးပါ။ အရင်အခန်းက Temporary Table ရှိဖို့ မလိုပါဘူး။

Expected Error ဖြစ်မယ့် Statements တွေကို **တစ်ခုချင်းရွေး Run ပါ။** ဒီလေ့ကျင့်ခန်းအတွက် Query Tool ကို ပုံမှန် Autocommit ဖွင့်ထားပြီး Explicit `BEGIN` မစထားပါနဲ့။

### ၄။ Code — Users Demo Table

```sql
CREATE TEMP TABLE constraint_users_demo
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    phone_number TEXT NOT NULL,
    display_name TEXT NOT NULL,

    role TEXT NOT NULL DEFAULT 'USER',
    status TEXT NOT NULL DEFAULT 'ACTIVE',

    failed_login_attempts INTEGER NOT NULL DEFAULT 0,

    CONSTRAINT uq_demo_users_phone
        UNIQUE (phone_number),

    CONSTRAINT ck_demo_users_name
        CHECK (char_length(btrim(display_name)) BETWEEN 1 AND 100),

    CONSTRAINT ck_demo_users_role
        CHECK (role IN ('ADMIN', 'STAFF', 'USER')),

    CONSTRAINT ck_demo_users_status
        CHECK (status IN ('ACTIVE', 'SUSPENDED', 'BLOCKED')),

    CONSTRAINT ck_demo_users_attempts
        CHECK (failed_login_attempts >= 0)
);
```

Constraint အမည်ပေးထားလို့ Error ဖြစ်တဲ့အခါ ဘယ် Rule ချိုးဖောက်လဲ ပိုသိလွယ်မယ်။

ဒီမှာ Password Fields မထည့်ထားသေးပါဘူး။ Final Schema က သင်ခန်းစာ ၁၇ မှာ ရေးမယ်။

### ၅။ `NOT NULL` စမ်းခြင်း

မှန်ကန်တဲ့ Row အရင်ထည့်ပါ—

```sql
INSERT INTO constraint_users_demo
(
    phone_number,
    display_name
)
VALUES
(
    '09111111111',
    'Aung'
)
RETURNING id, phone_number, display_name;
```

နောက် Phone ကို `NULL` ပို့စမ်းပါ—

```sql
INSERT INTO constraint_users_demo
(
    phone_number,
    display_name
)
VALUES
(
    NULL,
    'Invalid User'
);
```

`NOT NULL` ချိုးဖောက်လို့ Reject ဖြစ်မယ်။

ဒါပေမယ့် **Empty String က `NULL` မဟုတ်ပါဘူး။** Phone အလွတ်ကိုလည်း တားချင်ရင် သီးခြား Check လိုတယ်။ အဲဒါကို လေ့ကျင့်ခန်းမှာ ဖြည့်မယ်။

### ၆။ `CHECK` စမ်းခြင်း

Attempts ကို Negative ပြောင်းကြည့်ပါ—

```sql
UPDATE constraint_users_demo
SET failed_login_attempts = -1
WHERE phone_number = '09111111111';
```

ဒီ Rule—

```sql
CHECK (failed_login_attempts >= 0)
```

ကြောင့် Reject ဖြစ်မယ်။

မရှိတဲ့ Role ပို့စမ်းပါ—

```sql
UPDATE constraint_users_demo
SET role = 'OWNER'
WHERE phone_number = '09111111111';
```

`ck_demo_users_role` ချိုးဖောက်လို့ Reject ဖြစ်မယ်။

Name ကို Spaces ပဲပို့စမ်းပါ—

```sql
UPDATE constraint_users_demo
SET display_name = '   '
WHERE phone_number = '09111111111';
```

ဒီ Rule ကြောင့် Reject ဖြစ်မယ်—

```sql
CHECK (char_length(btrim(display_name)) BETWEEN 1 AND 100)
```

- `btrim()` → ပုံမှန်ရှေ့နောက် Spaces ဖယ်ပြီး စစ်တယ်။
- `char_length()` → Characters အရေအတွက်တွက်တယ်။
- `BETWEEN 1 AND 100` → ၁ မှ ၁၀၀ အတွင်း ဖြစ်ရမယ်။

**ဒီ Check က သိမ်းမယ့် Name ကို Trim လုပ်ပေးတာ မဟုတ်ပါဘူး။** စစ်တဲ့ Expression မှာပဲ Trim လုပ်တာပါ။ Tabs၊ Newlines အပါအဝင် Whitespace Rules အသေးစိတ်ကို App Validation မှာ သတ်မှတ်မယ်။

### ၇။ `CHECK` နဲ့ `NULL` ရဲ့ သတိထားစရာ

PostgreSQL မှာ `CHECK` Expression က **False ဖြစ်ရင် Reject** လုပ်တယ်။ `NULL` Result ဖြစ်ရင်တော့ Check တစ်ခုတည်းက မတားပါဘူး။

ဥပမာ—

```sql
CHECK (failed_login_attempts >= 0)
```

တစ်ခုတည်းရှိပြီး Column က Nullable ဆိုရင် `NULL` ဝင်နိုင်တယ်။

ဒါကြောင့် Required Counter အတွက်—

```sql
failed_login_attempts INTEGER NOT NULL DEFAULT 0
```

နဲ့—

```sql
CHECK (failed_login_attempts >= 0)
```

ကို တွဲသုံးထားတာပါ။ [postgresql.org](https://www.postgresql.org/docs/current/ddl-constraints.html?utm_source=chatgpt.com)

### ၈။ `UNIQUE` စမ်းခြင်း

ရှိပြီးသား Phone နဲ့ User ထပ်ထည့်ပါ—

```sql
INSERT INTO constraint_users_demo
(
    phone_number,
    display_name
)
VALUES
(
    '09111111111',
    'Another User'
);
```

`uq_demo_users_phone` ကြောင့် Reject ဖြစ်မယ်။

ဒါပေမယ့် Unique က **သိမ်းထားတဲ့တန်ဖိုးကိုပဲ နှိုင်းယှဉ်တာ** ဖြစ်တယ်။

```text
09111111111
+959111111111
```

ကို Business အရ တူညီတဲ့ဖုန်းလို့ သတ်မှတ်ချင်ရင် Consistent Normalization လိုတယ်။ Unique Constraint က Phone Format တွေကို အလိုအလျောက် နားလည်ပြီး ပေါင်းမပေးပါဘူး။

နောက် Register Flow မှာ Normalize လုပ်ပြီး သိမ်းမယ့်ပုံစံ သတ်မှတ်မယ်။

### ၉။ Unique Column မှာ `NULL` ရနိုင်သလား

Nullable Column မှာ ပုံမှန် `UNIQUE` သုံးထားရင် PostgreSQL က `NULL` အများကြီးကို ခွင့်ပြုနိုင်တယ်။

ဥပမာ Optional Email—

```sql
email TEXT UNIQUE
```

ဆိုရင် Email မရှိတဲ့ Users အများကြီး ရှိနိုင်တယ်။

**မဖြစ်မနေပါပြီး မထပ်ရတဲ့ Phone** အတွက်တော့—

```sql
phone_number TEXT NOT NULL UNIQUE
```

လို နှစ်မျိုးတွဲထားမယ်။ [postgresql.org](https://www.postgresql.org/docs/current/ddl-constraints.html?utm_source=chatgpt.com)

### ၁၀။ Composite Unique Key

Columns နှစ်ခုကို ပေါင်းပြီး Unique ဖြစ်စေနိုင်တယ်။

ဥပမာ Session တစ်ခုအတွင်း Label မထပ်စေချင်ရင်—

```sql
UNIQUE (session_id, label)
```

ဖြစ်နိုင်တဲ့ Data—

| session_id | label       | လက်ခံမလား |
| ---------- | ----------- | --------- |
| 1          | primary     | လက်ခံ     |
| 1          | secondary   | လက်ခံ     |
| 2          | primary     | လက်ခံ     |
| 1          | primary ထပ် | Reject    |

ဒါက `session_id` တစ်ခုတည်းလည်း Unique၊ `label` တစ်ခုတည်းလည်း Unique ဖြစ်ရမယ်လို့ မဆိုလိုပါဘူး။ **နှစ်ခုပေါင်းတန်ဖိုး မထပ်ရတာပါ။**

AuthCourse မှာ Token Hash ကိုတော့ Token တစ်ခုချင်း ခွဲဖို့ Single-column Unique အဖြစ် သုံးမယ်။

### ၁၁။ Foreign Key Demo

Session Table ဖန်တီးပါ—

```sql
CREATE TEMP TABLE constraint_sessions_demo
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id BIGINT NOT NULL,
    device_name TEXT NOT NULL,
    revoked_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_demo_sessions_user
        FOREIGN KEY (user_id)
        REFERENCES constraint_users_demo(id)
        ON DELETE RESTRICT
);
```

ID ကို ကြိုမခန့်မှန်းဘဲ ရှိပြီးသား User ကို ရွေးပြီး Session ထည့်မယ်—

```sql
INSERT INTO constraint_sessions_demo
(
    user_id,
    device_name
)
SELECT
    id,
    'Android Phone'
FROM constraint_users_demo
WHERE phone_number = '09111111111'
RETURNING id, user_id, device_name;
```

ဒီမှာ `INSERT ... SELECT` က Query Result ကို Row အဖြစ် ထည့်တာပါ။ User မရှိရင် `SELECT` က Zero Rows ဖြစ်လို့ Session လည်း မထည့်ဘူး။

နောက် Parent ဖျက်စမ်းပါ—

```sql
DELETE FROM constraint_users_demo
WHERE phone_number = '09111111111';
```

Session က အဲဒီ User ကို ရည်ညွှန်းနေလို့ `ON DELETE RESTRICT` က တားမယ်။

**FK က User ရှိမရှိစစ်တာဖြစ်ပြီး User Active ဖြစ်မဖြစ်၊ Request ပို့သူမှာ ခွင့်ရှိမရှိကို မစစ်ပါဘူး။**

### ၁၂။ Index ဆိုတာဘာလဲ

Table ထဲမှာ Users တစ်သန်းရှိပြီး Phone တစ်ခု ရှာမယ်ဆိုပါစို့။

Index မရှိရင် Database က Rows များစွာကို စစ်ပြီး ရှာရနိုင်တယ်။ သင့်တော်တဲ့ Index ရှိရင် ရှာလိုတဲ့တန်ဖိုးဆီ ပိုထိရောက်စွာ ရောက်နိုင်တယ်။

Index က Table Data နဲ့ သီးခြားထိန်းထားတဲ့ Data Structure ပါ။

အကျိုးကျေးဇူးရှိပေမယ့်—

- Storage ထပ်ယူတယ်။
- Insert / Update / Delete လုပ်တဲ့အခါ သက်ဆိုင်ရာ Index တွေကိုပါ ထိန်းရတယ်။
- Index Build နဲ့ Maintenance ကုန်ကျစရိတ်ရှိတယ်။

ဒါကြောင့် **Column တိုင်းကို Index မထည့်ပါဘူး။ Query Pattern အလိုက် ရွေးမယ်။**

### ၁၃။ Primary Key / Unique မှာ Index ရှိပြီးသား

PostgreSQL က `PRIMARY KEY` နဲ့ `UNIQUE` Constraints အတွက် Unique B-tree Index ကို အလိုအလျောက် ဖန်တီးပေးတယ်။ [postgresql.org](https://www.postgresql.org/docs/18/ddl-constraints.html?utm_source=chatgpt.com)

ဒါကြောင့်—

```sql
UNIQUE (phone_number)
```

ရှိပြီးသားဆို ဒီအတိုင်း Index ထပ်ထည့်ဖို့ ပုံမှန်အားဖြင့် မလိုပါဘူး—

```sql
-- ဒီ Demo မှာ မလုပ်ပါနဲ့။
CREATE INDEX ix_duplicate_phone
ON constraint_users_demo(phone_number);
```

Phone နဲ့ Login User ရှာတဲ့ Query က Unique Constraint ရဲ့ Index ကို အသုံးပြုနိုင်တယ်။

### ၁၄။ Foreign Key မှာ Index အလိုအလျောက်မရ

ဒီ Column—

```sql
user_id BIGINT REFERENCES constraint_users_demo(id)
```

ကို Foreign Key သတ်မှတ်ထားရုံနဲ့ **Child Table ရဲ့ `user_id` Index ကို အလိုအလျောက် မဖန်တီးပေးပါဘူး။** [postgresql.org](https://www.postgresql.org/docs/16/ddl-constraints.html?utm_source=chatgpt.com)

User တစ်ယောက်ရဲ့ Sessions မကြာခဏရှာမယ်ဆိုရင်—

```sql
CREATE INDEX ix_demo_sessions_user
ON constraint_sessions_demo(user_id);
```

ထည့်နိုင်တယ်။

ဥပမာ Query—

```sql
SELECT id, device_name, created_at
FROM constraint_sessions_demo
WHERE user_id = 1;
```

တကယ်စမ်းတဲ့အခါ ကိုယ့် User ID ကို အသုံးပြုပါ။

### ၁၅။ Composite Index

အများဆုံး Query က—

```sql
SELECT id, device_name, created_at
FROM constraint_sessions_demo
WHERE user_id = 1
ORDER BY created_at DESC, id DESC
LIMIT 20;
```

ဖြစ်မယ်ဆိုရင် ဒီလို Index ကို စဉ်းစားနိုင်တယ်—

```sql
CREATE INDEX ix_demo_sessions_user_created
ON constraint_sessions_demo
(
    user_id,
    created_at DESC,
    id DESC
);
```

- `user_id` နဲ့ User ကို ရွေးတယ်။
- အဲဒီ User ရဲ့ Sessions ကို အချိန်အလိုက် စီတယ်။
- အချိန်တူရင် `id` နဲ့ အစဉ်တည်ငြိမ်စေတယ်။

ဒီ Index က `user_id` ကို ရှေ့ဆုံးမှာထားလို့ User-only Queries အတွက်လည်း အသုံးဝင်နိုင်တယ်။ အရင် Single-column Index နဲ့ နှစ်ခုလုံး တကယ်လိုသလားကို နောက် Query Plans ကြည့်ပြီး ဆုံးဖြတ်မယ်။

**Demo မှာ ပုံစံနှစ်မျိုးမြင်ဖို့ ပြထားတာပါ။ Production မှာ အလားတူ Index တွေကို အကြောင်းမဲ့ မစုပါဘူး။**

### ၁၆။ Partial Index

Revoke မလုပ်ရသေးတဲ့ Sessions ကိုပဲ မကြာခဏ ရှာမယ်ဆိုရင်—

```sql
CREATE INDEX ix_demo_sessions_unrevoked
ON constraint_sessions_demo(user_id)
WHERE revoked_at IS NULL;
```

လို Table ရဲ့ အချို့ Rows ကိုပဲ Index ထဲ ထည့်နိုင်တယ်။

ကိုက်ညီတဲ့ Query—

```sql
SELECT id, device_name
FROM constraint_sessions_demo
WHERE user_id = 1
  AND revoked_at IS NULL;
```

**Unrevoked ဆိုတာ Session Policy အရ အပြည့်အဝ Active ဖြစ်တယ်လို့ အမြဲမဆိုလိုပါဘူး။** Expiry စည်းမျဉ်းရှိရင် ထပ်စစ်ရမယ်။

ဒီလို Current Time ပါတဲ့ Index Predicate ကိုတော့ မရေးပါနဲ့—

```sql
-- မမှန်တဲ့ Index Definition
WHERE expires_at > CURRENT_TIMESTAMP
```

Index Definitions ထဲက Functions / Expressions တွေမှာ Immutable ဖြစ်ဖို့လိုပြီး Current Time က အမြဲပြောင်းနေတယ်။ အချိန်ကုန်သွားတာနဲ့ Row က Index ထဲက အလိုအလျောက်ထွက်ပေးမယ့် ပုံစံလည်း မဟုတ်ပါဘူး။ [postgresql.org](https://www.postgresql.org/docs/current/sql-createindex.html?utm_source=chatgpt.com)

### ၁၇။ `EXPLAIN` နဲ့ Query Plan ကြည့်ခြင်း

```sql
EXPLAIN
SELECT id, device_name
FROM constraint_sessions_demo
WHERE user_id = 1;
```

က Database က Query ကို ဘယ်လိုလုပ်ဖို့ စီစဉ်ထားလဲ ပြတယ်။

| Plan အမည်          | အခြေခံအဓိပ္ပါယ်                            |
| ------------------ | ------------------------------------------ |
| `Seq Scan`         | Table ကို တစ်ဆင့်ချင်း စစ်                 |
| `Index Scan`       | Index သုံးပြီး Rows ရှာ                    |
| `Bitmap Heap Scan` | Index ကနေ Row Locations စုယူပြီး Table ဖတ် |

**Demo Table သေးသေးမှာ `Seq Scan` ရတာ ပုံမှန်ဖြစ်နိုင်တယ်။** Rows နည်းနည်းပဲရှိရင် Table တိုက်ရိုက်ဖတ်တာ ပိုသက်သာလို့ Database က အဲဒီ Plan ရွေးနိုင်တယ်။ Index ရှိတာနဲ့ အမြဲသုံးမယ်လို့ မဆိုနိုင်ပါဘူး။ [postgresql.org](https://www.postgresql.org/docs/current/using-explain.html?utm_source=chatgpt.com)

`EXPLAIN ANALYZE` ကတော့ Query ကို **တကယ် Run ပြီး** Actual Timing ပြတယ်။ ဒီအဆင့်မှာ `SELECT` ပေါ်မှာပဲ စမ်းပါ။ `UPDATE` / `DELETE` နဲ့ သုံးရင် Changes တွေ တကယ်ဖြစ်နိုင်တယ်။

### ၁၈။ ရှိပြီးသား Table မှာ Constraint ထပ်ထည့်ခြင်း

Phone အလွတ်မဖြစ်အောင် Rule ထပ်ထည့်မယ်—

```sql
ALTER TABLE constraint_users_demo
ADD CONSTRAINT ck_demo_users_phone_nonblank
CHECK (char_length(btrim(phone_number)) > 0);
```

နောက်—

```sql
INSERT INTO constraint_users_demo
(
    phone_number,
    display_name
)
VALUES
(
    '   ',
    'Invalid Phone User'
);
```

Run ရင် Reject ဖြစ်မယ်။

**ရှိပြီးသား Data က Rule အသစ်ကို ချိုးဖောက်နေရင် Constraint ထည့်တာ မအောင်မြင်နိုင်ပါဘူး။** Schema ပြောင်းတဲ့အခါ Existing Data ကိုပါ စစ်ရတယ်။

ဒီ Nonblank Check က Phone Format Validation အပြည့် မဟုတ်သေးပါဘူး။

### ၁၉။ Constraint Error ကို API မှာ ဘယ်လိုကိုင်တွယ်မလဲ

PostgreSQL Errors တွေမှာ SQLSTATE Codes ရှိတယ်—

| SQLSTATE | အမျိုးအစား            |
| -------- | --------------------- |
| `23502`  | Not-null violation    |
| `23505`  | Unique violation      |
| `23503`  | Foreign-key violation |
| `23514`  | Check violation       |

နောက် Npgsql / Error Handling အခန်းမှာ—

- Error Message စာသားကို ခန့်မှန်းဖတ်တာထက် Code နဲ့ Constraint Name စစ်မယ်။
- သိထားတဲ့ Phone Unique Violation ကို သင့်တော်တဲ့ API Error အဖြစ် ပြန်မယ်။
- Database Error Details အကုန် Client ဆီ မပို့ဘူး။

ဥပမာ `23505` တိုင်းကို “Phone duplicate” လို့ မယူဆပါဘူး။ Token Hash Unique Constraint လည်း ချိုးဖောက်နိုင်လို့ **ဘယ် Constraint ဖြစ်တာလဲ** ထပ်စစ်ရမယ်။

### ၂၀။ Practical Exercises

**လေ့ကျင့်ခန်း ၁**

ဘာကြောင့် ဒီနှစ်ခုကို တွဲသုံးတာလဲ—

```sql
failed_login_attempts INTEGER NOT NULL
```

```sql
CHECK (failed_login_attempts >= 0)
```

**လေ့ကျင့်ခန်း ၂**

`phone_number` မှာ `UNIQUE` ရှိပြီးသားဆို တူညီတဲ့ Column အပေါ် ပုံမှန် Index ထပ်ထည့်သင့်သလား။

**လေ့ကျင့်ခန်း ၃**

ဒီ Composite Unique အတွက် ဘယ် Row က Reject ဖြစ်မလဲ—

```sql
UNIQUE (user_id, device_label)
```

```text
(1, 'phone')
(1, 'laptop')
(2, 'phone')
(1, 'phone') ထပ်ထည့်
```

**လေ့ကျင့်ခန်း ၄**

Sessions ကို—

```sql
WHERE user_id = ...
  AND revoked_at IS NULL
```

နဲ့ မကြာခဏရှာတယ်။ Partial Index တစ်ခု ရေးပါ။

### ၂၁။ Common Mistakes

| မှားလေ့ရှိတာ                           | မှန်ကန်တဲ့နားလည်မှု                         |
| -------------------------------------- | ------------------------------------------- |
| `CHECK` ရှိရင် `NULL` မဝင်             | Required ဆို `NOT NULL` ပါလို               |
| Unique ရှိတဲ့ Column ကို Index ထပ်ထည့် | ရှိပြီးသား Unique Index ကို စစ်             |
| Foreign Key ရှိရင် Child Index ရှိ     | PostgreSQL က အလိုအလျောက်မထည့်               |
| Role Check က Role ပြောင်းခွင့်စစ်ပေး   | Allowed Values ကိုသာ စစ်ပေး                 |
| Index များလေ အမြဲကောင်းလေ              | Writes၊ Storage နဲ့ Maintenance ကုန်ကျ      |
| `Seq Scan` တွေ့ရင် Error ထင်           | Small Table အတွက် မှန်ကန်တဲ့ Plan ဖြစ်နိုင် |
| `EXPLAIN ANALYZE` က မပြောင်းဘဲကြည့်ရုံ | Query ကို တကယ် Run တယ်                      |
| Unique က Phone Normalization လုပ်ပေး   | App မှာ Canonical Format သတ်မှတ်ရ           |

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၁။** `NOT NULL` က တန်ဖိုးရှိဖို့ စစ်တယ်။ `CHECK` က ရှိတဲ့တန်ဖိုး Negative မဖြစ်ဖို့ စစ်တယ်။

**၂။** တူညီတဲ့ ပုံမှန် Index ထပ်မလိုပါဘူး။ Unique Constraint အတွက် Index ရှိပြီးသားပါ။

**၃။** နောက်ဆုံး `(1, 'phone')` ထပ်ထည့်တာ Reject ဖြစ်မယ်။

**၄။**

```sql
CREATE INDEX ix_demo_sessions_user_not_revoked
ON constraint_sessions_demo(user_id)
WHERE revoked_at IS NULL;
```

အဆင့် ၁၆ မှာ တူညီတဲ့ Index ဖန်တီးပြီးသားဆို ဒီအဖြေကို ထပ် Run စရာ မလိုပါဘူး။

</details>
