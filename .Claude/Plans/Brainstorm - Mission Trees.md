# Brainstorm: Mission Trees

Status: ideas only, nothing implemented. Build conventions are in `03_mod_events_decisions_missions.md` §1.3.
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

The quickest wins are finishing the NCR and Legion drafts and replacing the generic tree with one that
uses the mod's own systems.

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

### 2.1 New California Republic (NCR) — finish the draft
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

### 2.2 Caesar's Legion (CAE) — finish the draft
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

## 3. Archetype trees for the long tail

Roughly 350 tags currently only see the generic tree. Two or three archetype trees, picked through
`potential` on technology group or government, would cover most of the map at once.

### 3.1 Tribal tree (tech group tribal; government using Primitive Reforms)
- *Totem Ancestors* (Cults: pick a cult) → *Pass Primitive Reform 1–3* → *Sacred Ground*.
- *Raid the Settlers*: raiding and loot; reward is a pop tribal upgrade.
- *Forge a Confederation*: absorb N tribal neighbours → a regional formable.
- *Meet the Outside World*: a choice to embrace technology (switch tech group) or reject it (a stacking
  tribal bonus).

### 3.2 Raider tree (Fiends, Powder Gangers, Vipers, Jackals…)
- *Chem Supply* (narcotics allowed) → *Raid Caravans* (hostile caravan interactions) → *Slave
  Pens*.
- *Gang War*: beat a neighbouring raider tag → *Raider Kingdom* (a reform that turns you into a
  settled state, which leads into the Settlement tree).

### 3.3 Settlement / wasteland town tree (the new default, replacing Generic)
- **Survival**: *Clean Water* → *Food Security* → *Walls* → *Town Charter*.
- **Commerce**: *First Caravan* → *Trade Post* → *Caravan Company*.
- **Salvage**: *First Expedition* → *Pre-War Ruins* → *Find a Vault* (Vault Discoveries events).
- **Defence**: *Hire Mercenaries* → *Adopt a Doctrine* → *Power Armour Squad* (schematic).
- **Destiny**: join a great power (NCR Faction, Legion tribute, BoS protectorate) or form a regional
  tag (System - Regional Tags).

---

## 4. Suggested order

1. **NCR** and **Legion**: skeletons already exist and both use Hoover Dam, the first contested goal.
2. **Settlement tree** to replace Generic, so every minor tag gets Fallout-flavoured goals.
3. **Tribal** and **Raider** archetypes: very many tags covered for the work of two trees.
4. **Brotherhood of Steel** (one core tree, several chapters).
5. **New Vegas**, **New Reno**, **Shi**, then the smaller flavour trees.

## Open questions

- Should the archetype trees **replace** Generic for matching tags, or sit **beside** it in the free
  columns? (Enclave uses all 5 slots.)
- Contested missions: hard lock (others lose the mission) or soft (others get a weaker version)?
- Is there budget for new mission icons, or should trees reuse the existing `z_fallout_missions.gfx`
  icons?
