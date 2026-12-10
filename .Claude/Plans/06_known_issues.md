# 06 — Known Issues Found During the Initial Survey (2026-12-10)

Consolidated from the 03/04/05 docs (each has more detail). Nothing here has been fixed yet.
✔ = spot-checked by hand; others come from the survey's scripted analysis.

## Broken gameplay (content that can never fire / work)

| # | Issue | Where |
|---|---|---|
| 1 ✔ FIXED (moved to `on_four_year_pulse`) | `on_four_year_pulse_5` is not an engine on_action (vanilla only has `on_four_year_pulse` … `_4`), so `shi.18/.19/.20/.22` never fire | `common/on_actions/00_on_actions.txt:1201` |
| 2 ✔ | Schematic loss can never fire: `steal_schematic` sets `schematic_$schematic$_stolen`, but loss events check `stolen_schematic_<x>` | `common/scripted_effects/Effect - Schematics.txt:97` vs `events/System - Schematic Loss.txt` |
| 3 ✔ | Typo'd trigger `is_tribal_administration_administration` (the enclosing trigger is unused) | `common/scripted_triggers/Triggers - Pops.txt:76` |
| 4 | `law_setup.1` condition is never true (allowed/forbidden checks are complements); `set_<x>_allowed` is tooltip-only | see 04 §9 |
| 5 | New Vegas (`tech_new_vegas`) never gets a pop administration in `pop_setup.1`, so NVG fails the "humanlike" check (caravan shop, nuclear program). Other tech groups are also unhandled | see 04 §2.1 / §9 |
| 6 | `NI Group - City.txt` loads before and also matches `settlement_reform`, so the Settlement national ideas never apply | `common/ideas/` |
| 7 FIXED (files archived to `.Archive/`) | Specialization system is dead: its `speciality_*_modifier` modifiers don't exist and nothing calls it | see 04 §2.15 |
| 8 | `swarm_reform` countries get no estates | see 04 §9 |
| 9 | `cannot_join_ncr` blocks every NCR-culture-group country from joining the NCR (may be unintended) | see 04 §9 |

| 10 | Variable `race_id` is read 8× but never set, so those reform conditions are always false (found by PdxValidator) | `common/government_reforms/05 - Reforms - Universal.txt:396` |
| 11 FIXED (dead block commented out) | Modifier `estate_citizens_lighter_taxes_privilege_mod` is used but undefined | `common/scripted_effects/Effect - Estates.txt:168` |
| 12 FIXED (call commented out) | Tutorial references event `tutorial.6`, which doesn't exist (vanilla events are replaced) | `tutorial/chapter4.txt:38` |
| 13 | 74 flags checked but never set (e.g. `siege_type_4`, `homeland_type_4`, `religious_turmoil`, `legion_turmoil_underway`), and `country_unified_the_ncr` is checked as a global flag but set as a country flag | run `PdxValidator --only flag` |
| 14 | Four loc values span several lines (unsupported): `fm_slaver_desc`, `desc_pf_bunker`, `fallout_caravan_shop.1.option.argicultural_supplies.1`, `string_start_history_railroad` | run `PdxValidator --only encoding` |

### Second fix pass (2026-12-10): warnings

Fixed:
- #2 schematic loss: `steal_schematic` now sets `stolen_schematic_$schematic$`.
- #3 the `is_tribal_administration` typo.
- #10 `race_id`: the immigration reforms now use `is_humanlike_administration` (user's choice).
- The NCR unify action checks `global_unified_the_ncr` (the flag the faction event sets).
- `white_glove_removed` → `white_glove_purged`.
- The Howitzer event (`legion_flavour.3`) now sets `the_howitzer` instead of the copy-pasted `alea_iacta_est`, so it no longer repeats.
- `big_mountain.6` sets its `hvy_hex_bld` guard.
- Four broken loc strings closed.
- `allwaystransparent` → `alwaystransparent` (×150, matching vanilla).
- The unused age sprites with missing textures are commented out.
- LPN/NWD name loc added (English only; the FR/DE/SP root copies are already stale).

Still open (need design or art; the validator reports these 10 warnings):
- FIXED: `legion_turmoil_underway` is now set by "Death of Caesar" (legion_flavour.36) and cleared by the new `legion_turmoil.2` "The Legion Reunited" (legitimacy 50+ or a pretender takes power, via `legion_pretender_took_power`).
- FIXED: `homeland_type_4`: the Slander homeland doctrine set `homeland_type_3`, so it showed as Sabotage and could never appear selected. It now sets `homeland_type_4`.
- KNOWN: `siege_type_4`: Coup de Grace stays disabled by design (user decision). Marked dormant in script and listed in the validator's `known_issues.txt`.
- `courier_helped_himself`: the Courier yes-man route is commented out.
- `the_new_think_tank`: the Big MT decision's alternative condition is never set.
- ARCHIVED: `justice.1` "Enforcing Order" (orphan 2018 stub; nothing set `enforce_stability`) moved to `.Archive/events/`; its loc file to `.Archive/localisation/system/`. `primitive_reforms.1` loc now lives in `localisation/system/fallout_primitive_reforms_l_english.yml`.
- `invite_to_trade_league`, `allow_tributary_state`: leftovers in copied vanilla files.
- No flag art for LPN and CPY.

