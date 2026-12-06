## သင်ခန်းစာ ၂၁ — Parameterized Queries နဲ့ SQL Injection

အရင်အခန်းမှာ Dapper နဲ့ List၊ Single Row၊ Count နဲ့ Update ရေးခဲ့ပြီ။

ဒီအခန်းမှာ **User Input ကို SQL ထဲ ဘယ်လိုလုံခြုံစွာ ထည့်သုံးမလဲ** လေ့လာမယ်။ အရင်က `dapper_demo_items` Table နဲ့ Controller ကိုပဲ ဆက်သုံးမယ်။

### ၁။ Concept — SQL Code နဲ့ Data ကို ခွဲထားရမယ်

Client က ပို့တဲ့ Name—

```text
Login Demo
```

ကို Database မှာ ရှာချင်တယ်ဆိုပါစို့။

မသင့်တော်တဲ့ပုံစံ—

```csharp
var sql = $"""
    SELECT id, name
    FROM public.dapper_demo_items
    WHERE name = '{name}';
    """;
```

ဒီမှာ User Input ကို SQL စာသားထဲ တိုက်ရိုက်ပေါင်းထားတယ်။

သာမန် Input နဲ့ဆို—

```sql
WHERE name = 'Login Demo';
```

ဖြစ်ပြီး အလုပ်လုပ်နိုင်တယ်။ ဒါပေမယ့် Input ထဲ SQL Syntax ပါလာရင် Query ရဲ့ အဓိပ္ပါယ် ပြောင်းသွားနိုင်တယ်။

### ၂။ SQL Injection ဆိုတာဘာလဲ

**User ပေးပို့တဲ့ Data က SQL Code အဖြစ် အဓိပ္ပါယ်ဖော်ခံရပြီး မူလ Query ရဲ့ ရည်ရွယ်ချက်ကို ပြောင်းစေတာ** ဖြစ်တယ်။

ဥပမာ အပေါ်က Unsafe Query ဆီ ဒီ Input ရောက်လာရင်—

```text
' OR TRUE --
```

SQL က—

```sql
SELECT id, name
FROM public.dapper_demo_items
WHERE name = '' OR TRUE --';
```

ဖြစ်သွားနိုင်တယ်။

ဒီမှာ—

- `'` က မူလ String ကို ပိတ်လိုက်တယ်။
- `OR TRUE` က Filter ကို အမြဲမှန်စေတယ်။
- `--` က ကျန်စာသားကို Comment ဖြစ်စေတယ်။

Name တစ်ခုသာရှာမယ့် Query က Rows အားလုံး ပြန်ပေးသွားနိုင်တယ်။

**ဒီ Unsafe Endpoint ကို Project ထဲ မထည့်ပါနဲ့။** လုပ်ဆောင်ပုံကို စာသားနဲ့ နားလည်ဖို့ ပြထားတာပါ။

### ၃။ Architecture — Parameters က ဘယ်လိုကာကွယ်သလဲ

သုံးမယ့် SQL—

```sql
SELECT id, name
FROM public.dapper_demo_items
WHERE name = @Name;
```

ပေးမယ့် Parameter—

```csharp
new { Name = name }
```

ဒီပုံစံမှာ—

| အပိုင်း         | ပါဝင်တာ                               |
| --------------- | ------------------------------------- |
| SQL Structure   | ဘာ Table၊ ဘာ Filter နဲ့ Query လုပ်မလဲ |
| Parameter Value | Filter ထဲက Name တန်ဖိုး               |

Npgsql က Parameter Data ကို SQL နဲ့ သီးခြားပို့ပေးလို့ အဲဒီ Value ကို SQL Code အဖြစ် မဖတ်ပါဘူး။ [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html?utm_source=chatgpt.com)

Input က—

```text
' OR TRUE --
```

ဖြစ်နေလည်း **အဲဒီစာသားနဲ့ တူတဲ့ Name ရှိလား** ဆိုတာကိုပဲ ရှာမယ်။ `OR TRUE` ကို SQL Operation အဖြစ် မလုပ်တော့ဘူး။

### ၄။ Parameter Placeholder ကို Quotes မပတ်ပါနဲ့

မှန်တဲ့ပုံစံ—

```sql
WHERE name = @Name
```

မမှန်တဲ့ပုံစံ—

```sql
WHERE name = '@Name'
```

