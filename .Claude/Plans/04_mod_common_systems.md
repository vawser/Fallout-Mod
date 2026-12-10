# 04 — Mod `common/` Systems & Script Library (Fallout: Wild Wasteland)

Reference for editing the EU4 total conversion **Fallout: Wild Wasteland**. Mod root:
`C:\Users\benja\Documents\Paradox Interactive\Europa Universalis IV\mod\fallout_wild_wasteland`
(all paths below are relative to it). Vanilla reference install: `F:\SteamLibrary\steamapps\common\Europa Universalis IV` (1.37.5).
`descriptor.mod` declares `supported_version="1.36.2"`, so several vanilla copies inside the mod are one patch behind.

Repo rule: files are normalized to LF by `.gitattributes`. Don't convert line endings by hand. Many files are still CRLF/ANSI on disk (e.g. `00_scripted_triggers_FR.txt` is ISO-8859).

---

## 0. Load model: what `replace_path` does here

`descriptor.mod` uses `replace_path` on almost every `common/` folder, plus `customizable_localization`, `decisions`, `events`, `missions`, `music`, `gfx/flags|loadingscreens|sprite_packs`, `history/{advisors,countries,diplomacy,provinces,wars}`. Vanilla content in those folders **does not load**. Anything the engine expects there has to exist in the mod.

**`common/` folders NOT replaced** (vanilla files load and merge; a mod file with the same filename overrides that vanilla file):

| Folder | Mod contents | Notes |
|---|---|---|
| `common/defines/` (+ root `common/defines.lua`) | `00_dummy.lua`, `difficulty_*.lua` (same names as vanilla) | Root `common/defines.lua` is a full 2744-line replacement of vanilla `defines.lua` (see §8). The difficulty files are older copies: e.g. `difficulty_easy.lua` is missing the vanilla line `NAI.AI_FORT_PER_DEV_RATIO`. |
| `common/government_mechanics/` | 27 vanilla-named files (`00_cossacks.txt` … `26_divine_authority.txt`, `readme.txt`) + 9 `Fallout_*.txt` | Every vanilla filename is shadowed by an **older/edited copy**. Only `14_naval_professionalism.txt` is byte-identical. No vanilla-only files leak through. |
| `common/federation_advancements/` | `00_default.txt` (shadows vanilla, differs) | |
| `common/subject_type_upgrades/` | `00_subject_type_upgrades.txt` (shadows vanilla, differs) | |
| `common/ancestor_personalities/` | `00_core.txt` (shadows vanilla, differs) | |
| `common/centers_of_trade/` | `00_centers_of_trade.txt` (shadows vanilla, differs) | `descriptor.mod` has `replace_path="common/centres_of_trade"` (British spelling). That folder doesn't exist in vanilla or the mod, so the line does nothing and `centers_of_trade` merges. |

Other descriptor oddities: `replace_path="common/native_advancement"` points at a folder the mod doesn't have, so that vanilla content is simply wiped (intended). Root files `common/technology.txt`, `achievements.txt`, `alerts.txt`, `graphicalculturetype.txt`, `historial_lucky.txt` override vanilla files of the same name.

---

## 1. Shared infrastructure (read first)

### 1.1 Startup and "processor" pattern
- `common/on_actions/00_on_actions.txt` → `on_startup` runs `update_random_seed`, saves global targets `Emperor` and `celestial_emperor`, then fires (every country): `startup.1` (global flag `completed_startup`), `startup.2` (per-country `completed_country_startup`: `set_default_variables`, `set_scavenging_variables`, BoS `recruitment_standard_*`, ENC `purity_standard_extreme`), `processor.1`, `discovery.1`, `law_setup.1`, `pop_setup.1`, `cults.100`, `immortality.1`, `caravans.1`, `zion.7`, `fallout_doctrine.100`, `fallout_bunker_system.100`, `goodsprings.0`, `capital_wasteland.1`, `skynet.1`, `fallout_mission_enclave.1`.
- **Processor**: `events/Script - Processor.txt`. `processor.1` gives one random AI country the `processor` country flag (global guard `completed_processor_processor`). `processor.2` (MTTH 1 month) reassigns it if no country has it. World-level MTTH events like caravan movement (`caravans.2`–`.13`) trigger only on `has_country_flag = processor`, so they run once globally.
- `on_country_creation` → `set_default_variables = yes` + `pop_setup.1`.
- Debug logging convention used in most system events: `if = { limit = { has_global_flag = enable_event_logging } log = "[Root.GetName] - <event id>" }`. Debug events live in `events/Script - Debug.txt` (`debug`) and `events/_Debug.txt` (`fm_debug`).

### 1.2 `on_actions` hooks into the script library
| on_action | Calls |
|---|---|
| `on_monthly_pulse` | `update_random_seed`; 5× `update_faction_modifier` (NCR); events `fallout_scavenging.100`, `fallout_schematic_loss.1-53`, `fallout_doctrine.60-68`, `fallout_bunker_system.101/.110` |
| `on_yearly_pulse` | `randomise_goods_price`; `fallout_bunker_system.10-16,.102`; `fallout_scavenging.10-18` |
| `on_yearly_pulse_2/3/4` | `fallout_ruler.1` / `.10,.11` / `fallout_nuclear_program.1-5,.10` (warhead build) |
| `on_bi_yearly_pulse` | `estate_system.1` (+ flavour) |
| `on_bi_yearly_pulse_3/4` | `fallout_institutions.1-7` / `warlust.1-3` |
| `on_thri_yearly_pulse` | `legion_turmoil.1` |
| `on_four_year_pulse_2/3/4` | `new_vegas.*` / `fallout_implants.1`, `subject_nations.1` / `brotherhood_of_steel.1-5`, `fallout_legitimacy.1-2` |
| `on_four_year_pulse_5` | `shi.18-22`. **Not a vanilla on_action name** (vanilla only has `_2`–`_4`), so this probably never fires. |
| `on_five_year_pulse(_2/_3/_4)` | tribal flavour + `legion_ruler.1-2`; `adherence.1-5`; `pop_influx.1-21`; AI pop control (`pop_attraction.1`, `pop_expulsion.1`, `pop_decimation.1`) |
| `on_war_won` | `doctrine_on_war_won_effect`; NCR war-support flag `war_support_faction_leader`; `mission_enclave_war_win` |
| `on_battle_lost_country` | `cults.1-9`; `ideagroups_on_battle_lost_country_effect` |
| `on_siege_won_province` / `on_siege_lost_province` | `homeland_doctrine_effect`, `rebel_doctrine_effect` / `siege_doctrine_effect` |
| `on_monarch_death` | `fallout_government_succession.1-12` |
| `on_annexed` | `transfer_schematics` |
| `on_trade_good_changed` / `on_loan_repaid` | `on_trade_good_changed_estate_privileges_effect` / `on_loan_repaid_estate_privileges_effect` |
| `on_overextension_pulse` / `on_colonial_pulse` | `overextension.1-9` / `colonial_pulse.1-6`, `wasteland_discoveries.1-15` |

### 1.3 Menu entry points (how players reach the systems)
- **Decision `view_status_report`** (`decisions/System - Status Report.txt`) → `fallout_status_report.1` (hidden cooldown `status_report_cooldown`, 3650 d). Options: national colour (`fallout_color_picker.1`), ruler investment (`.10`, `ruler_investment_cooldown`), NCR view (`.11`, needs `head_of_ncr`/`member_of_ncr`), schematic report (`fallout_schematic_report.1`), scavenging report (`fallout_scavenging_report.1`, needs `scavenging_expedition_active`), doctrine menu (`fallout_doctrine.1`).
- **New diplomatic actions** (`common/new_diplomatic_actions/`):
  - `01_alliance.txt`: `invite_to_ncr`, `join_the_ncr`, `kick_from_ncr`, `leave_the_ncr`, `call_to_war_faction`, `request_aid_faction` (→ `fallout_war_assist.1`)
  - `02_influence.txt`: `teleport_army`, `recall_army` (Molecular Relocation)
  - `03_relation.txt`: `manage_subject` (→ `fallout_subject_management.1`), `annex_subject`, `abandon_subject`, `control_subject`, `return_to_overlord`, `bequeath_gold|sailors|soliders`, `call_to_war` (→ `fallout_call_to_war.1`)
  - `05_covert.txt`: `launch_nuclear_warhead`, `assassinate_leader`, `spread_religious_propaganda_action`, `spread_cultural_propaganda_action`, `conduct_slave_raid`, `disrupt_alliance`, `provoke_rebels`, `provoke_pretenders`, `manipulate_opinion`, `steal_schematic`
  - `00_diplomatic_actions.txt` holds only `static_actions`. `04_dynasty`, `06_economy`, `07_access`, `08_emperor`, `09_papacy`, `11_great_powes` are 0-byte blanks that suppress vanilla files.
- **Decisions** (146 total; `System - *` files): AutoDoc (`source_autodoc_system`, `fix_autodoc_system`), Caravans (`check_caravan_inventory`), Formable Tags (8: `form_empire_of_the_legion`, `form_shi_empire`, `form_the_new_californian_empire`, `form_the_united_states`, `form_new_canann`, `form_mexico`, `form_canada`, `form_the_confederacy`), National Policies (`host_casino_night`, `visit_brothel`, `synthesize_drug`, `purge_drug_manufacturing`, `search_for_lost_texts`), Nuclear Program (start/end), Pops (`shift_administration`), Regional Tags (52 `form_<state>`), Religion (27 `adopt_<religion>`), Scavenging (`start_scavenging_expedition`), Status Report, Technology (14 `adopt_<x>_tech` tech-group switches).
- **Government mechanics** (`common/government_mechanics/Fallout_*.txt`): interactions on reform-specific power bars (§2.12).

### 1.4 Generic library idioms
- **Tiered modifier ladders**: `<name>_1 … _5` (caravans, subject investment) or `_1 … _3` (NCR faction). The step effect removes the old tier, adds the next, and gives max-tier guards. See `apply_caravan_modifier`, `conduct_subject_investment`, `update_faction_modifier`.
- **Province pick lists for event menus**: `build_domain_selection_list = { TAG = X }` / `build_start_portal_list` / `build_hostile_end_portal_list` save up to 99 provinces as event targets (`domain_option_N`, `start_portal_option_N`, `end_portal_option_N`). They set `show_domain_option_N` / `show_portal_option_N` country flags that gate the event options. Matching `reset_*` effects clear the flags. The menu event then saves the choice as `selected_domain_province` / `chosen_start_portal` / `chosen_end_portal`.
- **Loop**: `for = { amount = N effect = "..." }` (`Effect - Scripting.txt`; credit "Stiopa"). It uses the `ForLoopCounter` variable and a `while`. Used with string effects such as `effect = " infantry = ROOT "`.
- **Random seed**: `update_random_seed` (monthly) keeps exactly one `random_seed_1..10` country flag set, for deterministic branching.
- **Scaled-by-estate rewards**: `add_scaled_<x> = { ESTATE = estate_y LOW = a MED = b HIGH = c MAX = d }` (bands: influence <50, 50–75, 75–100, ≥100). The library defines all of these, but none are currently called (§9).
- **Mission helpers** (`Effect - Missions.txt`): `execute_event_in_N_years = { EVENT = id }` + `mission_active` flag. Unused, and the mission references in `missions/Missions - NCR.txt` are commented out.

---

## 2. Gameplay systems

### 2.1 Pops (racial population + "administration")
**Files**: `common/scripted_effects/Effect - Pops.txt` (89 effects), `common/scripted_triggers/Triggers - Pops.txt` (51), `common/event_modifiers/Pops.txt` (68: `pop_<type>_{high,med,low}` plus `shifted_administration`, `pop_menu_cooldown`, `gain_pop`, `expel_pop`, `kill_pop`), `common/triggered_modifiers/System - Pops.txt` (`administration_<type>`, one per admin), `customizable_localization/Fallout - Pops.txt` (`GetPopAdministration`, `…Lower`, `…Plural`, `…PluralLower`), events `System - Pops.txt` (`pop_setup.1/.2`), `System - Pop Influx|Attraction|Expulsion|Decimation|Migration.txt`, decision `shift_administration` (`decisions/System - Pops.txt` → `pop_setup.2`), buildings `pop_attraction` / `pop_expulsion` / `pop_decimation` in `common/buildings/00_buildings.txt` (on_built fires the matching event, then `remove_building`).

