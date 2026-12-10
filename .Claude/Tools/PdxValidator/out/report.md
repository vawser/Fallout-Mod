# PdxValidator report

Generated 2026-12-10 17:21 — mod `C:\Users\benja\Documents\Paradox Interactive\Europa Universalis IV\mod\fallout_wild_wasteland`

```
check             errors   warns   infos
encoding               0       4       1
event-loc             85       0       0
event-pic              3       0       0
event-ref              1       0       0
flag                   0      74       0
gfx-texture            0       7      73
modifier              17       0      14
on-action              1       0       0
scripted-param         0       0     105
tags                   0       6      40
unknown-key            0       1       0
variable               0       1       0
TOTAL                107      93     233
```

## encoding (5)

- **WARN** `localisation/common/advisors/fallout_advisors_l_english.yml:102` — Localisation value for 'fm_slaver_desc' has no closing quote
- **WARN** `localisation/common/event_modifiers/fallout_event_modifiers_l_english.yml:27` — Localisation value for 'desc_pf_bunker' has no closing quote
- **WARN** `localisation/system/caravans/fallout_event_caravans_l_english.yml:113` — Localisation value for 'fallout_caravan_shop.1.option.argicultural_supplies.1' has no closing quote
- **WARN** `localisation/system/fallout_startup_descriptions_l_english.yml:21` — Localisation value for 'string_start_history_railroad' has no closing quote
- **INFO** `gfx/fonts/kerning.txt:1` — Script file has a UTF-8 BOM; EU4 scripts are normally ANSI (Windows-1252). Usually harmless, but non-ASCII text may display wrongly

## event-loc (85)

