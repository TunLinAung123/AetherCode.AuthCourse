## သင်ခန်းစာ ၂ — HTTP Request / Response၊ Headers၊ Body နဲ့ Status Codes

အရင်အခန်းမှာ Client က API Server ဆီ Request ပို့ပြီး Server က Response ပြန်ပို့တာကို သိခဲ့ပြီ။

ဒီအခန်းမှာ **အဲဒီ Request နဲ့ Response ထဲမှာ ဘာတွေပါလဲ၊ Server က ဘယ်လိုနားလည်လဲ၊ ရလဒ်ကို Client က ဘယ်လိုသိလဲ** ဆိုတာ သင်မယ်။

### ၁။ HTTP ဆိုတာဘာလဲ

**HTTP — Hypertext Transfer Protocol ဆိုတာ Client နဲ့ Server ဆက်သွယ်တဲ့အခါ လိုက်နာကြတဲ့ စည်းမျဉ်းပါ။**

ဥပမာ Client က—

> ဒီ User ရဲ့ Profile ကို ယူချင်တယ်။

ဆိုတာကို Server နားလည်နိုင်အောင် သတ်မှတ်ထားတဲ့ Method၊ Address၊ Headers နဲ့ Data တွေ အသုံးပြုပြီး ပို့တယ်။

Server ကလည်း—

> အောင်မြင်တယ်။ ဒီမှာ Profile Data ပါ။

ဆိုတာကို Status Code၊ Headers နဲ့ Body အသုံးပြုပြီး ပြန်ပို့တယ်။

**HTTPS** က HTTP ဆက်သွယ်မှုကို TLS နဲ့ ကာကွယ်ထားတဲ့ ပုံစံပါ။ Login Password နဲ့ Token တွေ ပို့တဲ့အခါ HTTPS သုံးရမယ်။ ဒါပေမယ့် HTTPS သုံးထားရုံနဲ့ User ရဲ့ Permission ကို စစ်ပေးတာ မဟုတ်ပါဘူး။ Permission ကို API က သီးခြားစစ်ရတယ်။

### ၂။ HTTP Request တစ်ခုမှာ ဘာတွေပါလဲ

Request တစ်ခုကို အဓိက အစိတ်အပိုင်းလေးခုနဲ့ နားလည်နိုင်တယ်။

| အစိတ်အပိုင်း | ရည်ရွယ်ချက်                   | ဥပမာ                                    |
| ------------ | ----------------------------- | --------------------------------------- |
| Method       | ဘာလုပ်ချင်သလဲ                 | `POST`                                  |
| URL          | ဘယ်နေရာကို ခေါ်သလဲ            | `https://localhost:7100/api/auth/login` |
| Headers      | Request နဲ့ဆိုင်တဲ့ အချက်အလက် | `Content-Type: application/json`        |
| Body         | ပေးပို့ချင်တဲ့ Data           | Phone number နဲ့ Password               |

Login Request ကို ကြည့်မယ်။ အောက်ကပုံစံက HTTP/1.1 စာသားပုံစံနဲ့ အဓိကအချက်တွေကို ပြထားတာပါ။ Tool က ထည့်ပေးတဲ့ အခြား Headers တွေလည်း ရှိနိုင်ပါတယ်။

```http
POST /api/auth/login HTTP/1.1
Host: localhost:7100
Content-Type: application/json
Accept: application/json

{
  "phoneNumber": "09123456789",
  "password": "ExamplePassword123!"
}
```

**Headers နဲ့ Body ကြားမှာ စာကြောင်းအလွတ်တစ်ကြောင်း ရှိတာကို သတိထားပါ။**

ဒီ Request ရဲ့ အဓိပ္ပါယ်က—

> `/api/auth/login` ကို `POST` နဲ့ခေါ်မယ်။ ပို့ထားတဲ့ Body က JSON ဖြစ်တယ်။ Response ကိုလည်း JSON နဲ့ ရချင်တယ်။

### ၃။ URL ကို ခွဲကြည့်ခြင်း

