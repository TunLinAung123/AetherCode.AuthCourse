## သင်ခန်းစာ ၃ — REST API၊ Endpoint နဲ့ HTTP Methods

အရင်အခန်းမှာ HTTP Request / Response ရဲ့ အစိတ်အပိုင်းတွေကို သိခဲ့ပြီ။ ဒီအခန်းမှာ **API Endpoint တွေကို ဘယ်လိုစနစ်တကျ ဒီဇိုင်းလုပ်မလဲ၊ ဘယ်အလုပ်အတွက် ဘယ် HTTP Method သုံးမလဲ** ဆိုတာ သင်မယ်။

### ၁။ REST ဆိုတာဘာလဲ

**REST — Representational State Transfer ဆိုတာ Network ပေါ်က System တွေ ဆက်သွယ်ဖို့ အသုံးပြုတဲ့ Architecture Style ပါ။**

REST က Library သို့မဟုတ် Framework မဟုတ်ပါဘူး။ ASP.NET Core၊ Node.js၊ Java စတာတွေနဲ့ REST ပုံစံ API ရေးနိုင်တယ်။

REST မှာ အဓိကစဉ်းစားတာက **Resource** ပါ။

ကျွန်တော်တို့ Project မှာ—

- User တစ်ယောက်
- Users စာရင်း
- Login Session တစ်ခု
- User ရဲ့ Profile

တို့ကို Resources အဖြစ် စဉ်းစားနိုင်တယ်။

Resource ကို URL နဲ့ ရည်ညွှန်းပြီး HTTP Method နဲ့ ဘာလုပ်ချင်လဲ သတ်မှတ်မယ်။

```http
GET /api/users/15
```

အဓိပ္ပါယ်က—

> User ID `15` ရဲ့ အချက်အလက်ကို ရယူချင်တယ်။

```http
DELETE /api/users/15
```

အဓိပ္ပါယ်က—

> User ID `15` ကို ဖျက်ချင်တယ်။

**Resource လမ်းကြောင်းတူပေမယ့် Method မတူတော့ လုပ်ဆောင်ချက်မတူပါဘူး။**

### ၂။ Resource နဲ့ Representation

Database ထဲက User Record မှာ ဒီ Fields တွေ ရှိနိုင်တယ်—

```text
id
phone_number
display_name
password_hash
role
status
created_at
```

Client ဆီတော့ လိုအပ်တဲ့ Fields တွေကိုပဲ JSON နဲ့ ပြန်ပို့နိုင်တယ်—

```json
{
  "id": 15,
  "displayName": "Demo User",
  "role": "User"
}
```

ဒီ JSON က **User Resource ရဲ့ Representation — ဖော်ပြပုံ** ပါ။

Database Record နဲ့ API Response ဟာ တစ်ပုံစံတည်း ဖြစ်ဖို့ မလိုပါဘူး။ `password_hash` လို Internal Data ကို ဖယ်ထားနိုင်တယ်။

ဒါကြောင့်—

> **Resource ဆိုတာ ကိုယ်ရည်ညွှန်းနေတဲ့အရာ၊ Representation ဆိုတာ အဲဒီအရာကို Client ဆီ ဖော်ပြပေးတဲ့ Data ပုံစံပါ။**

JSON သုံးထားရုံနဲ့တော့ API တစ်ခုကို REST လို့ မသတ်မှတ်နိုင်ပါဘူး။

### ၃။ Endpoint ဆိုတာဘာလဲ

ဒီ Course မှာ **HTTP Method နဲ့ Route ပေါင်းထားတဲ့ ခေါ်ယူနိုင်တဲ့ API လုပ်ဆောင်ချက်** ကို Endpoint လို့ ခေါ်မယ်။

| Method   | Route           | Endpoint ရဲ့ လုပ်ဆောင်ချက်              |
| -------- | --------------- | --------------------------------------- |
| `GET`    | `/api/users`    | Users စာရင်းယူခြင်း                     |
| `GET`    | `/api/users/15` | User တစ်ယောက်ယူခြင်း                    |
| `POST`   | `/api/users`    | User အသစ်ဖန်တီးခြင်း                    |
| `PATCH`  | `/api/users/15` | User အချက်အလက်တစ်စိတ်တစ်ပိုင်းပြင်ခြင်း |
| `DELETE` | `/api/users/15` | User ဖျက်ခြင်း                          |

