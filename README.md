# ŞifaPati – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri

- **Öğrenci Numarası :** B231210571
- **Adı Soyadı :** MONZER AIYASH
- **Ders :** WEB PROGRAMLAMA
- **Ders Grubu :** 1. Öğretim B
- **GitHub Bağlantısı :** https://github.com/monzeraiyash/SifaPati

## Proje Tanıtımı

ŞifaPati, Web Programlama dersi kapsamında ASP.NET Core MVC (.NET 10) ile geliştirilen bir veteriner kliniği randevu ve hasta takip sistemidir. Hayvan sahipleri evcil hayvanlarını kaydeder, uygun bir hekimden randevu alır ve yaklaşan aşı tarihlerini takip eder. Veteriner hekimler kendi randevularını değerlendirir ve tamamladıkları muayenelerin notlarını kaydeder.

Üyeler, REST API üzerinden kendi hayvanlarının aşı takvimini görüntüleyebilir. MCP (Model Context Protocol) sunucusu, bir yapay zekâ asistanı aracılığıyla aşı takvimini sorgulama, uygun saatleri bulma ve randevu oluşturma işlemlerini destekler.

## Üyelik ve giriş

Hayvan sahibi **Üye Ol** sayfasında e-posta adresini ve parolasını girer. ASP.NET Core Identity yeni hesaba **Üye** rolünü atar. Yerel kurulumda e-posta gönderimi yapılandırılmadığında kullanıcı **Hesabımı onayla** bağlantısıyla kaydını tamamlar. Ardından **Giriş Yap** sayfasından hesabına erişebilir.

![ŞifaPati üyelik formu ve parola kuralları](docs/ekran-goruntuleri/uyelik.png)

## Veritabanı modeli

Veritabanı SQL Server üzerinde Entity Framework Core ile Code First yaklaşımı kullanılarak oluşturulur. ER diyagramı klinik tablolarını ve ASP.NET Core Identity'nin hesap ve rol ilişkilerini gösterir. `PK` birincil anahtarı, `FK` yabancı anahtarı, `UK` ise benzersiz alanı belirtir.

```mermaid
erDiagram
    direction LR
    UzmanlikAlanlari {
        int UzmanlikAlaniId PK
        nvarchar UzmanlikAdi
    }
    VeterinerUzmanlikAlanlari {
        int VeterinerId PK, FK
        int UzmanlikAlaniId PK, FK
    }
    VeterinerMusaitlikleri {
        int VeterinerMusaitligiId PK
        int VeterinerId FK
        int Gun
        time Baslangic
        time Bitis
    }
    Veterinerler {
        int VeterinerId PK
        nvarchar KullaniciId FK, UK
        nvarchar AdSoyad
    }
    VeterinerHizmetleri {
        int VeterinerId PK, FK
        int HizmetId PK, FK
    }
    Hizmetler {
        int HizmetId PK
        nvarchar HizmetAdi
        int SureDakika
        decimal Ucret
    }
    Randevular {
        int RandevuId PK
        int EvcilHayvanId FK
        int VeterinerId FK
        int HizmetId FK
        nvarchar HizmetAdi
        int SureDakika
        decimal Ucret
        date Tarih
        time Baslangic
        time Bitis
        int Durum
        nvarchar MuayeneNotu
        int MuayeneNotuSurumu
        int Surum
    }
    EvcilHayvanlar {
        int EvcilHayvanId PK
        nvarchar SahipId FK
        nvarchar Ad
        nvarchar Tur
        nvarchar Irk
        date DogumTarihi
        decimal Kilo
    }
    AsiKayitlari {
        int AsiKaydiId PK
        int EvcilHayvanId FK
        nvarchar AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
    }
    AspNetUsers {
        nvarchar Id PK
        nvarchar Email
        bit EmailConfirmed
    }
    AspNetUserRoles {
        nvarchar UserId PK, FK
        nvarchar RoleId PK, FK
    }
    AspNetRoles {
        nvarchar Id PK
        nvarchar Name
    }
    KlinikCalismaGunleri {
        int Gun PK
        time Acilis
        time Kapanis
    }

    AspNetUsers ||--o{ AspNetUserRoles : "kullanıcı"
    AspNetRoles ||--o{ AspNetUserRoles : "rol"
    AspNetUsers ||--o{ EvcilHayvanlar : "sahip"
    AspNetUsers ||--o| Veterinerler : "hekim hesabı"
    EvcilHayvanlar ||--o{ AsiKayitlari : "aşı geçmişi"
    EvcilHayvanlar ||--o{ Randevular : "hasta"
    Veterinerler ||--o{ Randevular : "hekim"
    Veterinerler ||--o{ VeterinerHizmetleri : "sunar"
    Veterinerler ||--o{ VeterinerMusaitlikleri : "uygun saatler"
    Hizmetler ||--o{ Randevular : "seçilen hizmet"
    Hizmetler ||--o{ VeterinerHizmetleri : "hizmet"
    Veterinerler ||--o{ VeterinerUzmanlikAlanlari : "uzmanlaşır"
    UzmanlikAlanlari ||--o{ VeterinerUzmanlikAlanlari : "alan"
```

