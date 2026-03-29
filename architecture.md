# GagSoundManager — Architecture

## Overview

GagSoundManager is a WinForms utility that manages custom sounds for the **Gag** World of Warcraft addon (TBC Anniversary 2.5.5). It writes directly to `GagCustomSoundpack\gag_data.lua` and the `Sounds\` folder — no game client interaction is required.

```
┌─────────────────────────────────────────────────────┐
│               GagSoundManager.exe                   │
│  ┌──────────┐   ┌───────────────┐   ┌────────────┐  │
│  │  Forms   │──▶│   Services    │──▶│ File System│  │
│  │ (WinForms│   │ (Business     │   │ gag_data   │  │
│  │   UI)    │   │  Logic + I/O) │   │ .lua / MP3 │  │
│  └──────────┘   └───────────────┘   └────────────┘  │
│       │               │                              │
│       └──── Models ───┘                              │
│          (immutable records)                         │
└─────────────────────────────────────────────────────┘
```

---

## Layer Descriptions

### Models (`GagSoundManager/Models/`)

Immutable data structures with no behaviour.

| Type | Purpose |
|------|---------|
| `SoundEntry` | In-memory representation of one sound (key, text, fileName, msg, emote, category) |
| `SoundManifest` | JSON-serializable mirror of `SoundEntry` used inside `.gagsound` packages |
| `SoundPackageContext` | `JsonSerializerContext` for AOT-safe JSON serialization |

All models are C# 12 `record` types with `required` properties and `init`-only setters.

---

### Services (`GagSoundManager/Services/`)

All file I/O lives here. Forms never access the file system directly.

#### `ISoundService` / `SoundService`

| Method | Description |
|--------|-------------|
| `AddonDirectory` | Path to `GagCustomSoundpack\` |
| `IsAddonAvailable` | Whether the addon folder exists |
| `KeyExists(key)` | Checks for duplicate keys in `gag_data.lua` |
| `AddSound(entry, sourcePath)` | Copies audio file to `Sounds\`, appends Lua entry |
| `GetCustomSounds()` | Parses `gag_data.lua` → list of `SoundEntry` |
| `GetCategories()` | Merges `categories.txt` + Lua-parsed categories |
| `RemoveSound(key, deleteAudio?)` | Removes Lua entry, optionally deletes MP3 |
| `RenameCategory(old, new)` | Replaces category value in Lua + `categories.txt` |
| `AddCategory(name)` | Appends new category name to `categories.txt` |
| `UpdateSound(originalKey, updated)` | Remove old + append updated entry |

**Lua parsing pipeline:**
1. Read raw file content
2. Strip block comments `--[[ ... ]]` via `LuaBlockCommentRegex`
3. Strip line comments `-- ...` via `LuaLineCommentRegex`
4. Match entry blocks with `EntryBlockRegex`
5. Extract field values with `FieldRegex`

All regexes use `[GeneratedRegex]` source generation for zero-cost startup.

#### `IPackageService` / `PackageService`

| Method | Description |
|--------|-------------|
| `ExportPackage(entry, destinationPath)` | Creates `.gagsound` ZIP with audio + `manifest.json` |
| `ImportPackage(packagePath)` | Extracts ZIP, copies audio, calls `SoundService.AddSound` |

**.gagsound format** — ZIP archive:
```
package.gagsound
├── manifest.json    (SoundManifest serialized with WriteIndented)
└── <filename>.mp3   (audio file)
```

---

### Helpers (`GagSoundManager/Helpers/`)

| Class | Method | Description |
|-------|--------|-------------|
| `TextHelper` | `SanitizeKey(input)` | Strips non-alphanumeric chars, lowercases, truncates to 32 chars |

---

### Forms (`GagSoundManager/Forms/`)

#### `MainForm` (+ `MainForm.Designer.cs`)

Three-tab interface:

| Tab | Purpose |
|-----|---------|
| **Add Sound** | Drag-and-drop / browse audio, fill fields, call `SoundService.AddSound` |
| **Export / Import** | List custom sounds for export; drop zone for `.gagsound` import |
| **Manage** | Delete individual sounds (with optional audio file deletion); delete/create categories |

Layout is centered at runtime in the constructor:
```csharp
tabControl.Left = (ClientSize.Width - tabControl.Width) / 2;
```

#### `EditSoundForm`

Modal dialog opened via right-click → "Edit sound..." in the Manage tab. Allows editing all metadata fields except the audio filename. Uses runtime-calculated `left` margin for symmetric centering.

---

### Entry Point (`Program.cs`)

```csharp
var baseDir        = Path.GetDirectoryName(Environment.ProcessPath) ?? AppContext.BaseDirectory;
var soundService   = new SoundService(baseDir);
var packageService = new PackageService(soundService);
Application.Run(new MainForm(soundService, packageService));
```

Services are manually composed (no DI container) — the project is small enough that this is appropriate.

---

## Folder Layout

```
Interface\                         ← WoW Interface root  (= baseDir in SoundService)
├── Gag\                           — original Gag addon (read-only)
├── GagCustomSoundpack\            — created & managed by GagSoundManager
│   ├── gag_data.lua               — custom sound entries (append-only Lua table)
│   ├── categories.txt             — persisted user-defined category names
│   ├── Sounds\                    — audio files (.mp3 / .ogg)
│   └── GagCustomSoundpack.toc     — WoW addon manifest
├── GagDefaultSoundpack\           — original sounds (read-only)
└── Gag addon\                     — utility folder (not a WoW addon)
    ├── GagSoundManager.exe        — published single-file exe
    └── GagSoundManager\           — C# project source
```

`Program.cs` resolves `baseDir` as the **parent** of the exe's directory so that
`SoundService` correctly resolves paths relative to `Interface\`.

## Key File Paths (relative to `Interface\`)

| Path | Description |
|------|-------------|
| `GagCustomSoundpack\gag_data.lua` | Lua entries — appended by the manager |
| `GagCustomSoundpack\categories.txt` | User-defined category names (one per line) |
| `GagCustomSoundpack\Sounds\` | Audio files referenced by Lua entries |
| `GagCustomSoundpack\GagCustomSoundpack.toc` | WoW addon manifest declaring dependency on Gag |

---

## Build & Publish

```bat
dotnet publish GagSoundManager.csproj -c Release -r win-x64 ^
    --self-contained true /p:PublishSingleFile=true
```

Output: a single self-contained `GagSoundManager.exe` in the `Gag addon\` root directory.

Target framework: `net10.0-windows` with `<UseWindowsForms>true</UseWindowsForms>`.
