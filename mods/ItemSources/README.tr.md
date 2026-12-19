# Eşya kaynakları

Bir eşyanın nereden çıktığını ve ne işe yaradığını eşya kartından görebilirsin. Bankada bir eşyayı seç.
Karttaki **Found in** satırının üzerine gelince eşyanın kaynakları, **Used in** satırının üzerine gelince
onu kullanan tarifler ve işlemler açılır. Bu iki satırın adı oyunun diline bağlıdır.

## Banka dışındayken

Bir malzemenin, dükkândaki bir eşyanın veya ganimetin bilgi kutusu açıkken **Alt** tuşuna bas.
Kutu sabit kalır. İmleci kutuya götürüp kaynakları ve kullanım yerlerini inceleyebilirsin.
Kapatmak için yeniden **Alt** tuşuna bas, **Esc** tuşunu kullan veya başka bir yere tıkla.

Kutunun içindeki bir ödülün üzerine gelince ödülün açıklaması kutunun önünde görünür.
Kutuyu **Alt** ile sabitlediğinde de bu şekilde çalışır.

Kaynak listesinde düşmanın adı ve bölgesi, sandık, av hayvanı, hırsızlık hedefi, görev, dükkân
veya üretim tarifi görünür. Miktar ve düşme olasılığı biliniyorsa adın yanında yazar.
Kullanım listesi ise bir tarifin, eşya geliştirmesinin, alışverişin veya hayvanın o eşyadan kaç tane
istediğini gösterir.

## Bir eşyanın düşmesini ne kadar beklerim?

Kaynak listesindeki olasılığın üzerine gel. Örneğin ilk 9 düşmanda eşyanın en az bir kez düşme olasılığı
%50, ilk 30 düşmanda %90 olabilir. Bu sayıların hiçbiri eşyayı o denemede alacağının garantisi değildir.
Düşmanlarda öldürme sayısı, sandıklarda açma sayısı, hırsızlıkta başarılı girişimler sayılır.
Kaynak listesinde, başarılı bir hırsızlığın temel olasılığı ganimet tablosunun seçilmesini de hesaba katar.
Aşçının %15 ihtimalle açılan tablosunda çilekli pastanın payı %10 olduğundan sonuç %1,5 olur.
Soygunu bitirince alınan ödüller için tamamlanan soygunlar sayılır.

Aynı açıklama düşman istatistiklerindeki ganimet listesinde ve hırsızlık hedefinin olası ödüllerinde de
açılır. Ödül bir tablodan seçiliyorsa hesapta kullanılan toplam olasılığı görebilirsin.
Hırsızlıkta bonusların hesaba katılır. Tamamlama ödüllerinde sayılan şey bitirdiğin soygunlardır.
Hedefin yanındaki küçük etikette oyun istatistiklerindeki başarılı girişim sayın yazar.

## Üretim planı

1. Bir külçenin, okun, iksirin ya da malzemeyle üretilen başka bir eşyanın kutusunu **Alt** ile sabitle.
2. **Üretim planı** düğmesine bas. Bankanda toplam kaç tane olmasını istediğini yazıp **Enter** tuşuna bas.
   Başlangıç değeri 100’dür. Bankandaki miktar bu hedefe dahildir.
3. Listeyi ilk malzemeden son ürüne doğru oku. Her satırda gereken miktarı, bankanda kaç tane olduğunu,
   kalan açığı ve şu anki üretim hızınla gereken süreyi görürsün. Elindeki miktar yetiyorsa satır soluk görünür.

Tablonun üstündeki **Toplaman gerekenler** satırında ayrıca edinmen gereken ilk üç malzemeyi ve
bankanda kaç tane eksik olduğunu görürsün. Tam liste aşağıdaki tabloda yer alır. Hedeflediğin miktar
bankanda varsa özet bunu belirtir.

Birden fazla tarif varsa plan, ilgili beceride seçtiğin tarifi kullanır. Henüz karşılamadığın koşullar ve
üretilemeyen bir malzemeyi nereden edinebileceğin ilgili adımın altında yazar. Toplama ve ganimette alt
çubuktaki hız kullanılır. **Hız bilinmiyor** yazıyorsa oyun o eşya için henüz bir hız göstermiyordur.
Ekin süresi tek parselde art arda yapılan hasatlar içindir. Malzemeden tasarruf etme, iki kat ürün alma
ve adım atlama olasılıkları süreyi veya gereken malzemeyi azaltabilir.

Planı kapatmak için **Üretim planı** düğmesine yeniden bas. Listeyi incelemek üretim başlatmaz ve altın harcatmaz.

## Liste görünmüyorsa

Karakteri açtıktan hemen sonra oyun verileri okunuyor olabilir. İmleci satırdan çekip yeniden üzerine getir. Bir eşyanın kaynağı boşsa başlangıç eşyası olabilir ya da oyuna henüz elde edileceği bir yol eklenmemiştir.
**Alt** tuşunu bırakırken eşya kartı görünür olmalı. Sabitleme ya da üretim planı çalışmıyorsa günlükte `Keeping a tooltip open with Alt is switched off` veya `Make is switched off` satırını ara. Bankadaki listeyi ayrıca kullanabilirsin. Ganimet penceresindeki sayaca yer kalmazsa etiket gizlenir.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\ItemSources\ItemSources.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: ItemSources` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\ItemSources` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
