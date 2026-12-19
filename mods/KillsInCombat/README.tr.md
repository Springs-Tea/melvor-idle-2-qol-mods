# Öldürme sayacı (Kills in Combat)

Savaştığın düşmanı daha önce kaç kez öldürdüğünü adının yanındaki sayaçta görürsün. Düşman değişince
sayaç da değişir. Zindanda o an karşındaki düşmanın sayısı gösterilir. Örneğin sayının üzerine
geldiğinde **Hobgolbin — 212 kez öldürdün** yazısını okuyabilirsin.

Sayının üzerine geldiğinde **Bu oturumda** satırında karakteri açtığından beri bu düşmanı kaç kez
öldürdüğünü de görürsün. Oturum sayacı çevrimdışı ilerleme işlendikten sonra başlar.

Sayaç, oyunun istatistik ve tamamlama ekranlarının kullandığı sayıyı okur. Dolayısıyla moddan önceki
öldürmelerin de sayılır. Oyunu yeniden açtığında çevrimdışı ilerlemenin işlemesiyle o sıradaki
öldürmeler de eklenir. Her karakterin sayısı ayrıdır. Sayaç saniyede dört kez yenilenir.

Belirli bir sayıda düşman öldürmeni isteyen görevleri buradan izleyebilirsin. Nadir bir eşya
arıyorsan öldürme sayısını Eşya kaynakları modundaki düşme olasılığıyla birlikte okuyabilirsin.

Modun ayarı yoktur ve dosya yazmaz. Savaş ekranında bir düşman varken sayaç hiç görünmüyorsa
`MelvorModLoader.log` dosyasında `[KillsInCombat] Stopped` satırını ara. Sayaç düşmanın adını
örtüyorsa ikisinin birlikte göründüğü bir ekran görüntüsü hata bildirimini kolaylaştırır.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\KillsInCombat\KillsInCombat.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: KillsInCombat` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\KillsInCombat` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
