# Crystal Collector sunum notları

## Başlamadan önce

İki kişinin adını ve öğrenci numarasını ilk slayta ekleyin. Son slaytta herkes gerçekten yaptığı işleri anlatsın. Video İngilizce yapay sesle hazırlanmıştır. Sunum sırasında kendi cümlelerinizle anlatabilirsiniz.

## Slayt 1–2

Crystal Collector küçük bir 3D toplama oyunu. Beş kristali topladıktan sonra kapıya gidiyoruz. Windows paketini açıp başlatın. WASD veya oklarla hareket edin, C ile kamera türünü değiştirin.

## Slayt 3

Rehber küre bir üst nesneye bağlı. Üst nesne hareket ettiğinde çocuk nesnenin konumu da değişiyor. Oyuncunun dönüşü Quaternion.Slerp ile yumuşatılıyor. Kamera perspektif ve ortografik görünüm arasında geçiş yapıyor.

## Slayt 4–5

Zemin için köşeler, üçgenler ve UV koordinatları üretiliyor. UV koordinatları dokunun tekrar etmesini sağlıyor. Rehberin yolu kübik Bézier eğrisiyle hesaplanıyor. Blender kaynaklarında kaide ve iskeletli karakter bulunuyor. Akış şeridinin shader'ı UV konumunu zamanla değiştiriyor.

## Slayt 6–7

Lambert terimi yüzeyin ışığa dönüklüğünü hesaplıyor. Blinn-Phong terimi parlak vurguyu oluşturuyor. Kristallerde görüş açısına göre kenarlar aydınlanıyor. Yönlü, noktasal ve spot ışıklar kullanılıyor. Yansıma probu çevreyi yakalıyor, ekran efekti ton eşleme ve vignette uyguluyor.

## Slayt 8–9

Karakterin bekleme ve yürüme animasyonları bir blend tree ile bağlanıyor. Kapı anahtar karelerle açılıyor. Fizik nesneleri yerçekimine tepki veriyor. Kristal toplanınca parçacıklar ve ses çıkıyor. Oyunda bir kristal toplayıp kamera geçişini gösterin. Her ekip üyesi yaptığı işleri kendi adına açıklasın.