**Model**
- *Province pops* are permanent province modifiers `pop_<type>_<tier>` with tier ∈ {low, med, high}. Each type has at most one tier per province, and several types can coexist. There are 21 types: `wastelander raider tribal robot super_mutant ghoul swampfolk synth rodent beastlord alien deathclaw fungal dwarf legion bos coa vault_dweller institute enclave shi`.
- Effects: `add_<tier>_pop_<type>` (sets the tier and removes the others), `upgrade_pop`/`downgrade_pop = { TYPE = x }` (none↔low↔med↔high), `downgrade_all_pop`, `add_base_pops = { TYPE }` (dev <8 low, 8–15 med, ≥16 high over all owned provinces), `add_pops_to_terrain = { TERRAIN TYPE }`.
- *Country administration*: variable `pop_administration_id` (1 wastelander, 2 raider, 3 tribal, 4 robot, 5 super_mutant, 6 ghoul, 7 swampfolk, 8 synth, 9 rodent, 10 beastlord, 11 alien, 12 deathclaw, 13 fungal, 14 dwarf, 15 legion, 16 bos, 17 coa, 18 vault, 19 institute, 20 enclave, 21 shi). It is set by `set_<type>_administration`, which also calls `change_technology_group` (e.g. legion→`tech_caesars_legion`, institute→`tech_commonwealth`, coa→`tech_children_of_the_atom`; wastelander picks `tech_ncr`/`tech_new_vegas`/`tech_wastelander` by reform). It is read by `is_<type>_administration` (`is_variable_equal`). Group triggers are `is_human_administration` and `is_humanlike_administration`. The second one gates caravans, the nuclear program and more.
- **Setup**: `pop_setup.1` (startup and country creation, flag `country_pop_setup`) picks pops and admin from **technology_group**. Examples: tech_ncr gets wastelander pops plus dwarf pops on `fm_settlement` terrain; tech_commonwealth gets institute + synth pops. History files never call `set_*_administration` directly.
- **Flow**: `on_five_year_pulse_3` fires a random `pop_influx.N` (1 per type: upgrade that pop if the owner or a neighbour has that admin). `on_five_year_pulse_4` gives AI countries attraction/expulsion/decimation rolls (weighted by `fallout_citizenship_ideas_7` and similar). Players use the buildings instead. The triggered modifier `administration_<type>` applies per-race country boons and penalties.
- `cannot_breed` (robot/super mutant/rodent admins, synthetic cultures) blocks pop growth paths.

### 2.2 Caravans
**Files**: `Effect - Caravan.txt` (`apply_caravan_modifier = { MODIFIER = x }`), `Triggers - Caravan.txt` (`is_valid_caravan_province`, `has_caravan_marker`, `own_header`), `common/event_modifiers/Caravans.txt`, `events/System - Caravans - Core.txt` (`caravans.*`), `events/System - Caravans - Shop.txt` (`fallout_caravan_shop.1`), decision `check_caravan_inventory`.
- `caravans.1` (startup, global flag `set_caravan_markers`) places 12 caravan companies as permanent province modifiers `<company>_marker`: `crimson_caravans`, `griffin_wares`, `durable_dunns`, `cassidy_caravans`, `happy_trails_caravan_company` (west coast regions); `als_travelling_wares`, `eybo_wares`, `grayson_caravans`, `putts_wares`, `kalicos_caravan_company`, `irons_munition_company`, `gleeson_caravans` (elsewhere).
- `caravans.2`–`.13` (processor-only, MTTH 3 months) move each marker to a random (empty) neighbour province.
- Country events `caravans.21+` (MTTH) trigger when a marker is in the capital's region: `local_caravan_investment`, `local_caravan_safe`, `local_caravan_unsafe`.
- Shop: decision `check_caravan_inventory` (needs humanlike admin, no `caravan_cooldown`, a marker in the capital region, and not `in_buy_menu`) opens `fallout_caravan_shop.1`. Options cost 2000/4000/…/10000 ducats and call `apply_caravan_modifier` with `mass_combat_armour`, `mass_ballistic_weaponry`, `mass_laser_weaponry`, `mass_medical_supplies`, `mass_agricultural_supplies`, `mass_fission_cells`, `mass_combat_pipboys`. Each has tiers `_1`–`_5` and a 1800-day hidden `caravan_cooldown`.

### 2.3 Scavenging expeditions
**Files**: `Effect - Scavenging.txt`, `Triggers - Scavenging.txt` (`has_any_schematic`, `has_schematic_focus_cost`, `is_primitive_scavenger`, `is_urban_scavenger`), `common/static_modifiers/Fallout - Scavenging.txt` (`scavenging_expedition_cooldown`, `scavenging_expedition_status_action_cooldown`), `events/System - Scavenging.txt` (`fallout_scavenging.*`), `System - Scavenging Report.txt`, decision `start_scavenging_expedition`.
- Decision: costs 50/50/50 power, sets `scavenging_expedition_active` and a 1800-day cooldown, and fires `fallout_scavenging.1` (Expedition Focus). That event leads to the focus-category events `.2` Weapon, `.3` Armor, `.4` Vehicle, `.5` Energy, `.6` Medical, `.7` Robotic, `.8` Utility. These set `schematic_focus_<schematic>` (or `schematic_focus_random`), pay `schematic_focus_cost` (−500/−300/−150 ducats by scavenger class), and call `start_scavenging_expedition`.
- `start_scavenging_expedition`: flags `scavenging_expedition_begins` + `_active`; vars `expedition_progress = 0`, `expedition_progress_cap = 6` with a random focus or `20` with a targeted one (−2 with reform `scavenging_encourged_reform`; note the spelling).
- Yearly random events `.10`–`.18` (Opportunists, Jeopardy, Fumbles, Complaints, Breakthrough, Success, Brotherhood Shakedown, Deathclaw, Corrupt Scavenger) call `advance_expedition_progress(_massively)` (+1/+3) or `reduce_expedition_progress` (−1; ending below 0 calls `end_scavenging_expedition` → `.101` "Expedition Failed").
- Monthly `.100`: when `expedition_progress >= expedition_progress_cap`, it clears the flags and calls `reward_schematic`, which chooses a random **undiscovered** schematic event `fallout_schematic.N` filtered by the focus flag.
- `set_scavenging_variables` initializes `stash_*` variables (pipe_pistols, ballistic_guns, radiation_suits, bottlecaps, fission_batteries, combat_armor, riot_gear). They are only read by `events/System - Schematic.txt`.

### 2.4 Schematics (tech blueprints), heists and loss
**Files**: `Effect - Schematics.txt` (2399 lines), `common/triggered_modifiers/System - Schematics.txt` (53 `schematic_<x>` country triggered modifiers keyed on the country flag), `customizable_localization/Fallout - Schematics.txt` (53 `GetOwner_<x>`), events `System - Schematic.txt` (`fallout_schematic.1-106`), `System - Schematic Report.txt`, `System - Schematic Heist.txt`, `System - Schematic Loss.txt` (`fallout_schematic_loss.1-53`), covert action `steal_schematic`.
- Ownership: country flag `schematic_<x>`, plus global flag `discovered_schematic_<x>` (one owner world-wide). `unlock_schematic`/`remove_schematic`/`transfer_schematic(s)`/`save_schematic_location` (event target `current_owner_<x>`; `REB` if undiscovered).
- Schematic ids: fusion_cell, fusion_core, microfusion_cell, plasma_cartridge, poseidon_ultracite_generator, verdant_air_turbine, helios_solar_generator, minigun, flamer, incinerator, laser_pistol, laser_rifle, laer, gatling_laser, recharger_rifle, plasma_rifle, plasma_caster, tesla_cannon, magnetic_rail_cannon, t45/t51/t60/t65/x01/tesla/hellfire_power_armor, atomic_v8, usaf_tank, megaloader, tugboat, vertibird, truck, forklift, apc, tractor, stimpak, buffout, jet, mentats, psycho, auto_doc, base_replicator_unit, hologram, stealth_boy, molecular_relay, eyebot, protectron, mister_handy, mister_gutsy, assaultron, robobrain, securitron, sentry_bot.
- Effects of owning: `schematic_<x>` triggered modifier (e.g. `schematic_minigun` → `fire_damage 0.05`). `schematic_molecular_relay` unlocks Molecular Relocation (§2.9).
- Heist: `steal_schematic` (covert, needs 50 spy network) sets `schematic_heist_active` (actor) / `schematic_heist_target` (target flag). Then `fallout_schematic_heist.*` runs: types `heist_type_quick|methodical`, defences `heist_defence_min|med|max`, event target `schematic_heist_target`. On success it calls `steal_schematic = { schematic = x }`. Cleanup is `reset_heist__raider` / `reset_heist__target`.
- Annexation (`on_annexed`) transfers all schematics to the annexer.

### 2.5 Doctrines (war doctrines)
**Files**: `Effect - Doctrines.txt`, `events/System - Doctrine.txt` (`fallout_doctrine.*`), `customizable_localization/Fallout - Doctrines.txt` (`GetSiegeDoctrine`, `GetHomelandDoctrine`, `GetRebelDoctrine`), `common/event_modifiers/Doctrine.txt`, `interface/z_fallout_doctrines.gfx`.
- Menu `fallout_doctrine.1` (from the Status Report) leads to `.2` Siege, `.3` Homeland or `.5` Insurrection pickers. `.52` loops back to the menu. `.100` sets startup defaults.
- Flags (mutually exclusive within each family): `siege_type_1..7`, `homeland_type_1..4`, `rebel_doctrine_type_1..4`. `clear_*_doctrine_flags` resets a family.
- Hooks: `siege_doctrine_effect` (on_siege_lost_province, FROM = besieger; e.g. type 2 spends 10 MIL to flip neighbouring fortless provinces; type 3 adds devastation; type 4 capital capture). `homeland_doctrine_effect` and `rebel_doctrine_effect` run on_siege_won_province. `doctrine_on_war_won_effect` runs on_war_won. Helper events `.50`/`.51` delay `kill_units` by a frame (the comment says a same-frame controller change crashes the game). `.60`–`.68` notify enemies (Sow Terror, Slash and Burn, Coup de Grace, Martyrdom, Sabotage, Slander, Enslave the Remnants, Purify and Cleanse, Fungal Conversion). `.99` resets notification flags.

### 2.6 National Policies (slavery, gambling, prostitution, narcotics, scavenging)
**Files**: `Effect - National Policy.txt`, `Triggers - Policies.txt`, `common/estate_privileges/00_national_policy_privileges.txt` (`policy_forbid_gambling|scavenging|slavery|narcotics|prostitution`), `common/event_modifiers/National Policies.txt`, `events/System - National Policies Setup.txt` (`law_setup.1`), `System - Gambling|Prostitution|Narcotics.txt`, `Flavour - Slavery.txt`, decisions in `System - National Policies.txt`.
- A policy is **forbidden** when the country holds the estate privilege `policy_forbid_<x>`. `has_<x>_allowed` = NOT that privilege, and `has_<x>_forbidden` = has it. Privileges sit on estates: gambling/prostitution → bureaucrats; scavenging → traders + tribals; slavery → officers + tribals; narcotics → citizens.
- `set_<x>_forbidden` → `set_estate_privilege`. `set_<x>_allowed` only shows a tooltip (empty `hidden_effect`), so it does **not** revoke an existing privilege. History files call these at the top level (292/357 country histories, e.g. NCR forbids four of them and allows scavenging).
- Decisions use them: casino night (`casino_night_cooldown`), brothel visits, drug synthesis (`radiant_glow`, `robotic_energies`, `mutant_vigor`, `ruler_drug_abuse`), drug purge, `search_for_lost_texts`. Reform `scavenging_encourged_reform` interacts with scavenging.
- **Bug**: `law_setup.1` only applies defaults when `NOT (has_X_allowed OR has_X_forbidden)`. Those two triggers are complements, so the condition is never true and the "fallback setup" does nothing.

### 2.7 Nuclear Program and Nuclear Strike
**Files**: `decisions/System - Nuclear Program.txt`, `events/System - Nuclear Program.txt` (`fallout_nuclear_program.*`), `Effect - Nuclear Strike.txt`, `events/System - Nuclear Strike.txt` (`fallout_nuclear_strike.1/.2`), `common/event_modifiers/Nuclear Strike.txt`, `Effect - Setup.txt`, covert action `launch_nuclear_warhead`, loc `GetNuclearStockpile`.
- `start_nuclear_weapons_programme`: humanlike admin, MIL tech 20, costs 3 years of income and 100 MIL, adds permanent `nuclear_weapons_programme`. `end_…` removes it.
- `on_yearly_pulse_4` random events: protests, accident, more investment, lack of scientists, warhead failure (`.1`–`.5`), and `.10` "Nuclear Warhead" (+1 to variable `nuke_stockpile`, initialized to 0 by `set_default_variables`).
- `launch_nuclear_warhead` (needs `nuke_stockpile >= 1`, no `nuclear_strike_cooldown`) → −1 stockpile, 365-day cooldown, `target_country` → `fallout_nuclear_strike.1`. That event calls `build_domain_selection_list = { TAG = … }` on the target and offers `domain_option_N` as options. The choice is saved as `selected_domain_province`, then `apply_nuclear_strike_effect` runs: 50 AE from the victim, 10 from every non-allied known country, `kill_units` plus a 50-year `nuked_province` on every province in the target **area**, and `fallout_nuclear_strike.2` sent to the victim.

