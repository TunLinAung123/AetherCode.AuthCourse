## သင်ခန်းစာ ၁၀ — Database၊ Table၊ Primary Key နဲ့ Foreign Key

ဒီအခန်းကနေ **အပိုင်း ၂ — PostgreSQL နဲ့ Database အခြေခံ** ကို စမယ်။

ဒီအခန်းပြီးရင် **User တစ်ယောက်ရဲ့ Account နဲ့ Login Sessions တွေကို Tables ဘယ်လိုခွဲသိမ်းမလဲ၊ ဘယ်လိုချိတ်ဆက်မလဲ** ဆိုတာ နားလည်မယ်။

အခု PostgreSQL တပ်ဆင်ခြင်း မလုပ်သေးပါဘူး။ Database ဖွဲ့စည်းပုံကို အရင်လေ့လာမယ်။ SQL ဥပမာတွေကို နောက်အခန်းမှာ လက်တွေ့ Run နိုင်မယ်။

### ၁။ Database ဆိုတာဘာလဲ

**Database ဆိုတာ ဆက်နွယ်တဲ့ Data တွေကို စနစ်တကျ သိမ်းဆည်းပြီး ပြန်ရှာ၊ ထည့်၊ ပြင်၊ ဖျက်နိုင်တဲ့နေရာပါ။**

ကျွန်တော်တို့ Project မှာ—

- Accounts
- Login Sessions
- Refresh Tokens
- Password Reset Tokens

ကို သိမ်းမယ်။

အမည်နှစ်ခုကို ခွဲနားလည်ထားပါ—

| အရာ          | အဓိပ္ပါယ်                                              |
| ------------ | ------------------------------------------------------ |
| PostgreSQL   | Databases တွေကို စီမံပေးတဲ့ Database Management System |
| `authcourse` | ကိုယ့် Project အတွက် ဖန်တီးမယ့် Database အမည်          |

PostgreSQL Server တစ်ခုထဲမှာ Database အများကြီး ရှိနိုင်တယ်။ Database တစ်ခုထဲမှာလည်း Tables အများကြီး ရှိနိုင်တယ်။

### ၂။ Table၊ Row နဲ့ Column

**Table က အမျိုးအစားတူ Data တွေကို စုသိမ်းတဲ့ဖွဲ့စည်းပုံပါ။**

Users သိမ်းဖို့ `users` Table ကို ကြည့်မယ်—

| id  | phone_number | display_name | role  |
| --- | ------------ | ------------ | ----- |
| 1   | 09123456789  | Aung         | USER  |
| 2   | 09987654321  | Tun          | STAFF |

ဒီမှာ—

- `users` တစ်ခုလုံးက **Table**
- `id`၊ `phone_number` စတာတွေက **Columns**
- User တစ်ယောက်ချင်းစီရဲ့ အချက်အလက်တစ်တန်းက **Row**

Column က Data အမျိုးအစားကို သတ်မှတ်တယ်။

ဥပမာ—

| Column         | Data အမျိုးအစား  |
| -------------- | ---------------- |
| `id`           | ကိန်းပြည့်       |
| `phone_number` | စာသား            |
| `display_name` | စာသား            |
| `created_at`   | ရက်စွဲနဲ့ အချိန် |

**Phone Number ကို ကိန်းဂဏန်းသက်သက်လို့ မယူဆရပါဘူး။** ရှေ့ဆုံး `0` နဲ့ `+` လို Characters တွေ ထိန်းထားဖို့ Text အဖြစ် သိမ်းမယ်။

### ၃။ Database Row နဲ့ C# Object

Database Row တစ်ခုက—

```text
id           = 1
phone_number = 09123456789
display_name = Aung
```

C# Object အဖြစ် ဒီလို ကိုယ်စားပြုနိုင်တယ်—

```csharp
public sealed class User
{
    public long Id { get; set; }
    public string PhoneNumber { get; set; } = "";
    public string DisplayName { get; set; } = "";
}
```

ဒါပေမယ့်—

