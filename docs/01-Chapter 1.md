## သင်ခန်းစာ ၁ — Client၊ Server၊ API နဲ့ Database တို့ ဆက်သွယ်ပုံ

ဒီသင်ခန်းစာမှာ **Flutter App သို့မဟုတ် React Website ကနေ Login လုပ်တဲ့အခါ နောက်ကွယ်မှာ ဘာတွေဖြစ်သလဲ** ဆိုတာ နားလည်အောင် လေ့လာမယ်။ အခုအခန်းမှာ code မရေးသေးဘဲ တစ်ခုချင်းစီရဲ့ တာဝန်နဲ့ Data Flow ကို အရင်နားလည်မယ်။

### ၁။ ကိုယ်တည်ဆောက်မယ့် System ကို အရင်ကြည့်မယ်

ကျွန်တော်တို့ Project မှာ—

| အစိတ်အပိုင်း | အသုံးပြုမယ့် နည်းပညာ | အဓိကတာဝန်                                              |
| ------------ | -------------------- | ------------------------------------------------------ |
| Client       | Flutter / React      | User နဲ့ အပြန်အလှန်လုပ်ဆောင်ခြင်း                      |
| API Server   | ASP.NET Core .NET 10 | Request လက်ခံပြီး စည်းမျဉ်းအတိုင်း အလုပ်လုပ်ခြင်း      |
| Data Access  | Dapper + Npgsql      | C# ကနေ PostgreSQL ကို ဆက်သွယ်ပြီး SQL အလုပ်လုပ်စေခြင်း |
| Database     | PostgreSQL           | Data သိမ်းဆည်းခြင်းနဲ့ Query ပြန်ဖြေခြင်း              |

**Client က API Server ကို Request ပို့မယ်။ API Server က လိုအပ်တဲ့ Data ကို Database ဆီက ယူပြီး Client ဆီ Response ပြန်ပို့မယ်။**

ဒီစကားတစ်ကြောင်းကို အောက်မှာ တစ်ဆင့်ချင်း ရှင်းကြည့်မယ်။

### ၂။ Client ဆိုတာဘာလဲ

**Client ဆိုတာ Server ဆီက ဝန်ဆောင်မှုတစ်ခုကို တောင်းဆိုတဲ့ App သို့မဟုတ် Program ပါ။**

ဥပမာ—

- Flutter နဲ့ရေးထားတဲ့ Android App
- Browser ထဲမှာ ဖွင့်ထားတဲ့ React Website
- C# နဲ့ရေးထားတဲ့ Desktop App
- API စမ်းဖို့ အသုံးပြုတဲ့ Postman

Login Screen မှာ ဖုန်းနံပါတ်နဲ့ Password ရိုက်ပြီး **Login** နှိပ်လိုက်တဲ့အခါ Client က ဒီအချက်အလက်တွေကို Server ဆီပို့တယ်။

Client ရဲ့ အဓိကတာဝန်တွေက—

- Input လက်ခံခြင်း
- Server ဆီ Request ပို့ခြင်း
- ပြန်လာတဲ့ Result ကို ပြသခြင်း
- Loading၊ Error၊ Success အခြေအနေတွေ ပြသခြင်း

ဥပမာ ဖုန်းနံပါတ် မရိုက်ထားရင် Client က—

> ဖုန်းနံပါတ် ထည့်ပါ။

လို့ ချက်ချင်းပြနိုင်တယ်။ ဒါပေမယ့် **ဒီဖုန်းနံပါတ်နဲ့ Account တကယ်ရှိလား၊ Password မှန်လား** ဆိုတာကိုတော့ Server က စစ်ရမယ်။

**Client ဘက်မှာ စစ်ထားလည်း Server ဘက်မှာ ထပ်စစ်ဖို့ လိုပါတယ်။** တစ်ယောက်ယောက်က App ရဲ့ Input Screen ကို ကျော်ပြီး API ဆီ တိုက်ရိုက် Request ပို့နိုင်လို့ပါ။

### ၃။ Server ဆိုတာဘာလဲ

**Server ဆိုတာ Client ရဲ့ Request ကို လက်ခံပြီး လိုအပ်တဲ့ အလုပ်လုပ်ပေးတဲ့ Program ပါ။** အဲဒီ Program အလုပ်လုပ်နေတဲ့ စက်ကိုလည်း Server လို့ ခေါ်တတ်ပါတယ်။

