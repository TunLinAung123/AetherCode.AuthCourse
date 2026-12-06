# **Docker Basic — အခြေခံမှစ၍ လေ့လာခြင်း**

Docker ကို လေ့လာတဲ့အခါ `docker run`, `docker build` စတဲ့ Command တွေကို အလွတ်ကျက်တာထက် **Docker ကို ဘာကြောင့် တီထွင်ခဲ့တာလဲ၊ နောက်ကွယ်မှာ ဘယ်လိုအလုပ်လုပ်သလဲ** ဆိုတာကို အရင်နားလည်ထားဖို့ အရေးကြီးပါတယ်။

ASP.NET Core Web API၊ PostgreSQL နဲ့ React တို့ကို အသုံးပြုပြီး Software Development လုပ်တဲ့အခါ လက်တွေ့အသုံးချနိုင်မယ့် ပုံစံနဲ့ ရှင်းပြသွားပါမယ်။

## **1. Docker ဆိုတာဘာလဲ**

Docker ဆိုတာ Application တွေကို သူတို့အလုပ်လုပ်ဖို့ လိုအပ်တဲ့ Runtime၊ Dependencies၊ Libraries နဲ့ Environment တို့ကို စုစည်းပြီး **Container** လို့ခေါ်တဲ့ သီးခြား Environment တစ်ခုအတွင်းမှာ တည်ဆောက်၊ ဖြန့်ဝေ၊ Run လုပ်နိုင်စေတဲ့ Platform တစ်ခုဖြစ်ပါတယ်။

Docker ကို နားလည်ဖို့ Docker မသုံးခင် အခြေအနေကို အရင်ကြည့်ကြမယ်။

### **1.1 Docker မသုံးဘဲ Application တစ်ခု Run ခြင်း**

ဥပမာ ကိုယ်က အောက်ပါ Technology တွေနဲ့ Project တစ်ခု ရေးထားတယ်ဆိုပါစို့။

- Backend — ASP.NET Core .NET 10
- Database — PostgreSQL
- Frontend — React
- Cache — Redis

### **Traditional Development Environment**

ASP.NET Core API

React Frontend

PostgreSQL

Redis

.NET Runtime / Node.js / Dependencies

Windows Operating System

&#x20;Physical Computer

ဒီ Project ကို ကိုယ့်ကွန်ပျူတာမှာ Run ဖို့ လိုအပ်တဲ့ Software တွေ အကုန် Install လုပ်ထားရမယ်။

တခြား Developer တစ်ယောက်ဆီ Project ပေးလိုက်ရင်လည်း သူ့ကွန်ပျူတာမှာ အဲ့ဒီ Software တွေ ထပ်ပြီး Install လုပ်ရမယ်။

ဒီအခါ ပြဿနာတွေ ဖြစ်လာနိုင်ပါတယ်။

| ကိုယ့်စက်       | တခြား Developer စက်       |
| --------------- | ------------------------- |
| .NET 10         | .NET 8                    |
| PostgreSQL 17   | PostgreSQL 16             |
| Node.js 24      | Node.js 22                |
| Windows 11      | Ubuntu                    |
| Port 5432 အားနေ | Port 5432 အသုံးပြုထားပြီး |

ကိုယ့်စက်မှာ အဆင်ပြေပေမဲ့ တခြားစက်မှာ Run မရတာမျိုး ဖြစ်လာနိုင်ပါတယ်။

Software Development မှာ ဒါကို **Environment Inconsistency** လို့ ခေါ်ပါတယ်။

Developer တွေကြားမှာ နာမည်ကြီးတဲ့ စကားတစ်ခုလည်း ရှိပါတယ်။

> It works on my machine.

ကိုယ့်စက်မှာတော့ အလုပ်လုပ်တယ်၊ တခြားစက်မှာတော့ ဘာဖြစ်လို့ အလုပ်မလုပ်မှန်းမသိဘူး ဆိုတဲ့သဘောပါ။

### **1.2 Docker သုံးပြီး Application Run ခြင်း**

### **Docker Development Environment**

API Container

ASP.NET Core API

.NET 10 Runtime

Frontend Container

React Frontend

Web Server

Database Container

PostgreSQL

DB Dependencies

Cache Container

Redis

Redis Dependencies

Docker Engine

Host OS / Linux Environment

&#x20;Physical Computer

Docker သုံးလိုက်တဲ့အခါ Application တစ်ခုချင်းစီဟာ သူ့အတွက် လိုအပ်တဲ့ Environment နဲ့အတူ Container တစ်ခုစီမှာ Run နိုင်ပါတယ်။

ဥပမာ PostgreSQL ကို Windows မှာ တိုက်ရိုက် Install မလုပ်ဘဲ Docker Container အနေနဲ့ Run ထားနိုင်ပါတယ်။

တစ်ချိန်တည်းမှာပဲ PostgreSQL 16၊ PostgreSQL 17 တို့ကို သီးခြား Container တွေအဖြစ် Run ထားနိုင်ပါတယ်။

ဒါကြောင့် Docker ရဲ့ အဓိက ရည်ရွယ်ချက်တွေကတော့ —

- **Consistency** — Environment တူညီစေခြင်း
- **Isolation** — Application တစ်ခုနဲ့တစ်ခု သီးခြားထားနိုင်ခြင်း
- **Portability** — Compatible ဖြစ်တဲ့ အခြားစက်တွေဆီ အလွယ်တကူ ရွှေ့ပြောင်းနိုင်ခြင်း
- **Reproducibility** — တူညီသော Environment ကို ပြန်လည်တည်ဆောက်နိုင်ခြင်း
- **Deployment** — Application ဖြန့်ဝေခြင်း ပိုမိုလွယ်ကူစေခြင်း

တို့ပဲ ဖြစ်ပါတယ်။

## **2. Docker Container နဲ့ Virtual Machine က ဘာကွာသလဲ**

Docker Container ကို Virtual Machine (VM) နဲ့ ရောထွေးပြီး နားလည်တတ်ကြပါတယ်။ နှစ်ခုစလုံးက သီးခြား Environment တွေ ဖန်တီးပေးနိုင်ပေမဲ့ အလုပ်လုပ်ပုံ မတူပါဘူး။

### **Virtual Machine**

App A

Libraries

Guest OS

App B

Libraries

Guest OS

Hypervisor

Host OS

Hardware

### **Docker Container**

App A

Libraries

App B

Libraries

Docker Engine

Shared Linux Kernel

Hardware

Linux Host ပေါ်ရှိ VM နှင့် Container တည်ဆောက်ပုံကို အလွယ်တကူ နားလည်စေရန် ဖော်ပြထားခြင်းဖြစ်သည်။