- C# Object က App Memory ထဲမှာရှိတယ်။
- Database Row က Database ထဲမှာ သိမ်းထားတယ်။

**Object ရဲ့ Property ကို ပြင်လိုက်ရုံနဲ့ Database Row အလိုအလျောက် မပြောင်းပါဘူး။**

```csharp
user.DisplayName = "New Name";
```

ဒီတစ်ကြောင်းက Memory ထဲက Object ကိုပဲ ပြင်တာပါ။ Dapper သုံးတဲ့အခါ Database ပြင်ဖို့ `UPDATE` Query သီးခြားလုပ်ရမယ်။

### ၄။ Primary Key ဆိုတာဘာလဲ

**Primary Key က Table ထဲက Row တစ်ခုချင်းကို တိတိကျကျ ခွဲခြားပေးတဲ့ Key ပါ။**

ကျွန်တော်တို့ `users` Table မှာ—

```text
id
```

ကို Primary Key အဖြစ် သုံးမယ်။

| id  | display_name |
| --- | ------------ |
| 1   | Aung         |
| 2   | Aung         |

Display Name တူပေမယ့် IDs မတူလို့ Users နှစ်ယောက်ကို ခွဲနိုင်တယ်။

Primary Key ရဲ့ အဓိကသဘောတရား—

- တန်ဖိုး မထပ်ရဘူး။
- `NULL` မဖြစ်ရဘူး။
- Table တစ်ခုမှာ Primary Key Constraint တစ်ခု သတ်မှတ်နိုင်တယ်။
- အဲဒီ Key က Column တစ်ခု သို့မဟုတ် Columns အများကြီး ပေါင်းထားတာ ဖြစ်နိုင်တယ်။

ဒီ Course မှာ အများစုကို `id` Column တစ်ခုတည်းနဲ့ စမယ်။

### ၅။ ID ကို ဘယ်သူထုတ်ပေးမလဲ

Database က ID ထုတ်ပေးအောင် **Identity Column** သုံးနိုင်တယ်။

```sql
id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY
```

အဓိပ္ပါယ်က—

| အပိုင်း                        | တာဝန်                           |
| ------------------------------ | ------------------------------- |
| `BIGINT`                       | ကြီးမားတဲ့ ကိန်းပြည့် Data Type |
| `GENERATED ALWAYS AS IDENTITY` | Database က ID ထုတ်ပေးမယ်        |
| `PRIMARY KEY`                  | Row ခွဲခြားတဲ့ Key ဖြစ်မယ်      |

User အသစ်ထည့်တဲ့အခါ ပုံမှန်အားဖြင့် Client က ID ပေးစရာ မလိုတော့ဘူး။

**ID တွေက ဆက်တိုက် အကွက်လပ်မရှိ ဖြစ်ရမယ်လို့ မမျှော်လင့်ပါနဲ့။**

ဥပမာ—

```text
1, 2, 5, 8
```

လို ရှိနိုင်တယ်။ Failed Inserts၊ Rollbacks နဲ့ Deleted Rows စတာတွေကြောင့် Gaps ဖြစ်နိုင်တယ်။

ဒါကြောင့်—

> ID အကြီးဆုံးက `100` ဖြစ်တာနဲ့ Users `100` ယောက်ရှိတယ်လို့ မဆိုနိုင်ပါဘူး။

### ၆။ Primary Key နဲ့ Unique Constraint

User ကို ID နဲ့ ခွဲခြားမယ်။ Phone Number ကလည်း Account နှစ်ခုမှာ ထပ်မဖြစ်စေချင်ဘူး။

ဒီအတွက်—

```sql
phone_number TEXT NOT NULL UNIQUE
```

လို့ သတ်မှတ်နိုင်တယ်။

| Constraint  | တာဝန်                               |
| ----------- | ----------------------------------- |
| Primary Key | Row တစ်ခုကို ခွဲခြားခြင်း           |
| Unique      | Column တန်ဖိုး မထပ်အောင် ထိန်းခြင်း |
| Not Null    | တန်ဖိုး မရှိခြင်းကို တားခြင်း       |

