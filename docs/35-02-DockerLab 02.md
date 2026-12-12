## Docker Lab 02 — API Containerization

Docker Lab 01 တွင် PostgreSQL ကို Container အဖြစ် Run ခဲ့သည်။ ယခု Lab တွင် **AuthCourse API ကိုပါ Docker Image အဖြစ် Build လုပ်ပြီး PostgreSQL Container နှင့် ချိတ်ဆက်မည်။**

ပထမဦးစွာ Dockerfile ဖြင့် Application ကို ထုပ်ပိုးမည်။ ထို့နောက် Docker Compose ဖြင့် API ၏ Port၊ Network နှင့် Configuration များကို တစ်နေရာတည်းမှ စီမံမည်။ ဤ Lab သည် Local Development အတွက် ဖြစ်သည်။ Production HTTPS၊ Deployment နှင့် Secret Management ကို Docker Lab 03 တွင် ဆက်လေ့လာမည်။

### ၁။ Learning Objectives

- SDK Image နှင့် Runtime Image တို့၏ တာဝန်ကို ခွဲခြားခြင်း။
- Multi-stage Dockerfile နှင့် .dockerignore ရေးသားခြင်း။
- API Container မှ PostgreSQL Container သို့ ချိတ်ဆက်ခြင်း။
- Environment Variables ဖြင့် Configuration ပေးခြင်း။
- Compose ဖြင့် API ကို စတင်ခြင်း၊ ပြန်တည်ဆောက်ခြင်းနှင့် ရပ်တန့်ခြင်း။

### ၂။ အသုံးပြုမည့် Environment

| အရာ | တန်ဖိုး |
| --- | --- |
| Target Framework | .NET 10 |
| API Project | src/AuthCourse.Api |
| API Image | authcourse-api:local |
| API Container | authcourse-api |
| Host / Container Port | 7080 / 8080 |
| PostgreSQL Container | authcourse-postgres |
| Database / Application Role | authcourse / authcourse_app |
| Docker Network | authcourse-network |

Chapter 34 အထိ Local Project တွင် ရေးသားထားသော Code ကို အသုံးပြုရမည်။ Repository မှ အစောပိုင်း Source Snapshot တွင် CRUD Endpoints မပါနိုင်သေးပါ။ Docker Lab 01 မှ PostgreSQL Container၊ Schema နှင့် Application Role တို့လည်း အသင့်ရှိရမည်။

### ၃။ Container Networking ကို နားလည်ခြင်း

API Container အတွင်းရှိ 127.0.0.1 သည် API Container ကိုယ်တိုင်ကို ရည်ညွှန်းသည်။ Database Container ကို ချိတ်ရန် Shared Network ပေါ်ရှိ အမည်နှင့် Internal Port ကို သုံးမည်။

| ချိတ်ဆက်မည့်နေရာ | Database Host | Port |
| --- | --- | --- |
| Windows pgAdmin / Local API | 127.0.0.1 | 5433 |
| API Container | authcourse-postgres | 5432 |

User-defined Bridge Network ပေါ်ရှိ Containers များသည် အမည်ဖြင့် အချင်းချင်း ဆက်သွယ်နိုင်သည်။

### ၄။ Project Root နှင့် Docker ကို စစ်ဆေးခြင်း

Solution နှင့် global.json ရှိသော Folder တွင် PowerShell ဖွင့်ပါ။

```powershell
Set-Location "D:\AetherCode Academy\AuthCourse"
Get-ChildItem
docker version
docker info --format '{{.OSType}}'
docker compose version
```

မိမိ Path ကွာပါက ပြောင်းပါ။ Docker Engine Ready ဖြစ်ပြီး Linux Containers Mode ဖြစ်ရမည်။ Compose 2.30.0 နှင့်အထက်ကို အသုံးပြုမည်။

### ၅။ Local Application ကို အရင်စမ်းခြင်း

```powershell
dotnet build
```

Chapter 34 CRUD ကိုလည်း Local မှ စမ်းပြီးဖြစ်သင့်သည်။ Compile၊ Schema နှင့် Permission Errors များကို Docker က အလိုအလျောက် ဖြေရှင်းပေးမည် မဟုတ်ပါ။

### ၆။ Local Container အတွက် HTTP Setting

