![Vidpane by AF4AI](docs/banner.png)

# Vidpane

A small, phone-sized window for Windows that shows the YouTube mobile website and stays on top of your other programs. Free and open source, by [AF4AI](https://af4ai.com).

[العربية](#العربية) · [Download](https://github.com/engfouly1987/vidpane/releases/latest)

> **Unofficial.** Vidpane is not made by, affiliated with or endorsed by YouTube or Google. YouTube is a trademark of Google LLC.

## What it does

- Opens at iPhone 16 Pro proportions (402 × 874), upright or sideways, and stays on top.
- Resize from any edge. In full screen the video keeps its own proportions, with black around it.
- Full screen inside the window, for wide videos and Shorts.
- Its own volume buttons, separate from the PC volume.

| Control | Action |
|---|---|
| Drag the top bar | Move the window |
| Double click the top bar | Back to iPhone size |
| `F` / `Esc` | Full screen on / off |
| `Z` | Fill the window (may cut the edges of the picture) |

## Install

1. Download `Vidpane-Setup.exe` from [Releases](https://github.com/engfouly1987/vidpane/releases/latest).
2. The file is not code-signed, so Windows may warn you. Choose **More info**, then **Run anyway**, or build it yourself from this source.

Needs 64-bit Windows 10 or 11 and the [Microsoft WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/), which most of these PCs already have.

## Privacy

Vidpane has no server, no analytics and no account of its own. You sign in on Google's own page. The sign-in is kept in `%LOCALAPPDATA%\Vidpane` on your PC and is deleted when you uninstall.

## Good to know

- It does not download videos or block ads.
- To get the phone layout, it identifies itself to the site as a mobile browser. In full screen it hides the rest of the page. YouTube may change its site or object to this kind of use, so features can stop working.
- You are responsible for following the [YouTube Terms of Service](https://www.youtube.com/t/terms).

## Build

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

It uses the C# compiler that comes with Windows. [Inno Setup 6](https://jrsoftware.org/isinfo.php) is needed only for the setup file.

## License

[MIT](LICENSE) © 2026 AF4AI. The files in `lib` are Microsoft's WebView2 SDK, under [their own license](lib/LICENSE-WebView2.txt). The AF4AI name and logo are not covered by the MIT license.

---

<div dir="rtl">

## العربية

نافذة صغيرة بحجم الموبايل على ويندوز، تعرض موقع يوتيوب للموبايل وتظل فوق باقي البرامج أثناء العمل. مجانية ومفتوحة المصدر، من [AF4AI](https://af4ai.com).

**تطبيق غير رسمي:** ليس من إنتاج يوتيوب أو جوجل، ولا تربطه بهما علاقة. YouTube علامة تجارية لشركة Google LLC.

### المميزات

- تفتح بأبعاد iPhone 16 Pro، رأسيًا أو أفقيًا، وتظل فوق كل البرامج.
- تكبير وتصغير من أي حافة. في ملء الشاشة يحتفظ الفيديو بنسبه وحوله أسود.
- ملء الشاشة داخل النافذة للفيديوهات الأفقية والـ Shorts.
- أزرار صوت مستقلة عن صوت الجهاز.

### التثبيت

1. نزّل `Vidpane-Setup.exe` من [صفحة الإصدارات](https://github.com/engfouly1987/vidpane/releases/latest).
2. الملف غير موقّع، فقد يعرض ويندوز تحذيرًا. اختر **More info** ثم **Run anyway**.

يحتاج ويندوز 10 أو 11 بنظام 64-bit.

### الخصوصية

لا يوجد خادم ولا تتبع. تسجيل الدخول يتم في صفحة جوجل نفسها، ويُحفظ على جهازك فقط، ويُحذف عند إزالة التطبيق.

### قبل الاستخدام

التطبيق لا ينزّل الفيديوهات ولا يمنع الإعلانات. يعرّف نفسه للموقع كمتصفح موبايل، ويخفي باقي الصفحة في ملء الشاشة. قد يغيّر يوتيوب موقعه أو يعترض على هذا الاستخدام، فتتوقف بعض المزايا. الالتزام بـ[شروط يوتيوب](https://www.youtube.com/t/terms) مسؤولية المستخدم.

</div>
