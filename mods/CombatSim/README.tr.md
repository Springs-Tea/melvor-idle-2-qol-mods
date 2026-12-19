# Savaş simülatörü

Bir düşmanın saatte kaç XP ve altın kazandıracağını, ne kadar yiyecek harcayacağını ve seni öldürme
olasılığını gerçek savaşa girmeden ölç. **Simüle et** düğmesine bastığında simülatör, oyunun kendi kayıt
araçlarıyla açık karakterinin o andaki durumunu belleğe kopyalar. Her savaş bu kopyayla başlar. Simülatör
kayıt dosyalarını okumaz ve diske oyun kaydı yazmaz.

## İlk tarama

1. Ekranın sağındaki yuvarlak grafik düğmesine bas. **Savaşlar** sekmesinde **Bölge** listesinden bir
   veya birkaç bölge seç. Seçimi boş bırakırsan hepsi taranır. Bölgedeki her düşman ayrı bir sonuçtur.
   Bir zindanın tamamı tek sonuç sayılır.
2. **Savaş başına süre** ve **Erzak** seçeneklerini ayarla. **Sınırsız** seçeneği harcanan yiyeceği,
   mühimmatı, rünü ve dua puanını kopyaya geri verir. **Bankadan** seçeneği eldeki miktarla ne kadar
   dayanabileceğini ölçer. Mühimmat veya rün biterse savaş durur. Yiyecek bittikten sonra düşman
   öldürmeden üst üste on kez ölürsen de durur. Saatlik değerler savaşın gerçekten sürdüğü süreye dayanır.
   **Bankadan** seçeneğinde sonuçlar, ilk hangi malzemenin yetersiz kaldığını gösterir. Kuşandığın mühimmat
   ve bankadaki stok ayrı gösterilir. Seçtiğin büyünün bir kullanımda harcadığı rünler, kalan rünlerle
   karşılaştırılır. Bu uyarılar gerçek savaşı değiştirmez.
3. **Donanım** bölümünde kayıtlı düzenlerinden birini seç. Bir yuvaya tıklayarak sende olmayan bir eşyayı da
   deneyebilirsin. Büyü yapan silahlarda büyüyü, **Duruş** kutusunda saldırı duruşunu seç.
   İki elli silah iki yuvayı kullanır. Diğer ele eşya seçersen iki elli silah çıkar.
4. **Simüle et** düğmesine bas. Listeyi görmek için taramanın tamamlanmasını bekle.
   Pencereyi kapatsan da tarama sürer. Kapatma düğmesinin yanındaki düğme pencereyi başlığa indirir.
   Başlıkta ilerlemeyi, biten savaş sayısını veya hata durumunu görebilirsin.

Üzerindeki düzen, duruş veya eşyalar değişirse **Seçimlerimi koru** hâlâ uyumlu olan deneme seçimlerini
korur. **Üzerimdekileri kullan** deneme seçimlerini temizler. Karşılaştırma açıksa diğer düzeni de
temizleyip karşılaştırmayı kapatır. Başlamış bir tarama ilk ayarlarıyla biter.

## Sonuçları okuma

Başta yedi sütun görünür. Öldürülen düşman sayısı, savaş XP’si, altın, yenen yiyecek ve ölüm sayısı
saatlik değerlerdir. Diğer ikisi düşman başına yiyecek ve savaş boyunca gördüğün en düşük candır.
Bir başlığa tıkladığında en iyi sonuç üste çıkar. Yeniden tıklarsan sıra tersine döner.

- **Sütunlar** bölümünde 43 ölçü arasından seçim yapabilir, sıralarını değiştirebilir veya **Boşta savaş**,
  **Kazanç**, **Erzak**, **Beceri geliştirme** ve **Zindanlar** hazır görünümlerinden birini seçebilirsin.
  **Sıfırla** ilk yedi sütunu geri getirir. Sütunlar sığmazsa listenin altından yana kaydır.
  Tire, o satır için değer bulunmadığını gösterir.