- **Hesaplar ve hastalar** — Bir üye birden fazla hayvana sahip olabilir. Her hayvanın `SahipId` alanı tek bir kullanıcıya bağlanır. Her aşı kaydı da tek bir hayvana aittir.
- **Hekimler** — Bir kullanıcı hesabı en fazla bir veteriner profiline bağlanır. `VeterinerHizmetleri` ve `VeterinerUzmanlikAlanlari` ara tabloları, hekimlerin hizmetler ve uzmanlık alanlarıyla çoktan çoğa ilişkilerini tutar.
- **Çalışma saatleri** — Tek kliniğin haftalık saatleri `KlinikCalismaGunleri` tablosunda gün başına bir satır olarak saklanır. Randevu servisi, seçilen günün klinik saatleri ile hekimin müsaitlik aralıklarını birlikte kontrol eder.
- **Randevular** — Her randevu bir hayvana, bir hekime ve bir hizmete bağlıdır. Hizmetin adı, süresi ve ücreti randevuya ayrıca kaydedilir. Böylece hizmet tarifesi değiştiğinde geçmiş randevuların bilgileri korunur. Muayene notu yalnızca tamamlanan randevuya yazılabilir.

## Yönetim paneli

Yönetici, **Yönetim Paneli** üzerinden randevu taleplerini onaylayabilir veya reddedebilir, veterinerlerin uzmanlık alanlarını ve müsaitliklerini düzenleyebilir, hizmetlerin süre ve ücretlerini güncelleyebilir ve kliniğin haftalık çalışma saatlerini belirleyebilir. `/YonetimPaneli` adresine erişim sunucuda `Admin` rolüyle sınırlandırılmıştır.

![Yönetim panelinde randevu, veteriner, hizmet ve klinik saati yönetimi](docs/ekran-goruntuleri/yonetim-paneli.png)

## Klinik çalışma saatleri

ŞifaPati tek bir kliniğin haftalık çalışma saatlerini tutar. Herkes **Klinik saatleri** sayfasını görebilir. Yönetici her gün için açılış ve kapanış saatlerini düzenler. İki alan da boş bırakılırsa klinik o gün kapalıdır.

Bir randevunun tüm süresi hem kliniğin çalışma saatlerine hem de hekimin müsait olduğu aralığa sığmalıdır. Örneğin klinik saat 11.00'de kapanıyorsa 30 dakikalık bir hizmet en geç 10.30'da başlayabilir. MVC randevu sayfası ve MCP araçları bu kontrolü aynı randevu servisi üzerinden yapar.