- **ERROR** `events/Flavour - Baja.txt:6` — Missing English loc key 'baja.1.title' (event 'baja.1' title)
- **ERROR** `events/Flavour - Baja.txt:7` — Missing English loc key 'baja.1.desc' (event 'baja.1' desc)
- **ERROR** `events/Flavour - Baja.txt:19` — Missing English loc key 'baja.1.option.a' (event 'baja.1' option)
- **ERROR** `events/Flavour - Baja.txt:49` — Missing English loc key 'baja.2.title' (event 'baja.2' title)
- **ERROR** `events/Flavour - Baja.txt:50` — Missing English loc key 'baja.2.desc' (event 'baja.2' desc)
- **ERROR** `events/Flavour - Baja.txt:62` — Missing English loc key 'baja.2.option.a' (event 'baja.2' option)
- **ERROR** `events/Flavour - Baja.txt:86` — Missing English loc key 'baja.2.option.b' (event 'baja.2' option)
- **ERROR** `events/Flavour - Caesar's Legion.txt:535` — Missing English loc key 'legion_flavour.13.desc' (event 'legion_flavour.13' desc)
- **ERROR** `events/Flavour - Caesar's Legion.txt:572` — Missing English loc key 'legion_flavour.14.desc' (event 'legion_flavour.14' desc)
- **ERROR** `events/Flavour - Caesar's Legion.txt:609` — Missing English loc key 'legion_flavour.15.desc' (event 'legion_flavour.15' desc)
- **ERROR** `events/Flavour - Caesar's Legion.txt:646` — Missing English loc key 'legion_flavour.16.desc' (event 'legion_flavour.16' desc)
- **ERROR** `events/Flavour - Freeside.txt:243` — Missing English loc key 'freeside.4.option.a' (event 'freeside.4' option)
- **ERROR** `events/Flavour - Lo Pan.txt:6` — Missing English loc key 'lopan.1.title' (event 'lopan.1' title)
- **ERROR** `events/Flavour - Lo Pan.txt:7` — Missing English loc key 'lopan.12.desc' (event 'lopan.1' desc)
- **ERROR** `events/Flavour - Lo Pan.txt:28` — Missing English loc key 'lopan.1.option.a' (event 'lopan.1' option)
- **ERROR** `events/Flavour - Lo Pan.txt:39` — Missing English loc key 'lopan.1.option.b' (event 'lopan.1' option)
- **ERROR** `events/Flavour - New Reno.txt:617` — Missing English loc key 'new_reno.11.option.c' (event 'new_reno.11' option)
- **ERROR** `events/Flavour - New Vegas.txt:650` — Missing English loc key 'new_vegas.17.title' (event 'new_vegas.17' title)
- **ERROR** `events/Flavour - New Vegas.txt:651` — Missing English loc key 'new_vegas.17.desc' (event 'new_vegas.17' desc)
- **ERROR** `events/Flavour - New Vegas.txt:667` — Missing English loc key 'new_vegas.17.option.a' (event 'new_vegas.17' option)
- **ERROR** `events/Flavour - Wasteland Locations.txt:422` — Missing English loc key 'wasteland_treasures.10.title' (event 'wasteland_treasures.10' title)
- **ERROR** `events/Flavour - Wasteland Locations.txt:423` — Missing English loc key 'wasteland_treasures.10.desc' (event 'wasteland_treasures.10' desc)
- **ERROR** `events/Flavour - Wasteland Locations.txt:450` — Missing English loc key 'wasteland_treasures.10.option.a' (event 'wasteland_treasures.10' option)
- **ERROR** `events/Flavour - Wasteland Locations.txt:461` — Missing English loc key 'wasteland_treasures.10.option.b' (event 'wasteland_treasures.10' option)
- **ERROR** `events/Flavour - Wasteland Locations.txt:468` — Missing English loc key 'wasteland_treasures.11.title' (event 'wasteland_treasures.11' title)
- **ERROR** `events/Flavour - Wasteland Locations.txt:469` — Missing English loc key 'wasteland_treasures.11.desc' (event 'wasteland_treasures.11' desc)
- **ERROR** `events/Flavour - Wasteland Locations.txt:481` — Missing English loc key 'wasteland_treasures.11.option.a' (event 'wasteland_treasures.11' option)
- **ERROR** `events/Flavour - Zion.txt:629` — Missing English loc key 'zion.17.option.c' (event 'zion.17' option)
- **ERROR** `events/Script - Debug.txt:5` — Missing English loc key 'debug.1.title' (event 'debug.1' title)
- **ERROR** `events/Script - Debug.txt:6` — Missing English loc key 'debug.1.desc' (event 'debug.1' desc)
- **ERROR** `events/Script - Debug.txt:12` — Missing English loc key 'debug.1.option.a' (event 'debug.1' option)
- **ERROR** `events/Script - Debug.txt:20` — Missing English loc key 'debug.1.title' (event 'debug.2' title)
- **ERROR** `events/Script - Debug.txt:21` — Missing English loc key 'debug.1.desc' (event 'debug.2' desc)
- **ERROR** `events/Script - Debug.txt:27` — Missing English loc key 'debug.1.option.a' (event 'debug.2' option)
- **ERROR** `events/Script - Debug.txt:32` — Missing English loc key 'debug.1.option.a' (event 'debug.2' option)
- **ERROR** `events/Script - Debug.txt:41` — Missing English loc key 'debug.1.title' (event 'debug.3' title)
- **ERROR** `events/Script - Debug.txt:42` — Missing English loc key 'debug.1.desc' (event 'debug.3' desc)
- **ERROR** `events/Script - Debug.txt:48` — Missing English loc key 'debug.1.option.a' (event 'debug.3' option)
- **ERROR** `events/Script - Debug.txt:53` — Missing English loc key 'debug.1.option.a' (event 'debug.3' option)
- **ERROR** `events/Script - Debug.txt:57` — Missing English loc key 'debug.1.option.a' (event 'debug.3' option)
- **ERROR** `events/Script - Debug.txt:64` — Missing English loc key 'debug.1.title' (event 'debug.4' title)
- **ERROR** `events/Script - Debug.txt:65` — Missing English loc key 'debug.1.desc' (event 'debug.4' desc)
- **ERROR** `events/Script - Debug.txt:71` — Missing English loc key 'debug.1.option.a' (event 'debug.4' option)
- **ERROR** `events/Script - Debug.txt:75` — Missing English loc key 'debug.1.option.a' (event 'debug.4' option)
- **ERROR** `events/Script - Debug.txt:79` — Missing English loc key 'debug.1.option.a' (event 'debug.4' option)
- **ERROR** `events/Script - Debug.txt:83` — Missing English loc key 'debug.1.option.a' (event 'debug.4' option)
- **ERROR** `events/Script - Debug.txt:90` — Missing English loc key 'debug.1.title' (event 'debug.5' title)
- **ERROR** `events/Script - Debug.txt:91` — Missing English loc key 'debug.1.desc' (event 'debug.5' desc)
- **ERROR** `events/Script - Debug.txt:97` — Missing English loc key 'debug.1.option.a' (event 'debug.5' option)
- **ERROR** `events/Script - Debug.txt:101` — Missing English loc key 'debug.1.option.a' (event 'debug.5' option)
- **ERROR** `events/Script - Debug.txt:105` — Missing English loc key 'debug.1.option.a' (event 'debug.5' option)
- **ERROR** `events/Script - Debug.txt:109` — Missing English loc key 'debug.1.option.a' (event 'debug.5' option)
- **ERROR** `events/Script - Debug.txt:113` — Missing English loc key 'debug.1.option.a' (event 'debug.5' option)
- **ERROR** `events/Script - Debug.txt:119` — Missing English loc key 'debug.1.title' (event 'debug.6' title)
- **ERROR** `events/Script - Debug.txt:120` — Missing English loc key 'debug.1.desc' (event 'debug.6' desc)
- **ERROR** `events/Script - Debug.txt:126` — Missing English loc key 'debug.1.option.a' (event 'debug.6' option)
- **ERROR** `events/Script - Debug.txt:130` — Missing English loc key 'debug.1.option.a' (event 'debug.6' option)
- **ERROR** `events/Script - Debug.txt:134` — Missing English loc key 'debug.1.option.a' (event 'debug.6' option)
- **ERROR** `events/Script - Debug.txt:138` — Missing English loc key 'debug.1.option.a' (event 'debug.6' option)
- **ERROR** `events/Script - Debug.txt:142` — Missing English loc key 'debug.1.option.a' (event 'debug.6' option)
- **ERROR** `events/Script - Debug.txt:146` — Missing English loc key 'debug.1.option.a' (event 'debug.6' option)
- **ERROR** `events/Script - Debug.txt:152` — Missing English loc key 'debug.1.title' (event 'debug.7' title)
- **ERROR** `events/Script - Debug.txt:153` — Missing English loc key 'debug.1.desc' (event 'debug.7' desc)
- **ERROR** `events/Script - Debug.txt:159` — Missing English loc key 'debug.1.option.a' (event 'debug.7' option)
- **ERROR** `events/Script - Debug.txt:164` — Missing English loc key 'debug.1.option.a' (event 'debug.7' option)
- **ERROR** `events/Script - Debug.txt:168` — Missing English loc key 'debug.1.option.a' (event 'debug.7' option)
- **ERROR** `events/Script - Debug.txt:172` — Missing English loc key 'debug.1.option.a' (event 'debug.7' option)
- **ERROR** `events/Script - Debug.txt:176` — Missing English loc key 'debug.1.option.a' (event 'debug.7' option)
- **ERROR** `events/Script - Debug.txt:180` — Missing English loc key 'debug.1.option.a' (event 'debug.7' option)
- **ERROR** `events/Script - Debug.txt:184` — Missing English loc key 'debug.1.option.a' (event 'debug.7' option)
- **ERROR** `events/System - Justice.txt:5` — Missing English loc key 'justice.1.title' (event 'justice.1' title)
- **ERROR** `events/System - Justice.txt:6` — Missing English loc key 'justice.1.desc' (event 'justice.1' desc)
- **ERROR** `events/System - Justice.txt:23` — Missing English loc key 'justice.1.option.a' (event 'justice.1' option)
- **ERROR** `events/System - Narcotics.txt:24` — Missing English loc key 'narcotics.1.option.a' (event 'narcotics.1' option)
- **ERROR** `events/System - Nuclear Program.txt:103` — Missing English loc key 'fallout_nuclear_program.54.option.b' (event 'fallout_nuclear_program.4' option)
- **ERROR** `events/System - Nuclear Program.txt:112` — Missing English loc key 'fallout_nuclear_program.5.title' (event 'fallout_nuclear_program.5' title)
- **ERROR** `events/System - Nuclear Program.txt:113` — Missing English loc key 'fallout_nuclear_program.5.desc' (event 'fallout_nuclear_program.5' desc)
- **ERROR** `events/System - Nuclear Program.txt:123` — Missing English loc key 'fallout_nuclear_program.5.option.a' (event 'fallout_nuclear_program.5' option)
- **ERROR** `events/System - Nuclear Program.txt:128` — Missing English loc key 'fallout_nuclear_program.5.option.b' (event 'fallout_nuclear_program.5' option)
- **ERROR** `events/System - Primitive Reforms.txt:5` — Missing English loc key 'primitive_reforms.1.title' (event 'primitive_reforms.1' title)
- **ERROR** `events/System - Primitive Reforms.txt:6` — Missing English loc key 'primitive_reforms.1.desc' (event 'primitive_reforms.1' desc)
- **ERROR** `events/System - Primitive Reforms.txt:16` — Missing English loc key 'primitive_reforms.1.option.a' (event 'primitive_reforms.1' option)
- **ERROR** `events/_Debug.txt:5` — Missing English loc key 'fm_debug.1.title' (event 'fm_debug.1' title)
- **ERROR** `events/_Debug.txt:6` — Missing English loc key 'fm_debug.1.desc' (event 'fm_debug.1' desc)
- **ERROR** `events/_Debug.txt:21` — Missing English loc key 'baja.1.option.a' (event 'fm_debug.1' option)

