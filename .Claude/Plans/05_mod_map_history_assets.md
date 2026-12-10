# 05 — Map, History, Localisation, GFX/Assets and Dev Tooling

Reference for editing the map, starting setup, localisation, graphics and audio of
**Fallout: Wild Wasteland**. All paths are relative to the mod root
`C:\Users\benja\Documents\Paradox Interactive\Europa Universalis IV\mod\fallout_wild_wasteland`
unless they start with the vanilla root `F:\SteamLibrary\steamapps\common\Europa Universalis IV`.

Facts below were gathered with grep/awk against the repo (master, commit `67c034adf`). Re-check
the numbers before relying on them for bulk edits.

---

## 0. Quick facts

| Item | Value |
|---|---|
| Bookmark / actual start date | **2290.1.1** (`common/bookmarks/2290 - Wild Wasteland.txt`) |
| `START_DATE` / `END_DATE` (`common/defines.lua` lines 4-5) | `2280.1.1` / `3000.1.1` |
| Bookmark featured countries | `ENC`, `NCR`, `CAE`, `DTC` |
| Bookmark loc keys | `WILD_WASTELAND_NAME`, `WILD_WASTELAND_DESC` in `localisation/common/bookmarks/fallout_bookmarks_l_english.yml` |
| Map size | 5632 x 2048 (`map/default.map`) |
| `max_provinces` | 2056 (valid IDs 1–2055) |
| Province IDs in `definition.csv` | 1–2055, contiguous, 2055 rows |
| Land provinces | 1541 (all have a history file and a trade node) |
| Sea provinces | 405: IDs **1500–1904** (`sea_starts`) |
| Lakes | 18: `11 12 572 1101–1110 1905–1909` (`lakes` in default.map) |
| Wasteland (impassable) | 91: `6 7 8 9` and **1969–2055** (`continent.txt` `wastelands`, `climate.txt` `impassable`) |
| Areas / regions / superregions | 421 / 63 (incl. `random_new_world_region`, empty) / 7 (incl. empty `new_world_superregion`) |
| Continents | One: `america` (plus `wastelands`, empty `new_world`, empty `island_check_provinces`) |
| Trade nodes | 56 (`common/tradenodes/00_tradenodes.txt`) |
| Tags | 357 in `common/country_tags/00_countries.txt` (header comment: "Tag Limit: 850 (522)") |
| Tags owning land at start | 244; the other 113 tags have history but no provinces (releasables / event-spawned) |
| Flags | `gfx/flags/TAG.tga`, 128x128 24-bit TGA |
| Event pictures | `gfx/event_pictures/NAME.dds` (flat folder, 138 files, 638x268), sprite `NAME_eventPicture` |

Load-order context (which folders are `replace_path`, which merge with vanilla) is in
`00_index.md`. Things that matter here: `history/*`, `common/bookmarks`, `common/countries`,
`common/country_tags`, `gfx/flags`, `gfx/loadingscreens`, `gfx/sprite_packs` and `music` **are replaced**.
`map/`, `interface/`, `localisation/`, `sound/`, the rest of `gfx/`, `tutorial/` and `dlc_metadata/` are **not
replaced**: mod files override vanilla files with the same name, and other vanilla files still load.
`map/` is safe anyway because `default.map` points at the mod's own files.

---

## 1. `map/`

```
map/
  default.map          sizes, max_provinces, sea_starts, lakes, file pointers, tree = { 3 4 7 10 }
  definition.csv       ID;R;G;B;Name;x   (header "province;red;green;blue;x;x")
  provinces.bmp        province colour map (must match definition.csv RGB exactly)
  positions.txt        24,660 lines, one block per province ID 1..2055
  area.txt             421 areas   ("A province can only belong to one area!")
  region.txt           63 regions  (areas = { ... })
  superregion.txt      7 superregions
  continent.txt        america / wastelands / island_check_provinces / new_world
  climate.txt          tropical, arid, arctic, mild/normal/severe_winter, impassable, *_monsoon
  terrain.txt          custom fm_* terrain categories + terrain_override lists + bmp index mapping
  adjacencies.csv      ONE real entry: 384;63;sea;1526 (Hubologist-Vallejo), then the -1 terminator line
  trade_winds.txt      effectively empty (2 lines)
  provincegroup.txt    empty (1 line)
  seasons.txt, ambient_object.txt, lakes/00_lakes.txt, random/RNWScenarios.txt
  heightmap.bmp, rivers.bmp, terrain.bmp, trees.bmp, world_normal.bmp
  terrain/colormap_autumn.dds, colormap_spring.dds (+ a stray Thumbs.db)
```

### 1.1 Province ID layout

| Range | Contents |
|---|---|
| 1–5, 10, 13–1100, 1111–1499 | Land (named after Fallout / real US-Canada-Mexico places) |
| 6, 7, 8, 9 | `West/North/South/East Wasteland`: impassable map-edge wastelands (they still have history files) |
| 11, 12, 572 | Named lakes/marsh in the `lakes` list (`Lake Winnipeg`, `Everglades`, `Lake Ontario`) |
| 21–37 (roughly) | Land provinces literally named `Wasteland` in definition.csv; they are normal land, not impassable |
| 1101–1110 | Great Lakes etc. (`Lake Erie` … `Lake Mead`). Lakes, but they have history files |
| 1500–1904 | Sea (`SEA` in definition.csv) |
| 1905–1909 | `LAKE` |
| 1910–1968 | Land (later additions: Mojave/Baja/etc., e.g. 1910 Ensenada, 1915 Needles) |
| 1969–2055 | `WASTELAND` (impassable filler) |