### **Virtual Machine**

Virtual Machine တစ်ခုစီမှာ ကိုယ်ပိုင် Guest Operating System နဲ့ Kernel ရှိပါတယ်။

ဥပမာ Windows Computer တစ်လုံးမှာ VMware သုံးပြီး Ubuntu သုံးလုံး Run ထားတယ်ဆိုရင် Ubuntu တစ်လုံးစီအတွက် RAM၊ CPU၊ Storage စတာတွေ အသုံးပြုရပါမယ်။

### **Docker Container**

Container တစ်ခုစီအတွက် Operating System အပြည့်အစုံ Run စရာမလိုပါဘူး။ Containers တွေက သက်ဆိုင်ရာ Host Environment ရဲ့ Kernel ကို မျှဝေသုံးစွဲပါတယ်။

Linux Container တွေမှာ Linux ရဲ့ Namespaces နဲ့ Control Groups (cgroups) စတဲ့ နည်းပညာတွေကို အသုံးပြုပြီး Process Isolation နဲ့ Resource Management လုပ်ပေးပါတယ်။

| အချက်                | Virtual Machine         | Docker Container              |
| -------------------- | ----------------------- | ----------------------------- |
| Operating System     | Guest OS သီးခြားပါဝင်   | Kernel မျှဝေအသုံးပြု          |
| Storage              | ပုံမှန်အားဖြင့် ပိုများ | ပုံမှန်အားဖြင့် ပိုနည်း       |
| RAM Usage            | ပိုများတတ်              | ပိုနည်းတတ်                    |
| Startup Time         | စက္ကန့်မှ မိနစ်အထိ      | များသောအားဖြင့် စက္ကန့်ပိုင်း |
| Isolation            | Hardware virtualization | OS-level isolation            |
| Performance Overhead | ပိုများနိုင်            | ပိုနည်းနိုင်                  |
| Deployment           | ပိုလေးလံ                | ပိုမိုလွယ်ကူ                  |

Container ဖြစ်လို့ Application Performance အမြဲတမ်း ပိုမြန်သွားတာမျိုးတော့ မဟုတ်ပါဘူး။ အဓိကအားသာချက်က Environment နဲ့ Resource Management ပိုမိုထိရောက်လာတာပါ။

### **Windows မှာ Docker ဘယ်လိုအလုပ်လုပ်သလဲ**

Windows မှာ Linux Container တွေ Run ဖို့ Linux Kernel လိုအပ်ပါတယ်။ Docker Desktop မှာ WSL 2 Backend ကို အသုံးပြုနိုင်ပါတယ်။&#x20;

