ရတယ်။ **သင့်အတွက် .NET 10 Web API + PostgreSQL + Dapper + Authentication ကို project တစ်ခုတည်းနဲ့ အစကနေ အဆုံးထိ ဆက်တိုက်သင်မယ့် Course စီစဉ်ပေးမယ်။** ဒီမှာ **CoT ကို Course ရဲ့ Table of Contents — သင်ခန်းစာမာတိကာ** လို့ ယူထားပါတယ်။

Course တစ်လျှောက် **User Management & Authentication API** တစ်ခု တည်ဆောက်မယ်။ **Controllers၊ PostgreSQL၊ Dapper နဲ့ ကိုယ်တိုင်ရေးတဲ့ Auth** ကို အဓိကသုံးမယ်။

သင်ခန်းစာတိုင်းမှာ **သဘောတရား → ဘာကြောင့်လိုသလဲ → Code ရေးခြင်း → Request စမ်းခြင်း → လေ့ကျင့်ခန်း** ပုံစံနဲ့ သွားမယ်။

### အပိုင်း ၁ — Web API အခြေခံကို နားလည်ခြင်း

1. Client၊ Server၊ API နဲ့ Database တို့ ဆက်သွယ်ပုံ
2. HTTP Request / Response၊ Headers၊ Body နဲ့ Status Codes
3. REST API၊ Endpoint နဲ့ HTTP Methods
4. .NET 10 Web API project တည်ဆောက်ခြင်း
5. `Program.cs`၊ Configuration နဲ့ Request Pipeline
6. Controllers၊ Routing၊ Model Binding နဲ့ DTOs
7. Dependency Injection နဲ့ Service Lifetimes
8. `async/await` နဲ့ `CancellationToken`
9. Scalar နဲ့ API စမ်းသပ်ခြင်း

### အပိုင်း ၂ — PostgreSQL နဲ့ Database အခြေခံ

10. Database၊ Table၊ Primary Key နဲ့ Foreign Key
11. PostgreSQL တပ်ဆင်ခြင်းနဲ့ pgAdmin အသုံးပြုခြင်း
12. PostgreSQL Data Types နဲ့ `TIMESTAMPTZ`
13. `SELECT`၊ `INSERT`၊ `UPDATE`၊ `DELETE`
14. Constraints၊ Unique Keys နဲ့ Indexes
15. Relationships နဲ့ JOINs
16. Transactions၊ Commit နဲ့ Rollback
17. Project ရဲ့ Database Schema ရေးဆွဲခြင်း

### အပိုင်း ၃ — Dapper နဲ့ Data Access

18. ADO.NET၊ Npgsql နဲ့ Dapper တို့ရဲ့ တာဝန်
19. `NpgsqlDataSource` နဲ့ Connection Pooling
20. Dapper Query / Execute Methods
21. Parameterized Queries နဲ့ SQL Injection
22. PostgreSQL `RETURNING` အသုံးပြုခြင်း
23. Database Column နဲ့ C# Property Mapping
24. Repository တည်ဆောက်ခြင်း
25. Service နဲ့ Repository တာဝန်ခွဲခြင်း
26. `DbSession` နဲ့ Unit of Work
27. Repository များကြား Transaction တစ်ခုတည်း အသုံးပြုခြင်း

### အပိုင်း ၄ — Auth မထည့်ခင် API ကို စနစ်တကျရေးခြင်း

28. Request / Response Models ခွဲခြင်း
29. FluentValidation နဲ့ Input Validation
30. Validation ကို Request Flow ထဲ ချိတ်ဆက်ခြင်း
31. Global Exception Handling နဲ့ Problem Details
32. Logging နဲ့ Sensitive Data ကို ထိန်းသိမ်းခြင်း
33. Configuration၊ Options Pattern နဲ့ Secrets
34. User CRUD ကို အရင်တည်ဆောက်ပြီး Data Flow နားလည်ခြင်း

### အပိုင်း ၅ — Authentication အလုပ်လုပ်ပုံ

35. Authentication နဲ့ Authorization ကွာခြားချက်
36. Password Hashing၊ Salt နဲ့ BCrypt
37. Cookie Auth နဲ့ Bearer Token Auth
38. JWT Header၊ Payload၊ Signature
39. JWT ကို ဖတ်ခြင်းနဲ့ Validate လုပ်ခြင်း ကွာခြားချက်
40. Claims၊ Identity နဲ့ `ClaimsPrincipal`
41. Authentication Scheme၊ Handler နဲ့ Middleware
42. `AddAuthentication()`၊ `UseAuthentication()` နဲ့ `[Authorize]`
43. `401 Unauthorized` နဲ့ `403 Forbidden`