ဥပမာ—

```http
GET /api/users
POST /api/users
```

နှစ်ခုက Route တူပေမယ့် Endpoint နှစ်ခုပါ။

Route ဆိုတာ URL အပြည့်အစုံ မဟုတ်ပါဘူး။

```text
https://localhost:7100/api/users
```

ဒီ URL ထဲက `/api/users` က Route လမ်းကြောင်း ဖြစ်တယ်။

### ၄။ Resource အမည်ကို ဘယ်လိုပေးမလဲ

Resource အတွက် **နာမ်အမည်** သုံးတာကို အကြံပြုတယ်။

```http
GET /api/users
GET /api/users/15
POST /api/users
```

အောက်ကလို Action အမည်တွေကို Method နဲ့ ထပ်ပြောနေဖို့ မလိုပါဘူး—

```http
GET /api/getUsers
POST /api/createUser
POST /api/deleteUser/15
```

ဥပမာ `GET /api/users` မှာ—

- `GET` က ယူချင်တာကို ပြောပြီးသား။
- `/users` က ဘာယူချင်တာလဲ ပြောတယ်။

Collections တွေအတွက် `/users`၊ `/sessions` လို Plural အမည်တွေကို တစ်သမတ်တည်း သုံးမယ်။ ဒါက အသုံးများတဲ့ Naming Convention ဖြစ်ပြီး Protocol ရဲ့ မဖြစ်မနေစည်းမျဉ်းတော့ မဟုတ်ပါဘူး။

**Login လို Action တွေအတွက်တော့ ရှင်းလင်းတဲ့ Action Route သုံးနိုင်တယ်။**

```http
POST /api/auth/login
POST /api/auth/logout
POST /api/auth/refresh
```

Auth လုပ်ဆောင်ချက်တိုင်းကို CRUD ပုံစံထဲ အတင်းထည့်ဖို့ မလိုပါဘူး။

### ၅။ `GET` — Data ရယူခြင်း

```http
GET /api/users/15
```

User ID `15` ရဲ့ Data ကို ရယူမယ်။

အောင်မြင်ရင်—

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 15,
  "displayName": "Demo User"
}
```

User မရှိရင် `404 Not Found` ပြန်နိုင်တယ်။

**GET က User ရဲ့ Data ကို ပြောင်းလဲဖို့ မရည်ရွယ်ရပါဘူး။**

ဒီလို Endpoint မရေးသင့်ပါဘူး—

```http
GET /api/users/15/delete
```

Browser၊ Link Preview Tool နဲ့ အခြား Client တွေက GET ကို အလိုအလျောက် ခေါ်နိုင်တာကြောင့် Data ဖျက်ခြင်းလို အလုပ်တွေကို GET နဲ့ မလုပ်ရပါဘူး။

Request Log ရေးခြင်းလို နောက်ကွယ်က မှတ်တမ်းတင်မှုတွေတော့ ရှိနိုင်တယ်။ ဆိုလိုတာက **Client တောင်းဆိုတဲ့ လုပ်ဆောင်ချက်က Resource ပြောင်းဖို့ မဖြစ်ရဘူး** ဆိုတာပါ။

### ၆။ `POST` — ဖန်တီးခြင်းနဲ့ Action လုပ်ခြင်း

User အသစ်ဖန်တီးမယ်—

```http
POST /api/users
Content-Type: application/json

{
  "phoneNumber": "09123456789",
  "displayName": "Demo User",
  "password": "ExamplePassword123!"
}
```

Server က ID ထုတ်ပေးပြီး User ဖန်တီးနိုင်ရင်—

```http
HTTP/1.1 201 Created
Location: /api/users/15
Content-Type: application/json