### 2.8 Domain System (generic province picker)
`Effect - Domain System.txt`: `build_domain_selection_list` (`TAG` = the country whose flags gate the options; runs in the target country's scope; picks up to 99 random non-capital owned provinces and gives each the province flag `selected_domain_province`), `reset_domain_selection`, `reset_domain_options`. It is used by the nuclear strike, `apply_cultural_propaganda_effect` and `apply_religious_propaganda_effect` (`events/System - Cultural|Religious Propaganda.txt`, covert actions `spread_*_propaganda_action`).

### 2.9 Molecular Relocation (army teleport)
**Files**: `Effect - Molecular Relocation.txt`, `Effect - Teleport.txt`, `events/System - Molecular Relocation.txt` (`fallout_molecular_relocation.1/.2`), actions `teleport_army` (50 MIL, at war with target) and `recall_army` (20 MIL). Both are visible only with `has_country_modifier = schematic_molecular_relay` (the triggered modifier from the schematic).
- Flow: `build_start_portal_list` (own provinces holding ROOT units → `start_portal_option_N`, province flag `selected_start_portal_province`), then `build_hostile_end_portal_list = { TAG }` (`end_portal_option_N`, `selected_end_portal_province`), `show_portal_option_N` flags, the choice is saved as `chosen_start_portal` / `chosen_end_portal`, then `teleport_unit_with_any_amount`. That effect is an unrolled list calling `teleport_units_with_type_and_amount_effect = { amount = 1000..1 spawn_infantry|spawn_cavalry|spawn_artillery = yes }`, which uses `kill_units` at the start and `for` + `infantry = ROOT` at the end. Cleanup: `reset_teleport_options` / `reset_teleport_selection`.

### 2.10 NCR Faction (custom alliance bloc)
**Files**: `Effect - NCR Faction.txt`, `Triggers - NCR Faction.txt` (`cannot_join_ncr` = NOT `wastelander_group`), `common/static_modifiers/Fallout - NCR Faction.txt` (`head_of_ncr`, `member_of_ncr`, `recent_faction_interaction`, `faction_{gold,sailor,manpower}_boost_cooldown`, `{frontier_diplomacy, law_and_order, government_support, common_aspirations, virtues_of_democracy}_{1,2,3}`), `common/government_mechanics/Fallout_NCR_Authority.txt` (`ncr_authority_mechanic`, power `ncr_authority`, reform `ncr_reform`), `events/System - Faction System.txt` (`fallout_faction_system.10/.11/.20/.21…`), alliance-category diplo actions, `customizable_localization/Fallout - Status Report.txt` (`GetFactionMember_1..20`, `…_Max`), and `history/countries/NCR - New California Republic.txt` (NCR starts with `head_of_ncr` + `member_of_ncr`).
- Membership uses the country modifiers `head_of_<faction>` / `member_of_<faction>` (generic `$faction$`: `set_head_of_faction`, `set_member_of_faction`, `destroy_faction`, global flag `<faction>_exists`). Only `ncr` is instantiated.
- The leader spends `ncr_authority` on interactions. Each sets a global flag `ncr_authority_<bonus>` and calls `show_faction_modifier_leader`, which advances `ncr_authority_<bonus>_1..3`. Monthly `update_faction_modifier = { FACTION = ncr FACTION_MODIFIER_FLAG = ncr_authority_<bonus> MODIFIER = <bonus> }` brings every member's `<bonus>_N` modifier up to the global tier.
- `build_faction_roster = { FACTION = ncr }` saves `faction_leader` and `faction_member_1..20` targets for the Status Report "NCR view" (`fallout_status_report.11`).
- Note: `common/factions/00_factions.txt` is a **different** (vanilla-style) faction system: New Vegas families `the_omertas`, `the_chairmen`, `the_white_glove_society`, `the_mordinos`, `the_bishops`, `the_wrights`, `the_salvatores`, `the_van_graffs`; Big MT `chemistry_and_mechanics_researchers`, `xeno_and_botany_researchers`, `medical_and_fev_researchers`; Institute `INS_*`. Vanilla merchant-republic factions (`mr_aristocrats|guilds|traders`) are still referenced too.

### 2.11 Subject Management
**Files**: `Effect - Subject Management.txt`, `Triggers - Subject Management.txt`, `Triggers - Subjects.txt`, `common/static_modifiers/Fallout - Subject Management.txt` (`subject_<type>_1..5` for taxation, production, trade, manufacturing, military_recruitment, naval_recruitment, policing, proselytisation, colonisation, force_capacity; plus `annex_subject_cooldown`, `subject_assist_cooldown`, `subject_extract_cooldown`), `common/static_modifiers/Fallout - Subjects.txt` (`hegemonic_subject/_bonus`, `legionary_subject/_bonus`), `customizable_localization/Fallout - Subject Management.txt` (`Get<Type>Tier`, `GetSubjectAssistCooldown`, `GetSubjectExtractCooldown`), `events/System - Subject Management.txt`, `common/subject_types/00_subject_types.txt` (adds `hegemonic_vassal`, `legionary_vassal`).
- `manage_subject` (visible for vassal, march, client_* , hegemonic and legionary vassals) saves `current_subject` and opens `fallout_subject_management.1`: Contract (`.2`: make vassal/march/hegemonic), Investment (`.3`), Assistance (`.4`), Extraction (`.5`), colour picker (`fallout_color_picker.100`).
- Investment: `subject_investment_valid_check = { TYPE = taxation adm_type = yes }`, then `conduct_subject_investment`. ROOT pays 250/500/1000/… ducats and 50/100/150/… power; the subject gets `subject_<TYPE>_N+1`. `*_lack_gold|power|all(_check)` produce the disabled-option variants, and `subject_investment_max_check` is the tier-5 cap.

### 2.12 Government reforms and custom mechanics
- `common/governments/00_governments.txt`: `monarchy`, `republic`, `theocracy`, `tribal`, `native`. Each has `basic_reform = <x>_mechanic`, a `<x>_power_structure` level listing the base forms, and `<x>_tier_1..13`. There are 29 `*_legacy` reforms (`01 - Legacy.txt`).
- Base forms (`03 - Base Form - *.txt`): **Monarchy** `autocracy, legion, new_vegas, think_tank, zetan, shi, new_reno, ncr_state`. **Republic** `settlement, militia, republic, dictatorship, institute, enclave, vault, ncr, china`. **Theocracy** `theocracy, brotherhood, cult`. **Tribal** `tribe, commune, raider, super_mutant, swarm, wolf_pack, great_khan, beastlord`.
- Universal tier reforms: `05 - Reforms - Universal.txt` (69: outlooks, labour/serfdom/slavery/`scavenging_encourged_reform`, military org, authority, economic org, trade org, …). Tag-specific sets: `06 - Reforms - Brotherhood of Steel.txt` (14, adherence/orders/codex), `06 - Reforms - New Vegas.txt` (17), `06 - Reforms - Vault Dweller.txt` (11).
- Custom government mechanics (`common/government_mechanics/Fallout_*.txt`, all `available = { has_dlc = "Cradle of Civilization" }`): `casino_mechanic` (new_vegas_reform; card modifiers `casino_*` in `static_modifiers/Fallout - Government Mechanics.txt`), `communal_harmony_mechanic` (commune_reform), `legion_bloodlust_mechanic` (legion_reform), `mutation_mechanic` (super_mutant_reform), `ncr_authority_mechanic` (ncr_reform), `patriotic_spirit_mechanic` (enclave_reform), `psychic_domain_mechanic` (beastlord_reform), `raider_thrill_mechanic` (raider_reform), `tribal_unity_mechanic` (tribe_reform). GUI: `interface/government_mechanics/`.
- Election and succession events: `System - Government - Election.txt` and `System - Government - Succession.txt` (on_monarch_death). Reform attributes such as `legion_succession`, `ncr_state_succession`, `vault_election`, `big_mt_succession`, `bos_succession` appear as `= yes` flags in reforms. `change_government_effect = { TYPE REFORM LEGACY }`.

### 2.13 Estates
**Files**: `common/estates/00_bureaucrats.txt`, `01_traders.txt`, `02_officers.txt`, `03_citizens.txt`, `04_tribals.txt`, `999_special.txt` (`estate_special`, never present); `common/estate_privileges/0*_<estate>_privileges.txt`; `common/estate_agendas/0*_<estate>_agenda.txt`; `Effect - Estates.txt` (38 effects, largely ported from vanilla), `Triggers - Estate.txt`; `common/triggered_modifiers/System - Estates.txt` (`<estate>_dominance`: +10 unrest at 100 influence); `common/event_modifiers/Estates.txt`; `events/System - Estates.txt` (`estate_system.1` bi-yearly → `.2` agenda picker via `estate_<e>_present_agenda` flags, `.3` bail-out, `.10/.11` sale of allowances, seize-land menu); `customizable_localization/Fallout - Estates.txt` (`Get<Estate>Name`).
- Keys: `estate_bureaucrats`, `estate_traders`, `estate_officers`, `estate_citizens`, `estate_tribals`. The four "civilised" estates exist unless the country has one of `think_tank, tribe, commune, raider, super_mutant, swarm, wolf_pack, great_khan` reforms. `estate_tribals` exists only with `tribe, commune, raider, super_mutant, wolf_pack, great_khan`. **`swarm_reform` therefore has no estates.**
- Display names come from loc keys chosen by reform: BoS → `estate_elders`/`scribes`/`knights`/`initiates`; Legion → `estate_patricians`/`mercatores`/`legionarii`/`plebeians`; tribals → `estate_raiders`/`mutants`/`khans`.
- Privileges follow `estate_<estate>_<name>` (e.g. `estate_traders_private_caravans`, `estate_officers_monopoly_of_armaments`), plus the shared `policy_forbid_*`. Agendas are `estate_<estate>_<verb>_<object>` (e.g. `estate_bureaucrats_build_lab_in_y`) and use variables such as `estate_traders_increase_trade_power_in_X_var` and `develop_x_category`.

### 2.14 Bunker System (BoS/Enclave "Holds")
**Files**: `Effect - Bunker System.txt`, `Triggers - Bunker System.txt`, `common/province_triggered_modifiers/Fallout - Bunker System.txt` (`badly_managed_bunker`, `bunker_depth_level_0..10`), `common/event_modifiers/Bunker System.txt`, `events/System - Bunker System.txt` (`fallout_bunker_system.*`). The comments still say "Hold", so this was ported from a dwarf-hold system.
- Only owners with `is_valid_bunker_race` (culture group `brotherhood_group` or `enclave_group`). Province variable `province_bunker_level` 0–10, one level per 5 development (`setup_bunker_depth_levels`, `update_bunker_status`, `assess_bunker_status`, `downgrade_bunker_status`). The `is_bunker_level_N` triggers read the band.
- `.100` startup setup, `.101` (monthly) adds a bunker to the capital if missing, `.102` (yearly) adds a random one, `.110` (monthly) downgrades when dev drops, `.10`–`.16` yearly flavour ("We Dug Too Deep", "The Beast Below", …).

### 2.15 Specialization: dead
`Effect - Specialization.txt` (`clear_specialization_modifiers_effect`) and `Triggers - Specialization.txt` refer to `speciality_{chems,slaves,technology,caps,weaponry,water,explosives,alcohol}_modifier`. **No such modifiers are defined and nothing calls these.** This is leftover code.

### 2.16 Regional tags and country switching
`Effect - Country Switch.txt`: `apply_regional_tag_cost` (−1 year of income), `apply_tag_switch_effect` (`swap_free_idea_group`, `swap_non_generic_missions`), `add_prewar_regional_tag_bonus` (`old_world_legacy`), `add_postwar_regional_tag_bonus` (`wasteland_notoriety`). Decisions `form_<state>` in `decisions/System - Regional Tags.txt` (`major = yes`) need the whole region (`country_or_subject_holds`) and 1 year of income, are blocked by `is_unswitchable_nation` (ZET) / `is_unique_nation`, and `change_tag = X10..X61`. Formables in `System - Formable Tags.txt` use `X01..X09`.

### 2.17 Other systems (events only, mostly)
| System | Files / ids | Notes |
|---|---|---|
| Age bonuses | `common/ages/00_default.txt` (`great_war_aftermath` 2280, `chinese_incursion` 2350, `zetan_assault` 2400; abilities `gwa_/chi_/zet_ability_1..11` chained), `events/System - Age Bonus.txt` (`fallout_age_bonus.100`), `static_modifiers/Fallout - Age Bonus.txt` (`age_bonus_*`) | Each age ability opens a picker granting one `age_bonus_*` static modifier |
| Institutions | `common/institutions/00_Core.txt` (`bottlecaps robco repconn rads power_armor vault_tec geck`), `events/System - Institutions.txt` (bi-yearly `_3`) | Spawn via tech-group history triggers; variables named after institutions |
| Cults / combat | `events/Script - Cults.txt` (`cults.1-9` on battle lost, `.100` setup) | |
| Advisors | `Effect - Advisors.txt`, `events/System - Advisor Select.txt` | `generate_fm_<type>` flags |
| Immortality | `events/System - Immortality.txt`, `grant_immortality` (ruler modifier `immortality`), `has_immortal_ruler` | |
| Overextension, Warlust, Adherence, Legion Ruler/Turmoil/Actions, Lost Religions, Justice, Vaults (`vault_government`), Primitive Reforms, Ruler, Slave Raid, Assassination, Disrupt Alliance, War Assist, Call to War, Color Picker | `events/System - *.txt` | Mostly triggered by pulses or covert/alliance diplo actions |
| AutoDoc | `decisions/System - AutoDoc.txt` | |
| Goods prices | `randomise_goods_price` (yearly) | `change_price` keys `<good>_shortage/_surplus`, 1095 days |

---

## 3. Script library catalog

Generated by parsing every top-level `name = {` block in `common/scripted_effects/*.txt` and `common/scripted_triggers/*.txt` (283 effects, 169 triggers; no duplicate names). Params = every `$PARAM$` in the body (`$X|default$` is reduced to `X`). `[[switch]]` = optional `= yes` switch blocks. File = `Effect - <File>.txt` / `Triggers - <File>.txt`. Purposes come from reading each body or its leading comment. Rows marked "Vanilla port" are untouched leftovers.

Non-catalogued files: `scripted_triggers/00_scripted_triggers.txt`, `00_scripted_triggers_estates.txt`, `00_scripted_triggers_startup_screen.txt`, `01_scripted_triggers_muslim_schools.txt`, `01_scripted_triggers_province_modifiers.txt` are **0-byte blanks** that suppress same-named vanilla files. `00_scripted_triggers_FR.txt` (39 KB) is entirely commented out (French article helpers). `common/scripted_functions/00_scripted_functions.txt` is a vanilla-style list of engine hooks (`can_join_hre_league`, `can_release_colonial_nation`, … mostly empty).

### 3.1 Scripted effects (`common/scripted_effects/`)

| Effect | File | Params | Purpose |
|---|---|---|---|
| `check_if_non_state_advisor_effect` | Advisors | - | Sets flags used when generating advisors (use in immediate) |
| `erase_advisor_flags_effect` | Advisors | - | Clears advisor-generation flags |
| `internal_advisor_generation_effect` | Advisors | advisor_type, advisor_type_if_not_state, skill, discount | trigger_switch on flags -> define_advisor (internal helper) |
| `generate_advisor_of_type_and_semi_random_religion_effect` | Advisors | advisor_type, advisor_type_if_not_state, scaled_skill, skill, discount | Advisor of type, religion semi-random (vanilla port) |
| `generate_scaled_advisor_of_type_and_religion_effect` | Advisors | type, religion, discount | define_advisor with skill scaled by monthly income |
| `generate_traitor_advisor_effect` | Advisors | skill_level | Vanilla-port traitor advisor |
| `generate_exile_advisor_effect` | Advisors | advisor_type | Vanilla-port exile advisor |
| `kill_advisor_by_category_effect` | Advisors | - | Remove advisor of ADM/DIP/MIL = yes |
| `remove_advisor_adm_effect` | Advisors | - | Remove ADM advisor |
| `remove_advisor_dip_effect` | Advisors | - | Remove DIP advisor |
| `remove_advisor_mil_effect` | Advisors | - | Remove MIL advisor |
| `pick_type_of_administrative_advisor` | Advisors | - | random_list sets generate_fm_<type> country flag (ADM) |
| `clear_random_administrative_advisor_generation_flags` | Advisors | - | Clears generate_fm_* ADM flags |
| `generate_scaled_administrative_advisor_of_religion_effect` | Advisors | religion, discount | Spawn scaled ADM advisor of picked type |
| `pick_type_of_diplomatic_advisor` | Advisors | - | random_list sets generate_fm_<type> flag (DIP) |
| `clear_random_diplomatic_advisor_generation_flags` | Advisors | - | Clears generate_fm_* DIP flags |
| `generate_scaled_diplomatic_advisor_of_religion_effect` | Advisors | religion, discount | Spawn scaled DIP advisor of picked type |
| `pick_type_of_military_advisor` | Advisors | - | random_list sets generate_fm_<type> flag (MIL) |
| `clear_random_military_advisor_generation_flags` | Advisors | - | Clears generate_fm_* MIL flags |
| `generate_scaled_military_advisor_of_religion_effect` | Advisors | religion, discount | Spawn scaled MIL advisor (needs pick_type_of_military_advisor first) |
| `setup_bunker_province` | Bunker System | - | Province: add badly_managed_bunker + bunker_depth_level_0..10 province-triggered modifiers (BoS/Enclave owners) |
| `setup_bunker_depth_levels` | Bunker System | - | Province: set province_bunker_level 1..10 from development (5 dev per level) |
| `downgrade_bunker_status` | Bunker System | - | Province: province_bunker_level -1 |
| `update_bunker_status` | Bunker System | - | Province: raise level when dev crosses next 5-dev threshold |
| `assess_bunker_status` | Bunker System | - | Province: lower level when dev falls below threshold |
| `apply_caravan_modifier` | Caravan | MODIFIER | Adds caravan_cooldown (1800d) and steps $MODIFIER$_1..5 up one tier |
| `apply_regional_tag_cost` | Country Switch | - | add_years_of_income = -1 |
| `apply_tag_switch_effect` | Country Switch | - | swap_free_idea_group + swap_non_generic_missions |
| `add_prewar_regional_tag_bonus` | Country Switch | - | old_world_legacy modifier + 25 prestige |
| `add_postwar_regional_tag_bonus` | Country Switch | - | wasteland_notoriety modifier + 25 prestige |
| `apply_cultural_propaganda_effect` | Cultural Propaganda | - | Fires fallout_cultural_propaganda.2 on owner of event_target:selected_domain_province |
| `clear_siege_doctrine_flags` | Doctrines | - | clr siege_type_1..7 |
| `siege_doctrine_effect` | Doctrines | - | on_siege_lost_province: applies FROM's siege_type_N doctrine (spend MIL for extra effects) |
| `clear_homeland_doctrine_flags` | Doctrines | - | clr homeland_type_1..4 |
| `homeland_doctrine_effect` | Doctrines | - | on_siege_won_province: homeland_type_N effects |
| `clear_rebel_doctrine_flags` | Doctrines | - | clr rebel_doctrine_type_1..4 |
| `rebel_doctrine_effect` | Doctrines | - | on_siege_won_province: insurrection doctrine effects |
| `doctrine_on_war_won_effect` | Doctrines | - | on_war_won: doctrine payoffs (ROOT winner, FROM loser) |
| `reset_domain_selection` | Domain System | - | clr selected_domain_province on owned provinces |
| `reset_domain_options` | Domain System | - | clr show_domain_option_1..99 |
| `build_domain_selection_list` | Domain System | TAG | Saves up to 99 random non-capital provinces as event_target:domain_option_N, sets show_domain_option_N on $TAG$ |
| `each_estate_effect` | Estates | effect, bureaucrats_effect, traders_effect, officers_effect, citizens_effect, tribals_effect | Run $effect$ (and/or <estate>_effect) for each estate the country has |
| `on_religion_change_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_annexed_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_province_religion_converted_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_province_owner_change_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_trade_good_changed_estate_privileges_effect` | Estates | - | Called from on_trade_good_changed |
| `on_loan_repaid_estate_privileges_effect` | Estates | - | Called from on_loan_repaid |
| `reapply_estate_privilege` | Estates | privilege | Remove + re-set $privilege$ if revocable (refresh) |
| `scaled_estate_bureaucrats_land_share_effect` | Estates | - | Land share scaled helper (bureaucrats) |
| `scaled_estate_traders_land_share_effect` | Estates | - | Land share scaled helper (traders) |
| `scaled_estate_officers_land_share_effect` | Estates | - | Land share scaled helper (officers) |
| `scaled_estate_citizens_land_share_effect` | Estates | - | Land share scaled helper (citizens) |
| `scaled_estate_tribals_land_share_effect` | Estates | - | Land share scaled helper (tribals) |
| `scaled_estate_land_share_add_effect` | Estates | estate | Add land share to $estate$ scaled |
| `scaled_estate_land_share_reduce_effect` | Estates | estate | Reduce land share of $estate$ scaled |
| `seize_land_from_estate` | Estates | ESTATE | -5% land share, -10 loyalty for $ESTATE$ |
| `seize_land_effect` | Estates | - | Seize-land menu helper |
| `spawn_rebels_from_unhappy_estate` | Estates | ESTATE, REBEL, SIZE | Spawn $REBEL$ of $SIZE$ in capital area if estate_$ESTATE$ loyalty < 30 |
| `pick_random_estate_if_present` | Estates | flag, estate_action | Pick random present estate not flagged estate_<e>_$flag$; optional $estate_action$ = estate |
| `give_estate_land_share_small` | Estates | estate | +1% land to $estate$ |
| `give_estate_land_share_medium` | Estates | estate | +2% land |
| `give_estate_land_share_large` | Estates | estate | +3% land |
| `give_estate_land_share_massive` | Estates | estate | +5% land |
| `give_estate_land_share_gigantic` | Estates | estate | +10% land |
| `give_estate_land_share_init` | Estates | estate | Initial land grant |
| `take_estate_land_share_small` | Estates | estate | -1% land from $estate$ |
| `take_estate_land_share_medium` | Estates | estate | -2% land |
| `take_estate_land_share_large` | Estates | estate | -3% land |
| `take_estate_land_share_massive` | Estates | estate | -5% land |
| `take_estate_land_share_gigantic` | Estates | estate | -10% land |
| `apply_estate_monopoly_modifier` | Estates | privilege | Monopoly modifier for $privilege$ (vanilla port) |
| `remove_estate_monopoly_modifier` | Estates | privilege | Remove monopoly modifier for $privilege$ |
| `spawn_rebels_seize_land_switch` | Estates | - | Rebel spawn after land seizure |
| `sell_titles_amount_small` | Estates | ESTATE | If sell_titles_to_$ESTATE$: +5% land share, +0.5y estate land income |
| `sell_titles_amount_medium` | Estates | ESTATE | Sell titles (medium) |
| `sell_titles_amount_large` | Estates | ESTATE | Sell titles (large) |
| `sell_titles_amount_huge` | Estates | ESTATE | Sell titles (huge) |
| `execute_estate_leader` | Estates | ESTATE | -1 stab, -25 influence (20y), -25 loyalty to $ESTATE$ |
| `add_stability_or_adm_power` | Gameplay | - | +1 stab, or +50 ADM if stab >= 3 |
| `spawn_pretender_rebels` | Gameplay | SIZE, UNREST, TAG | spawn_rebels pretender_rebels size $SIZE$ unrest $UNREST$ friend $TAG$ |
| `increase_legitimacy_small_effect` | Gameplay | - | Gov-aware legitimacy/equivalent +small |
| `increase_legitimacy_medium_effect` | Gameplay | - | Gov-aware legitimacy +medium |
| `reduce_legitimacy_small_effect` | Gameplay | - | Gov-aware legitimacy -small |
| `reduce_legitimacy_medium_effect` | Gameplay | - | Gov-aware legitimacy -medium |
| `increase_religious_currency_effect` | Gameplay | - | Religion-aware currency (piety/fervor/...) + |
| `reduce_religious_currency_effect` | Gameplay | - | Religion-aware currency - |
| `add_mutual_opinion_modifier_effect` | General | scope_country, opinion_modifier | Opinion modifier both ways with $scope_country$ |
| `add_or_extend_province_modifier_effect` | General | MODIFIER, DURATION | Extend $MODIFIER$ by $DURATION$ or add it |
| `grant_immortality` | General | - | add_ruler_modifier immortality (permanent) |
| `damage_legitimacy_rebels` | General | - | -50 legitimacy/republican tradition/horde unity/devotion by gov type |
| `choose_random_development_bonus_effect` | General | - | Sets one of add_base_{tax,production,manpower}_flag on province |
| `apply_random_development_bonus_bonus_effect` | General | - | Applies dev bonus per flag |
| `clear_random_development_bonus_flags_effect` | General | - | Clears those flags |
| `add_scaled_estate_advisor` | Generic Effects | ESTATE, COST, ADVISOR, HIGH, MED | Estate-influence-scaled advisor (vanilla port) |
| `add_scaled_estate_advisor_internal` | Generic Effects | ESTATE, HIGH, ADVISOR, COST, MED | Internal helper |
| `add_scaled_adm_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add adm_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_dip_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add dip_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_mil_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add mil_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_yearly_gold` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add yearly_gold: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_yearly_manpower` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add yearly_manpower: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_yearly_sailors` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add yearly_sailors: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_army_tradition` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add army_tradition: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_navy_tradition` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add navy_tradition: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_army_professionalism` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add army_professionalism: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_absolutism` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add absolutism: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_legitimacy_value` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add legitimacy_value: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_mil_soc` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add mil_soc: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_tribal_allegiance` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add tribal_allegiance: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_general` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add general: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_admiral` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add admiral: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_conquistador` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add conquistador: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_explorer` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add explorer: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_rr_authority` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add rr_authority: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_rr_doom` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add rr_doom: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_fervor` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add fervor: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_karma` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add karma: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_church_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add church_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_papal_influence` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add papal_influence: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_patriarch_authority` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add patriarch_authority: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_harmony` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add harmony: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_piety` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add piety: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_prestige` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add prestige: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_mercantilism` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add mercantilism: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_splendor` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add splendor: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_corruption` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add corruption: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_inflation` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add inflation: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_war_exhaustion` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add war_exhaustion: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_reform_progress` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add reform_progress: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_innovativeness` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add innovativeness: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `randomise_goods_price` | Goods Price | - | on_yearly_pulse: random change_price shortage/surplus on a trade good (1095d) |
| `change_government_effect` | Government | TYPE, REFORM, LEGACY | change_government $TYPE$ + add_government_reform $REFORM$ (Dharma) else set_legacy_government $LEGACY$ |
| `ideagroups_on_battle_lost_country_effect` | Ideagroups | - | on_battle_lost_country: fallout_law_ideas_2 capture-general events (fallout_ideagroups.10/.11) |
| `execute_event_immediate` | Missions | EVENT | Fire $EVENT$ now, set mission_active flag + tooltip |
| `execute_event_in_5_years` | Missions | EVENT | Fire $EVENT$ in 1800 days, set mission_active |
| `execute_event_in_10_years` | Missions | EVENT | Fire $EVENT$ in 10y |
| `execute_event_in_15_years` | Missions | EVENT | Fire $EVENT$ in 15y |
| `execute_event_in_20_years` | Missions | EVENT | Fire $EVENT$ in 20y |
| `execute_event_in_25_years` | Missions | EVENT | Fire $EVENT$ in 25y |
| `trigger_mission_cooldown` | Missions | - | mission_cooldown modifier 365d |
| `reset_teleport_options` | Molecular Relocation | - | clr show_portal_option_1..99 |
| `reset_teleport_selection` | Molecular Relocation | - | clr selected_*_portal_province flags |
| `build_start_portal_list` | Molecular Relocation | - | Saves owned provinces with ROOT units as start_portal_option_N |
| `build_hostile_end_portal_list` | Molecular Relocation | TAG | Saves $TAG$ provinces as end portal options (show_portal_option_N) |
| `set_head_of_faction` | NCR Faction | faction | Move head_of_$faction$ modifier to this country |
| `set_member_of_faction` | NCR Faction | faction | Add member_of_$faction$ |
| `destroy_faction` | NCR Faction | faction | Remove head/member modifiers from all, clr $faction$_exists |
| `update_faction_modifier` | NCR Faction | FACTION_MODIFIER_FLAG, FACTION, MODIFIER | Monthly: step members' $MODIFIER$_1..3 to match global $FACTION_MODIFIER_FLAG$_N |
| `show_faction_modifier_leader` | NCR Faction | FACTION_MODIFIER_FLAG, MODIFIER | Leader-side tooltip + advance global flag $FLAG$_1..3 |
| `build_faction_roster` | NCR Faction | FACTION | Save faction_leader and faction_member_1..20 event targets (Status Report loc) |
| `set_slavery_allowed` | National Policy | - | Tooltip only (empty hidden_effect) |
| `set_slavery_forbidden` | National Policy | - | set_estate_privilege policy_forbid_slavery |
| `set_gambling_allowed` | National Policy | - | Tooltip only |
| `set_gambling_forbidden` | National Policy | - | set_estate_privilege policy_forbid_gambling |
| `set_prostitution_allowed` | National Policy | - | Tooltip only |
| `set_prostitution_forbidden` | National Policy | - | set_estate_privilege policy_forbid_prostitution |
| `set_narcotics_allowed` | National Policy | - | Tooltip only |
| `set_narcotics_forbidden` | National Policy | - | set_estate_privilege policy_forbid_narcotics |
| `set_scavenging_allowed` | National Policy | - | Tooltip only |
| `set_scavenging_forbidden` | National Policy | - | set_estate_privilege policy_forbid_scavenging |
| `apply_nuclear_strike_effect` | Nuclear Strike | - | AE to victim(50)/others(10), nuked_province 50y on target area, kill_units, notify victim (fallout_nuclear_strike.2) |
| `set_wastelander_administration` | Pops | - | pop_administration_id = 1; tech -> tech_ncr (ncr reforms) / tech_new_vegas (new_vegas_reform) / tech_wastelander |
| `set_raider_administration` | Pops | - | pop_administration_id = 2; tech group -> tech_raider |
| `set_tribal_administration` | Pops | - | pop_administration_id = 3; tech group -> tech_tribal |
| `set_robot_administration` | Pops | - | pop_administration_id = 4; tech group -> tech_robot |
| `set_super_mutant_administration` | Pops | - | pop_administration_id = 5; tech group -> tech_super_mutant |
| `set_ghoul_administration` | Pops | - | pop_administration_id = 6; tech group -> tech_ghoul |
| `set_swampfolk_administration` | Pops | - | pop_administration_id = 7; tech group -> tech_swampfolk |
| `set_synth_administration` | Pops | - | pop_administration_id = 8; tech group unchanged (change commented out) |
| `set_rodent_administration` | Pops | - | pop_administration_id = 9; tech group -> tech_rodent |
| `set_beastlord_administration` | Pops | - | pop_administration_id = 10; tech group -> tech_beastlord |
| `set_alien_administration` | Pops | - | pop_administration_id = 11; tech group -> tech_alien |
| `set_deathclaw_administration` | Pops | - | pop_administration_id = 12; tech group -> tech_deathclaw |
| `set_fungal_administration` | Pops | - | pop_administration_id = 13; tech group -> tech_fungal |
| `set_dwarf_administration` | Pops | - | pop_administration_id = 14; tech group -> tech_dwarf |
| `set_legion_administration` | Pops | - | pop_administration_id = 15; tech group -> tech_caesars_legion |
| `set_bos_administration` | Pops | - | pop_administration_id = 16; tech group -> tech_bos |
| `set_coa_administration` | Pops | - | pop_administration_id = 17; tech group -> tech_children_of_the_atom |
| `set_vault_administration` | Pops | - | pop_administration_id = 18; tech group -> tech_vault_dweller |
| `set_institute_administration` | Pops | - | pop_administration_id = 19; tech group -> tech_commonwealth |
| `set_enclave_administration` | Pops | - | pop_administration_id = 20; tech group -> tech_enclave |
| `set_shi_administration` | Pops | - | pop_administration_id = 21; tech group -> tech_shi |
| `add_high_pop_wastelander` | Pops | - | Province: set pop_wastelander_high (removes other tiers of that type) |
| `add_med_pop_wastelander` | Pops | - | Province: set pop_wastelander_med (removes other tiers of that type) |
| `add_low_pop_wastelander` | Pops | - | Province: set pop_wastelander_low (removes other tiers of that type) |
| `add_high_pop_raider` | Pops | - | Province: set pop_raider_high (removes other tiers of that type) |
| `add_med_pop_raider` | Pops | - | Province: set pop_raider_med (removes other tiers of that type) |
| `add_low_pop_raider` | Pops | - | Province: set pop_raider_low (removes other tiers of that type) |
| `add_high_pop_tribal` | Pops | - | Province: set pop_tribal_high (removes other tiers of that type) |
| `add_med_pop_tribal` | Pops | - | Province: set pop_tribal_med (removes other tiers of that type) |
| `add_low_pop_tribal` | Pops | - | Province: set pop_tribal_low (removes other tiers of that type) |
| `add_high_pop_robot` | Pops | - | Province: set pop_robot_high (removes other tiers of that type) |
| `add_med_pop_robot` | Pops | - | Province: set pop_robot_med (removes other tiers of that type) |
| `add_low_pop_robot` | Pops | - | Province: set pop_robot_low (removes other tiers of that type) |
| `add_high_pop_super_mutant` | Pops | - | Province: set pop_super_mutant_high (removes other tiers of that type) |
| `add_med_pop_super_mutant` | Pops | - | Province: set pop_super_mutant_med (removes other tiers of that type) |
| `add_low_pop_super_mutant` | Pops | - | Province: set pop_super_mutant_low (removes other tiers of that type) |
| `add_high_pop_ghoul` | Pops | - | Province: set pop_ghoul_high (removes other tiers of that type) |
| `add_med_pop_ghoul` | Pops | - | Province: set pop_ghoul_med (removes other tiers of that type) |
| `add_low_pop_ghoul` | Pops | - | Province: set pop_ghoul_low (removes other tiers of that type) |
| `add_high_pop_swampfolk` | Pops | - | Province: set pop_swampfolk_high (removes other tiers of that type) |
| `add_med_pop_swampfolk` | Pops | - | Province: set pop_swampfolk_med (removes other tiers of that type) |
| `add_low_pop_swampfolk` | Pops | - | Province: set pop_swampfolk_low (removes other tiers of that type) |
| `add_high_pop_synth` | Pops | - | Province: set pop_synth_high (removes other tiers of that type) |
| `add_med_pop_synth` | Pops | - | Province: set pop_synth_med (removes other tiers of that type) |
| `add_low_pop_synth` | Pops | - | Province: set pop_synth_low (removes other tiers of that type) |
| `add_high_pop_rodent` | Pops | - | Province: set pop_rodent_high (removes other tiers of that type) |
| `add_med_pop_rodent` | Pops | - | Province: set pop_rodent_med (removes other tiers of that type) |
| `add_low_pop_rodent` | Pops | - | Province: set pop_rodent_low (removes other tiers of that type) |
| `add_high_pop_beastlord` | Pops | - | Province: set pop_beastlord_high (removes other tiers of that type) |
| `add_med_pop_beastlord` | Pops | - | Province: set pop_beastlord_med (removes other tiers of that type) |
| `add_low_pop_beastlord` | Pops | - | Province: set pop_beastlord_low (removes other tiers of that type) |
| `add_high_pop_alien` | Pops | - | Province: set pop_alien_high (removes other tiers of that type) |
| `add_med_pop_alien` | Pops | - | Province: set pop_alien_med (removes other tiers of that type) |
| `add_low_pop_alien` | Pops | - | Province: set pop_alien_low (removes other tiers of that type) |
| `add_high_pop_deathclaw` | Pops | - | Province: set pop_deathclaw_high (removes other tiers of that type) |
| `add_med_pop_deathclaw` | Pops | - | Province: set pop_deathclaw_med (removes other tiers of that type) |
| `add_low_pop_deathclaw` | Pops | - | Province: set pop_deathclaw_low (removes other tiers of that type) |
| `add_high_pop_fungal` | Pops | - | Province: set pop_fungal_high (removes other tiers of that type) |
| `add_med_pop_fungal` | Pops | - | Province: set pop_fungal_med (removes other tiers of that type) |
| `add_low_pop_fungal` | Pops | - | Province: set pop_fungal_low (removes other tiers of that type) |
| `add_high_pop_dwarf` | Pops | - | Province: set pop_dwarf_high (removes other tiers of that type) |
| `add_med_pop_dwarf` | Pops | - | Province: set pop_dwarf_med (removes other tiers of that type) |
| `add_low_pop_dwarf` | Pops | - | Province: set pop_dwarf_low (removes other tiers of that type) |
| `add_high_pop_legion` | Pops | - | Province: set pop_legion_high (removes other tiers of that type) |
| `add_med_pop_legion` | Pops | - | Province: set pop_legion_med (removes other tiers of that type) |
| `add_low_pop_legion` | Pops | - | Province: set pop_legion_low (removes other tiers of that type) |
| `add_high_pop_bos` | Pops | - | Province: set pop_bos_high (removes other tiers of that type) |
| `add_med_pop_bos` | Pops | - | Province: set pop_bos_med (removes other tiers of that type) |
| `add_low_pop_bos` | Pops | - | Province: set pop_bos_low (removes other tiers of that type) |
| `add_high_pop_coa` | Pops | - | Province: set pop_coa_high (removes other tiers of that type) |
| `add_med_pop_coa` | Pops | - | Province: set pop_coa_med (removes other tiers of that type) |
| `add_low_pop_coa` | Pops | - | Province: set pop_coa_low (removes other tiers of that type) |
| `add_high_pop_vault_dweller` | Pops | - | Province: set pop_vault_dweller_high (removes other tiers of that type) |
| `add_med_pop_vault_dweller` | Pops | - | Province: set pop_vault_dweller_med (removes other tiers of that type) |
| `add_low_pop_vault_dweller` | Pops | - | Province: set pop_vault_dweller_low (removes other tiers of that type) |
| `add_high_pop_institute` | Pops | - | Province: set pop_institute_high (removes other tiers of that type) |
| `add_med_pop_institute` | Pops | - | Province: set pop_institute_med (removes other tiers of that type) |
| `add_low_pop_institute` | Pops | - | Province: set pop_institute_low (removes other tiers of that type) |
| `add_high_pop_enclave` | Pops | - | Province: set pop_enclave_high (removes other tiers of that type) |
| `add_med_pop_enclave` | Pops | - | Province: set pop_enclave_med (removes other tiers of that type) |
| `add_low_pop_enclave` | Pops | - | Province: set pop_enclave_low (removes other tiers of that type) |
| `add_high_pop_shi` | Pops | - | Province: set pop_shi_high (removes other tiers of that type) |
| `add_med_pop_shi` | Pops | - | Province: set pop_shi_med (removes other tiers of that type) |
| `add_low_pop_shi` | Pops | - | Province: set pop_shi_low (removes other tiers of that type) |
| `upgrade_pop` | Pops | TYPE | Province pop $TYPE$: none->low->med->high |
| `downgrade_pop` | Pops | TYPE | Province pop $TYPE$: high->med->low->none |
| `downgrade_all_pop` | Pops | - | downgrade_pop for every type |
| `add_base_pops` | Pops | TYPE | All owned provinces get $TYPE$ pop: dev<8 low, 8-15 med, >=16 high |
| `add_pops_to_terrain` | Pops | TERRAIN, TYPE | As add_base_pops but only has_terrain = $TERRAIN$ |
| `update_random_seed` | Random | - | Monthly: set exactly one random_seed_1..10 country flag |
| `apply_religious_propaganda_effect` | Religious Propaganda | - | Fires fallout_religious_propaganda.2 on owner of selected_domain_province |
| `set_scavenging_variables` | Scavenging | - | Init stash_* variables to 0 (startup.2) |
| `start_scavenging_expedition` | Scavenging | - | Flags scavenging_expedition_begins/active; expedition_progress=0, cap 6 (random focus) or 20, -2 with scavenging_encourged_reform |
| `advance_expedition_progress` | Scavenging | - | expedition_progress +1 (clamped to cap) |
| `advance_expedition_progress_massively` | Scavenging | - | expedition_progress +3 (clamped) |
| `reduce_expedition_progress` | Scavenging | - | -1; ends expedition if < 0 |
| `reset_expedition` | Scavenging | - | expedition_progress = 0 |
| `end_scavenging_expedition` | Scavenging | - | Fires fallout_scavenging.101, clears flags/progress |
| `unlock_schematic` | Schematics | schematic | set schematic_$schematic$ flag + global discovered_schematic_$schematic$ |
| `remove_schematic` | Schematics | schematic | clr both flags |
| `steal_schematic` | Schematics | schematic | Give schematic to ROOT; target (event_target:schematic_heist_target) gets schematic_$schematic$_stolen and loses it |
| `transfer_schematics` | Schematics | - | transfer_schematic for every schematic (on_annexed) |
| `transfer_schematic` | Schematics | schematic | Move schematic_$schematic$ flag from FROM to ROOT |
| `save_schematic_location` | Schematics | schematic | Save current_owner_$schematic$ event target (REB if undiscovered) |
| `reset_heist__raider` | Schematics | - | Clear heist flags on raider |
| `reset_heist__target` | Schematics | - | Clear heist flags on target |
| `schematic_focus_cost` | Schematics | - | -500/-300/-150 ducats by is_primitive/urban_scavenger |
| `clear_schematic_focus` | Schematics | - | clr schematic_focus_* flags |
| `reward_schematic` | Schematics | - | Random undiscovered schematic event (fallout_schematic.N) per focus flag |
| `for` | Scripting | amount, effect | Loop: run $effect$ $amount$ times (ForLoopCounter variable; by Stiopa) |
| `set_default_variables` | Setup | - | nuke_stockpile = 0 (startup.2, on_country_creation) |
| `spawn_elite_infantry` | Special Units | ESTATE | Spawns rajput_infantry at capital scaled by provinces with $ESTATE$ (legacy) |
| `spawn_elite_cavalry` | Special Units | ESTATE | Elite cavalry variant (legacy) |
| `spawn_infantry` | Special Units | ESTATE | Infantry scaled by $ESTATE$ provinces |
| `spawn_cavalry` | Special Units | ESTATE | Cavalry scaled by $ESTATE$ provinces |
| `clear_specialization_modifiers_effect` | Specialization | - | Remove speciality_*_modifier (modifiers undefined: dead) |
| `conduct_subject_investment` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Pay gold+power (250/500/1000/... and 50/100/150) and step subject_$TYPE$_N on event_target:current_subject |
| `subject_investment_lack_gold` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Tooltip branch: insufficient gold |
| `subject_investment_lack_power` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Tooltip branch: insufficient power |
| `subject_investment_lack_all` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Tooltip branch: insufficient both |
| `teleport_unit_with_any_amount` | Teleport | - | Unrolled 1000..1 x inf/cav/art calls to teleport all ROOT units from chosen_start_portal to chosen_end_portal |
| `teleport_units_with_type_and_amount_effect` | Teleport | amount, [[spawn_infantry]]/[[spawn_cavalry]]/[[spawn_artillery]] | If start portal has $amount$ of type: kill_units there, spawn same via `for` at end portal |

### 3.2 Scripted triggers (`common/scripted_triggers/`)

| Trigger | File | Params | Purpose |
|---|---|---|---|
| `has_adm_advisor` | Advisor | - | Has ADM advisor |
| `has_dip_advisor` | Advisor | - | Has DIP advisor |
| `has_mil_advisor` | Advisor | - | Has MIL advisor |
| `has_manufactory_building` | Buildings | - | Province has any manufactory |
| `has_fort_building` | Buildings | - | Province has any fbs_fort_* |
| `is_pre_existing_bunker` | Bunker System | - | EMPTY body (always true) |
| `is_valid_bunker_race` | Bunker System | - | culture_group brotherhood_group or enclave_group |
| `is_invalid_bunker_race` | Bunker System | - | NOT valid bunker race |
| `is_bunker_province` | Bunker System | - | has bunker_depth_level_0 modifier |
| `is_bunker_level_0` | Bunker System | - | province_bunker_level == 0 (variable band) |
| `is_bunker_level_1` | Bunker System | - | province_bunker_level == 1 (variable band) |
| `is_bunker_level_2` | Bunker System | - | province_bunker_level == 2 (variable band) |
| `is_bunker_level_3` | Bunker System | - | province_bunker_level == 3 (variable band) |
| `is_bunker_level_4` | Bunker System | - | province_bunker_level == 4 (variable band) |
| `is_bunker_level_5` | Bunker System | - | province_bunker_level == 5 (variable band) |
| `is_bunker_level_6` | Bunker System | - | province_bunker_level == 6 (variable band) |
| `is_bunker_level_7` | Bunker System | - | province_bunker_level == 7 (variable band) |
| `is_bunker_level_8` | Bunker System | - | province_bunker_level == 8 (variable band) |
| `is_bunker_level_9` | Bunker System | - | province_bunker_level == 9 (variable band) |
| `is_bunker_level_10` | Bunker System | - | province_bunker_level == 10 (variable band) |
| `own_header` | Caravan | - | Tooltip-only header (OWN_HEADER) |
| `is_valid_caravan_province` | Caravan | - | Land, not provinces 6-9 |
| `has_caravan_marker` | Caravan | - | Province has any of the 12 <caravan>_marker modifiers |
| `highest_supply_limit_in_area` | Emperor | - | Vanilla port |
| `has_no_manufactory_trigger` | Emperor | - | Vanilla port |
| `root_can_build_manufactory_here_trigger` | Emperor | - | Vanilla port |
| `has_any_estates` | Estate | - | Has any of the 5 estates |
| `has_agenda_estates` | Estate | - | Has estate able to give agendas |
| `crown_stronger_than_estate` | Estate | estate | (comment says removed) |
| `has_bureaucrats_trade_good_trigger` | Estate | - | Province trade good favoured by estate |
| `has_traders_trade_good_trigger` | Estate | - | Same, for that estate |
| `has_officers_trade_good_trigger` | Estate | - | Same, for that estate |
| `has_citizens_trade_good_trigger` | Estate | - | Same, for that estate |
| `has_tribals_trade_good_trigger` | Estate | - | Same, for that estate |
| `has_immortal_ruler` | Government | - | Ruler has immortality modifier |
| `is_west_coast_wasteland` | Map | - | Region group check |
| `is_northern_wasteland` | Map | - | Region group check |
| `is_mexican_wasteland` | Map | - | Region group check |
| `is_east_coast_wasteland` | Map | - | Region group check |
| `has_no_previous_discoveries` | Map | - | Discovery helper |
| `has_no_active_mission` | Missions | - | NOT mission_active flag |
| `has_legion_missions` | Missions | - | Mission-tree eligibility |
| `has_think_tank_missions` | Missions | - | Mission-tree eligibility |
| `has_new_vegas_missions` | Missions | - | Mission-tree eligibility |
| `has_zetan_missions` | Missions | - | Mission-tree eligibility |
| `has_ncr_missions` | Missions | - | Mission-tree eligibility |
| `has_institute_missions` | Missions | - | Mission-tree eligibility |
| `has_enclave_missions` | Missions | - | Mission-tree eligibility |
| `has_vault_missions` | Missions | - | Mission-tree eligibility |
| `has_bos_missions` | Missions | - | Mission-tree eligibility |
| `has_super_mutant_missions` | Missions | - | Mission-tree eligibility |
| `has_settler_missions` | Missions | - | Mission-tree eligibility |
| `has_raider_missions` | Missions | - | Mission-tree eligibility |
| `has_tribal_missions` | Missions | - | Mission-tree eligibility |
| `is_west_coast` | Missions | - | Capital region check (missions) |
| `is_central_plains` | Missions | - | Capital region check |
| `is_gulf` | Missions | - | Capital region check |
| `is_east_coast` | Missions | - | Capital region check |
| `is_canada` | Missions | - | Capital region check |
| `not_in_mission_cooldown` | Missions | - | NOT mission_cooldown modifier |
| `ruler_has_good_adm_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `ruler_has_good_dip_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `ruler_has_good_mil_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `ruler_has_bad_adm_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `ruler_has_bad_dip_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `ruler_has_bad_mil_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `heir_has_good_adm_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `heir_has_good_dip_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `heir_has_good_mil_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `heir_has_bad_adm_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `heir_has_bad_dip_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `heir_has_bad_mil_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `consort_has_good_adm_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `consort_has_good_dip_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `consort_has_good_mil_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `consort_has_bad_adm_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `consort_has_bad_dip_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `consort_has_bad_mil_personality` | Monarch | - | Ruler/heir/consort good/bad personality for category |
| `cannot_join_ncr` | NCR Faction | - | NOT culture_group = wastelander_group |
| `is_primitive_state` | Nations | - | Province/state type helper |
| `is_urban_state` | Nations | - | Province/state type helper |
| `is_scientific_state` | Nations | - | Province/state type helper |
| `is_west_coast_chapter` | Nations | - | BoS chapter location helper |
| `is_east_coast_chapter` | Nations | - | BoS chapter location helper |
| `is_midwest_chapter` | Nations | - | BoS chapter location helper |
| `is_prewar_nation` | Nations | - | Tag list: prewar nations |
| `is_prewar_state` | Nations | - | Prewar state helper |
| `is_unswitchable_nation` | Nations | - | tag = ZET (cannot switch tag) |
| `is_unique_nation` | Nations | - | Tags AI cannot regional-switch |
| `is_primitive_country` | Nations | - | Tech group raider/tribal/super_mutant/swampfolk/rodent/children |
| `is_civilized_country` | Nations | - | Civilized tech groups |
| `is_tainted_country` | Nations | - | "Tainted" tech groups (raider, tribal, legion, ...) |
| `has_slavery_allowed` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_slavery_forbidden` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_gambling_allowed` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_gambling_forbidden` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_prostitution_allowed` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_prostitution_forbidden` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_narcotics_allowed` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_narcotics_forbidden` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_scavenging_allowed` | Policies | - | Checks policy_forbid_* estate privilege |
| `has_scavenging_forbidden` | Policies | - | Checks policy_forbid_* estate privilege |
| `is_human_administration` | Pops | - | Admin is one of 11 human types |
| `is_humanlike_administration` | Pops | - | Human + super mutant/ghoul/beastlord |
| `is_same_administration` | Pops | - | ROOT and FROM share admin (has typo bug, see below) |
| `is_wastelander_administration` | Pops | - | pop_administration_id == 1 |
| `is_raider_administration` | Pops | - | pop_administration_id == 2 |
| `is_tribal_administration` | Pops | - | pop_administration_id == 3 |
| `is_robot_administration` | Pops | - | pop_administration_id == 4 |
| `is_super_mutant_administration` | Pops | - | pop_administration_id == 5 |
| `is_ghoul_administration` | Pops | - | pop_administration_id == 6 |
| `is_swampfolk_administration` | Pops | - | pop_administration_id == 7 |
| `is_synth_administration` | Pops | - | pop_administration_id == 8 |
| `is_rodent_administration` | Pops | - | pop_administration_id == 9 |
| `is_beastlord_administration` | Pops | - | pop_administration_id == 10 |
| `is_alien_administration` | Pops | - | pop_administration_id == 11 |
| `is_deathclaw_administration` | Pops | - | pop_administration_id == 12 |
| `is_fungal_administration` | Pops | - | pop_administration_id == 13 |
| `is_dwarf_administration` | Pops | - | pop_administration_id == 14 |
| `is_legion_administration` | Pops | - | pop_administration_id == 15 |
| `is_bos_administration` | Pops | - | pop_administration_id == 16 |
| `is_coa_administration` | Pops | - | pop_administration_id == 17 |
| `is_vault_administration` | Pops | - | pop_administration_id == 18 |
| `is_institute_administration` | Pops | - | pop_administration_id == 19 |
| `is_enclave_administration` | Pops | - | pop_administration_id == 20 |
| `is_shi_administration` | Pops | - | pop_administration_id == 21 |
| `cannot_breed` | Pops | - | Robot/super mutant/rodent admin or synthetic cultures |
| `has_any_wastelander_pop` | Pops | - | Province has pop_wastelander_{high,med,low} |
| `has_any_raider_pop` | Pops | - | Province has pop_raider_{high,med,low} |
| `has_any_tribal_pop` | Pops | - | Province has pop_tribal_{high,med,low} |
| `has_any_robot_pop` | Pops | - | Province has pop_robot_{high,med,low} |
| `has_any_super_mutant_pop` | Pops | - | Province has pop_super_mutant_{high,med,low} |
| `has_any_ghoul_pop` | Pops | - | Province has pop_ghoul_{high,med,low} |
| `has_any_swampfolk_pop` | Pops | - | Province has pop_swampfolk_{high,med,low} |
| `has_any_synth_pop` | Pops | - | Province has pop_synth_{high,med,low} |
| `has_any_rodent_pop` | Pops | - | Province has pop_rodent_{high,med,low} |
| `has_any_beastlord_pop` | Pops | - | Province has pop_beastlord_{high,med,low} |
| `has_any_alien_pop` | Pops | - | Province has pop_alien_{high,med,low} |
| `has_any_deathclaw_pop` | Pops | - | Province has pop_deathclaw_{high,med,low} |
| `has_any_fungal_pop` | Pops | - | Province has pop_fungal_{high,med,low} |
| `has_any_dwarf_pop` | Pops | - | Province has pop_dwarf_{high,med,low} |
| `has_any_legion_pop` | Pops | - | Province has pop_legion_{high,med,low} |
| `has_any_bos_pop` | Pops | - | Province has pop_bos_{high,med,low} |
| `has_any_coa_pop` | Pops | - | Province has pop_coa_{high,med,low} |
| `has_any_vault_dweller_pop` | Pops | - | Province has pop_vault_dweller_{high,med,low} |
| `has_any_institute_pop` | Pops | - | Province has pop_institute_{high,med,low} |
| `has_any_enclave_pop` | Pops | - | Province has pop_enclave_{high,med,low} |
| `has_any_shi_pop` | Pops | - | Province has pop_shi_{high,med,low} |
| `has_any_high_pop` | Pops | - | Province has any *_high pop |
| `has_any_med_pop` | Pops | - | Province has any *_med pop |
| `has_any_low_pop` | Pops | - | Province has any *_low pop |
| `has_any_pop` | Pops | - | Province has any pop |
| `has_no_pops` | Pops | - | NOT has_any_pop |
| `has_any_schematic` | Scavenging | - | Has any schematic_* flag |
| `has_schematic_focus_cost` | Scavenging | - | Can afford schematic_focus_cost |
| `is_primitive_scavenger` | Scavenging | - | Primitive tech groups (cost 500) |
| `is_urban_scavenger` | Scavenging | - | Urban tech groups (cost 300) |
| `hidden_progressive_opinion_for_specialization_trigger` | Specialization | - | Opinion ladder (dead system) |
| `knows_of_specialization_country_capital_trigger` | Specialization | - | ROOT has discovered FROM capital (dead system) |
| `has_specialization_trigger` | Specialization | - | Has speciality_* modifier (dead system) |
| `has_any_subject_investment_of` | Subject Management | TYPE | Subject has subject_$TYPE$_1..5 |
| `subject_investment_valid_check` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | current_subject < tier 5 and ROOT can afford next tier |
| `subject_investment_lack_gold_check` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Can't afford gold |
| `subject_investment_lack_power_check` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Can't afford power |
| `subject_investment_lack_all_check` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Can't afford both |
| `subject_investment_max_check` | Subject Management | TYPE | Subject at tier 5 |
| `is_subject_other_than_tributary_trigger` | Subjects | - | Vanilla port |
| `is_free_or_tributary_trigger` | Subjects | - | Vanilla port |
| `has_dharma_elephants_trigger` | Vanilla | - | Vanilla leftover |

---

## 4. Naming conventions

**Files**: `Effect - <System>.txt`, `Triggers - <System>.txt`, `events/System - <System>.txt` (mechanics), `events/Flavour - <Tag/Place>.txt` (story), `events/Script - <x>.txt` (plumbing), `decisions/System - *.txt` / `Flavour - *.txt`, `common/event_modifiers/<System or Faction>.txt`, `common/static_modifiers/Fallout - <System>.txt`, `common/triggered_modifiers/System - *.txt` / `Flavour - *.txt`, `common/government_mechanics/Fallout_<Mechanic>.txt`, `customizable_localization/Fallout - <System>.txt`, `common/ideas/NI - <Tag Name>.txt` / `NI Group - <Group>.txt` / `Ideagroups - ADM|DIP|MIL.txt`, `common/policies/<ADM|DIP|MIL> - <Group>.txt`, `common/countries/<TAG> - <Name>.txt` (history uses the same filename).

**Event namespaces**: system events mostly use `fallout_<system>` (`fallout_doctrine`, `fallout_scavenging`, `fallout_schematic_*`, `fallout_bunker_system`, `fallout_nuclear_program`, `fallout_status_report`, …). Older ones don't (`caravans`, `estate_system`, `pop_setup`, `pop_influx`, `gambling`, `law_setup`, `startup`, `processor`, `cults`). Menu-loop convention: `.1` = menu, `.5x` = helpers/loops, `.6x` = notifications, `.99` = reset, `.100+` = setup/system.

**Scripted effects/triggers**: snake_case verbs. `set_<x>_administration` / `is_<x>_administration`; `add_<tier>_pop_<type>` / `has_any_<type>_pop`; `set_<policy>_{allowed,forbidden}` / `has_<policy>_{allowed,forbidden}`; `<thing>_effect` / `<thing>_trigger` suffix on vanilla ports; `build_*_list` / `reset_*` for pickers; `is_bunker_level_N`; `*_check` for subject investment triggers. Params are UPPERCASE in newer code (`$TYPE$`, `$ESTATE$`, `$TAG$`, `$MODIFIER$`, `$FACTION$`) and lowercase in some older code (`$schematic$`, `$faction$`, `$estate$`, `$amount$`, `$effect$`).

**Flags** (484 distinct `set_country_flag` names):
- `show_<picker>_option_N` (198) — menu option gating (domain/portal).
- `schematic_<id>`, `schematic_focus_<id>`, `schematic_<id>_stolen`, global `discovered_schematic_<id>`.
- `generate_fm_<advisor>` — advisor picker.
- `siege_type_N`, `homeland_type_N`, `rebel_doctrine_type_N`, `doctrine_*` — doctrines.
- `random_seed_N`; `processor`; `completed_*` / `*_setup` guards (`completed_startup`, `completed_country_startup`, `country_pop_setup`, `law_setup_setup`, `set_caravan_markers`, `setup_bunker_provinces`).
- `estate_<estate>_<flag>` (agenda/estate pickers), `sell_titles_to_<estate>`.
- `heist_type_*`, `heist_defence_*`, `schematic_heist_active`, `schematic_heist_target`.
- `scavenging_expedition_begins|active`, `mission_active`.
- Global: `ncr_authority_<bonus>[_1..3]`, `<faction>_exists`, `enable_event_logging`, `setup_chinese_incursion`, `setup_zetan_assault`, `courier_*`, `van_graff*`.
- Province: `selected_domain_province`, `selected_start_portal_province`, `selected_end_portal_province`, `add_base_{tax,production,manpower}_flag`.

**Variables** (`which =`): `pop_administration_id`, `province_bunker_level`, `expedition_progress`, `expedition_progress_cap`, `nuke_stockpile`, `stash_*`, `ForLoopCounter`, `race_id`, `province_{adm,dip,mil}_var`, `develop_x_category`, `estate_<estate>_<agenda>_var|_variable`, institution names (`bottlecaps`, `robco`, `repconn`, `rads`, `power_armor`, `vault_tec`, `geck`), `civil_unrest`, `counter`, `ai_value` (diplo `ai_acceptance` entries).

**Modifiers**: pops `pop_<type>_<tier>`; admin `administration_<type>` (triggered); caravans `<company>_marker`, `mass_<good>_N`, `caravan_cooldown`, `local_caravan_*`; subjects `subject_<area>_N`; factions `head_of_<f>`, `member_of_<f>`, `<bonus>_N`; schematics `schematic_<id>` (triggered); bunker `bunker_depth_level_N`; cooldowns `<thing>_cooldown` (often `hidden = yes`); ages `age_bonus_<modifier>`; estates `<estate>_dominance`.

**Event targets**: `current_subject`, `selected_domain_province`, `domain_option_N`, `chosen_start_portal`, `chosen_end_portal`, `hostile_country`, `target_country`, `aggressor`, `victim`, `schematic_heist_target`, `current_owner_<schematic>`, `faction_leader`, `faction_member_N`, globals `Emperor`, `celestial_emperor`.

---

## 5. Country tags

- `common/country_tags/00_countries.txt` registers **357 tags** (header comment: "Tag Limit: 850 (522)"). They are grouped by comment headers into post-war "Commonwealths": Southwest (S. California, Nevada), Northwest (OR/ID/WA), Four States (UT/CO/AZ/NM), Great Midwest, Plains, Columbia (VA/MD/DC), New England, Eastern, Texas, East Central, Northern, Gulf, Canada, Mexico, Other, Formables. Base tags: `REB` Rebels, `PIR` Pirates, `NAT` Natives.
- Mapping pattern: `TAG = "countries/<TAG> - <Name>.txt"`. Examples: `NCR` New California Republic, `CAE` Caesar's Legion, `NVG` New Vegas, `BOS` Lost Hills Chapter, `ENC` Enclave, `GRK` Great Khans, `SHI` Shi, `ZET` (Zetans; `is_unswitchable_nation`), `COA` Children of Atom. Formable/regional tags: `X01` Empire of the Legion, `X02` Shi Empire, `X03` New Californian Empire, `X04` United States, `X05` The Brotherhood, `X06` New Canaan, `X07` Mexico, `X08` Canada, `X09` Zion Confederacy, `X10`–`X61` US states and Canadian provinces (`X51` The Capital Wasteland, `X52` The Commonwealth). To list all tags: `grep -o '^[A-Z0-9]\{3\} *= *"countries/[^"]*"' common/country_tags/00_countries.txt`.
- **Country file** (`common/countries/<TAG> - <Name>.txt`, e.g. `NCR - New California Republic.txt`): only `graphical_culture` (custom, e.g. `ncr_gfx`), `color`, `monarch_names`, `leader_names`, `ship_names`, `army_names`, `fleet_names`.
- **History** (`history/countries/<TAG> - <Name>.txt`, 357 files, one per tag): top-level `government`, `add_government_reform` (base form, e.g. `ncr_reform`), `technology_group` (drives pop/admin setup, see §2.1), `religion`, `primary_culture`, `capital`, National Policy calls (`set_slavery_forbidden = yes` …), `historical_friend/rival`. Then dated blocks (e.g. `2282.1.1 = { monarch = {...} add_ruler_personality … define_general … add_country_modifier … }`). The game starts at `2280.1.1` (defines); the bookmark is `common/bookmarks/2290 - Wild Wasteland.txt` (`date = 2290.1.1`).
- Starting distribution: tech groups are mostly raider (132), tribal (59), wastelander (54), ncr (34), ghoul (20), bos (10). Base reforms are mostly `raider_reform` (131), `settlement_reform` (66), `tribe_reform` (64), `ncr_state_reform` (32), `brotherhood_reform` (10).
- **Orphans**: 40 files in `common/countries/` are not registered in `00_countries.txt` and have no history (e.g. `AKR - Akron`, `BSL - Beastlords`, `TEX - Texak`, `DAL - Dallas`, `INC - Indiana Chapter`, `MNC - Minnesota Chapter`, `SIC - Sin City`, `TRT - Trinity`, …). These are dead tags.