![Klinik çalışma saatlerinin yönetici görünümü](docs/ekran-goruntuleri/klinik-saatleri.png)

## Üyenin randevularını düzenlemesi ve silmesi

Üye, **Randevularım** sayfasında kendi randevusunu düzenleyebilir veya silme işlemini onaylayarak kaldırabilir. **Düzenle** ekranında hayvan, hizmet, hekim, tarih ve başlangıç saati değiştirilebilir. Sistem uygunluğu yeniden hesaplarken düzenlenen randevunun kendi saatini boş sayar. Başka bir randevuyla çakışma varsa önceki kayıt korunur.

Kaydedilen değişiklik yeniden onaya gider ve aynı randevu numarasıyla **Bekliyor** durumunda görünür. Hekimin veya yöneticinin eski ekrandaki onayı güncellenmiş kayda uygulanmaz. Tamamlanan randevular muayene geçmişinde saklanır.

![Randevularım sayfasında düzenlenen randevu ve üyenin yapabileceği işlemler](docs/ekran-goruntuleri/randevularim.png)

## REST API ile aşı takvimi

`GET /api/hayvanlar/{hayvanId}/asi-takvimi` oturum açmış üyenin seçtiği hayvanın aşı takvimini getirir. Üye kimliği oturumdan alınır. Servis, hayvan numarasını ve sahip kimliğini aynı LINQ sorgusunda kontrol eder. Yanıt yalnızca takvim için gereken alanları içeren bir DTO'dur.

`asiGecmisi` yapılan aşıları en yeniden en eskiye sıralar. `yaklasanDozlar` sonraki doz tarihi İstanbul saatine göre bugün veya daha sonra olan kayıtları en yakın tarihten başlayarak gösterir. Aşı kaydı bulunmayan bir hayvan için iki liste de boştur. Üye, **Hayvanlarım** sayfasından hayvanının **Aşı kayıtları** sayfasına girip **Yaklaşan dozlar** bölümünü açtığında uygulama bu ucu çağırır.

Oturum açmış bir üyenin örnek isteği

```http
GET /api/hayvanlar/7/asi-takvimi HTTP/1.1
Accept: application/json
```

10 Aralık 2026 için örnek yanıt (`200 OK`)

```json
{
  "hayvanId": 7,
  "hayvanAdi": "Pamuk",
  "asiGecmisi": [
    { "asiKaydiId": 12, "asiAdi": "Karma", "yapildigiTarih": "2026-11-15", "sonrakiDozTarihi": "2026-12-15" },
    { "asiKaydiId": 8, "asiAdi": "Kuduz", "yapildigiTarih": "2025-12-01", "sonrakiDozTarihi": "2026-12-01" }
  ],
  "yaklasanDozlar": [
    { "asiAdi": "Karma", "sonrakiDozTarihi": "2026-12-15" }
  ]
}
```

| HTTP durumu | Anlamı |
| --- | --- |
| 200 | Hayvan üyeye aittir ve takvim getirildi. |
| 400 | Hayvan numarası pozitif bir tam sayı olmalıdır. |
| 401 | Kullanıcının geçerli bir oturumu yoktur. |
| 403 | Oturum açan kullanıcı Üye rolünde değildir. |
| 404 | Bu üyeye ait bu numarada bir hayvan bulunamadı. |

## MCP sunucusu

ŞifaPati, `/mcp` yolunda Streamable HTTP üzerinden iki bilgi sorgulama aracı ve bir randevu oluşturma aracı sunar. MCP Inspector ile denemek için üye hesabınızla **Hayvanlarım** sayfasını açın ve **MCP erişim anahtarı oluştur** düğmesine basın. Anahtar 15 dakika geçerlidir. Inspector'da uygulamanın adresine `/mcp` ekleyin ve `Authorization` başlığının değerini `Bearer <kişisel anahtar>` olarak girin. Visual Studio'nun HTTPS profilinde adres `https://localhost:7228/mcp` olur.

