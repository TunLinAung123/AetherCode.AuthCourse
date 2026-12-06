# Chapter 29 — FluentValidation နဲ့ Input Validation

## 29.1 အခန်းမိတ်ဆက်

Chapter 28 တွင် API က လက်ခံမည့် Request Model နှင့် Client ဆီ ပြန်ပေးမည့် Response Model တို့ကို ခွဲခြားလေ့လာခဲ့သည်။

Request Model သည် Client ပို့နိုင်သော Data ပုံစံကို သတ်မှတ်ပေးသည်။ သို့သော် ပို့လာသော Data သည် လုပ်ငန်းစည်းမျဉ်းများနှင့် ကိုက်ညီကြောင်းကိုလည်း စစ်ဆေးရန် လိုအပ်သည်။

ဥပမာ အောက်ပါ Request သည် JSON ပုံစံအရ မှန်ကန်သည်။

```json
{
  "name": "   ",
  "isEnabled": true
}
```

သို့သော် Space သာပါဝင်သော `name` ကို Item Name အဖြစ် လက်ခံရန် မသင့်ပါ။

ယခင်အခန်းများတွင် ထိုစစ်ဆေးမှုများကို Service အတွင်း `if` Statements ဖြင့် ရေးသားခဲ့သည်။ ယခုအခန်းတွင် **FluentValidation** ကို အသုံးပြုပြီး Validation Rules များကို သီးခြား Class တစ်ခုတွင် စုစည်းရေးသားမည်။

ဤအခန်း၌ Validator ကို တည်ဆောက်ပြီး သီးခြားစမ်းသပ်မည်။ API Request Flow ထဲသို့ ချိတ်ဆက်ခြင်းကို Chapter 30 တွင် ဆက်လက်လုပ်ဆောင်မည်။

## 29.2 Learning Objectives

ဤအခန်းပြီးဆုံးသောအခါ—

- Input Validation ၏ ရည်ရွယ်ချက်ကို ရှင်းပြနိုင်မည်။
- FluentValidation Package ကို ထည့်သွင်းနိုင်မည်။
- `AbstractValidator<T>` ဖြင့် Validator ရေးသားနိုင်မည်။
- `RuleFor`၊ `NotEmpty`၊ `Must` နှင့် `WithMessage` တို့ကို အသုံးပြုနိုင်မည်။
- Validation Result မှ Error Details များကို ဖတ်ရှုနိုင်မည်။
- Validation နှင့် Data Normalization တို့ကို ခွဲခြားနားလည်မည်။

## 29.3 Input Validation ဆိုသည်မှာ ဘာလဲ

Input Validation ဆိုသည်မှာ Application က လက်ခံရရှိသော Data ကို သတ်မှတ်ထားသော စည်းမျဉ်းများနှင့် ကိုက်ညီမှုရှိမရှိ စစ်ဆေးခြင်းဖြစ်သည်။

ဥပမာ—

| Input        | စစ်ဆေးရမည့်အချက်                                      |
| ------------ | ----------------------------------------------------- |
| Item Name    | အလွတ်မဖြစ်ရ၊ သတ်မှတ်ထားသော Length မကျော်ရ             |
| Phone Number | လက်ခံထားသော Format နှင့် ကိုက်ညီရ                     |
| Password     | သတ်မှတ်ထားသော Password Rules နှင့် ကိုက်ညီရ           |
| Amount       | လုပ်ငန်းလိုအပ်ချက်အရ ခွင့်ပြုထားသော Range အတွင်း ရှိရ |

Validation Rule တစ်ခုကို ရေးသားမည့်အခါ “ဘာကို တားမလဲ” ဟူသော မေးခွန်းအပြင် “ဘာကို လက်ခံမလဲ” ဆိုသည့် မေးခွန်းကိုပါ ရှင်းလင်းစွာ ဖြေထားရမည်။

လက်ရှိ Item Creation အတွက် စည်းမျဉ်းများမှာ—