ဒီ URL ကို ကြည့်မယ်—

```text
https://localhost:7100/api/users/15?includeSessions=true
```

| အပိုင်း      | တန်ဖိုး                | အဓိပ္ပါယ်                                |
| ------------ | ---------------------- | ---------------------------------------- |
| Scheme       | `https`                | HTTPS နဲ့ ဆက်သွယ်မယ်                     |
| Host         | `localhost`            | Request ပို့နေတဲ့ စက်ကိုယ်တိုင်          |
| Port         | `7100`                 | ချိတ်ဆက်မယ့် Port                        |
| Path         | `/api/users/15`        | ခေါ်မယ့် Resource / Endpoint လမ်းကြောင်း |
| Query String | `includeSessions=true` | ထပ်ဖြည့်ထားတဲ့ Request အချက်အလက်         |

ဒီမှာ `15` ကို User ID အဖြစ် အသုံးပြုနိုင်တယ်။ `includeSessions=true` က Session Data ကိုပါ ထည့်ပေးဖို့ တောင်းဆိုတဲ့ Parameter ဖြစ်နိုင်တယ်။ တကယ်ဘာလုပ်ပေးမလဲဆိုတာ API က သတ်မှတ်ထားတဲ့အပေါ် မူတည်ပါတယ်။

**အရေးကြီးတာက `localhost` ဆိုတာ Request ပို့နေတဲ့ စက်ကို ဆိုလိုတာပါ။**

Laptop Browser ကနေ ခေါ်ရင် Laptop ကို ရည်ညွှန်းတယ်။ ဖုန်းကနေ ခေါ်ရင် ဖုန်းကိုယ်တိုင်ကို ရည်ညွှန်းတယ်။ ဖုန်းက Laptop API ကို ခေါ်ချင်ရင် Laptop ရဲ့ သင့်တော်တဲ့ Network Address ကို အသုံးပြုရမယ်။

### ၄။ HTTP Method ဆိုတာဘာလဲ

Method က **ဒီ Endpoint မှာ ဘယ်လိုလုပ်ဆောင်ချက်ကို တောင်းဆိုနေလဲ** ဆိုတာ ဖော်ပြတယ်။

| Method   | ပုံမှန်အသုံးပြုပုံ                              | ဥပမာ                     |
| -------- | ----------------------------------------------- | ------------------------ |
| `GET`    | Data ယူခြင်း                                    | User Profile ယူခြင်း     |
| `POST`   | အသစ်ဖန်တီးခြင်း သို့မဟုတ် Action တစ်ခုလုပ်ခြင်း | Register၊ Login          |
| `PUT`    | Resource ကို အပြည့်အဝ အစားထိုးခြင်း             | Profile တစ်ခုလုံး Update |
| `PATCH`  | Resource ရဲ့ အချို့အချက်တွေ ပြင်ခြင်း           | Display name သာပြင်ခြင်း |
| `DELETE` | Resource ဖျက်ခြင်း                              | Session ဖျက်ခြင်း        |

Login က Database Record အသစ်ဖန်တီးရုံ သီးသန့်မဟုတ်ပေမယ့် `POST` အသုံးပြုနိုင်တယ်။ **`POST` ကို Create အတွက်ပဲ သုံးရတာ မဟုတ်ပါဘူး။**

Method နဲ့ Path နှစ်ခုတွဲပြီး Endpoint ကို သတ်မှတ်တယ်—

```http
GET /api/users
```

```http
POST /api/users
```

Path တူပေမယ့် တစ်ခုက Users ယူဖို့၊ တစ်ခုက User အသစ်ဖန်တီးဖို့ ဖြစ်နိုင်တယ်။ Method တွေရဲ့ အသေးစိတ်စည်းမျဉ်းကို နောက် REST အခန်းမှာ ဆက်သင်မယ်။

### ၅။ Headers ဆိုတာဘာလဲ

**Headers က Request သို့မဟုတ် Response ကို ဘယ်လိုကိုင်တွယ်ရမလဲ သိစေတဲ့ အချက်အလက်တွေပါ။**

