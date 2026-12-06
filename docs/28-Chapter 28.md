# Chapter 28 — Request / Response Models ခွဲခြင်း

## 28.1 အခန်းမိတ်ဆက်

Chapter 27 တွင် Item ဖန်တီးခြင်းနှင့် Audit သိမ်းခြင်းကို Transaction တစ်ခုတည်းအတွင်း လုပ်ဆောင်ခဲ့သည်။

လက်ရှိ Flow တွင် အောက်ပါ Types များကို အသုံးပြုပြီးဖြစ်သည်။

```csharp
CreateDemoItemRequest
DemoItemResponse
CreateDemoItemResult
```

ယခုအခန်းတွင် ထို Types များ၏ တာဝန်ကို ခွဲခြားနားလည်ပြီး API က လက်ခံသည့် Data၊ Database မှ ရရှိသည့် Data နှင့် Client ဆီ ပြန်ပေးသည့် Data တို့ကို စနစ်တကျ ခွဲမည်။

ဤအခန်းအတွက် Database Schema နှင့် Transaction Flow ပြောင်းလဲရန် မလိုအပ်ပါ။

## 28.2 Learning Objectives

ဤအခန်းပြီးဆုံးသောအခါ—

- Request Model၊ Response Model နှင့် Database Model တို့ကို ခွဲခြားနိုင်မည်။
- DTO ၏ ရည်ရွယ်ချက်ကို ရှင်းပြနိုင်မည်။
- Database Model ကို API မှ တိုက်ရိုက်မလက်ခံသင့်သည့် အကြောင်းရင်းကို နားလည်မည်။
- Response ထဲပါမည့် Fields များကို ရွေးချယ်နိုင်မည်။
- လက်ရှိ Controller → Service → Repository Flow တွင် Model တစ်မျိုးစီ၏ နေရာကို နားလည်မည်။

## 28.3 Model ဆိုသည်မှာ ဘာလဲ

Model ဆိုသည်မှာ Data ပုံစံတစ်ခုကို ကိုယ်စားပြုသော Type ဖြစ်သည်။ သို့သော် Application ထဲရှိ Models အားလုံး၏ ရည်ရွယ်ချက်သည် တူညီခြင်းမရှိပါ။

Item တစ်ခုကို ဥပမာယူပါ။

Client က Item အသစ်ဖန်တီးရန်—

```json
{
  "name": "Notebook",
  "isEnabled": true
}
```

ဟု ပို့နိုင်သည်။

Database တွင် သိမ်းပြီးနောက် Item သည် ID ပါလာမည်။

```json
{
  "id": 21,
  "name": "Notebook",
  "isEnabled": true
}
```

Request ပို့စဉ် Client က `id` ကို ဆုံးဖြတ်ရန် မလိုပါ။ Database က ထုတ်ပေးမည်။

ဤကွာခြားချက်ကြောင့် Request နှင့် Response ကို Type တစ်ခုတည်းဖြင့် ကိုယ်စားပြုရန် မလိုအပ်ပါ။

| Model          | အဓိကတာဝန်                                                          |
| -------------- | ------------------------------------------------------------------ |
| Request Model  | Client က ပို့နိုင်သော Data ကို သတ်မှတ်ခြင်း                        |
| Database Model | Database Query Result သို့မဟုတ် Internal Data ကို ကိုယ်စားပြုခြင်း |
| Response Model | Client ဆီ ပြန်ပေးမည့် Data ကို သတ်မှတ်ခြင်း                        |
| Service Result | Use Case အောင်မြင်မှုနှင့် မအောင်မြင်မှုကို ကိုယ်စားပြုခြင်း       |

## 28.4 DTO ဆိုသည်မှာ ဘာလဲ

DTO သည် **Data Transfer Object** ၏ အတိုကောက်ဖြစ်သည်။

Application Boundary တစ်ခုကို ဖြတ်ပြီး Data ပို့ရန် သတ်မှတ်ထားသော Object ဟု နားလည်နိုင်သည်။

ဤ Project တွင်—

```csharp
CreateDemoItemRequest
```

သည် Input DTO ဖြစ်ပြီး—

```csharp
DemoItemResponse
```

သည် Output DTO ဖြစ်သည်။

DTO ဟု အမည်တပ်ရန် `Dto` Suffix ကို မဖြစ်မနေ ထည့်ရန် မလိုပါ။ `Request` နှင့် `Response` ဟူသော အမည်များကပင် ရည်ရွယ်ချက်ကို ရှင်းလင်းစေသည်။