- **Ayrıntılar** bölümünde beceri başına XP’yi, tek tek ganimeti, harcanan malzemeleri, alınan hasarı,
  ilk ölüm zamanını, düşman başına iyileşmeyi ve bankadaki yiyeceğin kaç düşmana yeteceğini görebilirsin.
  **Harcananlar** ve **Ganimet** listelerini kaydırarak tüm kalemleri görebilirsin. Her satırda
  saatlik miktarla birlikte simülasyon boyunca harcanan veya kazanılan toplam miktar da görünür.
  **Güvenli** etiketi için taramada hiç ölmemiş olman ve düşmanın en ağır darbesinin otomatik yeme
  eşiğine ulaşmaması gerekir.
- Saatlik tahminlerin altında %95 güven aralığı bulunur. Örneğin bir saatlik taramada hiç ölmemiş olsan
  bile ölüm hızının üst sınırı sıfırdan büyük olabilir. Hiç düşmeyen nadir bir eşyanın değeri de tahmine
  yansımaz. Altın kazancı tek bir nadir ganimete bağlıysa daha uzun bir savaş dene.
- **Bitiş koşulu** bölümünde **Süre dolunca** seçebilir veya hedef sapmayı ±%1 ile ±%10 arasında
  ayarlayabilirsin. Sınırsız erzakla savaş, seçilen süre dolduktan sonra hedefe yaklaşmak için en çok
  12 oyun saati sürer. Sıfır kalan veya çok seyrek görülen bir sonuç taramayı süresiz uzatmaz.
  Bu seçenek **Bankadan** erzak kullanırken kapalıdır.
- En düşük can, ilk ölüm, en ağır darbe, güvenlik ve en değerli ganimet için güven aralığı verilmez.
  Bunların bir bölümü tek bir olaya bağlıdır. Daha uzun bir savaş, canın düşmesi için daha fazla fırsat verir.

### Sütun başvurusu