{
  "id": 15,
  "displayName": "Demo User"
}
```

POST ကို Login လို Action အတွက်လည်း သုံးနိုင်တယ်—

```http
POST /api/auth/login
```

**POST ကို နှစ်ခါပို့ရင် တူညီတဲ့အလုပ် နှစ်ခါ ဖြစ်နိုင်ပါတယ်။**

ဥပမာ Order ဖန်တီးတဲ့ POST ကို နှစ်ခါပို့ရင် Order နှစ်ခု ဖန်တီးသွားနိုင်တယ်။ Duplicate မဖြစ်အောင် လိုအပ်ရင် Server က သီးခြားကာကွယ်ပေးရမယ်။

### ၇။ `PUT` — Resource အပြည့်အဝ အစားထိုးခြင်း

PUT ကို နားလည်ဖို့ User ရဲ့ **Profile Resource** ကို ကြည့်မယ်။

လက်ရှိ Profile—

```json
{
  "displayName": "Old Name",
  "profileUrl": "https://example.com/old-photo.png"
}
```

Client က Profile အသစ်ကို ပို့မယ်—

```http
PUT /api/users/15/profile
Content-Type: application/json

{
  "displayName": "New Name",
  "profileUrl": null
}
```

ရည်ရွယ်ချက်က—

> ဒီ Profile Resource ကို ပို့ထားတဲ့ အခြေအနေအတိုင်း အစားထိုးပါ။

အဲဒီနောက်—

```json
{
  "displayName": "New Name",
  "profileUrl": null
}
```

ဖြစ်မယ်။

**“အပြည့်အဝ” ဆိုတာ Database Row ရဲ့ Column အကုန်ကို Client ပို့ရမယ်လို့ မဆိုလိုပါဘူး။** ဒီ Endpoint က သတ်မှတ်ထားတဲ့ Profile Representation ကို ဆိုလိုတာပါ။ Internal Fields ဖြစ်တဲ့ Password Hash၊ Created Date တို့ကို Client က ပို့စရာမလိုပါဘူး။

PUT မှာ Field ချန်ထားရင် ဘယ်လိုကိုင်တွယ်မလဲ API Contract မှာ ရှင်းလင်းရမယ်။ Required Field မပါရင် Reject လုပ်နိုင်တယ်။ ချန်ထားတဲ့ Field ကို အရင်တန်ဖိုးအတိုင်း အမြဲထားပေးမယ်ဆိုရင်တော့ Partial Update သဘော ဖြစ်သွားတယ်။

### ၈။ `PATCH` — အချို့အချက်တွေ ပြင်ခြင်း

Display Name တစ်ခုတည်း ပြင်ချင်တယ်—

```http
PATCH /api/users/15/profile
Content-Type: application/json

{
  "displayName": "New Name"
}
```

ဒီ Endpoint ရဲ့ Contract က `displayName` ကိုသာ ပြင်မယ်လို့ သတ်မှတ်ထားရင် `profileUrl` က မပြောင်းဘူး။

PATCH ဆိုတာ **ပြင်ဆင်ရမယ့် အချက်တွေကို ပို့တဲ့ Method** ပါ။ Patch Document Format အမျိုးမျိုး ရှိပြီး အထက်က ဥပမာက ကျွန်တော်တို့ API က သတ်မှတ်ထားတဲ့ ရိုးရိုး JSON Contract ဖြစ်တယ်။

အထူးသတိထားရမယ့်အချက်က—

```json
{}
```

နဲ့—

```json
{
  "profileUrl": null
}
```

မတူနိုင်ပါဘူး။

ကျွန်တော်တို့ Contract မှာ—

- Field မပါ → အရင်တန်ဖိုးကို မပြင်။
- Field ပါပြီး `null` ဖြစ် → တန်ဖိုးရှင်းပစ်။

လို့ သတ်မှတ်နိုင်တယ်။ နောက် Code ရေးတဲ့အခါ **Field မပါခြင်းနဲ့ Explicit Null ပို့ခြင်းကို ခွဲနိုင်အောင်** ဒီဇိုင်းလုပ်ဖို့ လိုမယ်။

### ၉။ `DELETE` — Resource ဖျက်ခြင်း

```http
DELETE /api/users/15
```

User Resource ကို ဖျက်ဖို့ တောင်းဆိုတာပါ။

အောင်မြင်ပြီး Body မပြန်ရင်—

```http
HTTP/1.1 204 No Content
```

ပြန်နိုင်တယ်။

DELETE ဆိုတာ Database မှာ `DELETE FROM ...` အမြဲလုပ်ရမယ်လို့ မသတ်မှတ်ထားပါဘူး။ System လိုအပ်ချက်အရ Soft Delete လုပ်နိုင်တယ်။ ဒါပေမယ့် API က ဖျက်ပြီးသား Resource ကို ဘယ်လိုပြုမူမလဲ သတ်မှတ်ရမယ်။

**ကျွန်တော်တို့ Auth Project မှာ Account ကို Block လုပ်ခြင်းနဲ့ Delete လုပ်ခြင်းကို ခွဲထားမယ်။**

Account Block လုပ်ချင်တာက Status ပြောင်းခြင်း ဖြစ်တယ်—

```http
PATCH /api/users/15/status
Content-Type: application/json