ကျွန်တော်တို့မှာ ASP.NET Core Web API Program က Server အဖြစ် အလုပ်လုပ်မယ်။

Login Request ရောက်လာရင် Server က—

1. ဖုန်းနံပါတ်နဲ့ Password ပါမပါ စစ်မယ်။
2. Database ထဲမှာ Account ရှိမရှိ ရှာမယ်။
3. Account ပိတ်ထားလား၊ ယာယီ Lock ဖြစ်နေလား စစ်မယ်။
4. Password မှန်မမှန် စစ်မယ်။
5. မှန်ရင် Login အောင်မြင်တဲ့ Result ပြန်ပို့မယ်။

Server ရဲ့ တာဝန်က Data သယ်ပေးရုံမဟုတ်ပါဘူး။ **လုပ်ငန်းစည်းမျဉ်းတွေကို ဆုံးဖြတ်ပြီး အကောင်အထည်ဖော်ပေးရတဲ့နေရာ** လည်း ဖြစ်ပါတယ်။

ဥပမာ—

> Staff က User Account ဖန်တီးနိုင်ပေမယ့် Admin Account ဖန်တီးခွင့်မရှိဘူး။

ဒီစည်းမျဉ်းကို Server မှာ စစ်ရမယ်။ Client မှာ “Create Admin” Button ဖျောက်ထားရုံနဲ့ မလုံလောက်ပါဘူး။

### ၄။ API ဆိုတာဘာလဲ

**API — Application Programming Interface ဆိုတာ Program တစ်ခုက နောက် Program တစ်ခုရဲ့ လုပ်ဆောင်ချက်ကို အသုံးပြုနိုင်ဖို့ သတ်မှတ်ထားတဲ့ ဆက်သွယ်ပုံပါ။**

ကျွန်တော်တို့ သင်မယ့် **Web API** မှာ HTTP ကနေ ဆက်သွယ်မယ်။

API က အောက်ပါအချက်တွေကို သတ်မှတ်ပေးတယ်—

| သတ်မှတ်ချက်              | Login ဥပမာ                |
| ------------------------ | ------------------------- |
| ဘယ်လိပ်စာဆီ ပို့ရမလဲ     | `/api/auth/login`         |
| ဘယ် Method သုံးရမလဲ      | `POST`                    |
| ဘာ Data ပို့ရမလဲ         | Phone number နဲ့ Password |
| အောင်မြင်ရင် ဘာပြန်ရမလဲ  | Login Result နဲ့ Token    |
| မအောင်မြင်ရင် ဘာပြန်ရမလဲ | Error Result              |

ဥပမာ Login API ဆီ ပို့မယ့် Data က ဒီလိုဖြစ်နိုင်တယ်—

```json
{
  "phoneNumber": "09123456789",
  "password": "ExamplePassword123!"
}
```

ဒီ JSON က **ဥပမာ Input** ပါ။ Password ကို Database ထဲမှာ ဒီပုံစံအတိုင်း သိမ်းမှာမဟုတ်ပါဘူး။ Password Hashing ကို နောက်အခန်းတွေမှာ အသေးစိတ်သင်မယ်။

**API နဲ့ Server ဆက်နွယ်ပုံ**

Server က Request ကို လက်ခံပြီး အလုပ်လုပ်ပေးတယ်။ API က Client အနေနဲ့ အဲဒီ Server ရဲ့ လုပ်ဆောင်ချက်တွေကို **ဘယ်လိုခေါ်ရမလဲ** ဆိုတာ သတ်မှတ်ပေးတယ်။

ကျွန်တော်တို့ Project မှာ API ကို ASP.NET Core Server Program ထဲမှာ ရေးမယ်။ API အတွက် သီးခြားစက်တစ်လုံး မဖြစ်မနေလိုတာ မဟုတ်ပါဘူး။

### ၅။ Database ဆိုတာဘာလဲ

**Database ဆိုတာ Data တွေကို စနစ်တကျ သိမ်းဆည်းပြီး ပြန်ရှာ၊ ပြင်၊ ဖျက်နိုင်အောင် စီမံပေးတဲ့နေရာပါ။**

ကျွန်တော်တို့က PostgreSQL သုံးမယ်။