User ရိုက်ထားတဲ့ Data အဓိကက Body ထဲမှာ ရှိတတ်တယ်။ Headers ထဲမှာတော့ Data Format၊ Authentication နဲ့ အခြားဆက်သွယ်မှုဆိုင်ရာ အချက်အလက်တွေ ပါတတ်တယ်။

#### `Content-Type`

```http
Content-Type: application/json
```

အဓိပ္ပါယ်က—

> ဒီ Message ရဲ့ Body ကို JSON အဖြစ် ဖတ်ပါ။

Request မှာပါရင် Request Body ရဲ့ Format ကို ဆိုလိုတယ်။ Response မှာပါရင် Response Body ရဲ့ Format ကို ဆိုလိုတယ်။

#### `Accept`

```http
Accept: application/json
```

အဓိပ္ပါယ်က—

> Client က JSON Response ကို လက်ခံချင်တယ်။

**`Content-Type` က ကိုယ်ပို့ထားတဲ့ Body ရဲ့ Format၊ `Accept` က ကိုယ်လက်ခံချင်တဲ့ Response Format ပါ။** Server က တကယ်ဘာပြန်ပေးနိုင်မလဲဆိုတာလည်း ထည့်စဉ်းစားရပါတယ်။

#### `Authorization`

```http
Authorization: Bearer <access-token>
```

Protected API ကို ခေါ်တဲ့အခါ Access Token ပို့တဲ့ Header ပါ။

`Bearer` က Token ကို အသုံးပြုတဲ့ Authentication ပုံစံကို ဖော်ပြတယ်။ `<access-token>` နေရာမှာ Login က ရလာတဲ့ တကယ့် Token ထည့်မယ်။

**Header ထဲမှာ Token ပါရုံနဲ့ Login အောင်မြင်တယ်လို့ မဆိုနိုင်ပါဘူး။** API က Token မှန်မမှန်၊ သက်တမ်းကုန်မကုန်နဲ့ သတ်မှတ်ထားတဲ့ Validation တွေ စစ်ရမယ်။

### ၆။ Body ဆိုတာဘာလဲ

**Body က Request နဲ့ ပို့ချင်တဲ့ Data သို့မဟုတ် Response နဲ့ ပြန်ပေးချင်တဲ့ Data ပါ။**

Login Request Body—

```json
{
  "phoneNumber": "09123456789",
  "password": "ExamplePassword123!"
}
```

Profile Update Request Body—

```json
{
  "displayName": "Tun Lin Aung"
}
```

**Request တိုင်းမှာ Body မလိုပါဘူး။**

ဥပမာ Profile ယူတဲ့ Request—

```http
GET /api/users/me HTTP/1.1
Host: localhost:7100
Authorization: Bearer <access-token>
Accept: application/json
```

ဒီ Request မှာ Body မပါဘူး။ ဘယ် User ရဲ့ Profile ယူမလဲဆိုတာ API က Token ထဲက User Identity ကို အသုံးပြုပြီး သိနိုင်တယ်။

ကျွန်တော်တို့ API မှာ `GET` Request ရဲ့ Parameters တွေကို Path နဲ့ Query String မှာ ထည့်မယ်။ `GET` Body ကို အားကိုးပြီး မတည်ဆောက်ပါဘူး။

### ၇။ JSON အခြေခံ

**JSON — JavaScript Object Notation ဆိုတာ Data ကို စာသားနဲ့ ဖော်ပြတဲ့ Format ပါ။** JavaScript အတွက် သီးသန့်မဟုတ်ပါဘူး။ C#၊ Dart နဲ့ အခြား Language တွေလည်း အသုံးပြုနိုင်တယ်။

```json
{
  "id": 15,
  "displayName": "Tun Lin Aung",
  "isActive": true,
  "profileUrl": null,
  "roles": ["User"]
}
```

ဒီမှာ—