## event-pic (3)

- **ERROR** `events/Flavour - Colonial Pulse.txt:187` — Event 'colonial_pulse.6' picture sprite 'GOODSPRINGS_RANCH_eventPicture' is not defined in any .gfx
- **ERROR** `events/System - Color Picker.txt:985` — Event 'fallout_color_picker.100' picture sprite 'MIRROR_OF_DOOM_eventPicture' is not defined in any .gfx
- **ERROR** `events/System - War Assist.txt:238` — Event 'fallout_war_assist.5' picture sprite 'USA_FLAG_RUBBLE_eventPicture' is not defined in any .gfx

## event-ref (1)

- **ERROR** `tutorial/chapter4.txt:38` — Reference to undefined event 'tutorial.6'

## flag (74)

- **WARN** `common/diplomatic_actions/00_diplomatic_actions.txt:91` — global flag 'enable_diplomacy_logging' is checked but never set anywhere in the mod (checked 68×)
- **WARN** `common/diplomatic_actions/00_diplomatic_actions.txt:1381` — global flag 'invite_to_trade_league' is checked but never set anywhere in the mod
- **WARN** `common/estate_crown_land/00_interactions.txt:17` — global flag 'enable_estate_interaction_logging' is checked but never set anywhere in the mod (checked 12×)
- **WARN** `common/government_mechanics/Fallout_NCR_Authority.txt:124` — global flag 'country_unified_the_ncr' is checked but only ever set as a country flag
- **WARN** `common/on_actions/00_on_actions.txt:1613` — country flag 'refund_partial_corruption_on_banner_recruited_flag' is checked but never set anywhere in the mod
- **WARN** `common/rebel_types/Generic - Pretender.txt:41` — country flag 'legion_turmoil_underway' is checked but never set anywhere in the mod (checked 2×)
- **WARN** `common/rebel_types/Religion - Animism.txt:63` — country flag 'religious_turmoil' is checked but never set anywhere in the mod (checked 23×)
- **WARN** `common/scripted_effects/Effect - Advisors.txt:138` — country flag 'advisor_events_adm' is checked but never set anywhere in the mod
- **WARN** `common/scripted_effects/Effect - Advisors.txt:267` — country flag 'advisor_events_dip' is checked but never set anywhere in the mod
- **WARN** `common/scripted_effects/Effect - Doctrines.txt:76` — country flag 'siege_type_4' is checked but never set anywhere in the mod (checked 4×)
- **WARN** `common/scripted_effects/Effect - Doctrines.txt:416` — country flag 'homeland_type_4' is checked but never set anywhere in the mod (checked 8×)
- **WARN** `common/scripted_functions/00_scripted_functions.txt:77` — country flag 'permanently_left_hre_flag' is checked but never set anywhere in the mod (checked 2×)
- **WARN** `common/scripted_functions/00_scripted_functions.txt:215` — country flag 'no_colonial_nations' is checked but never set anywhere in the mod
- **WARN** `common/subject_types/00_subject_types.txt:695` — country flag 'allow_tributary_state' is checked but never set anywhere in the mod
- **WARN** `common/triggered_modifiers/Flavour - Courier.txt:5` — global flag 'courier_helped_himself' is checked but never set anywhere in the mod (checked 2×)
- **WARN** `decisions/Flavour - Big MT.txt:8` — country flag 'the_new_think_tank' is checked but never set anywhere in the mod
- **WARN** `events/Flavour - Baja.txt:14` — global flag 'enable_event_logging' is checked but never set anywhere in the mod (checked 292×)
- **WARN** `events/Flavour - Big MT.txt:284` — global flag 'hvy_hex_bld' is checked but never set anywhere in the mod
- **WARN** `events/Flavour - Caesar's Legion.txt:108` — country flag 'the_howitzer' is checked but never set anywhere in the mod
- **WARN** `events/Flavour - New Vegas.txt:577` — country flag 'white_glove_removed' is checked but never set anywhere in the mod
- **WARN** `events/System - Justice.txt:10` — country flag 'enforce_stability' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:15` — country flag 'stolen_schematic_fusion_cell' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:37` — country flag 'stolen_schematic_fusion_core' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:59` — country flag 'stolen_schematic_microfusion_cell' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:81` — country flag 'stolen_schematic_plasma_cartridge' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:103` — country flag 'stolen_schematic_poseidon_ultracite_generator' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:125` — country flag 'stolen_schematic_verdant_air_turbine' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:147` — country flag 'stolen_schematic_helios_solar_generator' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:169` — country flag 'stolen_schematic_atomic_v8' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:191` — country flag 'stolen_schematic_usaf_tank' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:213` — country flag 'stolen_schematic_megaloader' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:235` — country flag 'stolen_schematic_tugboat' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:257` — country flag 'stolen_schematic_vertibird' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:279` — country flag 'stolen_schematic_truck' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:301` — country flag 'stolen_schematic_minigun' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:323` — country flag 'stolen_schematic_flamer' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:345` — country flag 'stolen_schematic_incinerator' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:367` — country flag 'stolen_schematic_laser_pistol' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:389` — country flag 'stolen_schematic_laser_rifle' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:411` — country flag 'stolen_schematic_laer' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:433` — country flag 'stolen_schematic_gatling_laser' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:455` — country flag 'stolen_schematic_recharger_rifle' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:477` — country flag 'stolen_schematic_plasma_rifle' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:499` — country flag 'stolen_schematic_plasma_caster' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:521` — country flag 'stolen_schematic_tesla_cannon' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:543` — country flag 'stolen_schematic_magnetic_rail_cannon' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:565` — country flag 'stolen_schematic_t51_power_armor' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:587` — country flag 'stolen_schematic_t45_power_armor' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:609` — country flag 'stolen_schematic_t60_power_armor' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:631` — country flag 'stolen_schematic_t65_power_armor' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:653` — country flag 'stolen_schematic_x01_power_armor' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:675` — country flag 'stolen_schematic_tesla_power_armor' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:697` — country flag 'stolen_schematic_hellfire_power_armor' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:719` — country flag 'stolen_schematic_stimpak' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:741` — country flag 'stolen_schematic_auto_doc' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:763` — country flag 'stolen_schematic_buffout' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:785` — country flag 'stolen_schematic_mentats' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:807` — country flag 'stolen_schematic_psycho' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:829` — country flag 'stolen_schematic_jet' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:851` — country flag 'stolen_schematic_protectron' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:873` — country flag 'stolen_schematic_mister_handy' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:895` — country flag 'stolen_schematic_assaultron' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:917` — country flag 'stolen_schematic_eyebot' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:939` — country flag 'stolen_schematic_mister_gutsy' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:961` — country flag 'stolen_schematic_robobrain' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:983` — country flag 'stolen_schematic_securitron' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1005` — country flag 'stolen_schematic_sentry_bot' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1027` — country flag 'stolen_schematic_stealth_boy' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1049` — country flag 'stolen_schematic_base_replicator_unit' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1071` — country flag 'stolen_schematic_hologram' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1093` — country flag 'stolen_schematic_molecular_relay' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1115` — country flag 'stolen_schematic_forklift' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1137` — country flag 'stolen_schematic_apc' is checked but never set anywhere in the mod
- **WARN** `events/System - Schematic Loss.txt:1159` — country flag 'stolen_schematic_tractor' is checked but never set anywhere in the mod

