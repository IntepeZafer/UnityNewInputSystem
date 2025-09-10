# 🎮 Unity New Input System Starter

Unity'nin **New Input System** paketini kullanarak oyun projelerinde modern, esnek ve kolayca genişletilebilir kontrol yapıları kurmanıza yardımcı olacak bir örnek proje.

## 🚀 Özellikler
- Unity **Input System (com.unity.inputsystem)** desteği
- Klavye, gamepad ve dokunmatik giriş örnekleri
- Basit karakter kontrolü (2D / 3D için uyarlanabilir)
- Event tabanlı giriş işleme
- Genişletilebilir mimari

## 📂 Proje Yapısı
Assets/
├─ Input/
│ ├─ PlayerInputActions.inputactions # Input Actions dosyası
│ └─ Scripts/
│ ├─ PlayerInputHandler.cs # Input event yönetimi
│ ├─ PlayerMovement.cs # Hareket scripti
│ └─ ...
├─ Scenes/
│ └─ SampleScene.unity
└─ README.md

markdown
Kodu kopyala

## 🛠 Kurulum
1. Unity Hub üzerinden **Unity 2021.3 LTS** veya daha yeni bir sürümü açın.
2. `Package Manager` → `Unity Registry` üzerinden **Input System** paketini yükleyin.
3. `Edit → Project Settings → Player → Active Input Handling` kısmından **Input System Package (New)** seçeneğini aktif edin.
4. Bu repo’yu bilgisayarına klonla:
   ```bash
   git clone https://github.com/kullaniciadi/unity-new-input-system.git
Unity üzerinden projeyi aç ve çalıştır 🚀

🎮 Kullanım
PlayerInputActions.inputactions dosyası üzerinden giriş tuşlarını/aksiyonları tanımlayabilirsiniz.

PlayerInputHandler.cs scripti input eventlerini dinleyip karakter kontrolüne yönlendirir.

Varsayılan ayarlar:

WASD / Arrow Keys → Hareket

Space → Zıplama

Gamepad A / Cross → Zıplama

🤝 Katkıda Bulunma
Katkılar her zaman açıktır!

Hata raporları → Issues

Yeni özellik önerileri → Pull Request