- `default.map` `only_used_for_random = { 2056 }` names an ID that doesn't exist (max is 2055), and
  IDs 2057–2100 are commented out. It is harmless, but the next free ID is **2056**.
- `force_coastal = { }` is empty.
- Every definition.csv name is the in-file comment only. The displayed name comes from loc `PROV<id>`.

### 1.2 Areas, regions and superregions

Area names are snake_case place names ending in `_area` (`shi_town_area`, `san_jose_area`,
`sierra_madre_area`). Regions follow US states / Canadian provinces, plus Fallout regions
(`the_capital_wasteland_region`, `the_commonwealth_region`, `big_mt_region`). Mississippi is
`mississippi_fm_region` (the `_fm` suffix avoids a vanilla name clash). Sea areas live under the sea regions.

| Superregion | Regions (areas / provinces in region) |
|---|---|
| `west_coast_superregion` | washington (7/28), oregon (6/20), **california (49/200)**, **nevada (32/134)**, utah (11/42), idaho (9/37), montana (7/26), wyoming (4/18), baja_california (3/13), arizona (13/62), new_mexico (7/33), colorado (14/52) |
| `midwest_superregion` | north_dakota (4/13), south_dakota (2/9), nebraska (4/12), kansas (5/21), missouri (7/29), iowa (3/8), kentucky (4/14), west_virginia (4/13), ohio (3/11), indiana (5/18), michigan (2/7), minnesota (2/7), wisconsin (3/8), illinois (9/35) |
| `gulf_superregion` | oklahoma (6/18), arkansas (4/13), texas (24/89), louisiana (5/18), mississippi_fm (6/17), alabama (5/15), tennessee (5/17), florida (3/12), georgia (4/17), south_carolina (2/7), north_carolina (3/13) |
| `east_coast_superregion` | virginia (5/21), new_york (8/29), new_jersey (2/9), pennsylvania (11/34), the_capital_wasteland (11/50), the_commonwealth (19/70) |
| `canada_superregion` | british_columbia (7/23), alberta (4/13), saskatchewan (5/16), manitoba (4/12), ontario (9/34), quebec (6/22), newfoundland_and_labrador (1/2), new_brunswick (1/3), nova_scotia (1/5) |
| `mexico_superregion` | mexico (19/66) |
| `new_world_superregion` | (empty, RNW placeholder) |
| **No superregion (land)** | `big_mt_region` (1/10), `bermuda_region` (1/1), `caribbean_region` (4/15) |
| **Sea regions (no superregion)** | `west_seaboard` (6/75), `pacific_ocean` (2/73), `gulf_of_mexico` (2/32), `caribbean_seaboard` (1/32), `east_seaboard` (3/77), `atlantic_ocean` (2/121) |

The comment block at the top of `region.txt` lists more sea regions (`labrador_sea_region`,
`gulf_of_st_lawrence_sea_region`, `massachusetts_sea_region`, …). They aren't defined; the comment is stale.

Integrity (checked): every area is in a region, every region's areas exist, every land and sea
province is in exactly one area, every land province is in a trade node `members` list. Five sea IDs
appear twice **inside the same area** (1504 in `gulf_of_california_area`, 1739 in `caribbean_sea_area`,
1778/1893 in `north_atlantic_area`, 1847 in `central_atlantic_area`). These duplicates are harmless.

### 1.3 Terrain and climate

`map/terrain.txt` defines custom categories: `pti`, `ocean`, `inland_ocean`, `fm_settlement`,
`fm_swamp`, `fm_desert`, `fm_wasteland`, `fm_forest`, `fm_hills`, `fm_coastline`,
`fm_irradiated_wasteland`. Each `fm_*` category has a long `terrain_override = { ids }` list, which
is the authoritative place to set a province's terrain. The `terrain = { … }` block maps terrain.bmp
palette indexes to these categories, and `tree = { … }` maps trees.bmp. Terrain loc is in
`localisation/map/fallout_terrain_l_english.yml`, and the terrain icons are in
`interface/z_fallout_terrain.gfx` → `gfx/interface/terrain/{colony,combat}/`.

`map/climate.txt`: `tropical`, `arid`, `arctic`, `mild_winter`, `normal_winter`, `severe_winter`,
`impassable` (= the 91 wasteland IDs), and the monsoon lists.

### 1.4 positions.txt

One block per ID, preceded by a `#Name` comment:
```
#Arroyo
1={
	position={ 1659.000 1265.000 1660.000 1266.000 ... }   # 7 x/y pairs (city, unit, name, port, ...)
	rotation={ 0.000 ... }                                 # 7 values
	height={ 0.000 0.000 1.000 ... }
}
```
Generate positions with the in-game Nudge tool. Don't hand-author them.

---

## 2. `history/`

| Folder | Files | Naming | State |
|---|---|---|---|
| `history/countries/` | 357 | `TAG - Name.txt` (e.g. `ARR - Arroyo.txt`) | 1 per tag, exact match with country_tags |
| `history/provinces/` | 1558 | `ID - Name.txt` (e.g. `1 - Arroyo.txt`) | All 1541 land + lakes 11,12,572,1101–1110 + wastelands 6–9 |
| `history/diplomacy/` | 5 | free names | `Caesar's Legion.txt` (10 `legionary_vassal`), `Vassals.txt` (3 `vassal`: BOS>VBO, BMW>PEO, BMW>BRW); `HRE.txt`, `NCR Territories.txt`, `Spheres.txt` are **fully commented out** |
| `history/advisors/` | `Advisors.txt` | — | only a commented vanilla example, so no history advisors |
| `history/wars/` | `Wars.txt` | — | only commented vanilla example, so no starting wars |

