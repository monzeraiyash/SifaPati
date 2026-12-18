# ŞifaPati – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

## Öğrenci Bilgileri

- **Öğrenci Numarası** B231210571
- **Adı Soyadı** MONZER AIYASH
- **Ders** WEB PROGRAMLAMA
- **Ders Grubu** 1. Öğretim B
- **GitHub Bağlantısı** https://github.com/monzeraiyash/SifaPati

## Proje tanıtımı

ŞifaPati, tek bir veteriner kliniğinde randevuları, muayene notlarını ve aşı kayıtlarını takip etmek için bireysel olarak geliştirilen bir web uygulamasıdır. Örneğin Pamuk’un sahibi, yaklaşan aşı tarihini öğrenebilir ve uygun bir veteriner hekimden randevu alabilir. Bu işlemleri hem web sitesinden hem de MCP (Model Context Protocol) sunucusuna bağlanan bir yapay zekâ asistanından yapabilir.

| Rol | Yetkiler |
| --- | --- |
| Üye | Kendi hayvanlarını, aşı kayıtlarını ve randevularını yönetir. Tamamlanan muayenelerin notlarını okur. |
| Veteriner | Kendisine atanan talepleri onaylar veya reddeder. Onayladığı ya da yönetici tarafından onaylanan randevuyu tamamlar ve muayene notunu yazar. |
| Admin | Hizmetleri, hekimleri ve klinik saatlerini yönetir. Tüm hekimlerin bekleyen randevuları için karar verebilir. |

ŞifaPati, C# ve ASP.NET Core MVC (.NET 10 LTS) ile geliştirilmiştir. ASP.NET Core Identity hesapları ve rolleri yönetir. Arayüzde Razor, HTML5, CSS3, Bootstrap 5, JavaScript ve jQuery kullanılır. Form verileri hem tarayıcıda hem de sunucuda doğrulanır.

Ekran görüntüleri ve örnek çağrılar aynı test senaryosuna aittir. Pamuk’un aşı takvimi sorgulandı ve 25 Aralık 2026 için bir muayene randevusu oluşturuldu.

## Üyelik ve giriş

Hayvan sahibi **Üye Ol** sayfasında e-posta adresini ve parolasını girer. ASP.NET Core Identity yeni hesaba **Üye** rolünü atar. Yerel kurulumda e-posta gönderimi yapılandırılmadığında kullanıcı **Hesabımı onayla** bağlantısıyla kaydını tamamlar. Ardından **Giriş Yap** sayfasından hesabına erişebilir.

![ŞifaPati üyelik formu ve parola kuralları](docs/ekran-goruntuleri/uyelik.png)

## Veritabanı modeli

Veri modeli Entity Framework Core ile Code First yaklaşımına göre tanımlanır. Migration dosyaları bu modeli SQL Server üzerinde oluşturur. ER diyagramında kliniğe ait 10 tablo ile Identity’nin hesap ve rol ilişkilerini gösteren 3 tablo yer alır. Identity tablolarında yalnızca ilgili alanlar gösterilmiştir. `PK` birincil anahtarı, `FK` yabancı anahtarı, `UK` ise benzersiz alanı belirtir.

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
- **Çalışma saatleri** — Tek kliniğin haftalık saatleri `KlinikCalismaGunleri` tablosunda gün başına bir satır olarak saklanır. Bu tablo başka bir tabloya yabancı anahtarla bağlı değildir. Randevu servisi seçilen tarihin haftanın hangi gününe denk geldiğini bulur ve klinik saatleriyle hekimin müsaitlik aralıklarını karşılaştırır.
- **Randevular** — Her randevu bir hayvana, bir hekime ve bir hizmete bağlıdır. Hizmetin adı, süresi ve ücreti randevuya ayrıca kaydedilir. Böylece hizmet tarifesi değiştiğinde geçmiş randevuların bilgileri korunur. Muayene notu yalnızca tamamlanan randevuya yazılabilir.

## Yönetim paneli

