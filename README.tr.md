<div align="center">

# Unity GameDev Skills

**Unity oyun geliştirme için Agent Skills: Claude Code, Cursor, Codex, Gemini CLI, GitHub Copilot, Windsurf ve 70'ten fazla yapay zekâ kod ajanıyla çalışır.**

Temiz C# ve performans · mockup'tan uGUI · safe area ve çentik · mobil UI · oyun tasarım dokümanı · oyun hissi · profilleme · proje mimarisi · pixel art

```bash
npx skills add bilgehandk/Unity-GameDev-Skills
```

[Web sitesi](https://bilgehandk.github.io/Unity-GameDev-Skills/?lang=tr) · [English](README.md)

</div>

---

## Neden

Yapay zekâ ajanlarının yazdığı Unity kodu derlenir. Ama event'lerden çıkmaz, `Update` içinde `GetComponent` çağırır, her karede bellek ayırır, çentiği görmezden gelir ve mockup'ı 21:9 telefonda gerer. Bu skill'ler ajana kıdemli bir Unity mühendisinin uyguladığı kuralları verir. Her kural resmi Unity 6 dokümanıyla doğrulandı ve kaynağına link verildi. Her skill, sonucu raporlamadan önce ajanın çalıştırdığı bir kontrolle biter.

- **Unity'ye özel:** `Screen.safeArea` fitter'ları, Canvas Scaler match değerleri, Cinemachine 3 impulse, `Awaitable` iptali, GPU Resident Drawer.
- **Context dostu:** on skill için sürekli yüklenen kısım yaklaşık 900 token. Skill'in gövdesi sadece o skill tetiklenince, ayrıntı dosyaları sadece ilgili adımda yüklenir.
- **Her ajanda çalışır:** açık [Agent Skills](https://agentskills.io) formatında tek bir `skills/` klasörü var. Ajan başına ayrı kopya tutulmaz.
- **Editor şart değil:** skill'ler sadece dosyalarla çalışır. Unity MCP sunucusu ya da Unity CLI bağlıysa onları kullanır.

## Kurulum

```bash
npx skills add bilgehandk/Unity-GameDev-Skills             # ajanları etkileşimli seç
npx skills add bilgehandk/Unity-GameDev-Skills -a cursor    # ya da ajanı belirt
```

**Claude Code:**

```
/plugin marketplace add bilgehandk/Unity-GameDev-Skills
/plugin install unity-gamedev@unity-gamedev-skills
```

**Gemini CLI:**

```bash
gemini extensions install https://github.com/bilgehandk/Unity-GameDev-Skills
```

**Elle kurulum:** `skills/` altındaki klasörleri ajanının okuduğu klasöre kopyala. Çoğu ajan (Codex, Cursor, Copilot, Gemini) `.agents/skills/` klasörünü okur, Claude Code `.claude/skills/` klasörünü. Tam tablo için [README.md](README.md#manual).

## Skill'ler

| Skill | Şunu dediğinde devreye girer… |
|---|---|
| `unity-gamedev` | "Unity'de oyun yap", "nereden başlayayım". Gereken bir iki skill'e yönlendirir. |
| `game-design-doc` | "Bir oyun fikrim var", "GDD yaz", "core loop ne olsun" |
| `unity-project-architecture` | "Projeyi kur", "klasör yapısı", "kayıt sistemi", "Git ayarları" |
| `unity-clean-code` | "Karakter kontrolcüsü yaz", "script'lerimi incele", "GC spike var" |
| `unity-ui-from-reference` | "Bu ekranı mockup'tan yap", "UI kaymış ya da gerilmiş", "Canvas Scaler ayarı" |
| `unity-safe-area` | "UI çentiğin altında kalıyor", "Dynamic Island", "home çubuğu butonları kapatıyor" |
| `unity-mobile-ui` | "Butonlara basmak zor", "UI kasıyor", "klavye input'u kapatıyor", "Android geri tuşu" |
| `unity-game-feel` | "Oyun yavan hissettiriyor", "juice ekle", "hit stop", "ekran sarsıntısı" |
| `unity-performance-profiling` | "FPS düşük", "takılıyor", "telefon ısınıyor", "build çok büyük" |
| `unity-pixel-art` | "Pixel art bulanık", "sprite'lar titriyor", "Pixel Perfect Camera ayarı" |

Her skill aynı yapıdadır: **Important** → **Full topic map** → **Procedure** → **Final step** → **Final report**. İnceleme yapan skill'ler önce raporlar, kodu sadece sen istersen değiştirir.

## Lisans

[MIT](LICENSE). Unity, Unity Technologies'in ticari markasıdır. Bu proje Unity Technologies ile bağlantılı değildir.