ဥပမာ `users` Table မှာ—

| id  | phone_number | display_name | password_hash    | role  | status |
| --- | ------------ | ------------ | ---------------- | ----- | ------ |
| 1   | 09123456789  | Demo User    | သိမ်းထားသော hash | USER  | ACTIVE |
| 2   | 09987654321  | Demo Staff   | သိမ်းထားသော hash | STAFF | ACTIVE |

API Server က Database ကို—

> `09123456789` နဲ့ User ကို ရှာပေးပါ။

လို့ SQL Query ပို့နိုင်တယ်။

```sql
SELECT id,
       phone_number,
       display_name,
       password_hash,
       role,
       status
FROM users
WHERE phone_number = @PhoneNumber;
```

ဒီမှာ `@PhoneNumber` က ပေးပို့မယ့် Parameter ကို ကိုယ်စားပြုတာပါ။ နောက် Dapper အခန်းမှာ ဒီ Query ကို C# ကနေ ဘယ်လိုအလုပ်လုပ်စေမလဲ သင်မယ်။

Database က ကိုက်ညီတဲ့ Record ရှိရင် ပြန်ပေးမယ်။ မရှိရင် Record မရဘူး။

**Password မှန်မမှန်နဲ့ Login ခွင့်ပေးမပေးကိုတော့ ကျွန်တော်တို့ API ရဲ့ Auth Logic က ဆက်စစ်မယ်။**

### ၆။ Dapper နဲ့ Npgsql က ဘယ်နေရာမှာ ပါလဲ

နှစ်ခုလုံးက **API Server Program ထဲမှာ အသုံးပြုမယ့် Library တွေ** ပါ။

**Npgsql**

C# Program က PostgreSQL နဲ့ ဆက်သွယ်နိုင်ဖို့ အသုံးပြုတဲ့ Database Driver ပါ။ Connection ဖွင့်တာ၊ SQL Command ပို့တာနဲ့ Result ဖတ်တာတို့အတွက် အခြေခံစွမ်းရည်တွေ ပေးတယ်။

**Dapper**

SQL Query ကို အလုပ်လုပ်စေပြီး ပြန်လာတဲ့ Row တွေကို C# Object တွေအဖြစ် ပြောင်းပေးရာမှာ အဆင်ပြေစေတဲ့ Library ပါ။

ဥပမာ Database က ပြန်လာတဲ့—

```text
id = 1
display_name = Demo User
role = USER
```

ဆိုတဲ့ Data တွေကို ဒီလို C# Object အဖြစ် ရနိုင်အောင် ကူညီပေးတယ်—

```csharp
public sealed class User
{
    public long Id { get; set; }
    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = "";
}
```

အခုအဆင့်မှာ မှတ်ထားဖို့က—

> **Npgsql က PostgreSQL နဲ့ ဆက်သွယ်နိုင်စေတယ်။ Dapper က SQL အလုပ်လုပ်ခြင်းနဲ့ Result ကို C# Object အဖြစ်ယူခြင်း ပိုလွယ်စေတယ်။**

Dapper က Database မဟုတ်သလို Login ခွင့်ရှိမရှိ ဆုံးဖြတ်ပေးတဲ့ Auth System လည်း မဟုတ်ပါဘူး။

### ၇။ Login လုပ်တဲ့ Flow တစ်ခုလုံး

```mermaid
sequenceDiagram
    participant C as Flutter / React
    participant A as ASP.NET Core API
    participant D as PostgreSQL

    C->>A: ဖုန်းနံပါတ်နဲ့ Password ပို့
    A->>A: Input စစ်
    A->>D: User ကို SQL နဲ့ ရှာ
    D-->>A: User Record ပြန်ပေး
    A->>A: Status နဲ့ Password စစ်
    alt Login အောင်မြင်
        A->>A: Token ထုတ်
        A-->>C: Success နဲ့ Token ပြန်ပေး
    else Login မအောင်မြင်
        A-->>C: Error ပြန်ပေး
    end
```

ဒီ Diagram ထဲမှာ Dapper နဲ့ Npgsql ကို သီးခြား Participant အဖြစ် မပြထားပါဘူး။ API က PostgreSQL ဆီ SQL ပို့တဲ့အဆင့်မှာ အဲဒီ Library တွေကို အသုံးပြုမှာပါ။