1. Name သည် `null`၊ Empty String သို့မဟုတ် Whitespace သာ မဖြစ်ရ။
2. ရှေ့နောက် Whitespace များ ဖယ်ရှားပြီးနောက် Length သည် ၁၀၀ ထက် မကျော်ရ။
3. `IsEnabled` အတွက် `true` နှင့် `false` နှစ်မျိုးလုံးကို လက်ခံမည်။

ဤစည်းမျဉ်းများသည် Chapter 27 မှ Service Validation နှင့် ကိုက်ညီရမည်။

## 29.4 FluentValidation ကို အသုံးပြုရသည့်အကြောင်းရင်း

ယခင် Service အတွင်း Name ကို အောက်ပါအတိုင်း စစ်ဆေးခဲ့သည်။

```csharp
if (string.IsNullOrWhiteSpace(request.Name))
{
    return new CreateDemoItemResult.Invalid(
        "Name is required.");
}

var name = request.Name.Trim();

if (name.Length > 100)
{
    return new CreateDemoItemResult.Invalid(
        "Name must not exceed 100 characters.");
}
```

Fields အနည်းငယ်သာ ရှိသည့်အခါ ဤပုံစံသည် ရိုးရှင်းပြီး ဖတ်ရလွယ်သည်။

သို့သော် Request တွင် Fields နှင့် Rules များလာသောအခါ Service ထဲ၌ Input စစ်ဆေးသည့် Code နှင့် Use Case ကို အကောင်အထည်ဖော်သည့် Code တို့ ရောနှောလာနိုင်သည်။

FluentValidation ဖြင့် Rules များကို သီးခြား Class တွင် စုစည်းထားပါက—

- Request တစ်ခု၏ Rules များကို တစ်နေရာတည်းတွင် ဖတ်ရှုနိုင်သည်။
- Validation ကို သီးခြားစမ်းသပ်နိုင်သည်။
- Error Message များကို စနစ်တကျ သတ်မှတ်နိုင်သည်။
- Service ၏ လုပ်ငန်းဆောင်ရွက်မှုကို ပိုမိုရှင်းလင်းစေနိုင်သည်။