Microsoft ၏ Controller-based Web API Tutorial တွင်လည်း API အတွက် လိုအပ်သော Model Fields များကို ရွေးချယ်ပေးရန် DTO အသုံးပြုပုံကို ဖော်ပြထားသည်။ [Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?utm_source=chatgpt.com)

## 28.5 Database Model ကို တိုက်ရိုက်မလက်ခံသင့်သည့် အကြောင်းရင်း

အနာဂတ် User Management အတွက် အောက်ပါ Internal Model ရှိသည်ဟု ယူဆပါ။

**အောက်ပါ Code သည် Concept Example သာဖြစ်သည်။ လက်ရှိ Project ထဲ ထည့်ရန် မလိုသေးပါ။**

```csharp
public sealed class User
{
    public long Id { get; set; }

    public string Username { get; set; } = "";

    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = "";

    public string Status { get; set; } = "";
}
```

ဤ Model ကို Register Endpoint က တိုက်ရိုက်လက်ခံပါက API Contract ထဲတွင် Client မထိန်းချုပ်သင့်သော Fields များ ပါလာမည်။

```csharp
public Task<IActionResult> Register(
    [FromBody] User user)
```

Client က အောက်ပါ Request ပို့နိုင်သည်။

```json
{
  "username": "someone",
  "passwordHash": "client-controlled-value",
  "role": "Admin",
  "status": "Active"
}
```

Fields ပါလာခြင်းတစ်ခုတည်းဖြင့် Privilege Escalation အလိုအလျောက် ဖြစ်သည်ဟု မဆိုလိုပါ။ သို့သော် Server က ထို Values ကို ယုံကြည်ပြီး သိမ်းပါက Security ပြဿနာ ဖြစ်နိုင်သည်။

အသုံးပြုသူပေးပို့ခွင့်ရှိသော Data ကိုသာ Input Model တွင် ထည့်ခြင်းဖြင့် ထိုအန္တရာယ်ကို လျှော့ချနိုင်သည်။

```csharp
public sealed record RegisterRequest(
    string Username,
    string Password);
```

`Role`၊ `Status` နှင့် `PasswordHash` ကို Server-side Rules အရ သတ်မှတ်မည်။

**Request DTO သည် Authorization စစ်ဆေးမှုကို အစားမထိုးပါ။** Client ထိန်းချုပ်နိုင်သော Input Surface ကို ကန့်သတ်ပေးခြင်းဖြစ်သည်။

## 28.6 လက်ရှိ Controller မှ စတင်စစ်ဆေးခြင်း

Chapter 27 မှ Create Action တွင် Request Type ကို စစ်ပါ။

```csharp
Create(
    [FromBody] CreateDemoItemRequest request,
    CancellationToken ct)
```

Controller သည် Database Model ကို တိုက်ရိုက်မလက်ခံဘဲ `CreateDemoItemRequest` ကို လက်ခံထားသည်။

Service ခေါ်သည့်နေရာမှာလည်း—

```csharp
var result =
    await itemService.CreateAsync(request, ct);
```

ဖြစ်သည်။

ထို့ကြောင့် လက်ရှိ Structure တွင် Request နှင့် Response ခွဲခြင်းကို စတင်အသုံးပြုပြီးဖြစ်သည်။ ယခုအခန်းတွင် Type အသစ်များ ထပ်ထည့်ရန်ထက် ရှိပြီးသား Types များ၏ တာဝန်ကို ရှင်းလင်းစွာ ထိန်းသိမ်းမည်။

## 28.7 Request Model ကို စစ်ဆေးခြင်း

လက်ရှိ `CreateDemoItemRequest` Definition ကို ရှာပါ။

လက်ရှိ Flow အတွက် အခြေခံ Contract သည်—

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed record CreateDemoItemRequest(
    string Name,
    bool IsEnabled = true);