| Data Type | ဥပမာ             |
| --------- | ---------------- |
| Number    | `15`             |
| String    | `"Tun Lin Aung"` |
| Boolean   | `true`           |
| Null      | `null`           |
| Array     | `["User"]`       |
| Object    | `{ ... }`        |

JSON ရေးတဲ့အခါ Property Name နဲ့ String ကို **double quotes** သုံးရတယ်။

မမှန်တဲ့ JSON—

```text
{
  phoneNumber: '09123456789',
}
```

မှန်တဲ့ JSON—

```json
{
  "phoneNumber": "09123456789"
}
```

ပထမဥပမာမှာ Property Name ကို Quotes မထည့်ထားဘူး၊ String မှာ Single Quotes သုံးထားတယ်၊ နောက်ဆုံးမှာ မလိုတဲ့ Comma ပါနေတယ်။

### ၈။ HTTP Response တစ်ခုမှာ ဘာတွေပါလဲ

Response မှာ အဓိက သုံးခုရှိတယ်—

1. **Status Code** — Request ရဲ့ ရလဒ်
2. **Headers** — Response ဆိုင်ရာ အချက်အလက်
3. **Body** — ပြန်ပေးတဲ့ Data

Profile ယူတာ အောင်မြင်တဲ့ Response—

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 15,
  "displayName": "Tun Lin Aung",
  "role": "User"
}
```

ဒီမှာ—

- `200` က Request အောင်မြင်တာကို ဖော်ပြတယ်။
- `Content-Type` က Body ကို JSON အဖြစ် ဖတ်ဖို့ ပြောတယ်။
- Body က Profile Data ဖြစ်တယ်။

**Response တိုင်းမှာ Body မပါနိုင်ပါဘူး။** ဥပမာ `204 No Content` မှာ Response Body မပါရပါဘူး။

### ၉။ Status Code အုပ်စုများ

Status Code တွေကို ပထမဂဏန်းအလိုက် အုပ်စုခွဲနိုင်တယ်။

| အုပ်စု | အဓိပ္ပါယ်                                             |
| ------ | ----------------------------------------------------- |
| `1xx`  | ဆက်သွယ်မှုဆိုင်ရာ အချက်အလက်                           |
| `2xx`  | Request အောင်မြင်                                     |
| `3xx`  | Redirect သို့မဟုတ် Cache ဆိုင်ရာ အခြေအနေ              |
| `4xx`  | Request၊ Identity၊ Permission စတာတွေနဲ့ဆိုင်တဲ့ ပြဿနာ |
| `5xx`  | Server ဘက်က Request ကို မပြီးမြောက်နိုင်တဲ့ ပြဿနာ     |

ကျွန်တော်တို့ API မှာ အများဆုံးတွေ့မယ့် Codes တွေကို ကြည့်မယ်။

#### `200 OK`

Request အောင်မြင်ပြီး Result ပြန်ပေးတဲ့အခါ သုံးတယ်။

```http
GET /api/users/me
```

Profile ရှာတွေ့ပြီး ပြန်ပေးနိုင်ရင် `200`။

#### `201 Created`

Resource အသစ်ဖန်တီးနိုင်တဲ့အခါ သုံးတယ်။

```http
POST /api/users
```

User အသစ်ဖန်တီးနိုင်ရင် `201`။ Resource အသစ်ကို ဘယ် URL ကနေ ယူနိုင်လဲ ဖော်ပြဖို့ `Location` Header လည်း ထည့်နိုင်တယ်။

```http
HTTP/1.1 201 Created
Location: /api/users/15
Content-Type: application/json

