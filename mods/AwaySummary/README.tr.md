# Sen yokken (Away Summary)

Karakterin çalışırken başka bir uygulamaya geç veya oyunu simge durumuna küçült. Varsayılan ayarla
en az 15 dakika sonra döndüğünde, geçen süreyi ve bu sırada nelerin değiştiğini görürsün.

## Özette neler var?

- Beceriler oyundaki sırayla listelenir. Kazandığın XP ve seviyeler görünür.
- Bankaya giren ve bankadan çıkan eşyalar ayrı gösterilir. Aynı eşya iki listede de yer alabilir.
  Donanımından veya alet kemerinden tüketilen oklar ve diğer eşyalar ayrı başlıklarda görünür.
- Altın satırı, ayrıldığın andan döndüğün ana kadar bakiyendeki farkı gösterir.
- Bankadaki bir eşyanın veya altının üzerine gel. Ayrıldığın andaki miktarı, döndüğündeki miktarı ve
  net değişimi görürsün. Aynı eşyayı hem kazandıysan hem harcadıysan iki satırda da net değişim aynıdır.
- Duran eylemler ve yenilgiler en sondadır. Eylemin neden durduğunu ve bunun ayrıldıktan ne kadar sonra
  olduğunu okuyabilirsin. Oyun bir eşya kaybettiğini bildirirse eşyanın adı ve miktarı da yazılır.

Yalnızca değişen değerler listelenir. Hiçbir şey değişmediyse yalnızca süreyi görürsün.
Ustalık XP’si ve altın dışındaki para birimleri bu özete girmez.

## Süreyi ve pencereyi ayarlamak

Sağdaki yuvarlak düğmeyle bu karakterin son özetini yeniden açabilirsin. İlk özet henüz oluşmadıysa da
ayarlara buradan ulaşabilirsin. Süre eşiğini 1 ile 1.440 dakika arasında bir tam sayı olarak gir.
**Dönüşte özeti göster** işaretini kaldırırsan yeni özet toplanmaz. Son özeti düğmeden açabilirsin.

Pencereyi sürükleyerek taşı, sağ alt köşesinden büyüt veya küçült. **X** yanındaki düğme pencereyi
başlığına kadar daraltır. Uzun listeyi kaydırabilirsin. Pencere ayarların modun `settings.json`
dosyasında saklanır. Özet, daha kısa bir ayrılıkta korunur. Karakter değiştirince veya oyunu kapatınca silinir.

Oyun yeniden açıldığında ya da bilgisayar uykudan döndüğünde çevrimdışı ilerlemeyi oyunun kendisi
işliyorsa kendi karşılama penceresini gösterir. Mod bu süre için ikinci bir özet çıkarmaz.
Özet beklediğin hâlde açılmıyorsa önce süre eşiğine ve açma seçeneğine bak. Bir oyun güncellemesinden
sonra günlükteki `[AwaySummary] Stopped` satırı sorunun kaynağını gösterir.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\AwaySummary\AwaySummary.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: AwaySummary` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\AwaySummary` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
