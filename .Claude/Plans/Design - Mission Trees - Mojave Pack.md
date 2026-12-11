# Design: Mojave pack mission trees

Status: shared work, the New Vegas and Great Khans Tree 1s, the Desert Rangers and Fiends trees, Primm, the Powder Gangers, Jacobstown, Novac, Utobitha, the Mojave Chapter, the Boomers, Goodsprings and Sloan scripted (§10–§18). The four Tree 2s scripted (§19). The Renewal Cult moved to the Northern California pack (2026-12-11). Pack 2 of the roadmap ([Brainstorm - Mission Trees.md](Brainstorm - Mission Trees.md) §3.2),
built after the Mojave War pack ([Design - Mission Trees - NCR and Legion.md](Design - Mission Trees - NCR and Legion.md)).
Tags and sizes come from [Coverage - Mission Trees.md](Coverage - Mission Trees.md).

**Decided (2026-12-11):**
- New Vegas: Tree 1 ends on the **fate of the Dam** and swaps to *House Ascendant* or *The House Endures*.
- Great Khans: Tree 1's Bitter Springs column **branches on the NCR/Legion outcome**; its capstone is the
  **Go North** choice, which swaps to *New Homeland* or *Khan Confederacy*.
- The small towns get **fully unique** trees (no shared regional column).
- The Mojave Chapter gets a **fully unique** tree (no shared Brotherhood column).

---

## 1. Scope

| Tag | Name | Capital | Provinces | Class | Trees | Missions |
|---|---|---|---|---|---|---|
| NVG | New Vegas | 1200 New Vegas | 21 | 1 | Tree 1 + 2 outcome trees | 30 + 22 + 20 |
| GRK | Great Khans | 1364 Frogwhip (Utah) | 10 | 1 | Tree 1 + 2 follow-on trees | 28 + 20 + 20 |
| DRG | Desert Rangers | 78 Colnett (Baja) | 9 | 2 | 1 | 17 |
| FIE | Fiends | 1943 Fenner | 9 | 2 | 1 | 16 |
| MCT | Mojave Chapter | 1210 Hidden Valley | 6 | 3 | 1 | 12 |
| POW | Powder Gangers | 1939 Ivanpah | 6 | 3 | 1 | 11 |
| BOO | Boomers | 1426 Nellis Array | 2 | 3 | 1 | 11 |
| JAC | Jacobstown | 1213 Mount Charleston | 2 | 3 | 1 | 10 |
| PRI | Primm | 118 Primm | 3 | 3 | 1 | 10 |
| GDS | Goodsprings | 117 Goodsprings | 1 | 3 | 1 | 10 |
| NOV | Novac | 251 Novac | 1 | 3 | 1 | 10 |
| SLN | Sloan | 1427 Sloan | 1 | 3 | 1 | 9 |
| ~~RNC~~ | Renewal Cult | 556 Junkyard | 1 | 3 | moved to Northern California | |
| SOU | State of Utobitha | 268 Black Mountain | 1 | 3 | 1 | 9 |
| | | | | | **17 trees** | **~275** |

Class 3 trees are 3 columns, 4 tiers deep at most. Class 2 trees are 4 columns, 5–6 tiers. Class 1
trees are 5 columns, 7 tiers (Tree 1) and 6–7 tiers (Tree 2), as for NCR/Legion.

Starting facts that shape the trees:
- **New Vegas owns Hoover Dam (267), Bitter Springs (1209), Camp McCarran (263), Camp Forlorn Hope
  (257), Boulder City (260), Freeside (261/284), Vault 19 (1428) and Quarry Junction (253).**
- The **Khans live in Utah** (Frogwhip and nine Utah provinces), not at Bitter Springs.
  `great_khans.8` "A New Home in Idaho?" fires when they own an Idaho province.
- **Jacobstown owns Red Rock Canyon (285)**, the Khans' old home.
- **Primm owns the NCR Correctional Facility (265)**, the Powder Gangers' old prison.
- **The Mojave Chapter owns HELIOS One (1211) and both REPCONN sites (252, 272)**.
- New Vegas already has content: the `casino_mechanic` ability, the Omertas, Chairmen and White Glove
  factions, `limited_securitrons`, 21 `new_vegas.*` events, the Courier/Platinum Chip events
  (`courier.1-4`) and House's immortality (`System - Immortality.txt`).

---

## 2. How the pack connects

### 2.1 Reading the NCR/Legion trees (inbound)
Every tree that the NCR/Legion trees target has at least one mission that reacts to them (rule 12.3).
They read only flags and `is_*` triggers, never mission ids.

| NCR/Legion signal | Read by |
|---|---|
| `flashpoint_new_vegas_<TAG>`, `hook_vegas_ncr_deal`, `hook_vegas_sacked_by_legion` | NVG Tree 1 col 3, *The House Endures* |
| `mojave_tension_1..4`, `mojave_campaign_started`, `mojave_hoover_decided`, `mojave_cold_front` | NVG col 3 (the Dam column), BOO, PRI, GDS, NOV |
| `flashpoint_bitter_springs_<TAG>`, `hook_khans_massacred`, `hook_khans_ncr_treaty`, `hook_khans_legion_allies` | GRK col 2 |
| `flashpoint_mojave_towns_<TAG>`, `hook_towns_ncr_protected`, `hook_towns_legion_tribute` | PRI, GDS, NOV, SLN ("choose a protector" missions) |
| `flashpoint_desert_rangers_<TAG>` | DRG col 2 |
| `hook_raiders_armed_by_legion`, `hook_raiders_coin_accepted/_refused` | FIE, POW |
| `mojave_cae_nipton_lottery` | NOV, PRI (Legion terror reaches the towns) |

### 2.2 New flashpoints inside the pack
Same pattern as NCR/Legion §2.1: neutral mission title, `if`/`else` on `has_flashpoint`, winner set with
`set_flashpoint_winner`, the loser's mission swaps to a reaction.

| Flashpoint | Province | Side A | Side B | Winner | Loser's reaction |
|---|---|---|---|---|---|
| `red_rock` | 285 Red Rock Canyon | GRK *Return to Red Rock* | JAC *Red Rock Canyon* | Owns 285 | GRK: *Raid the Canyon* (CB, raiding); JAC: *Refugees from the Canyon* (super mutant pops, stability) |
| `ncrcf` | 265 NCR Correctional Facility | POW *Break Out the Prison* | PRI *The Prison Question* | Owns 265 | POW: *Dynamite Raids* on Primm; PRI: *Hold the Line* (fort, militia) |
| `black_mountain` | 268 Black Mountain | SOU *Tabitha's Kingdom* | NOV *Silence the Radio* | Owns 268 or the other is gone | SOU: *Raul's Escape*; NOV: *Rangers on the Ridge* |
| `hidden_valley` | 1210 Hidden Valley | NVG *The Brotherhood Problem* | MCT *Survive Mr. House* | NVG: MCT gone or truced on House's terms; MCT: NVG not at war with it for 10 years | NVG: *Contain the Bunker*; MCT: *Lockdown Deepens* |
| `nellis` | 1212 Nellis AFB | NVG *The Nellis Contract* | (NCR Tree 1 *Boomers*, existing) | Boomers allied or subject | Whoever loses gets a smaller "trade with Nellis" goal |