ကျွန်တော်တို့ Table မှာ—

- `id` → Primary Key
- `phone_number` → Unique

ဖြစ်မယ်။

Phone Number က Login Identifier ဖြစ်ပေမယ့် အခြား Tables နဲ့ ချိတ်ဆက်ဖို့ `id` ကို အသုံးပြုမယ်။ Phone Number ပြောင်းရတဲ့အခါ Relationships တွေကိုပါ လိုက်ပြောင်းစရာ မလိုစေဖို့ပါ။

**`NOT NULL` က Empty String ကို မတားပါဘူး။**

```text
NULL
```

နဲ့—

```text
""
```

မတူပါဘူး။ ဖုန်းနံပါတ် အလွတ်မဖြစ်ဖို့ Validation သို့မဟုတ် သင့်တော်တဲ့ Database Check လိုသေးတယ်။

### ၇။ `NULL` ဆိုတာဘာလဲ

**`NULL` က တန်ဖိုးမရှိခြင်း သို့မဟုတ် မသိသေးခြင်းကို ကိုယ်စားပြုတယ်။**

ဥပမာ User က Profile Photo မထည့်ရသေးဘူး—

```text
profile_url = NULL
```

Session ကို Revoke မလုပ်ရသေးဘူး—

```text
revoked_at = NULL
```

ဒီ Project မှာ `revoked_at` ကို—

- `NULL` → Revoke မလုပ်ရသေး။
- Date/Time ရှိ → အဲဒီအချိန်မှာ Revoke လုပ်ထား။

လို့ သတ်မှတ်မယ်။

`NULL` က `0`၊ Empty String နဲ့ `false` တို့နဲ့ မတူပါဘူး။

SQL မှာ `NULL` စစ်ဖို့—

```sql
WHERE revoked_at IS NULL
```

သုံးမယ်။ ဒီလို မရေးရပါဘူး—

```sql
WHERE revoked_at = NULL
```

### ၈။ Sessions ကို Users Table ထဲပဲ ထည့်သိမ်းမလား

User တစ်ယောက်က—

- Android Phone
- Laptop Browser
- Desktop App

သုံးခုကနေ Login ဝင်ထားနိုင်တယ်။

Users Table ထဲမှာ—

```text
device_1
device_2
device_3
```

လို Columns လိုက်ထည့်ရင်—

- Device အသစ်တိုးတိုင်း Schema ပြင်ရမယ်။
- Session တစ်ခုချင်းရဲ့ Created Time နဲ့ Revoke Time စီမံရခက်မယ်။
- Data ရှာဖို့လည်း မလွယ်ဘူး။

ဒါကြောင့် **User Data နဲ့ Session Data ကို Tables သီးခြားခွဲမယ်။**

`users`—

| id  | display_name |
| --- | ------------ |
| 1   | Aung         |
| 2   | Tun          |

`user_sessions`—

| id  | user_id | device_name    | revoked_at |
| --- | ------- | -------------- | ---------- |
| 101 | 1       | Android Phone  | NULL       |
| 102 | 1       | Laptop Browser | NULL       |
| 103 | 2       | Desktop App    | NULL       |

User `1` မှာ Sessions နှစ်ခုရှိတယ်။ User `2` မှာ Session တစ်ခုရှိတယ်။

### ၉။ Foreign Key ဆိုတာဘာလဲ

**Foreign Key က Table တစ်ခုရဲ့ Column ကို အခြား Table ရဲ့ Key နဲ့ ချိတ်ထားတဲ့ Constraint ပါ။**

ဒီမှာ—

```text
user_sessions.user_id
```

က—

```text
users.id
```

ကို ရည်ညွှန်းမယ်။

```mermaid
erDiagram
    USERS ||--o{ USER_SESSIONS : has
    USERS {
        bigint id PK
        text phone_number UK
        text display_name
    }
    USER_SESSIONS {
        bigint id PK
        bigint user_id FK
        text device_name
        timestamptz revoked_at
    }
```

