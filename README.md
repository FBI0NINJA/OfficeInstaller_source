# Office Installer (Mr. Ahmed Sayed) - WPF / .NET 8, Visual Studio solution

Open `OfficeInstaller.sln` in Visual Studio 2022 (workload ".NET desktop development") and press F5.
Requires Windows 10/11 and the .NET 8 Desktop Runtime to run the published build.

## What it does
- Compact window (900x660) with sidebar (photo, Home / Word Course / Settings / About), a Download card (version and language dropdowns, Download button, progress bar), a Word course card, a "buy activation key" box, and a footer.
- Arabic and English UI, with RTL when Arabic is chosen (Settings page).
- The Download button only opens the official Microsoft page listed for the chosen version (default `office.com` and the Office Deployment Tool page). It does not download, bundle or patch any Office files. It contains no keys or activation tools. Office needs a valid licence.
- The download card description line is empty on purpose. Set it in `strings.en.dlDesc` and `strings.ar.dlDesc` if you want text there.

## Where to edit things (no code needed)
`OfficeInstaller/Config/appsettings.json`, copied next to the .exe:
- `strings.en` / `strings.ar`: every text.
- `colors`: every colour.
- `urls.buyKey`: **put your store link here** (left empty now). `urls.watchCourse`: course link (empty now). Empty links show a "not set yet" message.
- `versions`: the version dropdown entries and the official URL each one opens.
- `languages`: the Office language dropdown entries. At the moment this choice is only a selection; it is not passed to Microsoft's pages.
- `photoPath`: the profile photo. Easiest way: replace `Assets/profile.png` with your own square photo, same file name.
The sidebar and banner layout are in `MainWindow.xaml`.

## Build
- Visual Studio: open the .sln, Build > Build Solution.
- Command line: `dotnet publish OfficeInstaller/OfficeInstaller.csproj -c Release -r win-x64 --self-contained false -o publish`
  Add `--self-contained true` to bundle the runtime (larger, no runtime install needed).

## Icons and artwork (cropped from the reference image)
`OfficeInstaller/Assets/icons/` holds artwork cut from the reference image the owner supplied: office_logo, tile_word / tile_excel / tile_ppt / tile_onenote, nav_* sidebar glyphs, icon_windows, icon_globe, icon_download, spinner, word_big (course banner tile) and book_illustration. They are raster crops (about 100 to 600 px, upscaled and background-cleaned), so they are not as sharp as true vectors on high-DPI screens. Check, phone, play and key icons are vectors in `App.xaml`. The title bar is a custom bar (drag, minimise, maximise, close) in `MainWindow.xaml`.

## Logos and trademarks
The Office logo, the W / X / P / N tiles and related icons are cropped from the reference image and are Microsoft artwork. Microsoft Office and its logos are Microsoft trademarks. This project is for private use only. Replace the logo and tiles (`MainWindow.xaml` hero banner, `AppTile.cs`) with your own artwork before sharing or distributing it.

## Fonts (typography system, bundled offline)
Downloaded from Google Fonts (all SIL Open Font License 1.1; licences are in `OfficeInstaller/Fonts/OFL-*.txt`) and embedded in the app, so nothing is loaded online.
| Role | English | Arabic |
|---|---|---|
| Main headings | Montserrat ExtraBold | Cairo ExtraBold |
| Secondary headings | Poppins SemiBold | Tajawal Bold |
| Buttons | Poppins Bold | Cairo Bold |
| Body | Inter | Tajawal Regular |
| Numbers | Roboto Bold | Roboto Bold |
The font set switches when the interface language changes (`ApplyFonts` in `MainWindow.xaml.cs`; roles are the `FontMain`, `FontSecondary`, `FontButton`, `FontBody`, `FontNumber` resources). Montserrat, Inter, Roboto and Cairo are variable fonts on Google Fonts, so single weights were exported into static files (`MRT-*.ttf`) with unique family names, because WPF cannot pick variable-font weights. Each role falls back to the other language's font for mixed text.
Icons are vector paths (Material Design Icons, Apache 2.0, plus a hand-drawn book).

## Status
Compiles with the .NET 8 SDK (Windows targeting, on Linux). It has NOT been run on Windows, so layout, fonts and icons are unchecked. The profile photo is a crop of the image supplied; replace it. 

## IMG
<img width="1280" height="1024" alt="image" src="https://github.com/user-attachments/assets/fb5fb767-409b-4067-a913-cf23f7be9fd2" />