{
  "id": 15,
  "displayName": "Demo User"
}
```

#### `204 No Content`

အလုပ်အောင်မြင်ပေမယ့် Body ပြန်ပေးစရာ မရှိတဲ့အခါ သုံးတယ်။ ဥပမာ ကျွန်တော်တို့ Logout Endpoint မှာ ဒီ Code ကို ရွေးသုံးနိုင်တယ်။

```http
HTTP/1.1 204 No Content
```

Client က ဒီ Response ကို JSON အဖြစ် ဖတ်ဖို့ မကြိုးစားသင့်ပါဘူး။ Body မရှိလို့ပါ။

#### `400 Bad Request`

Request Format သို့မဟုတ် Input မမှန်တဲ့အခါ သုံးနိုင်တယ်။

ဥပမာ—

```json
{
  "phoneNumber": "",
  "password": ""
}
```

လိုအပ်တဲ့ Input မပါရင် `400` ပြန်နိုင်တယ်။

#### `401 Unauthorized`

နာမည်မှာ “Unauthorized” လို့ပါပေမယ့် **Authentication နဲ့ဆိုင်တဲ့ အခြေအနေ** လို့ အရင်မှတ်ထားပါ။

ဥပမာ—

- Protected Endpoint ကို Token မပါဘဲ ခေါ်တယ်။
- Token မမှန်ဘူး။
- Token သက်တမ်းကုန်ပြီ။
- ကျွန်တော်တို့ Login API မှာ Credentials မမှန်ဘူး။

Bearer Authentication လိုအပ်တဲ့ Endpoint က `401` ပြန်တဲ့အခါ ဒီလို Header ပါနိုင်တယ်—

```http
WWW-Authenticate: Bearer
```

#### `403 Forbidden`

**Request ပို့သူကို သိတယ်၊ ဒါပေမယ့် ဒီလုပ်ဆောင်ချက်အတွက် ခွင့်မရှိဘူး။**

ဥပမာ User ရဲ့ Token က မှန်တယ်။ ဒါပေမယ့် Admin-only Endpoint ကို ခေါ်တယ်။

> `401` → Authentication မအောင်မြင်။  
> `403` → Authentication အောင်မြင်ပေမယ့် Permission မရှိ။

#### `404 Not Found`

ခေါ်တဲ့ Endpoint သို့မဟုတ် တောင်းထားတဲ့ Resource မရှိတဲ့အခါ သုံးတယ်။

```http
GET /api/users/99999
```

User `99999` မရှိရင် `404` ပြန်နိုင်တယ်။

#### `405 Method Not Allowed`

Path ရှိပေမယ့် ခေါ်တဲ့ Method ကို လက်မခံတဲ့အခါ သုံးတယ်။

ဥပမာ Login Endpoint က `POST` ပဲလက်ခံတယ်၊ Client က `GET` နဲ့ ခေါ်လိုက်တယ်။

#### `409 Conflict`

Request က လက်ရှိ Resource အခြေအနေနဲ့ ပဋိပက္ခဖြစ်တဲ့အခါ သုံးနိုင်တယ်။

ဥပမာ ကျွန်တော်တို့ Account Creation API မှာ အသုံးပြုပြီးသား Phone Number နဲ့ Account ထပ်ဖန်တီးတဲ့အခါ `409` သတ်မှတ်နိုင်တယ်။

#### `415 Unsupported Media Type`

ပို့ထားတဲ့ Body Format ကို Endpoint က မလက်ခံတဲ့အခါ သုံးတယ်။

ဥပမာ JSON လက်ခံတဲ့ Endpoint ကို မသင့်တော်တဲ့ `Content-Type` နဲ့ ပို့လိုက်တယ်။

#### `429 Too Many Requests`

သတ်မှတ်ထားတဲ့ အချိန်အတွင်း Request အရေအတွက် ကျော်သွားတဲ့အခါ သုံးတယ်။ Login Rate Limiting အခန်းမှာ ပြန်တွေ့မယ်။

#### `500 Internal Server Error`

Server ဘက်မှာ မမျှော်လင့်ထားတဲ့ Error ဖြစ်ပြီး Request မပြီးမြောက်နိုင်တဲ့အခါ သုံးတယ်။

Client ဆီ Database Password၊ Connection String၊ Stack Trace စတဲ့ အသေးစိတ်တွေ မပြန်ပို့သင့်ပါဘူး။ အသေးစိတ်ကို Server Log မှာ မှတ်တမ်းတင်မယ်။

### ၁၀။ Login နဲ့ Profile Flow ကို တွဲကြည့်မယ်

**ပထမ — Login Request ပို့မယ်**

```http
POST /api/auth/login HTTP/1.1
Host: localhost:7100
Content-Type: application/json
Accept: application/json