```

ဖြစ်သည်။

ရှိပြီးသား Type က တူညီသော Contract ရှိနေပါက ထပ်မဖန်တီးပါနှင့်။ `IsEnabled = true` သည် Chapter 22 မှ သတ်မှတ်ခဲ့သော Default ဖြစ်ပြီး ယခုအခန်းတွင်လည်း ဆက်လက်ထိန်းသိမ်းထားသည်။

### ဘာကြောင့် `Id` မပါသနည်း

Item ID ကို Database က ထုတ်ပေးသည်။

Client ပို့လာသော ID ကို Create Operation အတွက် အသုံးပြုရန် မလိုအပ်သောကြောင့် Request တွင် မပါပါ။

### ဘာကြောင့် Audit Fields မပါသနည်း

အောက်ပါ Fields များကို Client က ဆုံးဖြတ်ရန် မလိုပါ။

```text
AuditId
AuditAction
AuditCreatedAt
```

Chapter 27 ၏ Business Rule အရ `ITEM_CREATED` ကို Service က သတ်မှတ်မည်။

### `record` သုံးခြင်း၏ ရည်ရွယ်ချက်

ဤ Type သည် Data သယ်ဆောင်ရန် အဓိကအသုံးပြုသောကြောင့် `record` ဖြင့် အတိုချုံးရေးထားသည်။

`class` ဖြင့်လည်း Request Model ရေးနိုင်သည်။ `record` သုံးထားခြင်းကြောင့် Input Validation အလိုအလျောက် ပြည့်စုံသွားခြင်း မရှိပါ။

ဥပမာ—

```json
{
  "name": "   ",
  "isEnabled": true
}
```

တွင် JSON Structure မှန်နေသော်လည်း Business အရ Valid Name မဖြစ်ပါ။

ထို့ကြောင့် Chapter 27 မှ Service Validation ကို ယခုအခန်းတွင် ဆက်ထားရမည်။

## 28.8 Response Model ကို စစ်ဆေးခြင်း

လက်ရှိ `DemoItemResponse` ကို ရှာပါ။

ဤအခန်းတွင် အသုံးပြုနေသော အနည်းဆုံး Response Contract သည်—

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed class DemoItemResponse
{
    public long Id { get; set; }

    public string Name { get; set; } = "";

    public bool IsEnabled { get; set; }
}
```

ဖြစ်သည်။

လက်ရှိ Response တွင် သတ်မှတ်ပြီးသား Additional Fields ရှိပါက ဤ Sample နှင့် တူစေရန် အလျင်အမြန် မဖျက်ပါနှင့်။ Client Contract ကို စစ်ဆေးပြီးမှ ပြောင်းလဲရမည်။

### Response တွင် ထည့်ရမည့်အချက်များ

Response Fields ကို “Database တွင် ဘာရှိသလဲ” ဟူသော မေးခွန်းတစ်ခုတည်းဖြင့် မဆုံးဖြတ်သင့်ပါ။

“ဤ Endpoint ကို အသုံးပြုသူက ဘာလိုအပ်သလဲ” ဟူသော မေးခွန်းဖြင့် ဆုံးဖြတ်ရမည်။

လက်ရှိ Create Response တွင်—

- ဖန်တီးပြီးသော Item ID
- သိမ်းထားသော Name
- Enabled State

တို့သည် Client အတွက် အသုံးဝင်သည်။

Internal Transaction State၊ Database Connection နှင့် Audit Implementation Detail တို့ကို ပြန်ပေးရန် မလိုပါ။

## 28.9 Service နှင့် Repository တို့၏ Model အသုံးပြုပုံ

လက်ရှိ Service မှ Repository ကို ခေါ်သည့် Code သည်—

```csharp
var item =
    await itemRepository.CreateAsync(
        name,
        request.IsEnabled,
        ct);
```

ဖြစ်သည်။

Repository သည် API Request Object တစ်ခုလုံးကို လက်ခံရန် မလိုအပ်ဘဲ SQL အတွက် လိုအပ်သော Values ကို ရရှိသည်။

ထို့နောက် Service က Response သို့ ပြောင်းသည်။

```csharp
var response = ToResponse(item);
```

လက်ရှိ `ToResponse` Method တွင် Internal Item မှ Public Response သို့ Mapping လုပ်ထားကြောင်း စစ်ဆေးပါ။

အဓိက Mapping သဘောတရားမှာ—

```csharp
new DemoItemResponse
{
    Id = item.Id,
    Name = item.Name,
    IsEnabled = item.IsEnabled
};
```

ဖြစ်သည်။

ဤ Code ကို လက်ရှိ `ToResponse` Method ၏ Item Type နှင့် Constructor အလိုက် ကိုက်ညီအောင် ထိန်းသိမ်းရမည်။

### Request ကို တိုက်ရိုက် Response မပြန်သင့်သည့် အကြောင်းရင်း

Service က Name ကို Trim လုပ်ထားသည်။

```csharp
var name = request.Name.Trim();
```

