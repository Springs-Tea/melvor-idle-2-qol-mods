# Beceri bonusları (Skill Bonuses)

Odun keserken bir ağacı neden bu kadar hızlı deviriyorsun? Beceri sayfası toplam etkiyi gösterir.
Bu mod, o toplamı hangi eşyanın, evcil hayvanın, dükkân yükseltmesinin veya takımyıldızının
ne kadar değiştirdiğini gösterir.

## Pencereyi açmak

İstatistik paneli olan bir beceriye geçip sağdaki yuvarlak düğmeye bas. Pencere açıkken başka bir beceriye
geçersen içeriği yenilenir. Bankaya, dükkâna veya savaşa geçince pencere gizlenir. Uygun bir beceri
sayfasına dönünce tekrar görünür.

Başlıkta becerinin adı, altında hangi tarif veya hedefe baktığın yazılır. Sayfada birden fazla ağaç,
kaya, hırsızlık hedefi ya da tarla varsa açılır listeden seçim yapabilirsin. Odunculuk, madencilik ve
hırsızlıkta ilk seçim o sırada üzerinde çalıştığın hedeftir. Burada başka bir seçim yapmak karakterinin
yürüttüğü işi değiştirmez.

## Değerleri okumak

İki kat ürün, malzemeyi koruma olasılığı, XP ve eylem süresi gibi değerler beceri sayfasındaki sırayla
gelir. Her toplamın altında kaynaklar, katkısı en büyük olandan başlayarak sıralanır. Oyun bir kaynak
için simge sağlıyorsa yanında görünür. Aynı tür ve addaki katkılar birleştirilir. Katkısı o anda sıfır
olan kaynak gösterilmez. Hiçbir kaynağın etkilemediği değer gri görünür. Bir satır birden çok ürünü
kapsıyorsa oyun ilk ürünün bonusunu gösterir. Satırın altındaki kaynaklar da o ürüne aittir.

Bir kaynağın üzerine gelerek seçili tarifte hangi değerleri ne kadar etkilediğini tek kutuda
görebilirsin. Böylece aynı eşyanın verdiği farklı bonusları listede tek tek araman gerekmez.

**Diğer**, kaynağı tek tek gösterilen katkıların ekrandaki hassasiyetle toplandığında genel toplamı
karşılamadığı anlamına gelir. Oyun kalan paya bir kaynak adı vermiyordur. Henüz edinmediğin eşya veya
yükseltmeler burada yer almaz. Birim ve yuvarlama beceri sayfasıyla aynıdır. Pencere açıkken değerler
saniyede iki kez yenilenir.

Pencereyi boş bir yerinden sürükleyebilir, sağ alt köşeden boyutunu değiştirebilir, **X** yanındaki
düğmeyle daraltabilirsin. Uzun listeler kayar. Konum, boyut ve daraltma tercihi modun `settings.json`
dosyasında saklanır. Buradan eşya satın alınmaz veya kuşanılmaz.

## Beklediğin değeri göremiyorsan

Odunculuk, madencilik, hırsızlık ve çiftçilikte mod kartın istatistiklerini doğrudan okur.
Oyun henüz doldurmadıysa bir kez karttaki istatistik simgesinin üzerine gel. İstatistik paneli olan
bir sayfada düğme görünmüyorsa günlükte `[SkillBonuses]` ile başlayan satırlara bak.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\SkillBonuses\SkillBonuses.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: SkillBonuses` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\SkillBonuses` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
