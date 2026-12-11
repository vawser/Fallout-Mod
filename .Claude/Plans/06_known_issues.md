# 06 — Known Issues Found During the Initial Survey (2026-12-10)

Consolidated from the 03/04/05 docs (each has more detail). Items are marked FIXED, KNOWN (accepted by design) or NOT A BUG as they are resolved.
✔ = spot-checked by hand; others come from the survey's scripted analysis.

## Broken gameplay (content that can never fire / work)

| # | Issue | Where |
|---|---|---|
| 1 ✔ FIXED (moved to `on_four_year_pulse`) | `on_four_year_pulse_5` is not an engine on_action (vanilla only has `on_four_year_pulse` … `_4`), so `shi.18/.19/.20/.22` never fire | `common/on_actions/00_on_actions.txt:1201` |
| 2 ✔ FIXED | Schematic loss can never fire: `steal_schematic` sets `schematic_$schematic$_stolen`, but loss events check `stolen_schematic_<x>` | `common/scripted_effects/Effect - Schematics.txt:97` vs `events/System - Schematic Loss.txt` |
| 3 ✔ FIXED | Typo'd trigger `is_tribal_administration_administration` (the enclosing trigger is unused) | `common/scripted_triggers/Triggers - Pops.txt:76` |
| 4 FIXED (policy setters set `policy_<x>_set`; `law_setup.1` defaults only unset policies; `set_<x>_allowed` now removes the ban; verified in game 2026-12-10: history-set bans apply) | `law_setup.1` condition was never true (allowed/forbidden are complements); `set_<x>_allowed` was tooltip-only | see 04 §9 |
| 5 FIXED (NVG branch calls `set_wastelander_administration`, which keeps `tech_new_vegas`; CHI owns no provinces at start, the other unhandled groups have no countries) | New Vegas (`tech_new_vegas`) never gets a pop administration in `pop_setup.1`, so NVG fails the "humanlike" check (caravan shop, nuclear program). Other tech groups are also unhandled | see 04 §2.1 / §9 |
| 6 NOT A BUG | City ideas need capital development 20+, so small Settlement-reform nations fall through to Settlement ideas (settlement grows into a city) | `common/ideas/` |
| 7 FIXED (files archived to `.Archive/`) | Specialization system is dead: its `speciality_*_modifier` modifiers don't exist and nothing calls it | see 04 §2.15 |
| 8 KNOWN (by design, like the Think Tank; commented in the estate files) | `swarm_reform` countries get no estates | see 04 §9 |
| 9 FIXED (`ncr_group` cultures may now join, alongside `wastelander_group`) | `cannot_join_ncr` blocked every NCR-culture-group country from joining the NCR | see 04 §9 |

| 10 FIXED | Variable `race_id` is read 8× but never set, so those reform conditions are always false (found by PdxValidator) | `common/government_reforms/05 - Reforms - Universal.txt:396` |
| 11 FIXED (dead block commented out) | Modifier `estate_citizens_lighter_taxes_privilege_mod` is used but undefined | `common/scripted_effects/Effect - Estates.txt:168` |
| 12 FIXED (call commented out) | Tutorial references event `tutorial.6`, which doesn't exist (vanilla events are replaced) | `tutorial/chapter4.txt:38` |
| 13 FIXED (all resolved or KNOWN; see below) | 74 flags checked but never set (e.g. `siege_type_4`, `homeland_type_4`, `religious_turmoil`, `legion_turmoil_underway`), and `country_unified_the_ncr` is checked as a global flag but set as a country flag | run `PdxValidator --only flag` |
| 14 FIXED | Four loc values span several lines (unsupported): `fm_slaver_desc`, `desc_pf_bunker`, `fallout_caravan_shop.1.option.argicultural_supplies.1`, `string_start_history_railroad` | run `PdxValidator --only encoding` |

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
- FIXED: `courier_helped_himself`: the last of Legion/NCR/New Vegas to dismiss the Courier in `courier.4` now sets it; Courier Disruption (+5 unrest on the West Coast) lasts 10 years via `had_global_flag` (user decision).
- FIXED: `the_new_think_tank`: the Destroy the Fence decision now uses the Big MT events' Think Tank test (TNK, or a Think Tank government other than FBZ) instead of the never-set flag.
- ARCHIVED: `justice.1` "Enforcing Order" (orphan 2018 stub; nothing set `enforce_stability`) moved to `.Archive/events/`; its loc file to `.Archive/localisation/system/`. `primitive_reforms.1` loc now lives in `localisation/system/fallout_primitive_reforms_l_english.yml`.
- FIXED: `invite_to_trade_league`: the action's debug log was gated on its own name instead of `enable_diplomacy_logging`.
- KNOWN: `allow_tributary_state`: tributaries stay switched off by design (user decision); commented in subject_types and listed in `known_issues.txt`.
- No flag art for LPN and CPY.