ဤ Lab တွင် http://localhost:7080 ဖြင့် ချိတ်မည်။ Certificate မထည့်ရသေးသဖြင့် Program.cs ရှိ မူလ UseHttpsRedirection() ကို အောက်ပါအတိုင်း အစားထိုးပါ။ ကျန် Middleware Order ကို မပြောင်းပါနှင့်။

```csharp
var disableHttpsRedirection =
    app.Configuration.GetValue<bool>(
        "LocalContainers:DisableHttpsRedirection");

if (!app.Environment.IsDevelopment()
    || !disableHttpsRedirection)
{
    app.UseHttpsRedirection();
}
```

Setting မရှိလျှင် မူလအတိုင်း Redirect လုပ်မည်။ Development ဖြစ်ပြီး Setting true ပေးထားမှ ကျော်မည်။ Production တွင် ဤ Setting တစ်ခုတည်းဖြင့် Redirection ပိတ်၍ မရပါ။ Production HTTPS Setup ကို သီးခြားပြင်ဆင်ရမည်။

### ၇။ .dockerignore ဖန်တီးခြင်း

Root တွင် .dockerignore ဖန်တီးပါ။

```dockerignore
.git
.vs
**/bin
**/obj
**/*.user
**/*.suo
**/.env
**/.env.*
**/api.env
**/api.env.*
**/*.pfx
**/*.p12
**/secrets.json
docs
```

.gitignore က Git Tracking ကို ထိန်းချုပ်ပြီး .dockerignore က Docker Build Context ကို ထိန်းချုပ်သည်။ Git Ignore ဖြစ်ရုံဖြင့် Build Context မှ အလိုအလျောက် မဖယ်ပါ။ api.env ကိုပါ Explicit ဖယ်ထားသည်။ Example Files ကို Build လုပ်ရန် မလိုပါ။

### ၈။ Multi-stage Dockerfile

Root တွင် Dockerfile ဖန်တီးပါ။

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /source

COPY global.json ./
COPY src/AuthCourse.Api/AuthCourse.Api.csproj src/AuthCourse.Api/

RUN dotnet restore src/AuthCourse.Api/AuthCourse.Api.csproj

COPY src/ src/

RUN dotnet publish src/AuthCourse.Api/AuthCourse.Api.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=build /app/publish ./

USER $APP_UID