### အပိုင်း ၆ — Register နဲ့ Login တည်ဆောက်ခြင်း

44. Users Table နဲ့ Account Rules သတ်မှတ်ခြင်း
45. Phone Number နဲ့ Password Validation
46. Register Flow နဲ့ Duplicate Account Handling
47. Password Hash သိမ်းခြင်းနဲ့ Verify လုပ်ခြင်း
48. Login Flow နဲ့ Generic Error Responses
49. JWT Options နဲ့ Token Service
50. Access Token ထုတ်ခြင်းနဲ့ Validate လုပ်ခြင်း
51. Protected Endpoint နဲ့ Current User ID ရယူခြင်း
52. Failed Login Attempts နဲ့ Temporary Lockout

### အပိုင်း ၇ — Authorization နဲ့ User Management

53. Admin၊ Staff၊ User Roles
54. Role-based Authorization
55. Claim-based နဲ့ Policy-based Authorization
56. Admin / Staff က Account ဖန်တီးခွင့် သတ်မှတ်ခြင်း
57. PREPAID / CREDIT Account Rules
58. ကိုယ့် Data ကိုသာ ဝင်ကြည့်နိုင်အောင် စစ်ခြင်း
59. Active၊ Suspended၊ Blocked Status
60. Token ထုတ်ပြီးနောက် User Status ပြောင်းသွားတဲ့အခါ ကိုင်တွယ်ခြင်း

### အပိုင်း ၈ — Refresh Token နဲ့ Session Management

61. Access Token တစ်ခုတည်း ဘာကြောင့် မလုံလောက်သလဲ
62. Refresh Token နဲ့ User Session ဆက်နွယ်ပုံ
63. Secure Random Token ထုတ်ခြင်းနဲ့ Token Hash သိမ်းခြင်း
64. Login မှာ Session နဲ့ Refresh Token ဖန်တီးခြင်း
65. Refresh Endpoint တည်ဆောက်ခြင်း
66. Refresh Token Rotation
67. Token Reuse Detection နဲ့ Session Revocation
68. Refresh Requests တစ်ပြိုင်နက်လာခြင်းနဲ့ Transactions
69. Current Session Logout
70. Logout All Devices
71. Active Sessions ကြည့်ခြင်းနဲ့ Device တစ်ခုချင်း Logout
72. Logout ပြီးနောက် Access Token သက်တမ်းကို ကိုင်တွယ်ခြင်း

### အပိုင်း ၉ — Password Reset နဲ့ Account Security

73. Change Password နဲ့ Forgot Password ကွာခြားချက်
74. Password Reset Token ထုတ်ခြင်းနဲ့ Hash သိမ်းခြင်း
75. Expiry၊ Single Use နဲ့ Account Enumeration
76. Reset Password Endpoint
77. Password ပြောင်းပြီး Session များ Revoke လုပ်ခြင်း
78. Admin / Staff-assisted Password Reset
79. Login / Register / Reset Endpoints အတွက် Rate Limiting

### အပိုင်း ၁၀ — Web နဲ့ Mobile မှာ အသုံးပြုခြင်း

80. Browser နဲ့ Mobile Token Storage ကွာခြားချက်
81. React SPA Login / Refresh / Logout Flow
82. HttpOnly Cookie၊ CORS နဲ့ CSRF
83. Flutter မှာ Secure Storage နဲ့ Bearer Token
84. Token Expired ဖြစ်တဲ့အခါ Refresh နဲ့ Retry
85. Refresh မအောင်မြင်တဲ့အခါ Login ပြန်ဝင်စေခြင်း

### အပိုင်း ၁၁ — စမ်းသပ်ခြင်းနဲ့ Deployment

86. Register → Login → Protected API → Refresh → Logout စမ်းခြင်း
87. Role၊ Status နဲ့ Lockout စမ်းခြင်း
88. Expired / Revoked / Reused Token စမ်းခြင်း
89. Integration Tests နဲ့ Test Database
90. Database Schema Changes နဲ့ Deployment Configuration
91. HTTPS၊ Production Secrets နဲ့ Logging
92. API နဲ့ PostgreSQL ကို Deploy လုပ်ခြင်း

**သင်ပြီးရင် Auth code ကို လိုက်ကူးနိုင်ရုံအပြင် Request ဝင်လာချိန်ကနေ Database၊ Token၊ Permission စစ်တဲ့အထိ flow တစ်ခုလုံးကို ရှင်းပြနိုင်ပြီး ကိုယ်တိုင်ပြင်ဆင်တိုးချဲ့နိုင်ဖို့ ရည်ရွယ်ထားပါတယ်။**