For a current, complete list, run the validator (`.Claude/Tools/PdxValidator/README.md`). As of
2026-12-10, after the second fix pass, it reports 0 errors, 6 warnings.

## Missing localisation / graphics (player-visible)

- FIXED 2026-12-10 (all event loc errors resolved; nuclear program loc was off by one and has been renumbered). Was: events with missing loc:
  - `fallout_nuclear_program.5` has no loc at all and fires yearly.
  - `fallout_nuclear_program.4` uses option key `…54.option.b`.
  - Also missing: `baja.1/.2`, `lopan.1` (its desc points at `lopan.12.desc`), `justice.1`, `primitive_reforms.1`, `wasteland_treasures.10/.11`, the descs of `legion_flavour.13–16`, `new_vegas.17`, and a few single option keys. (03 doc)
- FIXED 2026-12-10 (repointed to FARMSTEAD / TERMINAL / USA_FLAG). Was: undefined event pictures: `GOODSPRINGS_RANCH`, `MIRROR_OF_DOOM` and `USA_FLAG_RUBBLE` (`_eventPicture`).
- `age_locked.dds` and `age_unlockable.dds` are referenced in `interface/z_fallout_backgrounds.gfx` but don't exist.
- `z_fallout_event_pictures.gfx` spells `allwaystransparent` (should be `alwaystransparent`).
- Tags LPN (Lo Pan) and NWD (Nuka-World) have no name/adjective loc. CPY and LPN have no flag.
- The 146 subfolder loc files (events/decisions/systems/map) are English-only. French/German/Spanish players see raw keys. `localisation/_generate_language_localisation.py` could generate the copies.
- The mission template icon `mission_titan_spirits` is undefined (the template is commented out anyway).

## Data hygiene

- The descriptor has `replace_path="common/centres_of_trade"`, but the folder is `centers_of_trade`, so that line does nothing.
- `descriptor.mod` says `supported_version="1.36.2"`, the game is 1.37.5, and README says 1.35. The non-replaced folders (`defines`, `government_mechanics`, `static_modifiers` copies, etc.) shadow vanilla with 1.36-era copies; `00_static_modifiers.txt` lacks three 1.37 static modifiers.
- 40 files in `common/countries/` aren't registered in `country_tags` (AKR, BSL, DAL, INC, SIC, TEX, …).
- `gfx/flags` has flags for tags that don't exist (USA, VER, ALA, …), plus `Thumbs.db` and `_temp.psd`.
- About 17 events log a different id than their own in the `enable_event_logging` block (e.g. `megaton.3/.4`, `freeside.2–4`, `slavery.1–3`).
- 161 events have both `is_triggered_only = yes` and `mean_time_to_happen`; the MTTH does nothing there.
- The flags `enable_onaction_logging` and `enable_common_logging` are set at startup but never checked.
- Namespaces that don't match their file (e.g. `Flavour - Sierra Madre.txt` uses `wasteland_hazards`); the namespace `tanger_vagrants` is misspelled.
- `overseer_for_life` and four `harmonized_*` modifiers are defined twice.
- About 100 library scripted effects/triggers are never used.
- Map:
  - `default.map` has `only_used_for_random = { 2056 }`, which is past the last ID.
  - Five sea IDs are listed twice in their area.
  - The `big_mt`, `bermuda` and `caribbean` regions belong to no superregion.
  - `common/country_colors` is an empty template.
  - `history/provinces/40 -Shalebridge.txt` is missing a space in its name.
- Decision colours in `# Development/design.txt` are not used. The only colour in use is `{ 98 101 105 }`.
- NCR and Caesar's Legion mission files are fully commented out.
- Custom government mechanics require the Cradle of Civilization DLC.

## Tooling hazards

- `# Development/scripts/Git/fetch.bat` force-checks out a different repository (dogabeey/WWU). **Don't run it here.**
- Several Python tools hardcode paths from other mods (asoiaf_test, WWU-Old).

## Verified clean

- 759 event definitions, no duplicate ids, no namespace shared between files, and every uncommented event reference resolves.
- No duplicate scripted effect/trigger names. Every tag used in `change_tag`/`tag =` exists.
