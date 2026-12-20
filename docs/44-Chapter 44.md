## Chapter 44 — Users Table နဲ့ Account Rules သတ်မှတ်ခြင်း

### ၄၄.၁။ Chapter Introduction

Local Test Token ဖြင့် Protected API စမ်းပြီးနောက် Register နှင့် Login အတွက် PostgreSQL Account Rules သတ်မှတ်မည်။ Chapter 17 မှ public.users ကို ဆက်သုံးသည်။ Chapter 34 မှ user_crud_demo က CRUD လေ့ကျင့်ရန် ဖြစ်သည်။

### ၄၄.၂။ Users Table

| Column | တာဝန် |
| --- | --- |
| id | PostgreSQL က ထုတ်ပေးသော BIGINT Account ID။ JWT sub တွင် သုံးမည်။ |
| phone_number | Normalize လုပ်ပြီး သိမ်းမည့် Login Identifier။ |
| display_name, profile_url | Profile အချက်အလက်။ profile_url က Optional ဖြစ်သည်။ |
| password_hash | Password စစ်ရန် သိမ်းထားသော Hash။ |
| role | USER၊ STAFF သို့မဟုတ် ADMIN။ |
| account_type | PREPAID သို့မဟုတ် CREDIT။ |
| status | ACTIVE၊ SUSPENDED သို့မဟုတ် BLOCKED။ |
| failed_login_attempts, locked_until | Login အမှားများနှင့် ယာယီ Lockout။ |
| created_by | ဖန်တီးသူ၏ ID။ Self-registration တွင် NULL ဖြစ်နိုင်သည်။ |
| created_at, updated_at | ဖန်တီးချိန်နှင့် ပြင်ဆင်ချိန်။ |

ဖုန်းနံပါတ် နောင်ပြောင်းသွားလျှင် Session နှင့် ဆက်စပ် Records များက မူလ id ကို ဆက်ရည်ညွှန်းနိုင်သည်။

### ၄၄.၃။ Account ဖန်တီးခွင့်

| လမ်းကြောင်း | ဖန်တီးနိုင်သော Role | account_type | created_by |
| --- | --- | --- | --- |
| Self-registration | USER | PREPAID | NULL |
| Staff | USER | CREDIT | Authenticated Staff ID |
| Admin | USER၊ STAFF၊ ADMIN | CREDIT | Authenticated Admin ID |

Chapter 17 Schema တွင် account_type က NOT NULL ဖြစ်သဖြင့် ADMIN နှင့် STAFF rows များတွင် CREDIT သိမ်းထားသည်။ လုပ်ဆောင်ခွင့်ကို role နှင့် Authorization Rules ဖြင့် ဆုံးဖြတ်မည်။

Public Request မှ Phone Number၊ Display Name နှင့် Password ကို လက်ခံပြီး Service က USER၊ PREPAID နှင့် ACTIVE သတ်မှတ်မည်။ Staff / Admin Account ဖန်တီးမှုတွင် created_by ကို Authenticated Principal မှ ရယူမည်။

### ၄၄.၄။ Database Constraint နဲ့ Service Rule

| Rule | စစ်ရန် | ရည်ရွယ်ချက် |
| --- | --- | --- |
| Phone တူသော Accounts ကာကွယ်ရန် | Database UNIQUE | Concurrent Requests ဆိုလျှင်လည်း Duplicate Row တားနိုင်သည်။ |
| Role၊ Account Type နှင့် Status မှန်ရန် | Database CHECK | Row တန်ဖိုးများကို ကန့်သတ်သည်။ |
| Staff က USER သာ ဖန်တီးနိုင်ရန် | Authorization နှင့် Service | Caller Identity နှင့် Target Role စစ်သည်။ |
| Password Hash သိမ်းရန် | Password Hashing Service | သတ်မှတ်ထားသော Algorithm ဖြင့် Hash ထုတ်သည်။ |
| Phone တစ်သမတ်တည်း သိမ်းရန် | Validation နှင့် Normalization | ရေးပုံကွာသော်လည်း နံပါတ်တူပါက သိမ်းမည့်တန်ဖိုး တူစေသည်။ |

created_by Foreign Key က ရည်ညွှန်းထားသော Account ရှိကြောင်း စစ်သည်။ ဖန်တီးခွင့်ကို Authorization နှင့် Service က စစ်သည်။

### ၄၄.၅။ Status နှင့် Lockout

