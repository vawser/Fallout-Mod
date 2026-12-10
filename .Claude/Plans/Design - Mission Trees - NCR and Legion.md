# Design: NCR and Caesar's Legion mission trees (the Mojave War pack)

Status: design draft, nothing implemented. First pack of the "unique tree for every nation" plan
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
| Hoover Dam (267) | `NCR_hold_the_dam` | `CAE_take_the_dam` | Big production/trade modifier; unlocks the outcome act | War exhaustion, `mojave_tension` +25 |
| Bitter Springs (1209) / Great Khans | `NCR_bitter_springs` | `CAE_khan_alliance` | GRK joins faction or becomes subject/ally | Khans hostile to them |
| Desert Rangers (DRG) | `NCR_ranger_merger` | `CAE_break_the_rangers` | Rangers elite modifier / or terror and manpower | |
| Mojave towns (PRI, GDS, NOV) | `NCR_protect_the_towns` | `CAE_tribute_of_fear` | Towns join faction or become tributaries | |
| New Vegas (NVG) | `NCR_house_question` | `CAE_assault_on_new_vegas` | Strip income, Securitrons (robot pops) | |

**Decided: swap to reaction.** When one side wins a flashpoint, the other side's mission turns into a
reaction mission with its own goal and reward (e.g. NCR wins Bitter Springs → CAE's mission becomes
"avenge the Khans"; CAE takes the Dam → NCR's becomes "retake the Dam").

*Engine constraint:* EU4 has no per-mission `potential` (none of the vanilla mission files use one), and
two missions cannot share a column/position. So the swap is done **inside one mission**: each
flashpoint mission has a neutral title (e.g. "The Bitter Springs Question") and its `trigger`
and `effect` branch on the flashpoint flag:

```
trigger = {
    if = { limit = { has_global_flag = flashpoint_bitter_springs_NCR }
        custom_trigger_tooltip = { tooltip = CAE_avenge_the_khans_tt  ... }   # reaction goal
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
A 0–100 variable `mojave_tension` stored on **province 267 (Hoover Dam)**, so it exists whoever owns
what. Missions on both sides raise it (forts on the river, Nipton, raids, spy networks). Helper effect
`change_mojave_tension = { AMOUNT = n }` in `Effect - Missions.txt`, which also fires the threshold
events once:

| Tension | Event (namespace `fallout_mission_mojave`) |
|---|---|
| 25 | Border skirmishes: both sides get a small army tradition / war exhaustion trade-off |
| 50 | Both get a temporary CB on each other; neutral Mojave towns must lean one way |
| 75 | AI: both become more aggressive; NVG asks one of them for an alliance |
| 100 | **The First Battle of Hoover Dam**: if not already at war, CAE declares on the Dam's owner (or on NCR). Sets `mojave_campaign_started` |

This makes the war come from the missions both players take, and gives a human player as either side
a visible clock.

### 2.4 Mirror pairs
Missions in the same column position in both trees pursue the same goal in opposite ways, so the two
trees read side by side (e.g. column 3 of both is "the Mojave front"; NCR's Ranger merger sits where
the Legion's Ranger destruction sits).

### 2.5 Third parties
GRK, DRG, NVG, BOO, MCT and the towns are targets in both trees. Their own trees (Mojave pack, built
next) will react to the same flags, e.g. GRK's tree branches on `flashpoint_bitter_springs_NCR`
(Bitter Springs massacre → revenge) vs `_CAE` (Legion ally).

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
1. `NCR_fortify_mojave_outpost` (266): fort. Tension +10.
2. `NCR_protect_the_towns` *(flashpoint)*: PRI, GDS, NOV in the NCR Faction, subjects or owned.
3. `NCR_camp_searchlight`: take or neutralise Legion positions at Searchlight (119) / Nelson (255).
   Tension +10.
4. `NCR_bitter_springs` *(flashpoint)*: deal with the Khans. Choice in event: **massacre** (lore;
   Khans hostile, later revenge) or **treaty** (Khans join faction).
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
1. `CAE_fortification_hill` (258): fort. Tension +10.
2. `CAE_nipton_lottery`: own 1131 and choose to make an example of it. Tension +15. Opens
   `NCR_nipton_outrage`; Mojave towns' opinion of CAE drops.
3. `CAE_tribute_of_fear` *(flashpoint)*: PRI, GDS, NOV subjects/tributaries or owned.
4. `CAE_oust_the_scum` (draft): `palo_verde_area`, `bloomfield_area`, `goffs_area`.
5. `CAE_reinforcement_in_the_mojave` (draft): 10 fortified/military-camp provinces in `nevada_region`.
6. `CAE_assault_on_new_vegas` (draft) *(flashpoint)*: war with NVG / own `new_vegas_area`.
7. `CAE_take_the_dam` *(main flashpoint, swap trigger)*: own 267 and win the war against NCR. Swaps
   to the outcome tree. Replaces the draft's `CAE_exploit_hoover_dam`, whose reward moves into the
   Mars Triumphant tree.

**Column 4 — Frumentarii**
1. `CAE_frumentarii_network`: spy network on NCR. Tension +10. Opens `NCR_hunt_the_frumentarii`.
2. `CAE_raid_the_long_15`: caravan sabotage against NCR (needs a raid effect; see §7). Gives NCR the
   supply-crisis modifier.
3. `CAE_infiltrate_freeside`: spy network on NVG. Reward: reveals NVG, cheaper war on NVG.
4. `CAE_assassinate_the_president`: assassination on NCR. Fires NCR's Democracy in Crisis early.
5. `CAE_sow_dissent`: support rebels in NCR's Mojave provinces. Tension +10. (`CAE_hold_the_river`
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
3. **Where Mojave Tension lives**: province 267 variable (recommended) vs global flags tiers.
4. **Bitter Springs**: player choice (recommended) vs always the massacre (lore).
5. **Icons**: reuse existing mission icons for now vs make a new Mojave set first.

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
- Library additions: `change_mojave_tension`, `set_flashpoint_winner = { NAME TAG }`,
  `has_flashpoint = { NAME }`, plus "area held by me or subject" triggers to shorten the draft's
  repeated area checks.
- Gaps to check before writing: is there an effect to sabotage another country's caravans
  (for `CAE_raid_the_long_15`)? Can the Assassination system target a specific tag from a mission?
  Who owns Red Rock Canyon in lore vs map (JAC at start)?
- AI: both trees are `ai = yes`. Give the Dam missions high `ai_weight` so the AI actually fights for
  it; tension at 100 forces the war if the AI hasn't started it.
- Validate with PdxValidator after each file; test with `event fallout_mission_mojave.N` and
  `complete_mission` console checks (handed to the user, not run by us).
