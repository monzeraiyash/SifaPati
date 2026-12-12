const dozBolumu = document.getElementById("yaklasan-dozlar");
let takvimIstendi = false;

dozBolumu.addEventListener("toggle", async () => {
    if (!dozBolumu.open || takvimIstendi) return;

    takvimIstendi = true;
    const durum = dozBolumu.querySelector('[role="status"]');
    durum.textContent = "Aşı takvimi yükleniyor…";
    try {
        const yanit = await fetch(dozBolumu.dataset.url, { headers: { Accept: "application/json" } });
        if (yanit.status === 401) {
            durum.textContent = "Aşı takvimini görmek için tekrar giriş yapın.";
            takvimIstendi = false;
            return;
        }
        if (!yanit.ok) throw new Error();

        const { yaklasanDozlar } = await yanit.json();
        const liste = dozBolumu.querySelector("ul");
        const tarihBicimi = new Intl.DateTimeFormat("tr-TR", {
            day: "2-digit", month: "2-digit", year: "numeric", timeZone: "UTC"
        });
        for (const doz of yaklasanDozlar) {
            const satir = document.createElement("li");
            const tarih = tarihBicimi.format(new Date(doz.sonrakiDozTarihi + "T00:00:00Z"));
            satir.textContent = doz.asiAdi + " – " + tarih;
            liste.append(satir);
        }
        durum.textContent = yaklasanDozlar.length ? "" : "Yaklaşan doz bulunmuyor.";
    } catch {
        takvimIstendi = false;
        durum.textContent = "Aşı takvimi yüklenemedi. Tekrar denemek için bölümü kapatıp açın.";
    }
});
