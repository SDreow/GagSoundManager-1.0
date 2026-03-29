# Changelog — GagSoundManager

All notable changes to this project will be documented here.

---

## [1.0.0] — 2026-03-27

Initial public release.

### Added

**Core functionality**
- Add custom sounds via drag & drop or file browser (MP3 / OGG)
- Fields: slash key, display text, category, emote, WoW emote
- Slash key validation against both `GagCustomSoundpack` and `GagDefaultSoundpack` (prevents in-game conflicts)
- Audio file is automatically copied to `GagCustomSoundpack\Sounds\`
- Entry is appended to `GagCustomSoundpack\gag_data.lua` in the correct Lua format

**Export / Import (Tab 2)**
- Export any custom sound as a `.gagsound` package (ZIP with audio + `manifest.json`)
- Import `.gagsound` packages via drag & drop or file browser
- Packages can be shared with other players (e.g. via Discord)

**Manage (Tab 3)**
- List all custom sounds with category, key and display text
- Delete a sound — with optional deletion of the audio file from disk
- Right-click context menu on sounds: **Edit** / **Delete**
- Edit Sound dialog — modify all metadata fields (key, text, category, emote, msg)
- Key change validation: new key is checked against both soundpacks
- Delete a custom category — sounds are automatically reassigned to "Custom"
- Add a new category — persisted to `categories.txt`, appears in dropdowns immediately
- "Custom" category is protected and cannot be deleted

**General**
- Category dropdown in Add Sound tab lists both Lua-parsed and persisted categories
- Custom categories survive even before any sound uses them (`categories.txt`)
- Log panel — records all actions performed during the session
- Single-file self-contained exe (~50 MB), no .NET runtime installation required
- Addon folders resolved relative to `Interface\` — works with standard WoW addon layout