Odd filename: `history/provinces/40 -Shalebridge.txt` (no space after the dash). The game only
reads the leading ID, so it loads fine.

Diplomacy blocks use `start_date = 2280.1.1` / `end_date = 3000.1.1`.

### 2.1 Country history (`history/countries/TAG - Name.txt`)

Template sections (comment banners: Nation / Laws and Policies / Relationships / History):
```
government = tribal                    # republic, monarchy, theocracy, tribal, native...
add_government_reform = tribe_reform   # ncr_reform etc. (common/government_reforms)
technology_group = tech_tribal         # tech_* groups from common/technology.txt
religion = fetishism
primary_culture = arroyo
capital = 1                            # province ID
unlock_cult = tribal_ancestor_worship  # (76 uses; fetishist cults)
add_army_tradition = 20                # optional extras
set_slavery_forbidden = yes            # mod scripted effects, defined in
set_gambling_allowed = yes             #   common/scripted_effects/Effect - National Policy.txt
set_prostitution_allowed = yes         #   (slavery/gambling/prostitution/narcotics/scavenging,
set_narcotics_allowed = yes            #    *_allowed / *_forbidden)
set_scavenging_allowed = yes
historical_friend = DRG                # / historical_rival
2282.1.1 = {
    monarch = { name = "Jas" dynasty = "Stone" adm = 4 dip = 3 mil = 1 birth_date = 2223.1.1 }
}
```
Dates used in country history: `2282.1.1` (363), `2280.1.1`, `2281.1.1` and a few older ones. No
entry is later than the 2290.1.1 start, so everything applies. Tech groups present in
`common/technology.txt`: `tech_wastelander, tech_raider, tech_tribal, tech_super_mutant, tech_robot,
tech_ghoul, tech_bos, tech_commonwealth, tech_new_vegas, tech_ncr, tech_caesars_legion, tech_enclave,
tech_shi, tech_chinese, tech_children(_of_the_atom), tech_great_khan, tech_hubologist, tech_vault_dweller,
tech_swampfolk, tech_the_kings, tech_triggermen, tech_alien, tech_beastlord, tech_deathclaw, tech_dwarf,
tech_fungal, tech_ghost, tech_mirelurk, tech_mole_rat, tech_rodent, tech_yao_gaui`.

### 2.2 Province history (`history/provinces/ID - Name.txt`)

Owned province:
```
# set_variable = { which = province_id value = 1  }   # legacy comment at top of most files (ignore)
owner = ARR
controller = ARR
add_core = ARR
is_city = yes
base_tax = 3
base_production = 2
base_manpower = 2
culture = arroyo
religion = fetishism
trade_goods = clean_water
hre = no
capital = "Arroyo"            # city name shown in the province view (41 files)
```
Unowned (native) province: no owner/controller. Instead it has `native_size`, `native_ferocity`,
`native_hostileness`, `is_city = no` and usually `trade_goods = unknown`. There are 268 native
provinces. In total, 1278 files have an owner.

Other keys in use: `center_of_trade = 1..3` (91), `seat_in_parliament`, `add_building`, and dated
permanent province features:
```
2000.1.1 = { add_permanent_province_modifier = { name = trade_post duration = -1 } }
```
The most common feature modifiers are `trade_post`, `pf_bunker`, `pf_vault`, `pf_industrial_site`,
`pf_canyon`, `pf_science_facility`, `caravan_post`, `zion_canyon`, `pf_cave` and `the_cloud`. Some files
contain a `2282.1.1 = { # owner = NCR ... }` block that is commented out (leftovers).

Trade goods by frequency: `unknown` (819), `food`, `drugs`, `weaponry`, `munitions`,
`prewar_technology`, `clean_water`, `steel`, `radioactive_waste`, `meat`, `fungus`, `rare_metals`,
`slaves`, … (defined in `common/tradegoods/00_tradegoods.txt`).

---

## 3. How to add a new country/tag, end to end

Example: tag `XYZ`, "Example Town", capital province 1234.

