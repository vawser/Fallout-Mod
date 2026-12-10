# 07 — PdxValidator: static ParadoxScript checker (design)

Goal: catch script bugs **without launching EU4**. Runs over the mod with vanilla (1.37.5) as a
fallback layer, honouring `replace_path`. C# / .NET 10 console app in `.Claude/Tools/PdxValidator/`.

## Layers

1. **Virtual file system** (`GameFileSystem`)
   - Vanilla loose files + DLC zips (`dlc/*/*.zip`, `builtin_dlc/*/*.zip`), then the mod overlay.
   - `replace_path` dirs drop every vanilla file underneath them.
   - A mod file with the same relative path shadows the vanilla one.
   - Each file is tagged with its origin (Vanilla / Dlc / Mod). Only mod files are validated; vanilla is
     used for lookups and to build the "known keyword" corpus.
2. **Parser** (`Lexer`, `Parser`, `Node`)
   - Handles Clausewitz syntax: `key op value`, blocks, bare list items, quoted strings, `#` comments,
     and operators `= < > <= >= != ==`.
   - Every node keeps file + line. Errors such as a stray `}`, EOF inside a block, or an unterminated
     string become diagnostics, and parsing continues.
   - Decoding: UTF-8 if there's a BOM or the bytes are valid UTF-8, else Windows-1252.
3. **Indexes** (`ModDatabase`)
   - Localisation: per language; key → (file, line).
   - Sprites: `*.gfx` sprite names → texture file.
   - Events: id → definition.
   - Scripted effects/triggers: name → parameter set (`$X$`, `[[X]`, `[[!X]`).
   - Modifiers: event, static, triggered and province-triggered.
   - Country tags, flags, variables, and engine on_action names (keys of vanilla `00_on_actions.txt`).
   - Known keywords: `script_docs` plus every key used in vanilla script bodies, minus vanilla
     scripted effect/trigger names (vanilla `scripted_*` is replaced by the mod).

## Checks (v1)

| Id | Severity | What |
|---|---|---|
| `parse` | Error | Brace / string / syntax errors; unexpected top-level keys in events/decisions/missions (usually a brace slip) |
| `encoding` | Error/Warn | `.yml` without UTF-8 BOM or without an `l_<lang>:` header; malformed loc lines |
| `loc-dup` | Warn | Same loc key defined twice in mod files (same language) |
| `event-dup` | Error | Duplicate event id |
| `event-ref` | Error | `country_event/province_event = { id = X }` or an on_action list naming an undefined event |
| `event-ns` | Warn | Event id namespace not declared in its file |
| `event-loc` | Error | Missing English loc for title/desc/option name of a non-hidden event |
| `event-pic` | Error | `picture =` sprite not defined in any `.gfx` |
| `gfx-texture` | Warn | Mod sprite whose texture file exists nowhere (mod, vanilla, DLC zips) |
| `on-action` | Error | Mod on_action name the engine doesn't have |
| `scripted-param` | Warn | Scripted effect/trigger call passes a parameter the definition never uses |
| `unknown-key` | Warn | Key in a trigger/effect context not found in any known keyword/scripted name/tag/scope |
| `unknown-tag` | Warn | Three-letter uppercase scope that isn't a defined tag |
| `flag` | Warn | Flag checked (`has_*_flag`, `had_*_flag`) but never set anywhere (params/`@` become wildcards) |
| `variable` | Info | Variable read but never written |
| `modifier` | Error | `add_*_modifier`/`has_*_modifier` naming an undefined modifier |
| `decision-loc` | Error | Decision missing `<name>_title` / `<name>_desc` |
| `mission-icon` | Warn | Mission icon `GFX_<icon>` sprite undefined |
| `tags` | Warn | country_tags entry pointing at a missing file; countries file not registered; tag missing name loc |

## CLI

```
dotnet run --project .Claude/Tools/PdxValidator -c Release -- [--mod <dir>] [--game <dir>]
    [--only check1,check2] [--skip ...] [--min warn|error|info] [--out report.md] [--path <substring>]
```

Defaults: mod = the repo root, found by walking up from the tool, or the CWD; game = `F:\SteamLibrary\...`.
Writes a Markdown report grouped by check, with file:line, and prints a summary table.
Exit code 1 if any error-severity diagnostic.

## Non-goals (v1)

No trigger/effect simulation, and no scope-type checking (country vs province). Those would be a
later "simulator" phase if wanted.