## gfx-texture (80)

- **WARN** `interface/z_fallout_backgrounds.gfx:164` — Sprite 'GFX_age_unlockable_bg' texture 'gfx//interface//ages//age_unlockable.dds' not found in mod, vanilla or DLC zips
- **WARN** `interface/z_fallout_backgrounds.gfx:168` — Sprite 'GFX_age_locked_bg' texture 'gfx//interface//ages//age_locked.dds' not found in mod, vanilla or DLC zips
- **WARN** `interface/z_fallout_event_pictures.gfx:29` — Misspelled 'allwaystransparent' ×138 in this file (engine key is 'alwaystransparent'); the setting is ignored
- **WARN** `interface/z_fallout_game.gfx:72` — Misspelled 'allwaystransparent' ×1 in this file (engine key is 'alwaystransparent'); the setting is ignored
- **WARN** `interface/z_fallout_religion.gfx:28` — Misspelled 'allwaystransparent' ×1 in this file (engine key is 'alwaystransparent'); the setting is ignored
- **WARN** `interface/z_fallout_tradegoods.gfx:18` — Misspelled 'allwaystransparent' ×1 in this file (engine key is 'alwaystransparent'); the setting is ignored
- **WARN** `interface/z_fallout_ui.gfx:138` — Misspelled 'allwaystransparent' ×9 in this file (engine key is 'alwaystransparent'); the setting is ignored
- **INFO** `interface/z_fallout_buildings.gfx:87` — Sprite 'GFX_fbs_fort_3' texture 'gfx//interface//buildings//vault_door.tga' only exists as 'vault_door.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:5` — Sprite 'GFX_faction_bg_the_omertas' texture 'gfx//interface//faction_blue_frame.tga' only exists as 'faction_blue_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:10` — Sprite 'GFX_faction_the_omertas' texture 'gfx//interface//factions//the_omertas.tga' only exists as 'the_omertas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:15` — Sprite 'GFX_faction_bg_the_chairmen' texture 'gfx//interface//faction_purple_frame.tga' only exists as 'faction_purple_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:20` — Sprite 'GFX_faction_the_chairmen' texture 'gfx//interface//factions//the_chairmen.tga' only exists as 'the_chairmen.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:25` — Sprite 'GFX_faction_bg_the_white_glove_society' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:30` — Sprite 'GFX_faction_the_white_glove_society' texture 'gfx//interface//factions//the_white_glove_society.tga' only exists as 'the_white_glove_society.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:42` — Sprite 'GFX_faction_bg_the_mordinos' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:52` — Sprite 'GFX_faction_bg_the_bishops' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:62` — Sprite 'GFX_faction_bg_the_wrights' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:72` — Sprite 'GFX_faction_bg_the_salvatores' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:82` — Sprite 'GFX_faction_bg_the_van_graffs' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:95` — Sprite 'GFX_faction_bg_INS_facilities' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:105` — Sprite 'GFX_faction_bg_INS_institute_bioscience' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:115` — Sprite 'GFX_faction_bg_INS_advanced_systems' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:125` — Sprite 'GFX_faction_bg_INS_synth_retention_bureau' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:135` — Sprite 'GFX_faction_bg_INS_robotics' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:148` — Sprite 'GFX_faction_bg_medical_and_fev_researchers' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:158` — Sprite 'GFX_faction_bg_xeno_and_botany_researchers' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_factions.gfx:168` — Sprite 'GFX_faction_bg_chemistry_and_mechanics_researchers' texture 'gfx//interface//faction_red_frame.tga' only exists as 'faction_red_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:48` — Sprite 'GFX_unit_types_strip_mil_view' texture 'gfx//interface//ui//icons//unit_types_strip.tga' only exists as 'unit_types_strip.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:57` — Sprite 'GFX_unit_types_strip_mil_center_view' texture 'gfx//interface//ui//icons//unit_types_center_strip.tga' only exists as 'unit_types_center_strip.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:66` — Sprite 'GFX_unit_types_strip' texture 'gfx//interface//ui//icons//unit_types_strip.tga' only exists as 'unit_types_strip.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:75` — Sprite 'GFX_unit_types_strip_nontransp' texture 'gfx//interface//ui//icons//unit_types_strip.tga' only exists as 'unit_types_strip.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:104` — Sprite 'thinshield' texture 'gfx//interface//shield_frame.tga' only exists as 'shield_frame.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:123` — Sprite 'GFX_minishield_vassal' texture 'gfx//interface//minishield.tga' only exists as 'minishield.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:134` — Sprite 'GFX_minishield_union' texture 'gfx//interface//minishield.tga' only exists as 'minishield.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_game.gfx:145` — Sprite 'GFX_minishield_colony' texture 'gfx//interface//minishield.tga' only exists as 'minishield.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:30` — Sprite 'GFX_idea_fallout_innovation_ideas' texture 'gfx//interface//ideas//fallout_innovation_ideas.tga' only exists as 'fallout_innovation_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:36` — Sprite 'GFX_idea_fallout_religious_ideas' texture 'gfx//interface//ideas//fallout_religious_ideas.tga' only exists as 'fallout_religious_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:42` — Sprite 'GFX_idea_fallout_economic_ideas' texture 'gfx//interface//ideas//fallout_economic_ideas.tga' only exists as 'fallout_economic_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:48` — Sprite 'GFX_idea_fallout_expansion_ideas' texture 'gfx//interface//ideas//fallout_expansion_ideas.tga' only exists as 'fallout_expansion_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:54` — Sprite 'GFX_idea_fallout_administrative_ideas' texture 'gfx//interface//ideas//fallout_administrative_ideas.tga' only exists as 'fallout_administrative_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:60` — Sprite 'GFX_idea_fallout_harmony_ideas' texture 'gfx//interface//ideas//fallout_harmony_ideas.tga' only exists as 'fallout_harmony_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:66` — Sprite 'GFX_idea_fallout_law_ideas' texture 'gfx//interface//ideas//fallout_law_ideas.tga' only exists as 'fallout_law_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:72` — Sprite 'GFX_idea_fallout_development_ideas' texture 'gfx//interface//ideas//fallout_development_ideas.tga' only exists as 'fallout_development_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:78` — Sprite 'GFX_idea_fallout_absolutism_ideas' texture 'gfx//interface//ideas//fallout_absolutism_ideas.tga' only exists as 'fallout_absolutism_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:84` — Sprite 'GFX_idea_fallout_autonomy_ideas' texture 'gfx//interface//ideas//fallout_autonomy_ideas.tga' only exists as 'fallout_autonomy_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:90` — Sprite 'GFX_idea_fallout_settlement_ideas' texture 'gfx//interface//ideas//fallout_settlement_ideas.tga' only exists as 'fallout_settlement_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:96` — Sprite 'GFX_idea_fallout_citizenship_ideas' texture 'gfx//interface//ideas//fallout_citizenship_ideas.tga' only exists as 'fallout_citizenship_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:103` — Sprite 'GFX_idea_fallout_creatorism_ideas' texture 'gfx//interface//ideas//fallout_creatorism_ideas.tga' only exists as 'fallout_creatorism_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:109` — Sprite 'GFX_idea_fallout_cult_of_mars_ideas' texture 'gfx//interface//ideas//fallout_cult_of_mars_ideas.tga' only exists as 'fallout_cult_of_mars_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:115` — Sprite 'GFX_idea_fallout_hubology_ideas' texture 'gfx//interface//ideas//fallout_hubology_ideas.tga' only exists as 'fallout_hubology_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:121` — Sprite 'GFX_idea_fallout_american_restorationists_ideas' texture 'gfx//interface//ideas//fallout_american_restorationists_ideas.tga' only exists as 'fallout_american_restorationists_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:127` — Sprite 'GFX_idea_fallout_atomic_worship_ideas' texture 'gfx//interface//ideas//fallout_atomic_worship_ideas.tga' only exists as 'fallout_atomic_worship_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:137` — Sprite 'GFX_idea_fallout_espionage_ideas' texture 'gfx//interface//ideas//fallout_espionage_ideas.tga' only exists as 'fallout_espionage_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:143` — Sprite 'GFX_idea_fallout_community_ideas' texture 'gfx//interface//ideas//fallout_community_ideas.tga' only exists as 'fallout_community_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:149` — Sprite 'GFX_idea_fallout_influence_ideas' texture 'gfx//interface//ideas//fallout_influence_ideas.tga' only exists as 'fallout_influence_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:155` — Sprite 'GFX_idea_fallout_trade_ideas' texture 'gfx//interface//ideas//fallout_trade_ideas.tga' only exists as 'fallout_trade_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:161` — Sprite 'GFX_idea_fallout_exploration_ideas' texture 'gfx//interface//ideas//fallout_exploration_ideas.tga' only exists as 'fallout_exploration_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:167` — Sprite 'GFX_idea_fallout_maritime_ideas' texture 'gfx//interface//ideas//fallout_maritime_ideas.tga' only exists as 'fallout_maritime_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:173` — Sprite 'GFX_idea_fallout_assimilation_ideas' texture 'gfx//interface//ideas//fallout_assimilation_ideas.tga' only exists as 'fallout_assimilation_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:179` — Sprite 'GFX_idea_fallout_society_ideas' texture 'gfx//interface//ideas//fallout_society_ideas.tga' only exists as 'fallout_society_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:185` — Sprite 'GFX_idea_fallout_propaganda_ideas' texture 'gfx//interface//ideas//fallout_propaganda_ideas.tga' only exists as 'fallout_propaganda_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:191` — Sprite 'GFX_idea_fallout_naval_ideas' texture 'gfx//interface//ideas//fallout_naval_ideas.tga' only exists as 'fallout_naval_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:197` — Sprite 'GFX_idea_fallout_piracy_ideas' texture 'gfx//interface//ideas//fallout_piracy_ideas.tga' only exists as 'fallout_piracy_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:203` — Sprite 'GFX_idea_fallout_subjugation_ideas' texture 'gfx//interface//ideas//fallout_subjugation_ideas.tga' only exists as 'fallout_subjugation_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:213` — Sprite 'GFX_idea_fallout_offensive_ideas' texture 'gfx//interface//ideas//fallout_offensive_ideas.tga' only exists as 'fallout_offensive_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:219` — Sprite 'GFX_idea_fallout_defensive_ideas' texture 'gfx//interface//ideas//fallout_defensive_ideas.tga' only exists as 'fallout_defensive_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:225` — Sprite 'GFX_idea_fallout_quality_ideas' texture 'gfx//interface//ideas//fallout_quality_ideas.tga' only exists as 'fallout_quality_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:231` — Sprite 'GFX_idea_fallout_quantity_ideas' texture 'gfx//interface//ideas//fallout_quantity_ideas.tga' only exists as 'fallout_quantity_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:237` — Sprite 'GFX_idea_fallout_professional_army_ideas' texture 'gfx//interface//ideas//fallout_professional_army_ideas.tga' only exists as 'fallout_professional_army_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:243` — Sprite 'GFX_idea_fallout_mercenary_army_ideas' texture 'gfx//interface//ideas//fallout_mercenary_army_ideas.tga' only exists as 'fallout_mercenary_army_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:249` — Sprite 'GFX_idea_fallout_army_organisation_ideas' texture 'gfx//interface//ideas//fallout_army_organisation_ideas.tga' only exists as 'fallout_army_organisation_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:255` — Sprite 'GFX_idea_fallout_army_leadership_ideas' texture 'gfx//interface//ideas//fallout_army_leadership_ideas.tga' only exists as 'fallout_army_leadership_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:261` — Sprite 'GFX_idea_fallout_army_tactics_ideas' texture 'gfx//interface//ideas//fallout_army_tactics_ideas.tga' only exists as 'fallout_army_tactics_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:267` — Sprite 'GFX_idea_fallout_fortification_ideas' texture 'gfx//interface//ideas//fallout_fortification_ideas.tga' only exists as 'fallout_fortification_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_ideagroups.gfx:273` — Sprite 'GFX_idea_fallout_imperialism_ideas' texture 'gfx//interface//ideas//fallout_imperialism_ideas.tga' only exists as 'fallout_imperialism_ideas.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_religion.gfx:5` — Sprite 'GFX_icon_religion' texture 'gfx//interface//religion//icon_religion.tga' only exists as 'icon_religion.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_religion.gfx:11` — Sprite 'GFX_icon_religion_small' texture 'gfx//interface//religion//icon_religion_small.tga' only exists as 'icon_religion_small.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_religion.gfx:23` — Sprite 'GFX_province_view_religion' texture 'gfx//interface//religion//province_view_religion.tga' only exists as 'province_view_religion.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_tradegoods.gfx:5` — Sprite 'GFX_resource_icon' texture 'gfx//interface//resources//resources.tga' only exists as 'resources.dds' (engine falls back to the other extension; fix the path to be explicit)
- **INFO** `interface/z_fallout_tradegoods.gfx:12` — Sprite 'GFX_resource_icon_transparent' texture 'gfx//interface//resources//resources.tga' only exists as 'resources.dds' (engine falls back to the other extension; fix the path to be explicit)