**အဆင့် ၁ — Client က Input လက်ခံတယ်**

User က ဖုန်းနံပါတ်နဲ့ Password ရိုက်ပြီး Login နှိပ်တယ်။

**အဆင့် ၂ — Client က Request ပို့တယ်**

Client က `/api/auth/login` ဆီ Login Data ပို့တယ်။ တကယ်အသုံးပြုမယ့် System မှာ ဆက်သွယ်မှုကို HTTPS နဲ့ ကာကွယ်မယ်။

**အဆင့် ၃ — API က Input စစ်တယ်**

လိုအပ်တဲ့ Data ပါမပါနဲ့ သတ်မှတ်ထားတဲ့ Format မှန်မမှန် စစ်တယ်။

**အဆင့် ၄ — API က Database ဆီ User ရှာတယ်**

Dapper နဲ့ Npgsql ကို အသုံးပြုပြီး PostgreSQL ဆီ Query ပို့တယ်။

**အဆင့် ၅ — API က Login ခွင့် စစ်တယ်**

ရလာတဲ့ User Record ကို အသုံးပြုပြီး Account Status နဲ့ Password စစ်တယ်။

**အဆင့် ၆ — API က Response ပြန်ပို့တယ်**

အောင်မြင်ရင် Token နဲ့ လိုအပ်တဲ့ User Information ပြန်ပို့မယ်။ မအောင်မြင်ရင် Error ပြန်ပို့မယ်။ **Password Hash ကို Client ဆီ ပြန်မပို့ရပါဘူး။**

**အဆင့် ၇ — Client က Result ပြတယ်**

အောင်မြင်ရင် နောက် Screen ကို သွားမယ်။ မအောင်မြင်ရင် Error Message ပြမယ်။

### ၈။ Client က Database ကို တိုက်ရိုက် ဆက်သွယ်လို့ မရဘူးလား

နည်းပညာအရ ဆက်သွယ်နိုင်တဲ့ ပုံစံတွေ ရှိပေမယ့် **ကျွန်တော်တို့ Flutter / React System မှာ Database ကို API ကနေတစ်ဆင့် အသုံးပြုမယ်။**

အကြောင်းရင်းတွေက—

- Database Connection Credentials ကို Client ထဲ မထည့်ရတော့ဘူး။
- ဘယ်သူက ဘယ် Data ကို အသုံးပြုခွင့်ရှိလဲ API မှာ စစ်နိုင်တယ်။
- လုပ်ငန်းစည်းမျဉ်းတွေကို တစ်နေရာတည်းမှာ ထိန်းနိုင်တယ်။
- Database Schema ပြောင်းတဲ့အခါ Client ကို တတ်နိုင်သမျှ မထိခိုက်အောင် API က ကြားခံပေးနိုင်တယ်။

ဥပမာ Flutter နဲ့ React နှစ်ခုလုံးက User Account ဖန်တီးမယ်ဆိုရင် **တူညီတဲ့ API စည်းမျဉ်း** ကို အသုံးပြုကြမယ်။

### ၉။ Request တိုင်း Database ကို သွားရသလား

**မသွားရပါဘူး။ လုပ်ဆောင်ချက်ပေါ် မူတည်ပါတယ်။**

| Request                                               | Database လိုသလား              |
| ----------------------------------------------------- | ----------------------------- |
| Server အလုပ်လုပ်နေလား စစ်တဲ့ ရိုးရိုး Health Endpoint | မလိုနိုင်                     |
| User Register                                         | လို                           |
| Login                                                 | ကျွန်တော်တို့ Project မှာ လို |
| User Profile ကြည့်ခြင်း                               | ပုံမှန်အားဖြင့် လို           |
| Input အလွတ်ဖြစ်လို့ ချက်ချင်း Reject လုပ်ခြင်း        | မလို                          |
| Cache ထဲက Data ပြန်ပေးခြင်း                           | အဲဒီ Request အတွက် မလိုနိုင်  |

ဒါကြောင့် **API ဆိုတာ Database ကို ခေါ်ပေးတဲ့နေရာတစ်ခုတည်း** လို့ မယူဆသင့်ပါဘူး။ Calculation၊ File Handling နဲ့ အခြားဝန်ဆောင်မှုတွေကို ခေါ်ခြင်းလည်း လုပ်နိုင်တယ်။

