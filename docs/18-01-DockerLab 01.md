## Docker Lab 01 — Fundamentals & Database Environment

သင်ခန်းစာ ၁၇ အပြီး သတ်မှတ်ထားတဲ့ Docker Lab ကို စမယ်။

ဒီ Lab ပြီးရင် **Docker PostgreSQL ကို သီးခြား Run၊ Windows pgAdmin ကနေ ချိတ်၊ AuthCourse Schema ထည့်ပြီး Container ပြန်ဖန်တီးလည်း Data ကျန်နေကြောင်း စမ်းနိုင်မယ်။**

အသုံးပြုမယ့်အမည်တွေ—

| အရာ                      | သတ်မှတ်မယ့်တန်ဖိုး     |
| ------------------------ | ---------------------- |
| Image                    | `postgres:17`          |
| Container                | `authcourse-postgres`  |
| Named Volume             | `authcourse_pg17_data` |
| Database                 | `authcourse`           |
| Windows က ချိတ်မယ့် Port | `5433`                 |
| Container အတွင်း Port    | `5432`                 |

`postgres:17` ကို ဒီ Lab အတွက် Major Version တိတိကျကျ ရွေးထားတာပါ။ Windows PostgreSQL Version နဲ့ တူဖို့ မလိုပါဘူး။ ဒီမှာ သီးခြား Database အသစ်ဖန်တီးမှာပါ။

### ၁။ Concept — Docker ဆိုတာဘာလဲ

Docker က Application နဲ့ လိုအပ်တဲ့ Runtime / Libraries တွေကို **Image** အဖြစ် ထုပ်ပိုးပြီး **Container** အဖြစ် Run နိုင်စေတဲ့ Technology ပါ။

PostgreSQL အတွက်—

- Installer အသစ် Run စရာမလိုဘဲ Image ယူနိုင်တယ်။
- Version သတ်မှတ်ပြီး Container စနိုင်တယ်။
- Port နဲ့ Data Storage သီးခြားပေးနိုင်တယ်။
- Team က တူညီတဲ့ Setup ကို ပြန်အသုံးပြုနိုင်တယ်။

ဒါပေမယ့် Docker ထည့်လိုက်တာနဲ့ Database Backup၊ Password Security နဲ့ Production Operations တွေ အလိုအလျောက်ပြည့်စုံသွားတာ မဟုတ်ပါဘူး။

### ၂။ Architecture — Docker Desktop၊ CLI နဲ့ Engine

| Component      | တာဝန်                                                        |
| -------------- | ------------------------------------------------------------ |
| Docker CLI     | `docker ...` Commands လက်ခံခြင်း                             |
| Docker Engine  | Images၊ Containers၊ Networks နဲ့ Volumes စီမံခြင်း           |
| Docker Desktop | Windows မှာ Engine နဲ့ Tools အသုံးပြုနိုင်အောင် စီမံပေးခြင်း |
| Registry       | Images သိမ်းထားတဲ့နေရာ၊ ဥပမာ Docker Hub                      |

ဒီ Lab မှာ Linux PostgreSQL Image သုံးမယ်။ Windows Docker Desktop က Linux Environment မှာ အဲဒီ Container ကို Run ပေးမယ်။

**Docker Desktop မှာ Linux Containers Mode ဖြစ်ရမယ်။**

### ၃။ Image နဲ့ Container

| Image                           | Container                               |
| ------------------------------- | --------------------------------------- |
| Run ဖို့ပြင်ဆင်ထားတဲ့ Package   | Image ကနေ ဖန်တီးထားတဲ့ Runtime Instance |
| ဥပမာ `postgres:17`              | ဥပမာ `authcourse-postgres`              |
| Container အများကြီး ဖန်တီးနိုင် | ကိုယ်ပိုင် Settings နဲ့ Lifecycle ရှိ   |

**Image Download လုပ်တာနဲ့ PostgreSQL စမသွားသေးပါဘူး။** Container Run လုပ်မှ စတယ်။

