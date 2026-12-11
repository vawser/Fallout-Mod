# Brainstorm: Mission Trees

Status: ideas only, nothing implemented.

**Goal: every nation gets its own unique mission tree eventually** (357 registered tags). Generic
becomes a fallback only. Work starts with NCR and Caesar's Legion, designed together:
see [Design - Mission Trees - NCR and Legion.md](Design - Mission Trees - NCR and Legion.md). Build conventions are in `03_mod_events_decisions_missions.md` §1.3.
Missions are `missions/Missions - <Tag>[ - <Branch>].txt`, events `events/Mission - <Tag>.txt` with
namespace `fallout_mission_<tag>`.

## Where things stand

| Tree | State |
|---|---|
| Generic (3 columns: admin / diplo / military) | Live, mostly vanilla-style goals (income, subjects, navy, trade node) |
| Enclave Core + Purist / Reformist branches | Live, 5 columns each. This is the only branching tree |
| NCR | 5-column skeleton, **fully commented out** (`fallout_ncr_democracy_in_crisis` is the only named mission) |
| Caesar's Legion | 5-column skeleton, **fully commented out** (targets Palo Verde, Bloomfield, Goffs, Arizona, New Vegas, El Medio, Caborca) |
| Everyone else (~350 tags) | Generic tree only |

NCR and Legion are being redesigned together from scratch (the drafts are reference only).

---

## 1. Rewards that use the mod's own systems

Most vanilla trees pay out in mana, claims and modifiers. This mod has its own systems that rewards can
use instead, so they feel like Fallout:

| System | Mission goal | Mission reward |
|---|---|---|
| Schematics (§2.4) | Own schematic X; complete a heist | Grant a schematic; protection against schematic loss for a time |
| Pops (§2.1) | Have N provinces with `pop_<type>_high` | `upgrade_pop` in the region; free pop attraction; change administration |
| Caravans (§2.2) | Have N caravans active / reach trade income from caravans | Extra caravan slot, cheaper shop |
| Scavenging (§2.3) | Run N expeditions | Better scavenging tables, reveal a Vault Discovery |
| Doctrines (§2.5) | Adopt a doctrine | Unlock a faction-only doctrine |
| National Policies (§2.6) | Allow/forbid slavery, chems, gambling | Policy-specific modifiers; the mission branch depends on the choice |
| Nuclear Program (§2.7) | Reach program stage N | Advance a stage; one free strike |
| Bunker System (§2.14) | Hold N bunkers | Extra hold, bunker upgrade |
| Primitive Reforms / Cults | Pass reform N | Free reform, cult pick |
| NCR Faction (§2.10) | N members in the bloc | Bloc-wide modifier |

