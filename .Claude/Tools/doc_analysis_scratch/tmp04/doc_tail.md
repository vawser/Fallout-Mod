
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