---

## 6. Units, technology, ideas, policies

**Tech groups** (`common/technology.txt`, `groups = {…}`, start_level in brackets): wastelander(2) raider(1) tribal(1) super_mutant(1) robot(3) ghoul(1) bos(3) commonwealth(3) new_vegas(3) ncr(2) caesars_legion(2) enclave(3) shi(3) alien(3) great_khan(1) swampfolk(1) rodent(1) vault_dweller(2) children(1) triggermen(1) the_kings(1) children_of_the_atom(1) hubologist(2) mole_rat(1) deathclaw(1) yao_gaui(1) mirelurk(1) ghost(1) chinese(3) dwarf(2) beastlord(2) fungal(1). `tables` points to `technologies/{adm,dip,mil}.txt`. Groups double as "race/faction" markers across scripts (`is_primitive_country`, `is_tainted_country`, NI groups, unit triggers). `tech_mole_rat` has no units (and no country uses it). `tech_children` has only `child_soldier`.

**Technologies**: 41 per category, `year` from 2241 to 2765. MIL techs `enable` all land units directly (no `unit_type` gating by tech; the unit file decides who can use it). DIP tech enables the 4 generic ships `fm_galley_1`, `fm_heavy_ship_1`, `fm_trade_ship_1`, `fm_transport_1`. Every enabled unit exists. Decisions in `decisions/System - Technology.txt` switch tech group (`adopt_bos_tech` …).

