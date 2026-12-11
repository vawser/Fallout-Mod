# Design: NCR and Caesar's Legion mission trees (the Mojave War pack)

Status: Tree 1, Tree 2 (outcome pairs + Cold Front) and Tree 3 (follow-ons) scripted. First pack of the "unique tree for every nation" plan
([Brainstorm - Mission Trees.md](Brainstorm - Mission Trees.md) §3).

The two trees are designed as **one story told from two sides**. Most missions in one tree either
react to the other tree or race it for the same prize.

---

## 1. Starting situation (bookmark 2290.1.1, from `history/provinces`)

| Province | Id | Owner at start | Why it matters |
|---|---|---|---|
| Shady Sands | 1202 | NCR (capital) | NCR heartland; final Legion target |
| Junktown | 3 | NCR | |
| Mojave Outpost | 266 | NCR | NCR's only foothold in the Mojave |
| Flagstaff | 879 | CAE (capital) | Final NCR target |
| Ruins of Phoenix | 130 | CAE | |
| Fortification Hill | 258 | CAE | Legion's Mojave base, across the river from Hoover |
| Cottonwood Cove (file: Cliffside) | 256 | CAE | River crossing |
| Nipton | 1131 | CAE | Nipton Lottery |
| Searchlight | 119 | CAE | |
| Nelson | 255 | CAE | |
| **Hoover Dam** | **267** | **NVG** | The main flashpoint: neither side owns it at start |
| New Vegas | 1200 | NVG | |
| Bitter Springs | 1209 | NVG | Great Khans massacre site |
| Boulder City | 260 | NVG | |
| Camp Golf area (file: Mt. Shadows Campground) | 273 | NVG | |
| Primm / Goodsprings / Novac | 118 / 117 / 251 | PRI / GDS / NOV | Towns both sides court |
| Hidden Valley | 1210 | MCT (BoS Mojave Chapter) | |
| Nellis AFB | 1212 | BOO | |
| Red Rock Canyon | 285 | JAC | (Khans' lore home; owned by Jacobstown here — check) |
| Yuma | 88 | DRG (Desert Rangers, NCR historical friend) | |
| Denver (file: Buena Vista) | 1251 | SUN | Legion's eastern ambition |

Relations at start: NCR rivals CAE, ENC, BOS, GRK and is friends with DRG. CAE rivals SHA and NVG
and is friends with GRK. NCR has `ncr_reform` (NCR Authority, NCR Faction bloc). CAE is a monarchy with
`legion_reform` (Legion Bloodlust, Legion Ruler/Turmoil/Actions, legitimacy-driven pretender revolts by
BKF/TWH/FRE/HAN).

Because **Mr. House (NVG) owns Hoover Dam at start**, the race for the Dam is three-way: both trees
have to deal with New Vegas first (ally it, absorb it or conquer it).

---

## 2. How the trees connect

Five mechanisms, used together.

### 2.1 Flashpoints (contested missions)
Both trees have a mission for the same place. The first to complete it sets
`flashpoint_<name>_<TAG>` (global flag). The other side's mission then changes: its trigger
switches to "take it from them", and the loser gets a modifier or reaction event.

| Flashpoint | NCR mission | CAE mission | Winner gets | Loser gets |
|---|---|---|---|---|
| Hoover Dam (267) | `NCR_hold_the_dam` | `CAE_take_the_dam` | Big production/trade modifier; unlocks the outcome act | War exhaustion; "retake the Dam" opens its outcome tree |
| Bitter Springs (1209) / Great Khans | `NCR_bitter_springs` | `CAE_khan_alliance` | GRK joins faction or becomes subject/ally | Khans hostile to them. NCR massacre: no winner, Khans lean to CAE |
| Desert Rangers (DRG) | `NCR_ranger_merger` | `CAE_break_the_rangers` | Rangers elite modifier / or terror and manpower | |
| Mojave towns (PRI, GDS, NOV) | `NCR_protect_the_towns` | `CAE_tribute_of_fear` | Towns join faction or become tributaries | |
| New Vegas (NVG) | `NCR_house_question` | `CAE_assault_on_new_vegas` | Strip income, Securitrons (robot pops) | |

**Decided: swap to reaction.** When one side wins a flashpoint, the other side's mission turns into a
reaction mission with its own goal and reward (e.g. NCR wins Bitter Springs → CAE's mission becomes
"turn the Khans"; CAE takes the Dam → NCR's becomes "retake the Dam").

*Engine constraint:* EU4 has no per-mission `potential` (none of the vanilla mission files use one), and
two missions cannot share a column/position. So the swap is done **inside one mission**: each
flashpoint mission has a neutral title (e.g. "The Bitter Springs Question") and its `trigger`
and `effect` branch on the flashpoint flag:

```
trigger = {
    if = { limit = { has_global_flag = flashpoint_bitter_springs_NCR }
        custom_trigger_tooltip = { tooltip = CAE_turn_the_khans_tt  ... }   # reaction goal
    }
    else = { ... }                                                           # original goal
}
```

The description shows the current version using customizable localisation (to be confirmed in-game;
fall back to a desc that covers both if it doesn't render). Missions below it are unaffected, so the
column never dead-ends. Each flashpoint needs two goal/reward sets per side: 5 flashpoints, 10
reaction variants.

Hoover Dam is the exception: winning it swaps **both** nations to their outcome trees, so the loser's
reaction ("retake the Dam") is the first mission of its outcome tree instead (Republic in Peril /
Legion in Retreat).

### 2.2 Reaction missions
Some missions only become completable when the other side has done something. They check the other
tree with `NCR = { mission_completed = X }` / `CAE = { mission_completed = X }` (the trigger exists:
`script_docs/triggers.txt:89`), or the global flag, so they survive tag changes.

| When this completes | The other tree gets |
|---|---|
| `CAE_nipton_lottery` | NCR: `NCR_nipton_outrage` (war support, morale, CB against CAE) |
| `CAE_raid_the_long_15` | NCR: supply-crisis modifier until `NCR_secure_the_long_15` is done |
| `CAE_frumentarii_network` | NCR: `NCR_hunt_the_frumentarii` (counter-spy; removes CAE spy network) |
| `NCR_kill_caesar` (Assassination system) | CAE: fires Legion Turmoil (`legion_turmoil.1`) and opens `CAE_the_succession` |
| `CAE_assassinate_the_president` | NCR: fires the Democracy in Crisis event chain early |
| `NCR_drive_them_across_the_colorado` (Bear Ascendant tree) | CAE: `CAE_hold_the_river` (Legion in Retreat tree; defensive, legitimacy reward) |
| `CAE_march_on_california` | NCR: `NCR_defend_shady_sands` |

### 2.3 Mojave Tension (shared escalation track)
**Decided: global flag tiers.** Tension is four cumulative global flags, `mojave_tension_1` to
`mojave_tension_4` (reaching tier N means flags 1..N are set). Global flags exist whoever owns what
and survive tag changes. Tension only goes up.

Library (in `Effect - Missions.txt` / `Triggers - Missions.txt`):
- `raise_mojave_tension = yes`: sets the next unset tier and fires that tier's event once, using an
  `if` / `else_if` chain (tier 1 → 2 → 3 → 4; at tier 4 it does nothing). Bigger provocations call it
  twice.
- `mojave_tension_at_least = { TIER = n }` → `has_global_flag = mojave_tension_$TIER$`, for mission
  triggers and AI weights.
- A custom tooltip on each raising mission says the current and next tier ("Mojave Tension:
  Skirmishes → Open Hostility").

| Tier | Name | Event (namespace `fallout_mission_mojave`) |
|---|---|---|
| 1 | Skirmishes | Border skirmishes: both sides get a small army tradition / war exhaustion trade-off |
| 2 | Open Hostility | Both get a temporary CB on each other; neutral Mojave towns must lean one way |
| 3 | Brink of War | AI: both become more aggressive; NVG asks one of them for an alliance |
| 4 | The Battle for the Dam | **The First Battle of Hoover Dam**: if not already at war, CAE declares on the Dam's owner (or on NCR). Sets `mojave_campaign_started` |

Raising missions: NCR `NCR_fortify_mojave_outpost`, `NCR_camp_searchlight`; CAE
`CAE_fortification_hill`, `CAE_nipton_lottery` (+2), `CAE_frumentarii_network`, `CAE_sow_dissent`.
That is 7 raises for 4 tiers, so the war arrives after about half of them, whoever pushes.

**Fallbacks**, so tier 6 (which needs `mojave_campaign_started`) can't stall if nobody provokes:
- Any war between NCR and CAE sets tier 4 and `mojave_campaign_started` directly.
- A yearly check: if tension hasn't reached tier 4 by 2300, raise it one tier per year after that.

When the Dam is decided and both trees swap, the outcome event clears all four flags and
`mojave_campaign_started`, so a stalemate (Cold Front) tree can reuse the track for a second round.

This makes the war come from the missions both players take, and gives a human player as either side
a visible clock.

### 2.4 Mirror pairs
Missions in the same column position in both trees pursue the same goal in opposite ways, so the two
trees read side by side (e.g. column 3 of both is "the Mojave front"; NCR's Ranger merger sits where
the Legion's Ranger destruction sits).

### 2.5 Third parties
GRK, DRG, NVG, BOO, MCT and the towns are targets in both trees. Their own trees (Mojave pack, built
next) will react to the same flags, e.g. GRK's tree branches on `flashpoint_bitter_springs_NCR`
(Khans in the NCR Faction) vs `bitter_springs_massacre` (revenge) vs `flashpoint_bitter_springs_CAE`
(Legion ally).

---

## 3. Act structure

**Depth rule (applies to every tree in the mod):** a tree is at most **6–8 tiers** deep
(`position` 1–8). At the last tier the tree either **ends**, or its final mission **swaps to a new
tree** tied to a major change for the nation that makes thematic sense (a war decided, a government
change, a formable, a succession). Here the Hoover Dam outcome is that change.

- **Tree 1, "The Mojave War" (7 tiers, 5 columns each)**: build-up, then the Mojave campaign. Later
  missions are gated by `mojave_campaign_started` and by the flashpoint flags. The Dam mission sits
  at **tier 7** of column 3 and is the swap trigger.
- **Tree 2 (outcome tree, swapped in)**: when the Dam mission completes (own 267 and win the war
  against the other side), an event sets an outcome modifier and calls
  `swap_non_generic_missions = yes`, the same pattern Enclave uses
  (`events/Mission - Enclave.txt:78`, `potential` checks a modifier). Each outcome tree is also
  6–8 tiers and either ends or swaps again on its own major change (e.g. Mars Triumphant → a
  "New Rome" formable; Legion in Retreat → a successor government; Republic in Peril → a
  reformed or military government).

| Hoover Dam result | NCR outcome tree | CAE outcome tree |
|---|---|---|
| NCR holds it | **Bear Ascendant**: annex the Mojave, push into Arizona, govern conquered Legion lands | **Legion in Retreat**: succession crisis, hold Arizona, revanche |
| CAE holds it | **Republic in Peril**: retreat to California, Congress crisis, rebuild | **Mars Triumphant**: march on California, Roman colonies, Caesar's apotheosis |
| NVG (or another) still holds it | **Cold Front**: proxy war, buy off the towns | **Cold Front**: proxy war, Frumentarii |

Swapping drops any unfinished missions in Tree 1. The outcome tree's first mission in each column should pay
out a little of what was left unfinished, so swapping never feels like a penalty.

---

## 4. NCR Tree 1: The Mojave War (7 tiers)

Mission ids use `NCR_` (the draft used `fallout_ncr_*`; the Legion draft used `CAE_`, so keep the
tag-prefix style for both).

**Column 1 — The Republic (politics)**
1. `NCR_shady_sands_charter`: stability and legitimacy (republican tradition) goal. Reward: NCR Authority.
2. `NCR_hold_elections`: complete an election (Election system). Reward: unlock reform tier.
3. `NCR_democracy_in_crisis` (existing loc key, event `fallout_mission_ncr.1`): choose **Hawk**
   (Kimball style: military, sets `NCR_hawk`) or **Dove** (Tandi legacy: diplomacy, sets `NCR_dove`).
   Fires early if CAE completes `CAE_assassinate_the_president`.
4. `NCR_nipton_outrage` *(reaction)*: requires `CAE_nipton_lottery`. Reward: CB, war support, morale.
5. `NCR_war_footing` (Hawk) or `NCR_peace_dividend` (Dove): same slot, different trigger/reward by flag.

**Column 2 — Economy**
1. `NCR_brahmin_barons`: trader estate loyalty and N trade goods provinces. Reward: estate privilege.
2. `NCR_crimson_caravan_charter`: N active caravans (Caravans system). Reward: caravan slot.
3. `NCR_secure_the_long_15`: forts along the route to Mojave Outpost; also clears the Legion raid
   modifier. Reward: trade efficiency.
4. `NCR_gold_reserve_crisis`: choice between **Fiat** (inflation, quick gold) and **Hard currency**
   (slower, stable).
5. `NCR_power_for_the_republic`: requires `flashpoint_hoover_dam_NCR`. Reward: big production modifier.

**Column 3 — The Mojave Front (mirror of CAE column 3; tier 7 is the swap)**
1. `NCR_fortify_mojave_outpost` (266): fort. Tension +1 tier.
2. `NCR_protect_the_towns` *(flashpoint)*: PRI, GDS, NOV in the NCR Faction, subjects or owned.
3. `NCR_camp_searchlight`: take or neutralise Legion positions at Searchlight (119) / Nelson (255).
   Tension +1 tier.
4. `NCR_bitter_springs` *(flashpoint)*: own or occupy 1209 with GRK at war with NCR, or GRK in
   reach (bordering). The effect fires an event (`fallout_mission_ncr.N`) with a **player choice**
   (decided):
   - **Massacre** (lore): fast and cheap. NCR gets army tradition and the Khans lose provinces/
     manpower, but GRK gets a permanent opinion penalty and a revenge CB against NCR. Sets
     `bitter_springs_massacre`. The flashpoint is **not** won: the Khans are driven toward the
     Legion, and CAE's `CAE_khan_alliance` becomes easier (lower requirement, Khans may ask for
     protection). In the Dove path, NCR's stability takes a hit.
   - **Treaty**: costs authority/gold and a truce. GRK joins the NCR Faction or becomes an ally. Sets
     `flashpoint_bitter_springs_NCR`, so CAE's mission swaps to its reaction ("turn the Khans").
   - AI weighting: Hawk NCR leans massacre, Dove NCR leans treaty.
5. `NCR_house_question` *(flashpoint)*: NVG allied, in faction, subject or conquered.
6. `NCR_first_battle_of_hoover_dam`: requires `mojave_campaign_started`; at war with CAE with an army
   at 267.
7. `NCR_hold_the_dam` *(main flashpoint, swap trigger)*: own 267 (or an NVG ally owns it) and win the
   war against CAE. Swaps to the outcome tree. (`NCR_drive_them_across_the_colorado` moves to the
   Bear Ascendant tree.)

**Column 4 — Military**
1. `NCR_ranger_merger` *(flashpoint)*: DRG annexed or a subject. Reward: Ranger elite modifier.
2. `NCR_ranger_veterans`: adopt a doctrine (Doctrine system). Reward: a unique NCR doctrine.
3. `NCR_heavy_troopers`: own a power armour schematic (via the BoS war or a heist). Reward: discipline.
4. `NCR_hunt_the_frumentarii` *(reaction)*: requires `CAE_frumentarii_network`. Reward: removes CAE
   spy network, NCR spy network on CAE.
5. `NCR_kill_caesar`: complete an assassination on CAE (Assassination system). Opens `CAE_the_succession`.

**Column 5 — Allies and rivals**
1. `NCR_expand_the_faction`: N members in the NCR Faction. Reward: authority.
2. `NCR_annex_the_states`: integrate N faction members from core California (ties to the Core
   California pack).
3. `NCR_brotherhood_question`: MCT/BOS: truce (alliance or non-aggression) or defeat. Reward:
   schematics either way.
4. `NCR_boomers_friendship`: BOO allied. Reward: artillery modifier; if Boomers restore the B-29
   (their tree) the NCR gets an event.
5. `NCR_defend_shady_sands` *(reaction)*: requires `CAE_march_on_california`. Defensive reward.

---

## 5. Legion Tree 1: The Mojave War (7 tiers)

Reuses the draft missions where they fit. **Draft bug to fix when implementing**:
`CAE_home_of_the_legion` requires `CAE_prepare_the_legions`, but the mission is named
`CAE_prepare_the_legionnaires`.

**Column 1 — Caesar (internal)**
1. `CAE_prepare_the_legionnaires` (draft): army size and manpower at 90%. Reward: mil power.
2. `CAE_name_an_heir`: legitimacy ≥ 75 and an heir. Reward: sets `CAE_heir_named`, which lowers
   the chance of Legion Turmoil on succession.
3. `CAE_mars_day`: religious unity / Cult of Mars fervour. Reward: Legion Bloodlust.
4. `CAE_the_succession` *(reaction)*: requires Caesar's death (or `NCR_kill_caesar`). Survive Legion
   Turmoil with legitimacy back over 50. Reward: Lanius-style ruler modifier.
5. `CAE_son_of_mars`: late capstone (all of Arizona and Nevada). Reward: Bloodlust cap, prestige.

**Column 2 — The 86 Tribes**
1. `CAE_home_of_the_legion` (draft): all of `arizona_region`.
2. `CAE_absorb_the_tribes`: BKF, TWH, FRE and HAN do not exist (they are also the pretender tags in
   Legion Turmoil, so absorbing them removes that threat). Reward: `pop_tribal` → `pop_legion` in Arizona.
3. `CAE_secure_the_south` (draft): `el_medio_area` and `caborca_area`.
4. `CAE_bolster_the_eastern_flank` (draft): 5 forts in New Mexico / Colorado.
5. `CAE_denver`: own 1251. Reward: a second capital-style modifier.

**Column 3 — The Mojave Front (mirror of NCR column 3)**
1. `CAE_fortification_hill` (258): fort. Tension +1 tier.
2. `CAE_nipton_lottery`: own 1131 and choose to make an example of it. Tension +2 tiers. Opens
   `NCR_nipton_outrage`; Mojave towns' opinion of CAE drops.
3. `CAE_tribute_of_fear` *(flashpoint)*: PRI, GDS, NOV subjects/tributaries or owned.
4. `CAE_oust_the_scum` (draft): `palo_verde_area`, `bloomfield_area`, `goffs_area`.
5. `CAE_reinforcement_in_the_mojave` (draft): 10 fortified/military-camp provinces in `nevada_region`.
6. `CAE_assault_on_new_vegas` (draft) *(flashpoint)*: war with NVG / own `new_vegas_area`.
7. `CAE_take_the_dam` *(main flashpoint, swap trigger)*: own 267 and win the war against NCR. Swaps
   to the outcome tree. Replaces the draft's `CAE_exploit_hoover_dam`, whose reward moves into the
   Mars Triumphant tree.

**Column 4 — Frumentarii**
1. `CAE_frumentarii_network`: spy network on NCR. Tension +1 tier. Opens `NCR_hunt_the_frumentarii`.
2. `CAE_raid_the_long_15`: caravan sabotage against NCR (needs a raid effect; see §7). Gives NCR the
   supply-crisis modifier.
3. `CAE_infiltrate_freeside`: spy network on NVG. Reward: reveals NVG, cheaper war on NVG.
4. `CAE_assassinate_the_president`: assassination on NCR. Fires NCR's Democracy in Crisis early.
5. `CAE_sow_dissent`: support rebels in NCR's Mojave provinces. Tension +1 tier. (`CAE_hold_the_river`
   moves to the Legion in Retreat tree, where it reacts to `NCR_drive_them_across_the_colorado`.)

**Column 5 — Allies and slaves**
1. `CAE_khan_alliance` *(flashpoint)*: GRK allied or subject. Mutually exclusive with NCR's treaty
   at Bitter Springs.
2. `CAE_break_the_rangers` *(flashpoint)*: DRG does not exist, or is CAE's tributary.
3. `CAE_white_legs_tribute`: WLS a tributary (ties into the Zion pack).
4. `CAE_slave_economy`: slavery allowed, N slave provinces. Reward: production, Slave Raid improvements.
5. `CAE_march_on_california`: own Mojave Outpost (266) and a province in core California.
   Opens `NCR_defend_shady_sands`.

---

## 6. Decisions to make (asked one at a time)

1. ~~Act structure~~: settled. 7-tier Mojave War tree, swapping at tier 7 to an outcome tree (depth rule, §3).
2. ~~Flashpoint lock~~: settled. **Swap to reaction** (§2.1).
3. ~~Where Mojave Tension lives~~: settled. **Global flag tiers** (§2.3).
4. ~~Bitter Springs~~: settled. **Player choice** (massacre or treaty, §4 column 3).
5. ~~Icons~~: settled. **Reuse existing icons** (§8). Avoid `mission_usa_flag` as a placeholder.

## 7. Implementation notes

- Files: `missions/Missions - NCR.txt` and `missions/Missions - Caesar's Legion.txt` (replace the
  commented drafts; move the old drafts to `.Archive/missions/`), outcome trees in
  `Missions - NCR - <Outcome>.txt` / `Missions - Caesar's Legion - <Outcome>.txt`.
- Events: `events/Mission - NCR.txt` (`fallout_mission_ncr`, next id 2), new
  `events/Mission - Caesar's Legion.txt` (`fallout_mission_cae`), new
  `events/Mission - Mojave.txt` (`fallout_mission_mojave`) for the shared tension/flashpoint events.
- Loc: `localisation/missions/fallout_mission_ncr_l_english.yml` (exists), new
  `fallout_mission_cae_l_english.yml` and `fallout_mission_mojave_l_english.yml` (UTF-8 with BOM).
- Modifiers: `common/event_modifiers/Mission - NCR.txt`, `Mission - Caesar's Legion.txt`.
- Library additions: `raise_mojave_tension`, `mojave_tension_at_least = { TIER }`, `set_flashpoint_winner = { NAME TAG }`,
  `has_flashpoint = { NAME }`, plus "area held by me or subject" triggers to shorten the draft's
  repeated area checks.
- Gaps to check before writing: is there an effect to sabotage another country's caravans
  (for `CAE_raid_the_long_15`)? Can the Assassination system target a specific tag from a mission?
  Who owns Red Rock Canyon in lore vs map (JAC at start)?
- AI: both trees are `ai = yes`. Give the Dam missions high `ai_weight` so the AI actually fights for
  it; tension tier 4 forces the war if the AI hasn't started it.
- Validate with PdxValidator after each file; test with `event fallout_mission_mojave.N` and
  `complete_mission` console checks (handed to the user, not run by us).

## 8. Icon assignments (reusing existing icons)

Icons are referenced as `icon = mission_<file>`, with files in `gfx/interface/missions/icons/`
(131 exist). The drafts used `mission_usa_flag` as a placeholder 18 times; give every new mission a
real icon instead. Repeats are fine where the theme matches.

**NCR**

| Mission | Icon |
|---|---|
| `NCR_shady_sands_charter` | `mission_ncr_statue` |
| `NCR_hold_elections` | `mission_government_ruins` |
| `NCR_democracy_in_crisis` | `mission_usa_flag` |
| `NCR_nipton_outrage` | `mission_skeleton_1` |
| `NCR_war_footing` / `NCR_peace_dividend` | `mission_ncr_trooper` |
| `NCR_brahmin_barons` | `mission_ranch` |
| `NCR_crimson_caravan_charter` | `mission_market` |
| `NCR_secure_the_long_15` | `mission_highway` |
| `NCR_gold_reserve_crisis` | `mission_shopkeeper` |
| `NCR_power_for_the_republic` | `mission_substation` |
| `NCR_fortify_mojave_outpost` | `mission_ncr_outpost` |
| `NCR_protect_the_towns` | `mission_goodsprings` |
| `NCR_camp_searchlight` | `mission_ncr_camp` |
| `NCR_bitter_springs` | `mission_encampment` |
| `NCR_house_question` | `mission_lucky_38` |
| `NCR_first_battle_of_hoover_dam` | `mission_hoover_dam_patrol` |
| `NCR_hold_the_dam` | `mission_river` |
| `NCR_ranger_merger` | `mission_valley` |
| `NCR_ranger_veterans` | `mission_army_barracks` |
| `NCR_heavy_troopers` | `mission_bos_power_armour` |
| `NCR_hunt_the_frumentarii` | `mission_jail` |
| `NCR_kill_caesar` | `mission_dead_man` |
| `NCR_expand_the_faction` | `mission_ncr_statue` |
| `NCR_annex_the_states` | `mission_street_1` |
| `NCR_brotherhood_question` | `mission_bos_head_1` |
| `NCR_boomers_friendship` | `mission_artillery` |
| `NCR_defend_shady_sands` | `mission_barbed_wall` |

**Legion**

| Mission | Icon |
|---|---|
| `CAE_prepare_the_legionnaires` | `mission_legion_camp` |
| `CAE_name_an_heir` | `mission_legion_cross` |
| `CAE_mars_day` | `mission_legion_fire` |
| `CAE_the_succession` | `mission_legion_skeleton` |
| `CAE_son_of_mars` | `mission_legion_cross` |
| `CAE_home_of_the_legion` | `mission_wasteland_2` |
| `CAE_absorb_the_tribes` | `mission_raider_2` |
| `CAE_secure_the_south` | `mission_wasteland_3` |
| `CAE_bolster_the_eastern_flank` | `mission_barbed_wall_2` |
| `CAE_denver` | `mission_rubble_1` |
| `CAE_fortification_hill` | `mission_legion_camp` |
| `CAE_nipton_lottery` | `mission_skeletons_on_pew` |
| `CAE_tribute_of_fear` | `mission_prisoner_1` |
| `CAE_oust_the_scum` | `mission_sacked_caravan` |
| `CAE_reinforcement_in_the_mojave` | `mission_encampment` |
| `CAE_assault_on_new_vegas` | `mission_freeside` |
| `CAE_take_the_dam` | `mission_hoover_dam_patrol` |
| `CAE_frumentarii_network` | `mission_seedy_man` |
| `CAE_raid_the_long_15` | `mission_sacked_caravan` |
| `CAE_infiltrate_freeside` | `mission_street_2` |
| `CAE_assassinate_the_president` | `mission_dead_man` |
| `CAE_sow_dissent` | `mission_raider_3` |
| `CAE_khan_alliance` | `mission_drug_dealer` |
| `CAE_break_the_rangers` | `mission_grave` |
| `CAE_white_legs_tribute` | `mission_zion` |
| `CAE_slave_economy` | `mission_prisoner_2` |
| `CAE_march_on_california` | `mission_legion_fire` |

Before scripting, confirm that `icon = mission_<file>` resolves for files that no current mission
uses yet (`interface/z_fallout_missions.gfx` only defines frames and buttons, so icons presumably load
by naming convention). If one doesn't show, the validator or `error.log` will name it.

## 9. Implementation status (Tree 1 and Tree 2 scripted)

Files: `missions/Missions - NCR.txt`, `missions/Missions - Caesar's Legion.txt` (old drafts in
`.Archive/missions/`), `events/Mission - Mojave.txt` (`fallout_mission_mojave.1-4, .10, .20, .21`),
`events/Mission - NCR.txt` (`.2` Bitter Springs, `.3` Gold Reserve), modifiers in
`common/event_modifiers/Mission - {NCR, Caesar's Legion, Mojave}.txt`, loc in
`localisation/missions/fallout_mission_{ncr, caesars_legion, mojave}_l_english.yml`, helpers appended
to `Effect - Missions.txt` / `Triggers - Missions.txt`, yearly check in `on_yearly_pulse_5`,
assassination flags in `events/System - Assassination.txt` (`.1`/`.2`, using `FROM` as the
assassin; to confirm in game).

Differences from the design above:
- **Tree swap (done with Tree 2).** `fallout_mission_mojave.20/.21/.22` set the outcome or Cold
  Front modifier and call `swap_non_generic_missions` in `after`. Tree 1 series exclude
  `has_mojave_outcome`.
- `NCR_democracy_in_crisis` reuses the existing event `fallout_mission_ncr.1`: the democratic
  option is the **Dove** path, the oligarchic option the **Hawk** path. The mission completes from
  2295, or earlier if the Legion assassinates the NCR's leader.
- `NCR_camp_searchlight` ("Forward Camps"): own Searchlight (119) **or** 4 provinces in Nevada.
- `CAE_home_of_the_legion`: 30 provinces in Arizona (the region has 62), not all of it.
  `CAE_son_of_mars` still needs all of Arizona.
- `CAE_the_succession` has no fallback: it stays open until Caesar is killed or replaced.
  `CAE_son_of_mars` therefore requires `CAE_mars_day` instead.
- `CAE_raid_the_long_15` gives the NCR a 10-year `mission_ncr_long_15_raided` modifier, which
  `NCR_secure_the_long_15` removes (there is no caravan-sabotage effect).
- Bitter Springs massacre: Khans lose manpower and get the `razed_province` opinion plus a
  retribution CB on the NCR. Treaty: white peace if at war, then the Khans join the NCR Faction.

---

## 10. Tree 2: the outcome trees (design)

Status: scripted (§13). Four trees in two linked pairs, because each Hoover Dam result produces one tree
per side:

| Result | NCR tree | CAE tree | Pair theme |
|---|---|---|---|
| NCR wins the Dam | **Bear Ascendant** | **Legion in Retreat** | The Republic pushes into Arizona; the Legion fights for survival |
| CAE wins the Dam | **Republic in Peril** | **Mars Triumphant** | The Legion marches on California; the Republic fights for survival |

Same rules as Tree 1: 5 columns, at most 7 tiers, contested missions swap to reactions, and each
tree ends on a major change (§3). Mission ids keep the `NCR_` / `CAE_` prefixes.

### 10.1 What carries over from Tree 1

- **Swap**: add `after = { swap_non_generic_missions = yes }` to `fallout_mission_mojave.20/.21`.
  Tree 1 series get `NOT = { has_country_modifier = <outcome modifier> }` in `potential`; each
  outcome tree's series require its modifier (Enclave pattern).
- **Revanche track (decided: separate events)**: the four `mojave_tension_N` flags are cleared when
  the Dam is decided (`reset_mojave_tension`), so the outcome trees reuse the **same flags** as a
  Revanche track, but with **their own effect and events**:
  - `raise_revanche = yes` (new, in `Effect - Missions.txt`): same tier logic as
    `raise_mojave_tension`, but fires `fallout_mission_mojave.31`-`.34` and shows its own tooltip
    (`REVANCHE_RAISE_TT`). Only the loser's missions call it.
  - Events go to the countries holding a Tree 2 outcome modifier (found by role, not tag):
    `.31` "Whispers of Revenge" (loser: army tradition; winner: a warning), `.32` "Border
    Provocations" (loser gets a CB on the winner), `.33` "The Loser Rearms" (loser forcelimit
    modifier; winner may fortify the Dam), `.34` **"The Second Battle of Hoover Dam"** (the loser
    declares war on whoever owns the Dam; sets `mojave_second_battle`).
  - The Tree 1 events `.1`-`.4` and their text are untouched. The yearly check `.10` already stops
    once `mojave_hoover_decided` is set, so it never fires Tree 1 events after the decision.
  - Cold Front does not use Revanche (§10.6).
- **The loser's first mission is "Retake the Dam"**, at tier 1 of the front column. If it completes,
  it sets `mojave_dam_retaken_<TAG>` and the winner's tree gets a reaction ("Hold What We Won"). It does
  **not** swap the trees again, so there's no ping-pong.
- **New flashpoints** for each pair (below) use the same `set_flashpoint_winner` helper.

### 10.2 Pair A: Bear Ascendant (NCR) vs Legion in Retreat (CAE)

Flashpoints: **flagstaff** (879, the Legion capital), **arizona_tribes** (whether the conquered
tribes rise for the NCR or are re-conquered by the Legion), **fortification_hill** (258, the river
crossing).

**NCR: Bear Ascendant**

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | Governing the Mojave | Mojave Territories (core the Mojave) → Freeside Police Actions (NVG subject or ally) → Mojave Elections → Statehood for the Mojave → **A Republic of the West** (T5, capstone) | Capstone branches on Hawk/Dove, see end below |
| 2 | Across the Colorado | Drive Them Across the Colorado (258, 256; *flashpoint fortification_hill*) → The Arizona Strip → Burn the Legion Camps → **Flagstaff** (879, *flashpoint*) → Phoenix (130) → Santa Fe (335) | Opens CAE "Hold the River"; Flagstaff opens CAE "The Last Stand" |
| 3 | Power and Plenty | Power Grid of the West (own 267, build in Mojave) → Rebuild Boulder City → Extend the Caravan Routes East → Brahmin Baron Backlash (estate choice) → Prosperity Dividend | Reacts to CAE "Sabotage the Dam" (until fixed, a production malus) |
| 4 | Securing the Peace | Hunt the Remnants (reaction to CAE guerrilla missions) → Garrison the Frontier (forts) → Ranger Outposts → Demobilise the Veterans | Reaction: "Hold What We Won" if CAE retakes the Dam |
| 5 | Friends and Former Foes | Free the Tribes (*flashpoint arizona_tribes*: release BKF/TWH/FRE/HAN as NCR Faction members) → Reconcile with the Khans (branches on Bitter Springs choice) → Brotherhood Accord → The Great Western Peace | Free the Tribes mirrors CAE "Reclaim the Tribes" |

**End (major change)**: *A Republic of the West* requires Flagstaff and Phoenix.
- **Dove**: grants the existing **Great Western Peace** decision effect (modifier
  `the_great_western_peace`). The tree ends there; the NCR is at peace and finished as a republic.
- **Hawk**: unlocks forming the **New Californian Empire** (X03, existing formable) and swaps to a
  future "New California Empire" tree (a later pack).

**CAE: Legion in Retreat**

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | The Throne | Caesar's Wrath (legitimacy recovery) → Purge the Failures (execute generals: stability vs army tradition choice) → The Legate Rises (Lanius-style heir) → **The Legion Endures** (T4, capstone) | Uses Legion Ruler/Turmoil; the heir from Tree 1 `CAE_heir_named` helps |
| 2 | The River | **Retake the Dam** (T1, reaction, revanche) → Hold the River (258/256, *flashpoint fortification_hill*) → Fortify Flagstaff (*flashpoint flagstaff*) → The Last Stand (only if NCR holds Flagstaff: retake it) | Retake the Dam raises Revanche |
| 3 | The Tribes Rise | Crush the Pretenders (Legion Turmoil tags) → Reclaim the Tribes (*flashpoint arizona_tribes*) → Blood Oaths (tribal pops → legion pops) | Mirrors NCR "Free the Tribes" |
| 4 | Shadow War | Frumentarii Cells in the Mojave (spy network) → Guerrilla Raids (NCR malus, Revanche +1) → Sabotage the Dam (NCR production malus until fixed; Revanche +1) → Turn the Khans Again | NCR "Hunt the Remnants" reacts to Guerrilla Raids |
| 5 | Look East | Abandon the West? (choice: commit east, or keep fighting) → Secure Colorado → Denver (if not done in Tree 1) → **New Rome in the East** (move the capital to Denver or another eastern province) | Alternative end below |

**End (major change)**: one of two.
- *The Legion Endures*: legitimacy restored under a new Caesar. Swap to a future "Legion Reborn"
  tree (later pack).
- *New Rome in the East*: the capital moves east. The tree ends, and the Legion becomes an eastern
  power that no longer chases the Mojave.

### 10.3 Pair B: Mars Triumphant (CAE) vs Republic in Peril (NCR)

Flashpoints: **mojave_outpost** (266, the gate to California), **shady_sands** (1202, the NCR
capital), **ncr_faction** (whether NCR Faction members stay loyal or defect to the Legion).

**CAE: Mars Triumphant**

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | Imperium | Caesar's Triumph (prestige, Bloodlust) → The Strip as Legion City (own 1200, Legion pops) → Name an Heir (if not done) → Caesar's Health (choice: surgery or faith) → **Empire of the Legion** (T5, capstone) | Health choice: success keeps Caesar; failure opens a succession crisis |
| 2 | The March West | Take the Mojave Outpost (*flashpoint mojave_outpost*) → Barstow and the Long 15 → The Boneyard (409) → **Shady Sands** (1202, *flashpoint*) → Pacify California | Shady Sands opens NCR "The Fall of Shady Sands" reaction |
| 3 | Pacify the Mojave | Crosses on the Long 15 (harsh treatment) → Legion Colonies (legion pops in Nevada) → Slave Markets of Vegas → The Mojave Pacified | NCR "Ranger Guerrillas" can reverse colonies |
| 4 | Break the Republic | Frumentarii in Shady Sands → Buy the Brahmin Barons (NCR estate unrest) → Turn the Faction (*flashpoint ncr_faction*: members defect to CAE as tributaries) → Assassinate the President (if not done) | Mirrors NCR "Hold the Faction Together" |
| 5 | Allies of Convenience | Reward the Khans (or punish them) → White Legs Unleashed (raids on NCR) → A Deal with the Brotherhood (non-aggression) → Legion Navy? (coastal provinces) | |

**End (major change)**: *Empire of the Legion* requires Phoenix (130), Santa Fe (335), Shady Sands
(1202) and Hoover Dam (267), the same as the existing formable. It grants the **form Empire of the
Legion** decision effect (X01) and swaps to a future "Empire of the Legion" tree.

**NCR: Republic in Peril**

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | The Crisis | Retreat to California (cut losses: drop Mojave cores) → Congress in Uproar (choice: **Martial Law** or **Rally the Republic**) → Emergency Powers / National Unity → **Save the Republic** (T4, capstone) | Capstone end below |
| 2 | The Last Line | **Retake the Dam** (T1, reaction, revanche) → Hold the Mojave Outpost (*flashpoint mojave_outpost*) → The Fall of Shady Sands (reaction if CAE takes 1202: retake it) or Shady Sands Holds (*flashpoint shady_sands*) | Retake the Dam raises Revanche |
| 3 | Refugees and Rations | Mojave Refugees (wastelander pops move west: Pop Influx) → Rationing (choice) → Rebuild the Gold Reserve → War Bonds | |
| 4 | Rebuild the Army | Conscription → Ranger Guerrillas (raid Legion colonies; reverses CAE "Legion Colonies") → Heavy Troopers Return → The Second Battle (Revanche tier 4 war) | |
| 5 | Hold the Faction Together | Faction Loyalty (*flashpoint ncr_faction*) → Alliance of Necessity (BoS or Enclave) → Call the Khans (if the treaty was signed) → Every Settlement Counts | Mirrors CAE "Turn the Faction" |

**End (major change)**: one of two, from the Congress choice.
- **Martial Law**: switch to `ncr_state_reform` (the existing NCR State monarchy form) via
  `change_government_effect`, and swap to a future "NCR State" tree.
- **Rally the Republic**: the Republic survives as a democracy. The tree ends with a large
  stability/republican tradition reward.

### 10.4 Size check

| Tree | Missions | Deepest column |
|---|---|---|
| Bear Ascendant | 24 | 6 (Across the Colorado) |
| Legion in Retreat | 19 | 4 |
| Mars Triumphant | 22 | 5 |
| Republic in Peril | 19 | 4 |

All are within the 6–8 tier rule. The losers' trees are shorter and more defensive.

### 10.5 Open decisions (to ask one at a time)

1. ~~Stalemate / Cold Front~~: settled. **Trigger by date** (§10.6). Was: trigger it by date
   (e.g. 2310 with the Dam undecided, both sides swap), or drop it.
2. ~~Follow-on trees~~: settled. **Design them now** (§11). Was (New California Empire, NCR State, Legion Reborn, Empire of the Legion):
   design them now, or let these capstones swap to nothing (tree ends) until a later pack?
3. ~~Revanche track~~: settled. **Separate events** (§10.1).

### 10.6 Cold Front (stalemate, both sides) — decided: trigger by date

**Trigger**: the yearly check (`fallout_mission_mojave.10`) gets a third branch. If it is 2310 or
later, `mojave_hoover_decided` is not set and NCR and CAE are at peace, it fires a new event
`fallout_mission_mojave.22` "The Cold Front" to both. That event sets `mojave_cold_front` (global),
gives each side `mission_ncr_cold_front` / `mission_cae_cold_front` (permanent) and swaps both trees.
Tree 1's Dam missions stay possible in spirit through the Cold Front capstone below.

The Cold Front trees mirror each other (5 columns, at most 5 tiers each, about 18 missions per side):

| Col | NCR: Cold Front | CAE: Cold Front | Links |
|---|---|---|---|
| 1 | Home Front: War Weariness (choice: cut the army or raise taxes) → Election Year → Steady Hands | The Patient Caesar: Restless Legions (Bloodlust drain) → Games of Mars → Iron Discipline | |
| 2 | Proxy War: Arm the Towns → Fund the Tribes (BKF/TWH rebels in CAE) → Ranger Raids | Proxy War: Arm the Fiends / Powder Gangers (FIE, POW) → Raid the Outpost → Terror on the Long 15 | Each side's proxy missions put a malus on the other until countered |
| 3 | The House Card (*flashpoint house_influence*: NVG allied or subject) → Buy the Strip | The House Card (*flashpoint house_influence*: NVG subject or conquered) → Strip the Strip | Same flashpoint name for both; reaction for the loser |
| 4 | Spy vs Spy: Ranger Intelligence → Turn a Frumentarius → Expose the Network | Spy vs Spy: Frumentarii Cells → Turn a Ranger → Expose the Network | Mirrored; completing "Expose" first removes the other's spy network |
| 5 | **Break the Stalemate** (capstone) | **Break the Stalemate** (capstone) | See below |

**End (major change)**: *Break the Stalemate* requires owning Hoover Dam and winning a war against
the other side, the same as Tree 1's Dam mission. It calls `decide_hoover_dam`, which swaps
**both** sides into Pair A or Pair B. So Cold Front is a holding pattern that always leads back into
the main story. If nobody ever breaks it, the tree simply ends there.

Revanche flags are not used in Cold Front; proxy missions carry the pressure instead.

---

## 11. Tree 3: the follow-on trees (design)

Status: scripted (§14). These are the trees the Tree 2 capstones swap into. They are the **last trees**
in the NCR/Legion chain: each one ends for good, except Legion Reborn, which can still lead into
Empire of the Legion (the Legion's comeback).

### 11.1 The full chain

```
Tree 1: Mojave War ──Dam──► Pair A ─► Bear Ascendant ──Hawk──► New California Empire (end)
                    │                 │               └─Dove──► (ends: Great Western Peace)
                    │                 └ Legion in Retreat ─Endures─► Legion Reborn ──► Empire of the Legion (end)
                    │                                    └─East────► (ends: New Rome in the East)
                    ├──► Pair B ─► Mars Triumphant ──────────────► Empire of the Legion (end)
                    │             └ Republic in Peril ─Martial Law─► NCR State (end)
                    │                                 └─Rally──────► (ends: the Republic survives)
                    └──2310──► Cold Front ──Break the Stalemate──► Pair A or B
```

### 11.2 Roles instead of tags

Two of these trees belong to formed tags (X03 New Californian Empire, X01 Empire of the Legion),
and the formable decisions do **not** swap missions on a tag change (`#apply_tag_switch_effect`
is commented out in `System - Formable Tags.txt`). So from Tree 2 onward:

- **Series `potential` checks a permanent role modifier, not a tag.** Country modifiers survive
  `change_tag`. Roles: `mission_role_new_california_empire`, `mission_role_ncr_state`,
  `mission_role_legion_reborn`, `mission_role_empire_of_the_legion` (plus the Tree 2 outcome
  modifiers, which already work this way).
- **Cross-tree checks find the rival by role**, e.g.
  `any_country = { has_country_modifier = mission_role_legion_reborn }`, via a helper trigger
  `mojave_role_exists = { ROLE = legion_reborn }`. Never `CAE = { ... }` after Tree 1.
- **Capstones that form a tag do it themselves**: the mission effect runs the same effects as the
  formable decision (`change_tag`, rank, claims, modifier), adds the role modifier, then
  `swap_non_generic_missions = yes`. If the player forms the tag early through the decision, nothing
  breaks, because the tree is keyed to the role, not the tag.
- **A rival whose tree has ended** (e.g. the NCR after the Great Western Peace) has no role
  modifier. Missions that target it fall back to plain conditions on its land (own Shady Sands, etc.).

### 11.3 Pair C: New California Empire (NCR, Hawk victory) vs Legion Reborn (CAE, new Caesar)

Flashpoints: **denver** (1251), **third_battle** (Hoover Dam, a third war), **republican_ghost**
(republican rebels inside the Empire, backed by the Legion).

**New California Empire** (role `new_california_empire`, tag X03). 5 columns, deepest 6.

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | The Imperial Court | Crown the Emperor (legitimacy) → An Imperial Senate (estate privileges) → The Republican Ghost (*flashpoint republican_ghost*: put down republican rebels or co-opt them) → Imperial Succession → **Pax Californiana** (capstone) | Legion Reborn's "Arm the Republicans" feeds the rebels |
| 2 | The Eastern Marches | The Arizona Provinces (core Arizona) → New Mexico → **Denver** (*flashpoint denver*) → The Texas Frontier → The Great River (own provinces on the Mississippi/central plains) → Sea to Sea? (optional, east coast foothold) | Denver mirrors Legion Reborn |
| 3 | The Pacific | San Francisco (SHI or X02 Shi Empire: subject, ally or conquered; links to the San Francisco pack) → Navarro and the Enclave Remnant → Oregon and Washington | Shi Empire tree (later pack) reacts |
| 4 | The Imperial Army | Vertibird Squadrons (schematic) → Power Armour Corps (schematic) → The Bomb (Nuclear Program stage) → Imperial Legions | |
| 5 | Old Enemies | The Brotherhood Submits (BOS/MCT subject or destroyed) → **The Third Battle of Hoover Dam** (*flashpoint third_battle*, defend it) → The Legion's End (no `legion_reborn` role exists) | Reaction if Legion Reborn wins the third battle |

**End**: *Pax Californiana* needs Denver, San Francisco, the Third Battle of Hoover Dam and stability 3. It grants a
permanent "Pax Californiana" modifier and the tree **ends**.

**Legion Reborn** (role `legion_reborn`, tag CAE). 5 columns, deepest 5.

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | The New Caesar | Consolidate the Throne → A New Cult of Mars → Reform the Legion (choice: **Old Ways** (bonuses to Bloodlust and slavery) or **Reformed Legion** (tech, trade, accept other cultures)) → **The Legion Reborn** (capstone) | Choice changes the capstone, below |
| 2 | Revenge | Rebuild the Legions → Retake Flagstaff (if lost) → **The Third Battle of Hoover Dam** (*flashpoint third_battle*, take the Dam) → March on Shady Sands | |
| 3 | Eastern Destiny | Secure Colorado → **Denver** (*flashpoint denver*) → New Mexico Tributaries → South to Mexico (X07 or the Mexican tags) | |
| 4 | Frumentarii | Agents in the Empire → **Arm the Republicans** (*flashpoint republican_ghost*: spawn republican rebels in the Empire) → Kill the Emperor (Assassination system, role-checked) | |
| 5 | The Tribes | Re-forge the Tribes (tribal pops → legion pops) → White Legs and Dead Horses (links to the Zion pack) → The 87th Tribe | |

**End**: *The Legion Reborn*, depending on the choice.
- **Old Ways** + Phoenix, Santa Fe, Shady Sands and Hoover Dam owned: forms **Empire of the Legion**
  (X01) and swaps to that tree.
- **Reformed Legion**, or the four provinces not held: a permanent "Reformed Legion" modifier
  (better tech and trade, lower Bloodlust), and the tree **ends**.

### 11.4 Pair D: Empire of the Legion (CAE, victory) vs NCR State (NCR, martial law)

Flashpoints: **shady_sands_reconquest** (1202), **the_bomb** (who gets nuclear weapons first),
**brotherhood_alliance** (who wins the BoS over).

**Empire of the Legion** (role `empire_of_the_legion`, tag X01). Reached from Mars Triumphant or
Legion Reborn. 5 columns, deepest 6.

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | Imperial Rome | The Imperial Capital (choice: Shady Sands, New Vegas or Flagstaff) → The Imperial Succession (heir laws; Legion Turmoil softened) → The Deification of Caesar → **Pax Martis** (capstone) | |
| 2 | Pacify the West Coast | Core California → **Hold Shady Sands** (*flashpoint shady_sands_reconquest*, defend) → The Hub and the Boneyard → San Francisco (SHI/X02) → The North (Vault City, New Reno, Redding) → Oregon | NCR State reacts to Shady Sands |
| 3 | The Slave Empire | Colonies of Legionaries (legion pops) → Roads of the Empire (caravans) → The Great Slave Revolt (event chain: suppress or free) → Bread and Games | |
| 4 | Enemies of Rome | Lost Hills (*flashpoint brotherhood_alliance*: BoS subject or destroyed, take their schematics) → **The Bomb** (*flashpoint the_bomb*: deny the NCR State nuclear weapons, or seize a program) → The Last Republicans (no `ncr_state` role exists) | |
| 5 | The East | The Enclave Question (ENC or X04 United States) → Texas → Denver → The Mississippi | Links to the Enclave pack |

**End**: *Pax Martis* grants a permanent "Pax Martis" modifier and the tree **ends**.

**NCR State** (role `ncr_state`, tag NCR, government `ncr_state_reform`). 5 columns, deepest 5.

| Col | Theme | Missions (tier order) | Links |
|---|---|---|---|
| 1 | The Junta | The General's Council → Curfew and Loyalty Oaths → Purge the Collaborators → **The Question of Elections** (capstone) | End below |
| 2 | Reconquest | Hold the Line (defensive forts) → **Retake Shady Sands** (*flashpoint shady_sands_reconquest*, only if lost) → Back to the Mojave Outpost → The Fourth Battle of Hoover Dam | |
| 3 | War Economy | Total Mobilisation → Factories of the Republic (production) → The Pops Return (wastelander pops) → End Rationing | |
| 4 | Desperate Measures | Rangers Behind the Lines (spy network, rebels in Legion land) → **The Bomb** (*flashpoint the_bomb*: reach the Nuclear Program's last stage) → Nuclear Ultimatum (Nuclear Strike system, one strike or a forced peace) | The most dramatic choice in the chain |
| 5 | Unlikely Allies | **The Brotherhood Pact** (*flashpoint brotherhood_alliance*) → A Deal with the Enclave (choice: accept Enclave help and its strings, or refuse) → The Free Cities (Vault City, New Reno as allies) | |

**End**: *The Question of Elections*.
- **Restore Democracy**: switch back to `ncr_reform` (`change_government_effect`), with a big
  stability and republican tradition reward. The tree **ends**.
- **The State Endures**: keep `ncr_state_reform` with a permanent "Garrison State" modifier
  (military bonuses, lower diplomacy). The tree **ends**.

### 11.5 Size check

| Tree | Missions | Deepest column |
|---|---|---|
| New California Empire | 21 | 6 |
| Legion Reborn | 18 | 4 |
| Empire of the Legion | 21 | 6 |
| NCR State | 18 | 4 |

### 11.6 Open decisions

1. ~~The Bomb~~: settled. **Keep it** (§11.7).
2. ~~Cross-pack hooks~~: settled. **Design them now** (§12).

### 11.7 The Bomb — decided: keep it

How the NCR State's Desperate Measures column uses the existing Nuclear Program / Nuclear Strike
systems (`decisions/System - Nuclear Program.txt`, `events/System - Nuclear Strike.txt`):

- **The Bomb** (*flashpoint the_bomb*): the NCR State has `nuclear_weapons_programme` and
  `nuke_stockpile >= 1`. Reward: +1 stockpile. If the Empire of the Legion wins the flashpoint first
  (its "The Bomb" mission: destroy or seize an enemy program, i.e. no `ncr_state` country has the
  programme, or it owns a nuclear-program province), the NCR's mission becomes the reaction
  "Rebuild the Program" (restart the programme, smaller reward).
- **Nuclear Ultimatum** (capstone of column 4) fires an event with three options:
  - **Strike**: repeats what the `launch_nuclear_warhead` covert action does (a mission cannot call a
    diplomatic action): stockpile −1, `nuclear_strike_cooldown`, then `fallout_nuclear_strike.1`
    targeting the Empire (the player picks
    the area through the existing domain picker), so the usual AE and the 50-year
    `nuked_province` apply. NCR State gets army tradition; every former NCR Faction member gets an
    opinion penalty toward it.
  - **Ultimatum**: no launch. If at war with the Empire, force a white peace; if not, a 20-year
    truce-like modifier on the Empire ("Under the Shadow of the Bomb": cannot raise Revanche-style
    tension, AI less aggressive). Costs the warhead (stockpile −1).
  - **Stand down**: keep the stockpile; small stability gain.
- AI weights: Strike only when the NCR State is losing a war against the Empire; otherwise
  Ultimatum.
- The Empire of the Legion gets a matching reaction mission "Caesar's Fear" if struck: retake the
  nuked area or rebuild it (the `nuked_province` modifier is not removed; the mission rewards
  development instead).

---

## 12. Cross-pack hooks (design)

Status: scripted (hook triggers, signal flags and offer events; §15). Many NCR/Legion missions involve factions whose own trees come in later packs.
Hooks let both sides be written now and connect cleanly later, without editing the NCR/Legion
trees again.

### 12.1 The hook contract (three parts)

**1. "Is X" triggers (inbound).** One scripted trigger per outside faction, in a new file
`common/scripted_triggers/Triggers - Mission Hooks.txt`, in country scope:

```
is_shi_power = {
    OR = {
        has_country_modifier = mission_role_shi_empire   # added by the Shi pack later
        tag = SHI
        tag = X02
    }
}
```

NCR/Legion missions only ever ask `any_country = { is_shi_power = yes ... }` or
`NOT = { any_country = { is_shi_power = yes } }`. They never name SHI/X02 directly. Today the
trigger falls back to tags; when the Shi pack is built it adds its role modifiers to this one
trigger, and every NCR/Legion mission picks them up.

**2. Signals (outbound).** When an NCR/Legion mission does something an outside faction should react
to, it sets a global flag `hook_<faction>_<what>` (e.g. `hook_shi_sf_taken_by_ncr`). The outside
pack's tree reads these later. The flags cost nothing if no tree reads them yet.

**3. Offers (two-way).** Where a mission asks another faction for something (an alliance, a deal), it
fires an **offer event** in a new namespace `fallout_mission_hooks` to that faction's country.
The options set `hook_<faction>_<offer>_accepted` or `_refused`. The asking mission's trigger waits
for the flag (with a time limit, after which refusal is assumed). AI weights in the offer event read
the faction's role (e.g. a Purist Enclave always refuses). Human players get a real choice.

### 12.2 Hooks by faction

| Faction | `is_*` trigger (fallback today) | Used by | Signals out | Offers | What that pack's tree should do later |
|---|---|---|---|---|---|
| **Great Khans** | `is_great_khans` (GRK) | T1 Bitter Springs / Khan Alliance; T2 Reconcile, Turn the Khans Again, Reward the Khans, Call the Khans | `hook_khans_massacred`, `hook_khans_ncr_treaty`, `hook_khans_legion_allies` (mirror the Tree 1 flags) | **Call the Khans** (Republic in Peril) | Branch on the three Bitter Springs outcomes: revenge, NCR partner, Legion riders. "Go North" path to Oregon |
| **Mr. House / New Vegas** | `is_new_vegas_power` (NVG) | T1 House Question / Assault on New Vegas; Cold Front House Card | `hook_vegas_ncr_deal`, `hook_vegas_sacked_by_legion` | **A Deal with House** (NCR T1, optional in place of conquest) | Independence path: play NCR and Legion against each other, Securitron army, Lucky 38 launch |
| **Mojave towns** | `is_mojave_town` (PRI, GDS, NOV) | T1 Mojave Towns flashpoint; Cold Front Arm the Towns | `hook_towns_ncr_protected`, `hook_towns_legion_tribute` | Protection request (towns ask NCR when Legion tension reaches tier 2) | Shared regional column: choose a protector, or stay neutral |
| **Brotherhood of Steel** | `is_brotherhood_power` (BOS, MCT, X05; later Isolationist/Outreach roles) | T1 Brotherhood Question, Heavy Troopers; T2 Brotherhood Accord, Deal with the Brotherhood; T3 Submits, Lost Hills, Brotherhood Pact | `hook_bos_ncr_war`, `hook_bos_ncr_pact`, `hook_bos_lost_hills_taken` | **Brotherhood Pact** (NCR State), **Non-Aggression** (Mars Triumphant) | Isolationist BoS refuses all offers and hoards; Outreach BoS can accept the NCR pact. Lost Hills fall triggers an exile branch |
| **Enclave** | `is_enclave_power` (ENC, X04, NAV). **Real roles exist already:** `mission_purist_ideology`, `mission_reformist_ideology` | T3 Navarro and the Enclave Remnant, The Enclave Question, A Deal with the Enclave | `hook_enclave_ncr_deal`, `hook_enclave_navarro_taken` | **A Deal with the Enclave** (NCR State): Reformist AI accepts, Purist always refuses | Enclave refit (pack 9): Reformist path reacts to the NCR deal; Purist path treats NCR State and the Empire of the Legion as targets |
| **Shi** | `is_shi_power` (SHI, X02) | T3 San Francisco (New California Empire, Empire of the Legion) | `hook_shi_sf_taken_by_ncr`, `hook_shi_sf_taken_by_legion` | **Accept Protection** (NCE offers subject status before war) | Shi tree: resist or accept the western empire; oil rig / Enclave links |
| **Zion tribes** | `is_zion_tribe` (DED, SOR, WLS, X06, X09) | T1 White Legs Tribute; T2 White Legs Unleashed; T3 White Legs and Dead Horses | `hook_zion_white_legs_legion_tribute`, `hook_zion_legion_war` | **Tribute of the White Legs** (Legion asks WLS) | Zion pack: White Legs court the Legion; Dead Horses and Sorrows defend Zion against it |
| **Arizona tribes** | `is_arizona_tribe` (BKF, TWH, FRE, HAN, KAI, RID, SUN, ...) | T1 Absorb the Tribes; T2 Free the Tribes / Reclaim the Tribes; T3 Re-forge the Tribes | `hook_tribes_freed_by_ncr`, `hook_tribes_reclaimed` | **Join the Republic** (NCR offers faction membership when freeing) | Arizona pack: resist or submit column, rebellion against the Legion when it is losing |
| **Northern California** | `is_free_city` (VAU, NRN, RED, TUB) | T3 The North (Empire of the Legion), The Free Cities (NCR State) | `hook_north_legion_invasion` | **Free Cities Alliance** (NCR State) | NorCal pack: Vault City citizenship and New Reno families decide whom to back |
| **Mexico** | `is_mexico_power` (MEX, X07) | T3 South to Mexico (Legion Reborn) | `hook_mexico_legion_invasion` | none | Later pack |
| **Raider proxies** | `is_mojave_raider` (FIE, POW) | Cold Front Arm the Fiends / Powder Gangers | `hook_raiders_armed_by_legion` | **Take the Legion's Coin** (to FIE/POW) | Mojave pack raider column: take the coin or not |

The Desert Rangers (DRG) and Boomers (BOO) only appear in Tree 1, and their trees are in the Mojave
pack. They get `is_desert_rangers` / `is_boomers` triggers and Tree 1's existing flashpoint flags as
signals.

### 12.3 Rules for packs built later

- **Never edit the NCR/Legion trees to connect a new pack.** Add role modifiers to the `is_*`
  trigger, read the `hook_*` flags, and answer the offer events.
- **Each outside tree should have at least one mission that reacts** to the hooks that concern it
  (the table's last column), so the link works in both directions.
- **Offer events belong to the asking pack**, but their AI weights read the answering faction's
  roles, so the answering pack only needs to set its roles correctly.

### 12.4 Changes to Tree 1 (already scripted)

Tree 1 names GRK, NVG, DRG, BOO, MCT, BOS, WLS, PRI/GDS/NOV and the four Arizona tribes directly.
When the hooks file exists, switch those checks to the `is_*` triggers (same behaviour with today's
fallbacks), and add the `hook_*` signal flags next to the existing `flashpoint_*` / `mojave_*`
flags. This is a small mechanical edit and can be done together with the Tree 2 scripting.

---

## 13. Tree 2 implementation status

Files:
- Missions: `missions/Missions - NCR - Bear Ascendant.txt` (24), `Missions - Caesar's Legion - Legion
  in Retreat.txt` (19), `Missions - Caesar's Legion - Mars Triumphant.txt` (22), `Missions - NCR -
  Republic in Peril.txt` (19), `Missions - Mojave - Cold Front.txt` (12 per side). Series are keyed to
  the outcome modifier and `NOT = { has_mojave_follow_on = yes }`, never to a tag.
- Hooks: `common/scripted_triggers/Triggers - Mission Hooks.txt` (all §12 `is_*` triggers, plus
  `is_mojave_ncr`, `is_mojave_legion`, `is_mojave_winner`, `is_mojave_loser`, `has_mojave_outcome`,
  `has_mojave_follow_on`). Tree 1 now uses them instead of GRK/NVG/DRG/BOO/WLS/MCT/BOS tags, and
  sets the `hook_*` signal flags.
- Effects (`Effect - Missions.txt`): `raise_revanche`, `notify_revanche`, `start_cold_front`;
  `decide_hoover_dam` now finds both sides by role.
- Events (`events/Mission - Mojave.txt`): `.10` gains the 2310 Cold Front branch; `.20/.21` swap and
  remove the Cold Front modifiers; `.22` Cold Front; `.31-.34` Revanche; `.40-.45` choice events
  (Brahmin Barons, Purge the Failures, Abandon the West?, Caesar's Health, Congress in Uproar, War
  Weariness).
- Modifiers and loc appended to the existing NCR / Caesar's Legion / Mojave files.

Differences from §10:
- **Retake the Dam** is the last mission of the loser's front column (CAE T4, NCR T3), not T1, because
  it needs a war that Revanche only provides later. Revanche is raised by: CAE Hold the River, Fortify
  Flagstaff, Guerrilla Raids, Sabotage the Dam; NCR Hold the Mojave Outpost, Conscription, Ranger
  Guerrillas, Heavy Troopers Return.
- **CAE The Last Stand** (retake Flagstaff) is folded into Fortify Flagstaff's reaction branch; the
  new Last Stand is an army-readiness mission.
- **NCR "Hold What We Won"** is folded into Garrison the Frontier: if the Legion retook the Dam, the
  mission also needs Hoover Dam. The NCR's own Retake the Dam (Republic in Peril) has no winner
  reaction yet.
- **NCR col 5 T4** is "A Western Alliance" (6 faction members); the Great Western Peace itself comes
  from the Dove capstone.
- **Hawk capstone** adds the `mission_role_new_california_empire` role and swaps; forming X03 is left
  to Tree 3's first mission. **Mars Triumphant's capstone** forms X01 itself (same provinces as the
  decision; skipped if X01 exists).
- The four role capstones now call `add_mojave_role` (§14), which swaps into the Tree 3 trees. Dove,
  Rally the Republic and New Rome end their trees by design.
- **Cold Front** has 12 missions per side, as the §10.6 table lists (not 18).
- **Offer events** were scripted later (§15); at the time, missions that would
  ask use plain alliance/subject conditions.
- **Mojave Refugees** has no pop-influx effect; it adds manpower and production to the capital.
  **Rationing** is a plain mission, not a choice.

---

## 14. Tree 3 implementation status

Files:
- Missions: `missions/Missions - NCR - New California Empire.txt` (21), `Missions - Caesar's Legion -
  Legion Reborn.txt` (18), `Missions - Caesar's Legion - Empire of the Legion.txt` (21), `Missions -
  NCR - NCR State.txt` (18). Each is keyed to its role modifier; Legion Reborn also excludes
  `mission_role_empire_of_the_legion`, so it gives way when the Old Ways capstone forms the Empire.
- Effects: `add_mojave_role = { ROLE }` adds the role, clears the role-based assassination flags and
  swaps missions. The four Tree 2 role capstones use it too.
- Triggers: `mojave_role_exists = { ROLE }` in `Triggers - Mission Hooks.txt`.
- Assassination (`events/System - Assassination.txt`): besides the Tree 1 tag flags, sets
  `mojave_legion_killed_ncr_ruler` / `mojave_ncr_killed_legion_ruler` by side (Legion Reborn's Kill
  the Emperor uses the first).
- Events (`events/Mission - Mojave.txt`): `.51` Reform the Legion, `.52` The Imperial Capital, `.53` The
  Great Slave Revolt, `.54` Nuclear Ultimatum, `.55` A Deal with the Enclave, `.56` The Question of
  Elections.
- Modifiers and loc appended to the NCR / Caesar's Legion / Mojave files.

Differences from §11:
- **Crown the Emperor** (first NCE mission) forms X03 itself, and switches to a monarchy with
  `autocracy_reform` if the country is not one yet, so the court missions can use legitimacy.
- **The Legion Reborn (Old Ways)** needs the four Empire provinces in its trigger instead of falling
  back to the Reformed ending when they are missing; the player can wait for them.
- **NCE Third Battle**: completes by holding the Dam after a war with the Legion (a truce) or when no
  `legion_reborn` role exists. Legion Reborn's Third Battle completes by owning the Dam. Whoever
  finishes first wins the flashpoint; the other side's version still works with a harder goal.
- **The Legion's End / The Last Republicans**: no country on the rival side has 10 or more cities
  (roles never go away, so "no role exists" could never complete).
- **Empire of the Legion's The Bomb** branches three ways: struck by the NCR State (`mojave_ncr_nuked_legion`
  from `.54`, the "Caesar's Fear" reaction: rebuild the capital), the NCR State won the flashpoint
  (start our own program), or deny the bomb.
- **Nuclear Ultimatum**, Strike: same steps as the covert action, targeting a random Legion-side
  country through `event_target:target_country`. Former NCR Faction members get `opinion_betrayal`.
  Ultimatum: white peace if at war, and `mission_cae_shadow_of_the_bomb` (20 years) on the Legion side.
- **Republican rebels / Rangers Behind the Lines** use `particularist_rebels` (the mod has no
  republican rebel type).
- **Offer events** were scripted afterwards (§15); A Deal with the Enclave is now an offer to the Enclave.

---

## 15. Offer events implementation status

File: `events/Mission - Hooks.txt` (namespace `fallout_mission_hooks`), loc in
`localisation/missions/fallout_mission_hooks_l_english.yml`.

**How it works.** A mission sends the offer with `country_event` from the asker's scope, so the
answering country sees the asker as `FROM`. Accept/refuse sets the global flag
`hook_<offer>_accepted` / `hook_<offer>_refused`, runs the offer's effect, and sends the asker a reply
(`.90` accepted, `.91` refused). The offer is sent by the mission **before** the asking one, so the
answer is in by the time the asking mission is reached. Acceptance produces the asking mission's goal
(an alliance, a subject, faction membership) or is accepted by its trigger directly; a refusal leaves
the normal goal, so no tree is ever blocked. No time limit is needed: AI answers at once, and humans
get the usual event timeout.

| Id | Offer | Sent by | Asked of | Accept | Refuse | Asking mission |
|---|---|---|---|---|---|---|
| .1 | `khans_call` | NCR_alliance_of_necessity | `is_great_khans` | alliance + NCR Faction | - | NCR_call_the_khans |
| .2 | `bos_pact` | NCR_the_generals_council | `is_brotherhood_power` | alliance | - | NCR_the_brotherhood_pact |
| .3 | `bos_nonaggression` | CAE_white_legs_unleashed | `is_brotherhood_power` | truce | - | CAE_deal_with_the_brotherhood (flag) |
| .4 | `enclave_deal` | NCR_the_brotherhood_pact | `is_enclave_power` | flag | flag | NCR_deal_with_the_enclave (waits for either answer; reward depends on it) |
| .5 | `shi_protection` | NCR_crown_the_emperor, CAE_hub_and_boneyard | `is_shi_power` | becomes asker's vassal | asker gets a 10-year `cb_vassalize_mission` | NCR_san_francisco, CAE_eotl_san_francisco |
| .6 | `white_legs_tribute` | CAE_break_the_rangers (Tree 1) | `is_white_legs` | becomes tributary | asker gets the CB | CAE_white_legs_tribute |
| .7 | `free_cities` | NCR_deal_with_the_enclave | `is_free_city` | alliance | - | NCR_the_free_cities |
| .8 | `tribes_join` | NCR_free_the_tribes (in its effect) | `is_arizona_tribe` | NCR Faction | - | (gift, no asking mission) |
| .9 | `raiders_coin` | CAE_cf_arm_the_raiders (in its effect) | `is_mojave_raider` | raider gets 100 treasury; NCR side gets the raider malus | - | (gift; if no raider nation exists, the malus applies directly) |

AI weights read roles where they exist: Purist Enclave always refuses `.4` and Reformist is twice as
likely to accept; Khans refuse `.1` after the Bitter Springs massacre or when allied to the Legion;
nobody accepts while at war with the asker.

Not scripted (they would change Tree 1 behaviour): **A Deal with House** (NCR asks New Vegas) and the
Mojave towns' **protection request** to the NCR. Event `fallout_mission_mojave.55` was removed: the
Enclave deal is now this offer.
