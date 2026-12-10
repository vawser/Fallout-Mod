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
