## သင်ခန်းစာ ၁၅ — Relationships နဲ့ JOINs

ဒီအခန်းမှာ **Tables သီးခြားသိမ်းထားတဲ့ Users နဲ့ Sessions ကို Query တစ်ခုထဲမှာ ဘယ်လိုချိတ်ပြီး ဖတ်မလဲ** လေ့လာမယ်။

အခန်းပြီးရင်—

- `INNER JOIN` နဲ့ `LEFT JOIN` ကွာခြားချက် နားလည်မယ်။
- Session မရှိတဲ့ Users ကိုပါ ဖော်ပြနိုင်မယ်။
- User တစ်ယောက်ရဲ့ Sessions အရေအတွက် တွက်နိုင်မယ်။
- `ON` နဲ့ `WHERE` Filter နေရာမှားလို့ Result လွဲတာကို ခွဲနိုင်မယ်။

### ၁။ Concept — Relationship နဲ့ JOIN မတူပါဘူး

**Relationship** က Data တွေရဲ့ ဆက်နွယ်မှုပါ။

ဥပမာ—

> User တစ်ယောက်မှာ Sessions အများကြီး ရှိနိုင်တယ်။

**Foreign Key** က အဲဒီဆက်နွယ်မှုရဲ့ မှန်ကန်မှုကို Database မှာ ထိန်းပေးတယ်။

**JOIN** က ဆက်နွယ်တဲ့ Rows တွေကို Query Result တစ်ခုအဖြစ် ပေါင်းဖတ်ပေးတယ်။

| အရာ          | တာဝန်                                  |
| ------------ | -------------------------------------- |
| Relationship | Data တွေရဲ့ ဆက်နွယ်ပုံ                 |
| Foreign Key  | ရည်ညွှန်းထားတဲ့ Row ရှိမရှိ ထိန်းခြင်း |
| JOIN         | Query Result မှာ Rows ချိတ်ဖတ်ခြင်း    |

**Foreign Key ရှိတာနဲ့ SELECT လုပ်တိုင်း Data တွေ အလိုအလျောက် ပေါင်းမလာပါဘူး။** JOIN ကို ရေးပေးရမယ်။

JOIN လုပ်ဖို့လည်း Foreign Key ရှိဖို့ နည်းပညာအရ မဖြစ်မနေမလိုပါဘူး။ သို့သော် Relationship ကို ထိန်းသိမ်းဖို့ FK က အရေးကြီးတယ်။

### ၂။ Architecture — User နဲ့ Session

ဒီအခန်းမှာ One-to-Many Relationship ကို အဓိကသုံးမယ်—

```mermaid
erDiagram
    USERS ||--o{ USER_SESSIONS : has
    USERS {
        bigint id PK
        text display_name
    }
    USER_SESSIONS {
        bigint id PK
        bigint user_id FK
        text device_name
        timestamptz revoked_at
    }
```

ချိတ်ဆက်ရမယ့် Columns က—

```text
users.id = user_sessions.user_id
```

ဖြစ်တယ်။

Session ရဲ့ `id` နဲ့ User ရဲ့ `id` ကို တိုက်ရိုက်ချိတ်ရတာ မဟုတ်ပါဘူး။

### ၃။ Example Data ပြင်ဆင်မယ်

pgAdmin မှာ `authcourse` Database ရဲ့ Query Tool ဖွင့်ပါ။

အရင်အခန်းက Temporary Tables မလိုပါဘူး။ ဒီအခန်းအတွက် Table အသစ်တွေ သုံးမယ်။

```sql
CREATE TEMP TABLE join_users_demo
(
    id BIGINT PRIMARY KEY,
    display_name TEXT NOT NULL
);

CREATE TEMP TABLE join_sessions_demo
(
    id BIGINT PRIMARY KEY,
    user_id BIGINT NOT NULL
        REFERENCES join_users_demo(id),
    device_name TEXT NOT NULL,
    revoked_at TIMESTAMPTZ
);
```

ဒီ Demo မှာ Result နှိုင်းယှဉ်ရလွယ်အောင် IDs ကို ကိုယ်တိုင်ပေးထားတယ်။ Final Schema မှာတော့ Identity Columns သုံးမယ်။

Users ထည့်ပါ—

```sql
INSERT INTO join_users_demo (id, display_name)
VALUES
    (1, 'Aung'),
    (2, 'Tun'),
    (3, 'May');
```