## modifier (31)

- **ERROR** `common/scripted_effects/Effect - Estates.txt:168` — Modifier 'estate_citizens_lighter_taxes_privilege_mod' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:2` — Modifier 'speciality_chems_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:3` — Modifier 'speciality_slaves_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:4` — Modifier 'speciality_technology_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:5` — Modifier 'speciality_caps_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:6` — Modifier 'speciality_weaponry_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:7` — Modifier 'speciality_water_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:8` — Modifier 'speciality_explosives_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_effects/Effect - Specialization.txt:9` — Modifier 'speciality_alcohol_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:30` — Modifier 'speciality_chems_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:31` — Modifier 'speciality_slaves_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:32` — Modifier 'speciality_technology_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:33` — Modifier 'speciality_caps_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:34` — Modifier 'speciality_weaponry_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:35` — Modifier 'speciality_water_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:36` — Modifier 'speciality_explosives_modifier' is not defined in event/static/triggered modifiers
- **ERROR** `common/scripted_triggers/Triggers - Specialization.txt:37` — Modifier 'speciality_alcohol_modifier' is not defined in event/static/triggered modifiers
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:33` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:41` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:224` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:230` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:556` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:587` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:719` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/new_diplomatic_actions/01_alliance.txt:750` — Modifier 'recent_faction_interaction' has no English loc (shows its raw key)
- **INFO** `common/rebel_types/Wasteland - Slaves.txt:143` — Modifier 'slave_superiority' has no English loc (shows its raw key)
- **INFO** `events/Flavour - Great Khans.txt:29` — Modifier 'gkh_chances_map' has no English loc (shows its raw key)
- **INFO** `events/Flavour - New Vegas.txt:630` — Modifier 'nvg_street_vendor_hike' has no English loc (shows its raw key)
- **INFO** `events/Flavour - New Vegas.txt:640` — Modifier 'nvg_street_vendor_lower' has no English loc (shows its raw key)
- **INFO** `events/Flavour - New Vegas.txt:721` — Modifier 'nvg_shady_profit' has no English loc (shows its raw key)
- **INFO** `events/Flavour - Shi.txt:650` — Modifier 'ncr_training' has no English loc (shows its raw key)

