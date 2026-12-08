## သင်ခန်းစာ ၃၀ — Validation ကို Request Flow ထဲ ချိတ်ဆက်ခြင်း

အရင်အခန်းမှာ `CreateDemoItemRequestValidator` ကို ရေးသားပြီး Name အလွတ်ဖြစ်ခြင်းနဲ့ Length ကျော်ခြင်းတို့ကို သီးခြားစမ်းသပ်ခဲ့တယ်။

ဒါပေမယ့် Validator Class ရှိနေပြီဆိုတာနဲ့ API Request တွေကို အလိုအလျောက် စစ်ဆေးပေးမှာ မဟုတ်သေးပါဘူး။ Request ဝင်လာတဲ့အခါ အဲဒီ Validator ကို ခေါ်ပြီး ရလဒ်အလိုက် ဆက်လုပ်ပေးဖို့ လိုပါတယ်။

ဒီအခန်းမှာ **Service ကနေ Validator ကို ခေါ်ပြီး၊ Input မှန်မှ Database Operations တွေ ဆက်လုပ်နိုင်အောင် ချိတ်ဆက်မယ်။**

လက်တွေ့လိုက်လုပ်ဖို့ Chapter 29 အထိ Code ရှိထားရမယ်။ Project ကို .NET 10 နဲ့ ဆက်လက်အသုံးပြုမယ်။

### ၁။ ဒီအခန်းပြီးရင် ဘာလုပ်နိုင်မလဲ

- Validator ကို Dependency Injection မှာ Register လုပ်နိုင်မယ်။
- Service ထဲမှာ `IValidator<T>` ကို အသုံးပြုနိုင်မယ်။
- `ValidateAsync` နဲ့ Request ကို စစ်ဆေးနိုင်မယ်။
- Invalid Input အတွက် Database ကို မခေါ်ဘဲ Result ပြန်နိုင်မယ်။
- Validation၊ Normalization နဲ့ Transaction အစီအစဉ်ကို ခွဲခြားနိုင်မယ်။

### ၂။ လက်ရှိ Flow ကို အရင်ပြန်ကြည့်မယ်

Chapter 27 အပြီး Create Flow မှာ Controller က Request လက်ခံပြီး Service ကို ခေါ်တယ်။ Service က Name စစ်ပြီး Trim လုပ်တယ်။ ပြီးမှ Transaction စပြီး Item နဲ့ Audit ကို သိမ်းတယ်။ နှစ်ခုလုံးအောင်မြင်ရင် Commit လုပ်ပြီး Controller က `201 Created` ပြန်တယ်။

ယခု Service ထဲက Input စစ်ဆေးမှုကို Validator နဲ့ အစားထိုးမယ်။

| အခြေအနေ | ဆက်လုပ်မယ့်အရာ |
| --- | --- |
| Validation မအောင်မြင် | Invalid Result ပြန်မယ်။ Transaction မစဘူး |
| Validation အောင်မြင် | Name ကို Trim လုပ်ပြီး မူလ Transaction Flow ဆက်လုပ်မယ် |

**Input မှားတဲ့ Request အတွက် Transaction ဖွင့်ဖို့ မလိုပါဘူး။**

### ၃။ Validator ကို ဘယ်နေရာက ခေါ်မလဲ

Validator ကို Controller ကနေ ခေါ်လို့ရသလို Service ကနေ ခေါ်လို့လည်း ရတယ်။ ဒီသင်ရိုးမှာတော့ **Service ရဲ့ Create Method အစမှာ ခေါ်မယ်။**

လက်ရှိ `CreateDemoItemResult.Invalid` ကို ဆက်အသုံးပြုနိုင်ပြီး Service ကို အခြားနေရာက ခေါ်တဲ့အခါလည်း Input Validation ကို ဖြတ်သန်းစေချင်လို့ပါ။

| Component | တာဝန် |
| --- | --- |
| Validator | Input Rules သတ်မှတ်ခြင်း |
| Service | Validator ခေါ်ခြင်း၊ Use Case ဆက်လုပ်မလုပ် ဆုံးဖြတ်ခြင်း |
| Controller | Service Result ကို HTTP Response ပြောင်းခြင်း |
| Repository | Database Operations ဆောင်ရွက်ခြင်း |