1. **Pick an unused tag**. Check that `grep -n "^XYZ" common/country_tags/00_countries.txt` finds
   nothing, and avoid vanilla-hardcoded tags (REB, PIR, NAT are defined; don't reuse them). Also check
   `gfx/flags/` and `common/countries/` for stale files: 40 orphan country files exist (see §11).
2. **`common/country_tags/00_countries.txt`**: add `XYZ = "countries/XYZ - Example Town.txt"` under the
   commonwealth section it belongs to. The file is grouped by `# … Commonwealth` banners (Southwest,
   Northwest, Four States, Great Midwest, Plains, Columbia, New England, Eastern, Texas, East
   Central, Northern, Gulf, Canada, Mexico, Other, Formables).
3. **`common/countries/XYZ - Example Town.txt`**: copy a similar country. Its keys are:
   `graphical_culture = <x>_gfx` (from `common/graphicalculturetype.txt`: `wastelander_gfx,
   raider_gfx, tribal_gfx, ncr_gfx, ghoul_gfx, legion_gfx, enclave_gfx, brotherhood_of_steel_gfx,
   vault_dweller_gfx, super_mutant_gfx, robot_gfx, institute_gfx, minutemen_gfx, …`),
   `color = { R G B }` (the map colour, so pick one distinct from neighbours), `monarch_names = {}`,
   `leader_names`, `ship_names`, `army_names`, `fleet_names`. No `historical_idea_groups` or
   `historical_units` are used.
   Unit colours: `common/country_colors/00_country_colors.txt` holds only a commented template, so no
   tag sets unit colours. `common/custom_country_colors/00_custom_country_colors.txt` is the
   nation-designer palette (`num_symbols = 120`).
4. **`history/countries/XYZ - Example Town.txt`**: use the §2.1 template. Set `capital` to a province
   the tag owns. Add a `2282.1.1 = { monarch = {...} }` block (or any date ≤ 2290.1.1).
5. **Flag**: `gfx/flags/XYZ.tga`, 128x128 TGA (24- or 32-bit, uncompressed, bottom-left origin as
   saved by Photoshop/GIMP). The flags folder is `replace_path`, so no vanilla flags exist. Without
   this file the game shows a blank flag (as it does for `CPY` and `LPN` now).
6. **Localisation**: add these lines to `localisation/countries_l_english.yml`:
   ```
    XYZ: "Example Town"
    XYZ_ADJ: "Example Town"
   ```
   Indent with 1 space; save as UTF-8 **with BOM**. Then either copy the lines into the
   `_french/_german/_spanish` versions or rerun `localisation/_generate_language_localisation.py` (§4.2).
   Government-specific names go in `common/government_names` + `localisation/common/government_names/`.
7. **Province ownership**: in each `history/provinces/<id> - <name>.txt`, set `owner = XYZ`,
   `controller = XYZ`, `add_core = XYZ`. Make sure the capital province is among them. A tag with
   no provinces still loads and can be released or spawned by events (113 tags work this way).
8. **Optional**: add the tag to the bookmark (`common/bookmarks/2290 - Wild Wasteland.txt`,
   `country = XYZ`); add relations in `history/diplomacy/*.txt` (`dependency = { subject_type = vassal
   first = OVR second = XYZ start_date = 2280.1.1 end_date = 3000.1.1 }`); add national ideas in
   `common/ideas` (+ `localisation/common/national_ideas/`); add a culture in `common/cultures/<Group>.txt`
   (+ `localisation/common/culture/fallout_culture_l_english.yml`).
9. **Verify**: start the game, then check `logs/error.log` for "Missing flag", "Unknown country tag"
   and "invalid capital" messages.

## 4. Localisation

### 4.1 Layout (351 .yml files)

| Where | Count | Content |
|---|---|---|
| `localisation/*.yml` (root) | 205 = 55 English + 50 each FR/DE/ES | Files named like **vanilla** loc files, overriding them (e.g. `EU4_l_*`, `countries_l_*`, `prov_names_l_*`, `prov_adj_l_*`, `text_l_*`, `modifers_l_*`, `powers_and_ideas_l_*`, `messages_l_*`, DLC files like `leviathan_l_*`, `emperor_l_*`, …). English-only at root: `aow`, `areas_regions`, `goose_1_35`, `ledger`, `rule_britannia` |
| `localisation/common/<folder>/fallout_*_l_english.yml` | 39 | One per common/ system: advisors, ages, bookmarks, buildings, casus_belli, centres_of_trade, culture, diplomatic_actions, disasters, estates (3), event_modifiers, factions, government (3), government_names, graphical_culture, hegemons, ideagroups, institutions, mercenary_companies, national_ideas, natives, naval_doctrines, opinion_modifiers, parliament, peace_terms, policies, rebel_types, religion, state_edicts, subject_types, technology_groups, trade_goods, trading_policies, triggered_modifiers, units. Empty folders: `great_projects`, `ruler_personalities`, `static_modifiers` |
| `localisation/decisions/` | 21 | `fallout_decision_<topic>_l_english.yml` |
| `localisation/events/` | 51 | `fallout_event_<topic>_l_english.yml` (one per event file theme) |
| `localisation/missions/` | 6 | `fallout_mission_<tree>_l_english.yml` |
| `localisation/map/` | 8 | `fallout_areas`, `fallout_regions`, `fallout_superregions`, `fallout_continents`, `fallout_colonial_regions`, `fallout_terrain`, `fallout_tradenodes`, `fallout_trade_companies` |
| `localisation/music/` | 1 | song names |
| `localisation/system/<system>/` | 20 | Custom systems: brotherhood_of_steel, bunker_system, caravans, color_picker, doctrines, enclave, molecular_relocation, national_policy, ncr_faction, nuclear_strike (2), pop_system, scavenging (2), status_report, subject_management, war_assist, plus root `system/fallout_startup_descriptions`, `fallout_strings`, `fallout_tooltips` |

Key places:
- Country names: `localisation/countries_l_english.yml` (`TAG`, `TAG_ADJ`; 833 lines).
- Province names: `localisation/prov_names_l_english.yml` (`PROV<id>`, all 2055 IDs covered) and
  `prov_adj_l_english.yml` (`PROV_ADJ<id>`). `prov_names_adj_l_*.yml` is an empty stub.
  `common/province_names/` (per-culture names) is empty.
- Area, region and superregion names: `localisation/map/` (`<key>`, `<key>_name`, `<key>_adj`; all
  covered). Root `areas_regions_l_english.yml` is still the vanilla content (Brittany, …) and is not
  used by this map.

### 4.2 Generated files: `localisation/_generate_language_localisation.py`

The script walks **every** folder under `localisation/`. For each file whose name contains `english`
it writes `<name>french.yml`, `<name>german.yml` and `<name>spanish.yml`, copying the content and
replacing line 1 with `l_<language>:` (utf-8-sig). The FR/DE/ES files are therefore **generated
copies of the English text**. Never hand-edit them; edit English and regenerate.
`# Development/scripts/Python Projects/Loc-Gen/generate_loc.py` is the same script.

Current state: only the root folder has FR/DE/ES copies. The 146 subfolder files are English-only,
so French, German and Spanish players see raw keys for all Fallout events, decisions and systems.
Running the generator now would create about 146 new files in the subfolders (and overwrite the root
copies), so decide deliberately before running it. Run it with `py -3 localisation/_generate_language_localisation.py`;
it uses its own directory.

Format reminders: UTF-8 with BOM, first line `l_english:`, entries indented one space, `KEY: "text"`.
The `:0` version suffix is optional (the mod mostly omits it).

---

## 5. How to add or modify a province

**Modify an existing province** (ownership, development, goods, culture): edit only
`history/provinces/<id> - <name>.txt`. Rename it with `PROV<id>` (and `PROV_ADJ<id>`) in the
`prov_names`/`prov_adj` loc files, and update the language copies. The definition.csv name is cosmetic.
- Terrain: add or move the ID in the right `terrain_override` list in `map/terrain.txt`.
- Climate or impassability: `map/climate.txt`. For impassable, also `continent.txt` `wastelands`.
- Area or region: move the ID between `*_area` lists in `map/area.txt`. A province can be in only
  one area; regions are built from areas.
- Trade node: move the ID between `members={}` lists in `common/tradenodes/00_tradenodes.txt`.
- Strait or crossing: add a row before the `-1;-1;…` terminator in `map/adjacencies.csv`
  (`From;To;Type;Through;start_x;start_y;stop_x;stop_y;Comment`).

**Add a new land province** (next free ID: 2056):
1. Paint a unique colour in `map/provinces.bmp` (8-bit indexed BMP, no anti-aliasing). Check
   uniqueness with `# Development/scripts/Python Projects/Find-Color-Collisions`.
2. Append `2056;R;G;B;Name;x` to `map/definition.csv` (IDs must stay contiguous).
3. Raise `max_provinces` in `map/default.map` to 2057 or more, and remove or adjust `only_used_for_random = { 2056 }`.
4. Add the ID to `continent.txt` `america`, one `area.txt` area, a trade node `members` list,
   and optionally a `terrain_override` and a `climate.txt` list.
5. For a sea province: put it in `sea_starts` and a sea area. For a lake: add it to `lakes`. Sea IDs
   are currently the 1500–1904 block, but any ID works if it is listed.
6. Add positions with the Nudge tool (`positions.txt`).
7. Create `history/provinces/2056 - Name.txt` (§2.2 template).
8. Add loc `PROV2056` and `PROV_ADJ2056` to `prov_names_l_english.yml` and `prov_adj_l_english.yml`,
   plus the FR/DE/ES copies.
9. Delete the map cache (`Documents/Paradox Interactive/Europa Universalis IV/map_cache` or the
   game's cache folder) if the map looks stale, then check `error.log`.

---

## 6. `interface/` (merged with vanilla)

**`.gui` overrides (same filename as vanilla):** `ages_view, blessings, countrycourtview,
countrydecisionsview, countrydiplomacyview, countryeconomyview, countryestatesview,
countrygovernmentview, countryideasview, countrymilitaryview, countrymissionsview,
countrynativesview, countryreformview, countryreligionview, countrystabilityview,
countrysubjectsview, countrytechnologyview, countrytradeview, countryview, estate_privileges,
eventwindow, faction, great_powers, load_screen, macrobuildinterface, nationdesignerview,
parliament, peaceview, provinceview, startup_screen, topbar, tradeinterface` (32), plus
`interface/government_mechanics/six_slots.gui` and `interface/state_view/00_state_view.txt`.
3D asset files: `interface/assets/{custom_particles,fallout_buildings,fallout_units,fallout_weapons,fallout_world}.gfx`.
Custom GUI script widgets are in `common/custom_gui`.

**Sprite definitions: `interface/z_fallout_*.gfx`.** The `z_` prefix makes them load after vanilla
so they win on name collisions. Each file is `spriteTypes = { spriteType = {...} ... }`.

| File | Sprites | Naming convention → texture folder |
|---|---|---|
| `z_fallout_event_pictures.gfx` | 141 | `<NAME>_eventPicture` → `gfx/event_pictures/<NAME>.dds`; also `GFX_event_option_goto_province`, `GFX_event_goto_province` |
| `z_fallout_advisors.gfx` | 633 | `GFX_advisor_<culturegroup>_…` → `gfx/interface/advisors/<Group>/…` (generated by Advisor-Gen) |
| `z_fallout_missions.gfx` | 137 | `mission_<icon>` (no GFX_ prefix) → `gfx/interface/missions/icons/<icon>.dds`; used as `icon = mission_<icon>` |
| `z_fallout_reforms.gfx` | 117 | `government_reform_<icon>` → `gfx/interface/government_reform_icons/<icon>.dds`; reform uses `icon = "<icon>"` |
| `z_fallout_ideagroups.gfx` | 44 | `GFX_idea_<ideagroup_key>` → `gfx/interface/ideas/` |
| `z_fallout_ages.gfx` | 40 | `GFX_<tag>_ability…` / age icons → `gfx/interface/ages/` |
| `z_fallout_estates.gfx` | 40 | estate icons / `GFX_estate_action_*` → `gfx/interface/estates/`, `privileges/` |
| `z_fallout_buildings.gfx` | 41 | `GFX_<building>` / `GFX_fbs_*` → `gfx/interface/buildings/` |
| `z_fallout_government.gfx` | 43 | government mechanic bars (`GFX_ncr_authority_*`, `GFX_psychic_domain_*`, …) → `gfx/interface/government_mechanics/<mechanic>/` |
| `z_fallout_backgrounds.gfx` | 37 | `GFX_fallout_background_*` → `gfx/interface/ui/background/` |
| `z_fallout_factions.gfx` | 33 | faction icons/frames → `gfx/interface/factions/` |
| `z_fallout_ui.gfx` / `_buttons.gfx` / `_game.gfx` | 31 / 23 / 25 | event bg, banners, buttons, unit-type strips, nation designer → `gfx/interface/ui/…` |
| `z_fallout_religion.gfx` | 27 | religion icons → `gfx/interface/religion/` |
| `z_fallout_terrain.gfx` | 17 | `GFX_combat_terrain_*`, `GFX_colony_terrain_*` |
| `z_fallout_icons.gfx` | 16 | modifier icons (`GFX_icon_heavily_irradiated`, …) and text icons `GFX_<x>_small` → `gfx/interface/icons/` (text icons are referenced from loc by sprite name, as in vanilla) |
| `z_fallout_institutions.gfx` | 15 | `GFX_icon_institution_*`, `GFX_institution_tab_*` |
| `z_fallout_tradegoods.gfx` | 4 | `GFX_resource_icon(_small/_transparent)`: frame strips `gfx/interface/resources/resources.tga` (64px) and `resources_small.dds` (32px). A new trade good means a new frame in the strip |
| `z_fallout_disasters.gfx` / `_doctrines.gfx` | 2 / 3 | small sets |
| `z_fallout_fonts.gfx` | 0 sprites | bitmapfonts → `gfx/fonts/monofonto_*` |

Texture paths are written with both `//` and `/`; both work. 69 sprite entries reference `*.tga`
while only a `.dds` exists on disk (or the reverse). The engine falls back to the other extension,
so these work. Keep the convention when copying.

---

## 7. `gfx/` layout

| Folder | Files | Notes |
|---|---|---|
| `gfx/flags/` | 415 (413 .tga) | `TAG.tga`. Also holds `<religion>_rebels.tga` / `<type>_rebels.tga` rebel flags, stray `Thumbs.db` and `_temp.psd`, and flags for undefined tags (A03, ALA, AMA, ARK, DAK, DEL, FLO, IOW, JOM, KEN, MIC, NRO, OHI, OKL, ROR, USA, VER, VIR) |
| `gfx/event_pictures/` | 138 .dds | flat, UPPER_SNAKE names (`ATOMIC_WRANGLER.dds`, `BIG_MT_THE_SINK.dds`); 638x268 |
| `gfx/interface/` | 1326 (1252 .dds, 53 .tga, some .psd/.db) | subfolders listed in §6; advisors in `advisors/<Culture Group>/` (Brotherhood of Steel, Ghoul, Institute, Legion, Minutemen, NCR, Raider, Super Mutant, Tribal, Vault Dweller, Wastelander, Deathclaw, Robot); mission icons 80x80 `.dds` in `missions/icons/`; reform icons 56x56 in `government_reform_icons/`; ideas in `ideas/` (Fallout) and `ideas_eu4/` |
| `gfx/loadingscreens/` | 32 | `load_N.dds` (replace_path) |
| `gfx/sprite_packs/` | 2 | `00_base_sprites.txt`, `01_fallout_sprites.txt` (replace_path) |
| `gfx/models/`, `gfx/entities/`, `gfx/particles/` | 343 / 55 / 108 | unit and map 3D assets (with `interface/assets/*.gfx`, `common/graphicalculturetype.txt`) |
| `gfx/fonts/` | 27 | monofonto bitmap fonts |

Source `.psd` files live next to the textures in a few places. Bigger source art is in `# Development/assets` and `# Development/models`.

## 8. How to add an event picture or an icon

**Event picture**
1. Save the image as `gfx/event_pictures/MY_PICTURE.dds`: 638x268 to match the existing set and the
   overridden `interface/eventwindow.gui`; DXT1/DXT5 or uncompressed 8.8.8.8, no mipmaps.
2. Add to `interface/z_fallout_event_pictures.gfx`, inside `spriteTypes = { }`, under the matching
   game-section comment:
   ```
   spriteType = {
       name = "MY_PICTURE_eventPicture"
       texturefile = "gfx/event_pictures/MY_PICTURE.dds"
       allwaystransparent = yes      # the file's spelling (138x); vanilla spells it "alwaystransparent". Either is harmless
   }
   ```
3. Use it with `picture = MY_PICTURE_eventPicture` in the event. Vanilla sprites (e.g.
   `ASSASSINATION_eventPicture`) also work, because `interface/` isn't replaced. Vanilla textures
   in `gfx/event_pictures/event_pictures_*/` are still on disk.

**Mission icon**: `gfx/interface/missions/icons/foo.dds` (80x80). Add
`spriteType = { name = "mission_foo" texturefile = "gfx//interface//missions//icons//foo.dds" }`
to `z_fallout_missions.gfx`, and use `icon = mission_foo`.

**Government reform icon**: `gfx/interface/government_reform_icons/foo.dds` (56x56). Add
`name = "government_reform_foo"` to `z_fallout_reforms.gfx`, and use `icon = "foo"` in the reform.

**Idea group icon**: `gfx/interface/ideas/<group_key>.dds`. Add `name = "GFX_idea_<group_key>"` to
`z_fallout_ideagroups.gfx`.

**Modifier or text icon**: put the file in `gfx/interface/icons/` and add a `GFX_…` sprite to `z_fallout_icons.gfx`.

**Bulk**: `GFX-Definition-From-Directory` and `Icon-Generator` (§10) can emit sprite blocks.

**Check**: in the game, `error.log` reports "Texture not found" or "Sprite not found". Sprite
`name`s are global, so a duplicate silently overrides the earlier one (load order is alphabetical
across `interface/*.gfx`).

---

## 9. Audio, tutorial, DLC metadata

- **`music/`** (replace_path): 117 `.ogg` (Fallout radio tracks `mus_*`, Enclave anthems
  `mus_enclave_*`, `maintheme.ogg`), defined in `music/music.asset` (`music = { name file }`, 117
  entries) and weighted in `music/songs.txt` (`song = { name chance{} }`, 117). Thirteen vanilla DLC
  song lists (`dharmamusic.txt`, `kairismusic.txt`, …) are 0-byte blanks, which is redundant
  under replace_path but harmless. `maintheme` is mapped to `mus_generic_jolly.ogg`, not to
  `maintheme.ogg`. Loc: `localisation/music/fallout_music_l_english.yml`.
  **To add a song**: drop in the `.ogg`, then add a `music = {}` entry in `music.asset`, a `song = {}` entry in `songs.txt`, and loc for the name.
- **`sound/`**: `all_sounds.asset` (232 sounds), `fallout_sounds.asset` (40, e.g. the
  `start_convert_<religion>` conversion sounds), `soundeffects.asset`, `weather_sounds.asset`,
  `falloff.asset`; wavs in `sound/fallout/` (combat sfx), `sound/weather/`, plus `sound/event_pop_up.wav`.
- **`tutorial/`**: `chapter2.txt` (612 lines) and `chapter4.txt` (288). Both override vanilla
  chapters; chapter 2 uses `country = CAE`. Text keys (`TUT_BAS_CHAPTER02_*`) come from vanilla loc.
- **`dlc_metadata/`**: `dlc_info/00_dlc_info.txt` (categories), `dlc_recommendations/00_expansions.txt,
  01_content_packs.txt, 02_unit_packs.txt, 03_music.txt`. These override the launcher/menu DLC lists; edit rarely.

---

## 10. Developer tooling

### `# Development/scripts/Python Projects/`

These are standalone scripts. Most read `input.txt`/`source/` and write `output*.txt` in their **own**
folder; run them from that folder. Many import the helper package `xylozi_common` (`get_csv_list`,
`get_file_as_string` (cp1252), `get_random_number/color`, `create_directory`, `delete_directory_contents`).
Several were carried over from the author's other mods (ASOIAF, a WoW/"WWU" mod) and hardcode those paths, as noted below.
Python is available as `py -3` (3.8). `python` is the Store stub.

| Tool | What it does |
|---|---|
| `Add-Historical-Units/add-historical-units-to-history.py` | Adds historical unit lines to country files by tech group. Hardcoded to the `asoiaf_test` mod path |
| `Advisor-Gen/advisor-gen.py` | Writes the advisor portrait `spriteType` blocks (`gfx//interface//advisors//<folder>//<gender>//<id>.dds`) to `output.txt`. This is the source of `z_fallout_advisors.gfx` |
| `Artifact-Gen/schematic-gen.py` | Generates the schematic (artifact) system: events, custom_localization, gfx icon and reward lists from `input.txt` via `template_*.txt` |
| `Country-Setup-Gen/country-setup-gen.py` | From `source/data.csv` (`TAG,Name,religion,culture,techgroup,government,gfx`) builds the `common/countries` file, history file and loc via templates, with random colour and culture names. Sample data is from another mod |
| `Definition-Gen/definition-gen.py` | Rebuilds or renumbers `definition.csv` rows → `output.txt` |
| `Definition-Stripper/definition_stripper.py` | Removes IDs listed in `strip_ids.txt` from `dirty/definition.csv`, renumbers, and writes `clean/definition.csv` |
| `Event-LOC-Gen/event_loc_gen.py` | Interactive (namespace and count): writes stub event title/desc/option loc to `loc.txt` |
| `Find-Color-Collisions/definition_collisions.py` | Finds duplicate RGB values in a `definition.csv` copy → `fixlist.txt` |
| `Flag-Generator/flag_generator.py` | Resizes source flags into large/medium/small TGA plus per-ideology variants (made for **HOI4** flag sizes; don't use for EU4) |
| `Flexible-Icon-Generator/icon-generator.py` | Composites icons onto template, background and alpha PNGs (e.g. `eu4_mission_42x42.png`) and saves TGA |
| `GFX-Definition-From-Directory/gfx_definition_from_directory.py` | Walks an event_pictures dir and emits `<name>_eventPicture` spriteTypes from `template.txt`. Hardcoded to the `WWU-Old` path, and its template adds a `{dir}/` subfolder, which this mod's flat folder doesn't have |
| `Government-Gen/government-gen.py` | Generates government, legacy, mechanic and reform blocks plus loc from `source/` templates |
| `Graphical-Culture-Gen/graphical-culture-gen.py` | Generates the per-gfx-culture advisor `.gfx` files and the unit `.asset` files |
| `Icon-Generator/icon-generator.py` | Resizes `input/*` into `mission_icon_<x>.tga` and writes matching spriteTypes (path `gfx//interface//missions//flags//`, so adjust the path) |
| `Individual-Segment-Name-Gen/name_generator.py`, `Segment-Name-Gen/segment-name-gen.py`, `Noun-Name-Gen/noun_name_gen.py` | Combine syllable or word segment lists into culture, dynasty or place name lists |
| `Loc-Gen/generate_loc.py` | Same as `localisation/_generate_language_localisation.py` (EN → FR/DE/ES copies) |
| `Map-Convert/map-convert.py` | Reads `provinces.bmp`, builds an old→new ID conversion list, and can rewrite definitions, province files, names and areas (most steps are commented out) |
| `Map-Definition-Extract/map-definition-extract.py` | Builds definition.csv rows from the colours used in a province BMP (EU4 or HOI4 format) |
| `ND-Color-Gen/nd_colour_gen.py` | Generates nation designer colour lines → `output_lines.txt` |
| `Number-List-Gen/number-list_gen.py` | Writes a numeric ID list (for pasting into area or continent lists) |
| `Pattered-Definition-Gen/patterned-definition-gen.py` | Generates definition.csv rows with a systematic RGB pattern |
| `Province-Discovery/province_discovery_*.py` | Adds `discovered_by` lines per province group. ASOIAF-specific (westeros, essos lists) |
| `Province-From-Definition-Name-Gen/…py` | Creates `ID - Name.txt` province history files from `proper_definition.csv` |
| `Province-Gen/province_gen.py` | Creates `N - Province.txt` files from `template.txt` for an ID range |
| `Province-Group-Edit/province_group_edit.py` | Bulk-flips `hre = yes/no` for listed IDs. Hardcoded to the `WWU-Old` path |
| `Province-Name-Gen/prov_name_gen.py` | Writes `PROV<id>` loc stubs → `province_names.txt` |
| `Province-Rename/eu4_rename_prov_files.py` | `py -3 eu4_rename_prov_files.py <modroot>`: renames `history/provinces` files to `ID - <PROV loc name>` using `prov_names_l_english.yml` + definition.csv |
| `Quick-Script-Gen/quick_script_gen.py` | Fills `template.txt` once per row of `input.txt` → `mod_output.txt` (generic bulk script generator) |
| `quick.py` | Scratch one-liner (prints `PROV<x>` loc lines) |
| `RGB-To-Decimal-RGB/rgb_to_decimal_rgb.py` | Prints 0–255 RGB values as 0–1 floats |
| `Ruler-History-Gen/ruler_history_gen.py`, `Simple-Ruler-History-Gen/simple_ruler_history-gen.py` | Generate monarch/heir history blocks from culture name lists |
| `Swatch-Gen/swatch_generator.py` | Generates new province colours that are unused in `definition.csv` (random RGB/HSV) |
| `Technology-Year-Shifter/tech_year_changer.py` | Interactive: rewrites `year =` in adm/dip/mil tech files from a start year and increment |
| `Triggered-Modifier-Gen/triggered-modifier-gen.py` | Builds triggered modifiers plus loc from `input.txt` and `template.txt` |
| `Unit-Generator/unit-generator.py` (+ `asoiaf-unit-gen.py`) | Generates `common/units` files, tech unit unlocks and loc from stat tables |
| `Variable-From-Modifier-Gen/variable-from-modifier-gen.py` | Emits script that copies modifier values into variables → `mod_output.txt` |

### `# Development/scripts/Git/`

- `fetch.bat`: `git init`, `git remote add origin https://github.com/dogabeey/WWU`, `git fetch`,
  `git checkout origin/master -f`. **Dangerous**: it points at a different mod's repo and force-checks it out. Don't run it in this repo.
- `update.bat`: `git pull --force`.

---

## 11. Known oddities and inconsistencies (as of this survey)

1. **Missing country loc**: `LPN` (Lo Pan, used in `events/Flavour - Lo Pan.txt` and
   `events/Flavour - Shi.txt`) and `NWD` (Nuka-World) have no `TAG` or `TAG_ADJ` keys.
2. **Missing flags**: `CPY` (Crypts) and `LPN` have no `gfx/flags/*.tga` (REB/PIR/NAT don't need one).
3. **40 orphan `common/countries` files** not registered in country_tags: AKR, ALT, AMA, APP, ASH, BSL,
   DAL, DEL, DOC, DRH, ESC, GMR, HVL, IKT, INC, KTC, MNC, NKR, OKL, OVB, PAM, RDW, RMS, RVM, SAD,
   SIC, SKP, SLT, SML, SPF, TAB, TCO, TEX, TIO, TRT, TSF, TSG, VIG, WIC, YTK. Some tags (AMA, DEL,
   OKL) also have flags. Re-registering one requires a history file too.
4. **Flags for undefined tags** and junk in `gfx/flags/` (`Thumbs.db`, `_temp.psd`).
5. **Non-English loc gap**: the 146 subfolder loc files are English-only (see §4.2).
6. **Event pictures referenced but undefined**: `GOODSPRINGS_RANCH_eventPicture`
   (`events/Flavour - Colonial Pulse.txt:187`), `MIRROR_OF_DOOM_eventPicture`
   (`events/System - Color Picker.txt:985`), `USA_FLAG_RUBBLE_eventPicture`
   (`events/System - War Assist.txt:238`). All 141 defined event sprites have files, and every file is referenced.
7. **Missing textures**: `gfx/interface/ages/age_locked.dds` and `age_unlockable.dds`, referenced in
   `interface/z_fallout_backgrounds.gfx`, exist in neither the mod nor vanilla.
8. `allwaystransparent` misspelling throughout `z_fallout_event_pictures.gfx`.
9. `map/default.map` `only_used_for_random = { 2056 }` is beyond the last defined ID. Duplicate sea IDs
   inside the same area (§1.2). Definition name `Lake Winnipeg` is used for both 11 and 1106.
   `big_mt`, `bermuda` and `caribbean` regions belong to no superregion.
10. `common/country_colors/00_country_colors.txt` is an empty template (no unit colours).
11. `history/provinces/40 -Shalebridge.txt` filename spacing. Some province files contain stale
    `# set_variable … value = 2625` comments.
12. Root `localisation/areas_regions_l_english.yml` is unmodified vanilla content (Europe areas).
13. Several Python tools hardcode other mods' paths (§10). `Git/fetch.bat` targets another repo.