**Units** (`common/units/*.txt`, 146 files incl. `info.txt`, a comment-only stat sheet: "1/2/3 = 6/12/18 pips"): one file per unit with `type` (infantry 81, cavalry 34, artillery 26 + 4 ships). There are two availability patterns: `unit_type = tech_<group>` (faction units, typically a grunt/trooper/commando triad, e.g. `wastelander_grunt/trooper/commando`, `ncr_grunt/trooper/ranger`, `brotherhood_scout/knight/paladin`, `legionary_recruit/soldier`, `prime_legionary`) or **no `unit_type` but a `trigger = { OR = { technology_group = … } }`** (21 shared vehicles/robots/artillery, e.g. `chevrolet_3100`, `m46_patton`, `m114_howitizer`, `eyebot`, `gunbot`). Creature lines are `<size>_<creature>_brute` / `<temper>_<creature>_charger` for deathclaw, mirelurk, rodent and yao_gaui.

**Idea groups** (`common/ideas/Ideagroups - ADM|DIP|MIL.txt`, 7 ideas each, all `fallout_<name>_ideas`):
- ADM (17): innovation, religious, citizenship, economic, expansion, administrative, harmony, law, development, absolutism, autonomy, settlement, plus religion-locked `creatorism`, `cult_of_mars`, `hubology`, `american_restorationists`, `atomic_worship` (`trigger = { religion = … }`).
- DIP (12): espionage, community, influence, trade, exploration, maritime, assimilation, society, propaganda, naval, piracy, subjugation.
- MIL (11): offensive, defensive, quality, quantity, professional_army, mercenary_army, army_organisation, army_leadership, army_tactics, fortification, imperialism.
- Some ideas are referenced by script (e.g. `fallout_law_ideas_2` capture-general events, `fallout_citizenship_ideas_7` pop control).

