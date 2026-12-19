# Zindan tamamlama sayacı (Dungeon Completions)

Savaş bölgeleri menüsünü aç. Her zindanın adının yanında onu kaç kez tamamladığını görürsün.
Bir zindan seçtiğinde aynı sayı ayrıntı panelinin başlığında da görünür. Sayının üzerine gelince
**Hobgolbin Camp — 14 kez tamamladın** gibi bir açıklama açılır. Henüz bitirmediğin bir zindanda
sayı **0** olur. Normal savaş bölgelerinde sayaç bulunmaz.

Sayının üzerine geldiğinde **Bu oturumda** satırında karakteri açtığından beri bu zindanı kaç kez
tamamladığını da görürsün. Oturum sayacı çevrimdışı ilerleme işlendikten sonra başlar.

Oyun, karakterini oluşturduğundan beri tamamladığın turları sayar. Yarıda çıktığın bir tur sayılmaz.
Çevrimdışıyken biten turlar, oyun ilerlemeyi işlediğinde eklenir. Her karakterin sayısı ayrıdır.
Listeyi kaydırdığında veya kategori değiştirdiğinde sayaç doğru zindanı izler.

Bir görevin kaç turu kaldığına buradan bakabilirsin. Savaş simülatöründeki saatlik tur sayısı,
kalan turların yaklaşık ne kadar süreceğini hesaplamanı sağlar. Modun ayarı yoktur ve dosya yazmaz.

Menüyü açtığın hâlde hiç sayaç görmüyorsan günlükte `[DungeonCompletions] Stopped` satırını ara.
Normal bir bölgenin yanında sayaç görürsen bölgenin ve sayacın göründüğü bir ekran görüntüsüyle bildir.

## Kurulum ve Türkçe seçeneği

Melvor Idle 2 0.11.9-alpha.6 için

1. [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) 0.3.2 veya daha yeni bir sürümü kur.
2. Steam kütüphanesinde Melvor Idle 2’ye sağ tıkla. **Yönet → Yerel dosyalara göz at** seçeneğini aç.
3. Modun ZIP dosyasını bu klasöre çıkar. DLL’nin yolu `mods\DungeonCompletions\DungeonCompletions.dll` olmalı.
4. Steam’de oyunun **Özellikler → Genel → Başlatma seçenekleri** alanına `-- --qol-language=tr` yaz ve oyunu başlat.

Yüklemeyi doğrulamak için oyun klasöründeki `MelvorModLoader.log` dosyasında `Mod loaded: DungeonCompletions` satırını ara.
Güncellerken yeni ZIP’i aynı yere çıkar. İngilizceye dönmek için dil seçeneğini kaldırıp oyunu yeniden başlat.
Modu kaldırmak için `mods\DungeonCompletions` klasörünü sil.

Bu mod hayran yapımıdır. Games by Malcs veya Jagex ile resmî bağlantısı yoktur.