ENTRYPOINT ["dotnet", "AuthCourse.Api.dll"]
```

ဤ Dockerfile သည် လက်ရှိ API Project တစ်ခုတည်းရှိသော Structure အတွက် ဖြစ်သည်။ Class Library များ ထပ်ထည့်ပါက Restore မတိုင်မီ သက်ဆိုင်ရာ Project Files များကိုလည်း Copy လုပ်ရမည်။ Directory.Build.props၊ Directory.Packages.props သို့မဟုတ် NuGet.config သုံးလာပါက သက်ဆိုင်ရာ Build Inputs ကိုပါ ထည့်စဉ်းစားပါ။

### ၉။ Source Code Explanation နှင့် Design Decisions

SDK Stage တွင် Restore နှင့် Publish လုပ်သည်။ Final Runtime Stage သို့ Published Files များကိုသာ Copy လုပ်သဖြင့် SDK Tools အားလုံး Final Image ထဲ ထည့်စရာမလိုပါ။

Project File ကို အရင် Copy လုပ်ပြီး Restore လုပ်ထားသဖြင့် Dependencies မပြောင်းလျှင် Docker က Restore Layer Cache ကို ပြန်သုံးနိုင်သည်။

USER $APP_UID သည် .NET Linux Image ၏ Application User ID ကို အသုံးပြု၍ Non-root အဖြစ် Run စေသည်။ EXPOSE 8080 သည် Port ကို ဖော်ပြခြင်းသာဖြစ်ပြီး Host သို့ Publish မလုပ်ပေးပါ။

global.json က Repository တွင် ရွေးထားသော SDK Policy ကို Build အတွင်းပါ အသုံးပြုစေသည်။ 10.0 Tags သည် Patch Updates အလိုက် ပြောင်းနိုင်ပြီး Immutable Image Pinning မဟုတ်ပါ။

### ၁၀။ Image Build လုပ်ခြင်း

Root မှ Run ပါ။

```powershell
docker build --tag authcourse-api:local .
docker image ls authcourse-api
```

နောက်ဆုံး Dot သည် လက်ရှိ Folder ကို Build Context အဖြစ် သုံးရန် ဖြစ်သည်။ ပထမအကြိမ် Base Images နှင့် Packages Download ကြောင့် ပိုကြာနိုင်သည်။

### ၁၁။ PostgreSQL စစ်ဆေးခြင်း

```powershell
docker ps -a --filter "name=authcourse-postgres"
```

Stopped ဖြစ်ပါက—

```powershell
docker start authcourse-postgres
```

Readiness စစ်ပါ။

```powershell
docker exec authcourse-postgres pg_isready -U authcourse_admin -d authcourse
```

accepting connections ရသင့်သည်။ ဤ Check သည် Application Role Password နှင့် Table Permissions ကို အပြည့်အစုံ မစစ်ပေးပါ။

### ၁၂။ Shared Network ဖန်တီးခြင်း

```powershell
docker network ls
```

authcourse-network မရှိသေးပါက—

```powershell
docker network create authcourse-network
```

PostgreSQL ကို ချိတ်ပါ။

```powershell
docker network connect authcourse-network authcourse-postgres
docker network inspect authcourse-network
```

ချိတ်ထားပြီးသားဆိုလျှင် ထပ်ချိတ်ရန် မလိုပါ။ Inspect Result တွင် PostgreSQL Container ပါကြောင်း စစ်ပါ။ Network ချိတ်ခြင်းသည် Database Volume ဖျက်ခြင်း သို့မဟုတ် Schema ပြန်ဖန်တီးခြင်း မဟုတ်ပါ။

### ၁၃။ API Environment File

```powershell
New-Item -ItemType Directory -Path docker -Force
```

docker/api.env ဖန်တီးပါ။

```dotenv
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_HTTP_PORTS=8080
LocalContainers__DisableHttpsRedirection=true
Application__Name=AuthCourse API
Application__Version=1.0.0
ConnectionStrings__AuthDatabase=Host=authcourse-postgres;Port=5432;Database=authcourse;Username=authcourse_app;Password=REPLACE_WITH_LOCAL_APP_PASSWORD;Pooling=true;Maximum Pool Size=20;Timeout=5;Command Timeout=10
```

Application Role ၏ တကယ့် Local Password ဖြင့် အစားထိုးပါ။ Admin Password မသုံးပါနှင့်။ Values ကို မလိုအပ်ဘဲ Quotes မပတ်ပါနှင့်။ Npgsql Connection String အတွက် Semicolon ကဲ့သို့ Characters ပါသော Password များတွင် Connection String Escaping သီးခြားလိုအပ်နိုင်သည်။

Double Underscore သည် .NET Configuration Section Separator ဖြစ်သည်။ ConnectionStrings__AuthDatabase သည် ConnectionStrings:AuthDatabase နှင့် ကိုက်ညီသည်။ Windows User Secrets သည် Container ထဲ အလိုအလျောက် မပါလာပါ။

### ၁၄။ Git မှ Secrets ဖယ်ခြင်း

.gitignore တွင် ထည့်ပါ။

```gitignore
docker/api.env
```

```powershell
git check-ignore -v docker/api.env
```

Team အတွက် docker/api.env.example ဖန်တီးပြီး အပေါ်က Settings များကို Placeholder Password ဖြင့် သိမ်းနိုင်သည်။ Environment File သည် Secret Vault မဟုတ်ပါ။ Docker Access ရှိသူက Container Configuration ကို ဖတ်နိုင်သည်။

### ၁၅။ Docker Compose File

Root တွင် compose.yaml ဖန်တီးပါ။

```yaml
name: authcourse

services:
  api:
    image: authcourse-api:local

    build:
      context: .
      dockerfile: Dockerfile

    container_name: authcourse-api

    ports:
      - "127.0.0.1:7080:8080"

    env_file:
      - path: ./docker/api.env
        format: raw

    networks:
      - authcourse-network

networks:
  authcourse-network:
    external: true
    name: authcourse-network