ဒါကို **Manual Validation** လို့ ခေါ်တယ်။ Validator ကို Code မှာ တိတိကျကျ ခေါ်ထားလို့ Flow ကို လိုက်ဖတ်ရလွယ်တယ်။ [FluentValidation — ASP.NET Core](https://docs.fluentvalidation.net/en/latest/aspnet.html)

### ၄။ Service မှာ လိုအပ်မယ့် Code ကို အရင်ကြည့်မယ်

Create Method အစမှာ နောက်ဆုံး ဒီလိုရေးချင်တယ်။

```csharp
var validationResult =
    await createValidator.ValidateAsync(request, ct);

if (!validationResult.IsValid)
{
    return new CreateDemoItemResult.Invalid(
        validationResult.Errors[0].ErrorMessage);
}
```

ဒါကြောင့် Service က `IValidator<CreateDemoItemRequest>` ကို လိုအပ်လာမယ်။ အခုက Preview ဖြစ်တယ်။ Supporting Registration ကို အရင်ပြင်ပြီးမှ Service ကို ပြောင်းမယ်။

### ၅။ ရှိပြီးသား Validator ကို စစ်မယ်

API Project အောက်က `Features/DapperDemo/CreateDemoItemRequestValidator.cs` ကို ဖွင့်ပါ။ Chapter 29 မှ Code က ဒီအတိုင်းရှိရမယ်။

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

Request Model ကိုလည်း မူလအတိုင်း ဆက်ထားမယ်။

```csharp
namespace AuthCourse.Api.Contracts.DapperDemo;

public sealed record CreateDemoItemRequest(
    string Name,
    bool IsEnabled = true);
```

Request ကို `Contracts/DapperDemo` မှာထားပြီး Validator ကို `Features/DapperDemo` မှာ ထားတယ်။

### ၆။ Validator ကို DI မှာ Register လုပ်မယ်

`Program.cs` အပေါ်မှာ အောက်ပါ Namespaces မရှိသေးရင် ထည့်ပါ။

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using AuthCourse.Api.Features.DapperDemo;
using FluentValidation;
```

`builder.Build()` မတိုင်မီ Registration အသစ် ထည့်ပါ။

```csharp
builder.Services.AddScoped<
    IValidator<CreateDemoItemRequest>,
    CreateDemoItemRequestValidator>();
```

`IValidator<CreateDemoItemRequest>` လိုအပ်တဲ့အခါ `CreateDemoItemRequestValidator` ကို ပေးဖို့ သတ်မှတ်ထားတာပါ။ [FluentValidation — DI](https://docs.fluentvalidation.net/en/latest/di.html)

လက်ရှိ Registrations နဲ့ တွဲကြည့်ရင်—

```csharp
builder.Services.AddScoped<DbSession>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<
    IDemoItemRepository,
    DemoItemRepository>();

builder.Services.AddScoped<
    IDemoAuditRepository,
    DemoAuditRepository>();

builder.Services.AddScoped<
    IValidator<CreateDemoItemRequest>,
    CreateDemoItemRequestValidator>();

builder.Services.AddScoped<
    IDemoItemService,
    DemoItemService>();
```

ရှိပြီးသား Registrations တွေကို ထပ်မထည့်ပါနဲ့။ အသစ်လိုတာ Validator Registration တစ်ခုပါပဲ။ ဒီ Explicit Registration အတွက် Core `FluentValidation` Package နဲ့ လုံလောက်တယ်။

### ၇။ Service ထဲ Validator ကို Inject လုပ်မယ်

`DemoItemService.cs` မှာ `using FluentValidation;` ထည့်ပြီး Primary Constructor ကို ပြင်ပါ။

```csharp
public sealed class DemoItemService(
    IDemoItemRepository itemRepository,
    IDemoAuditRepository auditRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateDemoItemRequest> createValidator,
    ILogger<DemoItemService> logger) : IDemoItemService
```

Service က Validator ကို `new` နဲ့ ကိုယ်တိုင်ဖန်တီးခြင်း မပြုတော့ဘဲ DI ကနေ ရရှိမယ်။

### ၈။ Create Method ထဲ Validation ကို အစားထိုးမယ်

လက်ရှိ Name Required နဲ့ Length စစ်တဲ့ `if` Statements နှစ်ခုကို ဖယ်ပြီး အောက်ပါ Code နဲ့ အစားထိုးပါ။

```csharp
var validationResult =
    await createValidator.ValidateAsync(request, ct);

if (!validationResult.IsValid)
{
    return new CreateDemoItemResult.Invalid(
        validationResult.Errors[0].ErrorMessage);
}

var name = request.Name.Trim();
```

`ValidateAsync(request, ct)` က Request ကို စစ်ပြီး CancellationToken ကိုပါ ဆက်ပို့တယ်။ Synchronous နဲ့ Asynchronous Rules နှစ်မျိုးလုံးကို Run ပေးနိုင်တယ်။ [FluentValidation — Async](https://docs.fluentvalidation.net/en/latest/async.html)

Invalid ဖြစ်ရင် Result ပြန်ထွက်သွားတဲ့အတွက် Transaction Begin ကို မရောက်တော့ဘူး။

လက်ရှိ `Invalid(string Message)` က Message တစ်ခုသာ သယ်ဆောင်လို့ ပထမ Error ကို ပြန်ထားတယ်။ Fields များလာတဲ့အခါ Property အလိုက် Errors စုစည်းပြန်ပေးဖို့ သီးခြားတိုးချဲ့နိုင်တယ်။

Validator က Request Value ကို ပြောင်းမပေးလို့ Database ထဲ သိမ်းမယ့် Name အတွက် `Trim()` ကို Service မှာ ဆက်ထားရမယ်။

### ၉။ Service ရဲ့ နောက်ဆုံး Code

```csharp
using AuthCourse.Api.Contracts.DapperDemo;
using AuthCourse.Api.Infrastructure.Database;
using FluentValidation;

namespace AuthCourse.Api.Features.DapperDemo;

public sealed class DemoItemService(
    IDemoItemRepository itemRepository,
    IDemoAuditRepository auditRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateDemoItemRequest> createValidator,
    ILogger<DemoItemService> logger) : IDemoItemService
{
    public async Task<DemoItemResponse?> GetByIdAsync(
        long id,
        CancellationToken ct = default)
    {
        var item =
            await itemRepository.GetByIdAsync(id, ct);

        return item is null
            ? null
            : ToResponse(item);
    }

    public async Task<CreateDemoItemResult> CreateAsync(
        CreateDemoItemRequest request,
        CancellationToken ct = default)
    {
        var validationResult =
            await createValidator.ValidateAsync(request, ct);

        if (!validationResult.IsValid)
        {
            return new CreateDemoItemResult.Invalid(
                validationResult.Errors[0].ErrorMessage);
        }

        var name = request.Name.Trim();

        await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var item =
                await itemRepository.CreateAsync(
                    name,
                    request.IsEnabled,
                    ct);

            await auditRepository.CreateAsync(
                item.Id,
                "ITEM_CREATED",
                ct);

            var response = ToResponse(item);

            await unitOfWork.CommitAsync(ct);

            return new CreateDemoItemResult.Success(response);
        }
        catch
        {
            await RollbackSafelyAsync();
            throw;
        }
    }

    private async Task RollbackSafelyAsync()
    {
        using var cleanupCts =
            new CancellationTokenSource(
                TimeSpan.FromSeconds(5));

        try
        {
            await unitOfWork.RollbackAsync(
                cleanupCts.Token);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Failed to roll back the demo item transaction.");
        }
    }

    private static DemoItemResponse ToResponse(DemoItem item)
    {
        return new DemoItemResponse
        {
            Id = item.Id,
            Name = item.Name,
            IsEnabled = item.IsEnabled
        };
    }
}
```

Chapter 27 ရဲ့ **Item နဲ့ Audit နှစ်ခုလုံးအောင်မြင်မှ Commit လုပ်မယ်** ဆိုတဲ့ Rule ကို ဆက်ထိန်းထားတယ်။

### ၁၀။ Controller ဆီ ပြန်လာမယ်

Controller က အရင်အတိုင်း Service ကို ခေါ်ပြီး Result အလိုက် HTTP Response ပြန်မယ်။

```csharp
[HttpPost]
public async Task<Results<
    Created<DemoItemResponse>,
    NotFound,
    BadRequest<DemoErrorResponse>>> Create(
        [FromBody] CreateDemoItemRequest request,
        CancellationToken ct)
{
    if (!environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    var result =
        await itemService.CreateAsync(request, ct);

    return result switch
    {
        CreateDemoItemResult.Success success =>
            TypedResults.Created(
                $"/api/dapper-demo/items/{success.Item.Id}",
                success.Item),

        CreateDemoItemResult.Invalid invalid =>
            TypedResults.BadRequest(
                new DemoErrorResponse(invalid.Message)),

        _ => throw new InvalidOperationException(
            "Unexpected create item result.")
    };
}
```

Controller မှာ Validator ထပ် Inject မလုပ်ပါနဲ့။ ဒီ Use Case အတွက် Service က ခေါ်ပြီးသားဖြစ်တယ်။ Database Error ကို Validation Error အဖြစ် မပြောင်းထားဘူး။

### ၁၁။ Build နဲ့ Run စမ်းမယ်

Repository Root မှာ—

```powershell
dotnet build
```

API Project ကို `src/AuthCourse.Api` အောက်မှာ ထားရင်—

```powershell
dotnet run --project src/AuthCourse.Api --launch-profile https
```

ပြီးရင် Scalar ကို ဖွင့်ပါ။

```text
https://localhost:7100/scalar
```

Chapter 29 မှ ယာယီ Startup Validation Example Block ရှိနေသေးရင် ဖယ်ထားပါ။ ယခု API Request ကနေ Validator ကို ခေါ်စမ်းတော့မယ်။

### ၁၂။ Practical Exercise — Valid Request

```http
POST /api/dapper-demo/items
```

```json
{
  "name": "Validation Flow Success",
  "isEnabled": true
}
```

`201 Created` ရရမယ်။ Generated ID နဲ့ Location Header ပါရမယ်။ အဲဒီ ID နဲ့ GET ခေါ်ရင် Item ပြန်ရပြီး Database မှာ Item နဲ့ Audit နှစ်ခုလုံး ရှိရမယ်။

### ၁၃။ Practical Exercise — Whitespace Name

```json
{
  "name": "   ",
  "isEnabled": true
}
```

မျှော်မှန်းရလဒ်က `400 Bad Request` ဖြစ်တယ်။

```json
{
  "message": "Name is required."
}
```

Transaction မစရဘူး။ Item နဲ့ Audit အသစ် မသိမ်းရဘူး။

### ၁၄။ Practical Exercise — Length နဲ့ Trim

| Name | မျှော်မှန်းရလဒ် |
| --- | --- |
| `A` အလုံး ၁၀၀ | `201 Created` |
| `A` အလုံး ၁၀၁ | `400 Bad Request` |
| ရှေ့နောက် Space ပါသော `A` အလုံး ၁၀၀ | `201 Created` |
| Space သာပါသောစာသား | `400 Bad Request` |

Length ကျော်ရင် `Name must not exceed 100 characters.` Message ရရမယ်။

```json
{
  "name": "   Trim Validation Demo   ",
  "isEnabled": false
}
```

ပို့ပြီး Response နဲ့ Database မှာ Name က `Trim Validation Demo` ဖြစ်ကြောင်း စစ်ပါ။ `isEnabled: false` ကိုလည်း လက်ခံရမယ်။

### ၁၅။ Debugger နဲ့ Request Flow ကို ကြည့်မယ်

Breakpoints တွေကို အောက်ပါနေရာများမှာ ထားပါ။

1. Controller — `itemService.CreateAsync(...)`
2. Service — `createValidator.ValidateAsync(...)`
3. Service — `unitOfWork.BeginTransactionAsync(...)`
4. Repository — Item Insert

Valid Request မှာ လေးနေရာလုံးရောက်မယ်။ Whitespace Name မှာတော့ Validation ပြီး Invalid Result ပြန်ပြီး Transaction နဲ့ Repository ကို မရောက်ရဘူး။

### ၁၆။ Malformed JSON နဲ့ Validation Failure မတူပါဘူး

```json
{
  "name": "Notebook",
  "isEnabled": "not-a-boolean"
}
```

`isEnabled` ကို `bool` အဖြစ် ပြောင်းမရလို့ Framework က Action မရောက်မီ `400` ပြန်နိုင်တယ်။

| Error | ဖြစ်ပေါ်သည့်နေရာ |
| --- | --- |
| JSON ဖတ်မရ၊ Type ပြောင်းမရ | Framework Request Body Processing |
| Whitespace Name၊ Length ကျော် | Service က ခေါ်သော FluentValidation |
| Database Connection Error | Data Access / Transaction Flow |

လက်ရှိအဆင့်မှာ `400` Responses အားလုံးရဲ့ Body ပုံစံ မတူနိုင်သေးဘူး။ နောက်အခန်းမှာ Error Responses ကို စနစ်တကျ ကိုင်တွယ်မယ်။

### ၁၇။ Design Decisions နဲ့ Best Practices

- Validation ကို Transaction မစမီ လုပ်မယ်။ လက်ရှိ Rules တွေက Database မလိုဘူး။
- Normalization အတွက် `Trim()` ကို Service မှာ ဆက်ထားမယ်။
- CancellationToken ကို Validator နဲ့ Repository အထိ ဆက်ပို့မယ်။
- Expected Input Failure ကို Result နဲ့ ပြန်မယ်။
- Unexpected Database Error ကို Input မှားတယ်ဆိုပြီး မဖုံးကွယ်ဘူး။

### ၁၈။ Common Mistakes

| ပြဿနာ | စစ်ဆေးရန် |
| --- | --- |
| Validator Resolve မရ | `IValidator<CreateDemoItemRequest>` Registration ရှိသလား |
| Request Type မတွေ့ | `AuthCourse.Api.Contracts.DapperDemo` Import ရှိသလား |
| Invalid Input က Database ရောက် | Invalid Result ပြန်ထားသလား၊ Transaction မစမီ စစ်သလား |
| Validation နှစ်ခါဖြစ် | Service ရဲ့ `if` အဟောင်းနဲ့ Controller Validator Call ဖယ်ထားသလား |
| Spaces ကျန်နေ | Service ရဲ့ `Trim()` ရှိသလား |
| Audit မသိမ်း | Audit Repository Call ပါသလား |
| Input မှားလို့ `500` ရ | `ValidateAndThrow` သုံးမိသလား၊ Null Handling မှားသလား |

### ၁၉။ လေ့ကျင့်ခန်းများ

**လေ့ကျင့်ခန်း ၁** — Empty Name ပို့ပြီး Status၊ Message နဲ့ Repository Breakpoint ရောက်မရောက်ကို မှတ်တမ်းတင်ပါ။

```json
{
  "name": "",
  "isEnabled": true
}
```

**လေ့ကျင့်ခန်း ၂** — Valid Name နဲ့ `isEnabled: false` ပို့ပြီး Disabled Item သိမ်းနိုင်ကြောင်း စစ်ပါ။

**လေ့ကျင့်ခန်း ၃** — အောက်ပါမေးခွန်းများကို ဖြေပါ။

1. DI မှာ Register လုပ်ရုံနဲ့ Request ကို စစ်ပေးပြီလား။
2. Invalid Input အတွက် Transaction ဘာကြောင့် မစသင့်သလဲ။
3. Validation ပြီးနောက် `Trim()` ဘာကြောင့် လိုသလဲ။
4. Database Error ကို Invalid Result ဘာကြောင့် မပြောင်းသင့်သလဲ။

### ၂၀။ ပြီးဆုံးမှု Checklist

- [ ] Validator ကို DI မှာ Register လုပ်ပြီးပြီ။
- [ ] Service က `IValidator<CreateDemoItemRequest>` ကို ရရှိတယ်။
- [ ] `ValidateAsync(request, ct)` ကို ခေါ်တယ်။
- [ ] Validation အဟောင်းကို အစားထိုးပြီးပြီ။
- [ ] Invalid Request က Transaction နဲ့ Repository ကို မရောက်ဘူး။
- [ ] Valid Request မှာ Item နဲ့ Audit နှစ်ခုလုံး သိမ်းတယ်။
- [ ] Trim နဲ့ `isEnabled: false` ကို စမ်းပြီးပြီ။
- [ ] ယာယီ Startup Test Code ကို ဖယ်ပြီးပြီ။

ဒီအခန်းမှာ Validator ကို တကယ့် Request Flow ထဲ ချိတ်ဆက်ပြီး Input မှန်မှ Transaction စတဲ့ အစီအစဉ်ကို တည်ဆောက်ခဲ့တယ်။

ဤ Code ကို လက်ရှိ Project ပေါ်တွင် Build/Run စမ်းသပ်ထားခြင်း မရှိသေးပါ။ အထက်ပါ Success နဲ့ Failure Cases များအတိုင်း လက်တွေ့အတည်ပြုရန် လိုအပ်သည်။

နောက်သင်ခန်းစာမှာ **Chapter 31 — Global Exception Handling နဲ့ Problem Details** ကို ဆက်လေ့လာမယ်။

### References

- [FluentValidation — Dependency Injection](https://docs.fluentvalidation.net/en/latest/di.html)
- [FluentValidation — ASP.NET Core Integration](https://docs.fluentvalidation.net/en/latest/aspnet.html)
- [FluentValidation — Asynchronous Validation](https://docs.fluentvalidation.net/en/latest/async.html)

[သင်ရိုးစာရင်း](./00-Tableof_Contents.md) · [အရင်အခန်း — Chapter 29](./29-Chapter%2029.md)