ထို့ကြောင့် Response သည် Client ပို့လာသော မူလ Request ထက် သိမ်းဆည်းပြီးသော Item ကို အခြေခံသင့်သည်။

Database က ထုတ်ပေးသော ID နှင့် နောက်ပိုင်းတွင် ထည့်လာနိုင်သော Defaults များကိုလည်း မှန်ကန်စွာ ပြန်ပေးနိုင်မည်။

## 28.10 Service Result နှင့် Response Model ကွာခြားချက်

လက်ရှိ Code တွင်—

```csharp
CreateDemoItemResult
```

နှင့်—

```csharp
DemoItemResponse
```

နှစ်မျိုးလုံး ရှိသည်။

၎င်းတို့၏ တာဝန် မတူပါ။

| Type                   | ဖြေရှင်းသည့်မေးခွန်း                     |
| ---------------------- | ---------------------------------------- |
| `CreateDemoItemResult` | Use Case အောင်မြင်သလား၊ Invalid ဖြစ်သလား |
| `DemoItemResponse`     | အောင်မြင်ပါက Client ကို ဘာ Data ပြန်မလဲ  |

Service မှ—

```csharp
return new CreateDemoItemResult.Success(response);
```

ဟု ပြန်ပေးသည်။

Controller က ထို Result ကို HTTP Response သို့ ပြောင်းသည်။

```csharp
CreateDemoItemResult.Success success =>
    TypedResults.Created(
        $"/api/dapper-demo/items/{success.Item.Id}",
        success.Item)
```

ဤနေရာတွင် Client ဆီသို့ Serialize လုပ်ပေးသော Object သည် `success.Item` ဖြစ်သည်။ Service Result Wrapper တစ်ခုလုံး မဟုတ်ပါ။

ထို့ကြောင့် Internal Result Structure ပြောင်းလဲခြင်းနှင့် Public JSON Contract ပြောင်းလဲခြင်းတို့ကို သီးခြားစဉ်းစားနိုင်သည်။

## 28.11 Naming နှင့် File Organization

Request နှင့် Response များကို `Contracts/DapperDemo` တွင် ဆက်ထားမည်။ Service Result နှင့် Database Model ကို `Features/DapperDemo` တွင် ဆက်ထားမည်။ ယခင်အခန်းများမှ Folder နှင့် Namespace များကို ပြောင်းရန် မလိုအပ်ပါ။

| File                       | တာဝန်                                 |
| -------------------------- | ------------------------------------- |
| `Contracts/DapperDemo/CreateDemoItemRequest.cs` | Create Input Contract                 |
| `Contracts/DapperDemo/DemoItemResponse.cs`      | Item Output Contract                  |
| `Features/DapperDemo/CreateDemoItemResult.cs`  | Service Outcome                       |
| `Features/DapperDemo/DemoItem.cs` | Repository မှ ပြန်လာသော Internal Data |

Type တစ်ခုစီကို File သီးခြားထားခြင်းသည် ရှာဖွေဖတ်ရှုရန် လွယ်စေသည်။ သို့သော် ယခုအခန်းအတွက် Projects အသစ်များ၊ Mapping Library သို့မဟုတ် Folder များစွာ ထပ်မဖန်တီးရပါ။

ရှိပြီးသား Types ကို File သီးခြားသို့ ရွှေ့ပါက မူလ Definition ကို ဖယ်ရှားပြီး Duplicate Type မဖြစ်စေရပါ။

## 28.12 Practical Exercise — Contract ကို စမ်းသပ်ခြင်း

### အဆင့် ၁ — Build လုပ်ခြင်း

သက်ဆိုင်ရာ Solution သို့မဟုတ် Project Directory မှ—

```powershell
dotnet build
```

ကို Run ပါ။

ဤအခန်းရှိ Code Samples များကို အသုံးပြုသူ၏ Repository ပေါ်တွင် တိုက်ရိုက် Build စမ်းထားခြင်း မရှိသေးပါ။

### အဆင့် ၂ — Request ပို့ခြင်း

API ကို Restart လုပ်ပြီး Scalar မှ—

```http
POST /api/dapper-demo/items
```

သို့ အောက်ပါ Body ပို့ပါ။

```json
{
  "name": "  Contract Demo  ",
  "isEnabled": true
}
```

မျှော်မှန်းထားသော Status—

```http
201 Created
```

Response ၏ အခြေခံပုံစံမှာ—

```json
{
  "id": 21,
  "name": "Contract Demo",
  "isEnabled": true
}
```