**National ideas**: 59 `NI - <Name>.txt` (tag-triggered, `free = yes`) + 20 `NI Group - <Group>.txt` (triggers on culture group, tech group, reform or primary culture) + `zzz_default_idea.txt` (`default_ideas`). Load order is alphabetical, so `NI - ` files beat `NI Group - ` files. **`NI Group - Settlement.txt` (has_reform settlement_reform) is shadowed by `NI Group - City.txt`** (republic_reform OR settlement_reform), so it can never apply. POW matches both its own NI file and the Gang group (the own file wins).

**Policies** (`common/policies/`, 35 files / 105 policies): one file per idea group, each holding three policies (`monarch_power = ADM|DIP|MIL`). Each policy needs the full group plus any one other full group from a category, using `fallout_*_ideas` names.

**Custom ideas** (`common/custom_ideas/`): vanilla-structured files (`00_adm/dip/mil_custom_ideas`, `01_new_ideas`, `02_newer_ideas`, …) for the nation designer.

---

## 7. Content definitions (quick reference)

- **Cultures** (`common/cultures/`): `00_cultures.txt` is the full **vanilla** culture file (505 KB, still loaded because the folder is replaced but the file was kept). Fallout groups live in per-file groups: `alien_group`, `brotherhood_group`, `children_of_the_atom_group`, `chinese_group`, `creatures_group` + `deathclaw_group`, `enclave_group`, `english_group`, `french_group`, `ghoul_group`, `hispanic_group`, `mutant_group`, `institute_group`, `japanese_group`, `legion_group`, `minutemen_group`, `ncr_group` (e.g. `new_california`, `ranger`, `maxson`), `new_vegas_group`, `plant_mutant_group`, `raider_group`, `robot_group`, `shi_group`, `super_mutant_group`, `tribal_group`, `vault_dweller_group`, `wastelander_group`.
- **Religions** (`common/religions/00_religion.txt`): `religion_group_postwar` (secular, creatorism, cult_of_mars, hubology, robotics, lord_of_the_pitt, american_restorationists), `religion_group_atomic` (atomic_worship, bright_brotherhood, renewal_cult), `religion_group_pagan` (survivalist, animism, fetishism, totemism, fungal, swamp_cult), `religion_group_prewar` (catholic, baptist, presbyterian, mormon, islam, buddism, taoism, shinto, hinduism, sikhism, jewish), `religion_group_internal` (internal). Each has an `adopt_<religion>` decision; most have a rebel file `common/rebel_types/Religion - *.txt`.
- **Trade goods**: weaponry, munitions, food, drugs, prewar_technology, rare_metals, slaves, steel, oil, medical_supplies, clean_water, irradiated_water, prewar_books, strange_meat, tools, radioactive_waste, unknown, gambling, meat, brew, fungus, fish, punga, cola, vaulttec_supplies, prewar_food, power_armour, gecko_pelt.
- **Buildings** (`common/buildings/00_buildings.txt`): `fbs_*` (research_lab, bank, office, factory, marketplace, police_station, religious_centre, military_camp, barracks, dock, shipyard, arsenal, highway, outpost, labour_camp, military/industrial/commercial/electronics_factory, fort_1..3, army/navy/planning_command, infantry/sailor_recruitment_centre, propaganda_centre, centre_of_harmony, casino, slave_pit, brothel, shooting_range, chem_lab, junkyard, science_centre), `manufactory`, and the pop-control pseudo-buildings `pop_attraction`, `pop_expulsion`, `pop_decimation`. `01_nativebuildings.txt` is vanilla natives. `has_fort_building` / `has_manufactory_building` triggers wrap these.
- **Institutions**: bottlecaps, robco, repconn, rads, power_armor, vault_tec, geck.
- **Rebel types**: `Generic - {Anti-tax, Nationalist, Nobles, Particularist, Pretender}`, 24 `Religion - *` (none for hubology, american_restorationists, renewal_cult), `Wasteland - {Feral Ghouls, Mutants, Raider, Slaves, Super Mutants}` (`feral_ghoul_rebels`, `mutant_rebels`, `raider_rebels`, `slave_rebels`, `super_mutant_rebels`), `_documentation.txt`.
- **Subject types**: vanilla set + `hegemonic_vassal`, `legionary_vassal`.
- **Static modifiers**: `00_static_modifiers.txt` is a vanilla copy (≈1.36). It is **missing the 1.37 statics** `may_dynastic_influence_modifier`, `soyurghal_base_modifiers`, `soyurghal_base_overlord_modifiers`, which may produce errors on 1.37.5.
- **Event modifiers**: `00_event_modifiers.txt` (3011, vanilla-derived) + `01_mission_modifiers.txt` (2072) + ~50 Fallout files. Duplicate definitions: `overseer_for_life` (Government.txt and Vault.txt); `harmonized_{dharmic,christian,pagan,muslim}` (00_event_modifiers and Harmony.txt).
- **Customizable loc**: `00_customizable_localization.txt` (`EventBuffer`, `GetSirOrMadam`, `GetFalloutRegion`), `00_start_screen.txt` (9 `StartScreen*`). `_DE/_FR/_SP` files contain no active `defined_text`. The system files are listed in §2.