### ၁၀။ Development လုပ်တဲ့အခါ ဘယ်နေရာမှာ Run မလဲ

အစပိုင်းမှာ အားလုံးကို ကိုယ့် Laptop တစ်လုံးတည်းမှာ Run နိုင်တယ်။

- React App က Local Development Server မှာ Run မယ်။
- ASP.NET Core API က Localhost မှာ Run မယ်။
- PostgreSQL က ကိုယ့်စက်မှာ Run မယ်။

**တစ်စက်တည်းမှာ Run ပေမယ့် တာဝန်ကတော့ သီးခြားစီပါ။**

Deploy လုပ်တဲ့အခါ API နဲ့ Database ကို တစ်စက်တည်းမှာထားနိုင်သလို သီးခြားစက်တွေ၊ သီးခြား Hosting Services တွေမှာလည်း ထားနိုင်တယ်။

### ၁၁။ မှားလေ့ရှိတဲ့ အယူအဆတွေ

| အယူအဆ                                                          | မှန်ကန်တဲ့ နားလည်မှု                                 |
| -------------------------------------------------------------- | ---------------------------------------------------- |
| Client မှာ Button ဖျောက်ထားရင် Permission လုံခြုံပြီ           | API မှာ Permission ထပ်စစ်ရမယ်                        |
| Dapper က PostgreSQL နေရာမှာ သုံးတာ                             | Dapper က PostgreSQL ကို အသုံးပြုဖို့ ကူညီတဲ့ Library |
| API Request တိုင်း Database ကို သွားရမယ်                       | လုပ်ဆောင်ချက်ပေါ် မူတည်တယ်                           |
| Login အောင်မြင်ရင် Client ဆီ User Record အကုန်ပြန်ပို့လို့ရတယ် | လိုအပ်တဲ့ Data ပဲ ပြန်ပို့ရမယ်                       |
| Client နဲ့ Server က စက်နှစ်လုံး ဖြစ်ရမယ်                       | Development မှာ တစ်စက်တည်း Run နိုင်တယ်              |

### ၁၂။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁**

User က “My Profile” Screen ကို ဖွင့်တဲ့အခါ အောက်ပါလုပ်ဆောင်ချက်တွေကို ဘယ်သူလုပ်မလဲ သတ်မှတ်ပါ။

1. Loading Indicator ပြခြင်း
2. Profile Request ပို့ခြင်း
3. Request ပို့သူက ဘယ် User လဲ စစ်ခြင်း
4. PostgreSQL ထဲက User Record ရှာခြင်း
5. ပြန်လာတဲ့ Profile ကို Screen မှာ ပြခြင်း

**လေ့ကျင့်ခန်း ၂**

Staff က Admin Account ဖန်တီးခွင့်မရှိဘူးဆိုတဲ့ Rule ကို ဘယ်နေရာမှာ အဓိကစစ်ရမလဲ။ ဘာကြောင့်လဲ။

**လေ့ကျင့်ခန်း ၃**

ဒီစာကြောင်းကို ကိုယ့်စကားနဲ့ ဖြည့်ရေးကြည့်ပါ—

> Flutter App က **\_\_** ဆီ Request ပို့တယ်။ အဲဒီ Program က **\_\_** နဲ့ **\_\_** ကို အသုံးပြုပြီး PostgreSQL ဆီက Data ယူတယ်။ ရလာတဲ့ Result ကို စစ်ဆေးပြီး Flutter App ဆီ **\_\_** ပြန်ပို့တယ်။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**လေ့ကျင့်ခန်း ၁**

1. Client
2. Client
3. API Server
4. API က Query ပို့ပြီး PostgreSQL က Record ရှာပေးတယ်။
5. Client

**လေ့ကျင့်ခန်း ၂**

API Server မှာ အဓိကစစ်ရမယ်။ Client Screen ကို ကျော်ပြီး Request တိုက်ရိုက်ပို့နိုင်တာကြောင့် ဖြစ်တယ်။

**လေ့ကျင့်ခန်း ၃**

ASP.NET Core API Server → Dapper → Npgsql → Response

</details>

နောက် **“Next”** ဆိုရင် **သင်ခန်းစာ ၂ — HTTP Request / Response၊ Headers၊ Body နဲ့ Status Codes** ကို ဆက်သင်မယ်။
