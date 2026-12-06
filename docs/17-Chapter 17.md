## သင်ခန်းစာ ၁၇ — Project ရဲ့ Database Schema ရေးဆွဲခြင်း

အရင်အခန်းတွေမှာ လေ့လာထားတဲ့ Data Types၊ Constraints၊ Relationships နဲ့ Transactions ကို ပေါင်းပြီး **AuthCourse API က တကယ်အသုံးပြုမယ့် Database Tables** တွေ ဖန်တီးမယ်။

ဒီအခန်းပြီးရင်—

- Tables လေးခုနဲ့ ဆက်နွယ်ပုံကို နားလည်မယ်။
- Schema Script ကို `authcourse` Database မှာ Run နိုင်မယ်။
- Constraints နဲ့ Relationships မှန်မမှန် စမ်းနိုင်မယ်။

**ဒီ Schema က နောက်သင်ခန်းစာတွေအတွက် အခြေခံ Version ပါ။** လိုအပ်ချက်အသစ်ရှိလာရင် နောက် Script အသစ်နဲ့ ပြောင်းမယ်။

### ၁။ Concept — Tables ဘယ်နှခုလိုမလဲ

| Table                   | တာဝန်                                            |
| ----------------------- | ------------------------------------------------ |
| `users`                 | Account၊ Password Hash၊ Role၊ Status နဲ့ Lockout |
| `user_sessions`         | Login ဝင်ထားတဲ့ Device / Session တစ်ခုချင်း      |
| `refresh_tokens`        | Session အတွက် Refresh Token Hash နဲ့ သက်တမ်း     |
| `password_reset_tokens` | Password Reset Token Hash နဲ့ အသုံးပြုပြီးမှု    |

**Access JWT တစ်ခုချင်းကို Database မှာ မသိမ်းပါဘူး။** JWT ထဲမှာ User ID နဲ့ Session ID ထည့်ပြီး သတ်မှတ်ထားတဲ့ Auth Flow အတိုင်း စစ်မယ်။

Refresh Token နဲ့ Password Reset Token တွေကိုတော့ **မူရင်း Token အစား Hash** သိမ်းမယ်။

### ၂။ Architecture — Tables ဆက်နွယ်ပုံ

```mermaid
erDiagram
    USERS ||--o{ USER_SESSIONS : has
    USERS ||--o{ REFRESH_TOKENS : owns
    USER_SESSIONS ||--o{ REFRESH_TOKENS : contains
    USERS ||--o{ PASSWORD_RESET_TOKENS : requests

    USERS {
        bigint id PK
        text phone_number UK
        text password_hash
        text role
        text account_type
        text status
    }

    USER_SESSIONS {
        bigint id PK
        bigint user_id FK
        timestamptz revoked_at
    }

    REFRESH_TOKENS {
        bigint id PK
        bigint user_id FK
        bigint session_id FK
        text token_hash UK
        timestamptz expires_at
        timestamptz revoked_at
    }

    PASSWORD_RESET_TOKENS {
        bigint id PK
        bigint user_id FK
        text token_hash UK
        timestamptz expires_at
        timestamptz used_at
    }
```

User တစ်ယောက်မှာ Sessions အများကြီး ရှိနိုင်တယ်။ Session တစ်ခုမှာလည်း **Rotation လုပ်ထားတဲ့ Refresh Token Records အများကြီး** ရှိနိုင်တယ်။

Old Refresh Token ကို Rotate လုပ်တဲ့အခါ အရင် Record ကို ချက်ချင်းဖျက်မယ့်အစား Revoked အဖြစ် ဆက်ထားမယ်။ နောက် Token Reuse စစ်တဲ့အခါ အသုံးဝင်တယ်။

### ၃။ Account Rules ကို သတ်မှတ်ထားမယ်

| အချက်        | Values                           |
| ------------ | -------------------------------- |
| Role         | `ADMIN`၊ `STAFF`၊ `USER`         |
| Account Type | `PREPAID`၊ `CREDIT`              |
| Status       | `ACTIVE`၊ `SUSPENDED`၊ `BLOCKED` |

