# Design: Arizona pack mission trees (the Legion's tribes)

Status: **scripted (2026-12-11): all 10 trees (§10–§12). Not tested in game.** Pack 3 of the roadmap ([Brainstorm - Mission Trees.md](Brainstorm - Mission Trees.md) §3.2),
built after the Mojave pack ([Design - Mission Trees - Mojave Pack.md](Design - Mission Trees - Mojave Pack.md)).
Tags and sizes come from [Coverage - Mission Trees.md](Coverage - Mission Trees.md). Decisions are in §9.

**Decided (2026-12-11):**
- HID (Hidebarks) and MAL (Malpais), Legion vassals in New Mexico, are in this pack and in `is_arizona_tribe`
  (so the NCR and Legion tribe missions count them too). Coverage tool updated.
- Each tribe gets its **own** resist-or-submit column (§3 is the template they share), not one shared column.
- The Sons of Jupiter are **Legion enforcers only**: no succession claim and no Legion offer.
- Fredonia reaches a republic through **reform progress** and the existing `convert_to_republic_reform`, never a forced change.

---

## 1. Scope

| Tag | Name | Capital | Provinces | Region | Class | Missions |
|---|---|---|---|---|---|---|
| SUN | Sun Dogs | 1251 Buena Vista | 11 | Colorado | 2 | 15 |
| TWH | Twisted Hairs | 1443 Pecan | 10 | Arizona (Colorado River) | 2 | 15 |
| SOJ | Sons of Jupiter | 1491 The Circle | 9 | Arizona (north) | 2 | 15 |
| KAI | Kaibabs | 358 Las Cruces | 7 | New Mexico | 2 | 14 |
| RID | Ridgers | 335 Santa Fe | 7 | New Mexico | 2 | 14 |
| BKF | Blackfoot | 352 Tucson | 6 | Arizona (south) | 3 | 10 |
| HAN | Hangdogs | 492 Fort Apache | 6 | Arizona (east) | 3 | 10 |
| FRE | Fredonians | 129 Camp Verde | 5 | Arizona (centre) | 3 | 10 |
| HID | Hidebarks | 362 Silver City | 10 | New Mexico | 2 | 14 |
| MAL | Malpais | 882 Mescalero | 4 | New Mexico | 3 | 10 |
| | | | | | **10 trees** | **~132** |

Class 3 trees are 3 columns, 4 tiers deep at most. Class 2 trees are 4 columns, 5 tiers. No Tree 2s:
each tribe's big change (breaking free, or becoming part of the Legion) is the end of its tree.

Starting facts that shape the trees:
- **Every tribe starts as a `legionary_vassal` of CAE** (`history/diplomacy/Caesar's Legion.txt`), and so
  do HID and MAL. That subject type cannot be annexed, the Legion may attack it, it enforces the
  Legion's culture and religion, and its subjects may fight one another.
- **The Sons of Jupiter are not a tribe**: `tech_raider`, `autocracy_reform`, religion `cult_of_mars`,
  army tradition and professionalism at start. They are Legion zealots, and `is_arizona_tribe` leaves
  them out.
- `is_arizona_tribe` (`Triggers - Mission Hooks.txt`) is BKF, TWH, FRE, HAN, KAI, RID, SUN, HID, MAL (HID and MAL added 2026-12-11).
- **Legion Turmoil** (`events/System - Legion Turmoil.txt`) spawns pretender rebels for TWH, HAN, KAI
  and SUN when the Legion is shaken (Caesar's death, the Legion losing the Dam).
- **The Legion's tree hunts them.** `CAE_absorb_the_tribes` wants BKF, TWH, FRE and HAN gone;
  *Legion in Retreat* has *Crush the Pretenders* → *Reclaim the Tribes* (flashpoint `arizona_tribes`,
  `hook_tribes_reclaimed`); *Legion Reborn* re-forges tribal pops into legion pops.
- **The NCR's tree frees them.** *Bear Ascendant* `NCR_free_the_tribes` (flashpoint `arizona_tribes`,
  `hook_tribes_freed_by_ncr`) releases BKF/TWH/FRE/HAN from NCR land and sends offer `.8`
  (*Join the Republic*). Cold Front `NCR_cf_fund_the_tribes` puts `mission_cae_cf_tribal_unrest` on the Legion.
- **The Ridgers own Santa Fe (335)**, the last step of the NCR's *Across the Colorado* column.
  **The Sun Dogs own Colorado Springs (137)** on the road to Denver (flashpoint `denver`, Legion Reborn).