| အခြေအနေ | Login ဆုံးဖြတ်ချက် |
| --- | --- |
| ACTIVE နှင့် Lock မရှိ | Password Verification ဆက်လုပ်နိုင်သည်။ |
| ACTIVE နှင့် locked_until မရောက်သေး | ယာယီ Lockout အရ ငြင်းမည်။ |
| SUSPENDED သို့မဟုတ် BLOCKED | Account Status အရ ငြင်းမည်။ |

Login Error နှင့် Lockout Counter ပြင်ပုံကို Login အခန်းများတွင် ဆက်တည်ဆောက်မည်။

### ၄၄.၆။ လက်တွေ့ — PostgreSQL Schema စစ်ခြင်း

pgAdmin မှ authcourse Development Database ၏ Query Tool တွင် Run ပါ။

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

phone_number၊ password_hash၊ role နှင့် status တို့တွင် is_nullable = NO ဖြစ်သင့်သည်။ locked_until နှင့် created_by က YES ဖြစ်သင့်သည်။ Identity Column ကို စစ်ရန် is_identity ကိုလည်း ရွေးဖတ်နိုင်သည်။

```sql
SELECT
    conname AS constraint_name,
    pg_get_constraintdef(oid) AS definition
FROM pg_constraint
WHERE conrelid = 'public.users'::regclass
ORDER BY conname;
```

- uq_users_phone_number က သိမ်းထားသော နံပါတ်တူခြင်းကို တားသည်။
- ck_users_role၊ ck_users_account_type နှင့် ck_users_status က လက်ခံသော တန်ဖိုးများ သတ်မှတ်သည်။
- ck_users_prepaid_role က PREPAID ကို USER နှင့် တွဲစေသည်။
- fk_users_created_by က public.users(id) ကို ရည်ညွှန်းသည်။

ပထမ Query တွင် Row မရလျှင် လက်ရှိ Database နှင့် Chapter 17 Schema Apply ဖြစ်မဖြစ် စစ်ပါ။

### ၄၄.၇။ Register Flow အတွက် သတ်မှတ်ချက်

၁။ Phone Number၊ Display Name နှင့် Password ကို Validate လုပ်မည်။  
၂။ Phone Number ကို Normalize လုပ်မည်။  
၃။ Password Hash ထုတ်မည်။  
၄။ USER၊ PREPAID နှင့် ACTIVE သတ်မှတ်ပြီး သိမ်းမည်။  
၅။ uq_users_phone_number မှ Duplicate Case ကို ကိုင်တွယ်မည်။  
၆။ လိုအပ်သော Account အချက်အလက်ကိုသာ ပြန်ပေးမည်။

Duplicate ကို အရင်ရှာနိုင်သော်လည်း Concurrent Requests အတွက် UNIQUE Constraint ရလဒ်ကို ကိုင်တွယ်ရမည်။ updated_at Default သည် Insert အချိန်အတွက်ဖြစ်ပြီး နောင် Update SQL တွင် အချိန်ကို သီးခြားသတ်မှတ်မည်။

### ၄၄.၈။ Exercises

၁။ Staff က ADMIN Account ဖန်တီးရန် တောင်းလာလျှင် ဘယ်အဆင့်က ငြင်းမလဲ။  
၂။ ဖုန်းနံပါတ်တူသော Concurrent Register Requests များကို Database နှင့် Application က ဘယ်လိုကိုင်တွယ်မလဲ။  
၃။ ACTIVE ဖြစ်ပြီး ယာယီ Lockout ရှိခြင်းနှင့် SUSPENDED ဖြစ်ခြင်းကို ဘာကြောင့် သီးခြားကြည့်ရသလဲ။

ဤအခန်းတွင် Chapter 17 Schema အပေါ် အခြေခံ၍ Register / Login Account Rules သတ်မှတ်ခဲ့သည်။ Queries များကို ဤနေရာတွင် PostgreSQL ပေါ် Run မစမ်းသပ်ရသေးပါ။

နောက်သင်ခန်းစာမှာ **Chapter 45 — Phone Number နဲ့ Password Validation** ဖြစ်သည်။

### References

- [Chapter 17 — Database Schema](./17-Chapter%2017.md)
- [PostgreSQL 17 — Constraints](https://www.postgresql.org/docs/17/ddl-constraints.html)

---

[ယခင်အခန်း — Chapter 43](./43-Chapter%2043.md) | [Table of Contents](./00-Tableof_Contents.md)
