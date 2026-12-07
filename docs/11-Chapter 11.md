## သင်ခန်းစာ ၁၁ — PostgreSQL တပ်ဆင်ခြင်းနဲ့ pgAdmin အသုံးပြုခြင်း

ဒီအခန်းမှာ **Windows ပေါ်ရှိ PostgreSQL Installation ကို စစ်ဆေးပြီး AuthCourse အတွက် Database သီးခြားဖန်တီးမယ်။** PostgreSQL နဲ့ pgAdmin မတပ်ဆင်ရသေးရင် အရင်တပ်ဆင်ထားဖို့ လိုအပ်တယ်။

ဒီအခန်းပြီးရင်—

- Windows PostgreSQL Server ကို ချိတ်နိုင်မယ်။
- `authcourse` Database ရှိမယ်။
- pgAdmin Query Tool ကနေ SQL Run နိုင်မယ်။
- ကိုယ်ချိတ်ထားတဲ့ Database၊ User နဲ့ Port ကို စစ်နိုင်မယ်။

Docker PostgreSQL ကိုတော့ **သင်ခန်းစာ ၁၇ နောက်က Docker Lab 01** မှာ စမယ်။

### ၁။ Concept — PostgreSQL နဲ့ pgAdmin

**PostgreSQL က Data ကို သိမ်းဆည်းပြီး SQL အလုပ်လုပ်ပေးတဲ့ Database Server ပါ။**

**pgAdmin က အဲဒီ Server ကို ချိတ်ပြီး စီမံဖို့ အသုံးပြုတဲ့ Client Tool ပါ။**

| အရာ               | တာဝန်                                                         |
| ----------------- | ------------------------------------------------------------- |
| PostgreSQL Server | Database သိမ်းခြင်း၊ Queries အလုပ်လုပ်ခြင်း                   |
| pgAdmin           | Server ချိတ်ခြင်း၊ Database Objects ကြည့်ခြင်း၊ SQL ပို့ခြင်း |
| Query Tool        | pgAdmin ထဲမှာ SQL ရေးပြီး Run လုပ်တဲ့နေရာ                     |

**pgAdmin ပိတ်လိုက်တာနဲ့ PostgreSQL Server ရပ်သွားတာ မဟုတ်ပါဘူး။** Windows မှာ PostgreSQL က Service အဖြစ် သီးခြား Run နိုင်တယ်။

နောက် API ချိတ်တဲ့အခါလည်း pgAdmin ကို ဖြတ်ပြီး Database ဆီ သွားတာမဟုတ်ပါဘူး။ API က Npgsql နဲ့ PostgreSQL ကို တိုက်ရိုက်ချိတ်မယ်။

### ၂။ Architecture — ဒီအခန်းရဲ့ ဆက်သွယ်ပုံ

ဒီအခန်းမှာ အသုံးပြုမယ့် Development Environment က—

| Component             | ရှိနေတဲ့နေရာ                      |
| --------------------- | --------------------------------- |
| PostgreSQL Server     | Windows Service                   |
| pgAdmin               | Windows App                       |
| AuthCourse API        | Windows ပေါ်မှာ Run မယ့် .NET App |
| `authcourse` Database | လက်ရှိ PostgreSQL Server အတွင်း   |

ဒီအခန်းမှာ **pgAdmin → PostgreSQL Server → `authcourse` Database** ပုံစံနဲ့ အလုပ်လုပ်မယ်။

Database အသစ်ဖန်တီးတာက PostgreSQL Server အသစ်တစ်ခု တပ်ဆင်တာ မဟုတ်ပါဘူး။ လက်ရှိ Server အတွင်းမှာ Database တစ်ခု ထပ်ထည့်တာပါ။

### ၃။ PostgreSQL Service စစ်ခြင်း

Windows မှာ—

1. `Win + R` နှိပ်ပါ။
2. `services.msc` ရိုက်ပါ။
3. Enter နှိပ်ပါ။
4. PostgreSQL နဲ့ဆိုင်တဲ့ Service ကို ရှာပါ။

Service အမည်က Installation အလိုက် ဒီလို ဖြစ်နိုင်တယ်—