Yerel HTTP profiliyle denemek için depo kökünde `dotnet run --project SifaPati --launch-profile http` komutunu çalıştırın. Bu profilde Inspector bağlantısı `http://localhost:5068/mcp` olur. **Tools** bölümünden aracı seçip aşağıdaki örneklere kendi verilerinizi girerek çağırabilirsiniz.

### asi_takvimi

“Pamuk’un bir sonraki aşısı ne zaman?” sorusu için örnek araç çağrısı

```json
{"name":"asi_takvimi","arguments":{"hayvanAdi":"Pamuk"}}
```

Araç, üyeyi erişim anahtarından tanır ve yalnızca o üyeye ait hayvanlarda arama yapar. Aşı geçmişini ve yaklaşan dozları REST API ile aynı `AsiKaydiService.TakvimiGetirAsync` metodundan alır. Üyenin aynı adda iki hayvanı varsa araç eşleşen numaraları bildirir. Üye seçim yaptığında aynı çağrıya `hayvanId` eklenir.

![MCP Inspector'da Pamuk'un aşı geçmişi ve yaklaşan dozu](docs/ekran-goruntuleri/mcp-asi-takvimi.png)

### uygun_saatler

“18 Aralık’ta muayene için hangi hekimler müsait?” sorusu için örnek araç çağrısı. Hizmet numarası **Hizmetler** sayfasında görülebilir.

```json
{"name":"uygun_saatler","arguments":{"hizmetId":1,"tarih":"2026-12-18"}}
```

Araç, hizmetin süresini ve o gün hizmeti verebilecek hekimlerin uygun başlangıç aralıklarını getirir. Örneğin `ilkBaslangic` değeri `10:00` ve `sonBaslangic` değeri `10:15` ise randevu bu iki saat dahil aradaki herhangi bir dakikada başlayabilir. Uygun saat bulunmadığında `saatler` listesi boş döner.

Hesaplama MVC randevu sayfasıyla aynı `RandevuService` metodunu kullanır. Hekimin çalışma saatlerini, hizmet süresini ve hekimin dolu saatlerini dikkate alır. Reddedilen randevular saatleri serbest bırakır. Araç klinik müsaitliğini İstanbul saatine göre gösterir. Randevu alınırken seçilen hayvanın kendi randevuları da kontrol edilir.

![MCP Inspector'da muayene için uygun hekimler ve başlangıç saatleri](docs/ekran-goruntuleri/mcp-uygun-saatler.png)

### randevu_olustur

Üye, **Hayvanlarım** sayfasındaki **Hayvan no** değerini `hayvanId` olarak kullanır. Aynı adlı hayvanları ayırt etmek için tablodaki tür, ırk ve doğum tarihi bilgilerini kontrol edebilir. Hizmet numarasını **Hizmetler** sayfasından, veteriner numarasını ve uygun başlangıç saatini `uygun_saatler` sonucundan alır. Saatler İstanbul saatine göredir.

Örnek çağrı

```json
{"name":"randevu_olustur","arguments":{"hayvanId":1,"hizmetId":1,"veterinerId":2,"tarih":"2026-12-18","saat":"10:30"}}
```

Araç sahip kimliğini erişim anahtarından, süre ve ücreti hizmet kaydından alır. MVC sayfasının kullandığı `RandevuService.KaydetAsync` metodu, kayıt anında sahipliği ve hizmetin tüm süresi boyunca müsaitliği kontrol eder. Başarılı talep **Bekliyor** durumuyla **Randevularım** sayfasında görünür. Hekimin veya hayvanın başka bir randevusu varsa ya da hizmet hekimin çalışma saatlerine sığmıyorsa araç sebebini bildirir.

![MCP Inspector'da Bekliyor durumunda oluşturulan randevu](docs/ekran-goruntuleri/mcp-randevu-olustur.png)
