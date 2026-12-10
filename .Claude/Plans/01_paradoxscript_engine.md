# 01 — ParadoxScript as EU4 Reads It (engine reference)

Grounded in base game **1.37.5** at `F:\SteamLibrary\steamapps\common\Europa Universalis IV`
(read-only, abbreviated `<GAME>` below) and the game-generated docs shipped in this mod at
`# Development/script_docs/` (~1.35; abbreviated `<DOCS>`). Anything not confirmed in those files is
marked **(unverified)**.

**Verify-before-use rule:** before using any trigger/effect/modifier/scope keyword, grep
`<DOCS>/triggers.txt`, `effects.txt`, `modifiers.txt`, `scopes.txt`, or the base game folders. A
misspelled key is usually *silently ignored* (or merely logged), not a crash.

**Testing rule for this project:** we never launch the game ourselves. Testing = write down steps for
the user to run, tell them what to look for in `error.log` / `game.log`, and add temporary
`log = "..."` lines whose output they can paste back (see §9).

---

## 1. Syntax

### 1.1 Basics
```
key = value                 # assignment / trigger check / effect call
key = { ... }               # block (clause)
# comment to end of line    # only line comments; no block comments
```
- Whitespace/newlines are insignificant; `a = 1 b = 2` on one line is fine. Tabs and spaces both
  appear in base files.
- Keys are case-sensitive for most database keys (`ROOT`/`Root` both appear for scopes in script;
  loc uses `[Root.GetName]`). Keep the casing base files use.
- Strings: bare tokens (`name = my_modifier`) or quoted (`name = "my_modifier"`). Both work for
  keys; quotes are needed when the value contains spaces (`has_dlc = "Res Publica"`) or special chars.
- Booleans: `yes` / `no`.
- Numbers: ints and floats (`factor = 0.8`, `add_stability = -1`). Durations in days are ints
  (`duration = 5475`, `-1` = permanent for modifiers).
- Dates: `yyyy.m.d`, no zero padding required — e.g. `completed_by = 1453.5.30`
  (`<GAME>/missions/Ottoman_Missions.txt`), history dates `1444.11.11 = { ... }`.
- Lists: whitespace-separated values inside a block, e.g. `required_missions = { a b }`,
  `events = { flavor_got.1 flavor_mos.1 }` (`<GAME>/common/on_actions/00_on_actions.txt`).
- Repeated keys are allowed and meaningful (multiple `option = {}`, multiple `which =` in variables,
  several `if = {}` in sequence).

### 1.2 Comparisons — `=` means "at least" for numeric triggers
EU4 numeric triggers use `=` as **>=**. "Less than" is written `NOT = { x = N }`. Evidence: base
events use `NOT = { republican_tradition = 50 }` (`<GAME>/events/Republics.txt`), and there are ~450
instances of `NOT = { stability = N }`-style checks in `<GAME>/events`, while **zero** base script
lines use `<`/`>` on a trigger. So:
```
stability = 1                      # stability >= 1
NOT = { stability = 1 }            # stability < 1  (i.e. <= 0)
num_of_cities = 5                  # at least 5 cities
check_variable = { which = x value = 3 }        # x >= 3
NOT = { check_variable = { which = x value = 3 } }  # x < 3
```
- Equality checks for non-numeric values (tag, religion, culture, flags) are exact matches.
- `<` / `>` operators: **(unverified)** in EU4 triggers; base game never uses them. Do not use.
- `>=`, `<=`, `!=`: not used anywhere in base script. Do not use.
- Exact equality on a number: combine `x = N` with `NOT = { x = N+1 }` (or a small epsilon for floats).

