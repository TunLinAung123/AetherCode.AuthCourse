# AuthCourse — လက်ရှိအခြေအနေ

[သင်ရိုးစာရင်း](docs/00-Tableof_Contents.md) · [ရေးသားပုံ](AGENTS.md)

## တင်ပြီးသော သင်ခန်းစာ

[Chapter 47 — Password Hashing and Verification](docs/47-Chapter%2047.md) အထိ တင်ပြီးပါပြီ။ RegisterService က BcryptPasswordHasher.Hash ကို သုံးထားပြီး Login အတွက် Verify ကို ပြင်ဆင်ထားပါတယ်။ Chapter 47 ရဲ့ C# နဲ့ SQL နမူနာတွေကို Build / Run မစမ်းရသေးပါ။

## နောက်တစ်ခန်း — Chapter 48 — Login Flow နဲ့ Generic Error Responses

1. [Chapter 46](docs/46-Chapter%2046.md) ထဲက Register flow နဲ့ Chapter 47 ထဲက Verify method ကို ဖတ်ပါ။ လိုအပ်ရင် Chapter 44–45 မှာ users table နဲ့ phone number validation ကို ပြန်စစ်ပါ။
2. Login request ကနေ controller၊ service၊ repository အထိ အဆင့်လိုက်ရေးပါ။ သိမ်းထားတဲ့ hash နဲ့ password ကို Verify လုပ်ပြီး response ပြန်ပုံကို ထည့်ပါ။
3. Login အောင်မြင်တာ၊ ဖုန်းနံပါတ်မရှိတာ၊ password မှားတာနဲ့ input မပြည့်စုံတာကို စမ်းပြပါ။ Account မရှိတာနဲ့ password မှားတာအတွက် တူညီတဲ့ status နဲ့ message ပြန်ပုံကို ပြပါ။ Password နဲ့ hash ကို response သို့မဟုတ် log ထဲ မထည့်ပါနဲ့။
4. သင်ခန်းစာအပြည့်အစုံကို `docs/48-Chapter 48.md` မှာ ထည့်ပါ။ သင်ရိုးစာရင်းနဲ့ ဒီဖိုင်ကို တစ်ခါတည်း ပြင်ပြီး GitHub မှာ တင်ပါ။

Chapter 49 မှာ JWT Options နဲ့ Token Service၊ Chapter 50 မှာ Access Token ထုတ်ခြင်းနဲ့ Validate လုပ်ခြင်းကို ဆက်ရေးပါမယ်။