{
  "phoneNumber": "09123456789",
  "password": "ExamplePassword123!"
}
```

အောင်မြင်တဲ့ Response က ဒီလိုဖြစ်နိုင်တယ်—

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "accessToken": "<issued-access-token>",
  "expiresIn": 900,
  "user": {
    "id": 15,
    "displayName": "Demo User",
    "role": "User"
  }
}
```

ဒီ Response Structure ကို ကျွန်တော်တို့ API က သတ်မှတ်တာပါ။ HTTP က `accessToken` ဆိုတဲ့ Property ထည့်ရမယ်လို့ မသတ်မှတ်ထားပါဘူး။

`expiresIn: 900` ကို ဒီဥပမာမှာ **သက်တမ်း ၉၀၀ စက္ကန့် — ၁၅ မိနစ်** လို့ သတ်မှတ်ထားတယ်။

**ဒုတိယ — Token နဲ့ Profile Request ပို့မယ်**

```http
GET /api/users/me HTTP/1.1
Host: localhost:7100
Authorization: Bearer <issued-access-token>
Accept: application/json
```

Token မှန်ပြီး Profile ပြန်ပေးနိုင်ရင်—

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 15,
  "displayName": "Demo User",
  "role": "User"
}
```

Token သက်တမ်းကုန်သွားရင် ပုံမှန်အားဖြင့် `401` ပြန်မယ်။ Refresh Token သုံးပြီး ဘယ်လိုဆက်လုပ်မလဲဆိုတာ နောက်အခန်းမှာ သင်မယ်။

**Password ကို Protected Request တိုင်း ပြန်ပို့တာမဟုတ်ဘဲ Login က ရထားတဲ့ Token ကို ပို့တာပါ။**

### ၁၁။ Request Data ကို ဘယ်နေရာမှာ ထည့်မလဲ

| နေရာ         | သင့်တော်တဲ့ Data                     | ဥပမာ                        |
| ------------ | ------------------------------------ | --------------------------- |
| Path         | Resource ကို ခွဲခြားတဲ့ ID           | `/api/users/15`             |
| Query String | Search၊ Filter၊ Pagination           | `?page=2&pageSize=20`       |
| Headers      | Authentication၊ Message Format       | `Authorization: Bearer ...` |
| Body         | ဖန်တီး၊ ပြင်ဆင်၊ Login လုပ်ဖို့ Data | Phone number၊ Password      |

**Password နဲ့ Token ကို URL Query String ထဲ မထည့်ပါနဲ့။** URL တွေက Browser History၊ Server Logs စတဲ့ နေရာတွေမှာ မှတ်တမ်းတင်ခံရနိုင်ပါတယ်။

ကျွန်တော်တို့ Project မှာ—

- Login Credentials → Request Body
- Access Token → `Authorization` Header
- User ID → Path
- Pagination → Query String

ပုံစံနဲ့ အသုံးပြုမယ်။

### ၁၂။ Status Code နဲ့ Body ကို တွဲစစ်ရမယ်

ဒီ Response ကို ကြည့်ပါ—

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "success": false,
  "message": "Invalid password"
}
```

HTTP အရတော့ `200` ဆိုလို့ အောင်မြင်တယ်။ Body မှာတော့ မအောင်မြင်ဘူးလို့ ပြောနေတယ်။

ကျွန်တော်တို့ API မှာ **အခြေအနေနဲ့ကိုက်တဲ့ Status Code ကို ပြန်ပေးမယ်။** Login Credentials မမှန်ရင် ဒီလို ပြန်နိုင်တယ်—

```http
HTTP/1.1 401 Unauthorized
Content-Type: application/json

{
  "message": "Invalid phone number or password."
}
```