- The Twisted Hairs own **Havasu City (494)** and the Colorado River crossings west of the Legion's heartland.

---

## 2. How the pack connects

### 2.1 Reading the NCR/Legion trees (inbound)
| NCR/Legion signal | Read by |
|---|---|
| Overlord is `is_mojave_legion` | The shared column's branch (subject or free) |
| `has_mojave_outcome` / `mission_cae_legion_in_retreat` / `mission_ncr_bear_ascendant` | *The Rising* (resist branch) becomes easier when the Legion is losing |
| `legion_turmoil_underway` (CAE country flag) | *The Rising*: a tribe may revolt during turmoil |
| `mission_cae_cf_tribal_unrest` on the Legion | *Hidden Caches* (resist branch) |
| `has_flashpoint = { arizona_tribes NCR }` / `hook_tribes_freed_by_ncr` | *Free Tribe* (end, resist branch) |
| `has_flashpoint = { arizona_tribes CAE }` / `hook_tribes_reclaimed` | *The 87th Tribe* (end, submit branch) |
| `hook_tribes_join_accepted` | *Free Tribe* reward: NCR Faction bonus |
| `flashpoint_denver_*` | SUN *Colorado Springs* column |

### 2.2 Signals this pack sends (outbound, for later packs and for NCR/CAE through offers)
- `hook_arizona_rising` (global): the first tribe to break free by itself.
- `hook_arizona_tribal_council` (global): the tribes' alliance (§2.3 offer `.17`) has formed.
- `hook_soj_risings_crushed`: the Sons of Jupiter put down a tribe that rose against the Legion (§6.3).
- New flashpoint **`santa_fe`** (335): RID holds it, or NCR/CAE takes it. The NCR tree already
  targets 335 but does not set a flashpoint; RID's mission sets `santa_fe RID` if it holds the city
  until the Mojave War is decided, and reads the NCR/Legion's ownership otherwise.

### 2.3 New offer events (`fallout_mission_hooks`)
Next free ids after the Mojave pack's `.10`–`.15`.

| Id | Name | Sent by | To | Accept | Refuse |
|---|---|---|---|---|---|
| .16 | *Arms for the Rising* | a tribe's *Hidden Caches* (resist) | `is_mojave_ncr` (random_country) | NCR pays 150 ducats; the tribe gets `mission_az_ncr_arms` and the NCR gets a 10-year `cb_border_war` on the Legion | nothing; the tribe gets a smaller army-tradition bonus |
| .17 | *Council of Tribes* | a tribe's *The Rising* | every other `is_arizona_tribe` not subject to the Legion | defensive alliance with the sender, `hook_arizona_tribal_council` | -25 opinion |