| Sütun | Gösterdiği değer |
| --- | --- |
| **Öldürme** | Saatte öldürülen düşman sayısı. |
| **Öldürme süresi** | Sonraki düşmanı beklediğin süre dahil, bir düşmanı öldürmek için geçen oyun süresi (saniye). |
| **Ölüm** | Saatte kaç kez öldüğün. |
| **İlk ölüm** | Savaş başladıktan ne kadar sonra ilk kez öldüğün. Hiç ölmediysen «yok» yazar. |
| **En az can** | Canının düştüğü en düşük değer, azami canının yüzdesi olarak gösterilir. |
| **Güvenli** | Düşmanın en ağır darbesi ve otomatik yeme eşiğine göre savaşın riski. Zindanda gösterilmez. |
| **En ağır darbe** | Oyunun bildirdiği en yüksek darbe hasarı. Savaşta tek seferde daha fazla can kaybettiysen o değer gösterilir. |
| **Alınan hasar** | Saatte kaybettiğin can. |
| **Hasar/düşman** | Öldürdüğün her düşman için kaybettiğin can. |
| **İyileşme** | Yiyeceklerin saatte yenilediği can. |
| **Yiyecek** | Saatte yenen yiyecek miktarı. |
| **Yiy./düşman** | Bir düşmanı öldürmek için yediğin yiyecek. Ne kadar az harcarsan yiyeceğin o kadar uzun süre yeter. |
| **Rün** | Büyülerinin saatte harcadığı rün. |
| **Rün/düşman** | Öldürdüğün her düşman için büyülerinin harcadığı rün. |
| **Mühimmat** | Saatte harcanan ok, arbalet oku ve benzeri mühimmat. |
| **Müh./düşman** | Öldürdüğün her düşman için harcadığın ok, arbalet oku ve benzeri mühimmat. |
| **Dua puanı** | Dualarının saatte harcadığı puan. |
| **Puan/düşman** | Öldürdüğün her düşman için dualarının harcadığı puan. |
| **Maliyet** | Bir saatte harcanan yiyecek, rün, mühimmat ve iksirlerin satış değeri. Dua puanlarının satış değeri yoktur. |
| **Altın** | Bir saatte düşen sikkeler ile düşen eşyaların satış değerinin toplamı. |
| **Altın/düşman** | Öldürdüğün her düşman için düşen sikkeler ve eşyaların satış değeri. |
| **Sikke** | Saatte düşen sikke. |
| **Ganimet** | Bir saatte düşen eşyaların satış değeri. |
| **Ganimet/düşman** | Öldürdüğün her düşmandan düşen eşyaların satış değeri. |
| **Net altın** | Bir saatte kazandığın altından kullandığın erzağın satış değeri çıkarılır. |
| **En iyi ganimet** | Düşen eşyalar arasında satış fiyatı en yüksek olan. |
| **Eşyalar** | Simülasyon boyunca kaç farklı eşya düştüğü. Bunlar için bankanda o kadar yuva gerekir. |
| **XP** | Bir saatte kazanılan deneyim. Seçimine göre tüm savaş becerilerinin toplamı veya tek becerinin XP’si. |
| **XP/düşman** | XP sütunundaki deneyimin öldürülen düşman başına düşen miktarı. |
| **8 beceri sütunu** | Saldırı, Güç, Savunma, Can, Menzilli Savaş, Büyü, Dua ve Canavar Avcılığı (Slayer) için ayrı ayrı saatlik XP. |
| **Tur** | Saatte tamamlanan zindan turu. |
| **Tur süresi** | Ölümler dahil bir zindan turunda geçen oyun süresi. |
| **Ölüm/tur** | Her zindan turunda kaç kez öldüğün. |
| **Altın/tur** | Her zindan turunda düşen sikkeler ve eşyaların satış değeri. |
| **Savaş süresi** | Bu savaşta simüle edilen oyun süresi. Savaş erken durduysa seçtiğin süreden kısa olabilir. |
| **Hesaplama** | Bu savaşın bilgisayarda kaç saniyede simüle edildiği. |

Bir düşman bile ölmediyse düşman başına, zindan tamamlanmadıysa tur başına değerler boş kalır. En düşük can %35’in altındaysa altın renginde, %15’in altındaysa veya öldüysen kırmızı görünür.

## İki düzeni karşılaştırma

**Karşılaştır** seçeneğini aç. Başlangıçta B, A’nın kopyasıdır. **A** ve **B** düğmeleriyle düzeni seçip
eşya, duruş veya büyüyü değiştir. **Simüle et** her savaşı karakterinin aynı andaki durumundan, iki düzende
de aynı rastgele sayılarla başlatır. Böylece tek bir miğferi değiştirmenin etkisi daha kolay görülür.

Sonuçlarda farkı ve iki düzenin değerini yan yana görürsün. Yeşil daha iyi, kırmızı daha kötü sonucu
gösterir. Gri farkı tek başına şanstan ayırmaya yetecek veri yoktur. İyileşme ve geçen süre gibi
ölçülerde yüksek değer kendiliğinden üstün sayılmaz. **Ayrıntılar** farkın yanına belirsizliği de yazar.
Nadir ölümlerde veya iki savaş farklı sürelerde bittiyse karşılaştırma iki ayrı güven aralığına dayanır.
Bir beceri düzenlerden birinde hiç çalışılmadıysa o beceriden kazanılan XP gerçekten sıfırdır.

**En iyi yer** sekmesinde geliştirmek istediğin beceriyi ve bölgeleri seç. Simülatör silahının bütün
duruşlarını dener. Her düşman için en iyi duruşu ve seçtiğin beceriye kazandırdığı XP’yi listeler.

## Daha iyi eşya bulma