Sessions ထည့်ပါ—

```sql
INSERT INTO join_sessions_demo
(
    id,
    user_id,
    device_name,
    revoked_at
)
VALUES
    (101, 1, 'Android Phone', NULL),
    (102, 1, 'Laptop Browser', CURRENT_TIMESTAMP),
    (103, 2, 'Desktop App', CURRENT_TIMESTAMP);
```

Data အခြေအနေ—

| User | Sessions                              |
| ---- | ------------------------------------- |
| Aung | Android — Unrevoked၊ Laptop — Revoked |
| Tun  | Desktop — Revoked                     |
| May  | Session မရှိ                          |

ဒီ Setup Statements တွေကို တစ်ကြိမ်ပဲ Run ပါ။ နောက် Queries တွေကို တူညီတဲ့ Connection မှာ ဆက်လုပ်မယ်။

### ၄။ `INNER JOIN` — ကိုက်ညီတဲ့ Rows တွေယူခြင်း

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    s.id AS session_id,
    s.device_name
FROM join_users_demo AS u
INNER JOIN join_sessions_demo AS s
    ON s.user_id = u.id
ORDER BY u.id, s.id;
```

Result—

| user_id | display_name | session_id | device_name    |
| ------- | ------------ | ---------- | -------------- |
| 1       | Aung         | 101        | Android Phone  |
| 1       | Aung         | 102        | Laptop Browser |
| 2       | Tun          | 103        | Desktop App    |

**May မပါဘူး။** May နဲ့ ကိုက်ညီတဲ့ Session Row မရှိလို့ပါ။

`INNER JOIN` က `ON` Condition ကိုက်တဲ့ Row Pairs တွေကို ထုတ်ပေးတယ်။ `JOIN` လို့ပဲ ရေးလည်း ဒီနေရာမှာ Inner Join ဖြစ်တယ်။

### ၅။ Table Aliases နဲ့ Column Aliases

အပေါ်က Query မှာ—

```sql
FROM join_users_demo AS u
```

က Table ကို ဒီ Query အတွင်း `u` လို့ အတိုကောက်ခေါ်တာပါ။

```sql
JOIN join_sessions_demo AS s
```

က Sessions Table ကို `s` လို့ ခေါ်တာပါ။

ဒါကြောင့်—

```sql
u.id
s.id
```

က ဘယ် Table ရဲ့ ID လဲ ရှင်းတယ်။

```sql
s.id AS session_id
```

က Result Column ကို `session_id` လို့ အမည်ပေးတာပါ။

| Expression      | အဓိပ္ပါယ်            |
| --------------- | -------------------- |
| `u`             | Users Table Alias    |
| `s`             | Sessions Table Alias |
| `AS session_id` | Output Column Alias  |

Tables နှစ်ခုလုံးမှာ `id` ရှိတဲ့အခါ `SELECT id` လို့ပဲ ရေးရင် Ambiguous Column Error ရနိုင်တယ်။

### ၆။ User Name ဘာကြောင့် ထပ်ပေါ်သလဲ

Aung မှာ Sessions နှစ်ခုရှိလို့ Result Rows နှစ်ခု ရတယ်။

ဒါက Database ထဲ User Duplicate ဖြစ်နေတာ မဟုတ်ပါဘူး။ **Session တစ်ခုချင်းနဲ့ User ကို ချိတ်ထားတဲ့ Result** ဖြစ်လို့ပါ။

ဒီ Query Result ရဲ့ Row တစ်ခုက—

> User တစ်ယောက်နဲ့ Session တစ်ခုရဲ့ ပေါင်းစပ်အချက်အလက်။

ကို ကိုယ်စားပြုတယ်။

နောက် Dapper မှာ ဒီ Flat Rows တွေကို—

```text
User
  Sessions[]
```

လို Nested Objects အဖြစ် ပြောင်းချင်ရင် Mapping သီးခြားလုပ်ရမယ်။

### ၇။ `LEFT JOIN` — Session မရှိတဲ့ User ကိုပါ ယူခြင်း

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    s.id AS session_id,
    s.device_name
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
ORDER BY u.id, s.id;
```

Result—

| user_id | display_name | session_id | device_name    |
| ------- | ------------ | ---------- | -------------- |
| 1       | Aung         | 101        | Android Phone  |
| 1       | Aung         | 102        | Laptop Browser |
| 2       | Tun          | 103        | Desktop App    |
| 3       | May          | NULL       | NULL           |