FluentValidation တွင် စစ်ဆေးလိုသော Model Type အတွက် `AbstractValidator<T>` ကို ဆက်ခံပြီး Constructor အတွင်း Rules များ ရေးသားသည်။ [FluentValidation documentation](https://docs.fluentvalidation.net/en/latest/start.html?utm_source=chatgpt.com)

## 29.5 Package ထည့်သွင်းခြင်း

API Project ၏ `.csproj` File ရှိသော Folder တွင် Terminal ဖွင့်ပြီး အောက်ပါ Command ကို Run ပါ။

```powershell
dotnet add package FluentValidation --version 12.2.0
```

ဤသင်ခန်းစာ၏ Package Version ကို တူညီစွာ ပြန်လည်လေ့ကျင့်နိုင်ရန် သတ်မှတ်ထားခြင်းဖြစ်သည်။ FluentValidation 12 သည် .NET 8 နှင့်အထက်ကို ပံ့ပိုးသောကြောင့် ဤသင်ရိုး၏ .NET 10 Project တွင် အသုံးပြုနိုင်သည်။ [FluentValidation 12.2.0](https://www.nuget.org/packages/FluentValidation/?utm_source=chatgpt.com)

Package ထည့်ပြီးပါက—

```powershell
dotnet build
```

ဖြင့် Project Build အောင်မြင်ကြောင်း စစ်ဆေးပါ။

ဤအခန်းတွင် Core `FluentValidation` Package ကိုသာ အသုံးပြုမည်။ Official Documentation က Project အသစ်များအတွက် ယခင် `FluentValidation.AspNetCore` MVC Auto-validation ပုံစံအစား Manual Validation ကို အသုံးပြုရန် အကြံပြုထားသည်။ [GitHub](https://github.com/FluentValidation/FluentValidation/issues/1960?utm_source=chatgpt.com)

## 29.6 Request Model ကို ပြန်ကြည့်ခြင်း

Chapter 28 မှ Request Model ကို ဆက်လက်အသုံးပြုမည်။

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed record CreateDemoItemRequest(
    string Name,
    bool IsEnabled = true);
```

Request Model သည် Data ပုံစံကို ကိုယ်စားပြုမည်။ Validation Rules များကို နောက်ထပ် Class တစ်ခုတွင် ရေးသားမည်။

ရှိပြီးသား Request Model ကို ထပ်မဖန်တီးရပါ။

## 29.7 Validator Class ရေးသားခြင်း

အောက်ပါ File ကို ဖန်တီးပါ။

```text
Features/DapperDemo/CreateDemoItemRequestValidator.cs
```

ထို့နောက် အောက်ပါ Code ကို ရေးပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using FluentValidation;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class CreateDemoItemRequestValidator
    : AbstractValidator<CreateDemoItemRequest>
{
    public CreateDemoItemRequestValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
                .WithMessage("Name is required.")
            .Must(name => name.Trim().Length <= 100)
                .WithMessage(
                    "Name must not exceed 100 characters.");
    }
}
```

### `AbstractValidator<CreateDemoItemRequest>`

```csharp
: AbstractValidator<CreateDemoItemRequest>
```

ဤ Class သည် `CreateDemoItemRequest` အတွက် Validator ဖြစ်ကြောင်း သတ်မှတ်ထားခြင်းဖြစ်သည်။

Request Type မတူပါက သက်ဆိုင်ရာ Validator ကို သီးခြားရေးသားနိုင်သည်။

### `RuleFor`

```csharp
RuleFor(x => x.Name)
```

စစ်ဆေးမည့် Property သည် `Name` ဖြစ်ကြောင်း ဖော်ပြသည်။

`x => x.Name` သည် Lambda Expression ဖြစ်ပြီး Request Object မှ `Name` Property ကို ရွေးချယ်ပေးသည်။

### `NotEmpty`

```csharp
.NotEmpty()
    .WithMessage("Name is required.")
```

String အတွက် `NotEmpty()` သည် `null`၊ Empty String နှင့် Whitespace သာပါဝင်သော Value များကို လက်မခံပါ။ [FluentValidation documentation](https://docs.fluentvalidation.net/en/latest/built-in-validators.html?utm_source=chatgpt.com)

ဥပမာ အောက်ပါ Values များသည် Invalid ဖြစ်သည်။

```csharp
null
""
"   "
```

`WithMessage` ဖြင့် ထိုစစ်ဆေးမှု မအောင်မြင်ပါက ပြန်ပေးမည့် Error Message ကို သတ်မှတ်ထားသည်။

### `Must`

```csharp
.Must(name => name.Trim().Length <= 100)
```

`Must` သည် မိမိလိုအပ်သော Condition ဖြင့် စစ်ဆေးရန် အသုံးပြုသည်။

Condition က `true` ပြန်ပါက အောင်မြင်ပြီး `false` ပြန်ပါက Validation Failure ဖြစ်သည်။

ဤနေရာတွင်—

1. Name ၏ ရှေ့နောက် Whitespace များကို ဖယ်ထားသော Value ကို ရယူသည်။
2. ထို Value ၏ Length ကို စစ်ဆေးသည်။
3. ၁၀၀ ထက် မကျော်ပါက လက်ခံသည်။

ဤ Rule သည် Chapter 27 ၏ Trim ပြီးမှ Length စစ်သည့် Behavior ကို ဆက်လက်ထိန်းသိမ်းထားသည်။

### `Cascade(CascadeMode.Stop)`

```csharp
.Cascade(CascadeMode.Stop)
```

ဤ Rule Chain အတွင်း စစ်ဆေးမှုတစ်ခု မအောင်မြင်ပါက နောက်စစ်ဆေးမှုများကို ရပ်တန့်စေသည်။ [FluentValidation documentation](https://docs.fluentvalidation.net/en/latest/cascade.html?utm_source=chatgpt.com)

ဥပမာ `Name` က `null` ဖြစ်ပါက—

1. `NotEmpty()` မအောင်မြင်ပါ။
2. `"Name is required."` Error ရရှိမည်။
3. `Must(...)` ကို ဆက်မလုပ်ပါ။

ထို့ကြောင့် `null` Value ပေါ်တွင် `Trim()` ခေါ်မိခြင်းကို ရှောင်နိုင်သည်။

ဤ Setting သည် လက်ရှိ Rule Chain အတွက်သာ ဖြစ်သည်။ Validator ထဲတွင် အခြား Properties အတွက် Rules ရှိပါက ၎င်းတို့အားလုံးကို ရပ်တန့်ပေးခြင်း မဟုတ်ပါ။

## 29.8 `MaximumLength` အစား `Must` သုံးထားသည့်အကြောင်းရင်း

FluentValidation တွင် Length စစ်ရန် Built-in Validator ရှိသည်။

```csharp
RuleFor(x => x.Name)
    .MaximumLength(100);
```

ဤ Rule သည် ရရှိလာသော String ၏ Length ကို စစ်ဆေးမည်။ ရှေ့နောက် Spaces များကို အလိုအလျောက် ဖယ်ပေးမည် မဟုတ်ပါ။

ဥပမာ—

```csharp
" " + new string('A', 100) + " "
```

သည် မူလ Length ၁၀၂ ရှိသော်လည်း Trim ပြီးပါက Length ၁၀၀ ဖြစ်သည်။

လက်ရှိ Service သည် ထို Input ကို လက်ခံသည်။ ထို့ကြောင့် Validator တွင်လည်း—

```csharp
.Must(name => name.Trim().Length <= 100)
```

ကို အသုံးပြုပြီး Behavior တူညီအောင် ထားထားခြင်းဖြစ်သည်။

Validation Rule ပြောင်းရွှေ့ရာတွင် Code ပုံစံပြောင်းလဲခြင်းနှင့် Business Behavior ပြောင်းလဲခြင်းကို ခွဲခြားစဉ်းစားရမည်။

## 29.9 Validation နှင့် Normalization

**Validation** သည် Data ကို လက်ခံနိုင်မနိုင် စစ်ဆေးခြင်းဖြစ်သည်။

**Normalization** သည် လက်ခံမည့် Data ကို သတ်မှတ်ထားသော ပုံစံသို့ ပြင်ဆင်ခြင်းဖြစ်သည်။

လက်ရှိ Validator ထဲက—

```csharp
name.Trim().Length
```

သည် Trim လုပ်ထားသော Value ဖြင့် Length စစ်ဆေးခြင်းသာ ဖြစ်သည်။ Request ထဲရှိ မူလ `Name` ကို ပြောင်းပေးခြင်း မဟုတ်ပါ။

ဥပမာ—

```csharp
var request = new CreateDemoItemRequest(
    "  Notebook  ",
    true);
```

ကို Validate လုပ်ပြီးနောက်လည်း—

```csharp
request.Name
```

သည် `"  Notebook  "` အတိုင်း ရှိနေမည်။

ထို့ကြောင့် Service မှ သိမ်းဆည်းမည့် Value ကို ပြင်ဆင်သည့်—

```csharp
var name = request.Name.Trim();
```

ကို ဆက်လက်ထားရှိရမည်။

## 29.10 `IsEnabled` ကို ဘာကြောင့် Rule မထည့်သနည်း

လက်ရှိ `IsEnabled` သည် `bool` ဖြစ်ပြီး—

```csharp
true
false
```

နှစ်မျိုးလုံးသည် ခွင့်ပြုထားသော Values ဖြစ်သည်။

ထို့ကြောင့် အောက်ပါ Rule ကို မထည့်သင့်ပါ။

```csharp
// Do not use this rule for the current requirement.
RuleFor(x => x.IsEnabled)
    .NotEmpty();
```

Value Type များအတွက် `NotEmpty()` သည် Default Value ကို ပယ်ချသည်။ `bool` ၏ Default Value သည် `false` ဖြစ်သောကြောင့် Item ကို Disabled အဖြစ် ဖန်တီးခြင်းပါ တားဆီးသွားမည်။

“Client က Property ကို မဖြစ်မနေ ထည့်ပို့ရမည်” ဆိုသော လိုအပ်ချက်နှင့် “Property Value သည် `true` ဖြစ်ရမည်” ဆိုသော လိုအပ်ချက်တို့ မတူပါ။

လက်ရှိ Request Contract တွင် Property မပါခြင်းနှင့် `false` ပို့ခြင်းကို ခွဲခြားရန် မလိုအပ်သေးသောကြောင့် ယခုအခန်း၌ Type မပြောင်းပါ။

## 29.11 Validator ကို သီးခြားစမ်းသပ်ခြင်း

Validator Class တစ်ခု ရေးထားရုံဖြင့် API Request များကို အလိုအလျောက် စစ်ဆေးပေးမည် မဟုတ်ပါ။ Validator ကို ခေါ်ပေးရန် လိုအပ်သည်။

Request Flow ထဲသို့ မချိတ်မီ Validator ကို သီးခြားစမ်းသပ်မည်။

`Program.cs` ၏ ထိပ်တွင် အောက်ပါ Namespace မရှိသေးပါက ထည့်ပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using AuthCourse.Api.Features.DapperDemo;
```

ထို့နောက် `var app = builder.Build();` ပြီးနောက်နှင့် လက်ရှိ `app.Run();` မတိုင်မီ အောက်ပါ **ယာယီ Development စမ်းသပ်မှု** ကို ထည့်ပါ။

```csharp
if (app.Environment.IsDevelopment())
{
    var validator = new CreateDemoItemRequestValidator();

    var examples = new[]
    {
        (
            Label: "Normal name",
            Request: new CreateDemoItemRequest(
                "Notebook",
                true)
        ),
        (
            Label: "Whitespace only",
            Request: new CreateDemoItemRequest(
                "   ",
                true)
        ),
        (
            Label: "100 characters",
            Request: new CreateDemoItemRequest(
                new string('A', 100),
                true)
        ),
        (
            Label: "101 characters",
            Request: new CreateDemoItemRequest(
                new string('A', 101),
                true)
        ),
        (
            Label: "Spaces around 100 characters",
            Request: new CreateDemoItemRequest(
                " " + new string('A', 100) + " ",
                false)
        )
    };

    foreach (var example in examples)
    {
        var result =
            await validator.ValidateAsync(example.Request);

        Console.WriteLine(
            $"{example.Label}: IsValid = {result.IsValid}");

        foreach (var error in result.Errors)
        {
            Console.WriteLine(
                $"  {error.PropertyName}: {error.ErrorMessage}");
        }
    }
}
```

လက်ရှိ `app.Run();` ကို ထပ်မထည့်ရပါ။ ဤစမ်းသပ်မှုသည် Startup အချိန်တွင် Validator ကိုသာ ခေါ်ပြီး Database ထဲသို့ Data မသိမ်းပါ။

API ကို Development Environment ဖြင့် Run လိုက်သည့်အခါ Terminal သို့မဟုတ် သက်ဆိုင်ရာ Console Output ကို ကြည့်ပါ။

### မျှော်မှန်းထားသောရလဒ်

```text
Normal name: IsValid = True
Whitespace only: IsValid = False
  Name: Name is required.
100 characters: IsValid = True
101 characters: IsValid = False
  Name: Name must not exceed 100 characters.
Spaces around 100 characters: IsValid = True
```

နောက်ဆုံး Example တွင် `IsEnabled` သည် `false` ဖြစ်သော်လည်း Valid ဖြစ်ရမည်။

ဤရလဒ်များသည် Code အပေါ်အခြေခံ၍ မျှော်မှန်းထားခြင်းဖြစ်ပြီး အသုံးပြုသူ၏ Project တွင် တိုက်ရိုက် Run စမ်းထားခြင်း မရှိသေးပါ။

## 29.12 Validation Result ကို နားလည်ခြင်း

```csharp
var result =
    await validator.ValidateAsync(request);
```

မှ ပြန်ရလာသော `ValidationResult` တွင် အဓိကဖတ်ရှုမည့် Members နှစ်ခုရှိသည်။

| Member    | အဓိပ္ပာယ်                                             |
| --------- | ----------------------------------------------------- |
| `IsValid` | Validation Errors ရှိမရှိကို ဖော်ပြသည်                |
| `Errors`  | မအောင်မြင်သော စစ်ဆေးမှုများ၏ Details ကို စုစည်းထားသည် |

Error တစ်ခုစီမှ—

```csharp
error.PropertyName
error.ErrorMessage
```

တို့ကို ဖတ်ရှုနိုင်သည်။

ဥပမာ—

```text
PropertyName: Name
ErrorMessage: Name is required.
```

ဟူသော အချက်အလက်မှ Frontend သည် မည်သည့် Field တွင် Error ပြရမည်ကို ဆုံးဖြတ်နိုင်သည်။

ယခုအခန်းတွင် ထို Errors များကို Console တွင်သာ ကြည့်မည်။ HTTP Response အဖြစ် ပြန်ပေးခြင်းကို နောက်အခန်းတွင် ဆက်လက်တည်ဆောက်မည်။

### `ValidateAsync` ကို အသုံးပြုထားသည့်အကြောင်းရင်း

လက်ရှိ Rules များသည် Synchronous ဖြစ်သော်လည်း `ValidateAsync` ဖြင့် ခေါ်နိုင်သည်။ ထို Method သည် Synchronous နှင့် Asynchronous Rules နှစ်မျိုးလုံးကို ဆောင်ရွက်ပေးနိုင်သည်။ [FluentValidation documentation](https://docs.fluentvalidation.net/en/latest/async.html?utm_source=chatgpt.com)

နောက်ပိုင်း Async Rules ပါလာသည့်အခါလည်း Async Calling Pattern ကို ဆက်လက်အသုံးပြုနိုင်မည်။

## 29.13 စမ်းသပ်မှုပြီးနောက် ပြန်လည်ရှင်းလင်းခြင်း

ရလဒ်များကို စစ်ဆေးပြီးပါက `Program.cs` ထဲသို့ ထည့်ထားသော ယာယီ Validation Example Block ကို ပြန်ဖယ်ပါ။

နောက်ဆုံး Project တွင် အောက်ပါအရာများ ကျန်ရှိရမည်။

- `FluentValidation` Package Reference
- `CreateDemoItemRequestValidator`
- လက်ရှိ Request နှင့် Response Models
- မူလ Service Validation
- Chapter 27 မှ Transaction Flow

Service Validation ကို ယခုအချိန်တွင် မဖယ်ရသေးပါ။ Validator ကို Request Flow ထဲသို့ မချိတ်ရသေးသောကြောင့် API က မူလစစ်ဆေးမှုကို ဆက်လက်လိုအပ်နေသည်။

Chapter 30 တွင် Validator ကို DI ဖြင့် Register လုပ်ခြင်း၊ Request Flow မှ ခေါ်ခြင်းနှင့် Validation Errors ပြန်ပေးခြင်းတို့ကို တစ်ဆင့်ချင်း ဆောင်ရွက်မည်။

## 29.14 Validation၊ Business Rules နှင့် Database Constraints

စစ်ဆေးမှုအားလုံးကို Request Validator တစ်ခုတည်းတွင် ထည့်ရန် မလိုအပ်ပါ။

| စစ်ဆေးမှု                                                       | အဓိကထားစဉ်းစားရမည့်နေရာ    |
| --------------------------------------------------------------- | -------------------------- |
| Name အလွတ်ဖြစ်ခြင်း                                             | Request Validation         |
| Name Length ကျော်ခြင်း                                          | Request Validation         |
| လက်ရှိအသုံးပြုသူက Account ဖန်တီးခွင့်ရှိခြင်း                   | Authorization / Service    |
| ဖန်တီးမည့် Account Type သည် လုပ်ငန်းစည်းမျဉ်းနှင့် ကိုက်ညီခြင်း | Service / Business Rules   |
| Username ထပ်နေခြင်းကို အပြီးသတ်တားဆီးခြင်း                      | Database Unique Constraint |
| Item ID အမှန်တကယ်ရှိကြောင်း ထိန်းသိမ်းခြင်း                     | Database Foreign Key       |

ဥပမာ Username မထပ်ကြောင်း Database Query ဖြင့် ကြိုစစ်ထားသော်လည်း Requests နှစ်ခု တစ်ပြိုင်နက်ဝင်လာနိုင်သည်။ ထို့ကြောင့် Database Unique Constraint ကို ဆက်လက်လိုအပ်သည်။

Validator သည် Database Constraints နှင့် Authorization ကို အစားမထိုးပါ။

## 29.15 Best Practices

### Rules များကို Request အလိုက် စုစည်းပါ

လက်ရှိ Request အတွက်—

```text
CreateDemoItemRequest
CreateDemoItemRequestValidator
```

ဟူသော Naming သည် ဆက်နွယ်မှုကို ရှင်းလင်းစေသည်။

### Error Message ကို ပြင်ဆင်နိုင်အောင် ရေးပါ

```text
Invalid input.
```

ထက်—

```text
Name must not exceed 100 characters.
```

ကဲ့သို့ Message သည် Client အတွက် ပိုအသုံးဝင်သည်။

### Validator တွင် Side Effects မလုပ်ပါနှင့်

Validation ပြုလုပ်စဉ် Item Insert လုပ်ခြင်း၊ Email ပို့ခြင်း သို့မဟုတ် Payment ဆောင်ရွက်ခြင်းတို့ မလုပ်သင့်ပါ။

Validator ကို ခေါ်လိုက်ခြင်းကြောင့် လုပ်ငန်းဆိုင်ရာ Data ပြောင်းလဲမသွားသင့်ပါ။

### Sensitive Input များကို Error Message ထဲ မထည့်ပါနှင့်

နောက်ပိုင်း Password နှင့် Token Validation ရေးသည့်အခါ အသုံးပြုသူပို့လာသော Sensitive Value ကို Error Message သို့မဟုတ် Log ထဲ ပြန်မထည့်ရပါ။

## 29.16 Common Mistakes

| အမှား                                                                    | ဖြစ်နိုင်သောပြဿနာ                                    |
| ------------------------------------------------------------------------ | ---------------------------------------------------- |
| Validator ရေးထားရုံဖြင့် API က စစ်ပေးပြီဟု ယူဆခြင်း                      | Rules များ အမှန်တကယ် မခေါ်ရသေးနိုင်ပါ                |
| `NotEmpty()` မစစ်ဘဲ `Trim()` ခေါ်ခြင်း                                   | `null` Input တွင် Exception ဖြစ်နိုင်သည်             |
| Rule Chain ကို မရပ်ဘဲ နောက် Rule က အရင် Rule အောင်မြင်မှုကို မှီခိုခြင်း | မမျှော်လင့်သော Exception ဖြစ်နိုင်သည်                |
| `bool` Property ကို အကြောင်းမဲ့ `NotEmpty()` သုံးခြင်း                   | Valid ဖြစ်သော `false` ကို ပယ်ချမိသည်                 |
| Trim လုပ်ပြီး စစ်ခြင်းကို Request ပြောင်းပြီးပြီဟု ယူဆခြင်း              | သိမ်းသည့် Value တွင် Spaces ကျန်နိုင်သည်             |
| Validator မချိတ်ရသေးမီ Service Validation ဖယ်ခြင်း                       | Invalid Request များ လွတ်ဝင်နိုင်သည်                 |
| Input Validation ရှိလျှင် Database Constraint မလိုဟု ယူဆခြင်း            | Concurrent Requests တွင် Data Integrity ပျက်နိုင်သည် |

## 29.17 လေ့ကျင့်ခန်းများ

### လေ့ကျင့်ခန်း ၁ — Empty String စမ်းသပ်ခြင်း

စမ်းသပ်မှု Examples ထဲသို့ အောက်ပါ Request ကို ယာယီထည့်ပါ။

```csharp
new CreateDemoItemRequest("", true)
```

`IsValid` သည် `false` ဖြစ်ပြီး `"Name is required."` Error ရရှိရမည်။

### လေ့ကျင့်ခန်း ၂ — Normalization ကို စစ်ဆေးခြင်း

အောက်ပါ Request ကို Validate လုပ်ပါ။

```csharp
var request = new CreateDemoItemRequest(
    "  Notebook  ",
    true);
```

Validation ပြီးနောက် အောက်ပါ Code ဖြင့် Name ကို ကြည့်ပါ။

```csharp
Console.WriteLine($"[{request.Name}]");
```

ရှေ့နောက် Spaces များ ကျန်ရှိနေကြောင်း အတည်ပြုပါ။

### လေ့ကျင့်ခန်း ၃ — နားလည်မှု စစ်ဆေးခြင်း

1. Request Model ရှိပြီးသားဖြစ်သော်လည်း Validation ဘာကြောင့် လိုအပ်သနည်း။
2. `NotEmpty()` နှင့် `MaximumLength(100)` တို့၏ တာဝန် မည်သို့ကွာခြားသနည်း။
3. လက်ရှိ Validator တွင် `CascadeMode.Stop` မပါပါက `null` Name အတွက် ဘာဖြစ်နိုင်သနည်း။
4. `IsEnabled` ကို `NotEmpty()` ဖြင့် စစ်ပါက ဘာကြောင့် မသင့်သနည်း။
5. Validator တည်ဆောက်ပြီးသော်လည်း မူလ Service Validation ကို ယခုအခန်းတွင် ဘာကြောင့် ဆက်ထားသနည်း။

## 29.18 Chapter Summary

FluentValidation ဖြင့် Request Validation Rules များကို သီးခြား Class တွင် စုစည်းရေးသားနိုင်သည်။

ယခုအခန်းတွင် `CreateDemoItemRequestValidator` ကို တည်ဆောက်ပြီး Name အတွက် Required နှင့် Trimmed Length Rules များကို စစ်ဆေးခဲ့သည်။ Validation သည် Data ကို စစ်ဆေးပေးခြင်းဖြစ်ပြီး မူလ Request ကို အလိုအလျောက် ပြင်ဆင်ပေးခြင်း မဟုတ်ကြောင်းကိုလည်း လေ့လာခဲ့သည်။

နောက်အခန်းတွင် **Chapter 30 — Validation ကို Request Flow ထဲ ချိတ်ဆက်ခြင်း** ကို ဆက်လက်လေ့လာမည်။

## 29.19 References

- [FluentValidation — Creating Your First Validator](https://docs.fluentvalidation.net/en/latest/start.html)
- [FluentValidation — Built-in Validators](https://docs.fluentvalidation.net/en/latest/built-in-validators.html)
- [FluentValidation — Cascade Modes](https://docs.fluentvalidation.net/en/latest/cascade.html)
- [FluentValidation — Asynchronous Validation](https://docs.fluentvalidation.net/en/latest/async.html)
- [FluentValidation — ASP.NET Core Integration](https://docs.fluentvalidation.net/en/latest/aspnet.html)
- [NuGet — FluentValidation](https://www.nuget.org/packages/FluentValidation/)
