# Design: Zion pack mission trees (Zion Canyon and Utah)

Status: **scripted (2026-12-11): all 8 trees (§10–§11). Not tested in game.** Pack 4 of the roadmap ([Brainstorm - Mission Trees.md](Brainstorm - Mission Trees.md) §3.2),
built after the Arizona pack ([Design - Mission Trees - Arizona Pack.md](Design - Mission Trees - Arizona Pack.md)).
Tags and sizes come from [Coverage - Mission Trees.md](Coverage - Mission Trees.md). Decisions are in §9.

---

## 1. Scope

| Tag | Name | Capital | Provinces | Kind | Size class | Proposed class | Missions |
|---|---|---|---|---|---|---|---|
| DED | Dead Horses | 1214 Zion Canyon | 6 | tribe (Joshua Graham) | 3 | **2** (story, §9 Q1) | 14 |
| WLS | White Legs | 111 Alamo | 4 | tribe (Legion allies) | 3 | **2** (story, §9 Q1) | 13 |
| SOR | Sorrows | 1254 Parump | 3 | tribe | 3 | 3 | 10 |
| BRK | Bear Kin | 58 Bitter Creek | 8 | tribe | 2 | 2 | 13 |
| EHT | 80s | 102 Charleston | 8 | raiders | 2 | 2 | 13 |
| CLI | Caliente | 560 Caliente | 7 | commune | 2 | 2 | 13 |
| BKA | Black Arrow | 330 Glenwood Springs | 5 | tribe | 3 | 3 | 10 |
| RPC | Ripclaw | 52 Eureka | 4 | raiders | 3 | 3 | 10 |
| | | | | | | **8 trees** | **~96** |

Class 3 trees are 3 columns, 4 tiers. Class 2 trees are 4 columns, 5 tiers.

Starting facts that shape the trees:
- **The Honest Hearts story is already in events** (`events/Flavour - Zion.txt`):
  - `zion.1` *The Burnt Man*: Joshua Graham (`joshua_zion` ruler modifier) leads the Dead Horses; `zion.2` if he dies.
  - `zion.3` *A Fork in the Road*: Graham chooses war, or peace (`non_combat_ded`).
  - `zion.8`–`.13` *Render Unto Caesar*: the White Legs send an envoy to the Legion for help hunting Graham.
  - `zion.14` *Venerating Caesar*; `zion.15` *A Unified Zion* (whoever of DED/WLS/SOR owns 1254, 1214, 1425 and 111);
    `zion.16` *Zion Abandoned* (Sorrows); `zion.17`/`.18` the peaceful Dead Horses' fisheries.
- **Zion Canyon (1214) is the Dead Horses' capital**; the Sorrows own Parump (1254) and The Aerie (1425); the White
  Legs own Alamo (111), Coyote Springs, Springdale and Richfield.
- **New Canaan (Salt Lake, 1252) is uncolonised and Mormon.** The decision `form_new_canann` lets DED, SOR or a
  Mormon nation that holds 1252 form **New Canaan (X06)**. **Zion Confederacy (X09)** exists as a tag but nothing forms it.
- `is_zion_tribe` is DED, SOR, WLS, X06, X09. `is_white_legs` is WLS.
- **The Legion's trees reach in:** `CAE_white_legs_tribute` sends offer `.6` (*Tribute of the White Legs*,
  `hook_zion_white_legs_legion_tribute`); *Mars Triumphant* sets `hook_zion_white_legs_unleashed`; *Legion Reborn*
  sets `hook_zion_legion_war`. `legion_flavour.5` gives the Legion claims on DED, SOR and WLS.
- **The Khans reach in:** `GRK_utah_tribes` wants 2 Utah nations that are **not** Zion tribes as allies or subjects
  (so BRK, EHT, CLI, BKA, RPC). The Khans live in Utah themselves (Frogwhip and nine provinces).
- Religions: everyone is `survivalist` except BRK (animism) and BKA (fetishism). EHT and RPC allow slavery.
- Notable provinces: Hill Air Force Base (60, EHT), Dugway (104, RPC), Provo (341, RPC), Path of Hate (1432, CLI),
  Dead Horse Point (1406, DED), Zion Passage (414, DED).

---

## 2. How the pack connects