### 2.3 Offer events (outbound, new ids in `fallout_mission_hooks`)
Same contract as NCR/Legion §15: the mission before the asking one sends the offer; acceptance
satisfies the asking mission; refusal leaves the normal goal.

| Id | Offer | Sent by | Asked of | Accept | Asking mission |
|---|---|---|---|---|---|
| .10 | `house_protection` | NVG *Securitrons on Patrol* | `is_mojave_town` | becomes NVG client state | NVG *The Mojave Towns* |
| .11 | `nellis_contract` | NVG *Courier's Errand* | `is_boomers` | alliance; sets `flashpoint_nellis_NVG` | NVG *The Nellis Contract* |
| .12 | `chem_deal` | GRK *Chem Cooks* | `is_mojave_raider` (FIE) | both get a chem trade modifier | GRK *The Chem Trade* |
| .13 | `red_rock_peace` | JAC *Marcus' Haven* | `is_great_khans` | Khans get access to 285, flashpoint shared | JAC *Red Rock Canyon* |
| .14 | `ranger_unification` | DRG *The Ranger Question* | `is_mojave_ncr` (NCR) | DRG becomes NCR vassal and joins the faction | DRG *Ranger Unification* (also satisfies NCR's existing desert_rangers flashpoint) |
| .15 | `hidden_valley_truce` | MCT *Survive Mr. House* | `is_new_vegas_power` | truce + `hook_bos_vegas_truce` | MCT *Survive Mr. House* |

### 2.4 Roles and signals (outbound)
New role modifiers, added to the `is_*` triggers in `Triggers - Mission Hooks.txt` so the NCR/Legion
trees (and later packs) pick them up unchanged:

| Role modifier | Set by | Added to |
|---|---|---|
| `mission_role_house_ascendant` | NVG Tree 1 capstone (holds the Dam) | `is_new_vegas_power` |
| `mission_role_house_endures` | NVG Tree 1 capstone (lost the Dam) | `is_new_vegas_power` |
| `mission_role_khan_homeland` | GRK capstone (Go North) | `is_great_khans` |
| `mission_role_khan_confederacy` | GRK capstone (Stay) | `is_great_khans` |
| `mission_role_bos_isolationist` / `_outreach` | MCT fork (McNamara or Hardin) | `is_brotherhood_power` (the offer AI weights in `.2`/`.3` can then read them) |

New signal flags: `hook_vegas_house_ascendant`, `hook_vegas_lucky38_launched`, `hook_vegas_client_of_<TAG>`,
`hook_khans_went_north`, `hook_khans_confederacy`, `hook_boomers_b29_raised`, `hook_mct_lockdown`,
`hook_mct_outreach`, `hook_rangers_unified`, `hook_fiends_vault3`.

Swaps reuse `add_mojave_role = { ROLE = ... }` (adds the role, clears the assassination flags, swaps missions).

---

## 3. New Vegas (NVG)

### 3.1 Tree 1: The House Always Wins (7 tiers, 5 columns, 30 missions)
House keeps New Vegas neutral, plays both sides, and waits for the battle for the Dam.

**Col 1, The Strip**
1. *Open for Business*: gambling allowed, 1200 dev 20 → casino card modifier, +trade
2. *The Three Families*: Omertas, Chairmen and White Glove influence each ≤ 60% → event: favour one family
3. *The Omerta Plot*: reaction to `new_vegas.5/.6`; win the rebel war or no Omerta influence > 50% → stability, Omertas loyal or purged
4. *The Lucky 38 Penthouse*: building in 1200, 2000 treasury → +ADM, `limited_securitrons` upgraded
5. *The Freeside Question*: own 261 and 284; event: wall it off (+tax, unrest) or bring it in (pops upgrade)
6. *Vegas Lights*: 3 caravan markers in the capital region or 15 trade income → caravan slot, trade efficiency
7. *The Biggest Jackpot*: column capstone; all Strip missions done, 30 dev in 1200 → permanent "City of Lights" modifier

**Col 2, Securitrons**
1. *Securitron Production*: 100 MIL, tech 10 → robot pops `low` in 1200
2. *The Platinum Chip*: reaction to the Courier events (`courier.4` path, flag set when NVG gets the chip) or 1500 treasury to buy it → unlocks Mark II
3. *Securitrons on Patrol*: robot pops `med` in 3 provinces → sends offer `.10` to the towns
4. *Mark II Upgrade*: 200 MIL, schematic `laser_rifle` or `minigun` → discipline, robot pops `high` in 1200
5. *The Lucky 38 Launch*: `nuclear_weapons_programme` or MIL tech 25 → House's missile defence modifier (enemy nuclear strikes on NVG fail 50%) and `hook_vegas_lucky38_launched`
6. *Mr. House's Army*: 30 regiments, 2 with robot pops → army tradition, land morale

**Col 3, The Dam (the third side of the Hoover flashpoint)**
1. *Camp McCarran*: own 263; event: lease it to the NCR (gold, relations, `hook_vegas_ncr_deal`) or keep it (fort)
2. *Boulder City*: own 260 with a fort, or NCR/Legion at tension 2 → defensiveness
3. *Play Both Sides*: not allied to NCR or CAE, ≥ 0 opinion with both, `mojave_tension_at_least = { TIER = 2 }` → diplomatic reputation, spy network bonus
4. *The Dam Garrison*: own 267 with a level 2 fort, 10 regiments within the Mojave → fort defence on 267
5. *The House's Alliance*: reaction to tension tier 3 ("NVG asks one of them for an alliance"); allied to one side, or refused both → the chosen side's flashpoint goal changes (`hook_vegas_ncr_deal` / `hook_vegas_legion_deal`)
6. *The Battle for the Dam*: `mojave_campaign_started`; NVG at war or still owns 267 → war score cost reduction, morale
7. *The Fate of the Dam* (**swap**): `mojave_hoover_decided` or `mojave_cold_front`. If NVG owns 267 → role `house_ascendant`; else if NVG exists → role `house_endures`. Then `add_mojave_role`.

**Col 4, The Mojave**
1. *The Mojave Towns*: answers offer `.10`; 2 towns NVG clients, or own 117/118/251 → `hook_towns_house_protected`
2. *The Nellis Contract*: answers offer `.11`; Boomers allied or subject → artillery modifier (flashpoint `nellis`)
3. *The Brotherhood Problem*: flashpoint `hidden_valley` → MIL, or *Contain the Bunker* if MCT wins
4. *Clear the Fiends*: no `is_mojave_raider` country in the Mojave or own 1943 → raider pops removed, stability
5. *The Khans Question*: Bitter Springs (1209) still owned; event: give it back to the Khans (alliance) or garrison it → Khans relations or fort

**Col 5, The Future**
1. *H&H Tools*: reaction to `new_vegas.13`; production building in 1200 → production efficiency
2. *REPCONN Rockets*: own 252 or 272, or alliance with MCT → `repconn` institution progress, schematic roll
3. *Vault 21*: own 1200 with 30 dev, gambling allowed → Vault 21 casino modifier
4. *The Courier's Errand*: `courier.1` resolved → sends offer `.11` to the Boomers
5. *The Future of Mankind* (column capstone, ends): own 20 provinces, ADM tech 20 → +5% institution spread, permanent

### 3.2 Tree 2a: House Ascendant (7 tiers, 22 missions; NVG holds the Dam)
New Vegas is an independent power between two exhausted empires.

- **Col 1, Power from the Dam**: *Sell the Power* (trade with both sides; a modifier on each partner) → *Light Up the Mojave* (dev in 5 Mojave provinces) → *The Grid* (all Mojave provinces with dev ≥ 8).
- **Col 2, Neither NCR nor Legion**: *Recognition* (≥ 100 opinion with one side, or truce with both) → *The Border War* (win a war against NCR or CAE; CB `cb_border_war`) → *Neither NCR nor Legion* (win against both, or both have lost 20% of their provinces) → capstone flag `hook_vegas_house_ascendant`.
- **Col 3, The Securitron State**: robot administration, `robot` pops in 10 provinces, Mark III, *Securitron Vault* (bunker-style defensive modifier).
- **Col 4, The Mojave Protectorate**: integrate the towns (annex clients), Boomers and Jacobstown as subjects, Great Basin push (`is_mojave_raider` gone from Nevada).
- **Col 5, The Big Empty**: Big MT (alliance with or ownership of Think Tank provinces) → *Space Program* (Lucky 38 to orbit: huge prestige, ends the tree).

### 3.3 Tree 2b: The House Endures (6 tiers, 20 missions; lost the Dam)
The winner holds the Dam; House survives as a client or plots revenge.

- **Col 1, Terms**: event choice at the start: **client** (subject of the Dam's owner; `hook_vegas_client_of_<TAG>`) or **resist**.
- **Col 2, Client path** (if client): *Loyal Partner*, *Tribute in Caps*, *A Seat at the Table* (subject gets autonomy) → *Freedom Bought* (pay 5000 to break free).
- **Col 3, Resistance path** (if resist): *Securitron Underground* (rebels in the winner's Mojave provinces), *Sabotage the Turbines* (covert action against 267), *Back in the Game* (retake 267 → adds role `house_ascendant` and swaps to Tree 2a: the only Tree 2 → Tree 2 swap in the pack).
- **Col 4, The Strip Survives**: casino income, Families, Freeside, as a smaller Strip column.
- **Col 5, Legacy**: *The Last Gamble* (end; permanent modifier depending on path).

---

## 4. Great Khans (GRK)

### 4.1 Tree 1: Papa Khan's Riders (7 tiers, 5 columns, 28 missions)
**Col 1, The Camps**
1. *Frogwhip Camp*: capital dev 10 → manpower
2. *Khan Leather*: 2 provinces with tribal pops `med` → light infantry modifier
3. *Return to Red Rock*: flashpoint `red_rock` (285)
4. *The Great Camp*: 15 provinces → tribal reform progress
5. *Khan Armour*: schematic `tesla_power_armor` or MIL tech 15 → infantry combat ability

**Col 2, Bitter Springs** (each mission branches on the NCR/Legion outcome)
| Tier | Massacred (`hook_khans_massacred`) | NCR treaty (`hook_khans_ncr_treaty`) | Legion allies (`hook_khans_legion_allies`) | Undecided |
|---|---|---|---|---|
| 1 | *Remember Bitter Springs*: army tradition, CB vs NCR | *The Treaty*: join NCR faction | *Caesar's Envoy*: alliance with CAE | *Memory of Bitter Springs*: stability |
| 2 | *Blood for Blood*: win a war vs NCR | *Riders of the Republic*: 2 wars on NCR's side | *Riders for Caesar*: raid NCR (occupy 3 NCR provinces) | *Wait and See*: 10 years without war vs NCR or CAE |
| 3 | *Take Back Bitter Springs*: own 1209 | *Bitter Springs Memorial*: 1209 owned by an ally | *Legion's Reward*: Legion gives a province | *Bitter Springs Pilgrimage*: own or ally owns 1209 |

Answering offer `.1` (*Call the Khans*) completes tier 2 of the NCR branch.

**Col 3, The Chem Trade**
1. *Chem Cooks*: narcotics allowed → sends offer `.12` to the Fiends
2. *The Chem Trade*: answers `.12`, or 3 chem trade goods → trade modifier
3. *Benny's Betrayal*: reaction to `great_khans.2` → event: punish the Chairmen or deal with them
4. *Jet and Psycho*: drug synthesis decision used 3 times → morale, `ruler_drug_abuse` immunity for 10 years

**Col 4, Khan Kin**
1. *Jerry the Punk*: reaction to `great_khans.5-7` → prestige
2. *Utah Tribes*: 2 Utah tribal tags as subjects or allies (not Zion tribes, which belong to the Zion pack)
3. *The Wolves*: Men of the Wolf (MOW) allied, subject or gone (Great Basin pack hook)
4. *Khan Law*: 20 provinces or 3 subjects → tribal reform

**Col 5, A New Home** (tier 7 capstone)
1. *Scouts to the North*: own an Idaho province (this fires `great_khans.8`)
2. *A New Home?* (**swap**): 3 Idaho or Oregon provinces, or 25 provinces in total → event: **Go North** (role `khan_homeland`, capital may move to Idaho, `hook_khans_went_north`) or **Stay** (role `khan_confederacy`, `hook_khans_confederacy`).

### 4.2 Tree 2a: New Homeland (6 tiers, 20 missions)
Settle Idaho/Oregon: *Move the Camps* (capital in Idaho), *Meet the Northern Tribes* (Pacific
Northwest pack hook: `is_pnw_tribe` later), *Brahmin Lords*, *Mountain Passes* (forts), *The Northern
Khanate* (end: formable or permanent modifier).

### 4.3 Tree 2b: Khan Confederacy (6 tiers, 20 missions)
Unite the raiders of Utah and Nevada: *Confederacy Council* (3 raider/tribal subjects), *Great Basin
Riders* (Great Basin pack hook), *Chem Empire* (narcotics income), *Bitter Springs Avenged* or *Partners
of the Republic* (from col 2's branch), *Great Khan* (end).

---

## 5. Desert Rangers (DRG), Class 2 (4 columns, 17 missions)
Baja and Yuma. Their story is the NCR merger.

- **Col 1, Rangers of the Wastes**: *Patrol the Roads* → *Ranger Stations* (3 forts) → *Hunt the Raiders* (FIE gone or 3 raider wars won) → *Ranger Tradition*.
- **Col 2, The Ranger Question** (answers the NCR/Legion `desert_rangers` flashpoint): *The Ranger Question* sends offer `.14` → *Ranger Unification* (accepted: NCR vassal, elite modifier, `hook_rangers_unified`) or *Rangers Stand Alone* (refused or NCR lost the flashpoint: independence modifier, CB vs CAE).
- **Col 3, Baja**: *Tijuana* (own 166) → *Ensenada Port* → *The Gulf Road* (own 1955 Delta).
- **Col 4, The Legion Border**: *Hold Yuma* (own 88 with fort) → *Ranger Ambushes* (reaction to CAE's `break_the_rangers` mission: win a war vs CAE) → *Rangers' Revenge* (CAE loses 3 provinces) → capstone *Rangers Forever* (end).

## 6. Fiends (FIE), Class 2 (4 columns, 16 missions)
- **Col 1, The Lieutenants**: *Motor-Runner*, *Cook-Cook*, *Violet* (each a reform or army modifier; the order picks the Fiends' style) → *King of the Fiends*.
- **Col 2, Chems**: answer offer `.12` (Khans' chem deal) → *Drug Dens* → *Psycho Raiders* (morale).
- **Col 3, The Legion's Coin**: answers offer `.9` (`raiders_coin`); accepted: *Caesar's Dogs* (raid NCR; Legion gold); refused: *Nobody's Dogs* (raid both).
- **Col 4, Vault 3**: *Raid Vault 3* (`hook_fiends_vault3`, scavenging expedition) → *Raid McCarran* (occupy 263) → *The Fiend Kingdom* (end).

---

## 7. Class 3 trees (3 columns, 9–12 missions each)

**Mojave Chapter (MCT)**, 12 missions
- *Col 1, The Elder's Choice*: *Lockdown* (Elder McNamara: `mission_role_bos_isolationist`, `hook_mct_lockdown`) or *Reconnect* (Hardin: `mission_role_bos_outreach`, `hook_mct_outreach`), then two missions per branch (Isolationist: bunker depth, schematic hoarding; Outreach: alliance with BOS (Lost Hills), NCR truce).
- *Col 2, HELIOS One*: *Restart HELIOS* (own 1211 → schematic `helios_solar_generator`) → *Operation Sunburst* (energy weapons modifier) → *REPCONN Salvage* (252/272).
- *Col 3, Survive Mr. House*: flashpoint `hidden_valley`; sends offer `.15` → *Paladins of the Mojave* → *Hidden Valley Endures*.

**Powder Gangers (POW)**, 11 missions
- *Col 1, Breakout*: flashpoint `ncrcf` (265) → *Dynamite Stockpile* → *Eddie's Gang*.
- *Col 2, Goodsprings*: *Joe Cobb's Raid* (war vs GDS) → *Ghost Town Gunfight* (own 117 or GDS subject) → *The Mojave Road* (own 1919 Lanfair).
- *Col 3, Whose Dogs?*: answers offer `.9` → *Vault 19 Hideout* (own or occupy 1428) → *Powder Kingdom* (end).

**Boomers (BOO)**, 11 missions
- *Col 1, Nellis*: *Mother Pearl's Rule* → *Artillery Range* (defensiveness on 1212/1426) → *Open Nellis* (answers `.11` or NCR alliance: flashpoint `nellis`).
- *Col 2, The B-29*: *Raise the Lady* (Lake Mead, 1110, is water: own 267 or an ally owns it) → *Restore the B-29* (2000 treasury) → *The Lady Flies* (`hook_boomers_b29_raised`, air strike modifier: siege ability).
- *Col 3, Vault 34 Legacy*: *Powder and Shells* → *Explosive Ordnance* (schematic roll) → *Nellis Forever*.

**Jacobstown (JAC)**, 10 missions
- *Col 1, Marcus' Haven*: *Marcus' Haven* (sends `.13`) → *Broken Hills Refugees* (reaction to `jacobstown.1`) → *Haven for Mutants* (super mutant pops `high` in 1213).
- *Col 2, The Cure*: *Dr. Henry's Research* → *Cure for Nightkin* (stability, super mutant pops no longer lower stability) → *Lily's Peace*.
- *Col 3, Red Rock Canyon*: flashpoint `red_rock` (285) or answered `.13` → *Canyon Peace*.

**Primm (PRI)**, 10 missions
- *Col 1, A New Sheriff*: reaction to `primm.1` (Meyers, Primm Slim or NCR) → *Law in Primm* → *Bison Steve*.
- *Col 2, The Prison Question*: flashpoint `ncrcf` (265) → *Hold the Line* or *Reform the Prison*.
- *Col 3, Choose a Protector*: answers the NCR/Legion `mojave_towns` flashpoint and House's offer `.10` (NCR, Legion, House or none; each gives a different reward) → *Nipton's Shadow* (reaction to `mojave_cae_nipton_lottery`) → *Primm Prospers*.

**Goodsprings (GDS)**, 10 missions
- *Col 1, Ain't That a Kick in the Head*: reaction to `goodsprings.0` → *Doc Mitchell's Clinic* → *Victor's Watch* (Securitron: House link, robot pop).
- *Col 2, Ghost Town Gunfight*: survive the Powder Gangers (POW gone, or a war vs POW won) → *Trudy's Saloon* → *Goodsprings Militia*.
- *Col 3, Choose a Protector*: as Primm, with its own rewards.

**Novac (NOV)**, 10 missions
- *Col 1, Dinky the Dinosaur*: *Tourist Trap* → *Dino Bite Gift Shop* → *Novac Motel*.
- *Col 2, Black Mountain*: flashpoint `black_mountain` (268) → *Rangers on the Ridge* or *Silence the Radio*.
- *Col 3, Come Fly With Me*: REPCONN ghouls (alliance with Bright Brotherhood BBR, Core California pack hook) → *Choose a Protector* → *Boone's Vigil* (reaction to `mojave_cae_nipton_lottery`; CB vs CAE).

**Sloan (SLN)**, 9 missions
- *Col 1, Quarry Junction*: *Deathclaw Infestation* → *Clear the Quarry* (own 253, or NVG cleared it) → *Back to Work*.
- *Col 2, Chomps' Crew*: reaction to `sloan.1-3` → *Pitstop to New Vegas* (trade) → *Crimson Caravan Contract*.
- *Col 3, Choose a Protector*.

**Renewal Cult (RNC)**, 9 missions. *Moved to the Northern California pack (decided 2026-12-11): its capital sits next to Gecko. This outline carries over to that pack.*
- *Col 1, The Brain*: *The Brain's Doctrine* (religion) → *Eternal Renewal* (`grant_immortality` path in `System - Immortality.txt`) → *The Undying Brain*.
- *Col 2, Gecko*: Gecko (GEC) relations (Northern California pack hook): peace or war → *Junkyard Reactor*.
- *Col 3, Ghoul Refuge*: ghoul pops `high` in 556 → *Pilgrims of Renewal* → *The Renewed*.

**State of Utobitha (SOU)**, 9 missions
- *Col 1, Tabitha's Kingdom*: flashpoint `black_mountain` → *Radio Black Mountain* (prestige, propaganda) → *Utobitha Rising*.
- *Col 2, Rhonda*: *The Robot Rhonda* (robot pop) → *Raul's Escape* (reaction if NOV wins) → *Nightkin Army*.
- *Col 3, Enemies Everywhere*: survive wars vs NOV, CAE and NVG (historical rivals) → *Utobitha Endures*.

---

## 8. Build order inside the pack

1. **Shared work**: new offer events `.10`–`.15`, the five new flashpoints, roles added to the
   `is_*` triggers, the Class 3 helper effects (the "choose a protector" reward effect is written once
   and called with a `PROTECTOR` parameter, even though each town has its own missions).
2. **NVG Tree 1** and **GRK Tree 1** (they carry the most cross-links).
3. **DRG, FIE**, then the Class 3 trees in the order the flashpoints pair them:
   PRI + POW (`ncrcf`), JAC (`red_rock` with GRK), NOV + SOU (`black_mountain`), MCT (`hidden_valley`
   with NVG), BOO (`nellis`), GDS, SLN. (RNC moved to Northern California.)
4. **Tree 2s**: House Ascendant, The House Endures, New Homeland, Khan Confederacy.

## 9. Open questions (later, one at a time)
- Icons: reuse existing icons (as for NCR/Legion), or wait for new ones for the towns?
- ~~Should *Back in the Game* (Tree 2b → 2a) be allowed?~~ Decided 2026-12-11: allowed. On the resistance path, retaking 267 adds `house_ascendant` and swaps.
- ~~Renewal Cult: keep it in the Mojave pack or move it?~~ Decided 2026-12-11: moved to the Northern California pack.

---

## 10. Implementation status: shared work (§8 step 1)

| What | Where |
|---|---|
| Roles added to `is_great_khans`, `is_new_vegas_power`, `is_brotherhood_power`; Sloan added to `is_mojave_town`; new triggers `is_isolationist_brotherhood`, `is_outreach_brotherhood`, `has_mojave_protector = { PROTECTOR }` | `common/scripted_triggers/Triggers - Mission Hooks.txt` |
| Role, offer-result and protector modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` (new) |
| Offers `.10`–`.15` | `events/Mission - Hooks.txt` |
| BoS offers `.2`/`.3`: AI never accepts as Isolationist, ×2 as Outreach | `events/Mission - Hooks.txt` |
| `mojave_town_choose_protector = { PROTECTOR = ncr/legion/house/none }` | `common/scripted_effects/Effect - Missions.txt` |
| Loc for all of the above | `localisation/missions/fallout_mission_mojave_pack_l_english.yml` (new) |

Differences from §2:
- **House's protection** makes the town a plain `vassal` (not `client_vassal`, which may need the
  client-state setup) and calls `mojave_town_choose_protector = { PROTECTOR = house }`.
- **Peace at Red Rock** gives both sides `mission_red_rock_shared` and a truce; the flashpoint is not
  set, so both missions must accept `hook_red_rock_peace_accepted` as an alternative.
- **Hidden Valley Truce**: refusing gives the Mojave Chapter a 10-year `cb_border_war` on New Vegas.
- The five new flashpoints need no new code: `set_flashpoint_winner` / `has_flashpoint` already take
  any name. They are created when the trees are scripted.
- Flags for the trees to read: `hook_<offer>_accepted/_refused`, `hook_rangers_unified`,
  `hook_bos_vegas_truce`, `hook_town_chose_<protector>`, `flashpoint_nellis_NVG`.

Nothing sends `.10`–`.15` yet: the sending missions come with the trees (§8 steps 2–3).

---

## 11. Implementation status: New Vegas and Great Khans Tree 1 (§8 step 2)

| What | Where |
|---|---|
| New Vegas Tree 1, series `fallout_nvg_column_1..5`, 30 missions | `missions/Missions - New Vegas.txt` (new) |
| Great Khans Tree 1, series `fallout_grk_column_1..5`, 18 missions | `missions/Missions - Great Khans.txt` (new) |
| Events `.1`–`.5` (New Vegas) and `.10`–`.11` (Khans), namespace `fallout_mission_mojave_pack` | `events/Mission - Mojave Pack.txt` (new) |
| Mission modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` |
| `add_mission_role = { ROLE }` (role + swap, without the Mojave War flag clearing) | `common/scripted_effects/Effect - Missions.txt` |
| Loc | `localisation/missions/fallout_mission_new_vegas_l_english.yml`, `fallout_mission_great_khans_l_english.yml` (new) |

Differences from §3–4:
- **Great Khans has 18 missions, not 28**: the design's table listed 18 slots; the Bitter Springs column
  gives 12 goal/reward variants across its 3 missions.
- **Benny's Betrayal and Jerry the Punk** (`great_khans.2`, `.5`–`.7`) set no flags, so *The Chairmen*
  (event `.10`: punish with a CB on New Vegas, or a trade deal) and *Jerry the Punk* (prestige) do not react to them.
- **Lucky 38 Launch** gives a defensiveness modifier; it does not hook into the nuclear strike system.
- **The Brotherhood Problem** also completes if no Brotherhood nation has its capital in Nevada.
- **The House's Alliance** is an event: ally the NCR side (`hook_vegas_ncr_deal`), the Legion side
  (new flag `hook_vegas_legion_deal`), or stay neutral.
- **Swaps use `add_mission_role`**, not `add_mojave_role`, so they don't clear the NCR/Legion assassination flags.
- **Until the Tree 2s exist**, New Vegas and the Khans get only the generic missions after their swap.
- Mission order: *The Courier's Errand* (col 5, tier 4) sends the Nellis offer after *The Nellis Contract*
  (col 4, tier 2) can already be taken; that mission has other ways to complete (own Nellis, Boomers
  allied, subject or at 100 opinion), so it never waits on the offer.

---

## 12. Implementation status: Desert Rangers and Fiends (§8 step 3, first part)

| What | Where |
|---|---|
| Desert Rangers, series `fallout_drg_column_1..4`, 15 missions | `missions/Missions - Desert Rangers.txt` (new) |
| Fiends, series `fallout_fie_column_1..4`, 13 missions | `missions/Missions - Fiends.txt` (new) |
| Event `.20` *King of the Fiends* | `events/Mission - Mojave Pack.txt` |
| Mission modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` |
| Loc | `localisation/missions/fallout_mission_desert_rangers_l_english.yml`, `fallout_mission_fiends_l_english.yml` (new) |

Differences from §5–6:
- **The Rangers already own Tijuana (166), Delta (1955) and Yuma (88)** at start, so the Baja column asks
  for growth instead: *Tijuana Market* (166 at 8 development), *Ensenada Port* (dock in 1910),
  *The Gulf Road* (own Mexicali 1954 and El Centro 1953, held by the Bright Brotherhood), *Baja Heartland*
  (5 provinces at 8 development). *Hold Yuma* asks for a fort there.
- **The Ranger Question** sends offer `.14` to one Republic (`random_country`), not all of them, so the
  Rangers can't be vassalized twice. *The Ranger Pact* is the neutral-title branch: *Ranger Unification*
  if `hook_rangers_unified`, else *Rangers Stand Alone* (not a subject, 25 army tradition; 10-year border-war
  CB on every Legion nation). *The Ranger Badge* gives a different reward per branch.
- **Hunt the Raiders**: no Mojave raider band exists, or the Rangers own a Fiend camp at the Salton Sea
  (1949, 1951 or 1952). "3 raider wars won" can't be counted in script.
- **Ranger Ambushes** reacts to `flashpoint_desert_rangers_CAE` with 25% war score against a Legion nation;
  otherwise it asks for control of Yuma and 20 army tradition. **Rangers' Revenge**: own Needles (1915),
  or no Legion nation exists. Capstone *Rangers Forever* needs the ends of columns 1, 2 and 4.
- **Fiends lieutenants** (*Motor-Runner*: 4 cavalry, *Cook-Cook*: 2 artillery, *Violet*: 5k manpower) can be
  done in any order. *King of the Fiends* fires event `.20`, which crowns one of them with a permanent
  modifier; the order no longer matters.
- **The Chem Deal** completes with the Khans' `mission_khan_chem_deal` (+50 ducats) or by paying 100 ducats
  with narcotics allowed.
- **The Legion's Coin** column: *Whose Dogs?* is the neutral title. *Caesar's Dogs* if
  `hook_raiders_coin_accepted` (10% war score against an NCR nation), else *Nobody's Dogs* (10% against
  an NCR or Legion nation). A third mission, *Masters of the Wastes* (50 army tradition), was added.
- **Vault 3 is not a province**: *Raid Vault 3* completes with an active scavenging expedition (and
  advances it by 3) or any schematic; it sets `hook_fiends_vault3`. Capstone *The Fiend Kingdom* (15 cities)
  needs *Raid McCarran*, *King of the Fiends* and *Whose Dogs?*.
- Mission counts: Rangers 15 (design 17), Fiends 13 (design 16); the design's listed slots came to fewer.

---

## 13. Implementation status: Primm and Powder Gangers (§8 step 3, `ncrcf` pair)

| What | Where |
|---|---|
| Primm, series `fallout_pri_column_1..3`, 9 missions | `missions/Missions - Primm.txt` (new) |
| Powder Gangers, series `fallout_pow_column_1..3`, 9 missions | `missions/Missions - Powder Gangers.txt` (new) |
| Event `.30` *Choose a Protector*, shared by all four towns (NCR / Legion / House / no one; each option needs that side to exist and not be at war with the town) | `events/Mission - Mojave Pack.txt` |
| Mission modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` |
| Loc; the shared town tooltips and event `.30` are in the pack loc file | `localisation/missions/fallout_mission_primm_l_english.yml`, `fallout_mission_powder_gangers_l_english.yml` (new), `fallout_mission_mojave_pack_l_english.yml` |

Differences from §7:
- **`primm.1` (A New Sheriff) was never fired by anything.** *A New Sheriff* now fires it, and *Law in Primm*
  needs one of its five sheriff modifiers.
- **Flashpoint `ncrcf`**: Primm owns the prison at start, so its side also needs a fort there before it wins.
  The Powder Gangers win by owning 265. Primm's reaction (*Hold the Line*) is a fort in Primm and no war with a
  raider band; the Gangers' reaction (*Dynamite Raids*) is controlling Primm, or Primm gone.
- **Primm column 2** is *The Prison Question* → *The Prison's Future* (neutral title: *Reform the Prison* if
  Primm won, *Primm Militia* if not) → *The Long 15* (highway in Primm).
- **Choose a Protector** completes when the town already has a protector (from House's offer `.10`), when the
  NCR/Legion `mojave_towns` flashpoint is settled, or from 2295 (five years in). If no protector is set yet, it
  fires `.30`. *Nipton's Shadow* reacts to `mojave_cae_nipton_lottery` (fort in Primm, or the Legion as protector)
  and gives a different modifier per protector. Goodsprings, Novac and Sloan will reuse `.30` and these tooltips.
- **Powder Gangers already own Lanfair (1919)**, so *The Mojave Road* asks for 8 development or a highway there.
  *Ghost Town Gunfight*: own Goodsprings or make it a subject. *Vault 19 Hideout*: control 1428 (New Vegas's).
- Mission counts: Primm 9 (design 10), Powder Gangers 9 (design 11).

---

## 14. Implementation status: Jacobstown (§8 step 3, `red_rock` pair)

| What | Where |
|---|---|
| Jacobstown, series `fallout_jac_column_1..3`, 9 missions | `missions/Missions - Jacobstown.txt` (new) |
| Mission modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` |
| Loc | `localisation/missions/fallout_mission_jacobstown_l_english.yml` (new) |

Differences from §7:
- **Marcus' Haven** sends offer `.13` to one Khan nation (`random_country`), and only while neither the peace
  nor the Khans' flashpoint win is set.
- **`jacobstown.1` sets no flag**, so *Broken Hills* can't react to it. Instead it asks for Broken Hills (1220,
  New Reno's at start) to be ours, our subject's or an ally's, and upgrades its super mutant pops.
- **Flashpoint `red_rock`**: Jacobstown owns the canyon at start, so its side also needs a fort there. If the
  Khans win first, the reaction *Refugees from the Canyon* needs 1 stability and upgrades the super mutant pops
  in Mount Charleston. An accepted peace completes either branch.
- **Cure for Nightkin** can't remove a stability penalty (the super mutant administration has none). It instead
  offsets the administration's tech cost penalty (−10% admin tech cost, −1 unrest, permanent).
- **Canyon Peace** gives *Canyon Peace* (trade) if the peace was accepted, or *Canyon Guard* (defensiveness)
  otherwise. Capstone *Mountain Sanctuary* (end) needs all three column ends, 40 prestige and 2 provinces
  with medium or high super mutant pops.
- Mission count: 9 (design 10).

---

## 15. Implementation status: Novac and Utobitha (§8 step 3, `black_mountain` pair)

| What | Where |
|---|---|
| Novac, series `fallout_nov_column_1..3`, 9 missions | `missions/Missions - Novac.txt` (new) |
| State of Utobitha, series `fallout_sou_column_1..3`, 8 missions | `missions/Missions - State of Utobitha.txt` (new) |
| Mission modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` |
| Loc | `localisation/missions/fallout_mission_novac_l_english.yml`, `fallout_mission_state_of_utobitha_l_english.yml` (new) |

Differences from §7:
- **Neither tag has flavour events**, so nothing reacts to existing content apart from the shared hooks.
- **Flashpoint `black_mountain`**: Novac wins by owning 268 or if Utobitha is gone. Utobitha owns 268 at start,
  so its side needs a fort there (or Novac gone). Novac's reaction is *Rangers on the Ridge* (fort in Novac,
  10 army tradition); Utobitha's is *Tabitha's Last Stand* (10 army tradition, 0 stability).
- **Novac column 2** is *Black Mountain* → *Ridge Watch* (20 army tradition). Column 3 is *Come Fly With Me*
  (allied with the Bright Brotherhood, its opinion ≥ 100, or it is gone; upgrades ghoul pops in the capital) →
  *Choose a Protector* (shared event `.30`, as Primm) → *Boone's Vigil*. If the Legion burned Nipton, Boone's
  Vigil needs 15 army tradition and no Legion protector, and gives a 10-year border-war CB on every Legion
  nation; otherwise it needs a fort in Novac. Capstone *Dino Town* (end).
- **Utobitha column 2**: *The Robot Rhonda* upgrades robot pops in the capital. *Raul* is the neutral title:
  *Raul's Escape* (Novac won: pay for new mechanics) or *Raul's Workshop* (268 at 6 development).
- **Enemies Everywhere**: 15% war score against Novac, the Legion or New Vegas, or at peace with 25 army
  tradition ("survive wars" can't be counted). Capstone *Utobitha Endures* (end) needs all three column ends.
- Mission counts: Novac 9 (design 10), Utobitha 8 (design 9).

---

## 16. Implementation status: Mojave Chapter (§8 step 3, `hidden_valley` pair)

| What | Where |
|---|---|
| Mojave Chapter, series `fallout_mct_column_1..3`, 10 missions | `missions/Missions - Mojave Chapter.txt` (new) |
| Event `.40` *The Elder's Choice* | `events/Mission - Mojave Pack.txt` |
| Mission modifiers (the role modifiers already existed from §10) | `common/event_modifiers/Mission - Mojave Pack.txt` |
| Loc | `localisation/missions/fallout_mission_mojave_chapter_l_english.yml` (new) |
| Fix: refusing *Hidden Valley Truce* (`.15`) gave New Vegas the CB on the Chapter; it now gives the Chapter the CB on New Vegas, as §10 says | `events/Mission - Hooks.txt` |

Differences from §7:
- **The Elder's Choice** fires event `.40`: *Lockdown* (`mission_role_bos_isolationist`, `hook_mct_lockdown`,
  +1 stability) or *Reconnect* (`mission_role_bos_outreach`, `hook_mct_outreach`, +50 diplomatic power). There is
  no tree swap; columns 1's next two missions branch on the role with neutral titles:
  *The Chapter's Path* (*Deepen the Bunker*: Hidden Valley at bunker depth 3, i.e. 15 development; or *Lost Hills*:
  allied with BOS, its opinion ≥ 100, or BOS gone) and *The Chapter's Strength* (*Hoard the Schematics*: 3 of 17
  energy/power/power-armour schematics via `calc_true_if`; or *Truce with the Republic*: at peace with the NCR and
  an NCR nation's opinion ≥ 50).
- **The Chapter already owns HELIOS One and both REPCONN sites**, so *Restart HELIOS One* needs 8 development there
  (unlocks `helios_solar_generator` if nobody has it, else +100 military power), and *REPCONN Salvage* needs a
  research lab at either site. *Operation Sunburst* needs the HELIOS, Laser Rifle, LAER or Gatling Laser schematic.
- **Offer `.15` is sent by a new first mission, *Scout the Strip*** (10 army tradition), so *Survive Mr. House* can
  be the asking mission. "Not at war for 10 years" can't be tracked; the Chapter wins Hidden Valley by owning it
  plus the truce, New Vegas gone, or a fort, 25 army tradition and peace with New Vegas. Reaction if New Vegas won
  first: *Lockdown Deepens* (fort in Hidden Valley, peace with New Vegas).
- *Paladins of the Mojave*: 30 army tradition and a power armour schematic or military tech 12. Capstone
  *Hidden Valley Endures* (end) needs all three column ends.
- Mission count: 10 (design 12).

---

## 17. Implementation status: Boomers (§8 step 3, `nellis`)

| What | Where |
|---|---|
| Boomers, series `fallout_boo_column_1..3`, 9 missions | `missions/Missions - Boomers.txt` (new) |
| Mission modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` |
| Loc | `localisation/missions/fallout_mission_boomers_l_english.yml` (new) |

Differences from §7:
- **No Boomers flavour events exist**; the tree connects only through the Nellis Contract (`.11`), NCR alliances and
  the `nellis` flashpoint.
- **The Boomers own Nellis AFB (1212) and the Nellis Array (1426) at start.** *Artillery Range* asks for a fort at
  the Array and 3 artillery.
- **The Nellis Question** is the neutral title. *Open Nellis* if the Nellis Contract was accepted, or the Boomers are
  allied with the NCR or members of the NCR faction: needs an alliance with New Vegas or the NCR (or NCR membership).
  If the `nellis` flashpoint is still open and the friend is the NCR, it sets the winner to NCR. Otherwise
  *Keep Them Out*: fort at Nellis AFB and 15 army tradition.
- **Raise the Lady**: Lake Mead (1110) is water, so it needs Hoover Dam (267) owned by the Boomers or an ally. This is
  easy once the Nellis Contract is accepted, since New Vegas owns the Dam at start. *Restore the B-29* needs 1000
  ducats (pays 750), not 2000: the Boomers start with two provinces. *The Lady Flies* (30% artillery, 25 army
  tradition) sets `hook_boomers_b29_raised` and gives a permanent siege and artillery bonus.
- **Explosive Ordnance**: `reward_schematic` only works with a scavenging focus flag set, so the mission rolls
  directly among the Minigun, Flamer, Incinerator and Megaloader schematic events (`fallout_schematic.14/.15/.16/.10`),
  skipping any already discovered; if all are taken it gives 150 military power.
- Capstone *Nellis Forever* (end) needs all three column ends.
- Mission count: 9 (design 11).

---

## 18. Implementation status: Goodsprings and Sloan (§8 step 3)

| What | Where |
|---|---|
| Goodsprings, series `fallout_gds_column_1..3`, 9 missions | `missions/Missions - Goodsprings.txt` (new) |
| Sloan, series `fallout_sln_column_1..3`, 8 missions | `missions/Missions - Sloan.txt` (new) |
| `goodsprings.0` option a (help the Courier) now sets country flag `gds_helped_courier` | `events/Flavour - Goodsprings.txt` |
| Mission modifiers | `common/event_modifiers/Mission - Mojave Pack.txt` |
| Loc | `localisation/missions/fallout_mission_goodsprings_l_english.yml`, `fallout_mission_sloan_l_english.yml` (new) |

Differences from §7:
- **Goodsprings col 1**: `goodsprings.0` fires at startup but set no flag, so a flag was added. *Ain't That a Kick in
  the Head* completes at once if Goodsprings helped the Courier (+15 prestige), else needs 50 ducats and 1 stability.
  *Doc Mitchell's Clinic*: Stimpak or Auto-Doc schematic, or pay 100. *Victor's Watch*: House is protector, ally or
  overlord, or the Securitron schematic; upgrades robot pops in Goodsprings.
- **Goodsprings col 2**: *Ghost Town Gunfight* (Powder Gangers gone, subject, 25% war score against them, or peace
  with a fort and 10 army tradition) → *Trudy's Saloon* (9 development or a marketplace) → *Goodsprings Militia*
  (police station or military camp, 3k manpower).
- **Goodsprings col 3**: *Choose a Protector* (shared `.30`) → *The Protector's Due* (a different modifier per
  protector) → capstone *Goodsprings Endures* (end).
- **Sloan col 1**: *Deathclaw Infestation* (90% army size, fort in Sloan) → *Clear the Quarry* (Quarry Junction 253,
  New Vegas's at start, owned by Sloan, an ally or its overlord; "NVG cleared it" has no flag) → *Back to Work*
  (Sloan at 8 development).
- **Sloan col 2** reads `sloan.1`'s flags: *Chomps' Crew* completes once the event has been decided (or Chomps no
  longer rules) and rewards the choice: `chomps_path_sln` (friends of the Khans), `wilkins_jas_rules` (Jas' bar),
  otherwise quarry crews. *Pitstop to New Vegas*: marketplace or highway in Sloan. *Crimson Caravan Contract*: the
  `crimson_caravans_marker` caravan in or next to the capital, or pay 200.
- **Sloan col 3**: *Choose a Protector* → capstone *Sloan Stands* (end).
- Mission counts: Goodsprings 9 (design 10), Sloan 8 (design 9).

---

## 19. Implementation status: the four Tree 2s (§8 step 4)
Scripted 2026-12-11. Validator: 0 errors on every file; full run 0 errors, 2 pre-existing warnings (LPN, CPY flags). Not tested in game.

| Tree | File | Missions | Potential |
|---|---|---|---|
| House Ascendant | `missions/Missions - New Vegas - House Ascendant.txt` | 16 (`NVA_`) | `mission_role_house_ascendant` |
| The House Endures | `missions/Missions - New Vegas - House Endures.txt` | 14 (`NVE_`) | `mission_role_house_endures` and not `house_ascendant` |
| New Homeland | `missions/Missions - Great Khans - New Homeland.txt` | 10 (`GKH_`) | `mission_role_khan_homeland` |
| Khan Confederacy | `missions/Missions - Great Khans - Khan Confederacy.txt` | 10 (`GKC_`) | `mission_role_khan_confederacy` |

Smaller than §3.2–§4.3 planned (22/20/20/20). The design columns are kept; each is 2–4 missions.

- **House Ascendant**: ends with *The Space Program* (needs all four other column ends; sets `hook_vegas_space_program`). *Recognition* gives 10-year border-war CBs on every NCR and Legion nation. *Neither NCR nor Legion*: no NCR/Legion nation owns a Nevada province. *Big MT*: TNK allied or subject, or own 1388 or 1392.
- **The House Endures**: *The Terms* fires `fallout_mission_mojave_pack.6`. Client (needs the Dam's owner at peace with NVG): NVG becomes its vassal, flags `nve_client` and global `hook_vegas_client`. Resist: flag `nve_resist`. Column 2 uses neutral titles and branches on `nve_client`. *The House's Due* on the resistance path is *Back in the Game*: own 267 → `hook_vegas_house_ascendant` and role `house_ascendant`; the potential excludes that role, so the tree swaps. *Freedom Bought* pays 5000 and calls `grant_independence` for any subject. Ends with *The Last Gamble* (modifier by path).
- **New Homeland**: the Go North option does not move the capital, so *Move the Camps* needs a capital in Idaho or Oregon. *Meet the Northern Tribes* counts allies and subjects with a capital in Idaho/Oregon (stand-in until `is_pnw_tribe` exists). Ends with *The Northern Khanate* (15 provinces in Idaho/Oregon).
- **Khan Confederacy**: *Great Basin Riders* needs 3 of BCA, BBN, BVS, MOW, NGH, RAD, WTO allied, subject or gone. *Bitter Springs Legacy* branches on the Tree 1 flags (massacred / NCR treaty / Legion allies / undecided). Ends with *The Great Khan*.