Course Policy—

- Self-register → `USER` + `PREPAID`
- Staff → `USER` + `CREDIT` ဖန်တီးနိုင်
- Admin → `ADMIN` / `STAFF` / `USER` + `CREDIT` ဖန်တီးနိုင်
- Role နဲ့ Account Type ကို ပုံမှန် Edit API ကနေ ပြောင်းခွင့်မပေး
- Lockout ကို နောက် Auth Logic မှာ Attempts ၅ ကြိမ်၊ ၁၅ မိနစ် စီမံမယ်

**Database CHECK က Allowed Values / Combinations ကို ထိန်းမယ်။** ဘယ်သူက ဘယ် Account ဖန်တီးခွင့်ရှိလဲဆိုတာ Service နဲ့ Authorization က စစ်မယ်။

### ၄။ `users` ထဲက Fields

| Column                  | ရည်ရွယ်ချက်                                                                  |
| ----------------------- | ---------------------------------------------------------------------------- |
| `phone_number`          | Login Identifier၊ Normalized Format သိမ်းမယ်                                 |
| `display_name`          | ပြသမယ့်အမည်                                                                  |
| `password_hash`         | BCrypt Password Hash                                                         |
| `failed_login_attempts` | Login Failure Counter                                                        |
| `locked_until`          | ယာယီ Lock ပြီးဆုံးချိန်                                                      |
| `created_by`            | Account ဖန်တီးပေးတဲ့ User ID၊ Self-register / Bootstrap မှာ `NULL` ဖြစ်နိုင် |
| `created_at`            | ဖန်တီးချိန်                                                                  |
| `updated_at`            | နောက်ဆုံးပြင်ချိန်                                                           |

`created_by` က `users.id` ကို ပြန်ရည်ညွှန်းတဲ့ **Self-referencing Foreign Key** ဖြစ်မယ်။

### ၅။ Code မရေးခင် Database စစ်မယ်

pgAdmin မှာ `authcourse` Query Tool ဖွင့်ပြီး—

```sql
SELECT current_database();
```

Run ပါ။ `authcourse` ဖြစ်ရမယ်။

အမည်တူ Tables ရှိပြီးသားလား စစ်ပါ—

```sql
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN
  (
      'users',
      'user_sessions',
      'refresh_tokens',
      'password_reset_tokens'
  )
ORDER BY table_name;
```

**အောက်က Script က Tables မရှိသေးတဲ့ Course Database အတွက်ပါ။** ရှိပြီးသား Tables ကို ဖျက်ပြီး ပြန်ဖန်တီးဖို့ Script မဟုတ်ပါဘူး။

`IF NOT EXISTS` နဲ့ ကျော်မရေးထားတာက Existing Table Structure မတူတာကို တိတ်တဆက်လက်မသွားစေချင်လို့ပါ။

### ၆။ Schema Script အပြည့်အစုံ

Project Root အောက်မှာ ကိုယ်တိုင်—

```text
database/001_initial_schema.sql
```

File ဖန်တီးပြီး အောက်ပါ SQL ကို ထည့်ထားပါ။ ပြီးရင် pgAdmin မှာ **Script အပြည့်အစုံ** Run ပါ။