### 2.4 Events (new namespace `fallout_mission_arizona_pack`, file `events/Mission - Arizona Pack.txt`)
- `.2` *The Favoured Tribe* (shared, sent to the Legion by any tribe's submit tier 3): the Legion may cede a rival tribe's province.
- `.10`–`.14`, `.20`–`.23`: each tribe's submit-or-resist choice (§3), listed under each tree.
- `.30`–`.39`: other per-tribe events listed under each tree (renumbered from the first draft).

---

## 3. Resist or Submit: the template for each tribe's column 1

Decided 2026-12-11: **every tribe gets its own version** (own series, missions, events and rewards);
this table is the shape they share, so the NCR/Legion links and the shared flags work the same way.
Each tribe's column 1 is in slot 1 with `potential = { tag = X }` (not SOJ). Titles are neutral;
triggers, effects and tooltips branch on the country flag (`az_submit` / `az_resist` / `az_free`) set by
the tribe's own tier 1 event. If the tribe is **not** a Legion subject when the
column starts (released by the NCR, or already free), it is on the **free** branch from tier 1.

| Tier | Submit (`az_submit`) | Resist (`az_resist`) | Free (no Legion overlord) |
|---|---|---|---|
| 1 (choice) | tribe event: submit | tribe event: resist | event skipped; `az_free` |
| 2 (warriors) | e.g. *Auxiliaries*: 10 regiments, at war on the Legion's side once → liberty desire −10, army tradition | e.g. *Hidden Caches*: 1 fort, army tradition 20 → sends `.16`; bigger if the Legion has `mission_cae_cf_tribal_unrest` | *Tribal Levies*: 12 regiments → manpower |
| 3 (the tribe's place) | e.g. *Favoured Tribe*: Legion opinion 150 → sends `.2` to the Legion | *The Rising*: independent (war won or turmoil revolt) → `hook_arizona_rising` (first), sends `.17` | *Hold the Homeland*: own all start cores → defensiveness |
| 4 (end) | e.g. *The 87th Tribe*: legion pops in 3 provinces → permanent military modifier, tribal reform swap toward the Legion | *Free Tribe*: independent 10 years or NCR faction member → permanent modifier | same as *Free Tribe* |

Every tribe keeps these shared rules: tier 2 resist sends `.16`, tier 3 resist sets `hook_arizona_rising` (first tribe)
and sends `.17`, tier 3 submit sends `.2`, and the tier 3 resist mission (*The Rising* in the table) can complete by winning an independence war, by being independent when the Legion has `legion_turmoil_underway`, or by the
NCR freeing the tribe (`hook_tribes_freed_by_ncr`).

---

## 4. Class 2 tribes (4 unique columns each; column 1 follows §3)

### 4.1 Sun Dogs (SUN): the Colorado frontier
- **Col 1, The Frontier Bargain** (event `.10`): submit, *Wardens of the Denver Road* → *Tribute of Hides* → *Sun Dogs of the Legion*; resist, *Sell the Passes* (to NCR or Denver) → *Sun Over the Bull* → *Free Sun Dogs*.
- **Col 2, The Front Range**: *Colorado Springs* (137 dev 10) → *Raton Pass* (333 fort) → *Watch on Denver* (`flashpoint_denver_*` set, or 3 provinces next to Denver owned) → reward depends on who holds Denver.
- **Col 3, Dogs of the Sun**: *Sun Rites* (event `.30`: sun worship cult vs Legion `cult_of_mars`) → *Sun Dancers* (morale) → *Children of the Sun* (stability, unrest).
- **Col 4, The Plains Road**: *Elk City* (139) → *Trade East* (2 caravan markers or 10 trade income) → *Sun Dog Riders* (6 cavalry → cavalry power).

### 4.2 Twisted Hairs (TWH): the river people
- **Col 1, Ferries of the Colorado** (event `.11`): submit, *Ferry the Legion* (crossing modifier for the overlord) → *River Tolls for Flagstaff* → *Hairs of the Bull*; resist, *Burn the Ferries* → *The River Rises* → *Free River People*.
- **Col 2, The Colorado**: *Havasu City* (494 dev 10) → *The River Crossings* (1378 Kofa, 1379 Gila forts) → *Masters of the River* (no Legion province on the river's west bank, or ally of the NCR) → trade and defensiveness.
- **Col 3, Braids and Bones**: *The Twisted Rite* (event `.31`: hair-braiding coming-of-age, prestige) → *Elders' Council* (stability 2) → *The Hairs Remember* (tribal reform progress).
- **Col 4, Scavengers of Yutansi**: *Yutansi Ruins* (scavenging focus) → *Old World Salvage* (schematic roll) → *Pre-War Arms* (2 schematics → infantry power).

### 4.3 Kaibabs (KAI): the southern desert
- **Col 1, The Harvest** (event `.12`): submit, *Grain for the Legion* → *Feed the Legions* → *Breadbasket of Caesar*; resist, *Hide the Harvest* (malus on the overlord) → *Hungry Bull* → *Free Kaibabs*.
- **Col 2, Las Cruces**: *Las Cruces* (358 dev 10) → *Rio Grande Fields* (2 food provinces) → *Breadbasket of the Bull* (submit: Legion opinion; free: trade goods size).
- **Col 3, Kaibab Hunters**: *The Hunt* (6 light infantry/cavalry) → *Trackers* (army tradition) → *Ghosts of the Desert* (hostile attrition).
- **Col 4, The Border South**: *Mexican Traders* (`is_mexico_power` ally or trade 5) → *The Old Highway* (fbs_highway) → *Gate to Mexico* (CB on a Mexican neighbour).

### 4.4 Ridgers (RID): the city on the ridge
- **Col 1, The City Gates** (event `.13`): submit, *Garrison for Santa Fe* (Legion troops in 335) → *Ridgers of the Bull* → *Gatekeepers of the East*; resist, *Close the Gates* → *Santa Fe Rises* (flashpoint `santa_fe`) → *Free Ridgers*.
- **Col 2, Santa Fe**: *The Old Capital* (335 dev 12) → *Albuquerque* (334 fort) → *Santa Fe Stands* (flashpoint `santa_fe`).
- **Col 3, Ridge Forts**: *Drumhill Beacon* (1486) → *The Ridge Line* (3 forts) → *Unbroken* (defensiveness, garrison).
- **Col 4, Oxenmine**: *Oxenmine* (1487 mine, rare metals) → *Nail's Scrapheap* (1488 production building) → *Ridger Steel* (production efficiency, weapons schematic).

### 4.5 Hidebarks (HID): the silver hills
- **Col 1, Armour for Whom?** (event `.14`): submit, *Hides for Legionaries* → *Armourers of the Bull* → *The Legion's Smiths*; resist, *Arm the Hills* → *The Silver Rising* → *Free Hidebarks*.
- **Col 2, Silver City**: *The Old Mines* (362 dev 10) → *Silver and Crystal* (1458 Cryst, rare metals or 2 mines) → *Silver Wealth* (trade goods size, treasury).
- **Col 3, Hide and Bark**: *Hidebark Tanners* (event `.34`: armour for the Legion or for the tribe) → *Bark Armour* (infantry combat) → *Hidebark Warband* (discipline).
- **Col 4, The Gila Hills**: *Alpine* (363 fort) → *Flamelash and Burstcut* (1457, 1459 dev 6) → *Hills That Fight* (defensiveness, hostile attrition).

### 4.6 Sons of Jupiter (SOJ): no resist-or-submit column (§6.3)

---

## 5. Class 3 tribes (3 unique columns each; column 1 follows §3)

### 5.1 Blackfoot (BKF): Tucson
- **Col 1, The Spirits Speak** (event `.20`): submit, *The Bull's God* (Mars cult accepted) → *Ancestors Silenced* → *Blackfoot Legionaries*; resist, *The Ancestors' War* → *Spirit Rising* → *Free Blackfoot*.
- **Col 2, Ancestors**: *The Totem Spirits* (both start cults unlocked; a cult chosen) → *Spirit Walk* (event `.32`) → *Voice of the Ancestors* (stability, tolerance).
- **Col 3, Tucson**: *Old Tucson* (352 dev 10) → *Tombstone* (498) → *The Southern Road* (87 San Luis fort; link to Baja and DRG).

### 5.2 Hangdogs (HAN): the dog handlers
- **Col 1, The Kennels** (event `.21`): submit, *Mongrels for the Legion* (overlord gets a war-dog modifier) → *Kennel Masters* → *Hounds of Caesar*; resist, *Turn the Hounds* → *The Pack Breaks Loose* → *Free Hangdogs*.
- **Col 2, The Hunting Grounds**: *The Apache Hills* (3 provinces dev 5) → *The Pack* (shock damage) → *Hangdog Hunters* (army tradition, hostile attrition).
- **Col 3, Fort Apache**: *Fort Apache* (492 fort) → *Tena and Silveri* (1435, 1436 dev 6) → *Mountain Refuge* (defensiveness).

### 5.3 Fredonians (FRE): the Verde Valley
- **Col 1, The Chained Valley** (event `.22`): submit, *Slaves for the Fields* → *The Overseers* → *Fredonian Legionaries*; resist, *The Charter Underground* → *Fredonia Rises* → *Free Fredonia*.
- **Col 2, The Valley**: *Camp Verde* (129 dev 10) → *Verde Passage* (415, 493 farms) → *Fredonian Granary* (food trade goods size).
- **Col 3, Republic of Fredonia**: *The Old Charter* (event `.33`: the Fredonians remember a pre-war charter) → *Elected Chiefs* (reform progress +75) → *Fredonian Free State* (end: has `convert_to_republic_reform`, and not a Legion subject → permanent modifier). The player takes the reform; no mission changes the government.

### 5.4 Malpais (MAL): the badlands border
- **Col 1, The Southern Watch** (event `.23`): submit, *Watch the Border for Caesar* → *Wardens of the South* → *Malpais Legionaries*; resist, *The Smugglers' Road* (to Mexico) → *Badlands Rising* → *Free Malpais*.
- **Col 2, El Paso**: *The Pass* (355 El Paso dev 10) → *Antelope Wells* (361 fort; the border post) → *Gate of the South* (trade with an `is_mexico_power`, or CB on one).
- **Col 3, The Malpais**: *Lava Fields* (event `.35`: hide in the badlands or fight in the open) → *Ambushers* (hostile attrition, ambush morale) → *Nobody Crosses the Malpais* (defensiveness, Yecora 507 held).

---

## 6. Special cases

### 6.1 Released tribes
`NCR_free_the_tribes` can release BKF/TWH/FRE/HAN after they were absorbed. A released tag starts
its tree on the **free** branch (§3); its unique columns are unchanged.

### 6.2 Absorbed tribes
A tribe the Legion destroys has no tree. If a tribe is released later, its tree starts fresh.

### 6.3 Sons of Jupiter (SOJ): Faithful of Mars (4 columns, 15 missions)
- **Col 1, The Circle**: *The Circle* (1491 dev 10) → *Mars Watches* (army professionalism 30%) → *Champions of Mars* (generals, morale).
- **Col 2, Zealots**: *Tribute to the Bull* (Legion opinion 100) → *Purge the Weak Tribes* (win a war against an `is_arizona_tribe` subject of the Legion; same overlord may fight) → *Mars' Chosen* (legion pops in 3 provinces).
- **Col 3, Hammer of Caesar**: *Hunt the Pretenders* (no pretender rebels in `arizona_region`; reacts to `legion_turmoil_underway`) → *Crush the Rising* (every tribe that set `az_resist` and broke free is a Legion subject again or gone; trivially done if none rose) → `hook_soj_risings_crushed` → *Hammer of Caesar* (end: Legion opinion 200 → permanent zealot modifier; extra reward if the Legion still holds Flagstaff 879).
- **Col 4, Northern Arizona**: *Tuba City* (128) → *Supai and the Canyon* (125 fort) → *Masters of the Canyon* (all 9 start provinces dev 6).

---

## 7. Rewards

Same rules as the Mojave pack: mission modifiers in `common/event_modifiers/Mission - Arizona Pack.txt`,
names `mission_<tag>_*`, shared ones `mission_az_*`. Capstones permanent; others 20 years.
Use the mod's systems: tribal pops → legion pops (Legion branch), `upgrade_pop`, schematics, tribal
reform progress (`change_government_reform_progress`), cults.

---

## 8. Build order inside the pack

1. **Shared work**: `has_unique_mission_tree` entries, `.16`–`.17` offers, `santa_fe` flashpoint,
   event file with `.2`.
2. **SOJ** (most cross-links with the Legion).
3. **SUN, TWH, KAI, RID** (Class 2), then **BKF, HAN, FRE** (Class 3), with HID (Class 2) and MAL (Class 3) in their classes.

Found while researching (fixed 2026-12-11): `NCR_free_the_tribes` checked `is_subject_of_type = tributary_state`
to see whether the Legion held a tribe, but the tribes start as `legionary_vassal`. It now checks
`overlord = { is_mojave_legion = yes }`.

---

## 9. Open questions (one at a time)
1. ~~Add HID and MAL to this pack?~~ Decided 2026-12-11: yes, and to `is_arizona_tribe`.
2. ~~One shared Resist or Submit column, or one per tribe?~~ Decided 2026-12-11: one per tribe, on the §3 template.
3. ~~Sons of Jupiter: zealots, heirs, or a tribe?~~ Decided 2026-12-11: zealots only, no succession claim (§6.3).
4. ~~Fredonians' republic path?~~ Decided 2026-12-11: reform progress; the last mission needs `convert_to_republic_reform` (§5.3).

---

## 10. Implementation status: shared work and Sons of Jupiter (§8 steps 1–2)
Scripted 2026-12-11. Validator 0 errors. Not tested in game.

- **Offers** in `events/Mission - Hooks.txt`: `.16` *Arms for the Rising* (NCR pays 150, gets a 10-year border-war CB on every Legion nation; the tribe gets 150 ducats and `mission_az_ncr_arms`) and `.17` *Council of Tribes* (alliance, `hook_arizona_tribal_council`; refusal gives the sender an `insulted` opinion). No tree sends them yet.
- **Events** in `events/Mission - Arizona Pack.txt` (namespace `fallout_mission_arizona_pack`): `.2` *The Favoured Tribe* (the Legion may cede a bordering province of another vassal tribe to the asker, with a core) and `.40` *Rites of the Circle* (SOJ).
- **Modifiers**: `common/event_modifiers/Mission - Arizona Pack.txt`. **Loc**: `localisation/missions/fallout_mission_arizona_pack_l_english.yml`.
- **`santa_fe`** needs no registration: flashpoints are plain global flags (`set_flashpoint_winner`). It is set by the Ridgers' tree.
- **Sons of Jupiter** (`missions/Missions - Sons of Jupiter.txt`, 13 missions, 4 columns): The Circle; Zealots; Hammer of Caesar; The Canyon Lands, ending with *Faithful of Mars* (needs the other column ends). *Purge the Weak Tribes* gives border-war CBs on bordering tribes (legionary vassals may fight each other). *Crush the Rising* reads `hook_arizona_rising` and each tribe's `az_resist` flag and sets `hook_soj_risings_crushed`; with no rising it needs 40 army tradition instead.
- `tag = SOJ` added to `has_unique_mission_tree`.
- Expected validator warnings until the tribes are scripted: `hook_arizona_rising` and `az_resist` are read but not yet set.

---

## 11. Implementation status: Class 2 tribes (§8 step 3, first part)
Scripted 2026-12-11. Validator: 0 errors; full run back to the 2 pre-existing warnings. Not tested in game.

| Tribe | File | Missions | Events |
|---|---|---|---|
| Sun Dogs | `missions/Missions - Sun Dogs.txt` | 13 | `.10` choice, `.30` Sun Rites |
| Twisted Hairs | `missions/Missions - Twisted Hairs.txt` | 13 | `.11` choice, `.31` The Twisted Rite |
| Kaibabs | `missions/Missions - Kaibabs.txt` | 13 | `.12` choice |
| Ridgers | `missions/Missions - Ridgers.txt` | 13 | `.13` choice |
| Hidebarks | `missions/Missions - Hidebarks.txt` | 13 | `.14` choice, `.34` Hidebark Tanners |

- **Column 1 shape** (each tribe its own names, conditions and rewards). Shared helpers:
  - Triggers in `Triggers - Missions.txt`: `az_submit_path`, `az_resist_path`, `az_legion_shaken`, `az_can_rise`, `az_free_tribe_secure`.
  - Effects in `Effect - Missions.txt`: `az_tribe_choice`, `az_send_ncr_arms`, `az_ask_favour`, `az_the_rising`.
  - Branch order: submit path (`az_submit` and still a Legion subject), else resist (`az_resist`), else free. A tribe that submitted and was later freed is on the free path.
- **Changes from §3**: submit tier 2 needs 10 regiments and 10 army tradition (the "fought at the Legion's side" check was dropped). Submit tier 3 pays 150 ducats to the overlord. The resist/free end needs independence held 5 years (flag `az_independent`) or NCR Faction membership.
- **Sun Dogs**: Buena Vista (1251) is the Legion Reborn's `denver` province, so *Hold Buena Vista* (fort 2) replaces *Watch on Denver*.
- **Ridgers**: *Santa Fe Stands* sets flashpoint `santa_fe RID` if the Ridgers hold 335 with a level 2 fort after the Dam is decided and no one else has set it.
- Opinion modifier `opinion_az_honoured_mars` (Sun Rites) in `Fallout - Opinion Modifiers.txt`.

---

## 12. Implementation status: Class 3 tribes (§8 step 3, second part)
Scripted 2026-12-11. Validator: 0 errors; full run at the 2 pre-existing warnings. Not tested in game.

| Tribe | File | Missions | Events |
|---|---|---|---|
| Blackfoot | `missions/Missions - Blackfoot.txt` | 10 | `.20` choice, `.32` Spirit Walk |
| Hangdogs | `missions/Missions - Hangdogs.txt` | 10 | `.21` choice (submit gives the Legion `mission_han_war_dogs_for_legion`) |
| Fredonians | `missions/Missions - Fredonians.txt` | 10 | `.22` choice, `.33` The Old Charter |
| Malpais | `missions/Missions - Malpais.txt` | 10 | `.23` choice, `.35` Lava Fields |

- Column 1 uses the same template and `az_*` helpers as the Class 2 tribes (§11).
- **Blackfoot** *The Totem Spirits* needs `religion = totemism` (fails if the Legion has converted them), not a chosen cult: both cults are unlocked at start.
- **Hangdogs**: Fort Apache (492) starts with a fort, so *Fort Apache* needs level 2.
- **Fredonians**: *Fredonian Free State* needs `government = republic` (what `convert_to_republic_reform` sets) and independence.
- Also changed: the Sun Dogs' submit tier 2 now needs a fort in Colorado Springs (137), since Buena Vista starts with one.