Sonuçlardan bir savaş seçip **Daha iyi eşya bul** düğmesine bas. Yuva, eşyanın kaynağı veya adıyla
adayları daraltabilirsin. Örneğin yalnız bankandakileri ya da o bölgede düşenleri seç. Bir seferde en çok
40 eşya denenir. Her denemede yalnızca seçilen parça değişir. Gereksinimini karşılamadığın eşyalar
listenin sonunda eksik koşullarıyla görünür.

Bir sütun başlığına tıklayarak en büyük kazancı üste al. Bir satıra tıkladığında o eşyanın diğer
ölçüleri nasıl değiştirdiğini, nereden çıktığını ve farkın ne kadarının şanstan kaynaklanabileceğini
görürsün. **Savaşlara dön** asıl listeyi, **Denenen eşyaları göster** son denemeleri açar.
Bu denemelerde hiçbir eşyayı gerçekten kuşanmazsın. Eşya denemeleri tarama geçmişine yazılmaz.

## Geçmiş, düşman kartları ve gerçek savaş

**Geçmiş** son on taramayı oyun kapandıktan sonra da saklar. Eski bir taramayı açmak yeni hesap başlatmaz.
Düşman kartlarında, üzerindeki düzenle yaptığın son taramanın güvenlik durumu, saatlik XP ve ölüm sayısı
görünür. Farklı eşyalar, duruş, büyü, yiyecek veya dualarla yapılan taramalarda etiket **Farklı düzen**
der. Etikete tıklayarak o taramayı açabilirsin. Bu etiketleri **Geçmiş** bölümünden gizleyebilirsin.

Kırmızı **Savaş** düğmesi seçilen düşmanla **gerçek savaş** başlatır ve sonuçta seçilen büyü veya duruşu
kullanır. Karşılaştırmada soldaki düzen geçerlidir. **Önce bu düzeni kuşan** başlangıçta kapalıdır.
Açarsan düğmenin üstünde hangi kayıtlı düzene geçileceği, bankadan hangi eşyaların takılacağı ve hangi
yuvaların atlanacağı yazar. Bankada olmayan veya henüz kullanamadığın eşya atlanır. Çıkan eşya bankaya
sığmıyorsa yuva olduğu gibi kalır. Denemede boş bıraktığın yuva da üzerinde kalır. Koşullar değişirse
savaş başlamadan önce seçimleri yeniden görürsün.

Simülasyonda tarım ve hayvancılık duraklatılır. Karakterin kopyalandığı anda geçerli olan XP, iksirler
ve canavar avı görevi hesaba katılır. Sonradan yaptığın taramalarda rakamlar bu yüzden değişebilir.
Tarama sırasında oyun takılırsa mod klasöründeki `settings.json` dosyasında `Workers` değerini 1 veya 2
yapabilirsin. 0, iş parçacığı sayısını moda bırakır. Eski taramalar aynı klasördeki `history` altında saklanır.

## Sonuç beklediğin gibi çıkmadığında

- Taramayı yarıda kestiysen yalnızca bitmiş savaşlar kalır. Yayla menzilli XP kazanmadıysan duruşa, oklara ve ayrıntılardaki mühimmat tüketimine bak.
- **Daha iyi eşya bul** kapalıysa güncel sonuçlara dön, savaş seç ve açık taramanın bitmesini bekle. **Savaş** öncesinde bir yuva beklediğinden farklı kaldıysa düğmenin üstündeki açıklamayı ve `MelvorModLoader.log` dosyasındaki `[CombatSim]` satırlarını kontrol et.
- Geçmişi temizlemek için **Geçmiş** içindeki temizleme düğmesini kullan. `settings.json` dosyasındaki `Sure` hedef sapmadır. 0, süre dolunca durur. `Columns` sütun seçimidir. `Workers` elle 1–8 arasında ayarlanabilir. 0 seçeneğinde mod en fazla dört savaşı aynı anda hesaplar.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\CombatSim\CombatSim.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: CombatSim` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\CombatSim` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