For a current, complete list, run the validator (`.Claude/Tools/PdxValidator/README.md`). As of
2026-12-10, after the second fix pass, it reports 0 errors, 2 warnings (flag art only).

## Missing localisation / graphics (player-visible)

- FIXED 2026-12-10 (all event loc errors resolved; nuclear program loc was off by one and has been renumbered). Was: events with missing loc:
  - `fallout_nuclear_program.5` has no loc at all and fires yearly.
  - `fallout_nuclear_program.4` uses option key `…54.option.b`.
  - Also missing: `baja.1/.2`, `lopan.1` (its desc points at `lopan.12.desc`), `justice.1`, `primitive_reforms.1`, `wasteland_treasures.10/.11`, the descs of `legion_flavour.13–16`, `new_vegas.17`, and a few single option keys. (03 doc)
- FIXED 2026-12-10 (repointed to FARMSTEAD / TERMINAL / USA_FLAG). Was: undefined event pictures: `GOODSPRINGS_RANCH`, `MIRROR_OF_DOOM` and `USA_FLAG_RUBBLE` (`_eventPicture`).
- FIXED (sprites commented out): `age_locked.dds` and `age_unlockable.dds` are referenced in `interface/z_fallout_backgrounds.gfx` but don't exist.
- FIXED: `z_fallout_event_pictures.gfx` spelled `allwaystransparent` (should be `alwaystransparent`).
- FIXED: LPN and NWD name/adjective loc (English). Still open: CPY and LPN have no flag art.
- The 146 subfolder loc files (events/decisions/systems/map) are English-only. French/German/Spanish players see raw keys. `localisation/_generate_language_localisation.py` could generate the copies.
- The mission template icon `mission_titan_spirits` is undefined (the template is commented out anyway).

## Data hygiene

