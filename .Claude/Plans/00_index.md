# Fallout: Wild Wasteland — Developer Reference Index

Reference docs for editing this EU4 total-conversion mod. Read this file first, then the
topic file that matches the task.

| File | Read it when you are… |
|---|---|
| [01_paradoxscript_engine.md](01_paradoxscript_engine.md) | Writing any script: syntax, scopes, triggers/effects, events, loc format, load rules, debugging |
| [03_mod_events_decisions_missions.md](03_mod_events_decisions_missions.md) | Adding/changing events, decisions, missions, on_actions; picking an event namespace/ID |
| [04_mod_common_systems.md](04_mod_common_systems.md) | Touching a custom system (Pops, Caravans, Schematics, Doctrines…) or reusing scripted effects/triggers |
| [05_mod_map_history_assets.md](05_mod_map_history_assets.md) | Adding tags, provinces, history, localisation files, GFX/icons/event pictures; using the Python tools |
| [06_known_issues.md](06_known_issues.md) | Looking for existing bugs (dead on_actions, flag mismatches, missing loc/pictures) before or while fixing things |
| [07_validator_design.md](07_validator_design.md) | Extending the static validator (`.Claude/Tools/PdxValidator`, usage in its README.md) |
| [Design - Mission Trees - Mojave Pack.md](Design%20-%20Mission%20Trees%20-%20Mojave%20Pack.md) | Working on the Mojave pack trees (New Vegas, Great Khans, Rangers, Fiends, the towns): design, flashpoints, offers |
| [Design - Mission Trees - Arizona Pack.md](Design%20-%20Mission%20Trees%20-%20Arizona%20Pack.md) | Working on the Arizona pack trees (the Legion's tribes and the Sons of Jupiter): design, decisions, implementation status |
| [Design - Mission Trees - Zion Pack.md](Design%20-%20Mission%20Trees%20-%20Zion%20Pack.md) | Working on the Zion pack trees (Dead Horses, White Legs, Sorrows and the northern Utah nations): design, decisions, implementation status |
| [Coverage - Mission Trees.md](Coverage%20-%20Mission%20Trees.md) | Generated: every tag with region, size, suggested pack/class and mission tree status (`.Claude/Tools/CoverageReport`) |

(There is no 02 file; the base-game layout and load model are covered here and in 01 §2.)

Game-generated reference lists (effects/triggers/modifiers/scopes, ~1.35 era) live in
`# Development/script_docs/`. Grep them to confirm a keyword exists before using it.

## Key paths

| What | Path |
|---|---|
| Mod root | `C:\Users\benja\Documents\Paradox Interactive\Europa Universalis IV\mod\fallout_wild_wasteland` |
| Base game (read-only reference) | `F:\SteamLibrary\steamapps\common\Europa Universalis IV` |
| Game logs (`error.log`, `game.log`) | `C:\Users\benja\Documents\Paradox Interactive\Europa Universalis IV\logs\` |
| Engine keyword lists | `# Development/script_docs/{effects,triggers,modifiers,scopes,variables,localisation}.txt` |
| Dev tooling (Python generators) | `# Development/scripts/Python Projects/` |
| Design notes / changelogs | `# Development/design.txt`, `# Development/changelog_vawser.txt`, `# Development/changelogs/` |

## Versions

- Base game installed: **1.37.5** (`launcher-settings.json`).
- `descriptor.mod` declares `supported_version="1.36.2"`; README still says 1.35.
- 1.37 usermodding changes worth knowing (from `patchnotes/1.37 Patchnotes.txt`):
  `round_variable` effect; `force_create_marriage`; `add_accepted_culture_or_dip_power` became a
  hard-coded effect (the mod doesn't use it); `frame_variable` for custom icons; custom GUI hooks on
  colonization view, siege view and topbar; `custom_window` in custom_gui; `on_state_edict_enacted`
  / `on_state_edict_removed` on_actions and `set_state_edict` effect;
  `on_expanded_infrastructure_removed` on_action; `reverse_relation_with_heretic_religion` /
  `..._heathen_religion` modifiers.

## How the mod sits on top of vanilla

The mod is a **total conversion**. `descriptor.mod` lists `replace_path` for almost every content
folder, so vanilla files in those folders are **not loaded at all**: if the mod needs something there,
the mod must define it.

Replaced folders: every `common/*` folder except those below, plus `customizable_localization`,
`decisions`, `events`, `missions`, `music`, `gfx/flags`, `gfx/loadingscreens`, `gfx/sprite_packs`,
`history/{advisors,countries,diplomacy,provinces,wars}`.

**Not replaced: these merge with vanilla.** A mod file with the same name as a vanilla file
overrides it; any other vanilla file still loads:

| Folder | State |
|---|---|
| `common/defines` | Same filenames as vanilla (5 files), so vanilla is fully overridden by filename |
| `common/government_mechanics` | 29 vanilla filenames overridden, plus 9 mod-only `Fallout_*.txt` files |
| `common/ancestor_personalities`, `common/federation_advancements`, `common/subject_type_upgrades` | Same filename as vanilla (1 file each), so vanilla is overridden |
| `common/centers_of_trade` | Replaced (`replace_path` spelling fixed 2026-12-10 in `descriptor.mod` and the launcher's `../fallout_wild_wasteland.mod`; it was `centres_of_trade` and matched nothing). |
| `common/native_advancement` | Listed in `replace_path`, but the folder doesn't exist in 1.37 vanilla (harmless) |
| `localisation/` | Not replaced. The mod overrides 201 of vanilla's 578 `.yml` files by filename; the other vanilla loc files still load |
| `interface/` | Not replaced. 35 mod files override vanilla `.gui`/`.gfx` by filename; Fallout sprites are added in `z_fallout_*.gfx` |
| `map/` | Not replace_path'd. The mod ships its own `default.map`, `definition.csv`, bitmaps etc., which override vanilla's by filename |
| `gfx/` (other than flags/loadingscreens/sprite_packs), `sound/`, `tutorial/`, `dlc_metadata/` | Override by filename / add new files |

Practical rule: **new content in a replaced folder can use any filename.** In a merged folder, a
filename that matches vanilla replaces that vanilla file wholesale. Any other filename is added
alongside vanilla.

## Repository conventions

- Git normalizes text files to LF (`.gitattributes`: `* text=auto`). Working-tree files are CRLF on
  Windows; don't convert line endings by hand.
- Script `.txt` files are plain ASCII/ANSI (Windows-1252). Localisation `.yml` files **must** be
  UTF-8 *with BOM*. Keep this when creating files (see 01 doc for details).
- File naming: `Flavour - <Faction>.txt`, `System - <System>.txt`, `Script - <X>.txt`,
  `Mission - <X>.txt` (events/decisions); `Effect - <X>.txt` / `Triggers - <X>.txt`
  (scripted effects/triggers); `Missions - <Tag>.txt` (missions). See 03/04 docs.
- `# Development/` holds dev-only material (assets, PSDs, tools). The game ignores
  unknown top-level folders.
- Localisation: 351 `.yml` files. The 205 root files override vanilla filenames (English plus
  generated FR/DE/SP); the 146 subfolder files are English-only (see 05 §4).

## Project rules (from CLAUDE.md)

- **Never delete** files/folders; move them into `.Archive/` (keep the relative path).
- No git commits or force-pushes. Leave committing to the user.
- Planning/analysis markdown goes in `.Claude/Plans/` (these docs live there).
- Temporary tools: C# projects under `.Claude/Tools/` (not the scratchpad), unless the user asks
  for another language.
- Ask about decisions one at a time, with 2–4 concrete options, one marked recommended, each with a
  short rationale (use the structured-choice tool).

## Workflow when editing

1. Find the system and its files using the 03/04/05 docs, then read the existing code nearby and
   match its style.
2. Confirm every trigger/effect/modifier you use exists: grep `# Development/script_docs/` and, for
   newer keywords, the base game's `common/`/`events/`.
3. Add localisation for every new key: title/desc/options, modifiers, decisions, tooltips. Mirror
   it into the other languages if that system's loc files exist in them (see 05 doc).
4. Run the static validator and fix anything new it reports for the files you touched:
   `dotnet .Claude/Tools/PdxValidator/bin/Release/net10.0/PdxValidator.dll --path "<file name>" --min warn`
   (build first with `dotnet build .Claude/Tools/PdxValidator -c Release`). It catches brace slips,
   missing loc/pictures, undefined events/modifiers, typo'd keys, flag mismatches and missing
   scripted-effect params. Full report: `--out .Claude/Tools/PdxValidator/out/report.md`.
5. **Do not launch the game.** Hand off to the user with concrete checks: which console commands to
   run (`event <id>`, `run <file>.txt`, `debug_mode`), what should happen, and which
   `logs/error.log` lines to look for. If more info is needed, add temporary diagnostics such as
   `log = "[Root.GetName] myfeature: var=[Root.my_var.GetValue]"` (goes to `logs/game.log`) and
   ask the user to send the log back. Remove the diagnostics afterwards.
