# 03 - Events, Decisions, Missions: House Conventions (Fallout: Wild Wasteland)

Read this before adding or editing anything in `events/`, `decisions/`, `missions/`,
`common/on_actions/`, or the matching localisation. Everything here was gathered from the
mod as it stands (EU4 1.36.2, `descriptor.mod` `supported_version="1.36.2"`).
All paths are relative to the mod root unless stated otherwise.

---

## 0. Load-order facts that matter

- `descriptor.mod` has `replace_path` for **`events`, `decisions`, `missions`, `common/on_actions`**
  (and almost every `common/*` folder). Vanilla events/decisions/missions/on_actions **do not load**.
  Anything you need from vanilla must be copied in (e.g. `System - Overextension.txt` is a vanilla
  copy that still uses vanilla loc keys `title = "EVTNAME748"`).
- `interface/` and `localisation/` are **not** replaced: vanilla sprites (e.g.
  `ASSASSINATION_eventPicture` from vanilla `interface/eventpictures.gfx`) and vanilla loc keys
  still resolve. The mod also ships copies of vanilla loc files at `localisation/*.yml` top level.
- Working tree files are CRLF; Git stores LF (`.gitattributes: * text=auto`). Do not convert line
  endings by hand (project `CLAUDE.md`).
- There is a single on_actions file: `common/on_actions/00_on_actions.txt` (2097 lines, full
  replacement of vanilla's - every hook you need must be in it).
- Project rule: we never launch the game ourselves. Testing = steps the user runs + `log = "..."`
  diagnostics they send back (see section 9).

---

## 1. File naming and organisation

### 1.1 `events/` (108 files)
Filenames are `<Prefix> - <Topic>.txt`, Title Case, spaces, apostrophes allowed
(`Flavour - Caesar's Legion.txt`). One namespace per file (no exceptions found).

| Prefix | Count | Purpose | Examples |
|---|---|---|---|
| `Flavour - ` | 47 | Tag/region/faction story & random flavour | `Flavour - New Vegas.txt`, `Flavour - Wasteland Hazards.txt` |
| `System - ` | 51 | Game-mechanic systems, menus, pulses | `System - Caravans - Core.txt`, `System - Color Picker.txt` |
| `Script - ` | 5 | Infrastructure: startup, processor, cults setup, debug | `Script - Startup.txt`, `Script - Processor.txt` |
| `Mission - ` | 2 | Events fired by mission trees | `Mission - Enclave.txt`, `Mission - NCR.txt` |
| `_Debug.txt` | 1 | Scratch debug (`fm_debug`) | |

Sub-systems use a second ` - ` level: `System - Caravans - Core.txt` / `System - Caravans - Shop.txt`,
`System - Government - Election.txt` / `- Succession.txt`.

**Where does new content go?**
- New event for an existing tag/faction -> append to that tag's `Flavour - X.txt` using its existing
  namespace, next free id (table in section 2.1).
- New tag/region with no file -> new `Flavour - <Name>.txt`, new short snake_case namespace
  (flavour files mostly use a bare name: `megaton`, `freeside`, `zion`).
- New mechanic -> `System - <Name>.txt`, namespace `fallout_<snake_name>` (newer system files all
  use the `fallout_` prefix: `fallout_doctrine`, `fallout_bunker_system`, `fallout_status_report`).
- Mission-tree events -> `Mission - <Tag>.txt`, namespace `fallout_mission_<tag>`.
- Startup/global plumbing -> `Script - ...` only if it is genuinely infrastructure.

### 1.2 `decisions/` (28 files)
Same scheme: `Flavour - <Faction>.txt` (17) and `System - <Mechanic>.txt` (11). Every file wraps
in a single `country_decisions = { ... }` (no `province_decisions` anywhere).
`Flavour - Deathclaw.txt` is an empty shell. Tag-forming decisions live in
`System - Regional Tags.txt` (52 regional) and `System - Formable Tags.txt` (8 formables).

### 1.3 `missions/` (7 files)
`Missions - <Tag>[ - <Branch>].txt` (note plural "Missions", unlike events' "Mission"):
`Missions - Generic.txt`, `Missions - Enclave - Core.txt`, `- Purist.txt`, `- Reformist.txt`,
`Missions - NCR.txt`, `Missions - Caesar's Legion.txt`, plus `_Mission Template.txt` (all commented).

### 1.4 Supporting files you will usually touch
| What | Where |
|---|---|
| Event modifiers | `common/event_modifiers/<Topic>.txt` (e.g. `Map.txt`, `Mission - Enclave.txt`, `New Vegas.txt`) |
| Modifier loc (`name:` + `desc_name:`) | `localisation/common/event_modifiers/fallout_event_modifiers_l_english.yml` |
| Scripted effects | `common/scripted_effects/Effect - <Topic>.txt` |
| Event pictures | `interface/z_fallout_event_pictures.gfx` + `gfx/event_pictures/<NAME>.dds` |
| Mission icons | `interface/z_fallout_missions.gfx` + `gfx/interface/missions/icons/<name>.dds` |
| Generic tooltips | `localisation/system/fallout_tooltips_l_english.yml` |

---

## 2. Event conventions

### 2.1 Namespace table (gathered by awk over top-level `country_event`/`province_event` blocks)

Columns: **defs** = number of event definitions; **max def** = highest id actually defined;
**max seen** = highest `<ns>.N` appearing anywhere in the file (includes commented-out events,
calls, and stray log strings) - **use max(max def, max seen)+1 for a new id** so you don't
collide with commented-out work. **C/P** = country/province event count. **Loc** = file under
`localisation/` holding `<ns>.N.*` keys (`-` = none found).

Totals: 759 events (666 country / 93 province), 108 namespaces, **no duplicate event ids**,
no namespace used in two files. Every id referenced from on_actions/decisions/missions/events
(uncommented) is defined.

| File | Namespace | defs | max def | max seen | C/P | Loc file |
|---|---|---|---|---|---|---|
| `Flavour - Baja.txt` | `baja` | 2 | 2 | 2 | 2/0 | - (MISSING) |
| `Flavour - Big MT.txt` | `big_mountain` | 8 | 8 | 8 | 8/0 | events/fallout_event_big_mt_l_english.yml |
| `Flavour - Brotherhood of Steel (East).txt` | `brotherhood_of_steel_east` | 2 | 2 | 2 | 2/0 | events/fallout_event_brotherhood_of_steel_l_english.yml |
| `Flavour - Brotherhood of Steel (West).txt` | `brotherhood_of_steel_west` | 1 | 1 | 1 | 1/0 | events/fallout_event_brotherhood_of_steel_l_english.yml |
| `Flavour - Brotherhood of Steel.txt` | `brotherhood_of_steel` | 5 | 5 | 5 | 5/0 | events/fallout_event_brotherhood_of_steel_l_english.yml |
| `Flavour - Caesar's Legion.txt` | `legion_flavour` | 36 | 36 | 36 | 36/0 | events/fallout_event_legion_l_english.yml |
| `Flavour - Caliente.txt` | `caliente` | 1 | 1 | 1 | 1/0 | events/fallout_event_caliente_l_english.yml |
| `Flavour - Capital Wasteland.txt` | `capital_wasteland` | 14 | 15 | 15 | 14/0 | events/fallout_event_capital_wasteland_l_english.yml |
| `Flavour - Chinese Incursion.txt` | `chinese_incursion` | 2 | 2 | 2 | 2/0 | events/fallout_event_chinese_incursion_l_english.yml |
| `Flavour - Chinese Remnant.txt` | `chinese_remnant` | 2 | 2 | 2 | 2/0 | events/fallout_event_chinese_remnants_l_english.yml |
| `Flavour - Colonial Pulse.txt` | `colonial_pulse` | 6 | 6 | 6 | 0/6 | events/fallout_event_colonial_l_english.yml |
| `Flavour - Enclave.txt` | `enclave` | 5 | 5 | 5 | 5/0 | events/fallout_event_enclave_l_english.yml |
| `Flavour - Fiends.txt` | `fiends` | 1 | 1 | 1 | 1/0 | events/fallout_event_fiends_l_english.yml |
| `Flavour - Freeside.txt` | `freeside` | 4 | 4 | 12 | 4/0 | events/fallout_event_freeside_l_english.yml |
| `Flavour - Goodsprings.txt` | `goodsprings` | 2 | 5 | 5 | 2/0 | events/fallout_event_goodsprings_l_english.yml (has `goodsprings.0`) |
| `Flavour - Great Khans.txt` | `great_khans` | 8 | 8 | 8 | 8/0 | events/fallout_event_great_khans_l_english.yml |
| `Flavour - Implants.txt` | `fallout_implants` | 1 | 1 | 1 | 1/0 | events/fallout_event_implants_l_english.yml |
| `Flavour - Jacobstown.txt` | `jacobstown` | 1 | 1 | 1 | 1/0 | events/fallout_event_jacobstown_l_english.yml |
| `Flavour - Legitimacy.txt` | `fallout_legitimacy` | 2 | 2 | 2 | 2/0 | events/fallout_event_legitimacy_l_english.yml |
| `Flavour - Lo Pan.txt` | `lopan` | 1 | 1 | 12 | 1/0 | - (MISSING) |
| `Flavour - Los Angeles.txt` | `los_angeles` | 1 | 1 | 13 | 1/0 | events/fallout_event_los_angeles_l_english.yml |
| `Flavour - Megaton.txt` | `megaton` | 4 | 4 | 4 | 4/0 | events/fallout_event_megaton_l_english.yml |
| `Flavour - New California Republic.txt` | `ncr` | 2 | 5 | 5 | 2/0 | events/fallout_event_ncr_l_english.yml |
| `Flavour - New Reno.txt` | `new_reno` | 15 | 17 | 17 | 15/0 | events/fallout_event_new_reno_l_english.yml |
| `Flavour - New Vegas.txt` | `new_vegas` | 21 | 30 | 31 | 21/0 | events/fallout_event_new_vegas_l_english.yml |
| `Flavour - Pops.txt` | `pop_flavour` | 2 | 2 | 209* | 2/0 | system/pop_system/fallout_pop_system_l_english.yml |
| `Flavour - Primm.txt` | `primm` | 1 | 1 | 1 | 1/0 | events/fallout_event_primm_l_english.yml |
| `Flavour - Shi.txt` | `shi` | 17 | 22 | 22 | 17/0 | events/fallout_event_shi_l_english.yml |
| `Flavour - Sierra Madre.txt` | `wasteland_hazards` | 1 | 1 | 1 | 1/0 | events/fallout_event_wasteland_hazards_l_english.yml |
| `Flavour - Skynet.txt` | `skynet` | 2 | 2 | 2 | 2/0 | events/fallout_event_skynet_l_english.yml |
| `Flavour - Slavery.txt` | `slavery` | 3 | 3 | 4 | 3/0 | events/fallout_event_slavery_l_english.yml |
| `Flavour - Sloan.txt` | `sloan` | 3 | 3 | 3 | 3/0 | events/fallout_event_sloan_l_english.yml |
| `Flavour - Subjects.txt` | `subject_nations` | 1 | 1 | 1 | 1/0 | events/fallout_event_subjects_l_english.yml |
| `Flavour - Tanker Vagrants.txt` | `tanger_vagrants` (sic) | 1 | 1 | 1 | 1/0 | events/fallout_event_tanker_vagrants_l_english.yml |
| `Flavour - Temple Of The Union.txt` | `temple_ot_union` | 8 | 8 | 8 | 8/0 | events/fallout_event_temple_of_the_union_l_english.yml |
| `Flavour - The Courier.txt` | `courier` | 4 | 4 | 4 | 4/0 | events/fallout_event_courier_l_english.yml |
| `Flavour - The Den.txt` | `the_den` | 1 | 1 | 1 | 1/0 | events/fallout_event_den_l_english.yml |
| `Flavour - The Pitt.txt` | `the_pitt` | 1 | 1 | 1 | 1/0 | events/fallout_event_pitt_l_english.yml |
| `Flavour - Tribal.txt` | `tribal_flavour` | 24 | 24 | 24 | 24/0 | events/fallout_event_tribal_l_english.yml |
| `Flavour - Underworld.txt` | `underworld` | 1 | 1 | 1 | 1/0 | events/fallout_event_underworld_l_english.yml |
| `Flavour - Vault Discoveries.txt` | `wasteland_discoveries` | 15 | 15 | 15 | 0/15 | events/fallout_event_wasteland_discoveries_l_english.yml |
| `Flavour - Wasteland Discoveries.txt` | `province_discoveries` | 13 | 13 | 13 | 0/13 | events/fallout_event_province_discoveries_l_english.yml |
| `Flavour - Wasteland Hazards.txt` | `province_conflicts` | 12 | 12 | 12 | 0/12 | events/fallout_event_province_conflicts_l_english.yml |
| `Flavour - Wasteland Locations.txt` | `wasteland_treasures` | 10 | 11 | 11 | 10/0 | events/fallout_event_wasteland_treasures_l_english.yml |
| `Flavour - Yakuza.txt` | `yakuza` | 1 | 1 | 1 | 1/0 | events/fallout_event_yakuza_l_english.yml |
| `Flavour - Zetan Assault.txt` | `zetan` | 2 | 2 | 2 | 2/0 | events/fallout_event_zetan_assault_l_english.yml |
| `Flavour - Zion.txt` | `zion` | 14 | 18 | 18 | 14/0 | events/fallout_event_zion_l_english.yml |
| `Mission - Enclave.txt` | `fallout_mission_enclave` | 2 | 2 | 2 | 2/0 | missions/fallout_mission_enclave_l_english.yml |
| `Mission - NCR.txt` | `fallout_mission_ncr` | 1 | 1 | 1 | 1/0 | missions/fallout_mission_ncr_l_english.yml |
| `Script - Cults.txt` | `cults` | 12 | 100 | 100 | 12/0 | events/fallout_event_tribal_cults_l_english.yml |
| `Script - Debug.txt` | `debug` | 7 | 7 | 7 | 7/0 | - (dev only) |
| `Script - Discovery.txt` | `discovery` | 1 | 1 | 1 | 1/0 | - (hidden) |
| `Script - Processor.txt` | `processor` | 2 | 2 | 2 | 2/0 | - (hidden) |
| `Script - Startup.txt` | `startup` | 2 | 2 | 2 | 2/0 | - (hidden) |
| `System - Adherence.txt` | `adherence` | 5 | 5 | 5 | 5/0 | events/fallout_event_brotherhood_adherence_l_english.yml |
| `System - Advisor Select.txt` | `fallout_advisor_select` | 4 | 13 | 13 | 4/0 | common/estates/fallout_advisor_select_l_english.yml |
| `System - Age Bonus.txt` | `fallout_age_bonus` | 13 | 102 | 102 | 13/0 | common/ages/fallout_ages_l_english.yml |
| `System - Assassination.txt` | `fallout_assassination` | 6 | 6 | 6 | 6/0 | common/diplomatic_actions/fallout_diplomatic_actions_l_english.yml |
| `System - Bunker System.txt` | `fallout_bunker_system` | 11 | 110 | 110 | 11/0 | system/bunker_system/fallout_bunker_system_l_english.yml |
| `System - Call to War.txt` | `fallout_call_to_war` | 1 | 1 | 1 | 1/0 | common/diplomatic_actions/fallout_diplomatic_actions_l_english.yml |
| `System - Caravans - Core.txt` | `caravans` | 16 | 23 | 23 | 16/0 | system/caravans/fallout_event_caravans_l_english.yml |
| `System - Caravans - Shop.txt` | `fallout_caravan_shop` | 1 | 1 | 1 | 1/0 | system/caravans/fallout_event_caravans_l_english.yml |
| `System - Color Picker.txt` | `fallout_color_picker` | 22 | 119 | 119 | 22/0 | system/color_picker/fallout_color_picker_l_english.yml |
| `System - Cultural Propaganda.txt` | `fallout_cultural_propaganda` | 2 | 2 | 2 | 2/0 | common/diplomatic_actions/fallout_diplomatic_actions_l_english.yml |
| `System - Disrupt Alliance.txt` | `fallout_disrupt_alliance` | 2 | 2 | 2 | 2/0 | common/diplomatic_actions/fallout_diplomatic_actions_l_english.yml |
| `System - Doctrine.txt` | `fallout_doctrine` | 18 | 100 | 100 | 16/2 | system/doctrines/fallout_doctrines_l_english.yml |
| `System - Estates.txt` | `estate_system` | 7 | 30 | 30 | 7/0 | common/estates/fallout_estate_interactions_l_english.yml |
| `System - Faction System.txt` | `fallout_faction_system` | 5 | 100 | 100 | 5/0 | system/ncr_faction/fallout_ncr_faction_l_english.yml |
| `System - Gambling.txt` | `gambling` | 10 | 15 | 15 | 10/0 | system/national_policy/fallout_national_policies_l_english.yml |
| `System - Government - Election.txt` | `fallout_government_election` | 4 | 11 | 11 | 4/0 | common/government/fallout_government_succession_l_english.yml |
| `System - Government - Succession.txt` | `fallout_government_succession` | 12 | 12 | 12 | 12/0 | common/government/fallout_government_succession_l_english.yml |
| `System - Ideagroups.txt` | `fallout_ideagroups` | 2 | 11 | 11 | 2/0 | common/ideagroups/fallout_ideagroups_l_english.yml |
| `System - Immortality.txt` | `immortality` | 2 | 2 | 2 | 2/0 | - (hidden) |
| `System - Institutions.txt` | `fallout_institutions` | 19 | 21 | 21 | 19/0 | common/institutions/fallout_institutions_l_english.yml |
| `System - Justice.txt` | `justice` | 1 | 1 | 1 | 1/0 | - (MISSING) | (archived 2026-12-10)
| `System - Legion Actions.txt` | `legion_actions` | 2 | 2 | 2 | 2/0 | events/fallout_event_legion_l_english.yml |
| `System - Legion Ruler.txt` | `legion_ruler` | 2 | 2 | 3 | 2/0 | events/fallout_event_legion_l_english.yml |
| `System - Legion Turmoil.txt` | `legion_turmoil` | 1 | 1 | 1 | 1/0 | events/fallout_event_legion_l_english.yml |
| `System - Lost Religions.txt` | `lost_religions` | 13 | 20 | 20 | 13/0 | events/fallout_event_lost_religions_l_english.yml |
| `System - Molecular Relocation.txt` | `fallout_molecular_relocation` | 2 | 2 | 2 | 2/0 | system/molecular_relocation/fallout_molecular_relocation_l_english.yml |
| `System - Narcotics.txt` | `narcotics` | 4 | 10 | 10 | 4/0 | system/national_policy/fallout_national_policies_l_english.yml |
| `System - National Policies Setup.txt` | `law_setup` | 1 | 1 | 1 | 1/0 | - (hidden) |
| `System - Nuclear Program.txt` | `fallout_nuclear_program` | 6 | 10 | 54* | 6/0 | system/nuclear_strike/fallout_nuclear_program_l_english.yml |
| `System - Nuclear Strike.txt` | `fallout_nuclear_strike` | 2 | 2 | 2 | 2/0 | system/nuclear_strike/fallout_nuclear_strike_l_english.yml |
| `System - Overextension.txt` | `overextension` | 9 | 9 | 9 | 9/0 | vanilla keys (`EVTNAME748` ...) |
| `System - Pop Attraction.txt` | `pop_attraction` | 1 | 1 | 1 | 0/1 | system/pop_system/fallout_pop_system_l_english.yml |
| `System - Pop Decimation.txt` | `pop_decimation` | 1 | 1 | 1 | 0/1 | system/pop_system/fallout_pop_system_l_english.yml |
| `System - Pop Expulsion.txt` | `pop_expulsion` | 1 | 1 | 1 | 0/1 | system/pop_system/fallout_pop_system_l_english.yml |
| `System - Pop Influx.txt` | `pop_influx` | 21 | 21 | 21 | 0/21 | system/pop_system/fallout_pop_system_l_english.yml |
| `System - Pop Migration.txt` | `pop_migration` | 21 | 21 | 21 | 0/21 | system/pop_system/fallout_pop_system_l_english.yml |
| `System - Pops.txt` | `pop_setup` | 2 | 2 | 2 | 2/0 | system/pop_system/fallout_pop_system_l_english.yml |
| `System - Primitive Reforms.txt` | `primitive_reforms` | 1 | 1 | 1 | 1/0 | - (MISSING) |
| `System - Prostitution.txt` | `prostitution` | 11 | 11 | 11 | 11/0 | system/national_policy/fallout_national_policies_l_english.yml |
| `System - Religious Propaganda.txt` | `fallout_religious_propaganda` | 2 | 2 | 2 | 2/0 | common/diplomatic_actions/fallout_diplomatic_actions_l_english.yml |
| `System - Ruler.txt` | `fallout_ruler` | 3 | 11 | 11 | 3/0 | events/fallout_event_ruler_l_english.yml |
| `System - Scavenging Report.txt` | `fallout_scavenging_report` | 1 | 1 | 1 | 1/0 | system/scavenging/fallout_scavenging_l_english.yml |
| `System - Scavenging.txt` | `fallout_scavenging` | 20 | 200 | 200 | 20/0 | system/scavenging/fallout_scavenging_l_english.yml |
| `System - Schematic Heist.txt` | `fallout_schematic_heist` | 7 | 8 | 8 | 7/0 | system/scavenging/fallout_schematic_heist_l_english.yml |
| `System - Schematic Loss.txt` | `fallout_schematic_loss` | 53 | 53 | 53 | 53/0 | system/scavenging/fallout_schematic_heist_l_english.yml |
| `System - Schematic Report.txt` | `fallout_schematic_report` | 8 | 8 | 8 | 8/0 | system/scavenging/fallout_scavenging_l_english.yml |
| `System - Schematic.txt` | `fallout_schematic` | 60 | 106 | 106 | 60/0 | system/scavenging/fallout_scavenging_l_english.yml |
| `System - Slave Raid.txt` | `fallout_slave_raid` | 2 | 2 | 2 | 2/0 | common/diplomatic_actions/fallout_diplomatic_actions_l_english.yml |
| `System - Status Report.txt` | `fallout_status_report` | 3 | 11 | 11 | 3/0 | system/status_report/fallout_status_report_l_english.yml |
| `System - Subject Management.txt` | `fallout_subject_management` | 5 | 5 | 5 | 5/0 | system/subject_management/fallout_subject_management_l_english.yml |
| `System - Vaults.txt` | `vault_government` | 11 | 12 | 12 | 11/0 | events/fallout_event_vault_l_english.yml |
| `System - War Assist.txt` | `fallout_war_assist` | 5 | 5 | 5 | 5/0 | system/war_assist/fallout_war_assist_l_english.yml |
| `System - Warlust.txt` | `warlust` | 3 | 3 | 3 | 3/0 | events/fallout_event_tribal_warlust_l_english.yml |
| `_Debug.txt` | `fm_debug` | 1 | 1 | 1 | 1/0 | - (dev only) |

`*` = inflated by a non-event string (e.g. the `fallout_nuclear_program.54.option.b` typo).

**Id numbering habits.** Sequential from 1 (Goodsprings has a `goodsprings.0`). System files
reserve blocks: setup/one-shot events at **.100** (`cults.100`, `fallout_doctrine.100`,
`fallout_bunker_system.100`, `fallout_faction_system.100`), sub-menus at `.10`, `.20`... and
`.100+` in big menus (`fallout_color_picker.119`, `fallout_scavenging.200`). Gaps are normal;
commented-out events keep their ids (`# id = zion.4`, `# id = ncr.1` - don't reuse those).

**Namespace-to-filename mismatches to be aware of** (don't "fix" without updating every ref):
`Flavour - Sierra Madre.txt` -> `wasteland_hazards`; `Flavour - Wasteland Hazards.txt` ->
`province_conflicts`; `Flavour - Wasteland Discoveries.txt` -> `province_discoveries`;
`Flavour - Vault Discoveries.txt` -> `wasteland_discoveries`; `Flavour - Wasteland Locations.txt`
-> `wasteland_treasures`; `Flavour - Caesar's Legion.txt` -> `legion_flavour`.

### 2.2 Canonical event skeleton (house style)

From `events/Flavour - Megaton.txt:52-110` and `events/Flavour - Freeside.txt:1-40`:

```
namespace = megaton

# "Megaton Refugees"                      <- comment with the English title in quotes
country_event = {
	id = megaton.2
	title = megaton.2.title
	desc = megaton.2.desc
    picture = COLLAPSED_HIGHWAY_eventPicture

	trigger = { ... }

	mean_time_to_happen = {
		months = 60
	}

	immediate = {
		set_country_flag = received_refugees
        hidden_effect = {
            if = { limit = { has_global_flag = enable_event_logging } log = "[Root.GetName] - megaton.2" }
        }
	}

	option = {
		name = megaton.2.option.a
		...
		ai_chance = { factor = 80 }
	}
	option = {
		name = megaton.2.option.b
		...
		ai_chance = { factor = 20 }
	}
}
```

Field order is always: `id`, `title`, `desc`, `picture`, (`goto`), then flags
(`is_triggered_only`, `hidden`, `major`, `fire_only_once`), `trigger`, `mean_time_to_happen`,
`immediate`, `option`s, optional `after`.

Stats across 759 events: 589 `is_triggered_only = yes`, 323 have `mean_time_to_happen`
(161 have **both** - the MTTH is inert on triggered-only events; it's a copy-paste habit, e.g.
`Script - Cults.txt` cults.1-12, `Flavour - Freeside.txt` freeside.1 `days = 1`), 41 `hidden = yes`
(top-level), 11 `major = yes`, 78 `fire_only_once`, 150 events with `ai_chance` in options.
720 of 759 events have a comment line directly above; the house form is `# "English Title"`
(or a `#----` banner + `# Title` for system sections).

### 2.3 Logging pattern (`enable_event_logging`)

The one-liner, verbatim (291 occurrences):
```
if = { limit = { has_global_flag = enable_event_logging } log = "[Root.GetName] - <ns>.<N>" }
```
- Placement: inside `immediate = { hidden_effect = { ... } }` (287 events). A few put it in the
  first option (`Script - Processor.txt`, `Script - Startup.txt` - descriptive text like
  `"[Root.GetName] - Processor assigned"`).
- Province events log the owner too: `log = "[Root.Owner.GetName] - [Root.GetName] - province_conflicts.1"`
  (`Flavour - Wasteland Hazards.txt:38`).
- Only 53/108 files have it; almost all `System - *` files and the large Legion/Tribal/Courier
  flavour files do not. New Flavour events should include it.
- The flag is switched on by un-commenting `#set_global_flag = enable_event_logging` in
  `startup.1` (`events/Script - Startup.txt`). Siblings `enable_onaction_logging` and
  `enable_common_logging` are declared there but **nothing checks them** (dead flags).
- Output goes to `Documents/Paradox Interactive/Europa Universalis IV/logs/game.log`.
- Known copy-paste mislabels (log string != event id): `megaton.3/4` log `megaton.1/2`;
  `freeside.2/3/4` log `freeside.10/11/12`; `slavery.1-3` log `.2-.4`; `baja.2`, `skynet.2`,
  `capital_wasteland.4`, `goodsprings.0`, `los_angeles.1`, `immortality.2`, `legion_ruler.1/2`,
  `brotherhood_of_steel_east.2`. Always make the string match the event id.

### 2.4 Localisation keys for events
- `title = <ns>.<N>.title`, `desc = <ns>.<N>.desc`, `name = <ns>.<N>.option.a/b/c...`
  (967 letter options). System menus use numbered or semantic suffixes instead:
  `option.1..N` (495), `option.exit` (35), `option.return` (33),
  `fallout_status_report.1.option.change_national_color`,
  `fallout_caravan_shop.1.option.combat_armor.1` / `.combat_armor.1.invalid`.
- Hidden events still declare title/desc/option keys but have no loc - fine.
- Variant re-use: a second event may point at the first's keys (`startup.2` uses `startup.1.title`).
- Never quote keys (`wasteland_treasures` 5/6/8 use `"wasteland_treasures.8.title"` - works but off-style).

### 2.5 Pictures
- Sprite name = `<UPPER_SNAKE>_eventPicture`, defined in `interface/z_fallout_event_pictures.gfx`
  (138 sprites) pointing at `gfx/event_pictures/<UPPER_SNAKE>.dds` (138 files). Format:
  ```
      spriteType = {
  		name = "NUKE_MUSHROOM_eventPicture"
  		texturefile = "gfx/event_pictures/NUKE_MUSHROOM.dds"
  		allwaystransparent = yes
  	}
  ```
  The gfx file is grouped under `#----- Fallout: New Vegas -----` (from line 21) and
  `#----- Fallout 4 -----` (line 397) banners; add new sprites to the relevant section.
- Most used: `TERMINAL_eventPicture` (79, the default for system menus/reports),
  `SCHEMATIC`/`RED_SCHEMATIC` (scavenging), `FREESIDE`, `LEGION_CROSS`, `WASTELAND_HILLS`,
  `DOC_MITCHELL`, `LEGION_CAMP`. Hidden script events use vanilla `ASSASSINATION_eventPicture`.
- Pictures referenced but **not defined anywhere**: `GOODSPRINGS_RANCH_eventPicture`
  (`colonial_pulse.6`), `MIRROR_OF_DOOM_eventPicture` (`fallout_color_picker.100`),
  `USA_FLAG_RUBBLE_eventPicture` (`fallout_war_assist.5`) - all visible events, will show blank.

### 2.6 Indentation habits
Mixed tabs and 4-space in the same block is normal (events: ~17k tab-led lines vs ~32k
space-led). Pattern: the header lines `id/title/desc` and `option = {` / `name =` are tab-indented
(copied from template), while `picture`, flags and bodies are 4-space. Match the surrounding
event rather than reformatting. Braces: `key = {` on the same line, closing `}` aligned with key;
one-line forms for trivial blocks (`trigger = { always = no }`, `country_event = { id = x.3 days = 7 }`).
Commented-out code is kept in place with `# ` prefixes rather than deleted.

### 2.7 Hidden / script events and common idioms
- **One-shot global setup**: `is_triggered_only` + `hidden` + `trigger = { NOT = { has_global_flag = X } }`
  + `immediate = { set_global_flag = X }` (e.g. `fallout_bunker_system.100`, `caravans.1`,
  `startup.1`). Per-country variant uses a country flag (`startup.2` / `completed_country_startup`).
- **Player-only**: `trigger = { ai = no }` (caravans.1) or `limit = { ai = no }` in on_actions
  (trade price swing in `on_yearly_pulse`).
- **Cooldowns** are hidden country modifiers, not flags:
  `add_country_modifier = { name = status_report_cooldown duration = 3650 hidden = yes }`.
- **Menu events** (`System - Status Report.txt`, `Color Picker`, `Caravans - Shop`, `Scavenging`,
  `Age Bonus`, `Doctrine`): picture `TERMINAL_eventPicture` (or thematic), many options each gated
  by `trigger`, an `.invalid` twin option that shows the cost via `custom_tooltip` when unaffordable,
  `option.return` that re-fires the parent menu and `option.exit`. Re-entry guarded by a flag
  (`in_buy_menu` set in immediate, cleared in every option's `hidden_effect`).
- Chained follow-ups: `country_event = { id = megaton.3 days = 7 }` inside `hidden_effect`.
  `tooltip = { country_event = { id = gambling.1 } }` shows the follow-up without the raw call.
- `after = { swap_non_generic_missions = yes }` after branch-choice events (`fallout_mission_enclave.2`).

---

## 3. System events: Startup, Processor, and the pulse architecture

### 3.1 `on_startup` (`common/on_actions/00_on_actions.txt:2-38`)
Fires for every country at game start. Events listed in `events = { }` all fire (each gated by
its own trigger):
```
startup.1  startup.2  processor.1  discovery.1  law_setup.1  pop_setup.1  cults.100
immortality.1  caravans.1  zion.7  fallout_doctrine.100  fallout_bunker_system.100
goodsprings.0  capital_wasteland.1  skynet.1  fallout_mission_enclave.1
```
- `startup.1` (global, once via `completed_startup`): place to set debug/logging global flags.
- `startup.2` (per country, `completed_country_startup`): calls scripted effects
  `set_default_variables` and `set_scavenging_variables`, then rolls BoS recruitment standard
  (`technology_group = tech_bos`) and gives ENC `purity_standard_extreme`. **Per-country init for
  a new system belongs here** (or in a hidden `<ns>.100` added to the on_startup list).
- Tag-specific start events (e.g. `fallout_mission_enclave.1`, trigger `tag = ENC` +
  `enclave_start_event` flag) are added to the list with a trailing `# comment` naming them.

### 3.2 The Processor (`events/Script - Processor.txt`)
EU4 has no "global tick". The mod designates **one random AI country** as the "processor"
(`set_country_flag = processor`) and writes world-level recurring events as **MTTH events whose
trigger is `has_country_flag = processor`**, so they run once per world, not once per country.
- `processor.1`: on_startup, once (`completed_processor_processor` global flag), picks
  `random_country = { limit = { ai = yes } }`.
- `processor.2`: MTTH `months = 1`, trigger `NOT = { any_country = { has_country_flag = processor } }`
  - re-elects a processor if the old one died/was annexed.
- Current consumers: `System - Caravans - Core.txt` caravans.2..13 (hidden, `months = 3`, move
  each caravan marker province modifier to a neighbouring valid province).
- Use this pattern for any new **global** periodic simulation (world map state, wandering
  markers, global counters). Keep such events `hidden = yes`.

### 3.3 Pulses (country scope, per country)
`on_*_pulse` hooks fire for every country on its own schedule. House usage:

| Hook | Mod content |
|---|---|
| `on_monthly_pulse` (l.889) | `update_faction_modifier` x5 (NCR authority), `events = { fallout_scavenging.100, fallout_schematic_loss.1-53, fallout_doctrine.60-68, fallout_bunker_system.101/.110 }` |
| `on_yearly_pulse` (l.997) | `randomise_goods_price` (player only), ZET `aliens` opinion; two `random_events`: scavenging .10-.18; bunker .10-.16/.102 with `1000 = 0` |
| `on_yearly_pulse_2/3` | `fallout_ruler.1` (1%), `.10/.11` (1% each) |
| `on_yearly_pulse_4` | nuclear program .1-.5 (100 each) + `.10` (500) |
| `on_bi_yearly_pulse` / `_3` / `_4` | `estate_system.1` (25%); institutions .1-.7 (~5%); warlust .1-.3 (~2.4%) |
| `on_thri_yearly_pulse` | `legion_turmoil.1` (50%) |
| `on_four_year_pulse_2/3/4` | new_vegas .1-.4; subject_nations.1 + fallout_implants.1; legitimacy + brotherhood_of_steel .1-.5 |
| `on_four_year_pulse_5` | shi.18/19/20/22 - **see bug note below** |
| `on_five_year_pulse` .. `_4` | legion_ruler .1/.2 (events), tribal_flavour random; adherence; pop_influx via `random_list` of `province_event`s; pop attraction/expulsion/decimation `random_list` + pop_flavour |
| `on_colonial_pulse` / `on_siberian_pulse` | colonial_pulse .1-.6 + wasteland_discoveries .1-.15 (10 each, `2000 = 0`) |
| `on_overextension_pulse` | overextension .1-.9 |
| others | `on_battle_won_country` slavery; `on_battle_lost_country` cults; `on_monarch_death` / `on_new_term_election` / `on_death_election` government succession/election; `on_country_creation` pop_setup |

Rules of thumb used throughout:
- `events = { }` = every listed event is tried (gate with `trigger`). Used for state-check
  events that must fire whenever conditions hold (schematic loss after theft, doctrine checks).
- `random_events = { }` = one is picked by weight; always pad with a `N = 0` "nothing" entry and
  write the resulting chance in a trailing comment (`# 10% any event will be picked per pulse`).
  Weight 10 per flavour event is the norm.
- Province events from a country pulse: `random_owned_province = { province_event = { id = x } }`
  or a `random_list` of those (`on_five_year_pulse_3`).
- Pulse events are `is_triggered_only = yes`; MTTH-driven flavour events (e.g. `megaton.2`,
  `province_conflicts.*` with `is_mtth_scaled_to_size = 1`, `months = 2000`) are **not** listed
  in on_actions.
- Use the numbered `_2`..`_4` variants to spread load; each hook has one theme.

**Bug: `on_four_year_pulse_5` is not a real hook.** It is the only on_action in the mod that is
absent from vanilla's `common/on_actions/00_on_actions.txt` and its name does not occur in
`eu4.exe` (vanilla has `on_four_year_pulse`..`_4`, `on_five_year_pulse`..`_4`, `on_yearly_pulse`..`_5`,
`on_bi_yearly_pulse`..`_5`, `on_thri_yearly_pulse`..`_4`). `shi.18/19/20/22` are
`is_triggered_only` and referenced nowhere else, so they **never fire**. Empty unused hooks
(`on_yearly_pulse_5`, `on_bi_yearly_pulse_2/5`, `on_thri_yearly_pulse_2..4`, `on_four_year_pulse`)
are free slots for new content.

---

## 4. Decision conventions

### 4.1 Structure
```
country_decisions = {
    <snake_case_name> = {
        major = yes                      # only for tag/name changes & big one-offs
        color = { 98 101 105 }           # only for persistent "menu" decisions
		potential = { ... }
		allow = { ... }
        provinces_to_highlight = { ... } # optional, used by tag-forming
		effect = { ... }
		ai_will_do = { factor = N  modifier = { factor = 0 ... } }
    }
}
```
146 decisions; nearly all have `potential` + `ai_will_do` (exceptions: the 8 in Formable Tags have no `ai_will_do`, and one each in BoS and NCR files).
No `ai_importance`, no `province_decisions`. Section banners `#------------------------` and a
`# Readable Name` comment above each decision are common (`System - National Policies.txt`,
`System - Religion.txt`). Large blocks of disabled decisions are left commented (`# construct_assault_securitrons`
in `Flavour - New Vegas.txt`).

### 4.2 Colours (`# Development/design.txt` vs reality)
`design.txt` specifies: persistent/menu decisions `color = { 148 67 55 }`, faction rosters
`{ 176 151 70 }`, special decisions `{ 156 158 33 }`, tag/name change decisions `major = yes`.
**In practice none of those three RGB values is used.** The only colour in decisions is
`{ 98 101 105 }` (grey) on the two menu decisions: `view_status_report`
(`decisions/System - Status Report.txt`) and `check_caravan_inventory` (`decisions/System - Caravans.txt`).
`major = yes` is used as documented: all 52 regional tags, Formable Tags, plus BoS/Legion/New Reno/
New Vegas big one-offs. For new content follow design.txt for new categories but match `{ 98 101 105 }`
if you add another always-visible menu next to the existing two; flag the discrepancy to the user.

### 4.3 Menu-style persistent decisions
`view_status_report`: `potential = { always = yes }`, `allow = { always = yes }`, effect =
`custom_tooltip = STATUS_REPORT_TT` + `hidden_effect = { country_event = { id = fallout_status_report.1 } add_country_modifier = { name = status_report_cooldown duration = 3650 hidden = yes } }`.
The decision never disappears; the event is the actual UI (hub that opens color picker, ruler
investment, etc.). `check_caravan_inventory` hides itself while `in_buy_menu` is set, gates on
`caravan_cooldown` and a caravan marker in the capital region, effect = `country_event = { id = fallout_caravan_shop.1 }`,
`ai_will_do = { factor = 0 }`.

### 4.4 Typical allow costs / gates (counted across all decision `allow` blocks)
- `years_of_income = 1` (105x - the default, paired with `add_years_of_income = -1` in effect;
  Regional Tags use scripted `apply_regional_tag_cost = yes`), `stability = 1` (28x).
- Cheap repeatables: `years_of_income = 0.25` + `stability = 1` + `NOT = { has_country_modifier = <x>_cooldown }`
  (casino night, brothel). Cooldown modifier `duration = 3650 hidden = yes` is the norm.
- Power costs in 25/50/100/150/200/250 steps (`mil_power = 100` for `salvage_securitron_parts`).
- Big projects: `years_of_income = 2..5`, `owns_core_province = <id>`.
- `potential` very often uses scripted triggers `is_humanlike_administration = yes`,
  `is_unswitchable_nation`, `is_unique_nation`, and `NOT = { exists = <TAG> }`.

### 4.5 AI weights
`ai_will_do = { factor = 1 }` with `modifier = { factor = 0 ... }` vetoes (blank line between
`factor` and the condition). `factor = 0` for player-flavour/menu decisions and religion
switches. Regional tags: `factor = 1`, veto `NOT = { technology_group = tech_wastelander }`.

### 4.6 Decision loc
`<decision>_title` / `<decision>_desc` in `localisation/decisions/fallout_decision_<faction>_l_english.yml`
(or the system folder for system decisions, e.g. National Policies -> `system/national_policy/`,
tag-forming -> `fallout_decision_country_switch_l_english.yml`, AutoDoc -> `fallout_decisions_l_english.yml`).
All 146 decisions currently have both keys. Typo to avoid copying:
`construct_assault_securitrons_title_desc` in `fallout_decision_new_vegas_l_english.yml`.

---

## 5. Mission conventions

### 5.1 Template (`missions/_Mission Template.txt`, all commented)
Five series `fallout_<TEMPLATE>_column_1..5` with `slot = 1..5`, `generic = no`, `ai = yes`,
`potential = { tag = TAG }`, `has_country_shield = yes`, each containing one mission:
```
	fallout_mission = {            # rename to <TAG>_<verb_phrase>
		icon = mission_titan_spirits    # placeholder: not defined in mod gfx, replace it
        position = 1
		required_missions = { }
		trigger = { }
		provinces_to_highlight = { NOT = { owned_by = ROOT } }
		effect = { }
	}
```
File header banner: `#----- / # Name / #-----`.

### 5.2 Existing trees
| File | Series | Gate |
|---|---|---|
| `Missions - Generic.txt` | `fallout_administrative_missions` (slot 1), `fallout_diplomatic_missions` (2), `fallout_military_missions` (3, `ai = no`) | `generic = yes`, `potential = { NOT = { has_unique_mission_tree = yes } }`; missions `fallout_*` |
| `Missions - Enclave - Core.txt` | `fallout_enclave_core_column_1..5` | `tag = ENC` + NOT `mission_purist_ideology` + NOT `mission_reformist_ideology` |
| `Missions - Enclave - Purist.txt` | `fallout_enclave_purist_column_1..5` | `tag = ENC` + `has_country_modifier = mission_purist_ideology` |
| `Missions - Enclave - Reformist.txt` | `fallout_enclave_reformist_column_1..5` (empty columns) | `tag = ENC` + `mission_reformist_ideology` |
| `Missions - NCR.txt`, `Missions - Caesar's Legion.txt` | fully commented out (WIP; changelog TODO lists NCR/Legion/New Vegas/Enclave missions) | `tag = NCR` / `tag = CAE` |

- Mission ids: `<TAG>_<snake_verb_phrase>` (`ENC_quell_the_high_command`, `CAE_reinforcement_in_the_mojave`);
  generic ones `fallout_<name>[_mission]`.
- Every tag tree fills all 5 slots (empty columns kept with a commented placeholder mission) so
  generic series never leak in.
- **Generic fallback**: `has_unique_mission_tree` (`common/scripted_triggers/Triggers - Missions.txt`) lists
  every tag, role and outcome modifier that opens a unique tree. Add to it with every new tree.
  `.Claude/Tools/CoverageReport` reports any unique-tree potential missing from it.
- **Branching** is done with permanent modifiers, not flags: the final core mission
  `ENC_enclave_restoration` fires `fallout_mission_enclave.2`, whose options add
  `mission_purist_ideology` / `mission_reformist_ideology` (`duration = -1`) and whose
  `after = { swap_non_generic_missions = yes }` swaps the tree. Mission modifiers live in
  `common/event_modifiers/Mission - Enclave.txt` / `01_mission_modifiers.txt`.
- Rewards: `add_country_modifier` with `duration = 10950` (30y) or 3650, `country_event`, scripted effects
  (`upgrade_pop = { TYPE = enclave }`). Tooltip-only requirements via `custom_trigger_tooltip` +
  `*_TT` key in the mission loc file (`ENCLAVE_MISSION_WIN_WAR_TT`).
- Icons: sprite names without `GFX_` prefix, `mission_<snake>` in `interface/z_fallout_missions.gfx`
  -> `gfx//interface//missions//icons//<snake>.dds`. All non-commented icons resolve.
- Loc: `<mission>_title` / `<mission>_desc` in `localisation/missions/fallout_mission_<tag>[_branch]_l_english.yml`;
  series names as bare keys (`fallout_administrative_missions: "Administrative Missions"`). All 137 missions have both keys.

---

## 6. Localisation linkage

- Languages: mod content is **English only**. The 50 top-level vanilla-copy files exist in
  english/french/german/spanish; `localisation/_generate_language_localisation.py` clones every
  `*english*` file to `l_french/l_german/l_spanish` (rewriting line 1) but has not been run on the
  sub-folders. Only write `_l_english.yml`.
- File format: UTF-8 **with BOM** (all mod files checked), first line `l_english:`, keys indented
  one space, **no version digit** (`key: "text"`, not `key:0`; 7 stray `:0`/`:1` exceptions),
  `#-----` banner + `# Section` comment per group, blank line between events.
- Folder map:
  - `localisation/events/fallout_event_<topic>_l_english.yml` - flavour events (51 files)
  - `localisation/decisions/fallout_decision_<faction>_l_english.yml` (+ `fallout_decisions_l_english.yml`)
  - `localisation/missions/fallout_mission_<tag>[_branch]_l_english.yml`
  - `localisation/system/<system>/fallout_<system>_l_english.yml` - system events, their menus, tooltips
  - `localisation/system/fallout_tooltips_l_english.yml` / `fallout_strings_l_english.yml` - shared `*_TT`/`TOOLTIP_*`
  - `localisation/common/<folder>/...` - mirrors `common/` (modifiers, estates, diplomatic actions; some system event loc lives here, see table)
- Key naming: events `ns.N.title|desc|option.x`; decisions/missions `<id>_title|_desc`;
  modifiers `<name>` + `desc_<name>`; custom tooltips UPPER_SNAKE ending `_TT`
  (`STATUS_REPORT_TT`, `ENCLAVE_PURIST_PATH_TT`) or prefixed `TOOLTIP_`.
- Text style: `$MONARCH$`, `$CAPITAL_CITY$`, `[Root.GetName]`, `\n\n` paragraph breaks,
  `§Y...§!` highlights.

### 6.1 Visible events with missing loc (found by cross-checking keys)
`baja.1/.2` (no loc at all), `lopan.1` (desc points at `lopan.12.desc`; no loc file),
`justice.1`, `primitive_reforms.1`, `wasteland_treasures.10/.11`, `legion_flavour.13-16` (desc),
`fallout_nuclear_program.5` (all keys; it is in `on_yearly_pulse_4`!) and `.4`
(`name = fallout_nuclear_program.54.option.b` typo), `new_vegas.17`, `freeside.4.option.a`
(loc has only `.option.b`), `new_reno.11.option.c`, `zion.17.option.c`, `narcotics.1.option.a`,
`fm_debug.1` (uses `baja.1.option.a`).

---

## 7. Worked minimal example (house style)

Goal: new MTTH flavour event for Megaton refugees' settlement. Next free id: `megaton.5`
(table: max def 4, max seen 4).

**`events/Flavour - Megaton.txt`** (append):
```
# "Refugee Shanty Town"
country_event = {
	id = megaton.5
	title = megaton.5.title
	desc = megaton.5.desc
    picture = WASTELAND_HILLS_eventPicture

	trigger = {
        has_country_flag = received_refugees
        NOT = { has_country_flag = megaton_shanty_town }
	}

	mean_time_to_happen = {
		months = 120
	}

	immediate = {
		set_country_flag = megaton_shanty_town
        hidden_effect = {
            if = { limit = { has_global_flag = enable_event_logging } log = "[Root.GetName] - megaton.5" }
        }
	}

	option = {
		name = megaton.5.option.a

		random_owned_province = {
            add_base_production = 1
		}

		ai_chance = {
			factor = 70
		}
	}

	option = {
		name = megaton.5.option.b

		add_prestige = 5

		ai_chance = {
			factor = 30
		}
	}
}
```

**`localisation/events/fallout_event_megaton_l_english.yml`** (append; keep BOM, 1-space indent):
```
 megaton.5.title: "Refugee Shanty Town"
 megaton.5.desc: "The Megaton refugees we took in have hammered together a shanty town of scrap metal and salvaged car doors outside $CAPITAL_CITY$."
 megaton.5.option.a: "Put them to work."
 megaton.5.option.b: "Tear it down."
```

**Picture**: reuse an existing sprite (above). If adding a new one: put `MEGATON_SHANTY.dds` in
`gfx/event_pictures/` and add to `interface/z_fallout_event_pictures.gfx` under the right banner:
```
    spriteType = {
		name = "MEGATON_SHANTY_eventPicture"
		texturefile = "gfx/event_pictures/MEGATON_SHANTY.dds"
		allwaystransparent = yes
	}
```

If instead it should be a **pulse** event: add `is_triggered_only = yes`, drop the MTTH, and add
`10 = megaton.5` to an existing `random_events` block (or a free hook such as `on_yearly_pulse_5`)
with a `N = 0` padding entry and a `# X% ...` comment.

### 7.1 Minimal decision (house style)
```
    # Rebuild the Megaton Water Plant
    rebuild_megaton_water_plant = {
		potential = {
            owns_core_province = 1260
            NOT = { has_country_modifier = megaton_water_plant }
		}
		allow = {
            years_of_income = 1
            stability = 1
		}
		effect = {
            add_years_of_income = -1

            add_country_modifier = {
                name = megaton_water_plant
                duration = -1
            }
		}
		ai_will_do = {
			factor = 1
		}
	}
```
+ `rebuild_megaton_water_plant_title/_desc` in `localisation/decisions/fallout_decision_capital_wasteland_l_english.yml`
+ modifier in `common/event_modifiers/Capital Wasteland.txt` with `megaton_water_plant` / `desc_megaton_water_plant` loc.

### 7.2 Minimal mission tree
Copy `_Mission Template.txt` to `Missions - <Tag>.txt`, uncomment, rename series to
`fallout_<tag>_column_1..5`, set `potential = { tag = XXX }`, rename `fallout_mission` to
`XXX_<verb_phrase>`, set a real `icon = mission_*` from `interface/z_fallout_missions.gfx`, keep
all 5 columns (placeholder-comment empty ones), add loc to
`localisation/missions/fallout_mission_<tag>_l_english.yml` (`XXX_<id>_title/_desc` + series keys).
Mission events go in `events/Mission - <Tag>.txt`, namespace `fallout_mission_<tag>`.

---

## 8. Checklist: adding an event / decision / mission

1. Pick the file (section 1) and next id = max(max def, max seen) + 1 from table 2.1; re-check with
   `grep -n "<ns>\.[0-9]" "events/<file>"`.
2. Write the event in the skeleton order; `# "Title"` comment above; logging one-liner in
   `immediate > hidden_effect` with the **exact** id in the string.
3. Choose trigger mechanism: MTTH (not in on_actions) **or** `is_triggered_only` + on_actions /
   decision / mission / other event. Don't put both MTTH and triggered_only. Only use hooks that
   exist in vanilla's on_actions (no `on_four_year_pulse_5`). Global sims -> processor pattern.
4. Picture: existing `*_eventPicture` from `interface/z_fallout_event_pictures.gfx`, or add sprite + dds.
5. Loc: every visible title/desc/option key in the right `_l_english.yml` (BOM, `l_english:`,
   1-space indent, no `:0`). Modifiers need `name` + `desc_name`. Tooltips `*_TT`.
6. Decisions: `potential`, `allow`, `effect`, `ai_will_do` always; `major = yes` for tag changes;
   menu colour per section 4.2; `_title`/`_desc` loc.
7. Missions: 5 slots per tag, `generic = no`, `ai = yes`, `has_country_shield = yes`, icons exist,
   `_title`/`_desc` loc.
8. Add changelog line to `# Development/changelog_vawser.txt` under a `# <Area>` heading
   (house format: `- Added "<Name>" event/decision ...`).
9. Don't touch line endings. Don't launch the game.

## 9. How the user should test (we never launch the game)

Ask the user to:
1. Temporarily un-comment `set_global_flag = enable_event_logging` in `startup.1`
   (`events/Script - Startup.txt`), or add a temporary `log = "DIAG megaton.5 fired for [Root.GetName]"`
   in the new event's `immediate` / option / decision effect.
2. Start a new game as a relevant tag; in console: `event megaton.5` (or `event megaton.5 <TAG>`),
   for decisions check the decision list, for missions `debug_mode` + inspect the mission tab.
3. Send back `Documents/Paradox Interactive/Europa Universalis IV/logs/game.log` (our `log` lines)
   and `error.log` (look for `Unknown effect`, `Event ... does not exist`, `Missing localisation`,
   `Could not find sprite`).
4. Check visually: title/desc/options show text (not raw keys), picture renders, tooltip values.
5. Afterwards remove temporary `DIAG` logs and re-comment the logging flag (release builds keep it commented).
