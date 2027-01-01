# PhotoJanitor

[![Build](https://github.com/rodpedja/PhotoJanitor/actions/workflows/build.yml/badge.svg)](https://github.com/rodpedja/PhotoJanitor/actions/workflows/build.yml)

PhotoJanitor is a Windows desktop application to sort, rename and clean up photo and video collections: it puts the pictures in folders by date, fixes their EXIF date and location, finds duplicates and separates the screenshots.


## Download
Download the zip of the latest version from [Releases](https://github.com/rodpedja/PhotoJanitor/releases), unzip it in any folder (not in `C:\Program Files`, the application writes its log next to the executable) and run `PhotoJanitor.exe`.

## Features

### Folders and settings
- Choose the source folder with the Windows folder dialog, type it, pick one of the last ten from the list, or **drag a folder** from the Explorer onto the window.
- The folders, options, language, window size, open tab and splitter positions are remembered for the next time.
- When an operation cannot process some files, they are listed with the reason, with buttons to copy the list and open the log.

### Sort and Renaming
Moves or copies pictures and videos from a source folder to a destination folder:
- Renames each file with the date it was taken (`yyyyMMdd_HHmmss.ext`). Pictures: read from the EXIF metadata. Videos: the recording date stored inside them (MOV, MP4, AVI). If it is missing, the date is taken from the file name (`IMG-20190714-WA0001.jpg`, `IMG_20190714_123456.jpg`...) or, as a last resort, from the file's last write time.
- Optionally puts the files in `Year\Month` folders.
- Optionally searches the subfolders of the source folder (*Include subfolders*, next to the folder, applies to all the tabs).
- Optionally puts the screenshots in a separate `Screenshots` folder, so they do not get mixed with the photos.
- Never overwrites a file: name collisions get a `_01`, `_02`... suffix.

### Exif Date and Location
Fixes the JPG and PNG pictures of the source folder. Only the metadata is rewritten, so the pictures do not lose quality. HEIC pictures are listed as **read only**: their date and location are shown and can be used as reference or copied to other pictures, but they cannot be changed. Pictures edited without a *Software* value (e.g. received by WhatsApp) get `PhotoJanitor <version>` there (shown by Windows as *Program name*), so you know they were edited; the value of phones and cameras is kept.
- **Date:** for pictures taken with a camera that had the wrong clock. Select a picture whose real date you know and enter that date; the same offset is applied to all the checked pictures, so they keep their order and the time between them. The list shows the new date of each picture before applying it.
- **Date from the file name:** pictures received by WhatsApp have no EXIF date, but their name has the day (`IMG-20190714-WA0001.jpg`). *Use the date in the file name* writes it in the checked pictures without date. It also understands the names of Android, Pixel, Samsung, Telegram, Signal and WhatsApp desktop; when the name has no time, the time of the file is used if it is from the same day, otherwise midday.
- **Location:** adds GPS coordinates to the checked pictures that do not have them (optionally also replacing existing ones). Copy the coordinates from Google Maps (right click on the map), e.g. `40.4168, -3.7038`. Double click a picture in the list to open its location on the map.
- **Location of another picture:** to give a location to pictures received by WhatsApp (which removes the metadata), use *Copy the location of another picture...* or drag that picture onto the coordinates box: its coordinates are copied from the original (JPG, iPhone HEIC, PNG, TIFF or RAW).
- **Favorite locations:** for the places where many pictures are taken. **+** saves the coordinates of the box with a name (e.g. *Home*), **-** deletes the selected favorite, and choosing one in *Favorites* fills its coordinates. They are saved in a text file that can also be edited by hand, one place per line (`Home=40.41680, -3.70380`); see `FavoriteLocationsFile` below.
- **Preview:** the selected picture is shown next to the list, with its file size, resolution and EXIF properties (camera, dates, exposure, GPS...) under it. Ctrl+C copies the selected properties.

> **PNG pictures:** the EXIF is written in the `eXIf` chunk of the PNG standard, and the date and location are also written as XMP. Windows Explorer shows the date of a PNG, but it never shows the location of PNG files; photo applications that read the EXIF of PNG files (digiKam, ExifTool, XnView...) show both.

### Duplicate Finder
Finds identical files (same content, compared with a SHA-1 hash; see *Ignore metadata* below) in the source folder and, optionally, its subfolders, among the photos, the videos, both or all the files (*File type*). Each group shows the file name, the number of copies and their size, with the biggest groups first; select a copy to see a preview.

To read as little as possible, which matters on a network folder, only files with the same size are compared, first by their beginning and end; only the ones that are still equal are read completely. The progress shows the step, the speed and the time left. Real duplicates have to be read completely, so big videos in a NAS still take time; if the search is cancelled, the groups already confirmed are shown.

With **Ignore metadata**, two JPG photos with the same picture are duplicates even if their date, location, camera or other data differ, e.g. a copy that was given a location afterwards. Only the beginning of each photo is read to discard the different ones; the orientation must be the same. Groups whose copies are not exactly equal say *different metadata*: check which copy has the data you want before deleting the others, because *Mark Copies* does not look at it. The other files must still be identical.

- **Mark Copies** marks every copy except the one to keep in each group, chosen with *Keep in each group*:
  - *The oldest one*: the copy created first. Windows keeps the modified date when copying a file, but not the creation date, so the original is usually the oldest one.
  - *The one with the shortest path*: copies are usually in subfolders such as "Copy" or "Backup".
  - *The one in the folder*: the copy inside the chosen folder; groups without a copy there are not marked.
  - *The first one found*.
- Right click a copy to copy its path, open it, open its folder, **delete** it (also with the Del key), or **keep this one** (marks the other copies of the group).
- The selected copies are sent to the Recycle Bin; the application never lets you delete every copy of a file. The bottom line shows how many copies are marked and the space they will free.
- A picture resized or recompressed (e.g. sent by WhatsApp) is not a duplicate.

> **Note:** network folders (a NAS, `\\server\share`) and removable drives have no Windows Recycle Bin, so duplicates deleted there are removed permanently. The application warns about it before deleting.

### Screenshots
Finds the screenshots in the source folder and moves the selected ones to a separate folder (by default `<source folder>\Screenshots`). A file is considered a screenshot when:
- Its name follows the pattern used by phones, Windows or macOS (`Screenshot_...`, `Screen Shot ...`, `Captura de pantalla ...`, etc.).
- Its metadata marks it as a screenshot (iPhone and Mac screenshots).
- It has no camera information and is a PNG or has the exact size of a phone or monitor screen, and it has no GPS location (screenshots never have one). These matches are shown unchecked, with the size that looked like a screen, so they can be reviewed before moving them.

The list also shows the location of each file.

Select a file to see a preview next to the list; double click it to open it.

### Lists
In the Screenshots and Exif lists:
- **Click a column header** to sort by it, and again to reverse the order.
- The line above the list counts the files, the checked ones and, in the Exif list, the ones without location or date.
- The Exif list can show **only the pictures without location**, without date or with location. The buttons of the tab apply only to the checked pictures that are shown.
- **Check All / Uncheck All** buttons.
- **Right click** to copy the selected rows (full path and the other columns, ready to paste in Excel), copy only the paths, open the file or its folder, and check or uncheck all. **Delete** (or the Del key) removes the selected pictures after asking for confirmation. In the Exif list it can also copy the coordinates of a picture, use them for other pictures or show them on the map.
- **Ctrl+C** copies the selected rows and **Ctrl+A** selects all of them.

### Languages
The interface is available in English and Spanish (`Menu > Language`).

## Requirements
- Windows
- .NET Framework 4.8

## Build
```
dotnet build PhotoJanitor.sln -c Release
```
The application is in `src/PhotoJanitor` and the solution can also be opened with Visual Studio 2022 or later.

## Tests
```
dotnet test PhotoJanitor.sln
```
The tests in `tests/PhotoJanitor.Tests` cover the screenshot detection, the EXIF and PNG metadata, the duplicates, the file naming, the favorite locations, the remembered settings, the lists and the translations. They run in GitHub Actions on every push.

## Releases
Pushing a tag `vX.Y.Z` builds that version, runs the tests and publishes a release with the zip of the application:
```
git tag v2.1.0
git push origin v2.1.0
```

## Configuration
The settings are in `App.config` (`PhotoJanitor.exe.config` once built):

| Setting | Description |
|---|---|
| `ImageExtensions` | Picture extensions processed (default `jpg,jpeg,bmp,png,heic`) |
| `VideoExtensions` | Video extensions processed (default `mov,mp4,avi`) |
| `DefaultSrcFolder` | Source folder shown at startup |
| `DefaultDestFolder` | Destination folder shown at startup |
| `DefaultCultureInfo` | Language at startup (`es-ES` or `en-US`) |
| `SettingsFile` | Where the folders, options and window size are remembered. Empty: `%APPDATA%\PhotoJanitor\Settings.txt`; a relative path is relative to the folder of `PhotoJanitor.exe` |
| `FavoriteLocationsFile` | File of the favorite locations. Empty: `%APPDATA%\PhotoJanitor\FavoriteLocations.txt` (the favorites of Media Manager are copied there the first time); a relative path is relative to the folder of `PhotoJanitor.exe` |

The log is written to `logs\PhotoJanitor.log`, in the folder of `PhotoJanitor.exe`.

## License
[MIT](LICENSE)