ဒီ Error Body က သဘောတရားနားလည်ဖို့ ရိုးရိုးဥပမာပါ။ Error Handling အခန်းမှာ Error Response Format ကို စနစ်တကျ သတ်မှတ်မယ်။

### ၁၃။ Response မရတာနဲ့ Error Response ရတာ ကွာတယ်

**API က `400`၊ `401`၊ `500` ပြန်တာက Response ရထားတာပါ။**

ဒါပေမယ့်—

- Internet မရှိခြင်း
- Server ကို ချိတ်ဆက်မရခြင်း
- HTTPS Certificate ပြဿနာ
- Timeout ဖြစ်ခြင်း

တို့မှာ API ရဲ့ HTTP Response ကို လုံးဝမရနိုင်ပါဘူး။

ဒါကြောင့် Client မှာ—

1. **ရလာတဲ့ HTTP Response ရဲ့ Error**
2. **Response မရတဲ့ Connection Error**

နှစ်မျိုးကို ခွဲကိုင်တွယ်ရမယ်။

### ၁၄။ လေ့ကျင့်ခန်း

**လေ့ကျင့်ခန်း ၁ — Request ကို ဖတ်ကြည့်ပါ**

```http
PATCH /api/users/me HTTP/1.1
Host: localhost:7100
Authorization: Bearer <access-token>
Content-Type: application/json
Accept: application/json

{
  "displayName": "Tun Lin Aung"
}
```

အောက်ပါမေးခွန်းတွေ ဖြေကြည့်ပါ—

1. Method က ဘာလဲ။
2. Path က ဘာလဲ။
3. Authentication အချက်အလက်က ဘယ်နေရာမှာ ပါလဲ။
4. Request Body ရဲ့ Format က ဘာလဲ။
5. ဘာ Data ကို ပြင်ချင်တာလဲ။

**လေ့ကျင့်ခန်း ၂ — Status Code ရွေးပါ**

ကျွန်တော်တို့ Course မှာ သတ်မှတ်ထားတဲ့ပုံစံအရ—

| အခြေအနေ                               | သင့်အဖြေ |
| ------------------------------------- | -------- |
| Profile ကို အောင်မြင်စွာ ရယူနိုင်တယ်  | ?        |
| User အသစ် ဖန်တီးနိုင်တယ်              | ?        |
| Protected API ကို Token မပါဘဲ ခေါ်တယ် | ?        |
| User Token နဲ့ Admin-only API ခေါ်တယ် | ?        |
| တောင်းထားတဲ့ User မရှိဘူး             | ?        |
| Rate Limit ကျော်သွားတယ်               | ?        |

**လေ့ကျင့်ခန်း ၃**

ဒီ Header နှစ်ခုရဲ့ ကွာခြားချက်ကို ကိုယ့်စကားနဲ့ ရှင်းပြပါ—

```http
Content-Type: application/json
Accept: application/json
```

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**လေ့ကျင့်ခန်း ၁**

1. `PATCH`
2. `/api/users/me`
3. `Authorization` Header
4. JSON
5. `displayName`

**လေ့ကျင့်ခန်း ၂**

| အခြေအနေ                  | Status Code |
| ------------------------ | ----------- |
| Profile ရယူနိုင်တယ်      | `200`       |
| User ဖန်တီးနိုင်တယ်      | `201`       |
| Token မပါဘူး             | `401`       |
| Admin Permission မရှိဘူး | `403`       |
| User မရှိဘူး             | `404`       |
| Rate Limit ကျော်တယ်      | `429`       |

**လေ့ကျင့်ခန်း ၃**

`Content-Type` က ပို့ထားတဲ့ Body ရဲ့ Format ကို ဖော်ပြတယ်။ `Accept` က Client လက်ခံချင်တဲ့ Response Format ကို ဖော်ပြတယ်။

</details>

နောက် **“Next”** ဆိုရင် **သင်ခန်းစာ ၃ — REST API၊ Endpoint နဲ့ HTTP Methods** ကို ဆက်သင်မယ်။