အဓိပ္ပါယ်က—

- User တစ်ယောက်မှာ Sessions မရှိသေးတာ သို့မဟုတ် အများကြီးရှိတာ ဖြစ်နိုင်တယ်။
- ဒီဒီဇိုင်းမှာ Session တစ်ခုက User တစ်ယောက်နဲ့ ချိတ်ရမယ်။

Foreign Key သတ်မှတ်ထားရင် `users` ထဲမှာ မရှိတဲ့ User ID နဲ့ Session ထည့်တာကို Database က တားပေးမယ်။

ဥပမာ User `999` မရှိဘူးဆိုရင်—

```text
user_sessions.user_id = 999
```

နဲ့ Session ထည့်လို့ မရဘူး။

ဒါကို **Referential Integrity — ဆက်နွယ်နေတဲ့ Data မှန်ကန်မှု** ထိန်းခြင်းလို့ ခေါ်တယ်။

### ၁၀။ Foreign Key နဲ့ Primary Key ကို မရောပါနဲ့

ဒီ Row ကို ကြည့်ပါ—

| id  | user_id | device_name   |
| --- | ------- | ------------- |
| 101 | 1       | Android Phone |

- `id = 101` → Session ကိုယ်တိုင်ရဲ့ ID
- `user_id = 1` → Session ပိုင်တဲ့ User ရဲ့ ID

Session ID နဲ့ User ID က တူဖို့ မလိုပါဘူး။

`user_id` က Foreign Key ဖြစ်လို့ `1` ကို Sessions အများကြီးမှာ ပြန်သုံးနိုင်တယ်။

```text
Session 101 → User 1
Session 102 → User 1
Session 103 → User 1
```

**Foreign Key ဖြစ်တာက တန်ဖိုး မထပ်ရဘူးလို့ မဆိုလိုပါဘူး။**

### ၁၁။ SQL နဲ့ Table ဖွဲ့စည်းပုံ ကြည့်မယ်

အောက်က Schema က သဘောတရားလေ့လာဖို့ အရိုးရှင်းဆုံးပုံစံပါ။ Final Auth Schema ကို သင်ခန်းစာ ၁၇ မှာ ပြည့်စုံအောင် ရေးမယ်။