[image](https://www.google.com/s2/favicons?domain=https://docs.docker.com&sz=32)

Docker Docs+1

API

Container

PostgreSQL

Container

Redis

Container

Docker Engine

WSL 2 — Linux Kernel

Windows 11

Physical Computer

## **3. Docker ရဲ့ အဓိက Components များ**

Docker ကို နားလည်ဖို့ အောက်ပါ Terms တွေကို သေသေချာချာ သိထားဖို့ လိုပါတယ်။

| Component        | အဓိပ္ပာယ်                                                      |
| ---------------- | -------------------------------------------------------------- |
| Docker Desktop   | Docker ကို Desktop Computer မှာ အသုံးပြုနိုင်စေတဲ့ Application |
| Docker Engine    | Images၊ Containers စတာတွေကို စီမံပေးတဲ့ Core System            |
| Docker CLI       | Command Line မှတစ်ဆင့် Docker ကို ခိုင်းစေနိုင်တဲ့ Tool        |
| Docker Image     | Application နဲ့ Environment ထုပ်ပိုးထားတဲ့ Template            |
| Docker Container | Image ကနေ ဖန်တီးထားတဲ့ Instance                                |
| Dockerfile       | Image တည်ဆောက်ရန် Instructions ပါဝင်တဲ့ File                   |
| Docker Registry  | Images တွေ သိမ်းဆည်း၊ ဖြန့်ဝေတဲ့ Service                       |
| Docker Volume    | Persistent Data သိမ်းဆည်းရာ Storage                            |
| Docker Network   | Containers တွေအကြား ဆက်သွယ်မှုစနစ်                             |
| Docker Compose   | Containers အများအပြားကို Configuration တစ်ခုနဲ့ စီမံတဲ့ Tool   |

တစ်ခုချင်းစီကို ဆက်ပြီး လေ့လာကြမယ်။

## **4. Docker Image ဆိုတာဘာလဲ**

Docker Image ဆိုတာ Application တစ်ခုကို Run ဖို့ လိုအပ်တဲ့ Files၊ Runtime၊ Libraries နဲ့ Default Configuration တွေ ထုပ်ပိုးထားတဲ့ Read-only Template တစ်ခုဖြစ်ပါတယ်။

ဥပမာ —

## **PostgreSQL Image**

PostgreSQL Application Files

Dependencies & Libraries

Linux User-space Files

Default Startup Configuration

Image ထဲမှာ သီးခြား Linux Kernel တစ်ခု ပါဝင်နေတာ မဟုတ်ပါဘူး။

PostgreSQL Image ကို Download ဆွဲထားရင် PostgreSQL Container တစ်ခု ဖန်တီးဖို့ လိုအပ်တဲ့ အခြေခံ Files တွေ ရရှိထားပြီ ဖြစ်ပါတယ်။

ဒါပေမဲ့ Image ကို Download ဆွဲထားရုံနဲ့ PostgreSQL Server အလုပ်လုပ်နေပြီလို့ မဆိုလိုပါဘူး။

C# Developer တစ်ယောက်အနေနဲ့ အလွယ်မှတ်ရမယ်ဆိုရင် Image ဟာ Class တစ်ခုလို သဘောထားနိုင်ပါတယ်။

## **5. Docker Container ဆိုတာဘာလဲ**

Docker Container ဆိုတာ Docker Image တစ်ခုကို အခြေခံပြီး ဖန်တီးထားတဲ့ Instance တစ်ခုဖြစ်ပါတယ်။

Image တစ်ခုတည်းကနေ Container အများကြီး ဖန်တီးနိုင်ပါတယ်။

**PostgreSQL Image**

postgres:17

postgres-dev

Port 5432Isolated instance

postgres-test

Port 5433Isolated instance

postgres-demo

Port 5434Isolated instance

Container တစ်ခုစီမှာ ကိုယ်ပိုင် Process၊ Network Environment၊ Configuration နဲ့ Writable Filesystem Layer ရှိပါတယ်။

C# နဲ့ သဘောတရားချင်း နှိုင်းယှဉ်ကြည့်မယ်။

```
public class PostgreSql
{
}
```

```
var development = new PostgreSql();
var testing = new PostgreSql();
var demo = new PostgreSql();
```

| C# Concept            | Docker Concept          |
| --------------------- | ----------------------- |
| Class                 | Image                   |
| Object Instance       | Container               |
| Create Object         | Create Container        |
| Constructor Arguments | Container Configuration |

ဒါဟာ နားလည်လွယ်စေဖို့ သဘောတရားချင်း နှိုင်းယှဉ်ထားတာသာ ဖြစ်ပါတယ်။

**Image တစ်ခုကို အခြေခံပြီး Container အများကြီး ဖန်တီးနိုင်တယ်ဆိုတာ အရေးကြီးပါတယ်။**

## **6. Docker Hub နှင့် Docker Registry**

Docker Registry ဆိုတာ Docker Images တွေကို သိမ်းဆည်း၊ ဖြန့်ဝေပေးတဲ့ Service တစ်ခုပါ။

Docker Hub ကတော့ လူသုံးများတဲ့ Docker Registry တစ်ခုဖြစ်ပါတယ်။

Website: [hub.docker.com](https://hub.docker.com/?utm_source=chatgpt.com)

Docker Hub ပေါ်မှာ အသင့်အသုံးပြုနိုင်တဲ့ Images တွေ ရှိပါတယ်။

| Image         | အသုံးပြုပုံ                   |
| ------------- | ----------------------------- |
| `postgres`    | PostgreSQL Database           |
| `redis`       | Cache / Key-value Store       |
| `nginx`       | Web Server / Reverse Proxy    |
| `ubuntu`      | Ubuntu User-space Environment |
| `mysql`       | MySQL Database                |
| `node`        | Node.js Environment           |
| `hello-world` | Docker စမ်းသပ်ရန်             |

C# မှာ NuGet Package တွေကို NuGet Registry ကနေ Download ဆွဲသလို Docker Images တွေကို Registry ကနေ Download ဆွဲနိုင်ပါတယ်။

**Docker Hub**

Remote Registry

docker pull

**Local Image**

docker run

**Running Container**

# **Docker Practical — Lab 01**

အခုကစပြီး Docker Desktop ဖွင့်ထားပြီး PowerShell သို့မဟုတ် Windows Terminal ကနေ လိုက်လံစမ်းသပ်နိုင်ပါတယ်။

Docker Desktop မသွင်းရသေးရင် [Docker Desktop for Windows](https://docs.docker.com/desktop/setup/install/windows-install/?utm_source=chatgpt.com) ကနေ ရယူနိုင်ပါတယ်။

## **7. Docker Installation စစ်ဆေးခြင်း**

```
docker --version
```

ဒီ Command က Docker CLI Version ကို ပြပေးပါမယ်။

```
docker version
```

ဒီ Command က Client နဲ့ Server Version ကိုပါ ပြပေးပါမယ်။

```
docker info
```

Docker Engine အကြောင်း၊ Containers၊ Images၊ Storage၊ CPU၊ Memory စတဲ့ System Information တွေကို ပြပေးပါမယ်။

Docker Desktop မဖွင့်ထားရင် CLI ရှိနေပေမဲ့ Docker Engine နဲ့ ဆက်သွယ်မရတဲ့ Error တက်နိုင်ပါတယ်။

## **8. ပထမဆုံး Container Run ခြင်း**

```
docker run hello-world
```

အောင်မြင်ရင် အောက်ပါအတိုင်း စာသားထွက်လာပါမယ်။

```
Hello from Docker!
```

ဒီ Command တစ်ကြောင်းကို Run လိုက်တဲ့အခါ နောက်ကွယ်မှာ ဘာတွေဖြစ်သွားသလဲ။

1. Docker CLI က Docker Engine ဆီ Request ပို့တယ်။
2. Local Storage မှာ `hello-world` Image ရှိမရှိ စစ်တယ်။
3. မရှိရင် Docker Hub ကနေ Image ကို Download ဆွဲတယ်။
4. Image ကို အသုံးပြုပြီး Container အသစ်ဖန်တီးတယ်။
5. Container အတွင်းက Program ကို Execute လုပ်တယ်။
6. Program ပြီးဆုံးတဲ့အခါ Container က Exited State ဖြစ်သွားတယ်။

ဒါကြောင့် `docker run` ဆိုတာ Download လုပ်ရုံ၊ Application ဖွင့်ရုံ သက်သက် မဟုတ်ပါဘူး။

လိုအပ်ရင် Image ကို Download လုပ်ပြီး Container အသစ်တစ်ခု ဖန်တီး Run ပေးတာ ဖြစ်ပါတယ်။

## **9. Docker Image Download ဆွဲခြင်း**

Container မဖန်တီးသေးဘဲ Image ကိုပဲ Download ဆွဲချင်ရင် `docker pull` ကို အသုံးပြုပါတယ်။

```
docker pull postgres:17
```

ဒီ Command မှာ —

docker pull

postgres

:

17

postgres — Image Repository Name

17 — Image Tag

Image Tag ဆိုတာ Image ရဲ့ Version သို့မဟုတ် Variant ကို သတ်မှတ်ပေးတဲ့ Label တစ်ခု ဖြစ်ပါတယ်။

ဥပမာ —

```
docker pull postgres:16
docker pull postgres:17
docker pull postgres:17-alpine
```

Image သုံးမျိုး ရရှိနိုင်ပါတယ်။

Tag မထည့်ဘဲ Download လုပ်ရင် —

```
docker pull postgres
```

ပုံမှန်အားဖြင့် `latest` Tag ကို အသုံးပြုပါတယ်။ သတိထားရမှာက `latest` ဆိုတာလည်း Tag နာမည်တစ်ခုသာ ဖြစ်ပြီး နောက်ဆုံးထွက် Version ဖြစ်ကြောင်း အမြဲတမ်း အာမခံမထားပါဘူး။

Production Project တွေမှာ Version သတ်မှတ်ပြီး သုံးတာ ပိုကောင်းပါတယ်။ အတိအကျတူညီတဲ့ Image လိုအပ်ရင် Image Digest ဖြင့်ပါ သတ်မှတ်နိုင်ပါတယ်။

### **Download လုပ်ထားတဲ့ Images ကြည့်ခြင်း**

```
docker images
```

ဥပမာ Output —

| REPOSITORY  | TAG    | IMAGE ID |
| ----------- | ------ | -------- |
| postgres    | 17     | a1b2c3d4 |
| hello-world | latest | e5f6g7h8 |

Image ID တွေက နမူနာသာ ဖြစ်ပါတယ်။

## **10. Docker Container ဖန်တီးခြင်း**

PostgreSQL မတိုင်ခင် Configuration ရှင်းလင်းတဲ့ Nginx Web Server နဲ့ အရင်စမ်းကြည့်မယ်။

```
docker run -d --name my-web -p 8080:80 nginx
```

ဒီ Command ကို တစ်ပိုင်းချင်းစီ ခွဲပြီး နားလည်ထားဖို့ လိုပါတယ်။

| Argument        | အဓိပ္ပာယ်                                |
| --------------- | ---------------------------------------- |
| `docker run`    | Container အသစ်ဖန်တီးပြီး Run မယ်         |
| `-d`            | Background မှာ Run မယ် (Detached Mode)   |
| `--name my-web` | Container Name ကို my-web ပေးမယ်         |
| `-p 8080:80`    | Host Port နဲ့ Container Port ချိတ်ဆက်မယ် |
| `nginx`         | nginx Image ကို အသုံးပြုမယ်              |

Container အလုပ်လုပ်နေပြီဆိုရင် Browser မှာ အောက်ပါ Address ဖွင့်ကြည့်ပါ။

[http://localhost:8080](http://localhost:8080?utm_source=chatgpt.com)

[Exploring Microsoft Radius Application Platform - The New Stack](https://images.openai.com/static-rsc-4/TVh8NxOjrWasvQG3Ae95i_dL5bEu1nzCiftb6WYyr_LjVr4xiLzAtNVMkOMzC6ltoVuIbgWdRjISZ7WqIkfxo7zjjKHoeRP3LtK6wQOdnmlLpvhqERsg61q_SmMtQ8oMgSVNPldOcUffitxZS8h-BHqaUXWQmQKL24qPYpJdOz0?purpose=inline)

[thenewstack.io](https://thenewstack.io/exploring-microsoft-radius-application-platform/?utm_source=chatgpt.com)

Nginx ရဲ့ Welcome Page ပေါ်လာပါမယ်။

ဒီနေရာမှာ Windows ပေါ် Nginx ကို သီးခြား Install လုပ်စရာမလိုဘဲ Web Server တစ်ခု ရရှိသွားတာ ဖြစ်ပါတယ်။

## **11. Docker Port Mapping**

Docker သုံးတဲ့အခါ အရေးအကြီးဆုံး Concept တွေထဲမှာ Port Mapping ပါဝင်ပါတယ်။

```
-p 8080:80
```

ဒီမှာ ပထမနံပါတ်က Host Port ဖြစ်ပြီး ဒုတိယနံပါတ်က Container Port ဖြစ်ပါတယ်။

Host Port 8080 → Container Port 80

Container အတွင်းမှာ Nginx က Port 80 မှာ Listen လုပ်နေပါတယ်။ Windows Computer ရဲ့ Port 8080 ကို Request ပို့လိုက်ရင် Docker က Container ရဲ့ Port 80 ဆီ Forward လုပ်ပေးပါတယ်။

### **Interactive Port Mapping နမူနာ**

Container Name

Host Port

Container Port

docker run -d --name my-web -p 8080:80 nginx

&#x20;Copy CommandBrowser Address: http\://localhost:8080Default Nginx Image က Port 80 မှာ Listen လုပ်တာကြောင့် Nginx Configuration မပြောင်းသရွေ့ Container Port ကို 80 ထားပါ။

### **Container နှစ်ခုကို တစ်ပြိုင်တည်း Run ခြင်း**

```
docker run -d --name web1 -p 8081:80 nginx
```

```
docker run -d --name web2 -p 8082:80 nginx
```

Windows Host

**8081**

Container web1

**Port 80**

Windows Host

**8082**

Container web2

**Port 80**

Container နှစ်ခုစလုံးက သူတို့ရဲ့ သီးခြား Network Environment မှာ Port 80 ကို အသုံးပြုနိုင်ပါတယ်။

Host Port ကတော့ IP Address တစ်ခုတည်းပေါ်မှာ ထပ်နေလို့ မရပါဘူး။

Local Development အတွက် ကိုယ့်စက်ကနေပဲ Access လုပ်ချင်ရင် အောက်ပါပုံစံနဲ့ Port Publish လုပ်တာ ပိုသင့်တော်ပါတယ်။

```
docker run -d --name local-web -p 127.0.0.1:8083:80 nginx
```

## **12. Container Lifecycle**

Container တွေမှာ State တွေ ရှိပါတယ်။

docker run = create + start (လိုအပ်ပါက image pull ပါလုပ်ပေးသည်)

### **Running Containers ကြည့်ခြင်း**

```
docker ps
```

### **Container အားလုံး ကြည့်ခြင်း**

```
docker ps -a
```

`-a` ဆိုတာ All ဖြစ်ပါတယ်။ Stop ဖြစ်နေတဲ့ Containers တွေကိုပါ မြင်ရပါမယ်။

### **Container ရပ်ခြင်း**

```
docker stop my-web
```

Container ရပ်သွားပေမဲ့ ဖျက်ပစ်လိုက်တာ မဟုတ်ပါဘူး။

### **Container ပြန်ဖွင့်ခြင်း**

```
docker start my-web
```

### **Container Restart လုပ်ခြင်း**

```
docker restart my-web
```

### **Container ဖျက်ခြင်း**

```
docker stop my-web
docker rm my-web
```

ဒီလိုဖျက်လိုက်တဲ့အခါ Container ပဲ ပျက်သွားမှာ ဖြစ်ပါတယ်။ မူလ Image ကတော့ ရှိနေဆဲပါ။

### **Image ဖျက်ခြင်း**

```
docker rmi nginx
```

Image ကို အသုံးပြုနေတဲ့ Containers တွေ ရှိနေရင် အရင်ဖယ်ရှားဖို့ လိုနိုင်ပါတယ်။

### `docker run`**&#x20;နှင့်&#x20;**`docker start`**&#x20;ကွာခြားချက်**

| docker run                  | docker start                          |
| --------------------------- | ------------------------------------- |
| Container အသစ်ဖန်တီးတယ်     | ရှိပြီးသား Container ကို ပြန်ဖွင့်တယ် |
| Configuration အသစ်ထည့်နိုင် | မူလ Configuration အသုံးပြု            |
| Image ကို အခြေခံ            | Container ကို အခြေခံ                  |

Docker သုံးခါစ Developer တွေ မှားတတ်တဲ့ အချက်တစ်ခုဖြစ်ပါတယ်။ ရှိပြီးသား Container ကို ပြန်ဖွင့်ချင်ရင် `docker run` ထပ်မလုပ်ဘဲ `docker start` လုပ်ရမှာ ဖြစ်ပါတယ်။

## **13. Container ကို စစ်ဆေးခြင်း**

Docker Container ကို Black Box တစ်ခုလို သဘောထားစရာမလိုပါဘူး။ အတွင်းက အခြေအနေတွေကို စစ်ဆေးနိုင်ပါတယ်။

| Command                     | အသုံးပြုပုံ                    |
| --------------------------- | ------------------------------ |
| `docker logs my-web`        | Application Logs ကြည့်ရန်      |
| `docker logs -f my-web`     | Logs များကို Live ကြည့်ရန်     |
| `docker inspect my-web`     | Configuration အသေးစိတ်ကြည့်ရန် |
| `docker stats`              | CPU နှင့် RAM Usage ကြည့်ရန်   |
| `docker top my-web`         | Running Processes ကြည့်ရန်     |
| `docker exec -it my-web sh` | Container အတွင်း Shell ဝင်ရန်  |

ဥပမာ —

```
docker exec -it web1 sh
```

ဒီ Command ကို Run လိုက်ရင် Running Container အတွင်း Shell ဝင်သွားပါမယ်။

```
ls
```

```
cat /etc/os-release
```

```
exit
```

`exit` လုပ်လိုက်ရင် Shell ကနေ ပြန်ထွက်လာမှာ ဖြစ်ပါတယ်။ Nginx Container ကတော့ ဆက်လက်အလုပ်လုပ်နေပါမယ်။

# **Docker Practical — Lab 02**

## **14. PostgreSQL Database ကို Docker နဲ့ Run ခြင်း**

အခုအပိုင်းက ASP.NET Core Backend Development အတွက် တကယ်အသုံးဝင်လာမယ့် အပိုင်းဖြစ်ပါတယ်။

Windows PowerShell မှာ အောက်ပါ Command ကို Run ပါ။

```
docker run -d `
  --name postgres-dev `
  -e POSTGRES_USER=appuser `
  -e POSTGRES_PASSWORD=devpassword123 `
  -e POSTGRES_DB=appdb `
  -p 127.0.0.1:5433:5432 `
  postgres:17
```

PowerShell မှာ Command အရှည်ကြီးကို တစ်ကြောင်းစီခွဲရေးဖို့ Backtick (\`) ကို အသုံးပြုထားပါတယ်။

### **Command ရှင်းလင်းချက်**

| Configuration  | Value          |
| -------------- | -------------- |
| Container Name | postgres-dev   |
| Username       | appuser        |
| Password       | devpassword123 |
| Database       | appdb          |
| Host Port      | 5433           |
| Container Port | 5432           |
| Image          | postgres:17    |

`-e` ဆိုတာ Environment Variable ထည့်ပေးဖို့ အသုံးပြုတာပါ။

PostgreSQL Official Image က သတ်မှတ်ထားတဲ့ Environment Variables တွေကို ဖတ်ပြီး Database Data Directory အသစ်တစ်ခုကို Initialize လုပ်တဲ့အခါ User၊ Password နဲ့ Database တို့ကို ဖန်တီးပေးပါတယ်။

ဒီနမူနာမှာ Windows PostgreSQL ရဲ့ Default Port 5432 နဲ့ မတိုက်မိစေဖို့ Host Port 5433 ကို ရွေးချယ်ထားပါတယ်။ Password ကလည်း Local Development နမူနာအတွက်သာ ဖြစ်ပါတယ်။

### **ASP.NET Core Connection String**

```
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=appdb;Username=appuser;Password=devpassword123"
  }
}
```

\<card gap={2}>\
&#x20; \<box border radius="md" padding={3} align="center">\
&#x20; \<icon name="code" size="xl"/>\
&#x20; \*\*ASP.NET Core Web API\*\*\
&#x20; \<caption>Visual Studio / Windows\</caption>\
&#x20; \</box>\
&#x20; \<row justify="center">\
&#x20; \<icon name="arrow-down" color="secondary"/>\
&#x20; \<caption>Npgsql — localhost:5433\</caption>\
&#x20; \</row>\
&#x20; \<box background="surface-tertiary" radius="md" padding={2} align="center">Docker Port Mapping 5433:5432\</box>\
&#x20; \<row justify="center">\<icon name="arrow-down" color="secondary"/>\</row>\
&#x20; \<box background="#2563eb" theme="dark" radius="md" padding={3} align="center">\
&#x20; \<icon name="database" size="xl"/>\
&#x20; \*\*PostgreSQL Container\*\*\
&#x20; \<text size="sm">Port 5432\</text>\
&#x20; \</box>\
\</card>\

ဒီလို Setup မှာ ASP.NET Core API ကို Docker ထဲ ထည့်စရာမလိုသေးပါဘူး။

Visual Studio မှာ API ကို Debug လုပ်ပြီး Docker ထဲမှာ PostgreSQL Database ကိုပဲ Run ထားလို့ ရပါတယ်။

### **PostgreSQL Container ထဲ ဝင်ခြင်း**

```
docker exec -it postgres-dev psql -U appuser -d appdb
```

SQL Command စမ်းသပ်ကြည့်ပါ။

```
SELECT version();
```

```
CREATE TABLE products
(
    id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name TEXT NOT NULL
);
```

```
INSERT INTO products (name)
VALUES ('Keyboard'), ('Mouse');
```

```
SELECT * FROM products;
```

Output —

| id  | name     |
| --- | -------- |
| 1   | Keyboard |
| 2   | Mouse    |

psql ကနေ ပြန်ထွက်ဖို့ —

```
\q
```

## **15. Docker Volume — Data မပျောက်အောင် သိမ်းဆည်းခြင်း**

Database ကို Docker နဲ့ အသုံးပြုမယ်ဆိုရင် Volume အကြောင်း မဖြစ်မနေ နားလည်ထားဖို့ လိုပါတယ်။

Container တစ်ခုမှာ Writable Layer ရှိပါတယ်။ Container ကို Stop / Start လုပ်တဲ့အခါ ဒီ Data တွေ ရှိနေဆဲဖြစ်ပေမဲ့ Container ကို Remove လုပ်ရင် Writable Layer ပါ ပျက်သွားပါတယ်။

Database Data တွေကို Container Lifecycle နဲ့ မသက်ဆိုင်ဘဲ သီးခြား သိမ်းထားချင်ရင် Volume အသုံးပြုပါတယ်။

\<card gap={3}>\
&#x20; \<grid columns={2} gap={3}>\
&#x20; \<grid-item>\
&#x20; \<title size="sm" textAlign="center">Without Volume\</title>\
&#x20; \<box border radius="md" padding={2} align="center">\
&#x20; \<icon name="box" size="xl"/>\
&#x20; \<text size="sm">Container\</text>\
&#x20; \<box background="surface-tertiary" radius="sm" padding={2} width="100%" align="center">\
&#x20; \<icon name="database"/>\
&#x20; \<caption>Data in writable layer\</caption>\
&#x20; \</box>\
&#x20; \</box>\
&#x20; \<row justify="center">\<icon name="arrow-down"/>\<caption>Remove\</caption>\</row>\
&#x20; \<box border={{size:1,color:"#dc2626"}} radius="md" padding={3} align="center">\
&#x20; \<icon name="trash-2" color="danger" size="xl"/>\
&#x20; \<text size="sm" color="danger">Data Lost\</text>\
&#x20; \</box>\
&#x20; \</grid-item>\
&#x20; \<grid-item>\
&#x20; \<title size="sm" textAlign="center">With Named Volume\</title>\
&#x20; \<box border radius="md" padding={2} align="center">\
&#x20; \<icon name="box" size="xl"/>\
&#x20; \<text size="sm">Container\</text>\
&#x20; \</box>\
&#x20; \<row justify="center">\<icon name="arrow-down-up"/>\<caption>Mount\</caption>\</row>\
&#x20; \<box background="#2496ed" theme="dark" radius="md" padding={3} align="center">\
&#x20; \<icon name="database" size="xl"/>\
&#x20; \<text size="sm">Named Volume\</text>\
&#x20; \<caption color="#e0f2fe">Persistent Data\</caption>\
&#x20; \</box>\
&#x20; \<text size="sm" textAlign="center" color="success">Container ဖျက်လည်း Volume ရှိနေမယ်\</text>\
&#x20; \</grid-item>\
&#x20; \</grid>\
\</card>\

PostgreSQL Official Image က Anonymous Volume အသုံးပြုနိုင်တာကြောင့် Named Volume မသတ်မှတ်ထားတိုင်း Data ချက်ချင်းပျောက်သွားတာတော့ မဟုတ်ပါဘူး။ ဒါပေမဲ့ Data Storage ကို သေချာစွာ စီမံနိုင်ဖို့ Named Volume ကို သတ်မှတ်ပြီး အသုံးပြုသင့်ပါတယ်။

### **Volume အသစ်ဖန်တီးခြင်း**

```
docker volume create postgres-data
```

Volume တွေကြည့်ဖို့ —

```
docker volume ls
```

### **Volume နှင့်အတူ PostgreSQL Run ခြင်း**

```
docker run -d `
  --name postgres-persistent `
  -e POSTGRES_USER=appuser `
  -e POSTGRES_PASSWORD=devpassword123 `
  -e POSTGRES_DB=appdb `
  -p 127.0.0.1:5434:5432 `
  -v postgres-data:/var/lib/postgresql/data `
  postgres:17
```

ဒီမှာ —

```
-v postgres-data:/var/lib/postgresql/data
```

ဆိုတာ PostgreSQL 17 Container အတွင်းက Data Directory ကို `postgres-data` ဆိုတဲ့ Named Volume နဲ့ Mount လုပ်ပေးတာဖြစ်ပါတယ်။

### **Container ဖျက်ပြီး ပြန်တည်ဆောက်ခြင်း**

**PostgreSQL Container A**

Removed

**postgres-data**

Tables • Records • Database Files

**PostgreSQL Container B**

New Container — Same Compatible Data

တူညီတဲ့ Named Volume ကို Compatible PostgreSQL Container အသစ်မှာ ပြန် Mount လုပ်နိုင်ပါတယ်။

Volume အသုံးပြုထားခြင်းဟာ Database Backup လုပ်ထားခြင်းတော့ မဟုတ်ပါဘူး။ Volume ပျက်သွားနိုင်တာကြောင့် Database Backup သီးခြား လုပ်ထားဖို့လည်း လိုပါတယ်။

## **16. Docker Network ဆိုတာဘာလဲ**

Container တွေအချင်းချင်း ဆက်သွယ်နိုင်ဖို့ Docker Network ကို အသုံးပြုပါတယ်။

ဥပမာ ASP.NET Core API နဲ့ PostgreSQL နှစ်ခုစလုံး Docker Container အဖြစ် Run ထားတယ်ဆိုပါစို့။

```
docker network create app-network
```

Container နှစ်ခုစလုံးကို အဲ့ဒီ Network မှာ ချိတ်ဆက်ထားနိုင်ပါတယ်။

Docker Network — app-network

**API**

api-container

**PostgreSQL**

postgres-dev:5432

Internal Communication

ဒီအခါ API Container ရဲ့ Connection String မှာ —

```
Host=postgres-dev;Port=5432;Database=appdb;Username=appuser;Password=devpassword123
```

ဆိုပြီး Container Name ကို Hostname အနေနဲ့ သုံးနိုင်ပါတယ်။

အရေးကြီးတာက `localhost` ဆိုတာ ကိုယ်လက်ရှိ Run နေတဲ့ Network Environment ကို ရည်ညွှန်းတာ ဖြစ်ပါတယ်။

| API Run နေသည့်နေရာ      | Database Host | Port |
| ----------------------- | ------------- | ---- |
| Windows / Visual Studio | localhost     | 5433 |
| Same Docker Network     | postgres-dev  | 5432 |

API Container အတွင်းမှာ `localhost` လို့ခေါ်ရင် API Container ကိုယ်တိုင်ကို ပြန်ခေါ်နေတာ ဖြစ်ပါတယ်။ Windows Computer သို့မဟုတ် PostgreSQL Container ကို ခေါ်နေတာ မဟုတ်ပါဘူး။

## **17. Dockerfile ဆိုတာဘာလဲ**

အစောပိုင်းမှာ Docker Hub ကနေ တခြားသူတွေ တည်ဆောက်ပေးထားတဲ့ Images တွေ Download လုပ်ပြီး အသုံးပြုခဲ့ပါတယ်။

ကိုယ်တိုင်ရေးထားတဲ့ ASP.NET Core Web API ကို Docker Image အဖြစ် ပြောင်းချင်ရင် Dockerfile ကို အသုံးပြုရပါတယ်။

Dockerfile ဆိုတာ Docker Image တည်ဆောက်ပုံ အဆင့်ဆင့်ကို ရေးသားထားတဲ့ Text File ဖြစ်ပါတယ်။

**ASP.NET Core Source Code**

**Dockerfile**

docker build

**Custom API Image**

docker run

**API Container**

ဥပမာ Publish လုပ်ပြီးသား .NET 10 Web API ကို Image တည်ဆောက်မယ်ဆိုရင် —

```
FROM mcr.microsoft.com/dotnet/aspnet:10.0

WORKDIR /app

COPY publish/ .

EXPOSE 8080

ENTRYPOINT ["dotnet", "MyApi.dll"]
```

| Instruction  | လုပ်ဆောင်ချက်                                 |
| ------------ | --------------------------------------------- |
| `FROM`       | Base Image သတ်မှတ်ခြင်း                       |
| `WORKDIR`    | Working Directory သတ်မှတ်ခြင်း                |
| `COPY`       | Files များ Copy လုပ်ခြင်း                     |
| `EXPOSE`     | Application အသုံးပြုမည့် Port ကို ဖော်ပြခြင်း |
| `ENTRYPOINT` | Container Start ဖြစ်ချိန် Run မည့် Program    |

Dockerfile ရေးပြီးရင် Image တည်ဆောက်နိုင်ပါတယ်။

```
docker build -t myapi:1.0 .
```

Image တည်ဆောက်ပြီးရင် Container Run ပါ။

```
docker run -d --name myapi -p 5000:8080 myapi:1.0
```

ဒီ Dockerfile က `publish/` Folder နဲ့ `MyApi.dll` အသင့်ရှိပြီးသားလို့ ယူဆထားတဲ့ အခြေခံနမူနာ ဖြစ်ပါတယ်။ တကယ့် Project မှာတော့ Multi-stage Build၊ Restore၊ Publish၊ Security Configuration စတာတွေ ဆက်လေ့လာဖို့ လိုပါမယ်။

`EXPOSE` တစ်ခုတည်းနဲ့ Host Port ပွင့်သွားတာ မဟုတ်ဘဲ `-p` နဲ့ Port Publish လုပ်ပေးရတာကိုလည်း သတိပြုပါ။

## **18. Docker Compose ဆိုတာဘာလဲ**

Project တစ်ခုမှာ Containers အများကြီး ရှိလာတဲ့အခါ `docker run` Commands တွေ တစ်ခုချင်းစီ ရိုက်နေရတာ အဆင်မပြေတော့ပါဘူး။

Docker Compose က Multi-container Application တွေကို YAML Configuration File တစ်ခုနဲ့ စီမံနိုင်စေပါတယ်။&#x20;

[image](https://www.google.com/s2/favicons?domain=https://docs.docker.com&sz=32)

Docker Docs+1

ဥပမာ `compose.yaml` ဆိုတဲ့ File တစ်ခု ဆောက်ပါ။

```
services:

  postgres:
    image: postgres:17

    environment:
      POSTGRES_USER: appuser
      POSTGRES_PASSWORD: devpassword123
      POSTGRES_DB: appdb

    ports:
      - "127.0.0.1:5435:5432"

    volumes:
      - postgres-data:/var/lib/postgresql/data

  redis:
    image: redis:7

    ports:
      - "127.0.0.1:6380:6379"

volumes:
  postgres-data:
```

ဒီ File တစ်ခုထဲမှာ PostgreSQL နဲ့ Redis ဆိုပြီး Services နှစ်ခု သတ်မှတ်ထားပါတယ်။

```
docker compose up -d
```

Command တစ်ကြောင်းတည်းနဲ့ Services နှစ်ခုစလုံးကို Run နိုင်ပါတယ်။

**compose.yaml**

docker compose up -d

Compose Project Network

**PostgreSQL**

5435 → 5432

**Redis**

6380 → 6379

postgres-data Volume

အသုံးများတဲ့ Compose Commands တွေကတော့ —

| Command                  | လုပ်ဆောင်ချက်                               |
| ------------------------ | ------------------------------------------- |
| `docker compose up -d`   | Services ဖန်တီးပြီး Run ရန်                 |
| `docker compose ps`      | Services အခြေအနေကြည့်ရန်                    |
| `docker compose logs`    | Logs ကြည့်ရန်                               |
| `docker compose stop`    | Services ရပ်ရန်                             |
| `docker compose start`   | Services ပြန်ဖွင့်ရန်                       |
| `docker compose down`    | Containers နှင့် Project Network ဖယ်ရှားရန် |
| `docker compose down -v` | သက်ဆိုင်ရာ Volumes များပါ ဖယ်ရှားရန်        |

**သတိပြုရန် —** `docker compose down -v` ကို Database Project တွေမှာ သေချာမစစ်ဆေးဘဲ မသုံးသင့်ပါဘူး။ Persistent Database Data ပါ ပျက်သွားနိုင်ပါတယ်။

## **19. Docker Performance နှင့် Resource Usage**

Docker သုံးရင် Computer က ပိုလေးသွားမလားဆိုတဲ့ မေးခွန်းလည်း ရှိလာနိုင်ပါတယ်။

Docker Engine၊ WSL 2 နဲ့ Running Containers တွေက CPU၊ RAM နဲ့ Storage အသုံးပြုပါတယ်။

ဥပမာ PostgreSQL Container သုံးခု Run ထားရင် PostgreSQL Server Process သုံးခု အလုပ်လုပ်နေမှာ ဖြစ်ပါတယ်။ Image တစ်ခုတည်း မျှဝေအသုံးပြုတာကြောင့် RAM ကိုလည်း အကုန်မျှဝေသုံးတယ်လို့ မဆိုလိုပါဘူး။

```
docker stats
```

ဒီ Command နဲ့ Running Containers တွေရဲ့ CPU Usage နဲ့ Memory Usage ကို စောင့်ကြည့်နိုင်ပါတယ်။

Resource Limit တွေကိုလည်း သတ်မှတ်နိုင်ပါတယ်။

```
docker run -d `
  --name limited-web `
  --memory="512m" `
  --cpus="1.0" `
  nginx
```

ဒီနမူနာမှာ Memory Limit 512 MB နဲ့ CPU တစ်လုံးစာ အသုံးပြုနိုင်တဲ့ CPU Quota သတ်မှတ်ပေးထားပါတယ်။

Windows မှာ Docker Desktop နဲ့ WSL 2 အသုံးပြုတဲ့အတွက် Native Linux Docker Environment နဲ့ Performance တစ်ထပ်တည်း ဖြစ်မယ်လို့တော့ မယူဆသင့်ပါဘူး။

## **20. Docker ကို Software Development မှာ ဘယ်လိုသုံးသင့်လဲ**

ကိုယ်ရေးနေတဲ့ ASP.NET Core၊ PostgreSQL၊ React Project တွေအတွက် အစပိုင်းမှာ Application အကုန်လုံးကို Docker Container ထဲ ထည့်ဖို့ မလိုသေးပါဘူး။

### **Stage 1 — Local Development**

Windows Development Environment

**ASP.NET Core**

Visual Studio

**React**

Vite

Docker Environment

PostgreSQL

Redis

Database နဲ့ Supporting Services တွေကို Docker နဲ့ Run ထားမယ်။ ကိုယ်ရေးနေတဲ့ API နဲ့ Frontend ကိုတော့ IDE တွေမှာ ပုံမှန် Debug လုပ်မယ်။

### **Stage 2 — Integration Testing**

Docker Compose Environment

ASP.NET Core API

React Frontend

PostgreSQL

Redis

Docker Network + Volumes

Application တစ်ခုလုံးကို Docker Compose နဲ့ Run ပြီး Components အချင်းချင်း အလုပ်လုပ်ပုံ စမ်းသပ်မယ်။

### **Stage 3 — Production Deployment**

**Developer**

Git Push

**GitHub / CI Pipeline**

Build & Test

Push Image

**Container Registry**

Pull & Deploy

**Production Server**

Production Deployment မှာ HTTPS၊ Secrets Management၊ Database Backup၊ Health Check၊ Resource Limits နဲ့ Monitoring တို့ပါ ထည့်သွင်းစဉ်းစားရပါမယ်။

# **Docker Basic Commands — Cheat Sheet**

| Command                | အသုံးပြုပုံ                         |
| ---------------------- | ----------------------------------- |
| `docker version`       | Docker Version စစ်ရန်               |
| `docker info`          | Docker System Information           |
| `docker pull`          | Image Download လုပ်ရန်              |
| `docker images`        | Images ကြည့်ရန်                     |
| `docker build`         | Image တည်ဆောက်ရန်                   |
| `docker run`           | Container ဖန်တီးပြီး Run ရန်        |
| `docker ps`            | Running Containers ကြည့်ရန်         |
| `docker ps -a`         | Containers အားလုံးကြည့်ရန်          |
| `docker stop`          | Container ရပ်ရန်                    |
| `docker start`         | Container ပြန်ဖွင့်ရန်              |
| `docker restart`       | Container Restart လုပ်ရန်           |
| `docker rm`            | Container ဖျက်ရန်                   |
| `docker rmi`           | Image ဖျက်ရန်                       |
| `docker logs`          | Application Logs ကြည့်ရန်           |
| `docker exec`          | Container အတွင်း Command Run ရန်    |
| `docker inspect`       | Configuration စစ်ရန်                |
| `docker stats`         | Resource Usage ကြည့်ရန်             |
| `docker volume ls`     | Volumes ကြည့်ရန်                    |
| `docker network ls`    | Networks ကြည့်ရန်                   |
| `docker system df`     | Docker Storage Usage ကြည့်ရန်       |
| `docker compose up -d` | Multi-container Application Run ရန် |
| `docker compose down`  | Compose Application ဖယ်ရှားရန်      |

# **Docker Learning Roadmap**

Docker ကို Professional Developer တစ်ယောက်အနေနဲ့ စနစ်တကျ လေ့လာချင်ရင် အောက်ပါအစီအစဉ်အတိုင်း သွားဖို့ အကြံပြုပါတယ်။

## **Docker Developer Roadmap**

0 / 12

Chapter 01 — Docker Fundamentals

Architecture, Image, Container, Registry

Chapter 02 — Container Management

Run, Start, Stop, Remove, Logs, Exec

Chapter 03 — Port Mapping

Host Port, Container Port, Localhost

Chapter 04 — Environment Variables

Application Configuration, Database Setup

Chapter 05 — Storage Management

Volumes, Bind Mounts, Persistence

Chapter 06 — Docker Networking

Bridge Networks, DNS, Container Communication

Chapter 07 — Dockerfile

Base Images, Layers, Build Cache

Chapter 08 — Docker Compose

Multi-container Application Management

Chapter 09 — ASP.NET Core Dockerization

.NET SDK, Runtime, Multi-stage Build

Chapter 10 — Full-Stack Dockerization

ASP.NET Core + PostgreSQL + React

Chapter 11 — Docker Security

Non-root Users, Secrets, Image Security

Chapter 12 — Production Deployment

Linux Server, Reverse Proxy, CI/CD

လက်တွေ့ လေ့ကျင့်ပြီးသွားတဲ့ အပိုင်းတွေကို အမှန်ခြစ်မှတ်ထားနိုင်ပါတယ်။

## **အနှစ်ချုပ်**

Docker ရဲ့ အခြေခံသဘောတရား တစ်ခုလုံးကို အောက်ပါပုံစံနဲ့ မှတ်ထားနိုင်ပါတယ်။

**Dockerfile**

တည်ဆောက်ပုံ လမ်းညွှန်ချက်

Build

**Docker Image**

Application Template

Run

**Docker Container**

Application Instance

**Volume**

Data Storage

**Network**

Communication

**Port**

External Access

ကိုယ့်ရဲ့ AuthCourse နဲ့ Full-Stack Development လေ့လာမှုအတွက်တော့ ပထမဆုံး PostgreSQL Database ကို Docker နဲ့ သေချာစွာ စီမံနိုင်အောင် လေ့ကျင့်သင့်ပါတယ်။ အဲ့ဒီနောက်မှ ASP.NET Core API ကို Dockerize လုပ်တာ၊ Docker Compose အသုံးပြုတာတို့ကို ဆက်သွားရင် ပိုမိုနားလည်လွယ်ပါလိမ့်မယ်။

အထက်က Commands တွေဟာ လေ့လာစမ်းသပ်ရန် ရည်ရွယ်ထားတာဖြစ်ပြီး ကိုယ့်စက်ပေါ်မှာ တိုက်ရိုက် Execute စစ်ဆေးထားတာ မဟုတ်ပါဘူး။ PostgreSQL 17 နဲ့ Redis 7 ကိုလည်း နောက်ဆုံး Version အဖြစ်မဟုတ်ဘဲ Version သတ်မှတ်အသုံးပြုပုံ သင်ကြားရန် ရွေးထားတာ ဖြစ်ပါတယ်။

**Official Learning Resources**

- [Docker Official Documentation](https://docs.docker.com/get-started/?utm_source=chatgpt.com)
- [Docker Containers Learning Path](https://docs.docker.com/learn/paths/get-started-with-docker-containers/?utm_source=chatgpt.com)
- [Docker Hub](https://hub.docker.com/?utm_source=chatgpt.com)
