# Savaş hedefleri (Combat Goals)

Tek bir savaşta birden fazla beceri gelişebilir. **F10** tuşuyla veya sağdaki yuvarlak düğmeyle pencereyi aç.
Son ölçüm döneminde XP kazanan her savaş becerisi için seviyeni, saatlik XP’yi ve hedef seviyeye
kalan süreyi görürsün. Hedef kutusuna istediğin seviyeyi gir. Hedefler karaktere göre hatırlanır.

Saatlik XP’nin veya kalan sürenin üzerine gelerek bir sonraki seviye için kaç XP gerektiğini gör.
Daha yüksek bir hedef seçtiysen ikinci satırda o hedefe kalan XP de görünür.

Örneğin can becerin 28. seviyedeyse hedefi 29 yap. Süre o anki XP hızına göre hesaplanır. Alttaki çubuk,
mevcut seviyenin başından hedefe kadar olan ilerlemeyi gösterir. Hedefe ulaştıysan **şimdi**, tahmin
çok uzunsa **yıllar** yazar. Yeni karakterde veya XP ölçülemiyorsa önce bekleme iletisi görünür.

## Ölçüm aralığı

Sağ üstteki saat simgesinden 1, 5, 10 veya 30 dakika seç. Mod o savaşta bu sürede kazandığın XP’nin
ortalamasını alır. Düşman değiştirince veya savaştan çıkınca ölçüm yeniden başlar. Satır görünmüyorsa
hiç vuruş yapmamış olabilirsin ya da gelişen becerilerin seviye sınırına ulaşmıştır.

Pencereyi boş bir yerinden taşı, sağ alt köşeden %70 ile %200 arasında büyütüp küçült.
**X** yanındaki düğme pencereyi başlığına kadar daraltır. F10 veya yuvarlak düğme, daraltılmış pencereyi
yeniden genişletir. Konum ve seçimler modun `settings.json` dosyasındadır.

## Bu turda kalan süre

Beceri değiştirmeden önce alt çubuğun sonuna bak. **2,4 sn. · bu tur** gibi bir ifade, başka bir
becerinin sayfasına geçsen bile devam eden eylemin bu turunda ne kadar süre kaldığını gösterir.
Süre doğrudan oyunun sayacından gelir. Hunting, Agility ve Herblore gibi becerilerde süresi belli olan
aşamalarda görünür. Sayaç duraklatıldığında veya süre belirsizse gizlenir.

Alt çubukta durma koşuluna kalan süre görünüyorsa bu turun süresini okumak için üzerine gel.
Çubuğun açık olması ve sonunda yer kalması gerekir. Ne zaman beceri değiştireceğine sen karar verirsin.

## Üretimde durma koşulu

**Smithing, Crafting, Fletching, Runecrafting, Beastcrafting, Cooking ve Herblore** sayfalarında bir durma
koşulu belirleyip üretimi başlat. Yaklaşık on saniye ilerlemeden sonra alt çubuğun sonunda koşula
kalan süre görünür. Tahminde alt çubukta seçtiğin ölçüm dönemi kullanılır. Açıklamanın üzerine gelirsen
hangi koşulun izlendiğini görürsün. Son saniyede ve 999 günden uzun sürelerde oyunun kendi kısa
süre gösterimi kullanılır.

Üretimde ayrı savaş penceresi açılmaz. Süre ancak eylemin adı ve yanında yeterli boşluk varken alt
çubuğa eklenir. Koşulun açıklaması eksikse ilgili beceri sayfasını bir kez aç. Savaşta düğme görünmüyorsa
F10’u dene. Mod durduysa günlükte `[CombatGoals] Stopped` satırına bak.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\CombatGoals\CombatGoals.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: CombatGoals` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\CombatGoals` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