```sql
CREATE TABLE users
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    phone_number TEXT NOT NULL UNIQUE,
    display_name TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

Session Table—

```sql
CREATE TABLE user_sessions
(
    id BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    user_id BIGINT NOT NULL,
    device_name TEXT,
    revoked_at TIMESTAMPTZ,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_user_sessions_user
        FOREIGN KEY (user_id)
        REFERENCES users(id)
        ON DELETE RESTRICT
);
```

ဒီမှာ—

```sql
FOREIGN KEY (user_id)
REFERENCES users(id)
```

က Relationship ကို သတ်မှတ်တယ်။

```sql
CONSTRAINT fk_user_sessions_user
```

က Constraint အမည်ပေးတာပါ။ Error ရှာဖို့နဲ့ Schema ပြင်ဖို့ အသုံးဝင်တယ်။

```sql
DEFAULT CURRENT_TIMESTAMP
```

က Insert လုပ်ချိန် `created_at` မပေးထားရင် Database က လက်ရှိ Transaction ရဲ့ အစအချိန်ကို Default အဖြစ် ထည့်ပေးမယ်။

### ၁၂။ User ကို Delete လုပ်ရင် Sessions ဘာဖြစ်မလဲ

Foreign Key မှာ Delete Behavior ကို သတ်မှတ်နိုင်တယ်။

| Behavior   | အပြုအမူ                                                           |
| ---------- | ----------------------------------------------------------------- |
| `RESTRICT` | Referencing Rows ရှိရင် Parent ဖျက်တာကို တား                      |
| `CASCADE`  | Parent ဖျက်ရင် Referencing Rows တွေပါ ဖျက်                        |
| `SET NULL` | Referencing Column ကို `NULL` ပြောင်း၊ Column က Nullable ဖြစ်ရမယ် |

အခုဥပမာမှာ—

```sql
ON DELETE RESTRICT
```

သုံးထားတယ်။

User `1` နဲ့ချိတ်ထားတဲ့ Sessions ရှိရင် User `1` ကို Delete လုပ်တာကို တားမယ်။

`CASCADE` သုံးရင် User ဖျက်တာနဲ့ Sessions တွေပါ ဖျက်နိုင်တယ်။ ဒါကြောင့် Audit History နဲ့ အခြား Data ဆက်နွယ်မှုတွေကို စဉ်းစားပြီးမှ ရွေးရမယ်။

**ကျွန်တော်တို့ Account Block လုပ်ခြင်းက Row Delete လုပ်ခြင်း မဟုတ်ပါဘူး။** Status ပြောင်းတာဖြစ်လို့ Foreign Key Delete Behavior မဖြစ်ပေါ်ပါဘူး။

### ၁၃။ Relationship အမျိုးအစားများ

| Relationship | ဥပမာ                                                      |
| ------------ | --------------------------------------------------------- |
| One-to-One   | User တစ်ယောက်နဲ့ သီးခြား Profile Row တစ်ခု                |
| One-to-Many  | User တစ်ယောက်နဲ့ Sessions အများကြီး                       |
| Many-to-Many | User တစ်ယောက် Roles အများကြီး၊ Role တစ်ခု Users အများကြီး |

**One-to-One**

Profile Table ရဲ့ `user_id` ကို Foreign Key နဲ့ Unique နှစ်ခုစလုံး သတ်မှတ်နိုင်တယ်။ ဒါဆို User တစ်ယောက်အတွက် Profile Row တစ်ခုထက်ပို မထည့်နိုင်တော့ဘူး။

**One-to-Many**

အခု `users` နဲ့ `user_sessions` ပုံစံပါ။ `user_id` ကို Unique မလုပ်ထားလို့ User တစ်ယောက် Sessions အများကြီးရှိနိုင်တယ်။

**Many-to-Many**

ပုံမှန်အားဖြင့် Join Table သုံးတယ်—

```text
users
roles
user_roles
```

ဒါပေမယ့် **ကျွန်တော်တို့ Course ရဲ့ Account Policy မှာ User တစ်ယောက် Role တစ်ခုသာရှိမယ်** ဆိုတော့ အစပိုင်းမှာ `users.role` Column နဲ့ သွားမယ်။ လိုအပ်ချက်မရှိဘဲ Many-to-Many အဖြစ် မတိုးချဲ့သေးပါဘူး။

### ၁၄။ Database Constraints နဲ့ API Validation

တစ်ခုတည်းရှိရုံနဲ့ မလုံလောက်ပါဘူး။

**API Validation**

User နားလည်လွယ်တဲ့ Error ပေးဖို့—

- Phone Format မှန်လား။
- Display Name အလွတ်လား။
- Password ရှည်လုံလောက်လား။

စစ်မယ်။

**Database Constraints**

Data နောက်ဆုံးသိမ်းတဲ့နေရာမှာ—

- Phone Number မထပ်စေခြင်း
- User ID မရှိဘဲ Session မဖန်တီးစေခြင်း
- Required Column ကို `NULL` မဖြစ်စေခြင်း

ထိန်းမယ်။

ဥပမာ Requests နှစ်ခုက Phone Number တူနဲ့ တစ်ပြိုင်နက် Register လုပ်တယ်။

1. Request A က Phone မရှိသေးတာကို စစ်တယ်။
2. Request B ကလည်း Phone မရှိသေးတာကို စစ်တယ်။
3. A က Insert လုပ်တယ်။
4. B ကလည်း Insert လုပ်ဖို့ ကြိုးစားတယ်။

API ရဲ့ အရင်စစ်ချက်တစ်ခုတည်းနဲ့ Duplicate ကို အာမခံမတားနိုင်ပါဘူး။ Database `UNIQUE` Constraint က နောက်ဆုံးကာကွယ်ပေးမယ်။

### ၁၅။ Foreign Key ရှိရင် Permission လုံခြုံပြီလား

**မလုံခြုံသေးပါဘူး။**

Foreign Key က—

> ဒီ Session ရဲ့ User ID က တကယ်ရှိသလား။

ဆိုတာကို စစ်ပေးတယ်။

ဒါပေမယ့်—

> Request ပို့တဲ့ User က ဒီ Session ကို Revoke လုပ်ခွင့်ရှိသလား။

ဆိုတာကို API Authorization က စစ်ရမယ်။

Data Relationship မှန်ခြင်းနဲ့ လုပ်ဆောင်ခွင့်ရှိခြင်းက သီးခြားအရာတွေပါ။

### ၁၆။ မှားလေ့ရှိတဲ့အချက်တွေ

| အယူအဆ                                          | မှန်ကန်တဲ့နားလည်မှု                     |
| ---------------------------------------------- | --------------------------------------- |
| ID အကြီးဆုံးက Users အရေအတွက်                   | ID မှာ Gaps ရှိနိုင်                    |
| Foreign Key က Unique ဖြစ်ရမယ်                  | One-to-Many မှာ ထပ်နိုင်                |
| `NOT NULL` က Empty String ကို တား              | Empty String ကို မတား                   |
| C# Object ပြင်ရင် Database ပြောင်း             | SQL Update သီးခြားလို                   |
| API မှာ Duplicate စစ်ထားရင် လုံလောက်           | Database Unique Constraint လို          |
| Foreign Key က Permission စစ်ပေး                | Relationship ကိုသာ ထိန်းပေး             |
| `NULL` နဲ့ `0` အတူတူ                           | မတူ                                     |
| Session Data ကို User Row ထဲ Columns တိုးသိမ်း | သီးခြား Table နဲ့ Relationship သုံးသင့် |

### ၁၇။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁**

ဒီ Table မှာ Primary Key ဘယ် Column ဖြစ်သင့်လဲ။ ဘာကြောင့်လဲ။

| id  | display_name |
| --- | ------------ |
| 1   | Aung         |
| 2   | Aung         |

**လေ့ကျင့်ခန်း ၂**

User `1` က Devices သုံးခုမှာ Login ဝင်ထားတယ်။ `users` နဲ့ `user_sessions` တစ်ခုစီမှာ အဲဒီ User အတွက် Rows ဘယ်နှခုရှိသင့်လဲ။

**လေ့ကျင့်ခန်း ၃**

Session Table မှာ—

```text
id      = 100
user_id = 25
```

ဖြစ်တယ်။ Session ID က ဘယ်တန်ဖိုးလဲ။ User ID က ဘယ်တန်ဖိုးလဲ။

**လေ့ကျင့်ခန်း ၄**

Users Table မှာ User `25` မရှိဘူး။ Foreign Key ရှိရင် အပေါ်က Session Row ကို ထည့်နိုင်မလား။

**လေ့ကျင့်ခန်း ၅**

`phone_number TEXT NOT NULL UNIQUE` လို့ သတ်မှတ်ထားရင် Empty String တစ်ခု ထည့်တာကို ဒီ Constraints နှစ်ခုက တားပေးမလား။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၁။** `id` ကို Primary Key သုံးမယ်။ Display Name က ထပ်နိုင်လို့ပါ။

**၂။**

- `users` → Row တစ်ခု
- `user_sessions` → Sessions သုံးခုကို ကိုယ်စားပြုတဲ့ Rows သုံးခု

**၃။**

- Session ID → `100`
- User ID → `25`

**၄။** မထည့်နိုင်ပါဘူး။ ရည်ညွှန်းထားတဲ့ User မရှိလို့ Foreign Key Constraint မအောင်မြင်ဘူး။

**၅။** မတားပါဘူး။ Empty String က `NULL` မဟုတ်ဘူး။ အရင် Empty String မရှိသေးရင် Unique Check လည်း အောင်နိုင်တယ်။ အလွတ်မဖြစ်ဖို့ သီးခြား Rule လိုမယ်။

</details>