İlk kurulumda SQL Server LocalDB veritabanını oluşturmak için Visual Studio Paket Yöneticisi Konsolunda `SifaPati` projesini seçip `Update-Database` komutunu çalıştırın. Ödevde belirtilen yönetici e-postasını ve parolasını projenin yerel `User Secrets` ayarlarına sırasıyla `Yonetici:Eposta` ve `Yonetici:Parola` olarak kaydedin. Ardından depo kökünde `dotnet run --project SifaPati --launch-profile http -- --yonetici-olustur` komutunu bir kez çalıştırın. Yönetici hesabı oluşturulduktan sonra uygulamayı Visual Studio üzerinden başlatabilirsiniz.

Yönetici, **Yönetim Paneli** üzerinden randevu taleplerini onaylayabilir veya reddedebilir, veterinerlerin uzmanlık alanlarını ve müsaitliklerini düzenleyebilir, hizmetlerin süre ve ücretlerini güncelleyebilir ve kliniğin haftalık çalışma saatlerini belirleyebilir. `/YonetimPaneli` adresine erişim sunucuda `Admin` rolüyle sınırlandırılmıştır.

![Yönetim panelinde randevu, veteriner, hizmet ve klinik saati yönetimi](docs/ekran-goruntuleri/yonetim-paneli.png)

## Klinik çalışma saatleri

ŞifaPati tek bir kliniğin haftalık çalışma saatlerini tutar. Herkes **Klinik saatleri** sayfasını görebilir. Yönetici her gün için açılış ve kapanış saatlerini düzenler. İki alan da boş bırakılırsa klinik o gün kapalıdır.

Bir randevunun tüm süresi hem kliniğin çalışma saatlerine hem de hekimin müsait olduğu aralığa sığmalıdır. Örneğin klinik saat 11.00'de kapanıyorsa 30 dakikalık bir hizmet en geç 10.30'da başlayabilir. MVC randevu sayfası ve MCP araçları bu kontrolü aynı randevu servisi üzerinden yapar.

![Klinik çalışma saatlerinin yönetici görünümü](docs/ekran-goruntuleri/klinik-saatleri.png)

## Hayvanlar ve aşı kayıtları

Üye, **Hayvanlarım** sayfasında birden fazla hayvan kaydedebilir. Her kayıt oturum açan üyeye bağlanır. Üye, adres çubuğunda hayvan veya randevu numarasını değiştirse bile başka bir üyenin kayıtlarına erişemez.

![Üyenin hayvanları, hayvan numaraları ve kayıt işlemleri](docs/ekran-goruntuleri/hayvanlarim.png)

**Aşı kayıtları** sayfasında üye aşı adını, aşının yapıldığı tarihi ve sonraki doz tarihini kaydeder. Aşı tarihi hayvanın doğum tarihinden önce olamaz. Pamuk’un aşı geçmişinde Karma ve Kuduz kayıtları bulunur. 17 Aralık itibarıyla yalnızca Karma aşısının 24 Aralık’taki dozu yaklaşan dozlar arasındadır.

![Pamuk’un aşı kayıtları ve REST API’den gelen yaklaşan dozu](docs/ekran-goruntuleri/asi-kayitlari.png)

## Randevu süreci

### Saat seçimi

Üye, **Randevu Al** sayfasında hayvanı, hizmeti ve tarihi seçer. Sistem, hizmeti sunan hekimlerin uygun başlangıç saatlerini gösterir. Hizmet süresinin tamamı için hem hekimin hem de hayvanın diğer randevularıyla çakışma kontrolü yapılır. Örnekte Deniz Can için son uygun başlangıç saati 10.30’dur.

![25 Aralık’ta Pamuk için 30 dakikalık muayeneye uygun hekimler](docs/ekran-goruntuleri/randevu-al.png)

### Üyenin görünümü

MCP Inspector üzerinden oluşturulan talep üyenin **Randevularım** sayfasında **Bekliyor** durumunda göründü.

![Üyenin ekranında Pamuk’un 10.30–11.00 arasındaki randevusu](docs/ekran-goruntuleri/randevularim.png)

