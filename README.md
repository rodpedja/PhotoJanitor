# Media Manager

Media Manager is a Windows desktop application to sort, rename and clean up photo and video collections.

Created by **Rodrigo Garcia** in 2015.

## Features

### Sort and Renaming
Moves or copies pictures and videos from a source folder to a destination folder:
- Renames each file with the date it was taken (`yyyyMMdd_HHmmss.ext`), read from the EXIF metadata or, if missing, from the file's last write time.
- Optionally puts the files in `Year\Month` folders.
- Optionally searches the subfolders of the source folder.
- Optionally puts the screenshots in a separate `Screenshots` folder, so they do not get mixed with the photos.
- Never overwrites a file: name collisions get a `_01`, `_02`... suffix.

### Exif Date Edition
Saves a copy of the JPG pictures in the source folder with the EXIF date taken set to a chosen date and time. Useful for pictures taken with a camera that had the wrong clock.

### Duplicate Finder
Finds identical files (same content, compared with a SHA-1 hash) in the source folder and its subfolders. The selected copies are sent to the Recycle Bin; the application never lets you delete every copy of a file.

### Screenshots
Finds the screenshots in the source folder and moves the selected ones to a separate folder (by default `<source folder>\Screenshots`). A file is considered a screenshot when:
- Its name follows the pattern used by phones, Windows or macOS (`Screenshot_...`, `Screen Shot ...`, `Captura de pantalla ...`, etc.).
- Its metadata marks it as a screenshot (iPhone and Mac screenshots).
- It has no camera information and is a PNG or has the exact size of a phone or monitor screen. These matches are shown unchecked so they can be reviewed before moving them.

### Languages
The interface is available in English and Spanish (`Menu > Language`).

## Requirements
- Windows
- .NET Framework 4.8

## Build
```
cd MediaManager
dotnet build MediaManager.sln -c Release
```
The solution can also be opened with Visual Studio 2022 or later.

## Tests
```
cd MediaManager
dotnet test MediaManager.sln
```
The tests in `MediaManager.Tests` cover the screenshot detection, the duplicate hash, the file naming and the translations. They also run in the Azure DevOps pipeline on every push to `master`.

## Configuration
The settings are in `App.config` (`MediaManager.exe.config` once built):

| Setting | Description |
|---|---|
| `ImageExtensions` | Picture extensions processed (default `jpg,jpeg,bmp,png,heic`) |
| `VideoExtensions` | Video extensions processed (default `mov,mp4,avi`) |
| `DefaultSrcFolder` | Source folder shown at startup |
| `DefaultDestFolder` | Destination folder shown at startup |
| `DefaultCultureInfo` | Language at startup (`es-ES` or `en-US`) |

The log is written to `%TMP%\MediaManager.log`.