### 1.3 `@` — NOT script constants in EU4
EU4 does **not** use `@name = value` constants or `@[ ]` inline math (those are CK3/Stellaris/HOI4);
there are no top-level `@var =` lines anywhere in `<GAME>/common`, `events`, `decisions`,
`missions`, `interface`. **(unverified that the parser rejects them; just don't use them.)**

The `@` that EU4 *does* use:
- **Flag/name suffixing with a scope**: `set_country_flag = got_invasion_cb_fabricated_by_@ROOT`
  expands to the scope's tag (`<DOCS>/effects.txt` line 70: "Flag strings can be appended with
  scopes or event targets: flag_@ROOT, flag_@event_target:name"). Base examples:
  `states_general_abolished_@ROOT`, `dan_a_new_king_from_the_nobles_estate_from_@FROM`. Also
  `exile_ruler_as = name_@ROOT`.
- **Loc flag icon**: `@TAG` in localisation shows that country's flag (tags only, not ROOT).

### 1.4 Parameterized scripted effects/triggers (`$PARAM$`, `[[PARAM] ...]`)
Defined in `common/scripted_effects/*.txt` / `common/scripted_triggers/*.txt`. A parameter is
textually substituted wherever `$NAME$` appears (keys **or** values, even as a scope):
```
# <GAME>/common/scripted_effects/00_scripted_effects.txt
add_or_extend_province_modifier_effect = {
	if = {
		limit = { has_province_modifier = $MODIFIER$ }
		extend_province_modifier = { name = $MODIFIER$ duration = $DURATION$ }
	}
	else = {
		add_province_modifier = { name = $MODIFIER$ duration = $DURATION$ }
	}
}
# call site:
add_or_extend_province_modifier_effect = { MODIFIER = my_mod DURATION = 365 }

$LOOTER$ = { ... }      # param used as a scope (same file, add_loot_from_province_effect)
```
Calling with no params: `my_effect = yes`. Param names are case-sensitive and must match exactly
(`$type$` vs `$TYPE$` are different; base uses both styles).

**Conditional blocks** `[[PARAM] ... ]`: content is included only if `PARAM` was passed (any value):
```
# 00_scripted_effects.txt ~line 500
[[no_defined_leader]
	spawn_rebels = { size = 3 type = $type$ }
]
[[leader]
	spawn_rebels = { size = 3 type = $type$ leader = $leader$ leader_dynasty = $leader_dynasty$ }
]
# 00_scripted_triggers.txt ~line 2026: has_completed_idea_group_of_category = { [[adm_ideas] ...] [[dip_ideas] ...] }
# call: has_completed_idea_group_of_category = { mil_ideas = yes }
```
- `[[!PARAM] ... ]` (include-if-NOT-passed): **not used anywhere in base 1.37.5** → **(unverified)**
  for EU4. Avoid; pass an explicit flag param instead.
- `$PARAM|default$` default values: not used in base → **(unverified)**; avoid. (In *localisation*,
  `$WHERE|Y$` is a different thing: colour formatting, see §7.6.)
- Crash risk (`<DOCS>/misc/ctds.txt`): an unclosed `$input` or a malformed `[`…`]` conditional causes
  a stack overflow CTD during "Loading Databases".
- Scripted triggers: call as `my_trigger = yes`. `my_trigger = no` does **not** work — use
  `NOT = { my_trigger = yes }` (`<DOCS>/triggers.txt`, end of "Trigger - Script").

---

## 2. File loading and overriding

### 2.1 How a mod overlays the game
- Mod files live at the same relative paths as the game (`common/...`, `events/`, `decisions/`,
  `missions/`, `localisation/`, `interface/`, `gfx/`, `history/`, `map/`).
- **Same relative path + same filename = full replacement** of that base file. Partial merges of a
  file do not happen.
- **`replace_path="folder"`** in the `.mod`/`descriptor.mod`: the game ignores *every* base file in
  that folder (non-recursive — subfolders need their own line **(unverified)**) and loads only the
  mod's. This mod's `descriptor.mod` replace_paths almost all of `common/*` (incl.
  `scripted_effects`, `scripted_triggers`, `on_actions`, `event_modifiers`, `static_modifiers`,
  `triggered_modifiers`), plus `events`, `decisions`, `missions`, `customizable_localization`,
  `history/*`, `gfx/flags`, `music`. Consequence: **base-game scripted effects/triggers, events and
  modifiers do not exist in this mod unless the mod re-defines them.** Never assume a vanilla
  `*_effect` or event ID is available — grep the mod.
- Folders NOT replaced (e.g. `interface`, `localisation`, `common/defines`, `map`, most `gfx`) are
  merged: base + mod files both load, mod same-named files replace base ones.
- Hard-coded keys the engine expects (static modifiers, defines, some on_actions) must still exist
  when you replace a folder: "Missing static modifiers expected by code will print to the errorlog"
  (`<GAME>/common/static_modifiers/00_static_modifiers.txt` header), and missing static modifiers can
  CTD on "Play" (`<DOCS>/misc/ctds.txt`).

### 2.2 Load order and duplicates
- Files in a folder load in **alphabetical (byte/ASCII) order** (digits < uppercase < lowercase), hence
  base `00_` / `01_` / `99_` prefixes (`<GAME>/common/scripted_effects/00_scripted_effects.txt`,
  `01_scripted_effects_for_*.txt`; `<GAME>/missions/00_Generic_missions.txt` … `99_Hansa_Missions.txt`).
  Name a file `zz_` / `00_` to load it after / before others **(order verified by naming convention;
  exact collation of mixed case/spaces unverified)**.
- **Duplicate keys across files — behaviour varies by database and is not documented in the base
  files. Treat as (unverified) and avoid duplicates entirely.** Community knowledge:
  - Events: a duplicate event ID is an error (logged); which definition wins is unreliable. Keep IDs
    unique per namespace.
  - Most `common/` databases (modifiers, ideas, reforms, decisions…): commonly the *last loaded*
    definition wins for some types and the *first* for others. Don't rely on either.
  - Scripted effects/triggers: one definition per name; duplicates logged **(unverified)**.
  - on_actions: EU4 has a single `00_on_actions.txt`; two blocks with the same `on_xxx` name do not
    merge reliably **(unverified)** → edit the one file.
  - Localisation: a duplicated key is logged; to override a base key reliably either replace the base
    file by same filename (this mod ships `localisation/EU4_l_english.yml`, same name as base) or put
    the file in `localisation/replace/` (community-documented; **unverified here** — base has no
    `replace/` folder).
- Localisation may live in subfolders: this mod uses `localisation/events/`, `localisation/missions/`,
  etc. File names must end `_l_<language>.yml` (e.g. `fallout_event_big_mt_l_english.yml`).

### 2.3 Encodings (checked from actual bytes)
| File type | Encoding | Evidence |
|---|---|---|
| `.yml` localisation | **UTF-8 with BOM** (`EF BB BF` then `l_english:`) | `<GAME>/localisation/00_lanfang_l_english.yml`, mod `localisation/events/*.yml` |
| `.txt` script (events, common, decisions, missions) | **Windows-1252 (ANSI)**; most are pure ASCII | `file` reports ASCII / ISO-8859 for nearly all base scripts |
| `.gui` / `.gfx` | ASCII | |

- A loc file without the BOM, or saved in ANSI, is not read / shows garbage **(BOM requirement is
  standard community knowledge; bytes verified)**.
- Script files must **not** have a BOM; non-ASCII text in script (names in `define_advisor`,
  `set_saved_name`, history) must be Windows-1252 bytes. A handful of base files are UTF-8 without BOM
  (`events/Dynastic.txt`, `events/Tengri.txt`) — accidental, not a pattern to copy.
- Line endings are normalised by Git (`.gitattributes` `* text=auto`); don't convert by hand.

---

## 3. Scopes

### 3.1 Scope keywords (`<DOCS>/scopes.txt`)
| Keyword | Meaning |
|---|---|
| `ROOT` | The object the event/decision/mission/on_action runs for (event: the receiver). |
| `THIS` | Current scope (rarely written; implicit). |
| `PREV` | The scope before the last scope change. |
| `FROM` | The "sender": the scope that fired this event / the other party in on_actions. |
| `<TAG>` | `FRA = { ... }` — that country. |
| `<province id>` | `151 = { ... }` — that province. |
| `<area>/<region>/<superregion>/<continent>` | e.g. `france_region = { ... }` — iterates **all** provinces in it (effect) / requires all (trigger) **(semantics unverified; prefer `every_province = { limit = { area = x } }` when unsure)** |
| `event_target:name` | A saved event target (§3.4). |

- `PREVPREV` / `FROMFROM` chains: **not used in base 1.37.5** (`PREV_PREV` appears only inside
  identifiers). Treat as **(unverified)** — use `save_event_target_as` instead.
- `FROM:var` / `ROOT:var` are used in *variable* references only (`variable:FROM:ruler_culture`), not
  as scope changes.
- `on_actions` document their ROOT/FROM per hook in comments, e.g. `# FROM = Previous Emperor, ROOT =
  New Emperor`, `# THIS = Province, FROM = Country` (`<GAME>/common/on_actions/00_on_actions.txt`).
  Always read the comment above the hook.

### 3.2 Scope-changing links
Country → `capital_scope`, `home_trade_node`, `emperor`, `overlord`, `colonial_parent`,
`crusade_target`, `revolution_target`, `papal_controller`.
Province → `owner`, `controller`, `area` (iterates the area), `sea_zone`.
Unit → `unit_owner`, `home_province`.
```
capital_scope = { add_base_tax = 1 }       # from a country
owner = { add_prestige = 5 }               # from a province
```
In *triggers*, `owner = { ... }` checks the owner; `owned_by = ROOT` compares.

### 3.3 Iterators: `every_` / `random_` (effects) vs `any_` / `all_` (triggers)
- Effects: `every_X = { limit = { <triggers> } <effects> }`, `random_X = { limit = {...} ... }`.
  `every_X` also accepts `random = yes amount = 2` to pick N.
- Triggers: `any_X = { <triggers> }` (at least one), `all_X = { <triggers> }` (all). No `limit` in
  triggers — the contents *are* the condition.
- **Do not use `any_` in an effect block or `every_` in a trigger** — wrong context = ignored/error.
- Common ones (full list `<DOCS>/scopes.txt`): `every/random/any/all_` + `country`, `ally`,
  `known_country`, `neighbor_country`, `subject_country`, `rival_country`, `enemy_country`,
  `war_enemy_country`, `owned_province`, `core_province`, `province`, `neighbor_province`,
  `area_province`, `province_in_state`, `trade_node`; `random_owned_area`; `any_army`.
- `calc_true_if = { all_owned_province = { has_terrain = marsh } amount = 2 }` counts matches
  (`<DOCS>/triggers.txt`).

### 3.4 Event targets
```
save_event_target_as = my_prov            # lives for the current event chain
save_global_event_target_as = Emperor     # lives until cleared (base on_startup does this)
event_target:my_prov = { add_unrest = 5 }
has_saved_event_target = my_prov          # trigger
clear_global_event_target = Emperor
```
- Event (non-global) targets pass along to events fired from this one ("event chain"); they do not
  survive across unrelated events.
- `goto = event_target_name` in an event option zooms to a saved province (base: `goto =
  angry_eyalet_capital`), `goto = ROOT` in a province event.
- Loc can reference them: `[my_prov.GetName]` **(form widely used in mods; verify in-game)**.

---

## 4. Triggers, effects, control flow

### 4.1 Trigger blocks vs effect blocks
- **Trigger contexts** (read-only checks): `trigger`, `potential`, `allow`, `limit`, `ai_will_do`/
  `ai_chance` `modifier`s, `mean_time_to_happen` modifiers, mission `trigger`, `provinces_to_highlight`.
- **Effect contexts** (do things): `immediate`, `option`, `after`, decision `effect`, mission `effect`,
  on_action bodies, scripted effects, triggered-modifier `on_activation`/`on_deactivation`.
- A trigger in an effect block (or vice versa) is ignored/logged — the only way to "check" in an
  effect block is `if`/`limit`.

### 4.2 Logic (triggers)
```
AND = { a b }          # default; a block's top level is already AND
OR  = { a b }
NOT = { a b }          # true if NONE are true (acts as NOR when given several) (community-standard; verify)
NOR = { a b }          # used 287x in base
calc_true_if = { a b c amount = 2 }
hidden_trigger = { ... }                       # hides tooltip
custom_trigger_tooltip = { tooltip = KEY <triggers> }   # shows loc KEY instead of the triggers
```
`NAND` is never used in base → **(unverified)**; write `NOT = { AND = { a b } }`.

### 4.3 Control flow (effects) — `<DOCS>/effects.txt` "Effect - Script"
```
if = {
	limit = { <triggers> }
	<effects>
}
else_if = { limit = { ... } <effects> }   # sibling AFTER an if (2209 uses in base)
else = { <effects> }

trigger_switch = {
	on_trigger = technology_group
	western = { add_stability = 1 }
	eastern = { add_stability = -1 }
}

random_list = {                 # weights, not percentages; can include empty branch
	50 = { }
	50 = { random_owned_province = { limit = { ... } change_religion = reformed } }
}
random = { chance = 25 <effects> }

while = { limit = { <triggers> } <effects> }   # max 100k loops; NO tooltip
hidden_effect = { <effects> }                  # executes, no tooltip
tooltip = { <effects> }                        # shows tooltip, DOES NOT execute
custom_tooltip = KEY                           # shows loc KEY (effect side; works in triggers too)
log = "[Root.GetName] reached step 2"          # writes to game.log (effect AND trigger)
```
- `<DOCS>` puts `else_if`/`else` *inside* `if` in its example, but base files place them as
  **siblings immediately after** the `if` block (e.g. `00_scripted_effects.txt` lines 5-15). Use siblings.
- `random`/`random_list` "require a seeded state, so in some script locations may return exact same
  result" (`<DOCS>/effects.txt`).
- `while` with `count = N` instead of `limit`: **(unverified)**; base uses `limit` only.
- Typical player-facing pattern: `custom_tooltip = my_tt` + `hidden_effect = { real effects }`.

---

## 5. Flags, variables, saved names

### 5.1 Flags (boolean markers with set-date)
| Scope | Set / clear | Check |
|---|---|---|
| global | `set_global_flag` / `clr_global_flag` | `has_global_flag`, `had_global_flag = { flag = x days = n }` |
| country | `set_country_flag` / `clr_country_flag` | `has_country_flag`, `had_country_flag = { flag days }` |
| province | `set_province_flag` / `set_permanent_province_flag` / `clr_province_flag` | `has_province_flag`, `had_province_flag` |
| ruler/heir/consort | `set_ruler_flag`, `set_heir_flag`, `set_consort_flag` (+ `clr_`) | `has_ruler_flag` … |

- Flags persist in the save until cleared. Country flags stay with the country object (survive tag
  switches **(unverified)**); province flags stay with the province across owner changes (permanent
  flags also survive… **(semantics of "permanent" unverified)**). Ruler flags die with the ruler.
- Parameterise with `_@ROOT` / `_@FROM` / `_@event_target:x` (§1.3).

### 5.2 Variables (`<DOCS>/variables.txt`)
Country or province scoped floats; must be read in the same scope they were set.
```
set_variable      = { which = my_var value = 10 }
change_variable   = { which = my_var value = 1 }      # add
subtract_variable / multiply_variable / divide_variable  (same format)
set_variable = { which = my_var which = other_var }   # copy (2nd which = source var or <scope>)
check_variable    = { which = my_var value = 3 }      # >= 3
is_variable_equal = { which = a which = b }
export_to_variable = { which = stab_var value = stability }                  # engine value -> var
export_to_variable = { which = inc value = trigger_value:production_income_percentage }
export_to_variable = { variable_name = x value = opinion who = FROM }        # comparison values need who
```
- Indexes: `primary_culture`, `religion` export as indexes; use with
  `change_culture = variable:my_var`, `variable:FROM:new_ruler_religion`, or inline
  `primary_culture = new_variable:primary_culture`.
- `variable_arithmetic_trigger = { export_to_variable = {...} ... is_variable_equal = {...} }` lets you
  compute inside a trigger (exports run first).
- Display in loc: `[Root.my_var.GetValue]` (base: `[Root.siam_openness.GetValue]`).
- Unset variables read as 0 **(unverified)**. There are no global variables in EU4 **(unverified)** —
  park globals on a fixed country/province scope.

### 5.3 Saved names
`set_saved_name = { key = k type = simple/advisor name = "X" scope = ROOT }`, then use the key as
`leader = k` (spawn_rebels) or in `define_advisor` `name`; `clear_saved_name = k`.

### 5.4 Persistence summary
Flags, variables, modifiers, global event targets → saved in savegame. Event targets → event chain
only. Saved names → until cleared.

---

## 6. Events

### 6.1 Anatomy (`<DOCS>/misc/events.txt`, `<GAME>/events/Republics.txt`)
```
namespace = republics          # once per file, top; ID prefix

country_event = {              # or province_event (ROOT = province)
	id = republics.1
	title = republics.1.t      # loc keys
	desc = republics.1.d
	picture = DEBATE_REPUBLICAN_eventPicture   # spriteType name, see §8
	# conditional title/desc/picture:
	desc = { trigger = { tag = FRA } desc = FRA_desc }

	is_triggered_only = yes    # only fires when called (on_action/effect/decision)
	fire_only_once = yes       # never fires again for anyone (global)
	hidden = yes               # no window; options auto-pick first
	major = yes                # shown to all countries that know ROOT
	# major_trigger = { }      (unverified)

	trigger = { government = republic NOT = { republican_tradition = 50 } }
	mean_time_to_happen = {    # only for non-triggered events; polled
		months = 120           # or days/years
		modifier = { factor = 0.8 <triggers> }
	}

	immediate = { <effects> }  # runs when event fires, before options
	option = {
		name = republics.1.a
		trigger = { <triggers> }        # option visible only if true
		highlight = yes
		ai_chance = { factor = 100 modifier = { factor = 0 republican_tradition = 82 } }
		goto = ROOT                     # province events / saved targets
		<effects>
	}
	after = { <effects> }      # runs after any option
}
```
- If an event times out, the **first** option is chosen.
- `is_triggered_only = yes` + `mean_time_to_happen` = MTTH ignored. Triggered events still check
  `trigger` when fired **(standard behaviour; verify per case)**.
- Non-triggered MTTH events are polled continually — costly; prefer triggered events + on_actions.
- An event file without `namespace` + IDs like `republics.1` → event IDs break (logged).

### 6.2 Firing events
```
country_event = { id = colonial_nation.181 days = 1 }                     # effect
country_event = { id = time_of_troubles.7 days = 30 tooltip = "flavor_rus.EVTTOOLTIP1106" }
province_event = { id = aow_events.17 days = 1080 random = 4800 }        # + 0..random days
FRA = { country_event = { id = x.1 } }       # fire for another scope; there FROM = the firer
```
- From on_actions: `events = { a.1 b.2 }` (all that pass trigger fire) and
  `random_events = { 90 = 0  10 = friendship_events.1 }` (weighted; `0` = nothing)
  (`00_on_actions.txt` `on_battle_lost_country`).
- Console: `event republics.1 [TAG]` (§9).

---

## 7. Other script databases

### 7.1 Decisions (`decisions/*.txt`; `<GAME>/decisions/AbolishTheElectiveMonarchy.txt`)
```
country_decisions = {
	my_decision = {
		major = yes
		potential = { <triggers> }     # visible
		provinces_to_highlight = { }   # optional
		allow = { <triggers> }         # clickable
		effect = { <effects> }
		ai_will_do = { factor = 1 modifier = { factor = 0 <triggers> } }   # 0 = AI never
		ai_importance = 400
	}
}
```
Loc: `my_decision_title`, `my_decision_desc` (standard convention; check existing mod files).

### 7.2 Missions (`missions/*.txt`; `<GAME>/missions/Ottoman_Missions.txt`)
```
tur_conquerors_of_the_near_east = {     # a column/"series"
	slot = 1                    # column 1-5
	generic = no                # yes = generic fallback series; non-generic overrides a slot
	ai = yes
	has_country_shield = yes
	potential_on_load = { has_dlc = "Emperor" }   # evaluated at load (1121 uses)
	potential = { tag = TUR }

	defeat_the_byzantine_empire = {
		icon = mission_conquer_50_development     # spriteType name (countrymissionsview.gfx)
		required_missions = { }                   # list of mission keys (any column)
		position = 1                              # row; omitted = previous+1
		completed_by = 1453.5.30                  # optional, for "historical" display
		provinces_to_highlight = { province_id = 151 NOT = { country_or_non_sovereign_subject_holds = ROOT } }
		trigger = { owns = 151 }
		effect = { add_country_modifier = { name = defeated_byzantine_empire duration = 5475 } }
		ai_weight = { factor = 250 }
	}
}
```
Loc: `<mission>_title`, `<mission>_desc` **(convention; confirm with mod loc)**. Console:
`testmission <name>`, `reset_mission_cancel <TAG>`.

### 7.3 Modifiers
| Kind | Folder | Applied by |
|---|---|---|
| Event modifiers | `common/event_modifiers/` | `add_country_modifier = { name = x duration = 365 }`, `add_province_modifier`, `add_permanent_province_modifier`, `remove_*`, `has_country_modifier`/`has_province_modifier` |
| Static | `common/static_modifiers/` | engine (difficulty, war exhaustion, etc.) — names hard-coded; never delete |
| Triggered (country) | `common/triggered_modifiers/` | engine checks monthly: `potential` + `trigger`, optional `on_activation`/`on_deactivation` |
| Province triggered | `common/province_triggered_modifiers/` | `add_province_triggered_modifier = x` |
| Opinion | `common/opinion_modifiers/` | `add_opinion = { who = X modifier = y }` |
```
national_bank_interest = { interest = -0.5 }      # <GAME>/common/event_modifiers/00_event_modifiers.txt
some_mod = { picture = "imperial_authority" prestige = 3 }   # picture = icon (sprite mapping unverified)
```
- Country modifiers apply to countries, `local_*` modifiers to provinces — a country-only key in a
  province modifier silently does nothing. Check `<DOCS>/modifiers.txt`.
- `duration = -1` = permanent until removed. Loc key = modifier name (and `desc_<name>` optional
  **(unverified)**).

### 7.4 on_actions (`common/on_actions/00_on_actions.txt`, 253 hooks)
```
on_startup = {
	emperor = { save_global_event_target_as = Emperor }
	events = { flavor_got.1 flavor_mos.1 }
	on_startup_effect = yes            # scripted effects allowed directly
}
```
Base file header: put logic in scripted effects rather than inline. Each hook's ROOT/FROM is in its
comment.

### 7.5 customizable_localization (`customizable_localization/*.txt`)
```
defined_text = {
	name = GetTributaryOverlord
	text = { localisation_key = string_son_of_heaven trigger = { is_emperor_of_china = yes is_female = no } }
	text = { localisation_key = string_daughter_of_heaven trigger = { ... } }
}
```
Used in loc as `[Root.GetTributaryOverlord]`; first matching `text` wins **(order rule standard;
unverified)**; `localisation_key = ""` shows nothing.

### 7.6 Localisation `.yml`
```
l_english:
 republics.1.t:0 "Freetraders"
 CAN_NOT_EXPLOIT_UNTIL:1 "§R- We have recently exploited $WHERE|Y$ ... $DATE|Y$.§!"
```
- UTF-8 **with BOM**; first line `l_english:`; entries indented one space; `key:N "text"` (N =
  version number, any int, ignored for logic). Internal `"` inside text is fine without escaping in
  practice (`<GAME>` text uses them) **(edge cases unverified)**; `\n` = newline.
- Colour: `§Y ... §!` (base counts: Y, G, R, W, M, T, O, g, J, l, P, B…). Always close with `§!`.
- Icons: `£adm£`, `£dip£`, `£mil£`, `£icon_manpower£`; `¤` = ducats (`¤1` dev, `¤2` province).
  `@TAG` = flag of TAG.
- Old `$VAR$` macros (`$COUNTRY$`, `$MONARCH$`, `$YEAR$`) — "doesn't work in tooltips"
  (`<DOCS>/localisation.txt`). `$KEY|Y$` = value with colour.
- New bracket commands (work in tooltips): `[Root.GetName]`, `[Root.GetAdjective]`,
  `[Root.Monarch.GetTitle]`, `[Root.Monarch.GetName]`, `[Root.GovernmentName]`, `[Root.Capital.GetName]`
  **(Capital form unverified)**, `[From.GetName]`, `[This.GetName]`, `[Root.my_var.GetValue]`,
  `[Root.<defined_text>]`. Full list in `<DOCS>/localisation.txt`.
- Missing key → raw key shows in-game (and loc errors may be logged).
- `reloadloc` console command reloads loc.

---

## 8. Interface basics

- `.gfx` (`interface/*.gfx`): `spriteTypes = { spriteType = { name = "X" texturefile = "gfx/....dds" } }`
  (also `corneredTileSpriteType`, `frameAnimatedSpriteType`, `noOfFrames` for strips).
- `.gui` (`interface/*.gui`): `guiTypes = { windowType = { name = ... iconType = { name spriteType
  position } guiButtonType instantTextBoxType ... } }` (`<GAME>/interface/eventwindow.gui`).
  `if_resolution = { min_height max_height position }` supported (`<DOCS>/misc/gfx.txt`).
- Script refers to sprites **by name only**; the name must exist in some loaded `.gfx`:
  - Event `picture = DEBATE_REPUBLICAN_eventPicture` → `spriteType name = "DEBATE_REPUBLICAN_eventPicture"`
    in `<GAME>/interface/eventpictures.gfx` (no `GFX_` prefix). Graphical-culture variants are looked
    up as `<gfxculture>_<name>` (`easterngfx_DEBATE_REPUBLICAN_eventPicture`), and primary
    culture/religion/religious-group prefixes are also tried (`<DOCS>/misc/gfx.txt`).
  - Mission `icon = mission_conquer_50_development` → same-named spriteType in
    `countrymissionsview.gfx` (no `GFX_`).
  - Many UI icons use `GFX_` names (`GFX_idea_*`, `GFX_estate_*`, `GFX_modifier_*`). Follow the pattern
    of the nearest base example.
- Missing sprite → blank/placeholder image and an error.log line; not a crash usually.
- Texture paths are case-insensitive on Windows but keep exact case. `.dds` preferred.
- Console: `reloadinterface`, `reload <file>`, `reloadtexture <file>`.

---

## 9. Debugging (user-run; we never launch the game)

**Logs**: `C:\Users\benja\Documents\Paradox Interactive\Europa Universalis IV\logs\`
- `error.log` — parse errors, unknown keys, missing loc/sprites, duplicate IDs. Rewritten every launch.
- `game.log` — output of `log = "..."` effects/triggers.
- `exceptions.log` — crash info. (Also present: `ai.log`, `executedcommands.log`, etc.)

**Procedure to hand the user:**
1. Launch with `-debug_mode` (Steam launch options) or type `debug_mode` in console (`~`). Debug mode
   shows IDs on hover and enables more logging.
2. Reproduce: `event my_ns.1` (optionally `event my_ns.1 TAG`), `run my_script.txt` (effects from a
   `.txt` in the mod folder, per `<DOCS>/scopes.txt` top), `tag TAG`, `testevent <id>`,
   `testmission <name>`, `validateevents`, `poll`, `reloadloc`, `reloadinterface`.
   (`tdebug` is not in `<DOCS>/misc/commands.txt` → **(unverified)**.)
3. Send back: the relevant lines of `error.log` (search for the mod's file names / keys) and the
   `log` lines from `game.log`.

**Temporary diagnostics we add** (remove before committing):
```
log = "DBG my_ns.1 immediate: ROOT=[Root.GetTag] FROM=[From.GetTag] var=[Root.my_var.GetValue]"
```
`log` works in effects and triggers and accepts loc bracket commands. Prefix with `DBG` so the user
can grep and we can grep-remove later.

**Silent failures / what error.log catches:**
- Misspelled trigger/effect/modifier key → logged "Unknown trigger/effect type" or just ignored;
  the rest still runs. Check against `<DOCS>`.
- **Unbalanced braces** → everything after the imbalance in that file is mis-parsed (whole events
  vanish or nest). error.log reports an "unexpected token"/"missing }" near the end of file. Count
  braces after every edit.
- Missing loc key → raw key displayed in UI.
- Loc file without BOM / wrong `l_english:` header / tab indentation → entire file ignored.
- Script file saved as UTF-8 → accented characters garbled.
- Event without matching namespace or duplicate ID → event never fires / wrong one fires.
- Wrong scope (country effect in province scope) → logged as "wrong scope" or ignored.
- `any_`/`every_` used in wrong context → ignored.
- Missing static modifier / define → CTD at "Play" (`<DOCS>/misc/ctds.txt`).

---

## 10. Gotchas

1. `stability = 2` means **>= 2**. "Less than" = `NOT = { stability = 2 }`. No `<`, `>`, `!=`.
2. This mod `replace_path`s `events`, `decisions`, `missions`, `scripted_effects`,
   `scripted_triggers`, `on_actions`, all modifier folders → **vanilla definitions are gone**; grep
   the mod, not the base game, for what exists.
3. `else_if`/`else` go **after** the `if` block as siblings.
4. `tooltip = {}` does not execute; `hidden_effect = {}` executes without tooltip.
5. `my_scripted_trigger = no` does not work → `NOT = { my_scripted_trigger = yes }`.
6. No `@constants`, no `@[math]`, no `[[!PARAM]]` in base EU4 — don't import CK3/Stellaris syntax.
7. Event targets are chain-local; use `save_global_event_target_as` for cross-event persistence and
   clear it afterwards.
8. `NOT = { a b }` is NOR, not NAND.
9. `random_list` weights are relative, not percent; `random`/`random_list` may give same result in
   unseeded contexts.
10. Variables are per-scope floats; checking in the wrong scope sees 0.
11. Loc = UTF-8 **with BOM**; script = ANSI/1252, **no BOM**.
12. Duplicate keys across files have database-specific winners — avoid duplicates entirely.
13. `hidden = yes` events still need valid options (first is auto-chosen).
14. `is_triggered_only` events fired via effect still evaluate their `trigger` **(verify per case)**.
15. `while` without a terminating condition loops 100k times — always change the condition inside.
16. Province IDs as scopes (`151 = {}`) must exist in `map/definition.csv`; this mod has its own map.
17. Always count braces; one missing `}` silently eats the rest of the file.