Üye, tamamlanmamış bir randevuyu silebilir veya hayvanı, hizmeti, hekimi, tarihi ve saati değiştirebilir. Sistem düzenlenen randevunun kendi saatini boş sayarak uygunluğu yeniden hesaplar. Çakışma varsa eski kayıt korunur. Değişiklik kaydedilirse aynı randevu yeniden onaya gider. Eski ekran üzerinden verilen karar güncel kayda uygulanmaz.

### Hekimin görünümü

Veteriner hekim, **Randevularım** sayfasının **Hekim olarak randevularım** bölümünde yalnızca kendisine atanan talepleri değerlendirir. Yönetici ise **Yönetim Paneli** üzerinden tüm bekleyen talepleri görebilir.

![Deniz Can’ın ekranında aynı talep için Onayla ve Reddet düğmeleri](docs/ekran-goruntuleri/hekim-randevulari.png)

Reddedilen talebin saati yeniden açılır. Onaylanan randevuyu ilgili hekim **Tamamla** düğmesiyle kapatır ve ardından muayene notunu girer. Hayvan sahibi bu notu kendi randevu geçmişinde görebilir.

## REST API ile aşı takvimi

`GET /api/hayvanlar/{hayvanId}/asi-takvimi` oturum açmış üyenin seçtiği hayvanın aşı takvimini getirir. Üye kimliği oturumdan alınır. Servis, hayvan numarasını ve sahip kimliğini aynı LINQ sorgusunda kontrol eder. API, takvim için gereken alanları `AsiTakvimiDto` ile döndürür.

`asiGecmisi` yapılan aşıları en yeniden en eskiye sıralar. `yaklasanDozlar` sonraki doz tarihi İstanbul saatine göre bugün veya daha sonra olan kayıtları en yakın tarihten başlayarak gösterir. Aşı kaydı bulunmayan bir hayvan için iki liste de boştur. Üye, **Hayvanlarım** sayfasından hayvanının **Aşı kayıtları** sayfasına girip **Yaklaşan dozlar** bölümünü açtığında uygulama bu ucu çağırır.

### Örnek istek

Aşağıdaki istek Pamuk’un sahibinin oturumuyla yerel test sunucusuna gönderildi. Örnekte oturum çerezi gösterilmemiştir.

```http
GET /api/hayvanlar/1/asi-takvimi HTTP/1.1
Host: 127.0.0.1:51947
Accept: application/json
```

### Örnek yanıt

17 Aralık 2026 tarihinde sunucu `200 OK` durum koduyla aşağıdaki verileri döndürdü.

```json
{
  "hayvanId": 1,
  "hayvanAdi": "Pamuk",
  "asiGecmisi": [
    {
      "asiKaydiId": 1,
      "asiAdi": "Karma",
      "yapildigiTarih": "2026-11-25",
      "sonrakiDozTarihi": "2026-12-24"
    },
    {
      "asiKaydiId": 2,
      "asiAdi": "Kuduz",
      "yapildigiTarih": "2026-10-11",
      "sonrakiDozTarihi": "2026-12-09"
    }
  ],
  "yaklasanDozlar": [
    {
      "asiAdi": "Karma",
      "sonrakiDozTarihi": "2026-12-24"
    }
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

`ModelContextProtocol.AspNetCore` ile oluşturulan sunucu, `/mcp` yolunda Streamable HTTP üzerinden üç araç sunar. Sunucu her istekte erişim anahtarını ve güncel Üye yetkisini kontrol eder. MCP Inspector ile denemek için üye hesabınızla **Hayvanlarım** sayfasını açın ve **MCP erişim anahtarı oluştur** düğmesine basın. Anahtar 15 dakika geçerlidir. Inspector'da uygulamanın adresine `/mcp` ekleyin ve `Authorization` başlığının değerini `Bearer <kişisel anahtar>` olarak girin. Visual Studio'nun HTTPS profilinde adres `https://localhost:7228/mcp` olur.

Bu rapordaki örnekler ayrı bir test veritabanında ve geçici bir yerel bağlantı noktasında çalıştırıldı. Projenin HTTP profiliyle denemek için depo kökünde `dotnet run --project SifaPati --launch-profile http` komutunu çalıştırın. Bu profilde Inspector bağlantısı `http://localhost:5068/mcp` olur. **Tools** bölümünden aracı seçip aşağıdaki örneklere kendi verilerinizi girerek çağırabilirsiniz.