ဖြစ်သည်။ `id` သည် Database က ထုတ်ပေးသော Value ဖြစ်၍ မတူနိုင်ပါ။

ASP.NET Core ၏ ပုံမှန် System.Text.Json Web Naming Policy တွင် C# `IsEnabled` ကို JSON `isEnabled` အဖြစ် Serialize လုပ်သည်။ Custom JSON Configuration ရှိပါက Output ကွဲနိုင်သည်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/customize-properties?utm_source=chatgpt.com)

### အဆင့် ၃ — Database ကို စစ်ဆေးခြင်း

Response မှ တကယ်ရရှိသော ID ကို သုံးပြီး—

```sql
SELECT id, name, is_enabled
FROM public.dapper_demo_items
WHERE id = 21;
```

```sql
SELECT id, item_id, action
FROM public.dapper_demo_audits
WHERE item_id = 21;
```

ကို Run ပါ။

Response ခွဲထားခြင်းကြောင့် Chapter 27 ၏ Item နှင့် Audit Transaction Flow မပျက်ကြောင်း စစ်ဆေးခြင်းဖြစ်သည်။

### အဆင့် ၄ — Client ပို့လာသော ID ကို စမ်းခြင်း

```json
{
  "id": -999,
  "name": "Client ID Check",
  "isEnabled": true
}
```

Request Model တွင် `Id` မရှိပါ။

ပုံမှန် System.Text.Json Configuration တွင် Model နှင့် မကိုက်ညီသော JSON Properties ကို Ignore လုပ်သည်။ Unknown Properties ကို Reject လုပ်ရန် Configuration သတ်မှတ်ထားပါက Request ပယ်ချခံရနိုင်သည်။ [Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/deserialization?utm_source=chatgpt.com)

ပုံမှန် Configuration အောက်တွင် စစ်ဆေးရမည့်အချက်မှာ Client ပို့လာသော `-999` ကို မသုံးဘဲ Database Generated ID ကို အသုံးပြုခြင်းဖြစ်သည်။

### အဆင့် ၅ — Validation ဆက်ရှိကြောင်း စစ်ခြင်း

```json
{
  "name": "   ",
  "isEnabled": true
}
```

ပို့ပြီး လက်ရှိ Service Validation အရ—

```http
400 Bad Request
```

ရရှိကြောင်း စစ်ပါ။

Request Model ခွဲထားခြင်းသည် Business Validation ကို အစားမထိုးကြောင်း ဤစမ်းသပ်မှုက ပြသည်။

## 28.13 Design Decisions

### Manual Mapping ကို အသုံးပြုခြင်း

လက်ရှိ Fields အနည်းငယ်အတွက်—

```csharp
new DemoItemResponse
{
    Id = item.Id,
    Name = item.Name,
    IsEnabled = item.IsEnabled
};
```

ကဲ့သို့ Manual Mapping သည် ဖတ်ရလွယ်ပြီး Response ထဲပါဝင်မည့် Data ကို တိတိကျကျ မြင်နိုင်သည်။

ယခုအဆင့်တွင် Mapping Library ထပ်ထည့်ရန် မလိုအပ်သေးပါ။

### Service က Request DTO လက်ခံခြင်း

လက်ရှိ Feature-based Structure တွင် Service က `CreateDemoItemRequest` ကို တိုက်ရိုက်လက်ခံထားခြင်းသည် ရိုးရှင်းသော ရွေးချယ်မှုဖြစ်သည်။

Transport Layer များစွာမှ တူညီသော Use Case ကို အသုံးပြုလာပါက Application Command သီးခြားခွဲရန် စဉ်းစားနိုင်သည်။ ယခုအခန်းတွင် ထို Abstraction ကို မထည့်သေးပါ။

### Public Contract ကို သတိထားပြောင်းလဲခြင်း

Database Column အသစ်ထည့်ခြင်းကြောင့် Response Field အသစ် အလိုအလျောက်ထည့်ရန် မလိုပါ။

Response Property အမည်၊ Data Type သို့မဟုတ် Required Field ပြောင်းလဲပါက လက်ရှိ Clients အပေါ် သက်ရောက်မှုကို စစ်ဆေးရမည်။

## 28.14 Best Practices နှင့် Common Mistakes

