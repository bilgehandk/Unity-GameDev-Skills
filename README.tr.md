<div align="center">

# Unity GameDev Skills

**Unity oyun geliştirme için Agent Skills: Claude Code, Cursor, Codex, Gemini CLI, GitHub Copilot, Windsurf ve 70'ten fazla yapay zekâ kod ajanıyla çalışır.**

Temiz C# ve performans · mockup'tan uGUI · safe area ve çentik · mobil UI · oyun tasarım dokümanı · oyun hissi · profilleme · proje mimarisi · pixel art

```bash
npx skills add bilgehandk/Unity-GameDev-Skills
```

[![Skills](https://img.shields.io/badge/skills-10-2b6cb0)](#skilller)
[![Unity 6](https://img.shields.io/badge/Unity-6%20(6000.0%2B)-black?logo=unity)](https://unity.com/releases/unity-6)
[![Agent Skills](https://img.shields.io/badge/Agent%20Skills-SKILL.md-e0306b)](https://agentskills.io/specification)
[![Validate](https://github.com/bilgehandk/Unity-GameDev-Skills/actions/workflows/validate.yml/badge.svg)](https://github.com/bilgehandk/Unity-GameDev-Skills/actions/workflows/validate.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-green)](LICENSE)

[Web sitesi](https://bilgehandk.github.io/Unity-GameDev-Skills/?lang=tr) · [English](README.md) · [Kurulum](#kurulum) · [Skill'ler](#skilller) · [Token tasarrufu](#token-tasarrufu)

</div>

---

## Neden

Yapay zekâ ajanlarının yazdığı Unity kodu derlenir. Ama event'lerden çıkmaz, `Update` içinde `GetComponent` çağırır, her karede bellek ayırır, çentiği görmezden gelir ve mockup'ı 21:9 telefonda gerer. Bu skill'ler ajana kıdemli bir Unity mühendisinin uyguladığı kuralları verir. Her kural resmi Unity 6 dokümanıyla doğrulandı ve kaynağına link verildi. Her skill, sonucu raporlamadan önce ajanın çalıştırdığı bir kontrolle biter.

- **Unity'ye özel:** `Screen.safeArea` fitter'ları, Canvas Scaler match değerleri, Cinemachine 3 impulse, `Awaitable` iptali, GPU Resident Drawer.
- **Context dostu:** on skill için sürekli yüklenen kısım yaklaşık 1.000 token. Skill'in gövdesi sadece o skill tetiklenince, ayrıntı dosyaları sadece ilgili adımda yüklenir.
- **Her ajanda çalışır:** açık [Agent Skills](https://agentskills.io) formatında tek bir `skills/` klasörü var. Ajan başına ayrı kopya tutulmaz.
- **Editor şart değil:** skill'ler sadece dosyalarla çalışır. Unity MCP sunucusu ya da Unity CLI bağlıysa onları kullanır.

## Kurulum

### Her ajan: tek komut

```bash
npx skills add bilgehandk/Unity-GameDev-Skills            # ajanları etkileşimli seç
npx skills add bilgehandk/Unity-GameDev-Skills -a cursor   # ya da adlarını ver: claude-code, codex, cursor, gemini-cli, github-copilot, windsurf, cline, roo, kiro-cli, amp, opencode
npx skills add bilgehandk/Unity-GameDev-Skills -g          # proje yerine kullanıcına kur
npx skills add bilgehandk/Unity-GameDev-Skills -s unity-safe-area   # sadece bazı skill'ler
```

[skills CLI](https://github.com/vercel-labs/skills) tek bir kopya tutar ve onu her ajanın klasörüne bağlar.

### Claude Code

```
/plugin marketplace add bilgehandk/Unity-GameDev-Skills
/plugin install unity-gamedev@unity-gamedev-skills
```

### Gemini CLI

```bash
gemini extensions install https://github.com/bilgehandk/Unity-GameDev-Skills
```

### Elle kurulum

`skills/` altındaki klasörleri ajanının okuduğu klasöre kopyala:

| Ajan | Proje klasörü | Kullanıcı klasörü |
|---|---|---|
| Claude Code | `.claude/skills/` | `~/.claude/skills/` |
| Codex, Cursor, Copilot, Gemini CLI, Amp, opencode, Roo, Kiro | `.agents/skills/` | `~/.agents/skills/` |
| Cursor | `.cursor/skills/` | `~/.cursor/skills/` |
| GitHub Copilot | `.github/skills/` | `~/.copilot/skills/` |
| Windsurf / Devin | `.windsurf/skills/` | `~/.config/devin/skills/` |
| Claude.ai | Settings → Capabilities → skill klasörünü zip olarak yükle | |

## Skill'ler

| Skill | Şunu dediğinde devreye girer… |
|---|---|
| [`unity-gamedev`](skills/unity-gamedev/SKILL.md) | "Unity'de oyun yap", "nereden başlayayım". Gereken bir iki skill'e yönlendirir. |
| [`game-design-doc`](skills/game-design-doc/SKILL.md) | "Bir oyun fikrim var", "GDD yaz", "core loop ne olsun" |
| [`unity-project-architecture`](skills/unity-project-architecture/SKILL.md) | "Projeyi kur", "klasör yapısı", "kayıt sistemi", "Git ayarları" |
| [`unity-clean-code`](skills/unity-clean-code/SKILL.md) | "Karakter kontrolcüsü yaz", "script'lerimi incele", "GC spike var" |
| [`unity-ui-from-reference`](skills/unity-ui-from-reference/SKILL.md) | "Bu ekranı mockup'tan yap", "UI kaymış ya da gerilmiş", "Canvas Scaler ayarı" |
| [`unity-safe-area`](skills/unity-safe-area/SKILL.md) | "UI çentiğin altında kalıyor", "Dynamic Island", "home çubuğu butonları kapatıyor" |
| [`unity-mobile-ui`](skills/unity-mobile-ui/SKILL.md) | "Butonlara basmak zor", "UI kasıyor", "klavye input'u kapatıyor", "Android geri tuşu" |
| [`unity-game-feel`](skills/unity-game-feel/SKILL.md) | "Oyun yavan hissettiriyor", "juice ekle", "hit stop", "ekran sarsıntısı" |
| [`unity-performance-profiling`](skills/unity-performance-profiling/SKILL.md) | "FPS düşük", "takılıyor", "telefon ısınıyor", "build çok büyük" |
| [`unity-pixel-art`](skills/unity-pixel-art/SKILL.md) | "Pixel art bulanık", "sprite'lar titriyor", "Pixel Perfect Camera ayarı" |

Router (`unity-gamedev`) dışındaki her skill aynı yapıdadır: **Important** → **Full topic map** → **Procedure** → **Final step** → **Final report**. İnceleme yapan skill'ler önce raporlar, kodu sadece sen istersen değiştirir.

## Token tasarrufu

```
Her zaman yüklü   her skill'in adı + açıklaması              10 skill için ≈ 1.000 token
Tetiklenince      o skill'in SKILL.md gövdesi (≤ 8 KB)        ≈ 500–1.900 token
Gerektiğinde      o adım için tek bir referans dosyası        ≈ 350–2.300 token
Hiç okunmaz       scripts/ (çalıştırılır ya da kopyalanır)    0 token
```

- Yönlendirici skill bir iki skill yükler, hepsini asla.
- Açıklamalar "Not for … (diğer-skill)" ile biter, böylece ajan doğru skill'i ilk seferde seçer.
- `unity-clean-code` içindeki `scan.sh` kural başına sayı yazar. Büyük bir projede her eşleşme yerine birkaç satır harcanır.
- CI, 8 KB ya da 500 satırı aşan `SKILL.md` gövdelerini ve 450 karakteri aşan açıklamaları reddeder.

## Örnekler

> "İşte `menu.png` (1080×1920). Bunu uGUI ile yap." → `unity-ui-from-reference` bir eleman tablosu çıkarır, Canvas Scaler'ı 1080×1920 ve match 0 yapar, anchor'ları ölçülerden kurar, ekran görüntüsünü ±2 px içinde karşılaştırır, sonra `unity-safe-area`'ya devreder.

> "Assets/Scripts/Enemy içindeki script'leri incele." → `unity-clean-code` taramayı çalıştırır, her adayı bağlamında doğrular ve `[bug] EnemyAI.cs:24 event-no-unsubscribe…` biçiminde, önem derecesine göre sayılarla raporlar.

> "Oyun Pixel 6'mda 40 fps'e düşüyor." → `unity-performance-profiling` 10,8 ms mobil bütçeyi koyar, cihazda development build'i profiller, darboğazı bulur ve her düzeltme için önce/sonra sayılarını raporlar.

## Katkı

[AGENTS.md](AGENTS.md) dosyasını oku. Kısaca: sadece spec frontmatter alanları, tetikleyiciler ve "Not for" içeren 450 karakterden kısa bir açıklama, 8 KB'tan küçük bir gövde, her kural için resmi bir kaynak. `python3 scripts/validate_skills.py` geçmeli.

## Lisans

[MIT](LICENSE). Unity, Unity Technologies'in ticari markasıdır. Bu proje Unity Technologies ile bağlantılı değildir ve onun tarafından onaylanmamıştır.