### 2.1 Inbound (read only flags, `is_*` triggers and events, never mission ids)
| Signal | Read by |
|---|---|
| `joshua_zion` ruler modifier, `non_combat_ded`, `burnt_man_lives` | DED column 1 (Graham's war or peace) |
| offer `.6` accepted / `hook_zion_white_legs_legion_tribute` | WLS column 1 |
| `hook_zion_white_legs_unleashed` | WLS *Unleashed*; DED and SOR defence missions get easier goals |
| `hook_zion_legion_war` | DED/SOR/WLS: the Legion comes for Zion |
| `GRK_utah_tribes`, `hook_khans_went_north` | a few northern Utah missions mention the Khans (no shared column, §9 Q4) |
| `form_new_canann` taken (X06 exists) | DED/SOR New Canaan missions |

### 2.2 Outbound
- New flashpoint **`zion_canyon`** (1214): DED holds it, or WLS takes it.
- `hook_zion_new_canaan`: New Canaan resettled (1252 colonised by a Zion tribe or X06 formed).
- `hook_zion_unified`: Zion unified (the `zion.15` provinces under one Zion tribe or X09).
- `hook_zion_confederacy`: the Zion Confederacy (X09) formed by a Zion trio capstone (§3.4).

### 2.3 New offers (`fallout_mission_hooks`, next free ids)
| Id | Name | Sent by | To | Accept | Refuse |
|---|---|---|---|---|---|
| .18 | *The Burned Man's Call* | DED (war path) | SOR | alliance against the White Legs | -opinion; SOR gets a peace bonus |
| .19 | *Shelter in Zion* | SOR or DED (peace path) | DED or SOR | alliance and a shared defence modifier | nothing |

### 2.4 Events (namespace `fallout_mission_zion_pack`, file `events/Mission - Zion Pack.txt`)
- `.1`–`.9`: Zion trio (DED, WLS, SOR).
- `.10`–`.19`: northern Utah story events (BRK, EHT, CLI, BKA, RPC).
- `.20`–`.39`: other per-nation events.

---

## 3. The Zion trio

### 3.1 Dead Horses (DED): The Burned Man (4 columns, 14 missions)
- **Col 1, The Burned Man** (branches on Graham):
  *The Burned Man Comes* (Graham leads: `joshua_zion`, or 10 army tradition if he is gone) →
  *A Fork in the Road* (fires `zion.3` if it has not fired; its choice sets war or peace) →
  war: *Smite the White Legs* (25% war score against WLS, sends `.18` to SOR) / peace: *Spears into Pruning Knives* (reacts to `zion.17`) →
  end: *Zion Defended* (war: WLS gone or our subject; peace: no enemy owns a Zion Canyon province for 10 years).
- **Col 2, Zion Canyon**: *Hold Zion Canyon* (1214 fort) → *Dead Horse Point* (1406) → *Zion Passage* (414) → flashpoint `zion_canyon DED` → *A Unified Zion* (§3.4).
- **Col 3, The Virgin River**: *Fish of the Virgin* (reacts to `zion.18`, or 2 provinces with fish/food) → *Big Water* (126) → *Garden of Zion* (development).
- **Col 4, New Canaan**: *Scouts to Salt Lake* (border 1252 or own it) → *New Canaan Rises* (own 1252; `hook_zion_new_canaan`) → *Faith Restored* (end; X06 formed by the decision, or Mormon province in 1252 developed).

### 3.2 White Legs (WLS): Render Unto Caesar (4 columns, 13 missions)
- **Col 1, Render Unto Caesar** (branches on the Legion's answer):
  *The Envoy* (reacts to the `zion.8`–`.13` chain or answers offer `.6`) → *Caesar's Favour* (Legion opinion 100, or Legion subject/ally) →
  *White Legs Unleashed* (reads `hook_zion_white_legs_unleashed`; else Legion alliance) → end: *Hammer of the Legion* (permanent; or *No Master but War* if the Legion refused: CB on DED/SOR).
- **Col 2, Hunt the Burned Man**: *Into the Canyon* (an army in 1214's area) → *Take Zion Canyon* (own 1214 → flashpoint `zion_canyon WLS`) → *Burn the Dead Horses* (DED gone or subject) → *A Unified Zion* (§3.4).
- **Col 3, Warpaint and Braids**: *Tommy Guns* (weapons schematic roll, a Legion gift) → *Wolf Braids* (morale) → *The White Legs' Way* (shock).
- **Col 4, Beyond Zion**: *Richfield* (340 dev 6) → *Raid the North* (war against a northern Utah nation or the Khans) → *A New Hunting Ground* (5 more provinces).

### 3.3 Sorrows (SOR): The Father's Gift (3 columns, 10 missions)
- **Col 1, The Father's Gift**: *The Gift of Zion* (stability 1) → *Stay or Flee* (reacts to `zion.16`: stay → defence; flee → move to The Aerie) → *Shelter in Zion* (sends `.19`) → end: *Sorrows No More* (permanent; alliance with DED or 5 years at peace).
- **Col 2, The Aerie**: *The Aerie* (1425 dev 6) → *Crystal Springs* (113) → *Hidden Valleys* (defensiveness, hostile attrition) → *A Unified Zion* (§3.4).
- **Col 3, Gods and Spirits**: *The Father in the Caves* (event) → *Totems of the Sorrows* → *Faith of the Sorrows* (stability, tolerance).

### 3.4 Tag changes: New Canaan and the Zion Confederacy (decided, §9 Q2–Q3)
Forming either nation changes the tag, which would drop a tag-keyed tree. So each trio tree's potential is
`OR = { tag = DED has_country_modifier = mission_role_dead_horses }` (and `mission_role_white_legs`,
`mission_role_sorrows`), and the role is added just before the tag changes:
- **New Canaan (X06)**: the existing decision `form_new_canann` adds `mission_role_dead_horses` or
  `mission_role_sorrows` before `change_tag = X06` (only DED and SOR have a tree that can form it). The tree's
  New Canaan missions (DED column 4) then finish the story under the new name.
- **Zion Confederacy (X09)**: a new capstone mission **A Unified Zion** at the end of DED column 2, WLS column 2
  and SOR column 2 (the land columns). Trigger: the four `zion.15` provinces (1254, 1214, 1425, 111) owned, not
  at war, and X09 does not exist. Effect: add the role, `change_tag = X09`, `apply_tag_switch_effect`,
  `set_government_rank = 2`, `set_global_flag = hook_zion_confederacy`, a permanent `mission_zion_confederacy`.
  Only one nation can take it. Existing event `zion.15` still fires on its own.
- `has_unique_mission_tree` gets the three role atoms. The coverage tool's `roleOwners` gets
  `mission_role_dead_horses` → DED, `mission_role_white_legs` → WLS, `mission_role_sorrows` → SOR.
- Missions are not tag-keyed in the save, so progress carries over the tag change. **In-game check needed.**

---

## 4. Northern Utah: five separate stories (decided, §9 Q4)

No shared column: each nation's column 1 is its own story. A few missions mention the Great Khans
(raids into Khan land, or an alliance that counts for `GRK_utah_tribes`), but nothing branches on them.
Class 2 trees are 4 columns, 5 tiers deep on column 1; Class 3 trees are 3 columns.

### 4.1 Bear Kin (BRK, Class 2, animism): The Great Bear
- **Col 1, The Great Bear** (story): *The Bear Dreams* (event: the shamans dream of the Great Bear; choose the
  hunter's path or the guardian's path, `brk_hunter` / `brk_guardian`) → *Bear Kin Totems* (stability 1) →
  *Trial of the Bear* (hunter: win a war; guardian: no enemy holds a core for 5 years) → *Children of the Bear*
  (permanent, path-dependent modifier).
- **Col 2, Bitter Creek**: *Bitter Creek* (58 dev 8) → *Cache Valley* (59) → *The Northern Valleys* (all six
  Bear Kin highland provinces 1355–1372 dev 5).
- **Col 3, Hunters of the North**: *Yao Guai Hunt* (army tradition 15) → *Pelts for Trade* (trade income)
  → *Bear Kin Furs* (trade goods size, permanent).
- **Col 4, The Cold Mountains**: *Winter Camps* (2 forts) → *Mountain Raiders* (raid a Khan or 80s province:
  war with GRK or EHT) → *Lords of the North* (10 provinces).

### 4.2 80s (EHT, Class 2 raiders): The Old Base
- **Col 1, The Old Base** (story): *Hill Air Force Base* (own 60) → *Hangar Salvage* (event: rolls a
  schematic, power armor or minigun) → *The Flyboys* (event: an old aircraft found, a choice of raiding bonus
  or a trade bonus) → *The 80s' Arsenal* (fire damage, permanent).
- **Col 2, Salt Flats Raiders**: *Wendover* (107 dev 6) → *Raid the Settlers* (war with CLI or another
  settled nation) → *Kings of the Salt Flats* (8 provinces with no unrest).
- **Col 3, Slaves and Caps**: *Slave Pens* (slavery allowed, 102 dev 8) → *Charleston Market* (trade income)
  → *The 80s' Rule* (permanent).
- **Col 4, Lights of Wendover**: *The Old Casinos* (107 building) → *Wendover Strip* (a marketplace) →
  *Gamblers' Haven* (trade efficiency, permanent).

### 4.3 Caliente (CLI, Class 2 commune): A Sheriff for Caliente
- **Col 1, A Sheriff for Caliente** (story, follows `caliente.1` *Surrounded without a Sheriff*): *Wanted:
  a Sheriff* (event: hire a drifter, elect a local or call on the NCR, sets the sheriff kind) → *The New
  Sheriff* (unrest) → *Run the Raiders Out* (war won against EHT or RPC, or neither exists) → *Law in
  Caliente* (permanent).
- **Col 2, The Commune**: *Shared Fields* (560 dev 8) → *Nephi* (342 and 1099 dev 6) → *Commune of Utah*
  (government reform progress).
- **Col 3, The Path of Hate**: *Path of Hate* (1432 fort) → *Jericho* (1100) → *Safe Roads* (trade, permanent).
- **Col 4, Neighbours**: *Envoys North* (an alliance; the Khans count, which helps `GRK_utah_tribes`) →
  *Shared Watch* (2 allies) → *Caliente Stands* (permanent).

### 4.4 Black Arrow (BKA, Class 3, fetishism): The Black Arrow
- **Col 1, The Black Arrow** (story): *The Fletchers* (event: poison or fire arrows, a choice) →
  *Arrow Storm* (army tradition 20) → *Black Arrow Hunters* (permanent, choice-dependent).
- **Col 2, Glenwood Springs**: *Hot Springs* (330 dev 8) → *Duchesne* (343) → *Healing Waters* (permanent).
- **Col 3, The Western Slope**: *Delta* (51 fort) → *Railfel* (1499) → *The Western Slope* (defensiveness).

### 4.5 Ripclaw (RPC, Class 3 raiders): Dugway
- **Col 1, Dugway** (story): *Dugway Proving Ground* (own 104) → *What Lies in the Bunkers* (event: a
  schematic roll, or a gas-weapon modifier with an unrest cost) → *Ripclaw Arsenal* (permanent).
- **Col 2, Provo**: *Take Provo* (341 dev 8) → *Jiggs* (99) → *Lords of the Valley* (permanent).
- **Col 3, Ripclaw Slavers**: *Slave Raids* (war with a non-raider neighbour) → *Slave Markets* (trade income)
  → *Ripclaw Slavers* (permanent).

---

## 5. Rewards
Mission modifiers in `common/event_modifiers/Mission - Zion Pack.txt` (`mission_<tag>_*`, shared `mission_zion_*`).
Capstones permanent, others 20 years. Loc in `localisation/missions/fallout_mission_zion_pack_l_english.yml`.

## 6. Build order
1. Shared: `has_unique_mission_tree` entries (tags and the three roles), coverage `roleOwners`, offers `.18`–`.19`,
   flashpoint `zion_canyon`, the roles in `form_new_canann`, the event file.
2. DED, WLS, SOR (the Honest Hearts trio, most cross-links), including *A Unified Zion*.
3. BRK, EHT, CLI (Class 2), then BKA, RPC (Class 3).

---

## 9. Decisions (2026-12-11)
1. **Story classes**: Dead Horses and White Legs both get Class 2 (4-column) trees. *(Both Class 2, recommended.)*
2. **New Canaan (X06)**: the tribe's tree carries on under a role modifier. *(Keep tree via role, recommended.)*
3. **Zion Confederacy (X09)**: formed by a trio capstone mission, *A Unified Zion*. *(Mission forms it, recommended.)*
4. **Northern Utah**: fully separate stories, no shared Khans column. *(User's choice over the recommended
   Khans' shadow column.)*

---

## 10. Implementation status: shared work and the Zion trio (§6 steps 1–2)
Scripted 2026-12-11. Validator: 0 errors; full run at the 2 pre-existing warnings. Coverage: 29 tags with a tree,
04 Zion 3/8, generic fallback complete. Not tested in game.

| Nation | File | Missions | Notes |
|---|---|---|---|
| Dead Horses | `missions/Missions - Dead Horses.txt` | 15 | 4 columns; the fork is `zion.3` (Graham leads) or `fallout_mission_zion_pack.1` |
| White Legs | `missions/Missions - White Legs.txt` | 14 | 4 columns; the envoy fires the existing `zion.8` chain |
| Sorrows | `missions/Missions - Sorrows.txt` | 11 | 3 columns; event `fallout_mission_zion_pack.3` |

Shared work:
- `has_unique_mission_tree`: DED, WLS, SOR and the three role modifiers. Coverage `roleOwners` has the roles.
- `Triggers - Missions.txt`: `is_dead_horses_nation`, `is_sorrows_nation`, `wls_legion_answered`, `zion_can_unify`.
- `Effect - Missions.txt`: `zion_canyon_won = { TAG }` (flashpoint `zion_canyon`), `zion_form_confederacy = { ROLE }`.
- Offers `fallout_mission_hooks.18` *The Burned Man's Call* and `.19` *Shelter in Zion*.
- `form_new_canann` adds `mission_role_dead_horses` / `mission_role_sorrows` before `change_tag = X06`.
- Existing events now set path flags: `zion.3` option a `ded_war_path`; `zion.8` option b and `zion.13`
  `wls_legion_refused`; `zion.10`–`.12` `wls_legion_backed`.
- Events file `events/Mission - Zion Pack.txt`; modifiers `common/event_modifiers/Mission - Zion Pack.txt`;
  loc `localisation/missions/fallout_mission_zion_pack_l_english.yml`.

Changes from §3:
- *Tommy Guns* is a fire-damage modifier bought for 50 ducats: there is no tommy gun schematic.
- The White Legs' *Unleashed* gives a border-war CB on the Dead Horses and Sorrows (and their role holders).
- Tree potentials spell out `OR = { tag = X has_country_modifier = mission_role_x }` (the coverage tool reads tags
  only from potentials); the `is_*_nation` triggers are used inside missions.

---

## 11. Implementation status: northern Utah (§6 step 3)
Scripted 2026-12-11. Validator: 0 errors; full run at the 2 pre-existing warnings. Coverage: 34 tags with a tree,
04 Zion 8/8, generic fallback complete. Not tested in game.

| Nation | File | Missions | Events |
|---|---|---|---|
| Bear Kin | `missions/Missions - Bear Kin.txt` | 13 | `.10` The Bear Dreams (`brk_hunter` / `brk_guardian`) |
| 80s | `missions/Missions - 80s.txt` | 13 | `.11` The Flyboys; schematic roll (T-45, minigun, vertibird) in *Hangar Salvage* |
| Caliente | `missions/Missions - Caliente.txt` | 13 | `.12` Wanted: a Sheriff (drifter, local or NCR) |
| Black Arrow | `missions/Missions - Black Arrow.txt` | 10 | `.13` The Fletchers (`bka_poison` / `bka_fire`) |
| Ripclaw | `missions/Missions - Ripclaw.txt` | 10 | `.14` What Lies in the Bunkers (schematic roll: stealth boy, flamer, incinerator; or gas weapons) |

Changes from §4:
- 80s: column 2 starts at Halleck and Ibapah (*The Salt Flats*), since Wendover is column 4's province.
- Caliente: *Run the Raiders Out* needs every neighbouring raider nation to have a truce with Caliente or be its
  subject (there is no "won a war" trigger). *Commune of Utah* costs 100 admin power for 75 reform progress.
- Black Arrow: column 1 has a fourth mission, *Hunting Parties*, to match the other Class 3 trees.
- "Trade income" goals use `monthly_income` (5–10 ducats).
