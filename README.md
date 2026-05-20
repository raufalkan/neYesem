# 🥗 Nefsem — Kişisel Beslenme Takip API'si

Nefsem, kullanıcıların günlük öğünlerini, kalori alımlarını ve su tüketimlerini takip edebildiği; kişiselleştirilmiş beslenme planları oluşturabildiği bir **ASP.NET Core Web API** uygulamasıdır.

---

## 📌 İçindekiler

1. [Proje Hakkında](#proje-hakkında)
2. [Teknoloji Yığını](#teknoloji-yığını)
3. [Kurulum](#kurulum)
4. [Veritabanı Şeması](#veritabanı-şeması)
5. [API Referansı](#api-referansı)
   - [Auth — Kimlik Doğrulama](#auth--kimlik-doğrulama)
   - [Profile — Kullanıcı Profili](#profile--kullanıcı-profili)
   - [Food — Besinler](#food--besinler)
   - [MealLog — Öğün Kaydı](#meallog--öğün-kaydı)
   - [Water — Su Takibi](#water--su-takibi)
   - [Favorite — Favoriler](#favorite--favoriler)
   - [WeeklyPlan — Haftalık Plan](#weeklyplan--haftalık-plan)
6. [Kalori Hesaplama Mantığı](#kalori-hesaplama-mantığı)
7. [Kimlik Doğrulama Sistemi](#kimlik-doğrulama-sistemi)
8. [Ön Yüklenmiş Besin Veritabanı](#ön-yüklenmiş-besin-veritabanı)
9. [Güvenlik Notları](#güvenlik-notları)

---

## Proje Hakkında

Nefsem'in sunduğu özellikler:

- **Öğün kaydı** → Günlük yediklerinizi porsiyonla birlikte kaydedin, toplam kaloriyi görün
- **Su takibi** → Günlük su hedefi kilo bazlı hesaplanır (kg × 35 ml)
- **Kişisel profil** → Boy, kilo, yaş, aktivite seviyesi ve hedefe göre günlük kalori hedefi otomatik hesaplanır
- **Haftalık plan** → Haftalık öğün planı oluşturun
- **Favoriler** → Sevdiğiniz besinleri listeleyin
- **80 adet Türk mutfağı besini** ön yüklü olarak gelir

---

## Teknoloji Yığını

| Katman | Teknoloji |
|---|---|
| Dil / Çatı | C# / ASP.NET Core (.NET 8) |
| Veritabanı | SQLite (dosya tabanlı — `nefsem.db`) |
| ORM | Entity Framework Core 8 |
| Kimlik Doğrulama | Session tabanlı (Dağıtılmış Bellek Önbelleği) |
| Şifre Hashleme | SHA-256 + tuz |
| Statik Dosyalar | `wwwroot/` klasöründen servis edilir |
| CORS | Tüm origin'lere açık (`AllowAll` politikası) |

---

## Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Adımlar

```bash
# 1. Projeyi klonlayın
git clone <repo-url>
cd Nefsem

# 2. Bağımlılıkları yükleyin
dotnet restore

# 3. Uygulamayı çalıştırın
dotnet run
```

Uygulama ilk çalıştığında:
- `nefsem.db` SQLite veritabanını otomatik olarak oluşturur
- 80 adet Türk mutfağı besini ile veritabanını doldurur

API varsayılan olarak şu adreste çalışır: `http://localhost:5000`

---

## Veritabanı Şeması

```
┌──────────┐     1:1      ┌─────────────┐
│   User   │◄────────────►│ UserProfile │
└──────────┘              └─────────────┘
     │
     │ 1:N
     ├──────────────► MealLog ──► Food
     ├──────────────► WaterLog
     ├──────────────► Favorite ──► Food
     └──────────────► WeeklyPlan ──► Food
```

### User (Kullanıcı)

| Alan | Tip | Açıklama |
|---|---|---|
| `Id` | int | Birincil anahtar |
| `Username` | string | Kullanıcı adı |
| `Email` | string | Benzersiz e-posta adresi |
| `PasswordHash` | string | SHA-256 ile hashlenmiş şifre |
| `CreatedAt` | DateTime | Kayıt tarihi |

### UserProfile (Kullanıcı Profili)

| Alan | Tip | Açıklama |
|---|---|---|
| `Weight` | double | Kilo (kg) |
| `Height` | double | Boy (cm) |
| `Age` | int | Yaş |
| `Gender` | string | `"male"` / `"female"` |
| `ActivityLevel` | string | `sedentary` `light` `moderate` `active` `veryactive` |
| `Goal` | string | `"lose"` / `"maintain"` / `"gain"` |
| `DietPreference` | string | `"normal"` / `"vegetarian"` / `"vegan"` |
| `DailyCalorieGoal` | int | Hesaplanan günlük kalori hedefi |

### Food (Besin)

| Alan | Tip | Açıklama |
|---|---|---|
| `Name` | string | Besin adı |
| `Emoji` | string | Görsel emoji |
| `Calories` | int | Bir porsiyon kalori |
| `Protein` | double | Protein (g) |
| `Carbs` | double | Karbonhidrat (g) |
| `Fat` | double | Yağ (g) |
| `MealType` | string | `breakfast` `lunch` `dinner` `snack` `all` |
| `DietType` | string | `normal` `vegetarian` `vegan` |
| `IsActive` | bool | Yumuşak silme bayrağı |

### MealLog (Öğün Kaydı)

| Alan | Tip | Açıklama |
|---|---|---|
| `FoodId` | int | Kaydedilen besin |
| `MealType` | string | Öğün türü |
| `Portion` | double | Porsiyon çarpanı (1.0 = tam porsiyon) |
| `CaloriesConsumed` | int | `Besin Kalori × Porsiyon` |
| `LogDate` | DateTime | Kayıt günü |

### WaterLog (Su Kaydı)

| Alan | Tip | Açıklama |
|---|---|---|
| `AmountMl` | int | Tüketilen su miktarı (ml) |
| `LogDate` | DateTime | Kayıt günü |

### WeeklyPlan (Haftalık Plan)

| Alan | Tip | Açıklama |
|---|---|---|
| `DayOfWeek` | string | Haftanın günü (ör. `"Monday"`) |
| `MealType` | string | Öğün türü |
| `WeekStartDate` | DateTime | Haftanın başlangıç tarihi (Pazartesi) |

---

## API Referansı

> Tüm endpoint'ler için temel URL: `http://localhost:5000/api`
>
> Oturum cookie'si (`Nefsem.Session`) otomatik olarak yönetilir.

---

### Auth — Kimlik Doğrulama

#### `POST /api/auth/register` — Kayıt Ol

```json
// İstek Gövdesi
{
  "username": "rauf",
  "email": "rauf@example.com",
  "password": "sifre1234"
}

// Başarılı Yanıt (200)
{
  "message": "Kayıt başarılı",
  "userId": 1,
  "username": "rauf"
}
```

**Kurallar:** Şifre min. 8 karakter, e-posta `@` içermeli, aynı e-posta tekrar kullanılamaz.

---

#### `POST /api/auth/login` — Giriş Yap

```json
// İstek Gövdesi
{
  "email": "rauf@example.com",
  "password": "sifre1234"
}

// Başarılı Yanıt (200)
{
  "message": "Giriş başarılı",
  "userId": 1,
  "username": "rauf"
}
```

---

#### `POST /api/auth/logout` — Çıkış Yap

Oturumu sonlandırır. İstek gövdesi gerekmez.

---

#### `GET /api/auth/check` — Oturum Kontrol Et

```json
// Giriş yapılmışsa
{ "loggedIn": true, "userId": 1, "username": "rauf" }

// Giriş yapılmamışsa
{ "loggedIn": false }
```

---

### Profile — Kullanıcı Profili

> Tüm endpoint'ler oturum gerektirir.

#### `GET /api/profile` — Profili Getir

Kullanıcının profilini ve hesaplanmış günlük kalori hedefini döndürür.

#### `POST /api/profile` — Profil Oluştur

```json
{
  "weight": 75.0,
  "height": 178.0,
  "age": 28,
  "gender": "male",
  "activityLevel": "moderate",
  "goal": "lose",
  "dietPreference": "normal"
}
```

Sistem, verilen bilgilere göre **Mifflin-St Jeor formülü** ile günlük kalori hedefini otomatik hesaplar (bkz. [Kalori Hesaplama](#kalori-hesaplama-mantığı)).

#### `PUT /api/profile` — Profili Güncelle

Aynı format, mevcut profili günceller ve kalori hedefini yeniden hesaplar.

#### `DELETE /api/profile` — Profili Sil

---

### Food — Besinler

#### `GET /api/food` — Besinleri Listele

Filtreler sorgu parametresiyle uygulanır:

| Parametre | Örnek | Açıklama |
|---|---|---|
| `mealType` | `?mealType=breakfast` | Öğün türüne göre filtrele |
| `dietType` | `?dietType=vegan` | Diyet tipine göre filtrele |
| `search` | `?search=yumurta` | Ada göre arama (büyük/küçük harf duyarsız) |

```bash
# Örnekler
GET /api/food
GET /api/food?mealType=breakfast
GET /api/food?search=tavuk&dietType=normal
```

#### `GET /api/food/{id}` — Belirli Bir Besini Getir

#### `POST /api/food` — Yeni Besin Ekle *(oturum gerekir)*

```json
{
  "name": "Zeytinyağlı Fasulye",
  "emoji": "🫘",
  "calories": 180,
  "protein": 7.0,
  "carbs": 22.0,
  "fat": 6.0,
  "mealType": "lunch",
  "category": "savory",
  "dietType": "vegan",
  "imageColor": "#4CAF50"
}
```

#### `PUT /api/food/{id}` — Besini Güncelle *(oturum gerekir)*

#### `DELETE /api/food/{id}` — Besini Sil *(oturum gerekir)*

> Silme işlemi veritabanından kaldırmaz; `IsActive = false` yaparak **yumuşak silme** uygular.

---

### MealLog — Öğün Kaydı

> Tüm endpoint'ler oturum gerektirir.

#### `GET /api/meallog?date=2024-01-15` — Günlük Öğünleri Getir

`date` parametresi girilmezse bugünün kayıtları gelir.

```json
// Yanıt
{
  "logs": [
    {
      "id": 1,
      "mealType": "breakfast",
      "portion": 1.0,
      "caloriesConsumed": 320,
      "food": { "name": "Menemen", "emoji": "🍳", "calories": 320, ... }
    }
  ],
  "totalCalories": 320,
  "date": "2024-01-15"
}
```

#### `POST /api/meallog` — Öğün Kaydet

```json
{
  "foodId": 3,
  "mealType": "breakfast",
  "portion": 1.5
}
```

`portion` çarpanı olarak çalışır: `1.0` = tam porsiyon, `0.5` = yarım, `2.0` = çift.

Kalori: `Food.Calories × portion` otomatik hesaplanır.

#### `PUT /api/meallog/{id}` — Öğün Kaydını Güncelle

```json
{ "mealType": "lunch", "portion": 0.5 }
```

#### `DELETE /api/meallog/{id}` — Öğün Kaydını Sil

---

### Water — Su Takibi

> Tüm endpoint'ler oturum gerektirir.

#### `GET /api/water?date=2024-01-15` — Günlük Su Kaydını Getir

```json
{
  "logs": [{ "id": 1, "amountMl": 250, "logDate": "..." }],
  "totalMl": 750,
  "goalMl": 2625,
  "date": "2024-01-15"
}
```

`goalMl` = Kullanıcının kilosu × 35. Profil yoksa varsayılan 2500 ml.

#### `POST /api/water` — Su Kaydı Ekle

```json
{ "amountMl": 250 }
```

#### `DELETE /api/water/{id}` — Belirli Su Kaydını Sil

#### `DELETE /api/water/reset?date=2024-01-15` — Günün Tüm Su Kayıtlarını Sıfırla

---

### Favorite — Favoriler

> Tüm endpoint'ler oturum gerektirir.

#### `GET /api/favorite` — Tüm Favorileri Getir

Her favori, tam besin bilgisiyle birlikte döner.

#### `POST /api/favorite` — Favorilere Ekle

```json
{
  "foodId": 5,
  "listName": "Kahvaltılıklar"
}
```

`listName` girilmezse varsayılan olarak `"Favorilerim"` kullanılır. Aynı besin iki kez eklenemez.

#### `PUT /api/favorite/{id}` — Liste Adını Güncelle

```json
{ "listName": "Diyet Listem" }
```

#### `DELETE /api/favorite/{id}` — Favoriden Kaldır

---

### WeeklyPlan — Haftalık Plan

> Tüm endpoint'ler oturum gerektirir.

#### `GET /api/weeklyplan` — Haftalık Planı Getir

```json
{
  "plans": [
    {
      "dayOfWeek": "Monday",
      "mealType": "breakfast",
      "food": { "name": "Menemen", ... }
    }
  ],
  "weekStart": "2024-01-15"
}
```

#### `POST /api/weeklyplan` — Plana Öğün Ekle

```json
{
  "foodId": 2,
  "dayOfWeek": "Monday",
  "mealType": "breakfast"
}
```

> Aynı gün + öğün kombinasyonu zaten varsa, yeni bir kayıt oluşturmak yerine mevcut kaydı **günceller**.

#### `PUT /api/weeklyplan/{id}` — Plandaki Besini Değiştir

```json
{ "foodId": 7 }
```

#### `DELETE /api/weeklyplan/{id}` — Plandan Kaldır

---

## Kalori Hesaplama Mantığı

Profil oluşturulduğunda ya da güncellendiğinde sistem şu formülü kullanır:

### 1. BMR (Bazal Metabolik Hız) — Mifflin-St Jeor

```
Erkek:  BMR = (10 × kilo) + (6.25 × boy) - (5 × yaş) + 5
Kadın:  BMR = (10 × kilo) + (6.25 × boy) - (5 × yaş) - 161
```

### 2. TDEE (Günlük Toplam Enerji Harcaması)

| Aktivite Seviyesi | Çarpan |
|---|---|
| `sedentary` — Hareketsiz | 1.20 |
| `light` — Hafif aktif | 1.375 |
| `moderate` — Orta aktif | 1.55 |
| `active` — Aktif | 1.725 |
| `veryactive` — Çok aktif | 1.90 |

```
TDEE = BMR × aktivite çarpanı
```

### 3. Hedefe Göre Düzeltme

| Hedef | Düzeltme |
|---|---|
| `lose` — Kilo vermek | TDEE − 500 kcal |
| `maintain` — Korumak | TDEE |
| `gain` — Kilo almak | TDEE + 300 kcal |

**Örnek:** 75 kg, 178 cm, 28 yaş, erkek, orta aktif, kilo vermek
```
BMR  = (10×75) + (6.25×178) - (5×28) + 5 = 1802.5
TDEE = 1802.5 × 1.55 = 2793.9
Hedef = 2793.9 - 500 = ~2294 kcal/gün
```

---

## Kimlik Doğrulama Sistemi

Nefsem **session tabanlı** kimlik doğrulama kullanır (JWT değil).

```
Kullanıcı giriş yapar
       ↓
Sunucu bir Session ID üretir
       ↓
Session ID, cookie olarak tarayıcıya gönderilir (Nefsem.Session)
       ↓
Sonraki isteklerde cookie otomatik gönderilir
       ↓
Sunucu session'dan UserId'yi okur → yetkilendirme tamamlanır
```

**Cookie Ayarları:**
- `HttpOnly: true` → JavaScript erişemez (XSS koruması)
- `SameSite: Lax` → CSRF koruması
- `Idle Timeout: 120 dakika` → 2 saat hareketsizlikte oturum sona erer

---

## Ön Yüklenmiş Besin Veritabanı

Uygulama ilk çalıştığında **80 adet Türk mutfağı besini** otomatik eklenir:

| Kategori | Adet | Örnekler |
|---|---|---|
| Kahvaltı | 20 | Menemen, Sucuklu Yumurta, Omlet, Peynirli Tost, Pancake |
| Öğle Yemeği | 20 | Tavuk Şiş, Köfte & Pilav, Hamburger, Pizza, Salata |
| Akşam Yemeği | 20 | Adana Kebap, Tavuk Sote, Et Sote, Urfa Kebap |
| Atıştırmalık | 20 | Baklava, Dondurma, Ayran, Waffle, Smoothie |

Her besinde şunlar bulunur: isim, emoji, kalori, protein, karbonhidrat, yağ, öğün tipi, diyet tipi ve renk kodu.

---

## Güvenlik Notları

> Bu notlar üretim ortamına geçmeden önce ele alınmalıdır.

| Konu | Mevcut Durum | Önerilen İyileştirme |
|---|---|---|
| Şifre tuzu | Hard-coded `"nefsem_salt_2024"` | Her kullanıcı için benzersiz rastgele tuz |
| CORS | Tüm origin'lere açık | Sadece güvenilir origin'lere izin ver |
| HTTPS | Zorunlu değil | Production'da HTTPS zorunlu kılınmalı |
| Rate limiting | Yok | Brute-force saldırılarına karşı eklenmeli |
| Şifre hashleme | SHA-256 | BCrypt veya Argon2 önerilir |

---

## Proje Yapısı

```
Nefsem/
├── Controllers/
│   ├── AuthController.cs        ← Kayıt, giriş, çıkış
│   ├── ProfileController.cs     ← Kullanıcı profili & kalori hesabı
│   ├── FoodController.cs        ← Besin CRUD & filtreleme
│   ├── MealLogController.cs     ← Günlük öğün takibi
│   ├── WaterController.cs       ← Su tüketimi takibi
│   ├── FavoriteController.cs    ← Favori besinler
│   └── WeeklyPlanController.cs  ← Haftalık öğün planlama
├── Models/
│   ├── User.cs
│   ├── UserProfile.cs
│   ├── Food.cs
│   ├── MealLog.cs
│   ├── WaterLog.cs
│   ├── Favorite.cs
│   └── WeeklyPlan.cs
├── Data/
│   └── AppDbContext.cs          ← EF Core context & seed data
├── wwwroot/                     ← Statik dosyalar (frontend)
├── Program.cs                   ← Uygulama başlangıç noktası
├── appsettings.json             ← Yapılandırma
├── Nefsem.API.csproj
└── nefsem.db                    ← SQLite veritabanı (otomatik oluşur)
```

---

*Nefsem API — Sağlıklı beslenme, akıllı takip.*