---

## 8. Defines overrides (`common/defines.lua` vs vanilla 1.37.5)

`common/defines.lua` is a full-file copy with these value changes (in addition, vanilla 1.37 keys absent from the copy fall back to engine defaults):
- **NGame**: `START_DATE 2280.1.1`, `END_DATE 3000.1.1`, `MAX_RANDOM_NEW_WORLD`/`GREAT_POWER_FRENZY_START 3000.1.1`, `AGE_USHER_IN_TIME 1`, `SIZE_LIMIT_FOR_ISLANDS 25000`.
- **NDiplomacy**: AE same culture/group/religion/infidel/different religion all **0.0**; `AE_ATTACKER_DEVELOPMENT 0.03`, `AE_HRE_INTERNAL 1.0`, `PO_DEMAND_PROVINCES_AE 1.0`; covert-action costs slashed (steal maps 10, support rebels 10 with effect 100, sow discontent / agitate / sabotage recruitment / slander 20, infiltrate 25, sabotage rep 25, justify trade conflict 5, corrupt officials 10); `VASSALIZE_BASE_DEVELOPMENT_CAP 250`, `MARCH_BASE_DEVELOPMENT_CAP 500`; peace cost tweaks (return core 0.5, revoke core 0.25, release annexed 0.5, gold max 10, independence 20, humiliate 25, demand province 1.0, non-occupied mult 1.2), `PO_TRADE_POWER_AMOUNT 0.8`.
- **NCountry**: `MONARCH_DEATH 0`, `HEIR_DEATH 0` (rulers don't die of age; immortality system), `CORE_LOSE -1`, `CORE_LOSE_CULTURE_GROUP -1` (cores never expire), `PROVINCE_DISCOVERY_YEARS_* 9999`, `MAXIMUM_ADVISOR_SKILL 10`, `ADVISOR_COST_INCREASE_PER_YEAR 0.01`, `FEMALE_ADVISOR_CHANCE 0`, `ALLOW_FEMALE_GENERALS 1`, `MAX_IDEA_GROUPS_FROM_SAME_CATEGORY 1.0`, `ABANDON_IDEAGROUP_REFUND 0.35`, `MAX_NATIONALISM 10`, `MONTHS_TO_CHANGE_CULTURE 2`, `CULTURE_MIN_DEVELOPMENT_TO_PROMOTE 1`, `STATE_MAINTENANCE_CULTURE_FACTOR 1.0`, `CORRUPTION_FROM_BANNERS 5`, `LAND/NAVAL_FORCELIMIT_EXTRA_COST_FACTOR 10`, `EXPLOIT_COOLDOWN_MONTHS 64`, piety on ruler/war (0.25/0.25/−0.33), power-spend costs (move capital 100 flat, improve province 100, harsh treatment 100, Siberian frontier 100), circumnavigation provinces remapped (1516, 1530, 1554, 1667, 1690, 1716; `MIN_TECH_FOR_CIRCUMNAVIGATE 20`), great project boosts.
- **NMilitary**: unit speeds 1.0, `BASE_COMBAT_WIDTH 20`, `MAX_COMBAT_WIDTH 30`, `COMBAT_DICE_SIDE 6`, `SUPPLYLIMIT_BASE_MULTIPLIER 16`, `WARSCORE_MAX_FROM_BATTLES 60`, `OVERRUN_FACTOR 5`, no coast/sea attrition, `NAVAL_BASE_ENGAGEMENT_WIDTH 25`, merc companies 10–30 regiments.
- **NEconomy**: land/naval tech maintenance impact 0.03, merc 0.03.
- **NGovernment**: `GOVERNMENT_REFORM_COST_INCREASE 100`, `GOVERNMENT_REFORM_YEARLY_BASE_PROGRESS 25`.
- **NNationDesigner**: `MANDATE_SUBCONTINENT_NAME "west_coast_superregion"`.
- **NAI / NAIEconomy**: much more militaristic and fort-heavy (army budget 1.0, fort budget 0.8, fort fractions 3.5/6.5/5.0, military focus 1.3–1.6), aggressive loan repayment (`REPAY_LOAN_BASE_AI_DESIRE 2000`, `LOAN_REPAYMENT_SAVINGS_PRIORITY 1000`), `DEVELOPMENT_CAP_BASE 30`, advisor-hungry (`RECRUIT_ADVISOR_BASE_AI_DESIRE 80`), `STATE_MAINTENANCE_FRACTION 0.9`, `OVER_FORCELIMIT_AVOIDANCE_FACTOR 100`.
- `common/defines/difficulty_*.lua` are older copies of the vanilla files (the 1.37 line `NAI.AI_FORT_PER_DEV_RATIO` is missing). `00_dummy.lua` is identical to vanilla.

---

## 9. Known issues, dead code, oddities (verified by grep)

1. **Schematic loss never fires**: `steal_schematic` sets `schematic_<x>_stolen` on the victim, but `fallout_schematic_loss.1-53` (monthly on_action) trigger on `stolen_schematic_<x>`. Nothing sets that flag.
2. **Typo trigger**: `Triggers - Pops.txt:76` `FROM = { is_tribal_administration_administration = yes }` inside `is_same_administration`. The trigger is undefined. `is_same_administration` itself is unused.
3. **`law_setup.1` is a no-op** (`has_X_allowed` / `has_X_forbidden` are complements). `set_<x>_allowed` effects don't revoke the forbid privilege.
4. **`on_four_year_pulse_5`** (Shi events `shi.18-22`) is not an engine on_action and probably never fires.
5. **Specialization system is dead**: `speciality_*_modifier` is undefined and the effect/triggers are unused.
6. **`is_pre_existing_bunker`** has an empty body (evaluates true). `crown_stronger_than_estate` is commented "removed".
7. **`NI Group - Settlement.txt` is shadowed** by `NI Group - City.txt`.
8. **40 orphan country files** in `common/countries/` are not registered as tags (§5).
9. **`tech_new_vegas`** in `pop_setup.1` adds pops but never calls `set_*_administration`, so `pop_administration_id` stays unset for New Vegas (NVG) unless it's set elsewhere. NVG then fails `is_humanlike_administration` (caravan shop, nuclear programme). Check this before relying on admin triggers for NVG. Tech groups `tech_chinese`, `tech_mole_rat`, `tech_yao_gaui`, `tech_mirelurk`, `tech_ghost` are not handled by `pop_setup.1`. The synth branch is `always = no`.
10. **`cannot_join_ncr`** = NOT `wastelander_group`, so `ncr_group` cultures (Shady Sands, Maxson, Bullhead…) can't be invited into the NCR. Possibly unintended.
11. **`swarm_reform`** countries get no estates (excluded from both estate triggers).
12. **Unused library entries** (only the definition mentions the name anywhere in common/events/decisions/missions/history/interface): all 34 `add_scaled_*` (+ `add_scaled_estate_advisor`), most advisor helpers, `execute_event_*` / `trigger_mission_cooldown` and all `has_*_missions` / region mission triggers, the 18 personality triggers, most `*_land_share_*` and estate on_action helpers, `set_head_of_faction`, `destroy_faction`, `downgrade_all_pop`, `remove_schematic`, `spawn_elite_*`, `update_bunker_status`, `is_*_wasteland`, `is_*_chapter`, `is_prewar_*`, `has_no_pops`, `has_any_high_pop`, `has_dharma_elephants_trigger`. They are safe to call but untested.
13. **Stale vanilla copies** in non-replaced folders (`government_mechanics/00-26`, `federation_advancements`, `subject_type_upgrades`, `ancestor_personalities`, `centers_of_trade`, `defines/difficulty_*`) shadow the 1.37.5 files with older content. `descriptor.mod`'s `centres_of_trade` replace_path is misspelled and does nothing.
14. **Government mechanics are DLC-gated** (`has_dlc = "Cradle of Civilization"`). Without that DLC the reform power bars disappear.
15. Copy-paste leftovers: log strings/loc keys name non-existent events (`freeside.10-12`, `goodsprings.1`, `legion_ruler.3`, `los_angeles.13`, `slavery.4`, `lopan.12.desc`, `fallout_nuclear_program.54.option.b`). They are harmless and only affect logs and loc.
16. Duplicate modifier names: `overseer_for_life`, `harmonized_*` (§7). No duplicate event ids (759 events), no duplicate scripted effect/trigger names, no undefined `change_tag` / `tag =` targets, and no event id referenced but undefined.