Container မှာ ကိုယ်ပိုင် Filesystem နဲ့ Network Environment ရှိတယ်။ Persistent Data အတွက် Storage Mount ကို သီးခြားပေးနိုင်တယ်။ [Docker Docs](https://docs.docker.com/engine/containers/run/?utm_source=chatgpt.com)

### ၄။ Port Mapping

ဒီ Lab ရဲ့ ဆက်သွယ်ပုံ—

```text
Windows pgAdmin → 127.0.0.1:5433 → Container PostgreSQL:5432
```

| PostgreSQL                  | Windows က ချိတ်မယ့် Port    |
| --------------------------- | --------------------------- |
| လက်ရှိ Windows Installation | လက်ရှိ Port၊ ပုံမှန် `5432` |
| Docker PostgreSQL           | `5433`                      |

Docker Mapping ကို—

```text
127.0.0.1:5433:5432
```

လို့ သတ်မှတ်မယ်။

- `127.0.0.1` → ကိုယ့်စက်ကနေသာ ချိတ်ဖို့
- ပထမ `5433` → Windows Host Port
- နောက် `5432` → Container Port

Host IP မသတ်မှတ်ဘဲ Publish လုပ်ရင် အခြား Network Interfaces တွေမှာပါ Port ဖွင့်နိုင်တာကြောင့် Local Lab အတွက် Loopback Address ကို Explicit သုံးထားတာပါ။ [Docker Docs](https://docs.docker.com/engine/network/port-publishing/?utm_source=chatgpt.com)

### ၅။ Docker Engine အလုပ်လုပ်မလုပ် စစ်မယ်

Docker Desktop ဖွင့်ထားပါ။

PowerShell မှာ—

```powershell
docker version
```

Run ပါ။ **Client နဲ့ Server** အချက်အလက်တွေ ရသင့်တယ်။

ပြီးရင်—

```powershell
docker info --format '{{.OSType}}'
```

Result—

```text
linux
```

ဖြစ်သင့်တယ်။

Client ပဲပေါ်ပြီး Server Connection Error ဖြစ်ရင် Docker Desktop / Engine Ready ဖြစ်မဖြစ် စစ်ပါ။

လက်ရှိ Containers စစ်မယ်—

```powershell
docker ps -a
```

အမည်တူ `authcourse-postgres` ရှိပြီးသားဆိုရင် အခု `docker run` ထပ်မလုပ်ခင် အဲဒီ Container က ဘာအတွက်လဲ စစ်ပါ။

### ၆။ PostgreSQL Image ယူမယ်

```powershell
docker pull postgres:17
```

ဒီ Command က Docker Hub ကနေ `postgres:17` Image ယူတယ်။

စစ်ဖို့—

```powershell
docker image ls postgres
```

`postgres` နဲ့ Tag `17` တွေ့ရမယ်။

**`17` Tag က Major Version ကို သတ်မှတ်ထားတာဖြစ်ပြီး အမြဲတူညီတဲ့ Image Bytes လို့ မဆိုလိုပါဘူး။** နောက် Patch Updates ရှိနိုင်တယ်။ Production Image Pinning ကို နောက် Lab မှာ သင်မယ်။

### ၇။ Local Environment File ရေးမယ်

PowerShell ကို Project Root မှာထားပါ—

```powershell
cd D:\Developer\AuthCourse
```

Folder မရှိသေးရင် `docker` Folder ဖန်တီးပါ—

```powershell
New-Item -ItemType Directory -Path docker -Force
```

Editor နဲ့ **`docker/.env`** File ဖန်တီးပြီး—

```dotenv
POSTGRES_DB=authcourse
POSTGRES_USER=authcourse_admin
POSTGRES_PASSWORD=REPLACE_WITH_YOUR_LOCAL_PASSWORD
```

ထည့်ပါ။

Password ကို ကိုယ်တိုင်သတ်မှတ်တဲ့ Local Password နဲ့ အစားထိုးပါ။ ဒီ `docker run --env-file` ပုံစံအတွက် Values ကို Quotes မပတ်ဘဲ တစ်ကြောင်းစီရေးပါ။

ဒီ Official Image မှာ `POSTGRES_USER` က Initialization အတွက် Superuser ဖန်တီးပေးတာဖြစ်တယ်။ **နောက် API က ဒီ Admin Role ကို မသုံးဘဲ သီးခြား Application Role သုံးမယ်။**

Environment File က Secret Vault မဟုတ်ပါဘူး။ Docker Access ရှိသူက Container Configuration ကို ကြည့်နိုင်တယ်။ Production Secrets ကို နောက် Lab မှာ သီးခြားစီမံမယ်။

### ၈။ `.env` က Git ထဲ မပါကြောင်း စစ်မယ်

Project Root မှာ—

```powershell
git check-ignore -v docker/.env
```

Run ပါ။

Git Lab 01 က—

```gitignore
.env
.env.*
!.env.example
```

Rules ရှိရင် Ignore ဖြစ်ကြောင်း ပြသင့်တယ်။

ပြီးရင် Team အတွက် **`docker/.env.example`** ဖန်တီးနိုင်တယ်—

```dotenv
POSTGRES_DB=authcourse
POSTGRES_USER=authcourse_admin
POSTGRES_PASSWORD=replace-me
```

`.env.example` မှာ Real Password မထည့်ပါနဲ့။

### ၉။ Named Volume ဖန်တီးမယ်

```powershell
docker volume create authcourse_pg17_data
```

ဒီ Command က Docker စီမံပေးတဲ့ Persistent Storage Volume ဖန်တီးတယ်။

စစ်ဖို့—

```powershell
docker volume inspect authcourse_pg17_data
```

Volume ထဲမှာ PostgreSQL Data Files သိမ်းမယ်။ Container ကိုဖျက်လည်း Named Volume ကို သီးခြားမဖျက်သရွေ့ ဆက်ရှိနိုင်တယ်။ [Docker Docs](https://docs.docker.com/engine/storage/volumes/?utm_source=chatgpt.com)

ဒီ Lab က `postgres:17` အတွက် Data Directory—

```text
/var/lib/postgresql/data
```

ကို Mount လုပ်မယ်။ **PostgreSQL Official Image 18+ မှာ Data Directory Layout ပြောင်းထားတာကြောင့် Tag ကို ကိုယ့်ဘာသာ `18` / `latest` ပြောင်းပြီး ဒီ Mount Path ကို ဆက်မသုံးပါနဲ့။** [Docker Hub](https://hub.docker.com/_/postgres?tab=description&utm_source=chatgpt.com)

### ၁၀။ PostgreSQL Container Run မယ်

**Project Root မှာ Run ပါ—**

```powershell
docker run --name authcourse-postgres --env-file ./docker/.env -p 127.0.0.1:5433:5432 --mount type=volume,source=authcourse_pg17_data,target=/var/lib/postgresql/data -d postgres:17
```

Command တစ်ပိုင်းချင်း—

| အပိုင်း               | အလုပ်လုပ်ပုံ                      |
| --------------------- | --------------------------------- |
| `docker run`          | Container အသစ်ဖန်တီးပြီး စတင်     |
| `--name`              | Container အမည်ပေး                 |
| `--env-file`          | Environment Variables ဖိုင်ကနေဖတ် |
| `-p`                  | Host / Container Port Mapping     |
| `--mount type=volume` | Named Volume ချိတ်                |
| `source=...`          | Volume အမည်                       |
| `target=...`          | Container အတွင်း Data Path        |
| `-d`                  | Background မှာ Run                |
| `postgres:17`         | အသုံးပြုမယ့် Image                |

Output မှာ Container ID ရမယ်။

**အခု Command ကို Container စချင်တိုင်း ထပ်မ Run ပါနဲ့။** နောက်တစ်ခါ စချင်ရင် `docker start` သုံးမယ်။

### ၁၁။ Ready ဖြစ်မဖြစ် စစ်မယ်

```powershell
docker ps
```

Container Running ဖြစ်ကြောင်း စစ်ပါ။

နောက်—

```powershell
docker logs --tail 50 authcourse-postgres
```

မှာ—

```text
database system is ready to accept connections
```

လို Message ကို တွေ့နိုင်တယ်။

Database Readiness စစ်ဖို့—

```powershell
docker exec authcourse-postgres pg_isready -U authcourse_admin -d authcourse
```

Result မှာ—

```text
accepting connections
```

ဖြစ်သင့်တယ်။

`docker exec` က **Run နေတဲ့ Container အတွင်း Command တစ်ခု ထပ်လုပ်ပေးတာ** ဖြစ်တယ်။ Container အသစ်ဖန်တီးတာ မဟုတ်ပါဘူး။

ဒီ Readiness Check က Windows ကနေ Password နဲ့ ချိတ်နိုင်ကြောင်း အပြည့်မစစ်သေးပါဘူး။ အဲဒါကို pgAdmin နဲ့ ဆက်စစ်မယ်။

### ၁၂။ Windows pgAdmin ကနေ ချိတ်မယ်

pgAdmin → **Servers → Register → Server**

**General**

```text
Name: AuthCourse - Docker 5433
```

**Connection**

| Field                | Value                                    |
| -------------------- | ---------------------------------------- |
| Host                 | `127.0.0.1`                              |
| Port                 | `5433`                                   |
| Maintenance Database | `authcourse`                             |
| Username             | `authcourse_admin`                       |
| Password             | `docker/.env` မှာ သတ်မှတ်ထားတဲ့ Password |

Save လုပ်ပြီး ချိတ်ပါ။

**Windows PostgreSQL Connection ကို ဆက်ထားပါ။** Server Entries နှစ်ခုကို Label သီးခြားပေးထားလို့ ခွဲသိနိုင်မယ်။

Docker Database ရဲ့ Query Tool မှာ—

```sql
SELECT
    current_database() AS database_name,
    current_user AS database_user,
    inet_server_port() AS server_port,
    version() AS server_version;
```

Run ပါ။

Result မှာ—

```text
database_name = authcourse
database_user = authcourse_admin
server_port   = 5432
```

ဖြစ်နိုင်တယ်။

**pgAdmin မှာ `5433` ထည့်ပေမယ့် SQL က `5432` ပြတာ ပုံမှန်ပါ။** SQL က Container အတွင်း PostgreSQL နားထောင်နေတဲ့ Port ကို ပြတာဖြစ်တယ်။

### ၁၃။ AuthCourse Schema ထည့်မယ်

Docker `authcourse` Database ထဲမှာ—

```sql
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
ORDER BY table_name;
```

နဲ့ လက်ရှိ Tables စစ်ပါ။

Database အသစ်ဖြစ်ပြီး Tables မရှိသေးရင် သင်ခန်းစာ ၁၇ က—

```text
database/001_initial_schema.sql
```

ကို Docker Database ရဲ့ Query Tool မှာ ဖွင့်ပြီး Run ပါ။

နောက် Tables လေးခု စစ်ပါ—

```sql
SELECT table_name
FROM information_schema.tables
WHERE table_schema = 'public'
  AND table_name IN
  (
      'users',
      'user_sessions',
      'refresh_tokens',
      'password_reset_tokens'
  )
ORDER BY table_name;
```

**Windows Database ထဲက Data အလိုအလျောက် ကူးလာတာ မဟုတ်ပါဘူး။** တူညီတဲ့ Schema Script ကို Database အသစ်မှာ Apply လုပ်တာပါ။

### ၁၄။ Data Persistence စမ်းမယ်

Fake Auth Accounts မထည့်ဘဲ Lab Marker Table တစ်ခုသုံးမယ်။

Docker Database မှာ—

```sql
CREATE TABLE public.docker_lab_marker
(
    id INTEGER PRIMARY KEY,
    message TEXT NOT NULL
);

INSERT INTO public.docker_lab_marker (id, message)
VALUES (1, 'Volume persistence works');
```

စစ်ပါ—

```sql
SELECT *
FROM public.docker_lab_marker;
```

နောက် PowerShell မှာ—

```powershell
docker stop authcourse-postgres
```

Container ရပ်မယ်။ pgAdmin Connection ပြတ်နိုင်တယ်။

ပြန်စပါ—

```powershell
docker start authcourse-postgres
```

Ready ဖြစ်ကြောင်းစစ်ပြီး pgAdmin Reconnect လုပ်ပါ။

```sql
SELECT *
FROM public.docker_lab_marker;
```

Row ဆက်ရှိရမယ်။

**Stop / Start သာစမ်းခြင်းက Volume ရဲ့ အကျိုးကို အပြည့်မပြသေးပါဘူး။** Container Writable Layer လည်း Stop / Start မှာ မပျောက်လို့ပါ။ အခု Container ကို ပြန်ဖန်တီးပြီး ပိုတိကျစွာ စမ်းမယ်။

### ၁၅။ Container ပြန်ဖန်တီးပြီး စမ်းမယ်

အောက်ပါ Commands က **ဒီ Lab ရဲ့ `authcourse-postgres` Container ကိုပဲ** ရပ်ပြီး ဖယ်မယ်။ Named Volume ကို မဖယ်ပါဘူး။

```powershell
docker stop authcourse-postgres
```

```powershell
docker rm authcourse-postgres
```

Volume ရှိနေကြောင်း စစ်ပါ—

```powershell
docker volume inspect authcourse_pg17_data
```

ပြီးရင် **မူလ Image၊ Volume နဲ့ Settings အတိုင်း** ပြန်ဖန်တီးပါ—

```powershell
docker run --name authcourse-postgres --env-file ./docker/.env -p 127.0.0.1:5433:5432 --mount type=volume,source=authcourse_pg17_data,target=/var/lib/postgresql/data -d postgres:17
```

Ready ဖြစ်ပြီး pgAdmin Reconnect လုပ်ပါ—

```sql
SELECT *
FROM public.docker_lab_marker;
```

Row ဆက်ရှိရမယ်။ Auth Tables လည်း ဆက်ရှိမယ်။

**Container အသစ်ဖြစ်ပေမယ့် Database Data ကို မူလ Named Volume ကနေ ပြန်ယူနေတာပါ။**

### ၁၆။ Environment Variables ရဲ့ အရေးကြီးတဲ့အချက်

Official PostgreSQL Image ရဲ့ Initialization Variables တွေက **Data Directory အလွတ်ကို ပထမဆုံး Initialize လုပ်တဲ့အခါ** အသုံးပြုတာပါ။

ဒါကြောင့် Data ရှိပြီးသား Volume ကို ပြန်ချိတ်တဲ့အခါ—

- `.env` ထဲ Password ပြောင်းရုံနဲ့ Database Password မပြောင်းဘူး။
- `POSTGRES_DB` ပြောင်းရုံနဲ့ Existing Database ကို Rename မလုပ်ဘူး။
- `POSTGRES_USER` ပြောင်းရုံနဲ့ Existing Role အသစ်မဖြစ်ဘူး။

Existing Database ကို ပြင်ချင်ရင် သင့်တော်တဲ့ SQL / Administration Commands သုံးရမယ်။

**Password မကိုက်လို့ Data Volume ကို ဖျက်ပြီး ပြန်စတာကို ပထမဆုံးဖြေရှင်းနည်းအဖြစ် မသုံးပါနဲ့။**

### ၁၇။ Container Lifecycle Commands

ဒီ Commands တွေက Project Folder ဘယ်မှာရှိရှိ Run နိုင်တယ်။ `--env-file` ပါတဲ့ `docker run` ကတော့ Relative Path မှန်ဖို့ Project Root မှာ Run ထားတာပါ။

| Command                                     | တာဝန်                          |
| ------------------------------------------- | ------------------------------ |
| `docker ps`                                 | Running Containers ကြည့်       |
| `docker ps -a`                              | Stopped ပါအပါအဝင် ကြည့်        |
| `docker stop authcourse-postgres`           | Container ကို ရပ်              |
| `docker start authcourse-postgres`          | ရှိပြီးသား Container ကို ပြန်စ |
| `docker restart authcourse-postgres`        | ရပ်ပြီး ပြန်စ                  |
| `docker logs --tail 50 authcourse-postgres` | Logs နောက်ဆုံးပိုင်းကြည့်      |
| `docker port authcourse-postgres`           | Port Mapping ကြည့်             |
| `docker rm authcourse-postgres`             | Stopped Container ဖယ်          |

Lab Data ကို ထိန်းထားချင်လို့ **Volume Delete၊ Volume Prune နဲ့ Docker Desktop Reset မလုပ်ပါနဲ့။** Volume က Backup မဟုတ်သေးပါဘူး။ Backup / Restore ကို Production Lab မှာ သင်မယ်။

### ၁၈။ Windows PostgreSQL နဲ့ Docker PostgreSQL

| အချက်           | Windows Installation              | Docker Container              |
| --------------- | --------------------------------- | ----------------------------- |
| Run ပုံ         | Windows Service                   | Docker Engine က Container Run |
| Host Port       | လက်ရှိ Port၊ ပုံမှန် `5432`       | ဒီ Lab မှာ `5433`             |
| Data Location   | Windows PostgreSQL Data Directory | Docker Named Volume           |
| Version         | Installed Version                 | Image Tag နဲ့ ရွေး            |
| pgAdmin         | ချိတ်နိုင်                        | ချိတ်နိုင်                    |
| API အသုံးပြုမှု | Npgsql နဲ့ချိတ်                   | Npgsql နဲ့ချိတ်               |
| Data မျှဝေမှု   | သီးခြား Database                  | သီးခြား Database              |

နောက် API ကို Windows ပေါ်ကနေ Docker Database ဆီ ချိတ်ရင်—

```text
Host=127.0.0.1;Port=5433;Database=authcourse;...
```

သုံးမယ်။

နောက် API ကို Container ထဲ ပြောင်းတဲ့အခါတော့ Connection Address ပြောင်းမယ်။ **Container ထဲက `localhost` က အဲဒီ Container ကိုယ်တိုင်** ဖြစ်လို့ Windows Database သို့မဟုတ် အခြား Container ကို အလိုအလျောက် ရည်ညွှန်းတာ မဟုတ်ပါဘူး။ Networking ကို Lab 02 မှာ ဆက်သင်မယ်။

### ၁၉။ Git မှာ ဘာတွေသိမ်းမလဲ

| File                              | Commit လုပ်မလား              |
| --------------------------------- | ---------------------------- |
| `docker/.env`                     | မလုပ်                        |
| `docker/.env.example`             | လုပ်                         |
| `database/001_initial_schema.sql` | လုပ်                         |
| README Docker Setup Instructions  | လုပ်                         |
| PostgreSQL Data Files             | မလုပ်                        |
| Real Database Backup              | ပုံမှန် Source Repo ထဲ မထည့် |

`docker/.env.example` နဲ့ README ကို ပြင်ပြီးရင် Project Root မှာ—

```powershell
git status
```

```powershell
git add docker/.env.example README.md
```

```powershell
git diff --cached
```

Secrets မပါကြောင်း စစ်ပြီး—

```powershell
git commit -m "docs: add Docker PostgreSQL setup instructions"
```

လုပ်နိုင်တယ်။

README ကို မပြင်ထားသေးရင် အရင် Setup Instructions ထည့်ပါ။ ဒီ Lab မှာ Dockerfile / Compose File မလိုသေးပါဘူး။

### ၂၀။ Common Errors

| Error                              | စစ်ရန်                                                          |
| ---------------------------------- | --------------------------------------------------------------- |
| Cannot connect to Docker daemon    | Docker Desktop Ready ဖြစ်လား                                    |
| Linux Image Run မရ                 | Linux Containers Mode ဖြစ်လား                                   |
| Container name already in use      | `docker ps -a` စစ်၊ Existing Container ကို Start လုပ်ဖို့လိုလား |
| Port already allocated             | `5433` ကို အခြား App / Container သုံးနေလား                      |
| Container ချက်ချင်းပိတ်            | `docker logs` ကြည့်၊ `.env` နဲ့ Mount စစ်                       |
| Password authentication failed     | Existing Volume ထဲက မူလ Password နဲ့ ကိုက်လား                   |
| pgAdmin က Windows Database ဆီရောက် | Connection Label နဲ့ Host Port `5433` စစ်                       |
| Schema already exists              | Script ကို Apply လုပ်ပြီးသားလား စစ်                             |
| Data မမြင်ရ                        | Volume အမည်၊ Database နဲ့ Container မှန်လား                     |
| Host Port `5433`၊ SQL က `5432` ပြ  | ပုံမှန် Port Mapping အပြုအမူ                                    |

### ၂၁။ Practical Exercise နဲ့ Checklist

- [ ] Docker Engine က Linux Containers Run နိုင်တယ်။
- [ ] `postgres:17` Image ရှိတယ်။
- [ ] `docker/.env` ကို Git Ignore လုပ်ထားတယ်။
- [ ] Container က `127.0.0.1:5433` မှာ Publish ဖြစ်တယ်။
- [ ] Windows PostgreSQL Connection ဆက်အလုပ်လုပ်တယ်။
- [ ] pgAdmin က Docker Database ချိတ်နိုင်တယ်။
- [ ] AuthCourse Tables လေးခုရှိတယ်။
- [ ] Stop / Start ပြီး Marker Data ရှိတယ်။
- [ ] Container ပြန်ဖန်တီးပြီးလည်း Marker Data ရှိတယ်။

**နားလည်မှုစစ်ပါ—**

1. `docker run` နဲ့ `docker start` ဘာကွာသလဲ။
2. `5433:5432` မှာ ဘယ်တစ်ခုက Windows Port လဲ။
3. Container ဖယ်ပြီး Data ဆက်ရှိတာ ဘာကြောင့်လဲ။
4. `.env` Password ပြောင်းပြီး Container ပြန်ဖန်တီးရုံနဲ့ Existing Database Password ပြောင်းမလား။

<details>
<summary>လေ့ကျင့်ခန်း အဖြေကြည့်ရန်</summary>

1. `run` က Container အသစ်ဖန်တီးပြီး စတယ်။ `start` က ရှိပြီးသား Container ကို စတယ်။
2. ရှေ့က `5433`။
3. မူလ Named Volume ကို ဆက်ချိတ်ထားလို့ပါ။
4. မပြောင်းပါဘူး။ Initialization Variables က Existing Database Password ကို Update မလုပ်ပေးပါဘူး။

</details>
