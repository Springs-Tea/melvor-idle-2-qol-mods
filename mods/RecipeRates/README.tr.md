# Saatlik üretim (Recipe Rates)

60 saniyede 10 XP veren tarif mi, 20 saniyede 3 XP veren tarif mi daha hızlı seviye atlatır?
Tarif listesindeki XP etiketinin altında, her tarif için bir saatte kazanacağın beceri XP’sini görürsün.
O an baktığın listedeki en yüksek değer altın rengindedir. Tarifi başlatman gerekmez.

**Smithing, Crafting, Fletching, Runecrafting, Beastcrafting, Cooking, Firemaking ve Herblore** sayfaları
desteklenir. Oyunun XP etiketini göstermediği bir tarifte sayı da görünmez. Satırda yer azsa değer
kısalır ve gerekirse saat birimi gizlenir.

## Bir saatte ne üretilir?

Tarifin XP etiketinin üzerine gel. Herblore sayfasında seçtiğin iksiri hazırlamaya başlamadan da XP
etiketinin üzerine gelebilirsin. **Bir saatte (tahmini)** bölümü oyunun XP açıklamasının altında görünür.

| Satır | Nasıl okunur? |
| --- | --- |
| Beceri XP’si | Listedeki saatlik XP. Ustalık XP’si ayrıca hesaplanmaz. |
| Yeşil, + işaretli ürün | İki kat ürün olasılığı dahil, saatte üreteceğin miktar. |
| Kırmızı malzeme veya para | Malzemeyi koruma olasılığı dahil, saatte harcayacağın miktar. |
| Satış değeri | Bir saatlik üretimin satış bedeli. Malzeme maliyeti henüz düşülmemiştir. |
| Ürün süresi ve başarı olasılığı | Bir ürün almak için geçen ortalama süre. Başarı kesin değilse olasılığı da görünür. |
| Malzemelerle üretim süresi | Bankandaki stokun ne kadar yeteceği. Tek bir üretime bile yetmiyorsa kırmızı uyarı çıkar. |

**İlk tükenecek malzeme** satırında hangi malzemenin veya paranın önce biteceğini ve bir deneme için
ne kadar gerektiğini görürsün. Başlayamıyorsan ilk eksik malzeme için elindeki miktar, gereken miktar
ve aradaki fark görünür.

## Malzemelerle kaç seviye atlarım?

XP etiketinin üzerine geldiğinde elindeki malzemelerle yaklaşık hangi seviyeye ulaşacağını ve kaç seviye
kazanacağını görürsün. Bir sonraki seviyeye ulaşamıyorsan eksik XP miktarı görünür. Hesap, şu anki
XP’nden başlar. Oyun hangi seviyeye kadar ilerlemene izin veriyorsa tahmin de orada durur.

Yalnızca malzemeleri tam olan üretimler sayılır. Tahmin, malzemeleri koruma ve yemek pişirirken başarılı
olma olasılıklarını da hesaba katar.

## Hesap nasıl yapılıyor?

Oyun, donanımının, iksirlerinin, ustalığın ve yükseltmelerinin etkisini tarif değerlerine zaten katar.
Birden çok adım isteyen tarifte adım sayısı ve süresiyle birlikte adım atlama olasılığı hesaba girer.
İksir yapımında şişeleme süresine, her parti için bir defa yapılan hazırlama, ısıtma ve karıştırmanın
şişe başına düşen payı eklenir. Yemek pişirirken başarısız bir deneme süre ve malzeme harcar, ancak
yemek veya XP vermez. Ateş yakmada eylemin kendi süresi kullanılır.

Bunlar uzun süreli ortalamalardır. Bir avuç denemede şans farklı sonuç verebilir. Bankadaki stok değişirken
yazının sürekli oynamaması için kalan süre tam dakika olarak gösterilir. Modun ayarı yoktur ve dosya yazmaz.

Liste çalışıyor ama ayrıntı görünmüyorsa günlükte `the hourly breakdown is left out` ifadesini ara.
Hiçbir tarifte sayı görünmüyorsa `[RecipeRates] Stopped` satırını kontrol et.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\RecipeRates\RecipeRates.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: RecipeRates` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\RecipeRates` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