```

format: raw အတွက် Compose 2.30.0 နှင့်အထက် လိုသည်။ Password ထဲရှိ Dollar Sign ကဲ့သို့ Characters ကို Compose Interpolation မလုပ်စေရန် ရွေးထားသည်။ env_file က Variables များကို Container Environment သို့ ပေးသည်။ Compose .env Interpolation နှင့် တာဝန်ကွာသည်။

ယခု Compose က API ကိုသာ စီမံသည်။ PostgreSQL ကို ယခင် Container အတိုင်း ဆက်သုံးသည်။ external: true သည် ရှိပြီးသား Network ကို အသုံးပြုရန် ဖြစ်သည်။

### ၁၆။ Validate လုပ်ပြီး Run ခြင်း

```powershell
docker compose config --quiet
docker compose up --build --detach
docker compose ps
docker compose logs --tail 100 api
```

config --quiet သည် Configuration Validate လုပ်ပြီး Values များကို မလိုအပ်ဘဲ Output မထုတ်စေရန် ဖြစ်သည်။ Database Connectivity ကို စမ်းပေးခြင်း မဟုတ်ပါ။ API က Port 8080 တွင် နားထောင်နေသင့်သည်။

ဤ Compose က PostgreSQL ကို မစတင်ပေးသဖြင့် Database ကို အရင် Ready ဖြစ်စေရမည်။

### ၁၇။ API နှင့် Database စမ်းသပ်ခြင်း

Chapter 19 Diagnostic Endpoint ရှိပါက—

```powershell
curl.exe -i http://localhost:7080/api/diagnostics/database
```

မျှော်မှန်းထားသည့် Body—

```json
{
  "connected": true
}
```

Chapter 34 CRUD List ကို စမ်းပါ။

```powershell
curl.exe -i http://localhost:7080/api/user-crud-demo/users
```

200 OK ရသင့်ပြီး Data မရှိလျှင် Array အလွတ် ရနိုင်သည်။ Git Lab 03 ပြင်ဆင်မှု ပါလျှင် Cache-Control တွင် no-store ပါကြောင်းလည်း စစ်ပါ။ Chapter 34 မှ Create၊ GetById၊ Update နှင့် Delete Requests များကိုလည်း ယခု Base URL ဖြင့် ပြန်စမ်းပါ။

### ၁၈။ Release Build နှင့် Development Environment

| Setting | တာဝန် |
| --- | --- |
| Build Configuration = Release | Compilation Configuration |
| ASPNETCORE_ENVIRONMENT=Development | Runtime Environment နှင့် Environment အလိုက် Behavior |

Demo Endpoints စမ်းရန် Development သုံးထားသည်။ Release Build ဖြစ်ရုံဖြင့် Production Environment မဖြစ်ပါ။ ယခု Development Container ကို Public Network ပေါ် Publish မလုပ်ပါနှင့်။ Host Port ကို Loopback သာ Bind လုပ်ထားသည်။

### ၁၉။ Source ပြင်ပြီးနောက် Rebuild လုပ်ခြင်း

Local .cs File ပြင်ရုံဖြင့် Running Container မပြောင်းပါ။

```powershell
docker compose up --build --detach
```

restart က Source အသစ် Build မလုပ်ပေးပါ။ Environment File ပြောင်းထားလျှင် ပြန်ဖန်တီးပါ။

```powershell
docker compose up --detach --force-recreate api
```

### ၂၀။ ရပ်တန့်ခြင်းနှင့် Cleanup

ခဏရပ်ရန်နှင့် ပြန်စရန်—

```powershell
docker compose stop
docker compose start
```

ယခု Compose က စီမံထားသော API Container ကို ဖယ်ရန်—

```powershell
docker compose down
```

PostgreSQL သည် ဤ Compose ၏ Service မဟုတ်သဖြင့် ဆက် Run နေမည်။ External Network နှင့် ယခင် PostgreSQL Volume ကိုလည်း ဤ Command က မဖယ်ပါ။

### ၂၁။ Common Problems

| ပြဿနာ | စစ်ဆေးရန် |
| --- | --- |
| COPY File မတွေ့ | Root မှ Build လုပ်သလား၊ Path မှန်သလား။ |
| SDK Error | sdk:10.0 နှင့် global.json ကိုက်သလား။ |
| Network မတွေ့ | Shared Network ဖန်တီးထားသလား။ |
| Database Host မတွေ့ | Containers နှစ်ခု Network တူသလား။ |
| Connection Refused | PostgreSQL Ready လား၊ Port 5432 လား။ |
| Authentication Failed | authcourse_app Password မှန်သလား။ |
| Table မတွေ့ / Permission Denied | Docker Database တွင် Schema နှင့် Grants ရှိသလား။ |
| Container ချက်ချင်းရပ် | Logs တွင် Startup Validation Error ရှိသလား။ |
| HTTPS Redirect | Local Setting နှင့် Environment မှန်သလား။ |
| Code အသစ်မပေါ် | Image Rebuild လုပ်သလား။ |

Error စစ်ရန် Connection String အပြည့်ကို Log မထုတ်ပါနှင့်။

### ၂၂။ Git တွင် သိမ်းဆည်းခြင်း

သန့်ရှင်းသော Starting Point မှ Task Branch ခွဲပြီး ဤ Task ၏ ပြင်ဆင်မှုများကို သိမ်းပါ။ Branch ခွဲပြီးသားဆိုလျှင် ထပ်မခွဲပါနှင့်။

```powershell
git switch -c feature/api-containerization
git status
git add Dockerfile .dockerignore compose.yaml .gitignore
git add docker/api.env.example
git add src/AuthCourse.Api/Program.cs
git diff --staged
git diff --staged --check
```

api.env နှင့် တကယ့် Secrets မပါကြောင်း စစ်ပြီး—

```powershell
git commit -m "feat: containerize AuthCourse API"
git push -u origin feature/api-containerization
```

PR တွင် Build၊ Container Startup၊ Database Diagnostic၊ CRUD Checks နှင့် Secret Exclusion တို့အနက် တကယ်ပြီးစီးသည့် Evidence ကိုသာ ရေးပါ။

### ၂၃။ Exercises

**Exercise 1 — Host Port**

Mapping ကို 127.0.0.1:7081:8080 ပြောင်းပြီး Container ပြန်ဖန်တီးပါ။ Host Port နှင့် Application Internal Port ကို ရှင်းပြပါ။

**Exercise 2 — Database Address**

API Container တွင် 127.0.0.1:5433 မသုံးဘဲ authcourse-postgres:5432 သုံးရသည့် အကြောင်းရင်းကို ရှင်းပြပါ။

**Exercise 3 — Rebuild နှင့် Restart**

Response စာသားအသေးတစ်ခု ပြင်ပြီး Restart သာလုပ်ပါ။ နောက် Rebuild လုပ်ပါ။ Result ကွာခြားမှုကို မှတ်သားပါ။

### ၂၄။ Completion Checklist

- [ ] Chapter 34 အထိ Local Code ရှိသည်။
- [ ] Build Context မှ Local Secrets ဖယ်ထားသည်။
- [ ] SDK နှင့် Runtime Stage ခွဲထားသည်။
- [ ] Image Build အောင်မြင်သည်။
- [ ] API နှင့် Database Network တူသည်။
- [ ] API က authcourse_app Role ကို သုံးသည်။
- [ ] Database Container Name နှင့် Port 5432 သုံးသည်။
- [ ] Host မှ localhost:7080 ဖြင့် ချိတ်နိုင်သည်။
- [ ] Database နှင့် CRUD Requests အောင်မြင်သည်။
- [ ] Secret File ကို Git ထဲ မတင်ထားပါ။

### ၂၅။ Lab Summary

Dockerfile က Build နှင့် Run ပုံကို သတ်မှတ်သည်။ Compose က Port၊ Environment နှင့် Network ကို စီမံသည်။ Database Data ကို ယခင် Named Volume တွင် ဆက်လက်သိမ်းထားသည်။

ဤနမူနာကို Docker Build နှင့် Runtime စမ်းသပ်ထားခြင်း မရှိသေးပါ။ မိမိ Local Environment တွင် Checklist အတိုင်း အတည်ပြုပါ။

နောက်သင်ခန်းစာမှာ **Chapter 35 — Authentication နဲ့ Authorization ကွာခြားချက်** ဖြစ်သည်။

### References

- [Microsoft Learn — ASP.NET Core Docker Images](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-10.0)
- [Docker Docs — Multi-stage Builds](https://docs.docker.com/build/building/multi-stage/)
- [Docker Docs — Bridge Networks](https://docs.docker.com/engine/network/drivers/bridge/)
- [Docker Docs — Environment Variables](https://docs.docker.com/compose/how-tos/environment-variables/set-environment-variables/)

---

[ယခင်သင်ခန်းစာ — Git Lab 03](./35-01-GitLab%2003.md) | [Table of Contents](./00-Tableof_Contents.md)