```sql
BEGIN;

CREATE TABLE public.users
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    phone_number TEXT NOT NULL,
    display_name TEXT NOT NULL,
    password_hash TEXT NOT NULL,
    profile_url TEXT,

    role TEXT NOT NULL DEFAULT 'USER',
    account_type TEXT NOT NULL DEFAULT 'PREPAID',
    status TEXT NOT NULL DEFAULT 'ACTIVE',

    failed_login_attempts INTEGER NOT NULL DEFAULT 0,
    locked_until TIMESTAMPTZ,

    created_by BIGINT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT uq_users_phone_number
        UNIQUE (phone_number),

    CONSTRAINT ck_users_phone_nonblank
        CHECK (char_length(btrim(phone_number)) > 0),

    CONSTRAINT ck_users_display_name
        CHECK (char_length(btrim(display_name)) BETWEEN 1 AND 100),

    CONSTRAINT ck_users_password_hash_nonblank
        CHECK (char_length(btrim(password_hash)) > 0),

    CONSTRAINT ck_users_role
        CHECK (role IN ('ADMIN', 'STAFF', 'USER')),

    CONSTRAINT ck_users_account_type
        CHECK (account_type IN ('PREPAID', 'CREDIT')),

    CONSTRAINT ck_users_status
        CHECK (status IN ('ACTIVE', 'SUSPENDED', 'BLOCKED')),

    CONSTRAINT ck_users_prepaid_role
        CHECK (account_type <> 'PREPAID' OR role = 'USER'),

    CONSTRAINT ck_users_failed_login_attempts
        CHECK (failed_login_attempts >= 0),

    CONSTRAINT fk_users_created_by
        FOREIGN KEY (created_by)
        REFERENCES public.users(id)
        ON DELETE RESTRICT
);

CREATE TABLE public.user_sessions
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id BIGINT NOT NULL,

    ip_address TEXT,
    user_agent TEXT,
    device_name TEXT,

    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    revoked_at TIMESTAMPTZ,

    CONSTRAINT fk_user_sessions_user
        FOREIGN KEY (user_id)
        REFERENCES public.users(id)
        ON DELETE RESTRICT,

    CONSTRAINT uq_user_sessions_id_user
        UNIQUE (id, user_id)
);

CREATE TABLE public.refresh_tokens
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,

    user_id BIGINT NOT NULL,
    session_id BIGINT NOT NULL,

    token_hash TEXT NOT NULL,
    expires_at TIMESTAMPTZ NOT NULL,
    revoked_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT uq_refresh_tokens_token_hash
        UNIQUE (token_hash),

    CONSTRAINT ck_refresh_tokens_hash_nonblank
        CHECK (char_length(btrim(token_hash)) > 0),

    CONSTRAINT ck_refresh_tokens_expiry
        CHECK (expires_at > created_at),

    CONSTRAINT fk_refresh_tokens_user
        FOREIGN KEY (user_id)
        REFERENCES public.users(id)
        ON DELETE RESTRICT,

    CONSTRAINT fk_refresh_tokens_session_user
        FOREIGN KEY (session_id, user_id)
        REFERENCES public.user_sessions(id, user_id)
        ON DELETE RESTRICT
);

CREATE TABLE public.password_reset_tokens
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id BIGINT NOT NULL,

    token_hash TEXT NOT NULL,
    expires_at TIMESTAMPTZ NOT NULL,
    used_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT uq_password_reset_tokens_token_hash
        UNIQUE (token_hash),

    CONSTRAINT ck_password_reset_tokens_hash_nonblank
        CHECK (char_length(btrim(token_hash)) > 0),

    CONSTRAINT ck_password_reset_tokens_expiry
        CHECK (expires_at > created_at),

    CONSTRAINT fk_password_reset_tokens_user
        FOREIGN KEY (user_id)
        REFERENCES public.users(id)
        ON DELETE RESTRICT
);

CREATE INDEX ix_users_created_by
    ON public.users(created_by);

CREATE INDEX ix_user_sessions_user_created
    ON public.user_sessions(user_id, created_at DESC, id DESC);

CREATE INDEX ix_refresh_tokens_session_user
    ON public.refresh_tokens(session_id, user_id);

CREATE INDEX ix_refresh_tokens_user
    ON public.refresh_tokens(user_id);

CREATE INDEX ix_refresh_tokens_expires_at
    ON public.refresh_tokens(expires_at);

CREATE INDEX ix_password_reset_tokens_user
    ON public.password_reset_tokens(user_id);

CREATE INDEX ix_password_reset_tokens_expires_at
    ON public.password_reset_tokens(expires_at);

COMMIT;
```

Script Error ဖြစ်ရင် နောက် Query မလုပ်ခင်—

```sql
ROLLBACK;
```

နဲ့ Transaction ကို ရှင်းပါ။ Error အကြောင်းရင်းကို ပြင်ပြီးမှ ပြန် Run ပါ။