{
  "status": "Blocked"
}
```

ဒါကို User ဖျက်ခြင်းနဲ့ တူတယ်လို့ မယူဆရပါဘူး။

### ၁၀။ Safe နဲ့ Idempotent ဆိုတာဘာလဲ

HTTP Methods ကို နားလည်ဖို့ ဒီသဘောတရားနှစ်ခု အရေးကြီးတယ်။

**Safe**

Client တောင်းဆိုတဲ့ လုပ်ဆောင်ချက်က Server Resource ကို ပြောင်းလဲဖို့ မရည်ရွယ်တာပါ။

ဥပမာ `GET` နဲ့ Profile ကြည့်တာ။

**Idempotent**

တူညီတဲ့ Request ကို တစ်ခါပို့တာနဲ့ အကြိမ်များစွာပို့တာက **ရည်ရွယ်ထားတဲ့ Server အခြေအနေအပေါ် သက်ရောက်မှုတူတာ** ပါ။

ဥပမာ—

```http
PUT /api/users/15/profile

{
  "displayName": "New Name",
  "profileUrl": null
}
```

တစ်ခါပို့လည်း အဲဒီ Profile ဖြစ်မယ်။ သုံးခါပို့လည်း အဲဒီ Profile ဖြစ်မယ်။

| Method   | Safe  | Idempotent              |
| -------- | ----- | ----------------------- |
| `GET`    | ဟုတ်  | ဟုတ်                    |
| `POST`   | မဟုတ် | အာမခံမထား               |
| `PUT`    | မဟုတ် | ဟုတ်                    |
| `PATCH`  | မဟုတ် | လုပ်ဆောင်ချက်ပေါ် မူတည် |
| `DELETE` | မဟုတ် | ဟုတ်                    |

**Idempotent ဆိုတာ Response တစ်ခါနဲ့တစ်ခါ တူရမယ်လို့ မဆိုလိုပါဘူး။**

ဥပမာ User ကို DELETE လုပ်တဲ့အခါ—

- ပထမတစ်ခါ → ဖျက်နိုင်လို့ `204`
- ဒုတိယတစ်ခါ → မရှိတော့လို့ `404`

ပြန်နိုင်တယ်။ နှစ်ခါလုံးပြီးနောက် ရည်ရွယ်ထားတဲ့အခြေအနေက **User မရှိတော့တာ** ဖြစ်တယ်။

PATCH ကတော့—

- Display Name ကို `"New Name"` သတ်မှတ်ခြင်း → Idempotent ဖြစ်နိုင်တယ်။
- လက်ရှိ Counter ကို `+1` တိုးခြင်း → အကြိမ်တိုင်းတိုးလို့ Idempotent မဖြစ်ဘူး။

ဒီကွာခြားချက်က Network Error ဖြစ်ပြီး Request ပြန်ပို့တဲ့အခါ အရေးကြီးလာမယ်။

### ၁၁။ Collection၊ Single Resource နဲ့ Nested Resource

**Collection — စာရင်းတစ်ခု**

```http
GET /api/users
```

Users မရှိရင် ပုံမှန်အားဖြင့် `200 OK` နဲ့ Empty List ပြန်မယ်—

```json
[]
```

Collection ရှိပေမယ့် အဖွဲ့ဝင် မရှိသေးတာကြောင့် `404` မလိုပါဘူး။

**Single Resource — တစ်ခုချင်း**

```http
GET /api/users/15
```

User `15` မရှိရင် `404` ပြန်နိုင်တယ်။

**Nested Resource — ဆက်နွယ်တဲ့ Resource**

```http
GET /api/users/15/sessions
```

User `15` ရဲ့ Sessions စာရင်းကို ရည်ညွှန်းတယ်။

ဒါပေမယ့် Route ထဲမှာ User ID ပါရုံနဲ့ ဝင်ကြည့်ခွင့်ရှိသွားတာ မဟုတ်ပါဘူး။ **ကိုယ်ပိုင် Sessions လား၊ Admin လား** ဆိုတာ API က စစ်ရမယ်။

လက်ရှိ Login User အတွက် ဒီလို Route သုံးနိုင်တယ်—

```http
GET /api/users/me
GET /api/users/me/sessions
```

`me` ကို ဘယ် User ID နဲ့ ချိတ်မလဲဆိုတာ Validated Identity ကနေ Server က ဆုံးဖြတ်မယ်။

### ၁၂။ Filter၊ Search နဲ့ Pagination

Users စာရင်းထဲက Active Users ကိုပဲ ယူချင်တယ်—

```http
GET /api/users?status=Active
```

စာမျက်နှာ ၂၊ တစ်မျက်နှာ ၂၀ ယောက် ယူချင်တယ်—

```http
GET /api/users?page=2&pageSize=20
```

Search နဲ့ Sorting ပါ ထည့်နိုင်တယ်—

```http
GET /api/users?search=demo&status=Active&page=2&pageSize=20&sort=displayName
```

ဒီမှာ—

- Path က ဘယ် Collection ကို ယူချင်လဲ ဖော်ပြတယ်။
- Query String က အဲဒီ Collection ကို ဘယ်လိုရွေး၊ စီ၊ ခွဲချင်လဲ ဖော်ပြတယ်။

Response ကို ဒီလို သတ်မှတ်နိုင်တယ်—

```json
{
  "items": [
    {
      "id": 15,
      "displayName": "Demo User"
    }
  ],
  "page": 2,
  "pageSize": 20,
  "totalCount": 21
}
```

Property အမည်တွေက ကျွန်တော်တို့ Contract ပါ။ REST က ဒီအမည်တွေအတိုင်း သုံးရမယ်လို့ မသတ်မှတ်ထားပါဘူး။

### ၁၃။ Stateless ဆိုတာဘာလဲ

REST ရဲ့ အရေးကြီးတဲ့ စည်းမျဉ်းတစ်ခုက **Request တစ်ခုစီကို နားလည်ဖို့ လိုအပ်တဲ့ Context ကို အဲဒီ Request နဲ့ ပေးပို့ရမယ်** ဆိုတာပါ။

ဥပမာ Protected Requests တိုင်းမှာ Token ပို့မယ်—

```http
GET /api/users/me
Authorization: Bearer <access-token>
```

```http
GET /api/users/me/sessions
Authorization: Bearer <access-token>
```

Server က—

> ခုန Request ပို့တဲ့လူပဲဖြစ်မယ်။ ဒီတစ်ခါ Token မပါလည်း ခွင့်ပေးလိုက်မယ်။

လို့ အားကိုးမထားရပါဘူး။

**Stateless ဆိုတာ Database မှာ Data မသိမ်းရဘူးလို့ မဆိုလိုပါဘူး။**

Users၊ Refresh Tokens နဲ့ Revoked Sessions တွေကို Database မှာ သိမ်းနိုင်တယ်။ အဓိကက Request ကို နားလည်ဖို့ အရင် Request တွေရဲ့ စကားပြောအစဉ်ကို မှတ်ထားရတာအပေါ် အားကိုးမနေဖို့ပါ။

### ၁၄။ REST ရဲ့ အခြားအခြေခံစည်းမျဉ်းများ

| စည်းမျဉ်း         | အဓိပ္ပါယ်                                                             |
| ----------------- | --------------------------------------------------------------------- |
| Client–Server     | UI နဲ့ Server လုပ်ဆောင်ချက်တွေ တာဝန်ခွဲထားခြင်း                       |
| Stateless         | Request တစ်ခုစီမှာ လိုအပ်တဲ့ Context ပါခြင်း                          |
| Cacheable         | Response ကို Cache လုပ်လို့ရမရ ရှင်းလင်းစွာ သတ်မှတ်ခြင်း              |
| Uniform Interface | Resources နဲ့ Message တွေကို တစ်သမတ်တည်း ဆက်သွယ်ခြင်း                 |
| Layered System    | Client နဲ့ Server ကြားမှာ Proxy၊ Gateway စတဲ့ အလွှာတွေ ရှိနိုင်ခြင်း  |
| Code on Demand    | Server က Client အလုပ်လုပ်ဖို့ Code ပို့နိုင်ခြင်း၊ Optional ဖြစ်ခြင်း |

REST ကို တိတိကျကျ လေ့လာရင် **Response ထဲက Links တွေကနေ နောက်လုပ်ဆောင်နိုင်တဲ့ Actions ကို ရှာနိုင်ခြင်း — HATEOAS** လည်း ပါဝင်တယ်။

ကျွန်တော်တို့ Course မှာတော့ HTTP Methods၊ Resource Routes နဲ့ Status Codes ကို စနစ်တကျသုံးတဲ့ လက်တွေ့ Web API ကို အရင်တည်ဆောက်မယ်။ အပြည့်အစုံ Hypermedia System ကို အခုအဆင့်မှာ မတည်ဆောက်သေးပါဘူး။

### ၁၅။ ကျွန်တော်တို့ Project အတွက် Endpoint အစီအစဉ်

အောက်ကဇယားက Course မှာ တဖြည်းဖြည်း တည်ဆောက်မယ့် API Contract အကြမ်းပါ။

| Method   | Endpoint                      | ရည်ရွယ်ချက်                                     |
| -------- | ----------------------------- | ----------------------------------------------- |
| `POST`   | `/api/auth/register`          | ကိုယ်တိုင် Account ဖွင့်ခြင်း                   |
| `POST`   | `/api/auth/login`             | Login လုပ်ခြင်း                                 |
| `POST`   | `/api/auth/refresh`           | Token Refresh လုပ်ခြင်း                         |
| `POST`   | `/api/auth/logout`            | လက်ရှိ Session Logout                           |
| `POST`   | `/api/auth/logout-all`        | Sessions အားလုံး Logout                         |
| `GET`    | `/api/users/me`               | ကိုယ့် Profile ယူခြင်း                          |
| `PATCH`  | `/api/users/me/profile`       | ကိုယ့် Profile ပြင်ခြင်း                        |
| `GET`    | `/api/users/me/sessions`      | ကိုယ့် Sessions ယူခြင်း                         |
| `DELETE` | `/api/users/me/sessions/{id}` | ကိုယ့် Session တစ်ခု Revoke လုပ်ခြင်း           |
| `POST`   | `/api/users`                  | ခွင့်ရှိတဲ့ Admin / Staff က Account ဖန်တီးခြင်း |
| `PATCH`  | `/api/users/{id}/status`      | Account Status ပြောင်းခြင်း                     |

ဒီမှာ Session ကို `DELETE` လုပ်တာက Session ရဲ့ အသုံးပြုခွင့်ကို ရုပ်သိမ်းတာလို့ Contract သတ်မှတ်နိုင်တယ်။ Audit အတွက် Database Record ကို ဆက်ထားနိုင်တယ်။

### ၁၆။ မှားလေ့ရှိတဲ့အချက်တွေ

| မှားလေ့ရှိတာ                                              | ပြင်ဆင်သင့်ပုံ                                      |
| --------------------------------------------------------- | --------------------------------------------------- |
| Data ပြင်၊ ဖျက်တာကို `GET` သုံးခြင်း                      | သင့်တော်တဲ့ `POST`၊ `PUT`၊ `PATCH`၊ `DELETE` သုံးပါ |
| လုပ်ဆောင်ချက်အားလုံး `POST` သုံးခြင်း                     | HTTP Method ရဲ့ အဓိပ္ပါယ်နဲ့ကိုက်အောင် ရွေးပါ       |
| PUT မှာ ချန်ထားတဲ့ Field အပြုအမူ မရှင်းခြင်း              | Replacement Contract ကို သတ်မှတ်ပါ                  |
| PATCH မှာ Missing နဲ့ Null ကို မခွဲခြင်း                  | Field မပါခြင်းနဲ့ တန်ဖိုးရှင်းခြင်းကို ခွဲပါ        |
| User ID သိရင် Data ကြည့်ခွင့်ရှိတယ်လို့ ယူဆခြင်း          | API မှာ Ownership / Permission စစ်ပါ                |
| POST ကို Network Error တိုင်း အလိုအလျောက် Retry လုပ်ခြင်း | Duplicate Action ဖြစ်နိုင်တာ စဉ်းစားပါ              |

### ၁၇။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁ — Method နဲ့ Route ရွေးပါ**

အောက်ပါ လုပ်ဆောင်ချက်တွေအတွက် Endpoint တစ်ခုစီ ရေးပါ။

1. Users အားလုံးရယူခြင်း
2. User `25` ရဲ့ Profile ရယူခြင်း
3. User အသစ်ဖန်တီးခြင်း
4. User `25` ရဲ့ Display Name သာပြင်ခြင်း
5. ကိုယ့် Session `80` ကို Revoke လုပ်ခြင်း

**လေ့ကျင့်ခန်း ၂ — Idempotent ကို နားလည်ခြင်း**

ဒီ Request ကို သုံးခါပို့ရင် ဘာဖြစ်မလဲ—

```http
PUT /api/users/25/profile
Content-Type: application/json

