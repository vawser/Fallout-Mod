# PdxValidator

A static checker for this EU4 mod that doesn't launch the game. It reads the mod and vanilla
(including DLC zips) and honours `replace_path`. Design: `.Claude/Plans/07_validator_design.md`.

## Run

```powershell
dotnet build .Claude/Tools/PdxValidator -c Release
dotnet .Claude/Tools/PdxValidator/bin/Release/net10.0/PdxValidator.dll --out .Claude/Tools/PdxValidator/out/report.md
```

The mod root is auto-detected by walking up to `descriptor.mod`. A full run takes about 4 s.
The exit code is 1 if any error-severity diagnostic is reported.

Common invocations:

| Goal | Args |
|---|---|
| Full Markdown report | `--out out/report.md` |
| Just the file you edited | `--path "Flavour - Primm" --min warn` |
| Only some checks | `--only parse,event-loc,event-ref` |
| Hide noisy info | `--min warn` |
| Self-test | `--mod testdata/broken_mod --skip tags` (expect 10 errors, 4 warnings; `events/engine_rejected.txt` adds the engine-rejected key and `add` in ai_chance, plus 3 missing loc) |

## Checks

| Id | Sev | Meaning |
|---|---|---|
| `parse` | E | Brace/string syntax errors, plus an unexpected top-level key in an events/decisions file (brace slip) |
| `encoding` | E/W/I | Loc file lacks a BOM/header; malformed or unclosed loc lines; BOM in script files (info) |
| `loc-dup` | W/I | Same English loc key defined twice in the mod; also a mod key that collides with a vanilla file the mod doesn't shadow (fix: `localisation/replace/`) |
| `event-dup` / `event-ns` / `event-ref` | E/W | Duplicate ids, undeclared namespace, reference to an undefined event (effects + on_actions lists) |
| `event-loc` / `event-pic` | E | Missing title/desc/option loc or picture sprite on a non-hidden event |
| `on-action` | E | on_action name the engine doesn't have (never fires) |
| `gfx-texture` | W/I | Mod sprite texture missing (W) or only present with another extension (I); `allwaystransparent` typo |
| `modifier` | E/I | `add_/has_/remove_*_modifier` naming an undefined modifier; added modifier lacks loc (I) |
| `decision-loc` / `mission` | E/W | Decision/mission loc, mission icons, `required_missions` |
| `tags` | E/W/I | country_tags file missing, tag loc/flag missing, unregistered country files (I) |
| `unknown-key` / `unknown-tag` | W | Key in an event/decision/mission/on_action/scripted body that isn't a known engine keyword (vanilla corpus + script_docs), mod scripted name or definition; a three-letter scope that isn't a tag |
| `scripted-param` | W/I | Call missing a required `$PARAM$` (W); extra argument the definition ignores (I) |
| `flag` | W/I | `has_/had_*_flag` never set (`$PARAM$`/`@SCOPE` are wildcards), or set as another kind; suggests near-miss names. `enable_*_logging` debug switches and vanilla-leftover flags are info |
| `variable` | W | Variable read (`check_variable`, `is_variable_equal`) but never written |
| `known-issue` | W | Entry in `known_issues.txt` that is malformed or matches nothing (stale) |

## Accepted issues

`known_issues.txt` (beside this README) lists findings that are accepted by design, one per line:
`check | message substring | reason`. A matching warning or error is reported as info tagged
`[known: reason]`. Add an entry only after the user decides the issue stays; remove it when it is fixed.
Override the path with `--known <file>`.

## Known limits

- `unknown-key` only covers events, decisions, missions, on_actions and scripted effects/triggers.
  It is a whitelist check, so a typo that happens to match some other valid keyword won't be caught.
- No scope-type checking (country vs province trigger) and no simulation of triggers or effects.
- Flags/variables set only by the engine or by history files outside the indexed folders can show up
  as false "never set" results.
- Only English loc is checked for missing keys.