**LEFT JOIN က ဘယ်ဘက် Table ရဲ့ Rows ကို ဆက်ထားတယ်။** ညာဘက်မှာ Match မရှိရင် အဲဒီဘက် Columns တွေကို `NULL` နဲ့ ဖြည့်ပေးတယ်။ [postgresql.org](https://www.postgresql.org/docs/18/sql-select.html?utm_source=chatgpt.com)

May အတွက် Session Row အသစ် Database ထဲ ထည့်လိုက်တာ မဟုတ်ပါဘူး။ Query Result မှာပဲ `NULL` နဲ့ ဖြည့်ပြတာပါ။

### ၈။ `ON` နဲ့ `WHERE` ကွာခြားချက်

အခု **Users အားလုံးကို ပြပြီး Unrevoked Sessions ပဲ တွဲပြချင်တယ်** ဆိုပါစို့။

မှန်ကန်တဲ့ Query—

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    s.id AS session_id,
    s.device_name
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
   AND s.revoked_at IS NULL
ORDER BY u.id, s.id;
```

Result—

| user_id | display_name | session_id | device_name   |
| ------- | ------------ | ---------- | ------------- |
| 1       | Aung         | 101        | Android Phone |
| 2       | Tun          | NULL       | NULL          |
| 3       | May          | NULL       | NULL          |

`ON` မှာ—

```sql
AND s.revoked_at IS NULL
```

ထည့်ထားလို့ Unrevoked Session ကိုပဲ Match လုပ်တယ်။ မရှိလည်း ဘယ်ဘက် User ကို ဆက်ထားတယ်။

ဒီလို `WHERE` ထဲ ရွှေ့လိုက်ရင်တော့—

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    s.id AS session_id,
    s.device_name
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
WHERE s.revoked_at IS NULL
ORDER BY u.id, s.id;
```

Result—

| user_id | display_name | session_id | device_name   |
| ------- | ------------ | ---------- | ------------- |
| 1       | Aung         | 101        | Android Phone |
| 3       | May          | NULL       | NULL          |

**Tun ပျောက်သွားတယ်။ May ကတော့ ဆက်ပါနေတယ်။**

အကြောင်းရင်းက—

- Tun မှာ Match ဖြစ်တဲ့ Revoked Session ရှိတယ်။ နောက် `WHERE` က အဲဒီ Row ကို ဖယ်တယ်။
- May မှာ Session မရှိလို့ Right-side Columns က `NULL` ဖြစ်တယ်။ `revoked_at IS NULL` နဲ့ ကိုက်တယ်။

ဒါကြောင့် **Right Table Condition ကို WHERE ထည့်တိုင်း LEFT JOIN က INNER JOIN ဖြစ်သွားတယ်** လို့ အလွတ်မမှတ်ပါနဲ့။ Condition က `NULL` ကို ဘယ်လိုကိုင်တွယ်သလဲပေါ် မူတည်တယ်။

Outer Join မှာ `ON` နဲ့ `WHERE` နေရာက Result ကို ပြောင်းစေနိုင်တယ်။ [postgresql.org](https://www.postgresql.org/docs/17/queries-table-expressions.html?utm_source=chatgpt.com)

### ၉။ Session လုံးဝမရှိတဲ့ Users ရှာခြင်း

```sql
SELECT
    u.id,
    u.display_name
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
WHERE s.id IS NULL
ORDER BY u.id;
```

Result—

| id  | display_name |
| --- | ------------ |
| 3   | May          |

ဒီမှာ `s.id` က Session ရှိရင် `NULL` မဖြစ်တဲ့ Primary Key ပါ။

**`s.revoked_at IS NULL` နဲ့ Session မရှိတာ မစစ်ပါနဲ့။** Session ရှိပြီး Revoke မလုပ်ရသေးတာလည်း `NULL` ဖြစ်နိုင်လို့ပါ။

### ၁၀။ Unrevoked Session မရှိတဲ့ Users ရှာခြင်း

```sql
SELECT
    u.id,
    u.display_name
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
   AND s.revoked_at IS NULL
WHERE s.id IS NULL
ORDER BY u.id;
```

Result—

| id  | display_name |
| --- | ------------ |
| 2   | Tun          |
| 3   | May          |

Tun မှာ Sessions ရှိပေမယ့် Unrevoked မရှိဘူး။ May မှာ Sessions လုံးဝမရှိဘူး။

**“Session မရှိ” နဲ့ “Unrevoked Session မရှိ” က Business Meaning မတူပါဘူး။**

### ၁၁။ `EXISTS` — ရှိမရှိပဲ သိချင်တဲ့အခါ

Session ရှိတဲ့ Users ကို တစ်ယောက်တစ်ကြောင်းပဲ ထုတ်ချင်ရင်—

```sql
SELECT
    u.id,
    u.display_name
FROM join_users_demo AS u
WHERE EXISTS
(
    SELECT 1
    FROM join_sessions_demo AS s
    WHERE s.user_id = u.id
)
ORDER BY u.id;
```

Result—

| id  | display_name |
| --- | ------------ |
| 1   | Aung         |
| 2   | Tun          |

Aung မှာ Sessions နှစ်ခုရှိပေမယ့် User Row တစ်ကြောင်းပဲ ရတယ်။

`EXISTS` က Subquery မှာ Row အနည်းဆုံးတစ်ခု ရှိမရှိ စစ်တာပါ။ `SELECT 1` ထဲက `1` ကို Result အဖြစ် ပြန်ယူဖို့ မဟုတ်ပါဘူး။ [postgresql.org](https://www.postgresql.org/docs/current/functions-subquery.html?utm_source=chatgpt.com)

Session မရှိတဲ့ Users အတွက်—

```sql
SELECT
    u.id,
    u.display_name
FROM join_users_demo AS u
WHERE NOT EXISTS
(
    SELECT 1
    FROM join_sessions_demo AS s
    WHERE s.user_id = u.id
)
ORDER BY u.id;
```

May တစ်ယောက်ပဲ ရမယ်။

### ၁၂။ User တစ်ယောက်စီရဲ့ Session Count

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    COUNT(s.id) AS session_count
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
GROUP BY u.id, u.display_name
ORDER BY u.id;
```

Result—

| user_id | display_name | session_count |
| ------- | ------------ | ------------- |
| 1       | Aung         | 2             |
| 2       | Tun          | 1             |
| 3       | May          | 0             |

`GROUP BY` က User တစ်ယောက်ချင်းအလိုက် Rows စုပေးပြီး `COUNT(s.id)` က Session IDs အရေအတွက် တွက်ပေးတယ်။

**ဒီနေရာမှာ `COUNT(*)` မသုံးရတဲ့အကြောင်း**

May အတွက် LEFT JOIN Result မှာ `NULL` ဖြည့်ထားတဲ့ Row တစ်ကြောင်းရှိတယ်။

- `COUNT(*)` → အဲဒီ Row ပါတွက်လို့ `1`
- `COUNT(s.id)` → `NULL` ကို မတွက်လို့ `0`

Sessions ရေတွက်ချင်တာဖြစ်လို့ `COUNT(s.id)` သုံးထားတယ်။

### ၁၃။ Total နဲ့ Unrevoked Count တွဲထုတ်ခြင်း

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    COUNT(s.id) AS total_sessions,
    COUNT(s.id) FILTER
    (
        WHERE s.revoked_at IS NULL
    ) AS unrevoked_sessions
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
GROUP BY u.id, u.display_name
ORDER BY u.id;
```

Result—

| user_id | display_name | total_sessions | unrevoked_sessions |
| ------- | ------------ | -------------- | ------------------ |
| 1       | Aung         | 2              | 1                  |
| 2       | Tun          | 1              | 0                  |
| 3       | May          | 0              | 0                  |

May ရဲ့ Joined Row မှာ `revoked_at IS NULL` မှန်ပေမယ့် `s.id` က `NULL` ဖြစ်လို့ Count ထဲ မဝင်ဘူး။

နောက် Admin User List မှာ Session Counts ပြချင်ရင် ဒီသဘောတရား အသုံးဝင်မယ်။

### ၁၄။ `HAVING` — စုတွက်ပြီးသား Result ကို Filter

Sessions နှစ်ခုနဲ့အထက်ရှိတဲ့ Users—

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    COUNT(s.id) AS session_count
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
GROUP BY u.id, u.display_name
HAVING COUNT(s.id) >= 2
ORDER BY u.id;
```

Aung တစ်ယောက်ပဲ ရမယ်။

| Clause   | Filter လုပ်တဲ့အဆင့်             |
| -------- | ------------------------------- |
| `WHERE`  | Group မလုပ်ခင် Rows             |
| `HAVING` | Group လုပ်ပြီး Aggregate Result |

ဒါက နားလည်ဖို့ Logical Processing ပုံစံပါ။ Database က Physical Execution Plan ကို အခြားပုံစံနဲ့ Optimize လုပ်နိုင်တယ်။

### ၁၅။ JOIN အမျိုးအစားများ

| JOIN         | ပြန်ပေးတဲ့အရာ                                  |
| ------------ | ---------------------------------------------- |
| `INNER JOIN` | နှစ်ဘက် Match ဖြစ်တဲ့ Rows                     |
| `LEFT JOIN`  | ဘယ်ဘက် Rows အားလုံးနဲ့ Match ဖြစ်တဲ့ညာဘက် Data |
| `RIGHT JOIN` | ညာဘက် Rows အားလုံးနဲ့ Match ဖြစ်တဲ့ဘယ်ဘက် Data |
| `FULL JOIN`  | နှစ်ဘက်လုံးရဲ့ Match / Unmatched Rows          |
| `CROSS JOIN` | ဘယ်ဘက် Row တိုင်းကို ညာဘက် Row တိုင်းနဲ့ တွဲ   |

AuthCourse မှာ `INNER JOIN` နဲ့ `LEFT JOIN` ကို အများဆုံးသုံးမယ်။

အခု Users သုံးယောက်နဲ့ Sessions သုံးခုကို CROSS JOIN လုပ်ရင်—

```sql
SELECT
    u.display_name,
    s.device_name
FROM join_users_demo AS u
CROSS JOIN join_sessions_demo AS s;
```

`3 × 3 = 9` Rows ရမယ်။ Session ပိုင်ရှင်နဲ့ မဆိုင်ဘဲ အကုန်တွဲတာဖြစ်တယ်။

### ၁၆။ JOIN Condition မှားရင်

မမှန်တဲ့ Relationship—

```sql
ON s.id = u.id
```

မှန်တဲ့ Relationship—

```sql
ON s.user_id = u.id
```

ဒီ Demo မှာ Session IDs က `101`၊ `102`၊ `103` ဖြစ်ပြီး User IDs က `1`၊ `2`၊ `3` ဖြစ်လို့ ပထမ Condition နဲ့ Match မရဘူး။

Production မှာ IDs မတော်တဆ တူနေရင် ပိုဆိုးတယ်။ Query က Error မတက်ဘဲ **မှားတဲ့ Data ကို ပြန်ပေးနိုင်တယ်။**

ဒါကြောင့် JOIN တစ်ခုရေးတိုင်း—

> ဘယ် Key က ဘယ် Key ကို ရည်ညွှန်းနေတာလဲ။

ဆိုတာ အရင်စစ်မယ်။

### ၁၇။ One-to-Many နှစ်ခုချိတ်ရင် Count တိုးနိုင်တယ်

နောက် User တစ်ယောက်မှာ—

- Sessions ၂ ခု
- Password Reset Tokens ၃ ခု

ရှိတယ်ဆိုပါစို့။

နှစ် Table လုံးကို User နဲ့ တိုက်ရိုက် JOIN လုပ်ရင် **၂ × ၃ = ၆ Row Pairs** ရနိုင်တယ်။ အဲဒီ Result မှာ ရိုးရိုး Count လုပ်ရင် အရေအတွက်မှားနိုင်တယ်။

ဖြေရှင်းဖို့—

- Child Table တစ်ခုစီကို အရင် Aggregate လုပ်ပြီးမှ JOIN လုပ်ခြင်း
- လိုအပ်သလို `COUNT(DISTINCT ...)` သုံးခြင်း
- ရှိမရှိပဲလိုရင် `EXISTS` သုံးခြင်း

တို့ကို စဉ်းစားမယ်။

**Duplicate Rows မြင်တိုင်း `DISTINCT` ထည့်လိုက်တာထက် Row တစ်ကြောင်းက ဘာကို ကိုယ်စားပြုသလဲ အရင်စစ်ပါ။**

### ၁၈။ AuthCourse မှာ အသုံးချမယ့်နေရာ

| လိုအပ်ချက်                                | သင့်တော်တဲ့ Query ပုံစံ               |
| ----------------------------------------- | ------------------------------------- |
| Session နဲ့ User Information တွဲယူ        | `INNER JOIN`                          |
| User အားလုံးနဲ့ Session Count             | `LEFT JOIN` + Aggregate               |
| Session မရှိတဲ့ Users                     | `NOT EXISTS` / Anti-join              |
| User တစ်ယောက်မှာ Unrevoked Session ရှိလား | `EXISTS`                              |
| User Profile တစ်ခုသာလို                   | JOIN မလိုနိုင်၊ Users Table တစ်ခုတည်း |

JOIN နဲ့ Data ဆက်နွယ်မှုမှန်နေခြင်းက Authorization အစားမထိုးပါဘူး။ Request ပို့သူက အခြား User ရဲ့ Sessions ကို ကြည့်ခွင့်ရှိမရှိ API က စစ်ရမယ်။

### ၁၉။ Practical Exercises

**လေ့ကျင့်ခန်း ၁**

Unrevoked Sessions ရှိတဲ့ Users ရဲ့ Name နဲ့ Device Name ကို `INNER JOIN` နဲ့ ထုတ်ပါ။

**လေ့ကျင့်ခန်း ၂**

Users အားလုံးအတွက် Unrevoked Session Count ထုတ်ပါ။ Session မရှိရင် `0` ဖြစ်ရမယ်။

**လေ့ကျင့်ခန်း ၃**

`NOT EXISTS` နဲ့ Unrevoked Session မရှိတဲ့ Users ကို ရှာပါ။

**လေ့ကျင့်ခန်း ၄**

ဒီ Query မှာ `COUNT(*)` နဲ့ `COUNT(s.id)` ဘာကြောင့် မတူတာလဲ ဖြေပါ—

```sql
SELECT
    u.display_name,
    COUNT(*) AS joined_rows,
    COUNT(s.id) AS session_count
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
GROUP BY u.id, u.display_name
ORDER BY u.id;
```

### ၂၀။ Common Mistakes

| မှားလေ့ရှိတာ                                    | စစ်သင့်တာ                                  |
| ----------------------------------------------- | ------------------------------------------ |
| Session ID နဲ့ User ID ချိတ်                    | `s.user_id = u.id` ဖြစ်ရမယ်                |
| User Name ထပ်တာကို Duplicate User ထင်           | Result Row ရဲ့ အဓိပ္ပါယ်စစ်                |
| Session မရှိတာကို `revoked_at IS NULL` နဲ့စစ်   | `s.id IS NULL` သို့မဟုတ် `NOT EXISTS` သုံး |
| LEFT JOIN Filter ကို WHERE ထဲ အမြဲထည့်          | ဘယ်ဘက် Rows ဆက်ထားချင်လား စစ်              |
| LEFT JOIN နဲ့ `COUNT(*)` သုံးပြီး Sessions တွက် | Non-null Child Key ကို Count လုပ်          |
| Child Tables အများကြီး JOIN ပြီး Count မှား     | Row Multiplication ဖြစ်မဖြစ် စစ်           |
| `SELECT *` နဲ့ IDs ရော                          | Columns နဲ့ Aliases ကို Explicit ရေး       |

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၁။**

```sql
SELECT
    u.display_name,
    s.device_name
FROM join_users_demo AS u
INNER JOIN join_sessions_demo AS s
    ON s.user_id = u.id
WHERE s.revoked_at IS NULL
ORDER BY u.id, s.id;
```

Aung နဲ့ Android Phone ရမယ်။

**၂။**

```sql
SELECT
    u.id,
    u.display_name,
    COUNT(s.id) AS unrevoked_sessions
FROM join_users_demo AS u
LEFT JOIN join_sessions_demo AS s
    ON s.user_id = u.id
   AND s.revoked_at IS NULL
GROUP BY u.id, u.display_name
ORDER BY u.id;
```

Counts က Aung `1`၊ Tun `0`၊ May `0` ဖြစ်မယ်။

**၃။**

```sql
SELECT
    u.id,
    u.display_name
FROM join_users_demo AS u
WHERE NOT EXISTS
(
    SELECT 1
    FROM join_sessions_demo AS s
    WHERE s.user_id = u.id
      AND s.revoked_at IS NULL
)
ORDER BY u.id;
```

Tun နဲ့ May ရမယ်။

**၄။** May အတွက် LEFT JOIN က Null-filled Row တစ်ကြောင်း ဖန်တီးပေးထားတယ်။ `COUNT(*)` က အဲဒီ Row ကိုတွက်ပြီး `COUNT(s.id)` က `NULL` ကို မတွက်တာကြောင့် ကွာတာပါ။

</details>