{
  "displayName": "Aung",
  "profileUrl": null
}
```

နောက် ဒီ Action ကို သုံးခါပို့ရင် ဘာဖြစ်နိုင်လဲ—

```http
POST /api/orders
```

**လေ့ကျင့်ခန်း ၃ — မှားတဲ့ Endpoint ပြင်ပါ**

```http
GET /api/deleteUser/25
```

Method နဲ့ Route ကို ဘယ်လိုပြင်သင့်လဲ။ GET နဲ့ ဖျက်တာ ဘာကြောင့် မသင့်တော်လဲ။

**လေ့ကျင့်ခန်း ၄**

Stateless API ဖြစ်ရင် `users` နဲ့ `user_sessions` Tables တွေ Database မှာ သိမ်းလို့ရသလား။ ဘာကြောင့်လဲ။

### လေ့ကျင့်ခန်း အဖြေများ

**လေ့ကျင့်ခန်း ၁**

```http
GET /api/users
GET /api/users/25/profile
POST /api/users
PATCH /api/users/25/profile
DELETE /api/users/me/sessions/80
```

**လေ့ကျင့်ခန်း ၂**

PUT သုံးခါပို့လည်း Profile ရဲ့ ရည်ရွယ်ထားတဲ့ နောက်ဆုံးအခြေအနေက `"Aung"` နဲ့ `profileUrl: null` ဖြစ်မယ်။

Order Creation POST သုံးခါပို့ရင် Duplicate ကာကွယ်မှု မရှိပါက Orders သုံးခု ဖြစ်သွားနိုင်တယ်။

**လေ့ကျင့်ခန်း ၃**

```http
DELETE /api/users/25
```

GET က Resource ပြောင်းလဲဖို့ မရည်ရွယ်တဲ့ Method ဖြစ်ပြီး Tools တွေကလည်း အလိုအလျောက် ခေါ်နိုင်လို့ ဖျက်ခြင်းအတွက် မသုံးရပါဘူး။

**လေ့ကျင့်ခန်း ၄**

သိမ်းနိုင်တယ်။ Stateless ဆိုတာ Data မသိမ်းခြင်းမဟုတ်ဘဲ Request ကို နားလည်ဖို့ အရင် Request အစဉ်ကို အားကိုးမနေခြင်းပါ။

နောက် **“Next”** ဆိုရင် **သင်ခန်းစာ ၄ — .NET 10 Web API Project တည်ဆောက်ခြင်း** ကို စမယ်။ အဲဒီအခန်းကနေ လက်တွေ့ Project စရေးမယ်။