## on-action (1)

- **ERROR** `common/on_actions/00_on_actions.txt:1201` — 'on_four_year_pulse_5' is not an on_action the engine knows (not in vanilla 00_on_actions.txt): it never fires

## scripted-param (105)

- **INFO** `common/scripted_effects/Effect - Advisors.txt:59` — 'internal_advisor_generation_effect' is passed 'advisor_type_if_not_state', which its definition never uses (definition common/scripted_effects/Effect - Advisors.txt:23)
- **INFO** `common/scripted_effects/Effect - Advisors.txt:70` — 'internal_advisor_generation_effect' is passed 'advisor_type_if_not_state', which its definition never uses (definition common/scripted_effects/Effect - Advisors.txt:23)
- **INFO** `common/scripted_effects/Effect - Advisors.txt:78` — 'internal_advisor_generation_effect' is passed 'advisor_type_if_not_state', which its definition never uses (definition common/scripted_effects/Effect - Advisors.txt:23)
- **INFO** `common/scripted_effects/Effect - Advisors.txt:87` — 'internal_advisor_generation_effect' is passed 'advisor_type_if_not_state', which its definition never uses (definition common/scripted_effects/Effect - Advisors.txt:23)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1005` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1006` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1007` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1008` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1009` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1010` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1011` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1012` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1013` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1014` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1015` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1016` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1017` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1018` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1019` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1020` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1021` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1022` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1023` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1024` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1025` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1026` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1027` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1028` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1029` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1030` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1031` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1032` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1033` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1034` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1035` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1036` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1037` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1038` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1039` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1040` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1041` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1042` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1043` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1044` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1045` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1046` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1047` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1048` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1049` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1050` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1051` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1052` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1053` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1054` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1055` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1056` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1057` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1058` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1059` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1060` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1061` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1062` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1063` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1064` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1065` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1066` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1067` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1068` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1069` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1070` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1071` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1072` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1073` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1074` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1075` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1076` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1077` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1078` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1079` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1080` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1081` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1082` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1083` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1084` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1085` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1086` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1087` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1088` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1089` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1090` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1091` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1092` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1093` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1094` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1095` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1096` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1097` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1098` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1099` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1100` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1101` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1102` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1103` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1104` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)
- **INFO** `common/scripted_effects/Effect - Estates.txt:1105` — 'seize_land_effect' is passed 'scale', which its definition never uses (definition common/scripted_effects/Effect - Estates.txt:791)