| လုပ်ဆောင်ချက်                                           | အကြောင်းရင်း                                                |
| ------------------------------------------------------- | ----------------------------------------------------------- |
| Client ပေးခွင့်ရှိသော Fields ကိုသာ Request တွင် ထည့်ပါ  | မရည်ရွယ်သော Input ကို ကန့်သတ်ရန်                            |
| Client လိုအပ်သော Fields ကိုသာ Response တွင် ထည့်ပါ      | Data Exposure နှင့် Payload ကို ထိန်းချုပ်ရန်               |
| Response ကို သိမ်းဆည်းပြီးသော Data မှ Map လုပ်ပါ        | Generated နှင့် Normalized Values မှန်ကန်ရန်                |
| DTO နှင့် Validation ကို သီးခြားစဉ်းစားပါ               | Type Shape မှန်ရုံဖြင့် Business Data Valid မဖြစ်သောကြောင့် |
| Database Model ကို Public Contract အဖြစ် မမှီခိုပါနှင့် | Internal Changes နှင့် Client Contract ခွဲထားရန်            |

အထူးသတိထားရမည့် အမှားများမှာ—

- Request နှင့် Response နှစ်မျိုးလုံးအတွက် အကြောင်းမဲ့ Model တစ်ခုတည်း အသုံးပြုခြင်း
- `PasswordHash`၊ Internal Token Hash စသော Fields ပါသော Model ကို တိုက်ရိုက်ပြန်ပေးခြင်း
- Client ပို့လာသော `Role` သို့မဟုတ် `Status` ကို Authorization မစစ်ဘဲ ယုံကြည်ခြင်း
- `record` သို့မဟုတ် Non-nullable Property ကြောင့် Validation ပြည့်စုံပြီဟု ယူဆခြင်း
- File ခွဲရာတွင် Type Definition နှစ်ခု ကျန်နေခြင်း

## 28.15 လေ့ကျင့်ခန်းများ

### လေ့ကျင့်ခန်း ၁ — Type တစ်မျိုးစီ၏ တာဝန်

လက်ရှိ Project မှ အောက်ပါ Types များကို ရှာပြီး တာဝန်တစ်ကြောင်းစီ ရေးပါ။

```text
CreateDemoItemRequest
DemoItemResponse
CreateDemoItemResult
Repository မှ ပြန်ပေးသော Item Type
```

### လေ့ကျင့်ခန်း ၂ — Contract Review

အောက်ပါ မေးခွန်းများကို ဖြေပါ။

1. Create Request တွင် `Id` ဘာကြောင့် မလိုသနည်း။
2. Audit Action ကို Client က ဘာကြောင့် မဆုံးဖြတ်သင့်သနည်း။
3. Response ကို Request မှ တိုက်ရိုက်မတည်ဆောက်ဘဲ Saved Item မှ ဘာကြောင့် တည်ဆောက်သနည်း။
4. Request DTO ရှိလျှင် Authorization လိုအပ်သေးသလား။
5. Database Column အသစ်တစ်ခုကို API Response တွင် အမြဲထည့်ရမလား။

### လေ့ကျင့်ခန်း ၃ — Validation Boundary

`Name` အတွက် အောက်ပါ Inputs ကို စမ်းပါ။

- ပုံမှန်စာသား
- ရှေ့နောက် Space ပါသောစာသား
- Space သာပါသောစာသား
- စာလုံး ၁၀၀ ကျော်သောစာသား

Input တစ်ခုစီအတွက် Status Code နှင့် Database Result ကို မှတ်တမ်းတင်ပါ။

## 28.16 Chapter Summary

Request Model သည် Client ပို့နိုင်သော Data ကို သတ်မှတ်သည်။ Response Model သည် Client ရရှိမည့် Data ကို သတ်မှတ်သည်။ Database Model နှင့် Service Result တို့သည် Application အတွင်း သီးခြားတာဝန်များ ထမ်းဆောင်သည်။

လက်ရှိ DemoItem Flow တွင် ထို Types များကို ခွဲခြားထားခြင်းဖြင့် API Contract ကို ထိန်းချုပ်နိုင်ပြီး Chapter 27 ၏ Transaction Behavior ကို ဆက်လက်ထိန်းသိမ်းနိုင်သည်။

နောက်အခန်းတွင် **Chapter 29 — FluentValidation နဲ့ Input Validation** ကို ဆက်လက်လေ့လာမည်။

## 28.17 References

- [Microsoft Learn — Controller-based Web API and DTOs](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api)
- [Microsoft Learn — System.Text.Json Property Naming](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/customize-properties)
- [Microsoft Learn — JSON Deserialization](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/deserialization)