ဒုတိယပုံစံမှာ `'@Name'` က SQL String Literal ဖြစ်သွားတယ်။ Parameter ကို ရည်ညွှန်းနေတာ မဟုတ်တော့ဘူး။

Numeric နဲ့ Boolean Values တွေလည်း Parameters သုံးမယ်—

```sql
WHERE id = @Id
  AND is_enabled = @IsEnabled
```

```csharp
new
{
    Id = id,
    IsEnabled = true
}
```

Dapper မှာ Anonymous Object Properties နဲ့ Named Parameters ချိတ်ပေးနိုင်ပါတယ်။ [GitHub](https://github.com/DapperLib/Dapper/blob/main/Readme.md?utm_source=chatgpt.com)

### ၅။ ပထမဆုံး Search Action အကြမ်းရေးမယ်

အရင်အခန်းက `DapperDemoController` Class ထဲမှာ ဒီ Action ထည့်ပါ—

```csharp
[HttpGet("search")]
public Results<
    Ok<DemoItemResponse[]>,
    NotFound,
    BadRequest<DemoErrorResponse>>
    Search([FromQuery] string? name)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    if (string.IsNullOrWhiteSpace(name))
    {
        return TypedResults.BadRequest(
            new DemoErrorResponse("Name is required."));
    }

    // နောက်အဆင့်မှာ Database Query ဖြည့်မယ်။
    return TypedResults.Ok(Array.Empty<DemoItemResponse>());
}
```

လက်ရှိက Input Check နဲ့ Route ပဲ ရှိသေးတယ်။ Database မဖတ်သေးဘူး။

ဒီ Endpoint ရဲ့ Contract က **Name အတိအကျတူတဲ့ Items ရှာမယ်** ဖြစ်တယ်။

### ၆။ Parameterized Query ဖြည့်မယ်

အပေါ်က `Search` Action ကို ဒီ Async Version နဲ့ အစားထိုးပါ—

```csharp
[HttpGet("search")]
public async Task<
    Results<
        Ok<DemoItemResponse[]>,
        NotFound,
        BadRequest<DemoErrorResponse>>>
    Search(
        [FromQuery] string? name,
        CancellationToken ct)
{
    if (!_environment.IsDevelopment())
    {
        return TypedResults.NotFound();
    }

    if (string.IsNullOrWhiteSpace(name))
    {
        return TypedResults.BadRequest(
            new DemoErrorResponse("Name is required."));
    }

    if (name.Length > 100)
    {
        return TypedResults.BadRequest(
            new DemoErrorResponse(
                "Name must not exceed 100 characters."));
    }

    const string sql = """
        SELECT
            id AS "Id",
            name AS "Name",
            is_enabled AS "IsEnabled"
        FROM public.dapper_demo_items
        WHERE name = @Name
        ORDER BY id;
        """;

    await using var connection =
        await _dataSource.OpenConnectionAsync(ct);

    var command = new CommandDefinition(
        commandText: sql,
        parameters: new { Name = name },
        cancellationToken: ct);

    var items =
        await connection.QueryAsync<DemoItemResponse>(command);

    return TypedResults.Ok(items.ToArray());
}
```

`using Dapper;` နဲ့ DTO Namespace တွေက အရင်အခန်းက Controller မှာ ရှိပြီးသား ဖြစ်ရမယ်။

Name က Unique မဟုတ်လို့ `QueryAsync` သုံးထားတယ်။ တူညီတဲ့ Name နဲ့ Rows အများကြီး ရှိနိုင်တယ်။

### ၇။ ဘယ်အပိုင်းက ဘာလုပ်ပေးလဲ

**Input Validation**

```csharp
if (string.IsNullOrWhiteSpace(name))
```

က အလွတ်မရှာစေဖို့ Business Input Rule ပါ။

**SQL Parameterization**

```csharp
parameters: new { Name = name }
```

က Value ကို SQL Code နဲ့ မရောစေဖို့ပါ။

**နှစ်ခုက တာဝန်မတူပါဘူး။**

Input ကို Valid ဖြစ်မဖြစ် စစ်ထားတာနဲ့ SQL String ထဲ တိုက်ရိုက်ပေါင်းလို့ရသွားတာ မဟုတ်ပါဘူး။ Validation အောင်မြင်တဲ့ Values တွေကိုလည်း Parameter နဲ့ ပို့မယ်။

ဒီ Search က Exact Match ဖြစ်လို့ Input ကို ကိုယ့်ဘာသာ Trim မလုပ်ထားပါဘူး။ Search Terms ကို Normalize လုပ်မလားဆိုတာ Contract အလိုက် သတ်မှတ်ရမယ်။

### ၈။ Scalar မှာ စမ်းမယ်

Build / Run လုပ်ပါ—

```powershell
dotnet build
```

```powershell
dotnet run --launch-profile https
```

Scalar မှာ—

```http
GET /api/dapper-demo/items/search
```

ရွေးပြီး `name` မှာ—

```text
Login Demo
```

ထည့်ပါ။

အရင်အခန်းက Data မပြောင်းထားရင် Item `2` ရမယ်။

နောက်—

```text
No Such Item
```

နဲ့ စမ်းပါ။

Result—

```http
200 OK
```

```json
[]
```

Search Collection မှာ Match မရှိတာဖြစ်လို့ Empty List ပြန်တာပါ။

### ၉။ Injection ပုံစံကို Parameter အဖြစ် စမ်းမယ်

အခု **လုံခြုံတဲ့ Search Endpoint** ရဲ့ `name` ထဲမှာ—

```text
' OR TRUE --
```

ထည့်ပါ။

ဒီစာသားနဲ့ Name ရှိတဲ့ Row မထည့်ထားလို့—

```json
[]
```

ရသင့်တယ်။ Rows အားလုံး ပြန်မလာရပါဘူး။

ဒီစမ်းသပ်မှုက ကိုယ့် Demo Endpoint ပေါ်မှာ Parameter Behavior စစ်တာဖြစ်တယ်။

### ၁၀။ Apostrophe ပါတဲ့ Name က ပုံမှန် Data ပါ

`O'Connor Demo` လို Name က မကောင်းတဲ့ Input မဟုတ်ပါဘူး။ လူအမည်တွေမှာ Apostrophe ပါနိုင်တယ်။

အရင်အခန်းက Update Endpoint ကို သုံးပါ—

```http
PATCH /api/dapper-demo/items/2/name
```

Body—

```json
{
  "name": "O'Connor Demo"
}
```

နောက် Search Endpoint မှာ—

```text
O'Connor Demo
```

နဲ့ ရှာပါ။

Row ပြန်ရမယ်။ C# မှာ Quote ကို ကိုယ်တိုင် နှစ်ခါပြောင်းဖို့ မလိုပါဘူး။ Parameter က သာမန် Data အဖြစ် ကိုင်တွယ်ပေးတယ်။

စမ်းပြီးရင် Item `2` Name ကို `Login Demo` ပြန်ထားနိုင်တယ်။

### ၁၁။ `LIKE` / `ILIKE` မှာ Parameters သုံးခြင်း

Name အတိအကျမဟုတ်ဘဲ စာသားပါဝင်သလား ရှာချင်ရင်—

```sql
WHERE name ILIKE @Pattern
```

နဲ့—

```csharp
new { Pattern = $"%{term}%" }
```

သုံးနိုင်တယ်။

ဒီ C# Interpolation က **Parameter Value ကို တည်ဆောက်တာ** ဖြစ်ပြီး SQL Structure ထဲ User Input တိုက်ရိုက်ပေါင်းတာ မဟုတ်ပါဘူး။

ဒါပေမယ့် `%` နဲ့ `_` က LIKE Pattern ရဲ့ Wildcards ဖြစ်နေသေးတယ်—

| Character | အဓိပ္ပါယ်                          |
| --------- | ---------------------------------- |
| `%`       | Characters သုည သို့မဟုတ် အများကြီး |
| `_`       | Character တစ်လုံး                  |

ဒါကြောင့် User က `%` ပို့ရင် Match များနိုင်တယ်။ **ဒါက SQL Injection မဟုတ်ပေမယ့် Search Semantics အရ ကိုင်တွယ်ဖို့လိုတယ်။**

Literal Contains Search လိုရင် Wildcards Escape လုပ်မယ်၊ သို့မဟုတ် သင့်တော်တဲ့ Literal Search Function ရွေးမယ်။ ဒီအခန်းက Exact Search Endpoint ကိုတော့ မပြောင်းသေးပါဘူး။

### ၁၂။ Column Name ကို Parameter နဲ့ ထည့်လို့ရသလား

ဒီလို မလုပ်နိုင်ပါဘူး—

```sql
SELECT @Column
FROM public.dapper_demo_items;
```

`@Column` မှာ `"name"` ပို့ရင် Column Name အဖြစ်မဖတ်ဘဲ String Value အဖြစ် ပြန်ပေးနိုင်တယ်။

အလားတူ—

```sql
ORDER BY @SortColumn
```

က ရွေးချယ်ထားတဲ့ Column အလိုက် Sort လုပ်ပေးတာ မဟုတ်ပါဘူး။

**Parameters က Values အတွက်ပါ။ Table Name၊ Column Name၊ `ASC` / `DESC` လို SQL Structure အတွက် မဟုတ်ပါဘူး။** [Npgsql Documentation](https://www.npgsql.org/doc/basic-usage.html?utm_source=chatgpt.com)

### ၁၃။ Dynamic Sorting လိုရင် Allowlist သုံးမယ်

ဥပမာ Client က `sort=name` သို့မဟုတ် `sort=id` ပို့နိုင်မယ်။

```csharp
var orderBy = sort switch
{
    "id" => "id",
    "name" => "name, id",
    _ => null
};
```

မသိတဲ့ Value ဆို Reject လုပ်မယ်။

```csharp
if (orderBy is null)
{
    return TypedResults.BadRequest(
        new DemoErrorResponse("Unsupported sort field."));
}
```

ပြီးမှ Server က သတ်မှတ်ထားတဲ့ SQL Fragment ကို ပေါင်းမယ်—

```csharp
var sql = $"""
    SELECT
        id AS "Id",
        name AS "Name",
        is_enabled AS "IsEnabled"
    FROM public.dapper_demo_items
    WHERE is_enabled = @IsEnabled
    ORDER BY {orderBy};
    """;
```

ဒီမှာ `{orderBy}` က Client String တိုက်ရိုက်မဟုတ်ဘဲ **Server Allowlist ထဲက ရွေးထားတဲ့ Fixed Fragment** ဖြစ်တယ်။

ဒါပေမယ့် ဒီလိုတော့ မရေးရပါဘူး—

```csharp
// မသုံးရမယ့်ပုံစံ
var sql = $"SELECT ... ORDER BY {request.Sort}";
```

Sorting Example ကို အခု Controller ထဲ ထပ်ထည့်ဖို့ မလိုသေးပါဘူး။ Values နဲ့ SQL Structure ခွဲကိုင်တွယ်ပုံ နားလည်ဖို့ပါ။

### ၁၄။ `NULL` Parameters နဲ့ SQL Logic

ဥပမာ—

```sql
WHERE profile_url = @ProfileUrl
```

မှာ Parameter က `NULL` ဆို `NULL` Rows ကို အလိုအလျောက်ရှာပေးတာ မဟုတ်ပါဘူး။ SQL ရဲ့ `NULL` Comparison Rules က ဆက်အလုပ်လုပ်တယ်။

`NULL` ကိုပါ Equal လို သတ်မှတ်ပြီး နှိုင်းယှဉ်ချင်ရင် PostgreSQL မှာ—

```sql
WHERE profile_url IS NOT DISTINCT FROM @ProfileUrl
```

လို အသုံးပြုနိုင်တယ်။

ဒါပေမယ့် “Filter မပို့ရင် အားလုံးယူ” ဆိုတဲ့ Rule နဲ့ “NULL တန်ဖိုးကိုရှာ” ဆိုတဲ့ Rule က မတူပါဘူး။

**Parameterized ဖြစ်တာက Query ရဲ့ Business Logic မှန်ကြောင်း မအာမခံပါဘူး။**

### ၁၅။ Auth Login မှာ ဘယ်လိုအသုံးချမလဲ

နောက် Login Repository မှာ—

```sql
SELECT
    id,
    phone_number,
    password_hash,
    status,
    failed_login_attempts,
    locked_until
FROM public.users
WHERE phone_number = @PhoneNumber;
```

လို Query ရေးမယ်။

ပြီးရင်—

```csharp
new { PhoneNumber = request.PhoneNumber }
```

နဲ့ ပေးမယ်။

Password ကို SQL ထဲမှာ ဒီလိုမစစ်ပါဘူး—

```sql
WHERE phone_number = @PhoneNumber
  AND password_hash = @Password
```

Password Hash ကို User Record နဲ့ယူပြီး **BCrypt Verify** နဲ့ Service ဘက်မှာ စစ်မယ်။

- SQL Parameterization → Query Injection ကာကွယ်ခြင်း
- Password Hashing → Password သိမ်းဆည်းမှုကာကွယ်ခြင်း
- Authorization → Data အသုံးပြုခွင့်စစ်ခြင်း

တာဝန်တွေ သီးခြားဖြစ်တယ်။

### ၁၆။ Dynamic Parameters ကို ဘယ်အချိန်သုံးမလဲ

Parameters နည်းနည်းနဲ့ Fixed Query ဆို Anonymous Object က ရှင်းတယ်—

```csharp
new
{
    Id = id,
    Name = name
}
```

Optional Filters များလာရင်—

```csharp
var parameters = new DynamicParameters();

parameters.Add("Name", name);
parameters.Add("IsEnabled", true);
```

လို `DynamicParameters` သုံးနိုင်တယ်။ Dapper က ဒီပုံစံကိုလည်း ပံ့ပိုးပေးထားပါတယ်။ [GitHub](https://github.com/DapperLib/Dapper/blob/main/Readme.md?utm_source=chatgpt.com)

ဒါပေမယ့် `DynamicParameters` သုံးရုံနဲ့ Unsafe SQL String ကို လုံခြုံသွားစေတာ မဟုတ်ပါဘူး။ Input Values ကို Placeholders နဲ့ တကယ်ချိတ်ပေးထားဖို့ လိုတယ်။

### ၁၇။ Common Mistakes

| မှားလေ့ရှိတာ                                    | သုံးသင့်တဲ့ပုံစံ                    |
| ----------------------------------------------- | ----------------------------------- |
| User Input ကို `$"SELECT ..."` ထဲတိုက်ရိုက်ထည့် | SQL Placeholder + Parameter         |
| `WHERE name = '@Name'`                          | `WHERE name = @Name`                |
| Quotes ကို ကိုယ်တိုင် Replace လုပ်ပြီးယုံ       | Parameter Binding သုံး              |
| Validation အောင်လို့ SQL ပေါင်းလို့ရပြီထင်      | Valid Input လည်း Parameter သုံး     |
| `ORDER BY @Column` နဲ့ Dynamic Sort မျှော်လင့်  | Fixed Fragments Allowlist သုံး      |
| LIKE `%` Input က Injection ထင်                  | Wildcard Behavior နဲ့ Injection ခွဲ |
| Dapper သုံးလို့ Authorization မလိုထင်           | Ownership / Permission သီးခြားစစ်   |
| Password / Token Parameters အကုန် Log ရေး       | Sensitive Values ကို မမှတ်တမ်းတင်   |

### ၁၈။ Practical Exercises

**လေ့ကျင့်ခန်း ၁**

Search Endpoint ကို အောက်ပါ Inputs နဲ့ စမ်းပါ—

| Input          | မျှော်လင့်ချက်          |
| -------------- | ----------------------- |
| `Login Demo`   | Match ရှိရင် Row        |
| `No Such Item` | `[]`                    |
| `' OR TRUE --` | အဲဒီ Name မရှိလို့ `[]` |
| Spaces သက်သက်  | `400`                   |

**လေ့ကျင့်ခန်း ၂**

ဒီ Query မှာ ဘာမှားသလဲ—

```sql
WHERE name = '@Name'
```

**လေ့ကျင့်ခန်း ၃**

ဒီနှစ်ခုကို ခွဲပါ—

```csharp
var sql = $"SELECT * FROM items WHERE name = '{name}'";
```

```csharp
var pattern = $"%{name}%";
```

ဘယ်တစ်ခုက User Input ကို SQL Structure ထဲ ပေါင်းနေတာလဲ။

**လေ့ကျင့်ခန်း ၄**

User Input ကို Name Length ၁၀၀ အတွင်းပဲ လက်ခံထားရင် Parameter မသုံးဘဲ ရေးလို့ရပြီလား။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

**၂။** `'@Name'` က String Literal ဖြစ်နေတယ်။ Parameter Placeholder အဖြစ် မသုံးတော့ဘူး။

**၃။** ပထမတစ်ခုက SQL String ထဲ Input တိုက်ရိုက်ထည့်နေတာ ဖြစ်တယ်။ ဒုတိယတစ်ခုက Parameter အဖြစ် ပို့မယ့် Pattern Value တည်ဆောက်တာဖြစ်နိုင်တယ်။

**၄။** မရပါဘူး။ Length Validation က SQL Code / Data ခွဲခြင်းကို အစားမထိုးနိုင်ပါဘူး။

</details>
