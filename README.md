================================================================================
  GAG SOUND MANAGER  —  Custom Sound Utility for the Gag WoW Addon
  World of Warcraft TBC Anniversary 2.5.5
================================================================================

REQUIREMENTS
------------
  - World of Warcraft TBC Anniversary (Interface version 20505)
  - The "Gag" addon must be installed and enabled in-game
  - GagCustomSoundpack addon must be enabled in-game (created automatically
    on first run of GagSoundManager.exe)
  - Audio files in .mp3 or .ogg format


QUICK START
-----------
  1. Place the "Gag addon" folder inside your WoW Interface\ folder,
     so the layout looks like this:

       Interface\
       ├── Gag\
       │   └── GagSoundManager.exe   <- the utility lives here
       ├── GagCustomSoundpack\
       └── GagDefaultSoundpack\


  2. Run GagSoundManager.exe.

  3. Add your first sound using the "Add Sound" tab.

  4. Reload your addons in-game (/reload) — your new sound will appear
     in the Gag addon dropdown menu.


--------------------------------------------------------------------------------
  TAB 1 — ADD SOUND
--------------------------------------------------------------------------------

  This tab lets you register a new custom sound with the addon.

  Steps:
    1. Drag & drop an MP3 or OGG file onto the drop zone,
       OR click the drop zone to browse for a file.

    2. Fill in the required fields (* = required):

       Slash key *       The in-game command trigger.
                         Example: "myjoke" → type /myjoke in chat.
                         Only letters and numbers are allowed (max 32 chars).
                         The manager sanitizes your input automatically.

       Display text *    The text shown in the Gag dropdown menu and spoken
                         via /say when the sound plays.
                         Example: * Does a silly dance! *

       Emote message     (Optional) Text appended to your character's /emote.
                         Example: "dances wildly" → your character emotes
                         "<Name> dances wildly."

       WoW emote         (Optional) A WoW emote executed without the slash.
                         Example: "dance" triggers the /dance animation.

       Category          Groups sounds in the Gag dropdown.
                         "Custom" is the default. You can type a new name
                         to create your own category.

    3. Click "Add Sound to Addon".

  The audio file is copied to GagCustomSoundpack\Sounds\ and a new entry
  is written to GagCustomSoundpack\gag_data.lua.

  NOTE: Sound files are CLIENT-SIDE ONLY. Every player who wants to hear
        your custom sound must have the same audio file installed in their
        own Sounds\ folder and the matching Lua entry in their game.
        Use the Export/Import tab to share sounds with others.


--------------------------------------------------------------------------------
  TAB 2 — EXPORT / IMPORT
--------------------------------------------------------------------------------

  EXPORT — Share a sound with other players
    1. Select a sound from the list (click a row to highlight it).
    2. Click "Export Selected as .gagsound".
    3. Choose where to save the .gagsound file.
    4. Send the .gagsound file to your friend (e.g. via Discord).

  IMPORT — Install a sound received from another player
    1. Drag & drop the .gagsound file onto the import drop zone,
       OR click "Browse & Import .gagsound" to find the file.
    2. The manager will:
         - Extract the audio file to GagCustomSoundpack\Sounds\
         - Add the Lua entry to gag_data.lua
    3. If a sound with the same slash key already exists, you will be asked
       whether to overwrite it.

  A .gagsound file is a standard ZIP archive containing:
    - manifest.json  (sound metadata)
    - the audio file (.mp3 or .ogg)


--------------------------------------------------------------------------------
  TAB 3 — MANAGE
--------------------------------------------------------------------------------

  SOUNDS section
    - All custom sounds currently registered in GagCustomSoundpack are listed.
    - Right-click any sound for options:

        Edit sound...   Opens the Edit Sound window where you can change:
                          Slash key, Display text, Category,
                          Emote, Emote text.
                        The audio file cannot be changed here — delete the
                        sound and re-add it if you need a new audio file.

        Delete sound    Removes the sound entry from gag_data.lua.
                        A dialog will ask whether to also delete the audio
                        file from the Sounds\ folder.

    - The "Delete Selected Sound" button does the same as right-click → Delete.
    - Click "Refresh list" to reload after manual edits.

  CATEGORIES section
    - The dropdown lists all categories currently used by your sounds.
    - "Custom" is the default protected category and CANNOT be deleted.

    Delete Category:
      Select a category and click "Delete Category (move sounds to 'Custom')".
      All sounds in that category are reassigned to "Custom" — they are NOT
      deleted. This is confirmed in a dialog before any changes are made.

    Create new category:
      Type a category name in the text box and click "+ Add Category".
      The category is saved to categories.txt and will immediately appear
      in the Category dropdown on the Add Sound tab.


--------------------------------------------------------------------------------
  NOTES & TIPS
--------------------------------------------------------------------------------

  - After adding, editing, or deleting sounds, type /reload in-game to
    apply the changes without restarting WoW.

  - The GagCustomSoundpack addon folder is created automatically in the
    Interface\ folder (one level above GagSoundManager.exe) on first run.
    Do not rename or move it.

  - Custom categories (other than "Custom") are stored in:
      GagCustomSoundpack\categories.txt
    You can edit this file manually if needed — one category name per line.

  - Sound entries in gag_data.lua follow this Lua format:
      gag_data["key"] = {
          ["text"]     = "Display text",
          ["category"] = "Custom",
          ["file"]     = dir.."filename.mp3",
      };
    Do not edit this file manually while GagSoundManager is running.

  - The LOG panel at the bottom of the application shows a record of all
    actions performed during the current session.


================================================================================
  TROUBLESHOOTING
================================================================================

  "Addon not found" message in the LOG
      The GagCustomSoundpack folder does not exist next to GagSoundManager.exe.
      The folder is created automatically when you add your first sound.
      Make sure GagSoundManager.exe is in the correct "Gag addon" directory.

  Sound does not appear in-game after adding
      Type /reload in WoW to reload all addons and re-read gag_data.lua.
      Make sure GagCustomSoundpack is enabled in the WoW addon list.

  Sound plays for me but not for others
      Custom sounds are local only. Your friends must import the same
      .gagsound package (see Tab 2 — Export / Import).

  Audio file plays in the manager but not in-game
      WoW supports MP3 and OGG formats. Very high bitrate or unusual
      sample rates may cause issues. Try re-encoding to MP3 128 kbps.


================================================================================
  VERSION INFORMATION
================================================================================

  Gag Sound Manager — custom utility for the Gag addon
  Target game:  WoW TBC Anniversary 2.5.5  (Interface 20505)
  Built with:   .NET 10 / C# 12 / WinForms
================================================================================