**Branching pattern.** Enclave Core picks between Purist and Reformist using a flag. Reuse that pattern
for any faction with an obvious fork in its story (BoS isolationist vs outreach, Legion successor,
New Reno's four families).

**Contested missions.** One "flashpoint" goal shared by several tags, where whoever finishes it first
gets the big reward and the others get a "lost the race" modifier or event. Good flashpoints:
**Hoover Dam** (NCR, Legion, New Vegas, Boomers via Yes Man), **Lost Hills archives**, **Mariposa
Military Base** (FEV), **Sierra Madre**.

---

## 2. Faction trees

> 2.1 and 2.2 are early notes. The current NCR and Legion design is in the Design doc linked above.

### 2.1 New California Republic (NCR)
Five columns, one each for the Republic, the frontier, the economy, the military and diplomacy.

- **Republic**: *Shady Sands Charter* → *Hold Elections* (uses the Election system) → *Democracy in
  Crisis* (already named: pick Kimball-style militarist or Tandi-style reformist) → *Congressional
  Supremacy*.
- **Frontier**: *Secure the Boneyard* → *Cross the Mojave* → *Hoover Dam* (contested) → *Bitter
  Springs* (choose: punish the Khans, or make reparations and annex them peacefully).
- **Economy**: *Brahmin Barons* (estate loyalty) → *Crimson Caravan Charter* (Caravans) → *Gold
  Reserve Crisis* (choice between a printing-money inflation path and a hard-currency path) → *Water
  Rights*.
- **Military**: *Desert Rangers Merger* → *Ranger Veterans* (unlock an elite unit or doctrine) → *NCR
  Heavy Troopers* (needs a power armour schematic, so it ties into BoS conflict).
- **Diplomacy**: *Grow the Faction* (NCR Faction bloc, §2.10) → *Annex Vault City* / *Annex New Reno* →
  *Brotherhood War* (Lost Hills is the target; the reward is captured schematics).

### 2.2 Caesar's Legion (CAE)
- **Conquest of the 86 Tribes**: a chain of absorb missions using the tribal tags already on the map
  (Blackfoot, Twisted Hairs, Kaibabs, Sorrows…). The reward is `pop_legion` replacing `pop_tribal`
  (cultural erasure as a mechanic).
- **Fortification Hill** → **Cottonwood Cove** → **Hoover Dam** (contested) → **Mars' Day**.
- **Frumentarii**: spy networks on NCR and New Vegas, followed by an assassination (Assassination
  system).
- **Succession**: ties into Legion Turmoil / Legion Ruler. *Name an Heir* → if Caesar dies without
  one, Turmoil fires; with one, the Lanius or Vulpes-style successor gets a modifier.
- **Slave Economy**: requires slavery allowed; *Paradise Falls trade* style links with slaver tags;
  rewards are pop expulsion/decimation without the stability hit.

### 2.3 Brotherhood of Steel (BOS, plus chapters MCT, BEC, BMW, VBO, VB1)
Core tree for all chapters, with an early fork:

- **Codex** (Adherence system): *Recover the Codex* → split into **Isolationist** (tech hoarding:
  schematic heists against neighbours, bonuses from bunker holds, no recruitment of outsiders) or
  **Outreach** (Lyons style: recruit wastelanders, protect settlements, pop happiness).
- **Technology Recovery**: a run of "own schematic X" missions, each paying out a better one.
- **Bunker Network**: hold N bunkers → *Prydwen-scale airship* (a late-game power projection
  modifier) or *Liberty Prime* for East Coast (a big one-off army modifier).
- **Chapter-specific capstones**: Mojave (*Hidden Valley Bunker Lockdown* vs *Reconnect with Lost
  Hills*), East (*Project Purity*), Midwest (*Reclaim the Robots*, ties to robot pops).

### 2.4 New Vegas (NVG) — Mr. House
- **The Strip**: *Securitron Army* (robot pops on the capital) → *Platinum Chip* (contested with
  Benny/the Courier tags) → *Lucky 38 Launch* (late game, uses the Nuclear Strike system as a missile
  defence or counter-strike).
- **The Three Families**: Omertas, Chairmen and White Glove Society as estates or vassals. Keep all
  three loyal, or purge one.
- **Gambling Empire**: requires gambling allowed; casino income goals; reward is caravan income.
- **Independence**: Hoover Dam (contested); *Neither NCR nor Legion* (beat both in a war).

### 2.5 New Reno (four families)
Fork at the start: back the **Mordinos** (chems: narcotics policy), **Wrights** (go legitimate:
stability and admin), **Bishops** (politics: NCR ties, diplomacy) or **Salvatores** (Enclave
weapons: requires an Enclave relation, energy weapon schematics). Shared column: *Golden Gloves*
(boxing events), *Stables* (cars or caravans), *Become the Biggest Little City*.

### 2.6 Shi (SHI) and the San Francisco cluster
- *Emperor's Mandate* → *Shi Science* (schematics, synth or robot research) → *The Oil Rig Question*
  (Enclave relations).
- Rivals: **Hubologists** (HUB: the spaceship launch is a contested goal), **Lo Pan / Yakuza**
  (crime war), **Chinese Remnant** (unify Chinese tags into one formable).

### 2.7 Great Khans (GRK)
- Nomad column: *Red Rock Canyon*, *Chem Trade* (narcotics policy, links with New Reno or Fiends).
- Fork: **Ally with the Legion** (become a Legion subject but keep autonomy for a time) or **Go
  North** to Oregon (migrate the capital: a free relocation, a new homeland region).
- Capstone: *Avenge Bitter Springs*, a war against NCR with a revenge casus belli.

### 2.8 Capital Wasteland group (MEG, RIV, LLL, PAF, V11, BIG, FAM)
A shared regional tree, with tag-specific capstones:

- **Megaton**: *Disarm the Bomb* (stability, settlement growth) vs *Detonate* (fires the Nuclear
  Strike system on yourself; Tenpenny-style, so it really belongs to a rival tag).
- **Rivet City**: *Science Lab* → Project Purity (contested with BEC).
- **Little Lamplight**: *No Mungos Allowed* (children's government; unique reform), *Big Town
  Exodus*.
- **Paradise Falls**: the slaver tree (slavery policy, raids, pop expulsion).
- **Vault 101**: *Open the Vault* vs *Stay Sealed*.

### 2.9 Zion / Honest Hearts tribes (Sorrows, Dead Horses, White Legs)
- **Sorrows**: *Flee or Fight* (the Joshua or Daniel route: hide and migrate, or militarise).
- **Dead Horses**: *Joshua Graham's Crusade* (religion fervour, war against White Legs).
- **White Legs**: *Earn the Legion's Favour* (a Legion relation goal; reward is becoming a Legion
  tribute state with bonuses) → *Raze Zion*.

### 2.10 Smaller flavour trees (3 columns each, cheap to make)
- **Vault City (VAU)**: *Citizenship Laws*, *Gecko Power Plant* (contested with Gecko: ghoul pops,
  fix the plant or take it), *Vault City Medicine*.
- **Boomers (BOO)**: *Restore the B-29* (raise it from Lake Mead), *Artillery Range* (a defensive
  modifier), *Open Nellis*.
- **Jacobstown (JAC)**: *Cure for Nightkin* (super mutant pops stability), *Marcus' Haven*.
- **Necropolis (NEC)**: ghoul haven, *Water Chip* (contested with the Vault 13 lore tag if one
  exists), *Glow Pilgrimage*.
- **Skynet (SKY)**: robot pops everywhere, *Big MT Uplink*, *Upload to a New Body*.
- **Goodsprings / Primm / Novac**: one shared "Mojave Towns" tree: *Hire a Sheriff*, *Survive the
  Powder Gangers*, *Join a Great Power* (the reward is picked by which power you join).

---

## 3. Scaling to a unique tree for every nation

354 tags (242 on the map at start, 112 formable or releasable; see `Coverage - Mission Trees.md`) is too many to write one at a time with no structure. The plan is to make each tree unique
in its content but cheap to build, by sharing infrastructure and building in **regional packs**.

### 3.0 Depth rule (all trees)
A tree is at most **6–8 tiers** deep (`position` 1–8). At the last tier it either **ends**, or its
final mission **swaps to a new tree** (`swap_non_generic_missions`, as Enclave does) tied to a major,
thematically fitting change for the nation: a war decided, a government change, a formable, a
succession. Long national stories are a chain of trees, not one deep tree. The "Size" column below
counts all missions in a tree, not depth.

### 3.1 Tree sizes (classes)

| Class | Who | Size | Unique content |
|---|---|---|---|
| **1. Great power** | NCR, CAE, ENC, BOS, NVG, SHI, New Reno, Vault City, GRK, BEC… (~15) | 5 columns, 25–35 missions, a chain of trees | All of it |
| **2. Regional power** | Chapter, big town or big tribe (~60) | 4–5 columns, 15–20 missions | 3+ columns unique, can reuse 1–2 regional columns |
| **3. Minor** | Small towns, gangs, small tribes (~280) | 3 columns, 8–12 missions | At least 1 column fully unique; the rest is a regional column tuned to the tag |

A "regional column" is written once per pack (e.g. *The Mojave Towns*, *Arizona Tribes*) and has
`potential` for several tags. It mentions real neighbours, so it still reads as unique, while the
fully unique column carries the tag's own story.

### 3.2 Regional packs
A pack is a set of neighbouring tags whose trees reference each other (like NCR and Legion). Build a
pack together so its cross-links are designed once. Confirmed 2026-12-11 from the coverage report
(`Coverage - Mission Trees.md`, which lists every tag per pack). Numbers are tags on the map at start;
formable and releasable tags are listed in the report under their region.

1. **Mojave War** (2): NCR, CAE. *(Trees 1-3 and offer events scripted)*
2. **Mojave** (13): NVG, GRK, BOO, MCT, JAC, PRI, GDS, NOV, SLN, POW, FIE, DRG, SOU. (RNC moved to Northern California, 2026-12-11.)
3. **Arizona and the Legion's tribes** (10): SUN, TWH, SOJ, KAI, RID, BKF, HAN, FRE, HID, MAL (HID and MAL moved from Mountain West, 2026-12-11; scripted 2026-12-11: `Design - Mission Trees - Arizona Pack.md`). They get a
   "resist or submit" column tied to the Legion tree.
4. **Zion** (8): BRK, EHT, CLI, DED, BKA, RPC, WLS, SOR. Scripted 2026-12-11: `Design - Mission Trees - Zion Pack.md`.
5. **Great Basin** (10): BCA, BBN, BVS, MOW, NGH, RAD, WTO, SKY, and the Divide's Marked Men
   (GD1, GD2). Northern Nevada raiders and tribes, split off the Mojave pack.
6. **Core California** (6): FOA, BOS (Lost Hills), NEC, BBR, MAR, SPL, plus SHA and the NCR states
   when released. They get "join the Republic or stay independent".
7. **Northern California** (14): NRN, DEN, VAU, DMT, ARR, VIP, WND, RTS, WSK, GEC, MOD, SLG, VB1, RNC (the Renewal Cult, next to Gecko).
8. **San Francisco** (5): SHI, YAK, HUB, ST1, VBO (LPN when released).
9. **Capital Wasteland** (25): BEC and the Capital Wasteland towns (mostly 1-province Class 3), Enclave links.
10. **Enclave rework** (1): already has trees; refit to the shared library and cross-links.
11. **Outer regions**, one pack per region group in the report: Mountain West (19), Texas (20),
    Plains (15: IL, MO, KS), Appalachia (9: WV, KY, OH, IN), Deep South (15: LA, MS, AL, AR),
    Southeast (14: GA, FL, TN, Carolinas), East Coast (14), Commonwealth (21), Mexico (9, with Baja),
    Pacific Northwest (8), and the small groups (Big MT, Canada, Caribbean: 2 each).

### 3.3 Shared infrastructure (build once, during the NCR/Legion work)
- **Mission library**: extend the existing `common/scripted_triggers/Triggers - Missions.txt`
  (already has `has_<type>_missions`, `is_west_coast` etc., `not_in_mission_cooldown`) and
  `common/scripted_effects/Effect - Missions.txt` (`execute_event_in_N_years`,
  `trigger_mission_cooldown`) with parameterised helpers (e.g. "own all of
  area X or have a subject own it", "grant schematic X", "upgrade pops in region X", "claim area X",
  "fire reaction event in tag Y"). Missions become short calls to these helpers.
- **Cross-tree flags**: one naming convention so any tree can react to another:
  - Global flag `mission_<TAG>_<mission_short>` when a mission that matters to others completes.
  - Global flag `flashpoint_<name>_<TAG>` when a contested goal is won (e.g.
    `flashpoint_hoover_dam_CAE`).
  - Country flag `<TAG>_<event>` for local branch state.
- **Act swaps**: Enclave already switches branch with a modifier in `potential` plus
  `swap_non_generic_missions = yes` (`events/Mission - Enclave.txt:78`). Every tree that reaches its depth limit uses the same
  pattern for "acts" (pre-war, war, outcome).
- **Generic as fallback**: give the generic series `potential = { has_unique_mission_tree = no }`, a
  scripted trigger that lists every tag with its own tree. Released and formed tags without a tree
  still get something.
- **Cross-pack hooks**: one `is_<faction>` trigger per faction in
  `Triggers - Mission Hooks.txt` (role modifiers, falling back to tags), `hook_<faction>_<what>`
  global flags as outbound signals, and offer events (`fallout_mission_hooks`) for requests between
  trees. New packs connect by filling these in, never by editing finished trees. Defined in the
  NCR/Legion design §12.
- **Formables and tag switches**: `Effect - Country Switch.txt` has a mission swap
  (`apply_tag_switch_effect`), but every formable decision has it commented out. Rule: a tree that
  can outlive a tag change keys its `potential` to a permanent **role modifier**, not a tag, and
  cross-tree checks find rivals by role (see the NCR/Legion design §11.2). Regional tags and
  formables need trees too: count them in the coverage report.
- **Icons**: a small shared icon set per theme (war, trade, tech, tribe, vault) so new trees don't
  wait on art.

### 3.4 Tracking
**Built:** `.Claude/Tools/CoverageReport` writes `.Claude/Plans/Coverage - Mission Trees.md`. On the
map at start: Class 1 **13**, Class 2 **54** (7-14 provinces), Class 3 **175** (1-6). 3 tags have a tree
(NCR, CAE, ENC). The PdxValidator checks below are not done yet.

Build a C# tool in `.Claude/Tools/` that writes a **coverage report**: every registered tag with its
capital region, tech group, government, start size, pack, class, and whether it has a tree. This gives
the real pack lists and shows progress. It could also be added to PdxValidator as a check
(missing tree, missing loc for a mission, a `required_missions` pointing at nothing).

### 3.5 Archetype ideas (now building blocks, not end states)
These no longer stand in for unique trees. They become regional columns or inspiration:

- **Tribal**: *Totem Ancestors* (Cults), *Primitive Reforms 1–3*, *Raid the Settlers*, *Forge a
  Confederation*, *Meet the Outside World* (embrace or reject technology).
- **Raider**: *Chem Supply*, *Raid Caravans*, *Slave Pens*, *Gang War*, *Raider Kingdom*.
- **Settlement**: *Clean Water*, *Food Security*, *Walls*, *Town Charter*, *First Caravan*,
  *Find a Vault*, *Join a Great Power*.

---

## 4. Suggested order

1. **Mojave War pack (NCR + CAE)**: Tree 1, Tree 2 (outcome pairs + Cold Front) and Tree 3 (follow-ons) scripted. Built with the shared library, flag convention and act swaps as
   part of it.
2. **Coverage report tool** (built, see 3.4); pack lists confirmed (3.2).
3. **Generic fallback** wired to `has_unique_mission_tree` (done 2026-12-11; the coverage report checks the list).
4. **Mojave pack** (designed: `Design - Mission Trees - Mojave Pack.md`), then **Arizona tribes**, **Zion** and **Great Basin** (they react to NCR/Legion flags directly).
5. **Core California** and **Northern California** (react to NCR).
6. Remaining packs, Class 1 nations first in each.

## Open questions

- Contested missions: hard lock (others lose the mission) or soft (others get a weaker version)?
- Is there budget for new mission icons, or should trees reuse the existing `z_fallout_missions.gfx`
  icons?
- Class 3 minimum: is "1 unique column + regional columns" unique enough, or should every tree be
  fully unique?
