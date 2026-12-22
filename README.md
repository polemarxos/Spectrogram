# Spectrogram

A Windows desktop app (VB.NET, .NET 10, WinForms) that turns **images into sound** and **sound into images**, and shows a **live spectrogram** of your microphone or of the sound your computer is playing.

An image becomes sound by treating the picture as a spectrogram: the horizontal axis is time, the vertical axis is pitch (top = high) and brightness is loudness. Open the resulting WAV in any spectrum analyzer and the picture appears.

## Screenshots

**Image >> Sound**: pick a picture, set the duration and frequency range, and convert it to a WAV.

![Image >> Sound tab with a photo loaded](docs/screenshots/image-to-sound.png)

**Sound >> Image**: the same sound drawn as a spectrogram. The picture is clearly visible in the result.

![Sound >> Image tab showing the photo recovered from the sound](docs/screenshots/sound-to-image.png)

**Live Input**: a real-time spectrogram of a microphone or of the sound your computer is playing.

![Live Input tab with a scrolling spectrogram](docs/screenshots/live-input.png)

## Features

| Tab | What it does |
|---|---|
| **Image >> Sound** | Convert any picture (or text you type) to a WAV. Choose duration (up to 10 minutes), sample rate, frequency range, linear/log scale, number of bands, invert, and an RGB colour mode that stores red, green and blue in three frequency bands. **Hide in song...** mixes the picture sound into a song of your choice, optionally stretching the picture over the song's whole length. |
| **Sound >> Image** | Open audio and draw its spectrogram. FFT size, frequency range and scale, dB or linear brightness, and colour maps (Grayscale, Fire, Rainbow, Viridis, Magma, Inferno). Save as PNG/JPEG **with frequency and time axes and a colour legend**, or plain. |
| **Spectrogram editor** | Paint and erase on a spectrogram (or any picture) with undo, then send it to Image >> Sound to hear your edit. |
| **Live Input** | Real-time scrolling spectrogram of a **microphone** or **computer sound** (loopback of any output device). Pause/resume, hover to read frequency and level, **record** to WAV and send the recording to Sound >> Image. |
| **Batch** | Convert a whole folder: images to WAV, or audio files to spectrogram PNGs (optionally with axes). |

Other details:

- **Many formats.** Images: PNG, JPEG, BMP, GIF, TIFF, ICO, **HEIC/HEIF**, AVIF, WebP, PSD, TGA, DDS and more (via Magick.NET). Audio: WAV, **MP3, OGG, FLAC, M4A/AAC, WMA**, AIFF (via NAudio).
- **Drag and drop.** Drop an image or audio file on the window to open it, or drop a folder to prepare a batch.
- **Auto update.** At start the app checks this repository's releases. If a newer one exists it shows **what's new**, and when you press **Update now** it downloads `Spectrogram.exe`, verifies it (SHA-256) and installs it in place. A **Restart to update** button appears when it is ready. Use the **Updates** menu in the status bar to check now or turn the check at start off.

### Round trip tip

Use the same frequency range and scale on both sides. After converting an image to sound, press **Use generated sound** on the Sound >> Image tab: it copies the matching settings so the picture comes back.

## Download

Get it from the [Releases](../../releases) page (Windows 10 or later, 64-bit, no .NET installation needed):

- **`Spectrogram-Setup-x.y.z.exe`** (recommended): installs Spectrogram in its own folder, only for you and without administrator rights (or for all users if you choose), with a Start menu entry and an uninstaller.
- **`Spectrogram.exe`**: the same program as a single file, no installation. Put it in a folder of its own and run it from there.

Both kinds update themselves.

## Build from source

Requirements: the [.NET 10 SDK](https://dotnet.microsoft.com/download) and Windows.

```
dotnet build src/Spectrogram/Spectrogram.vbproj -c Release
dotnet run --project src/Spectrogram/Spectrogram.vbproj
```

Open `src/Spectrogram/Spectrogram.vbproj` in Visual Studio to use the form designers.

One-file release build:

```
dotnet publish src/Spectrogram/Spectrogram.vbproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o out
```

## Releasing a new version

1. Raise `<Version>` in `src/Spectrogram/Spectrogram.vbproj` (optional: the workflow sets it from the input).
2. Write the release notes in `release-notes/<version>.md` (optional: without it GitHub generates a changelog). They are shown in the app before an update installs.
3. In the **Actions** tab run **Build and release** and enter the version, for example `1.2.0`.
4. The workflow publishes `Spectrogram.exe`, `Spectrogram.exe.sha256` and `Spectrogram-Setup-<version>.exe` to the release `v<version>`. Installed copies update themselves the next time they start.

Updates need the release asset to be named exactly `Spectrogram.exe`. A copy that is not named `Spectrogram.exe` or sits in a read-only folder (for example Program Files) cannot replace itself; it offers the download page instead.

## Project layout

```
docs/screenshots/         screenshots used in this README
src/Spectrogram/
  Dsp.vb                  FFT, WAV writer, image <-> sound conversion, colour maps
  FileLoaders.vb          image (Magick.NET) and audio (NAudio) loading
  Axes.vb                 axes and colour legend for saved spectrograms
  AudioTools.vb           resampling and mixing (hide a picture in a song)
  MainForm.*              main window with the Image/Sound tabs
  LivePanel.*             live microphone / computer-sound spectrogram, recording
  EditorPanel.*           spectrogram painting editor
  BatchPanel.*            folder conversion
  TextImageForm.*         create an image from text
  Updater.vb              GitHub release auto-update and settings file
  UpdateForm.*            "what's new" dialog shown before an update
```

Settings are stored in `%APPDATA%\Spectrogram\settings.ini`.