## tags (46)

- **WARN** `common/country_tags/00_countries.txt:76` — Tag LPN has no name loc key 'LPN'
- **WARN** `common/country_tags/00_countries.txt:76` — Tag LPN has no adjective loc key 'LPN_ADJ'
- **WARN** `common/country_tags/00_countries.txt:76` — Tag LPN has no flag gfx/flags/LPN.tga
- **WARN** `common/country_tags/00_countries.txt:107` — Tag CPY has no flag gfx/flags/CPY.tga
- **WARN** `common/country_tags/00_countries.txt:240` — Tag NWD has no name loc key 'NWD'
- **WARN** `common/country_tags/00_countries.txt:240` — Tag NWD has no adjective loc key 'NWD_ADJ'
- **INFO** `common/countries/AKR - Akron.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/ALT - Altoona.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/AMA - Amaril.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/APP - Appleton.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/ASH - The Ashen.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/BSL - Beastlords.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/DAL - Dallas.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/DEL - Delphia.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/DOC - Doch.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/DRH - Dirt Haven.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/ESC - Escali.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/GMR - Gammorin's Remnants.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/HVL - Hovel.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/IKT - Ikthan.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/INC - Indiana Chapter.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/KTC - Kisatchie.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/MNC - Minnesota Chapter.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/NKR - Nukaroll.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/OKL - Oklama.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/OVB - Overburg.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/PAM - Pamipa.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/RDW - Redwood.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/RMS - Red Mesa.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/RVM - Reaver Movement.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/SAD - Sandorians.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/SIC - Sin City.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/SKP - Spiked Palm.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/SLT - Saltlicks.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/SML - Smoulder.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/SPF - Springfield.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/TAB - The Abbey.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/TCO - The Corpse.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/TEX - Texak.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/TIO - Tioga.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/TRT - Trinity.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/TSF - Rustfang.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/TSG - Tsegi.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/VIG - Vinchenzo Gang.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/WIC - Withered Claw.txt` — Country file is not referenced by any country_tags entry (unused)
- **INFO** `common/countries/YTK - Yellowtuck.txt` — Country file is not referenced by any country_tags entry (unused)

## unknown-key (1)

- **WARN** `common/scripted_triggers/Triggers - Pops.txt:76` — Unknown key 'is_tribal_administration_administration': not an engine trigger/effect/scope seen in vanilla or script_docs, nor a mod scripted effect/trigger

## variable (1)

- **WARN** `common/government_reforms/05 - Reforms - Universal.txt:396` — Variable 'race_id' is read but never written by mod script (reads as 0) (read 8×)