```text
postgresql-x64-17
```

သင့် Version ကွာရင် နံပါတ်က ကွာမယ်။

**Status က `Running` ဖြစ်ရမယ်။** ရပ်နေတယ်ဆိုရင် ကိုယ်အသုံးပြုနေတဲ့ PostgreSQL Service ကို ရွေးပြီး Start လုပ်ပါ။

pgAdmin ကနေ လက်ရှိ Database ကို ချိတ်နိုင်နေပြီးသားဆိုရင် Service အလုပ်လုပ်နေကြောင်း သိနိုင်ပါတယ်။

### ၄။ Example — Server Connection အချက်အလက်

Local PostgreSQL ကို ချိတ်ဖို့ ဒီအချက်တွေ လိုတယ်—

| Field                | ပုံမှန် Local Value           | အဓိပ္ပါယ်                 |
| -------------------- | ----------------------------- | ------------------------- |
| Host                 | `localhost`                   | PostgreSQL ရှိတဲ့စက်      |
| Port                 | `5432`                        | Server နားထောင်နေတဲ့ Port |
| Maintenance Database | `postgres`                    | စတင်ချိတ်မယ့် Database    |
| Username             | `postgres`                    | Database Login Role       |
| Password             | Installation မှာ သတ်မှတ်ထားတာ | အဲဒီ Role ရဲ့ Password    |

**သင့်လက်ရှိ PostgreSQL က Port သို့မဟုတ် Username တခြားသုံးထားရင် လက်ရှိ Settings ကိုပဲ အသုံးပြုပါ။**

`postgres` ဆိုတဲ့အမည်ကို Database အဖြစ်ရော Login Role အဖြစ်ပါ တွေ့နိုင်တယ်။ နှစ်ခုက သီးခြားအရာတွေပါ။