### ၇။ Composite Foreign Key ဘာကြောင့်ထည့်ထားသလဲ

`refresh_tokens` မှာ—

```text
user_id
session_id
```

နှစ်ခုလုံး သိမ်းထားတယ်။

သီးခြား Foreign Keys နှစ်ခုရှိရုံနဲ့ ဒီအမှားကို မတားနိုင်ပါဘူး—

```text
Token User   → User 1
Token Session → User 2 ရဲ့ Session
```

User နှစ်ယောက်လုံးလည်း ရှိတယ်၊ Session လည်း ရှိတယ်။ ဒါပေမယ့် ပိုင်ရှင်မကိုက်ဘူး။

ဒါကြောင့်—

```sql
FOREIGN KEY (session_id, user_id)
REFERENCES public.user_sessions(id, user_id)
```

နဲ့ **Session ID နဲ့ User ID အတွဲ တူရမယ်** လို့ ထိန်းထားတာပါ။

ရည်ညွှန်းမယ့်အတွဲအတွက်—

```sql
UNIQUE (id, user_id)
```

ကို Sessions Table မှာ ထည့်ထားတယ်။ PostgreSQL မှာ Foreign Key က Columns အတွဲကိုလည်း ရည်ညွှန်းနိုင်ပါတယ်။ [postgresql.org](https://www.postgresql.org/docs/current/ddl-constraints.html?utm_source=chatgpt.com)

ဒီ Composite Unique က `id` ရဲ့ Primary Key ကို အစားထိုးတာ မဟုတ်ပါဘူး။ ပိုင်ရှင်ကိုပါ ချိတ်စစ်တဲ့ FK အတွက် ထပ်ထည့်ထားတာပါ။

### ၈။ Index တွေကို Query လိုအပ်ချက်နဲ့ ချိတ်ကြည့်မယ်

| Index / Constraint      | အဓိကအသုံး                               |
| ----------------------- | --------------------------------------- |
| Phone Unique            | Login / Register မှာ Phone ရှာခြင်း     |
| Token Hash Unique       | Refresh / Reset မှာ Hash နဲ့ ရှာခြင်း   |
| Sessions User + Created | User ရဲ့ Sessions စာရင်း                |
| Refresh Tokens Session  | Session တစ်ခုရဲ့ Tokens Revoke          |
| Refresh Tokens User     | User ရဲ့ Tokens အားလုံး Revoke          |
| Reset Tokens User       | User ရဲ့ Reset Tokens စီမံ              |
| Token Expiry Indexes    | သက်တမ်းကုန် Records ရှင်းဖို့ ရွေးခြင်း |
| Users Created By        | Creator နဲ့ဆိုင်တဲ့ Queries / FK Lookup |

Primary Key နဲ့ Unique Constraints တွေရဲ့ Index ကို ထပ်မထည့်ထားပါဘူး။

အခု Indexes တွေက သိထားတဲ့ Queries အတွက် စတင်ရွေးချယ်ထားတာပါ။ နောက် Data နဲ့ Query Plans ကြည့်ပြီး ပြင်နိုင်တယ်။

### ၉။ Schema က မလုပ်ပေးသေးတဲ့အရာများ

**Hash မှန်မမှန် မစစ်ပေးဘူး**

```sql
CHECK (char_length(btrim(password_hash)) > 0)
```

က စာသားအလွတ်မဖြစ်တာပဲ စစ်တယ်။ BCrypt Hash မှန်မမှန် မစစ်ဘူး။

**Account ဖန်တီးခွင့် မစစ်ပေးဘူး**

`created_by` ရှိတာနဲ့ Creator က Admin / Staff ဖြစ်ကြောင်း၊ ဖန်တီးခွင့်ရှိကြောင်း မအာမခံဘူး။ Service မှာ စစ်မယ်။

**Role / Account Type မပြောင်းနိုင်အောင် မပိတ်ထားဘူး**

Allowed Values နဲ့ Combination ကိုပဲ CHECK စစ်တယ်။ ပုံမှန် API ကနေ ပြောင်းခွင့်မပေးခြင်းကို Service Contract နဲ့ ထိန်းမယ်။

**`updated_at` အလိုအလျောက် မပြောင်းဘူး**

Repositories ရဲ့ UPDATE Queries မှာ—

```sql
updated_at = CURRENT_TIMESTAMP
```

ထည့်မယ်။

**Session Revoke ဖြစ်တာနဲ့ JWT အလိုအလျောက် မပိတ်ဘူး**

Database State ကို Auth Pipeline က စစ်သုံးမှ သက်ရောက်မယ်။ Immediate Session Validation အကြောင်းကို နောက် Auth အခန်းမှာ ဆက်သင်မယ်။

### ၁၀။ Tables ဖန်တီးပြီးကြောင်း စစ်မယ်

```sql
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN
  (
      'users',
      'user_sessions',
      'refresh_tokens',
      'password_reset_tokens'
  )
ORDER BY table_name;
```

Tables လေးခု ရသင့်တယ်။

Columns ကြည့်ဖို့—

```sql
SELECT
    column_name,
    data_type,
    is_nullable,
    column_default
FROM information_schema.columns
WHERE table_schema = 'public'
  AND table_name = 'users'
ORDER BY ordinal_position;
```

Indexes ကြည့်ဖို့—

```sql
SELECT tablename, indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
  AND tablename IN
  (
      'users',
      'user_sessions',
      'refresh_tokens',
      'password_reset_tokens'
  )
ORDER BY tablename, indexname;
```

### ၁၁။ Practical — User → Session → Token ချိတ်စမ်းမယ်

Demo Data ကို Database ထဲ မကျန်စေဖို့ **Transaction အတွင်း စမ်းပြီး နောက်ဆုံး Rollback** လုပ်မယ်။

**တစ်ဆင့်ချင်း Run ပါ—**

```sql
BEGIN;
```

```sql
INSERT INTO public.users
(
    phone_number,
    display_name,
    password_hash
)
VALUES
(
    '09900000001',
    'Schema Test User',
    'DEMO_ONLY_NOT_A_VALID_PASSWORD_HASH'
)
RETURNING id, role, account_type, status;
```

ဒီ Password Value က Schema စမ်းဖို့သာ ဖြစ်ပြီး Login လုပ်နိုင်တဲ့ BCrypt Hash မဟုတ်ပါဘူး။

Session နဲ့ Token ထည့်မယ်—

```sql
WITH new_session AS
(
    INSERT INTO public.user_sessions
    (
        user_id,
        device_name
    )
    SELECT
        id,
        'Schema Test Device'
    FROM public.users
    WHERE phone_number = '09900000001'
    RETURNING id, user_id
)
INSERT INTO public.refresh_tokens
(
    user_id,
    session_id,
    token_hash,
    expires_at
)
SELECT
    user_id,
    id,
    'DEMO_ONLY_REFRESH_HASH_001',
    CURRENT_TIMESTAMP + INTERVAL '7 days'
FROM new_session
RETURNING id, user_id, session_id;
```

JOIN နဲ့ ပြန်ကြည့်မယ်—

```sql
SELECT
    u.id AS user_id,
    u.display_name,
    s.id AS session_id,
    s.device_name,
    t.id AS refresh_token_id,
    t.expires_at
FROM public.users AS u
INNER JOIN public.user_sessions AS s
    ON s.user_id = u.id
INNER JOIN public.refresh_tokens AS t
    ON t.session_id = s.id
   AND t.user_id = s.user_id
WHERE u.phone_number = '09900000001';
```

Row ရရင် Relationship မှန်ကြောင်း တွေ့ရပြီ။

နောက်ဆုံး—

```sql
ROLLBACK;
```

လုပ်ပါ။

ပြန်စစ်မယ်—

```sql
SELECT id
FROM public.users
WHERE phone_number = '09900000001';
```

Zero Rows ဖြစ်ရမယ်။ Tables တွေကတော့ ဆက်ရှိမယ်။ Schema ဖန်တီးတဲ့ Transaction ကို အရင် Commit လုပ်ထားပြီးသားဖြစ်လို့ပါ။

### ၁၂။ Schema Script ကို Git မှာ သိမ်းမယ်

`database/001_initial_schema.sql` ထဲမှာ **Schema Script ပဲ ထားပါ။** အပေါ်က Fake Password / Token ပါတဲ့ Demo Inserts ကို Initial Schema ထဲ မထည့်ပါနဲ့။

Project Root မှာ—

```powershell
git status
```

```powershell
git add database/001_initial_schema.sql
```

```powershell
git diff --cached
```

စစ်ပြီး—

```powershell
git commit -m "feat: add initial authentication database schema"
```

လုပ်နိုင်တယ်။

**Git Commit က Database မှာ SQL Run ပေးတာ မဟုတ်ပါဘူး။** Script ကို Version Control ထဲ သိမ်းတာပါ။

ဒီ Script ကို အသုံးပြုပြီးသား Database ပြင်ချင်ရင် အရင် Script ပြန်ရေးပြီး ထပ် Run မယ့်အစား နောက် Migration Script အသစ်ရေးမယ်။

### ၁၃။ Common Mistakes

| မှားလေ့ရှိတာ                                       | စစ်သင့်တာ                                   |
| -------------------------------------------------- | ------------------------------------------- |
| Existing Project Database မှာ Run                  | `current_database()` စစ်                    |
| Script ကို ထပ် Run                                 | Initial Script က တစ်ကြိမ်ဖန်တီးဖို့ ဖြစ်တယ် |
| Error ပြီး ဆက် Query လုပ်                          | `ROLLBACK` နဲ့ Transaction ရှင်း            |
| User / Session FK သီးခြားရှိလို့ Owner ကိုက်ပြီထင် | Composite Relationship စစ်                  |
| Token Hash Column ထဲ မူရင်း Token သိမ်း            | Server က Hash ထုတ်ပြီး သိမ်း                |
| Role CHECK က Permission ထိန်းပေးထင်                | Service / Authorization သီးခြားလို          |
| Demo Fake Hash နဲ့ Login စမ်း                      | တကယ့် Hash ကို Register Flow က ထုတ်မယ်      |
| SQL Script Commit လုပ်ရင် DB ပြောင်းပြီထင်         | Database မှာ Apply သီးခြားလုပ်ရ             |

### ၁၄။ နားလည်မှုစစ်မေးခွန်းများ

1. User တစ်ယောက်မှာ Session တစ်ခုထက်ပို ရှိနိုင်သလား။
2. Refresh Token Rotate တိုင်း Session အသစ် မဖြစ်မနေဖန်တီးရမလား။
3. `refresh_tokens` မှာ Composite FK ဘာကြောင့်လိုတာလဲ။
4. `expires_at > created_at` Check က Token လက်ရှိသက်တမ်းရှိမရှိ စစ်ပေးသလား။
5. Demo Inserts ကို Rollback လုပ်ပြီး Tables ဘာကြောင့် ဆက်ရှိနေတာလဲ။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

1. ရှိနိုင်တယ်။
2. မလိုပါဘူး။ ပုံမှန်အားဖြင့် Session တစ်ခုအောက်မှာ Token Records အသစ်တွေ ဆက်ဖန်တီးမယ်။
3. Token ရဲ့ User နဲ့ Session ပိုင်ရှင် မလွဲစေဖို့ပါ။
4. မစစ်ပေးဘူး။ Creation နဲ့ Expiry အစဉ်ကိုပဲ စစ်တယ်။ လက်ရှိသက်တမ်းကို Query / Service မှာ စစ်ရမယ်။
5. Schema Transaction ကို Commit လုပ်ပြီးသားဖြစ်ပြီး Demo Data Transaction ကိုသာ Rollback လုပ်ထားလို့ပါ။

နောက် **“next”** ဆိုရင် သတ်မှတ်ထားတဲ့ **Docker Lab 01 — Fundamentals & Database Environment** ကို စမယ်။ Windows PostgreSQL ကို ဆက်ထားပြီး Docker PostgreSQL ကို `localhost:5433` နဲ့ သီးခြားစမ်းမယ်။

</details>