- FIXED (both descriptor copies; no in-game change since the mod file already shadowed vanilla's only file): the descriptor had `replace_path="common/centres_of_trade"`, but the folder is `centers_of_trade`, so that line does nothing.
- `descriptor.mod` says `supported_version="1.36.2"`, the game is 1.37.5, and README says 1.35. The non-replaced folders (`defines`, `government_mechanics`, `static_modifiers` copies, etc.) shadow vanilla with 1.36-era copies; `00_static_modifiers.txt` lacks three 1.37 static modifiers. PARTLY FIXED 2026-12-10 (user chose safe additions only): the three 1.37 static modifiers (`may_dynastic_influence_modifier`, `soyurghal_base_modifiers`, `soyurghal_base_overlord_modifiers`) were added from vanilla, and the four `difficulty_*.lua` copies gained the 1.37 `AI_FORT_PER_DEV_RATIO`/`PRESS_THEM_FURTHER` defines (they now match vanilla). KNOWN: the 28 vanilla `government_mechanics` copies (unused; the mod's reforms only use the nine Fallout mechanics), `federation_advancements`, `subject_type_upgrades` and `ancestor_personalities` stay as 1.36-era copies.
- KNOWN (kept as a backlog of future nations, user decision 2026-12-10): 40 files in `common/countries/` have no `country_tags` entry, history or references, so the game never loads them. Register a tag in `common/country_tags/00_countries.txt` and add a history file to bring one in: AKR: Akron, ALT: Altoona, AMA: Amaril, APP: Appleton, ASH: The Ashen, BSL: Beastlords, DAL: Dallas, DEL: Delphia, DOC: Doch, DRH: Dirt Haven, ESC: Escali, GMR: Gammorin's Remnants, HVL: Hovel, IKT: Ikthan, INC: Indiana Chapter, KTC: Kisatchie, MNC: Minnesota Chapter, NKR: Nukaroll, OKL: Oklama, OVB: Overburg, PAM: Pamipa, RDW: Redwood, RMS: Red Mesa, RVM: Reaver Movement, SAD: Sandorians, SIC: Sin City, SKP: Spiked Palm, SLT: Saltlicks, SML: Smoulder, SPF: Springfield, TAB: The Abbey, TCO: The Corpse, TEX: Texak, TIO: Tioga, TRT: Trinity, TSF: Rustfang, TSG: Tsegi, VIG: Vinchenzo Gang, WIC: Withered Claw, YTK: Yellowtuck.
- `gfx/flags` has flags for tags that don't exist (USA, VER, ALA, …). FIXED: `Thumbs.db` and `_temp.psd` moved to `.Archive/gfx/flags/`.
- FIXED (all 17): events logged a different id than their own in the `enable_event_logging` block (e.g. `megaton.3/.4`, `freeside.2–4`, `slavery.1–3`).
- 161 events have both `is_triggered_only = yes` and `mean_time_to_happen`; the MTTH does nothing there.
- The flags `enable_onaction_logging` and `enable_common_logging` are set at startup but never checked.
- Namespaces that don't match their file (e.g. `Flavour - Sierra Madre.txt` uses `wasteland_hazards`); the namespace `tanger_vagrants` is misspelled.
- FIXED: `overseer_for_life` merged into `Government.txt` (republican_tradition -0.25 + global_unrest 1, user decision); the four vanilla `harmonized_*` copies in `00_event_modifiers.txt` are commented out in favour of `Harmony.txt`.
- About 100 library scripted effects/triggers are never used.
- Map:
  - FIXED: `default.map` had `only_used_for_random = { 2056 }`, past the last ID (now commented).
  - FIXED: five sea IDs listed twice in their area (1504, 1739, 1893, 1778, 1847).
  - FIXED: new `caribbean_superregion` (Caribbean + Bermuda, with loc); `big_mt_region` deliberately stays out (sealed by the fence; commented in `map/superregion.txt`). User decision.
  - `common/country_colors` is an empty template.
  - FIXED: renamed to `40 - Shalebridge.txt`.
- Decision colours in `# Development/design.txt` are not used. The only colour in use is `{ 98 101 105 }`.
- NCR and Caesar's Legion mission files are fully commented out.
- Custom government mechanics require the Cradle of Civilization DLC.

## Tooling hazards

- `# Development/scripts/Git/fetch.bat` force-checks out a different repository (dogabeey/WWU). **Don't run it here.**
- Several Python tools hardcode paths from other mods (asoiaf_test, WWU-Old).

## Verified clean

- 759 event definitions, no duplicate ids, no namespace shared between files, and every uncommented event reference resolves.
- No duplicate scripted effect/trigger names. Every tag used in `change_tag`/`tag =` exists.

## Found from the game's own logs (2026-12-10)

- FIXED: `text.log` reported localisation hash collisions. Vanilla 1.37's `winds_of_change_l_english.yml` (which the mod doesn't shadow) defines `GMA`/`GMA_ADJ` (Great Moravia) and `LNS`/`LNS_ADJ` (La Serenissima), clashing with the mod's Gammorin's Army and Lone Star. They now live in `localisation/replace/fallout_vanilla_overrides_l_english.yml`, which loads last. PdxValidator's `loc-dup` check now reports any mod key that collides with an unshadowed vanilla file.
- `error.log` is otherwise free of mod script errors. Remaining entries are engine/UI: 7 textures with "forbidden compression" (`tech_group_strip.dds`, `government_mechanics_bg.dds`, `ncr_authority_ability_1-6.dds`; re-save as DXT3/DXT5), 5 "No font with name" and one GUI object with an empty sprite type.

## Found from the game's own logs (2026-12-11)

- FIXED: `num_of_vassals` is listed in `# Development/script_docs/triggers.txt` but the game rejects it ("Unknown trigger type"). Use `vassal = <int>` or `num_of_subjects = <int>` (both used by vanilla). PdxValidator now reports it (`EngineRejected` in `ScriptChecks.cs`; add any other documented-but-rejected keys there).
- FIXED: `add = N` inside an event option's `ai_chance` modifier is read as an unknown trigger (`fallout_mission_mojave.54`). Use `factor` only. PdxValidator now reports it.
- FIXED (2026-12-11): `text.log` showed the "hash collision" entries. `hsn_rise_of_the_eagle` was in both the mod's copy of `powers_and_ideas_l_*.yml` (inherited from vanilla's own copy) and vanilla's `winds_of_change_l_*.yml`, with the same text. The line was removed from the mod's four language copies. `GMA`, `GMA_ADJ`, `LNS` and `LNS_ADJ` are still logged as duplicates. This is expected: the `replace` copy wins. Silencing them would mean shadowing the whole vanilla `winds_of_change` file, which is not worth the upkeep.