pgAdmin ရဲ့ Server Dialog မှာ Host၊ Port၊ Maintenance Database နဲ့ Username တို့ကို သတ်မှတ်ပြီး ချိတ်နိုင်ပါတယ်။ [pgAdmin 4 9.17 documentation](https://www.pgadmin.org/docs/pgadmin4/latest/server_dialog.html?utm_source=chatgpt.com)

### ၅။ pgAdmin မှာ Server ချိတ်ခြင်း

လက်ရှိ Registered Server နဲ့ ချိတ်နိုင်နေပြီဆိုရင် အဲဒါကိုပဲ သုံးပါ။

မရှိသေးရင်—

1. pgAdmin ဖွင့်ပါ။
2. ဘယ်ဘက် **Servers** ကို Right-click လုပ်ပါ။
3. **Register → Server** ရွေးပါ။

**General Tab**

```text
Name: Local PostgreSQL - Windows
```

ဒီ Name က pgAdmin ထဲမှာ ပြမယ့် Label ပါ။ PostgreSQL Server အမည်ကို ပြောင်းတာ မဟုတ်ပါဘူး။

**Connection Tab**

```text
Host name/address: localhost
Port: 5432
Maintenance database: postgres
Username: postgres
Password: သင့်လက်ရှိ Database Password
```

ပြီးရင် **Save** နှိပ်ပါ။

Server ကို Expand လုပ်ပြီး Databases စာရင်းမြင်ရရင် ချိတ်ဆက်မှု အောင်မြင်ပြီ။

pgAdmin Version နဲ့ Settings အလိုက် Saved Passwords အတွက် Master Password မေးနိုင်တယ်။ **pgAdmin Master Password နဲ့ PostgreSQL Role Password က သီးခြားဖြစ်နိုင်ပါတယ်။**

### ၆။ AuthCourse Database ဖန်တီးခြင်း

pgAdmin မှာ ချိတ်ထားတဲ့ Server အောက်က—

1. **Databases** ကို Right-click လုပ်ပါ။
2. **Create → Database** ရွေးပါ။
3. Database အမည်ကို—

```text
authcourse
```

လို့ ထည့်ပါ။

Owner ကို ဒီအခန်းမှာ အသုံးပြုနေတဲ့ Database Role၊ ဥပမာ `postgres` ရွေးပါ။ အခြား Settings တွေကို Default ထားပြီး **Save** နှိပ်ပါ။

Database ဖန်တီးဖို့ Role မှာ `CREATEDB` ခွင့် သို့မဟုတ် Superuser ခွင့် လိုပါတယ်။ [pgAdmin 4 9.18 documentation](https://www.pgadmin.org/docs/pgadmin4/latest/database_dialog.html?utm_source=chatgpt.com)

**`authcourse` ရှိပြီးသားဆိုရင် အသစ်မဖန်တီးပါနဲ့။** Course အတွက် ဖန်တီးထားတာ ဟုတ်မဟုတ် စစ်ပြီး အဲဒါကို ဆက်သုံးပါ။

ဒီအခန်းမှာ Admin Role နဲ့ Database Setup လုပ်တာပါ။ နောက် API Connection အတွက် ခွင့်နည်းတဲ့ သီးခြား Application Role ကို ပြင်ဆင်မယ်။

### ၇။ Code — SQL နဲ့ Database ဖန်တီးတဲ့နည်း

အပေါ်က UI နဲ့ ဖန်တီးပြီးသားဆိုရင် ဒီ Command ကို ထပ်မလုပ်ပါနဲ့။ အခြားနည်းလမ်းအဖြစ် သိထားဖို့ပါ။

`postgres` Database ကို Right-click လုပ်ပြီး **Query Tool** ဖွင့်ပါ။ ဒီ Statement တစ်ခုတည်းကို Run နိုင်တယ်—

```sql
CREATE DATABASE authcourse;
```

`CREATE DATABASE` ကို Transaction Block ထဲမှာ Run လို့မရပါဘူး။ ဒါကြောင့် `BEGIN ... COMMIT` ထဲ မထည့်ရပါဘူး။ [postgresql.org](https://www.postgresql.org/docs/current/sql-createdatabase.html?utm_source=chatgpt.com)

ပြီးရင် Databases ကို Refresh လုပ်ပါ။

**Database ဖန်တီးပြီးတာနဲ့ ဖွင့်ထားတဲ့ Query Tool က `authcourse` ဆီ အလိုအလျောက် ပြောင်းမသွားပါဘူး။**

### ၈။ `authcourse` ရဲ့ Query Tool ဖွင့်ခြင်း

1. Databases အောက်က **`authcourse`** ကို ရွေးပါ။
2. Right-click → **Query Tool** ဖွင့်ပါ။
3. Query Tool ရဲ့ Connection အချက်အလက်မှာ `authcourse` ဖြစ်ကြောင်း ကြည့်ပါ။

Query Tool မှာ—

| နေရာ           | တာဝန်                               |
| -------------- | ----------------------------------- |
| SQL Editor     | SQL ရေးခြင်း                        |
| Execute Button | SQL Run ခြင်း                       |
| Data Output    | Query Result ကြည့်ခြင်း             |
| Messages       | Success / Error Messages ကြည့်ခြင်း |

SQL စာသားတချို့ကို Select လုပ်ထားရင် ရွေးထားတဲ့ Statements ကိုပဲ Run လုပ်နိုင်တယ်။ ဘာကို Run နေသလဲ သတိထားပါ။

### ၉။ ပထမဆုံး SQL စမ်းမယ်

```sql
SELECT 1 AS connection_test;
```

Execute လုပ်ပါ။

Result—

| connection_test |
| --------------- |
| 1               |

ဒီ Query က Table မလိုဘဲ SQL အလုပ်လုပ်နိုင်ကြောင်း စမ်းတာပါ။

ဆက်ပြီး—

```sql
SELECT
    current_database() AS database_name,
    current_user AS database_user,
    inet_server_addr() AS server_address,
    inet_server_port() AS server_port,
    version() AS server_version;
```

Run ပါ။

အဓိက စစ်ရမယ့် Result—

| Field            | ရသင့်တဲ့အရာ                    |
| ---------------- | ------------------------------ |
| `database_name`  | `authcourse`                   |
| `database_user`  | သင်ချိတ်ထားတဲ့ Role            |
| `server_address` | Local Connection Address       |
| `server_port`    | လက်ရှိ Windows PostgreSQL Port |
| `server_version` | Installed PostgreSQL Version   |

`server_address` က `127.0.0.1` သို့မဟုတ် `::1` ဖြစ်နိုင်တယ်။ နှစ်ခုလုံးက Loopback Addresses ဖြစ်တယ်။

### ၁၀။ Database၊ Schema နဲ့ Table

pgAdmin ထဲမှာ ဒီအဆင့်တွေ တွေ့ရမယ်—

**Server → Databases → authcourse → Schemas → public → Tables**

| အဆင့်    | အဓိပ္ပါယ်                                            |
| -------- | ---------------------------------------------------- |
| Server   | PostgreSQL Server                                    |
| Database | Project အတွက် Data စုထားတဲ့ Database                 |
| Schema   | Database အတွင်း Objects တွေကို ခွဲစုထားတဲ့ Namespace |
| Table    | Rows နဲ့ Columns သိမ်းထားတဲ့ Structure               |

Schema နဲ့ Table ကို တွဲရည်ညွှန်းရင်—

```sql
public.users
```

လို ရေးနိုင်တယ်။

ဒီမှာ `public` က Schema၊ `users` က Table ဖြစ်တယ်။

လက်ရှိ `authcourse` ထဲမှာ Course Tables မဖန်တီးရသေးလို့ Tables စာရင်းအလွတ်ဖြစ်နေတာ ပုံမှန်ပါ။

### ၁၁။ Database မှားချိတ်နေခြင်းကို ရှောင်မယ်

SQL မရေးခင် ဒီ Query နဲ့ စစ်နိုင်တယ်—

```sql
SELECT current_database();
```

Result က—

```text
authcourse
```

ဖြစ်ရမယ်။

ဥပမာ Query Tool ကို အခြားလုပ်ငန်းသုံး Database တစ်ခုမှာ ဖွင့်ထားပြီး Course SQL ကို Run မိရင် သင်ခန်းစာအတွက် ဖန်တီးတဲ့ Objects တွေ အဲဒီ Database ထဲ ရောက်သွားနိုင်တယ်။ ဒါကြောင့် SQL မစမ်းခင် `authcourse` Database ကို ချိတ်ထားကြောင်း အရင်စစ်ရမယ်။

**Query Tool Tab တစ်ခုစီက ကိုယ့် Connection ကိုယ်ရှိတယ်။** ဘယ်ဘက် Tree မှာ Database တခြားတစ်ခုရွေးလိုက်ရုံနဲ့ ဖွင့်ထားတဲ့ Query Tool Connection မပြောင်းပါဘူး။

### ၁၂။ pgAdmin နဲ့ API Connection Settings ဆက်နွယ်ပုံ

နောက် Npgsql ချိတ်တဲ့အခါ အခုသုံးထားတဲ့ အချက်အလက်တွေကို Connection String ထဲ ထည့်မယ်—

```text
Host=localhost;Port=5432;Database=authcourse;Username=<app-user>;Password=<password>
```

ဒီမှာ—

- `Host` → PostgreSQL ရှိတဲ့စက်
- `Port` → Windows PostgreSQL Port
- `Database` → `authcourse`
- `Username` / `Password` → API အတွက် Database Role

**ဒီအခန်းမှာ Connection String ကို Project ထဲ မထည့်သေးပါဘူး။** နောက် Npgsql နဲ့ Secrets Setup လုပ်တဲ့အခါ ထည့်မယ်။

နောက် Docker Lab 01 မှာ Windows ကနေ Docker PostgreSQL ချိတ်တဲ့ Port ကို `5433` သီးခြားသုံးမယ်။

### ၁၃။ Practical Exercise

**လေ့ကျင့်ခန်း ၁ — Connection Result စစ်ပါ**

ဒီ Query ကို Run ပါ—

```sql
SELECT
    current_database() AS database_name,
    current_user AS database_user,
    inet_server_port() AS server_port;
```

Database Name၊ User နဲ့ Port သုံးခုကို ကိုယ်အသုံးပြုနေတဲ့ Settings နဲ့ နှိုင်းယှဉ်ပါ။

**လေ့ကျင့်ခန်း ၂ — Query Result ဖန်တီးပါ**

```sql
SELECT
    'AuthCourse' AS course_name,
    10 AS dotnet_version,
    TRUE AS connection_ok;
```

Result ထဲမှာ Columns သုံးခု မြင်ရမယ်။

`AS` က Result Column ကို အမည်ပေးတာပါ။ Table အသစ်ဖန်တီးတာ မဟုတ်ပါဘူး။

**လေ့ကျင့်ခန်း ၃ — အချိန်စစ်ပါ**

```sql
SELECT CURRENT_TIMESTAMP AS database_time;
```

Database Connection ရဲ့ လက်ရှိအချိန် Result ကို ကြည့်ပါ။ Timestamp နဲ့ Time Zone အကြောင်းကို နောက်သင်ခန်းစာမှာ အသေးစိတ်သင်မယ်။

**လေ့ကျင့်ခန်း ၄ — ကိုယ့်စကားနဲ့ ဖြေပါ**

1. pgAdmin ပိတ်ရင် PostgreSQL Server အမြဲရပ်သွားသလား။
2. `authcourse` Database အသစ်ဖန်တီးတာက PostgreSQL Installation အသစ်တစ်ခုလား။
3. Query Tool ကို `postgres` မှာ ဖွင့်ထားပြီး `authcourse` ဖန်တီးရင် အဲဒီ Tool က `authcourse` ဆီ အလိုအလျောက်ပြောင်းသလား။

### ၁၄။ Common Mistakes နဲ့ Troubleshooting

| ပြဿနာ                                | ဖြစ်နိုင်တဲ့အကြောင်း / စစ်ရန်                                  |
| ------------------------------------ | -------------------------------------------------------------- |
| Connection refused                   | PostgreSQL Service Run နေလား၊ Port မှန်လား                     |
| Password authentication failed       | PostgreSQL Role Password မှန်လား                               |
| Database does not exist              | Connection မှာ Database အမည်မှန်လား                            |
| Permission denied to create database | Login Role မှာ Database ဖန်တီးခွင့်ရှိလား                      |
| `authcourse` မမြင်ရ                  | Databases Node ကို Refresh လုပ်ပါ                              |
| `current_database()` က တခြားအမည်ပြ   | `authcourse` ကနေ Query Tool အသစ်ဖွင့်ပါ                        |
| `CREATE DATABASE` Transaction Error  | Statement ကို Transaction အပြင်၊ Autocommit နဲ့ သီးခြား Run ပါ |
| Database already exists              | Database ရှိပြီးသားလား စစ်ပြီး ဆက်သုံးပါ                       |

Database ဖန်တီးပြီးသားကို ထပ် Run မလုပ်ဖို့ အရေးကြီးတယ်။ PostgreSQL ရဲ့ `CREATE DATABASE` မှာ `IF NOT EXISTS` ပုံစံ မရှိပါဘူး။

Password ပြဿနာဖြစ်ရင် pgAdmin Password နဲ့ PostgreSQL Password ကို ရောမထားကြောင်း အရင်စစ်ပါ။

### ၁၅။ ဒီအခန်းပြီးချိန်မှာ ရှိသင့်တဲ့အခြေအနေ

| အချက်                   | ပြီးရမယ့်အရာ                         |
| ----------------------- | ------------------------------------ |
| PostgreSQL Service      | Running                              |
| pgAdmin Connection      | လက်ရှိ Windows Server ချိတ်နိုင်     |
| Course Database         | `authcourse`                         |
| Query Tool              | `authcourse` Connection နဲ့ ဖွင့်ထား |
| SQL Test                | `SELECT 1` အောင်မြင်                 |
| Connection Verification | Database၊ User၊ Port ကို စစ်နိုင်    |

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

1. **မရပ်ပါဘူး။** pgAdmin နဲ့ PostgreSQL Service က သီးခြားဖြစ်တယ်။
2. **မဟုတ်ပါဘူး။** လက်ရှိ Server အတွင်း Database အသစ်ဖန်တီးတာပါ။
3. **မပြောင်းပါဘူး။** `authcourse` ကနေ Query Tool အသစ်ဖွင့်ရမယ်။

</details>