### asi_takvimi

“Pamuk’un bir sonraki aşısı ne zaman?” sorusu için örnek araç çağrısı

```json
{
  "name": "asi_takvimi",
  "arguments": {
    "hayvanAdi": "Pamuk",
    "hayvanId": null
  }
}
```

Araç, üyeyi erişim anahtarından tanır ve yalnızca o üyeye ait hayvanlarda arama yapar. Aşı geçmişini ve yaklaşan dozları REST API ile aynı `AsiKaydiService.TakvimiGetirAsync` metodundan alır. Üyenin aynı adda iki hayvanı varsa araç eşleşen numaraları bildirir. Tek eşleşme varsa `hayvanId` boş bırakılabilir. Birden fazla eşleşme varsa üye, seçtiği hayvanın numarasını `hayvanId` alanına girer. Örnekte hem araç hem de REST API, Pamuk’un bir sonraki Karma dozu için 24 Aralık 2026 tarihini döndürdü.

![MCP Inspector'da Pamuk'un aşı geçmişi ve yaklaşan dozu](docs/ekran-goruntuleri/mcp-asi-takvimi.png)

### uygun_saatler

“25 Aralık’ta muayene için hangi hekimler müsait?” sorusu için örnek araç çağrısı. Hizmet numarası **Hizmetler** sayfasında görülebilir.

```json
{
  "name": "uygun_saatler",
  "arguments": {
    "hizmetId": 1,
    "tarih": "2026-12-25"
  }
}
```

Araç, 30 dakikalık muayene için Aylin Ak’ın **09.00–10.00**, Deniz Can’ın **10.00–10.30** arasında randevuya başlayabileceğini gösterdi. `ilkBaslangic` ve `sonBaslangic` aralığa dahildir. Uygun saat yoksa `saatler` listesi boş döner.

MVC ve MCP, uygun saatleri `RandevuService` içinde aynı kurallarla hesaplar. Bu araç hizmet ve tarihe göre klinik saatlerini, hekimin müsaitliğini ve dolu saatlerini kontrol eder. Hayvanın kendi randevuları ayrıca rezervasyon sırasında kontrol edilir.

![MCP Inspector'da muayene için uygun hekimler ve başlangıç saatleri](docs/ekran-goruntuleri/mcp-uygun-saatler.png)

### randevu_olustur

Üye, **Hayvanlarım** sayfasındaki **Hayvan no** değerini `hayvanId` olarak kullanır. Aynı adlı hayvanları ayırt etmek için tablodaki tür, ırk ve doğum tarihi bilgilerini kontrol edebilir. Hizmet numarasını **Hizmetler** sayfasından, veteriner numarasını ve uygun başlangıç saatini `uygun_saatler` sonucundan alır. Saatler İstanbul saatine göredir.

Pamuk için Deniz Can’ın son uygun başlangıç saati seçildi.

```json
{
  "name": "randevu_olustur",
  "arguments": {
    "hayvanId": 1,
    "hizmetId": 1,
    "veterinerId": 2,
    "tarih": "2026-12-25",
    "saat": "10:30"
  }
}
```

Araç sahip kimliğini erişim anahtarından, süre ve ücreti hizmet kaydından alır. MVC sayfasının kullandığı `RandevuService.KaydetAsync` metodu, kayıt anında sahipliği ve hizmetin tüm süresi boyunca müsaitliği kontrol eder. Örnekte 25 Aralık 2026 günü 10.30–11.00 arasındaki muayene randevusu 500 TL ücretle **Bekliyor** durumunda kaydedildi. Hekimin veya hayvanın başka bir randevusu varsa ya da hizmet hekimin çalışma saatlerine sığmıyorsa araç sebebini bildirir.

![MCP Inspector'da Bekliyor durumunda oluşturulan randevu](docs/ekran-goruntuleri/mcp-randevu-olustur.png)
