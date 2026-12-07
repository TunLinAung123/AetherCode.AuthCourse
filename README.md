# AetherCode.AuthCourse

**ASP.NET Core Authentication & Authorization**

AetherCode Academy ၏ AetherCode Developer Series တွင် ပါဝင်သော အခမဲ့လေ့လာနိုင်သည့် သင်ခန်းစာအစီအစဉ်တစ်ခု ဖြစ်ပါသည်။

## စတင်ဖတ်ရှုရန်

**[သင်ရိုးစာရင်း — Table of Contents](docs/00-Tableof_Contents.md)** ကို ဖွင့်ပြီး Chapter များ၊ Git Lab များနှင့် Docker Lab များကို သတ်မှတ်ထားသောအစီအစဉ်အတိုင်း လေ့လာနိုင်ပါသည်။ ဖတ်ရှုနိုင်ပြီဖြစ်သော သင်ခန်းစာများနှင့် စီစဉ်ထားဆဲ အပိုင်းများကိုလည်း ခွဲခြားဖော်ပြထားပါသည်။

## သင်ခန်းစာအကြောင်း

ASP.NET Core ကို အသုံးပြု၍ လုံခြုံစိတ်ချရပြီး ရေရှည်ထိန်းသိမ်းပြုပြင်ရန် လွယ်ကူသော Authentication & Authorization System တစ်ခုကို အခြေခံမှစ၍ အဆင့်ဆင့် တည်ဆောက်လေ့လာနိုင်ရန် ရည်ရွယ်ပါသည်။

ဤသင်ခန်းစာများသည် **ChatGPT ကို အဓိကအသုံးပြု၍ ကိုယ်တိုင်လေ့လာထားသော အကြောင်းအရာများ** ကို ပြန်လည်စုစည်းထားခြင်း ဖြစ်ပါသည်။ ကိုယ်တိုင်လေ့လာရင်း ရရှိလာသည့် နည်းပညာဗဟုသုတများကို စိတ်ဝင်စားသူများလည်း အခမဲ့လေ့လာနိုင်စေရန် GitHub တွင် မျှဝေထားခြင်း ဖြစ်ပါသည်။

## အသုံးပြုမည့် နည်းပညာများ (Technology Stack)

- C# / .NET 10
- ASP.NET Core Web API
- PostgreSQL
- Dapper
- Npgsql
- JWT Authentication
- Refresh Token Rotation
- BCrypt
- Docker
- Git & GitHub

## .NET Version နှင့် Development Setup

ဤသင်ရိုးကို **.NET 10 SDK၊ ASP.NET Core 10 နှင့် `net10.0` Target Framework** အပေါ် အခြေခံထားပါသည်။

- .NET 10 SDK ကို တပ်ဆင်ထားရပါမည်။ Runtime တစ်ခုတည်းဖြင့် Project ဖန်တီးခြင်းနှင့် Build လုပ်ခြင်း မဆောင်ရွက်နိုင်ပါ။
- စက်တွင် SDK 11 သို့မဟုတ် အခြား SDK များ ရှိပြီးသားဖြစ်လည်း .NET 10 SDK ကို တွဲတင်ထားနိုင်ပါသည်။
- လက်တွေ့တည်ဆောက်မည့် `AuthCourse` Solution Folder တွင် `global.json` ဖြင့် .NET 10 SDK ကို ရွေးချယ်ပြီး API Project တွင် `<TargetFramework>net10.0</TargetFramework>` ကို အသုံးပြုပါမည်။
- SDK စစ်ဆေးခြင်း၊ `global.json` ဖန်တီးခြင်းနှင့် Project Setup အဆင့်များကို [Chapter 4](docs/04-Chapter%204.md) တွင် လိုက်လုပ်နိုင်ပါသည်။

ဤ Repository သည် သင်ခန်းစာများကို စုစည်းထားခြင်းဖြစ်ပါသည်။ `global.json` ကို ဖန်တီးရမည့်နေရာသည် Chapter 4 အတိုင်း လက်တွေ့ရေးသားမည့် Solution Folder ဖြစ်ပါသည်။

## လေ့လာသင်ယူမည့် ပုံစံ (Learning Approach)

- လက်တွေ့အသုံးချနိုင်သော Application များ တည်ဆောက်ရင်း လေ့လာခြင်း။
- Source Code များကို တစ်ဆင့်ချင်း ရေးသားလေ့လာခြင်း။
- လုံခြုံရေးနှင့် ရေရှည်ထိန်းသိမ်းပြုပြင်နိုင်ရေးအတွက် ကောင်းမွန်သော Coding Practices များကို လေ့လာခြင်း။
- အခြေခံသဘောတရားများမှ လက်တွေ့ Production Environment တွင် အသုံးချနိုင်သည့် နည်းလမ်းများအထိ အဆင့်ဆင့် လေ့လာခြင်း။
- AI ကို အကူအညီအဖြစ် အသုံးပြု၍ Software Engineering နည်းပညာများကို လေ့လာခြင်း။

## Repository တွင် ပါဝင်သည့် အကြောင်းအရာများ

- `docs/` — Chapter များ၊ Git Lab၊ Docker Lab နှင့် ဖြည့်စွက်မှတ်စုများ။
- သင်ခန်းစာများ၏ Code နမူနာများကို သက်ဆိုင်ရာ Chapter များအတွင်း ထည့်သွင်းဖော်ပြထားပါသည်။

## လက်ရှိအခြေအနေ (Course Status)

**In Progress — ဆက်လက်ရေးသားနေဆဲ ဖြစ်ပါသည်။**

သင်ခန်းစာများကို လေ့လာရင်း Chapter တစ်ခုချင်းစီ ဆက်လက်ဖြည့်စွက်ပြီး အခမဲ့မျှဝေပေးသွားပါမည်။

ChatGPT ၏ ရှင်းလင်းချက်များနှင့် AI အကူအညီဖြင့် ရေးသားထားသော Code များတွင် အမှားအယွင်းများ ရှိနိုင်သဖြင့် သက်ဆိုင်ရာ Official Documentation များနှင့် တိုက်ဆိုင်စစ်ဆေးပြီး လက်တွေ့စမ်းသပ်အသုံးပြုရန် အကြံပြုပါသည်။ အမှားအယွင်းများ တွေ့ရှိပါက GitHub Issues မှတစ်ဆင့် အကြံပြုနိုင်ပါသည်။

## မျှဝေသူ (Maintained by)

**AetherCode Academy**

*Learn. Build. Engineer.*
