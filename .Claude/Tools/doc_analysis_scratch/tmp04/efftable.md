| `check_if_non_state_advisor_effect` | Advisors | - | Sets flags used when generating advisors (use in immediate) |
| `erase_advisor_flags_effect` | Advisors | - | Clears advisor-generation flags |
| `internal_advisor_generation_effect` | Advisors | advisor_type, advisor_type_if_not_state, skill, discount | trigger_switch on flags -> define_advisor (internal helper) |
| `generate_advisor_of_type_and_semi_random_religion_effect` | Advisors | advisor_type, advisor_type_if_not_state, scaled_skill, skill, discount | Advisor of type, religion semi-random (vanilla port) |
| `generate_scaled_advisor_of_type_and_religion_effect` | Advisors | type, religion, discount | define_advisor with skill scaled by monthly income |
| `generate_traitor_advisor_effect` | Advisors | skill_level | Vanilla-port traitor advisor |
| `generate_exile_advisor_effect` | Advisors | advisor_type | Vanilla-port exile advisor |
| `kill_advisor_by_category_effect` | Advisors | - | Remove advisor of ADM/DIP/MIL = yes |
| `remove_advisor_adm_effect` | Advisors | - | Remove ADM advisor |
| `remove_advisor_dip_effect` | Advisors | - | Remove DIP advisor |
| `remove_advisor_mil_effect` | Advisors | - | Remove MIL advisor |
| `pick_type_of_administrative_advisor` | Advisors | - | random_list sets generate_fm_<type> country flag (ADM) |
| `clear_random_administrative_advisor_generation_flags` | Advisors | - | Clears generate_fm_* ADM flags |
| `generate_scaled_administrative_advisor_of_religion_effect` | Advisors | religion, discount | Spawn scaled ADM advisor of picked type |
| `pick_type_of_diplomatic_advisor` | Advisors | - | random_list sets generate_fm_<type> flag (DIP) |
| `clear_random_diplomatic_advisor_generation_flags` | Advisors | - | Clears generate_fm_* DIP flags |
| `generate_scaled_diplomatic_advisor_of_religion_effect` | Advisors | religion, discount | Spawn scaled DIP advisor of picked type |
| `pick_type_of_military_advisor` | Advisors | - | random_list sets generate_fm_<type> flag (MIL) |
| `clear_random_military_advisor_generation_flags` | Advisors | - | Clears generate_fm_* MIL flags |
| `generate_scaled_military_advisor_of_religion_effect` | Advisors | religion, discount | Spawn scaled MIL advisor (needs pick_type_of_military_advisor first) |
| `setup_bunker_province` | Bunker System | - | Province: add badly_managed_bunker + bunker_depth_level_0..10 province-triggered modifiers (BoS/Enclave owners) |
| `setup_bunker_depth_levels` | Bunker System | - | Province: set province_bunker_level 1..10 from development (5 dev per level) |
| `downgrade_bunker_status` | Bunker System | - | Province: province_bunker_level -1 |
| `update_bunker_status` | Bunker System | - | Province: raise level when dev crosses next 5-dev threshold |
| `assess_bunker_status` | Bunker System | - | Province: lower level when dev falls below threshold |
| `apply_caravan_modifier` | Caravan | MODIFIER | Adds caravan_cooldown (1800d) and steps $MODIFIER$_1..5 up one tier |
| `apply_regional_tag_cost` | Country Switch | - | add_years_of_income = -1 |
| `apply_tag_switch_effect` | Country Switch | - | swap_free_idea_group + swap_non_generic_missions |
| `add_prewar_regional_tag_bonus` | Country Switch | - | old_world_legacy modifier + 25 prestige |
| `add_postwar_regional_tag_bonus` | Country Switch | - | wasteland_notoriety modifier + 25 prestige |
| `apply_cultural_propaganda_effect` | Cultural Propaganda | - | Fires fallout_cultural_propaganda.2 on owner of event_target:selected_domain_province |
| `clear_siege_doctrine_flags` | Doctrines | - | clr siege_type_1..7 |
| `siege_doctrine_effect` | Doctrines | - | on_siege_lost_province: applies FROM's siege_type_N doctrine (spend MIL for extra effects) |
| `clear_homeland_doctrine_flags` | Doctrines | - | clr homeland_type_1..4 |
| `homeland_doctrine_effect` | Doctrines | - | on_siege_won_province: homeland_type_N effects |
| `clear_rebel_doctrine_flags` | Doctrines | - | clr rebel_doctrine_type_1..4 |
| `rebel_doctrine_effect` | Doctrines | - | on_siege_won_province: insurrection doctrine effects |
| `doctrine_on_war_won_effect` | Doctrines | - | on_war_won: doctrine payoffs (ROOT winner, FROM loser) |
| `reset_domain_selection` | Domain System | - | clr selected_domain_province on owned provinces |
| `reset_domain_options` | Domain System | - | clr show_domain_option_1..99 |
| `build_domain_selection_list` | Domain System | TAG | Saves up to 99 random non-capital provinces as event_target:domain_option_N, sets show_domain_option_N on $TAG$ |
| `each_estate_effect` | Estates | effect, bureaucrats_effect, traders_effect, officers_effect, citizens_effect, tribals_effect | Run $effect$ (and/or <estate>_effect) for each estate the country has |
| `on_religion_change_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_annexed_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_province_religion_converted_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_province_owner_change_estate_privileges_effect` | Estates | - | Estate privilege on_action hook (vanilla port) |
| `on_trade_good_changed_estate_privileges_effect` | Estates | - | Called from on_trade_good_changed |
| `on_loan_repaid_estate_privileges_effect` | Estates | - | Called from on_loan_repaid |
| `reapply_estate_privilege` | Estates | privilege | Remove + re-set $privilege$ if revocable (refresh) |
| `scaled_estate_bureaucrats_land_share_effect` | Estates | - | Land share scaled helper (bureaucrats) |
| `scaled_estate_traders_land_share_effect` | Estates | - | Land share scaled helper (traders) |
| `scaled_estate_officers_land_share_effect` | Estates | - | Land share scaled helper (officers) |
| `scaled_estate_citizens_land_share_effect` | Estates | - | Land share scaled helper (citizens) |
| `scaled_estate_tribals_land_share_effect` | Estates | - | Land share scaled helper (tribals) |
| `scaled_estate_land_share_add_effect` | Estates | estate | Add land share to $estate$ scaled |
| `scaled_estate_land_share_reduce_effect` | Estates | estate | Reduce land share of $estate$ scaled |
| `seize_land_from_estate` | Estates | ESTATE | -5% land share, -10 loyalty for $ESTATE$ |
| `seize_land_effect` | Estates | - | Seize-land menu helper |
| `spawn_rebels_from_unhappy_estate` | Estates | ESTATE, REBEL, SIZE | Spawn $REBEL$ of $SIZE$ in capital area if estate_$ESTATE$ loyalty < 30 |
| `pick_random_estate_if_present` | Estates | flag, estate_action | Pick random present estate not flagged estate_<e>_$flag$; optional $estate_action$ = estate |
| `give_estate_land_share_small` | Estates | estate | +1% land to $estate$ |
| `give_estate_land_share_medium` | Estates | estate | +2% land |
| `give_estate_land_share_large` | Estates | estate | +3% land |
| `give_estate_land_share_massive` | Estates | estate | +5% land |
| `give_estate_land_share_gigantic` | Estates | estate | +10% land |
| `give_estate_land_share_init` | Estates | estate | Initial land grant |
| `take_estate_land_share_small` | Estates | estate | -1% land from $estate$ |
| `take_estate_land_share_medium` | Estates | estate | -2% land |
| `take_estate_land_share_large` | Estates | estate | -3% land |
| `take_estate_land_share_massive` | Estates | estate | -5% land |
| `take_estate_land_share_gigantic` | Estates | estate | -10% land |
| `apply_estate_monopoly_modifier` | Estates | privilege | Monopoly modifier for $privilege$ (vanilla port) |
| `remove_estate_monopoly_modifier` | Estates | privilege | Remove monopoly modifier for $privilege$ |
| `spawn_rebels_seize_land_switch` | Estates | - | Rebel spawn after land seizure |
| `sell_titles_amount_small` | Estates | ESTATE | If sell_titles_to_$ESTATE$: +5% land share, +0.5y estate land income |
| `sell_titles_amount_medium` | Estates | ESTATE | Sell titles (medium) |
| `sell_titles_amount_large` | Estates | ESTATE | Sell titles (large) |
| `sell_titles_amount_huge` | Estates | ESTATE | Sell titles (huge) |
| `execute_estate_leader` | Estates | ESTATE | -1 stab, -25 influence (20y), -25 loyalty to $ESTATE$ |
| `add_stability_or_adm_power` | Gameplay | - | +1 stab, or +50 ADM if stab >= 3 |
| `spawn_pretender_rebels` | Gameplay | SIZE, UNREST, TAG | spawn_rebels pretender_rebels size $SIZE$ unrest $UNREST$ friend $TAG$ |
| `increase_legitimacy_small_effect` | Gameplay | - | Gov-aware legitimacy/equivalent +small |
| `increase_legitimacy_medium_effect` | Gameplay | - | Gov-aware legitimacy +medium |
| `reduce_legitimacy_small_effect` | Gameplay | - | Gov-aware legitimacy -small |
| `reduce_legitimacy_medium_effect` | Gameplay | - | Gov-aware legitimacy -medium |
| `increase_religious_currency_effect` | Gameplay | - | Religion-aware currency (piety/fervor/...) + |
| `reduce_religious_currency_effect` | Gameplay | - | Religion-aware currency - |
| `add_mutual_opinion_modifier_effect` | General | scope_country, opinion_modifier | Opinion modifier both ways with $scope_country$ |
| `add_or_extend_province_modifier_effect` | General | MODIFIER, DURATION | Extend $MODIFIER$ by $DURATION$ or add it |
| `grant_immortality` | General | - | add_ruler_modifier immortality (permanent) |
| `damage_legitimacy_rebels` | General | - | -50 legitimacy/republican tradition/horde unity/devotion by gov type |
| `choose_random_development_bonus_effect` | General | - | Sets one of add_base_{tax,production,manpower}_flag on province |
| `apply_random_development_bonus_bonus_effect` | General | - | Applies dev bonus per flag |
| `clear_random_development_bonus_flags_effect` | General | - | Clears those flags |
| `add_scaled_estate_advisor` | Generic Effects | ESTATE, COST, ADVISOR, HIGH, MED | Estate-influence-scaled advisor (vanilla port) |
| `add_scaled_estate_advisor_internal` | Generic Effects | ESTATE, HIGH, ADVISOR, COST, MED | Internal helper |
| `add_scaled_adm_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add adm_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_dip_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add dip_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_mil_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add mil_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_yearly_gold` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add yearly_gold: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_yearly_manpower` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add yearly_manpower: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_yearly_sailors` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add yearly_sailors: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_army_tradition` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add army_tradition: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_navy_tradition` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add navy_tradition: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_army_professionalism` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add army_professionalism: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_absolutism` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add absolutism: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_legitimacy_value` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add legitimacy_value: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_mil_soc` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add mil_soc: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_tribal_allegiance` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add tribal_allegiance: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_general` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add general: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_admiral` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add admiral: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_conquistador` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add conquistador: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_explorer` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add explorer: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_rr_authority` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add rr_authority: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_rr_doom` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add rr_doom: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_fervor` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add fervor: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_karma` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add karma: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_church_power` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add church_power: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_papal_influence` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add papal_influence: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_patriarch_authority` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add patriarch_authority: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_harmony` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add harmony: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_piety` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add piety: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_prestige` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add prestige: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_mercantilism` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add mercantilism: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_splendor` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add splendor: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_corruption` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add corruption: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_inflation` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add inflation: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_war_exhaustion` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add war_exhaustion: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_reform_progress` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add reform_progress: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `add_scaled_innovativeness` | Generic Effects | ESTATE, LOW, MED, HIGH, MAX | Add innovativeness: LOW/MED/HIGH/MAX by $ESTATE$ influence <50/50-75/75-100/100 |
| `randomise_goods_price` | Goods Price | - | on_yearly_pulse: random change_price shortage/surplus on a trade good (1095d) |
| `change_government_effect` | Government | TYPE, REFORM, LEGACY | change_government $TYPE$ + add_government_reform $REFORM$ (Dharma) else set_legacy_government $LEGACY$ |
| `ideagroups_on_battle_lost_country_effect` | Ideagroups | - | on_battle_lost_country: fallout_law_ideas_2 capture-general events (fallout_ideagroups.10/.11) |
| `execute_event_immediate` | Missions | EVENT | Fire $EVENT$ now, set mission_active flag + tooltip |
| `execute_event_in_5_years` | Missions | EVENT | Fire $EVENT$ in 1800 days, set mission_active |
| `execute_event_in_10_years` | Missions | EVENT | Fire $EVENT$ in 10y |
| `execute_event_in_15_years` | Missions | EVENT | Fire $EVENT$ in 15y |
| `execute_event_in_20_years` | Missions | EVENT | Fire $EVENT$ in 20y |
| `execute_event_in_25_years` | Missions | EVENT | Fire $EVENT$ in 25y |
| `trigger_mission_cooldown` | Missions | - | mission_cooldown modifier 365d |
| `reset_teleport_options` | Molecular Relocation | - | clr show_portal_option_1..99 |
| `reset_teleport_selection` | Molecular Relocation | - | clr selected_*_portal_province flags |
| `build_start_portal_list` | Molecular Relocation | - | Saves owned provinces with ROOT units as start_portal_option_N |
| `build_hostile_end_portal_list` | Molecular Relocation | TAG | Saves $TAG$ provinces as end portal options (show_portal_option_N) |
| `set_head_of_faction` | NCR Faction | faction | Move head_of_$faction$ modifier to this country |
| `set_member_of_faction` | NCR Faction | faction | Add member_of_$faction$ |
| `destroy_faction` | NCR Faction | faction | Remove head/member modifiers from all, clr $faction$_exists |
| `update_faction_modifier` | NCR Faction | FACTION_MODIFIER_FLAG, FACTION, MODIFIER | Monthly: step members' $MODIFIER$_1..3 to match global $FACTION_MODIFIER_FLAG$_N |
| `show_faction_modifier_leader` | NCR Faction | FACTION_MODIFIER_FLAG, MODIFIER | Leader-side tooltip + advance global flag $FLAG$_1..3 |
| `build_faction_roster` | NCR Faction | FACTION | Save faction_leader and faction_member_1..20 event targets (Status Report loc) |
| `set_slavery_allowed` | National Policy | - | Tooltip only (empty hidden_effect) |
| `set_slavery_forbidden` | National Policy | - | set_estate_privilege policy_forbid_slavery |
| `set_gambling_allowed` | National Policy | - | Tooltip only |
| `set_gambling_forbidden` | National Policy | - | set_estate_privilege policy_forbid_gambling |
| `set_prostitution_allowed` | National Policy | - | Tooltip only |
| `set_prostitution_forbidden` | National Policy | - | set_estate_privilege policy_forbid_prostitution |
| `set_narcotics_allowed` | National Policy | - | Tooltip only |
| `set_narcotics_forbidden` | National Policy | - | set_estate_privilege policy_forbid_narcotics |
| `set_scavenging_allowed` | National Policy | - | Tooltip only |
| `set_scavenging_forbidden` | National Policy | - | set_estate_privilege policy_forbid_scavenging |
| `apply_nuclear_strike_effect` | Nuclear Strike | - | AE to victim(50)/others(10), nuked_province 50y on target area, kill_units, notify victim (fallout_nuclear_strike.2) |
| `set_wastelander_administration` | Pops | - | pop_administration_id = 1; tech -> tech_ncr (ncr reforms) / tech_new_vegas (new_vegas_reform) / tech_wastelander |
| `set_raider_administration` | Pops | - | pop_administration_id = 2; tech group -> tech_raider |
| `set_tribal_administration` | Pops | - | pop_administration_id = 3; tech group -> tech_tribal |
| `set_robot_administration` | Pops | - | pop_administration_id = 4; tech group -> tech_robot |
| `set_super_mutant_administration` | Pops | - | pop_administration_id = 5; tech group -> tech_super_mutant |
| `set_ghoul_administration` | Pops | - | pop_administration_id = 6; tech group -> tech_ghoul |
| `set_swampfolk_administration` | Pops | - | pop_administration_id = 7; tech group -> tech_swampfolk |
| `set_synth_administration` | Pops | - | pop_administration_id = 8; tech group unchanged (change commented out) |
| `set_rodent_administration` | Pops | - | pop_administration_id = 9; tech group -> tech_rodent |
| `set_beastlord_administration` | Pops | - | pop_administration_id = 10; tech group -> tech_beastlord |
| `set_alien_administration` | Pops | - | pop_administration_id = 11; tech group -> tech_alien |
| `set_deathclaw_administration` | Pops | - | pop_administration_id = 12; tech group -> tech_deathclaw |
| `set_fungal_administration` | Pops | - | pop_administration_id = 13; tech group -> tech_fungal |
| `set_dwarf_administration` | Pops | - | pop_administration_id = 14; tech group -> tech_dwarf |
| `set_legion_administration` | Pops | - | pop_administration_id = 15; tech group -> tech_caesars_legion |
| `set_bos_administration` | Pops | - | pop_administration_id = 16; tech group -> tech_bos |
| `set_coa_administration` | Pops | - | pop_administration_id = 17; tech group -> tech_children_of_the_atom |
| `set_vault_administration` | Pops | - | pop_administration_id = 18; tech group -> tech_vault_dweller |
| `set_institute_administration` | Pops | - | pop_administration_id = 19; tech group -> tech_commonwealth |
| `set_enclave_administration` | Pops | - | pop_administration_id = 20; tech group -> tech_enclave |
| `set_shi_administration` | Pops | - | pop_administration_id = 21; tech group -> tech_shi |
| `add_high_pop_wastelander` | Pops | - | Province: set pop_wastelander_high (removes other tiers of that type) |
| `add_med_pop_wastelander` | Pops | - | Province: set pop_wastelander_med (removes other tiers of that type) |
| `add_low_pop_wastelander` | Pops | - | Province: set pop_wastelander_low (removes other tiers of that type) |
| `add_high_pop_raider` | Pops | - | Province: set pop_raider_high (removes other tiers of that type) |
| `add_med_pop_raider` | Pops | - | Province: set pop_raider_med (removes other tiers of that type) |
| `add_low_pop_raider` | Pops | - | Province: set pop_raider_low (removes other tiers of that type) |
| `add_high_pop_tribal` | Pops | - | Province: set pop_tribal_high (removes other tiers of that type) |
| `add_med_pop_tribal` | Pops | - | Province: set pop_tribal_med (removes other tiers of that type) |
| `add_low_pop_tribal` | Pops | - | Province: set pop_tribal_low (removes other tiers of that type) |
| `add_high_pop_robot` | Pops | - | Province: set pop_robot_high (removes other tiers of that type) |
| `add_med_pop_robot` | Pops | - | Province: set pop_robot_med (removes other tiers of that type) |
| `add_low_pop_robot` | Pops | - | Province: set pop_robot_low (removes other tiers of that type) |
| `add_high_pop_super_mutant` | Pops | - | Province: set pop_super_mutant_high (removes other tiers of that type) |
| `add_med_pop_super_mutant` | Pops | - | Province: set pop_super_mutant_med (removes other tiers of that type) |
| `add_low_pop_super_mutant` | Pops | - | Province: set pop_super_mutant_low (removes other tiers of that type) |
| `add_high_pop_ghoul` | Pops | - | Province: set pop_ghoul_high (removes other tiers of that type) |
| `add_med_pop_ghoul` | Pops | - | Province: set pop_ghoul_med (removes other tiers of that type) |
| `add_low_pop_ghoul` | Pops | - | Province: set pop_ghoul_low (removes other tiers of that type) |
| `add_high_pop_swampfolk` | Pops | - | Province: set pop_swampfolk_high (removes other tiers of that type) |
| `add_med_pop_swampfolk` | Pops | - | Province: set pop_swampfolk_med (removes other tiers of that type) |
| `add_low_pop_swampfolk` | Pops | - | Province: set pop_swampfolk_low (removes other tiers of that type) |
| `add_high_pop_synth` | Pops | - | Province: set pop_synth_high (removes other tiers of that type) |
| `add_med_pop_synth` | Pops | - | Province: set pop_synth_med (removes other tiers of that type) |
| `add_low_pop_synth` | Pops | - | Province: set pop_synth_low (removes other tiers of that type) |
| `add_high_pop_rodent` | Pops | - | Province: set pop_rodent_high (removes other tiers of that type) |
| `add_med_pop_rodent` | Pops | - | Province: set pop_rodent_med (removes other tiers of that type) |
| `add_low_pop_rodent` | Pops | - | Province: set pop_rodent_low (removes other tiers of that type) |
| `add_high_pop_beastlord` | Pops | - | Province: set pop_beastlord_high (removes other tiers of that type) |
| `add_med_pop_beastlord` | Pops | - | Province: set pop_beastlord_med (removes other tiers of that type) |
| `add_low_pop_beastlord` | Pops | - | Province: set pop_beastlord_low (removes other tiers of that type) |
| `add_high_pop_alien` | Pops | - | Province: set pop_alien_high (removes other tiers of that type) |
| `add_med_pop_alien` | Pops | - | Province: set pop_alien_med (removes other tiers of that type) |
| `add_low_pop_alien` | Pops | - | Province: set pop_alien_low (removes other tiers of that type) |
| `add_high_pop_deathclaw` | Pops | - | Province: set pop_deathclaw_high (removes other tiers of that type) |
| `add_med_pop_deathclaw` | Pops | - | Province: set pop_deathclaw_med (removes other tiers of that type) |
| `add_low_pop_deathclaw` | Pops | - | Province: set pop_deathclaw_low (removes other tiers of that type) |
| `add_high_pop_fungal` | Pops | - | Province: set pop_fungal_high (removes other tiers of that type) |
| `add_med_pop_fungal` | Pops | - | Province: set pop_fungal_med (removes other tiers of that type) |
| `add_low_pop_fungal` | Pops | - | Province: set pop_fungal_low (removes other tiers of that type) |
| `add_high_pop_dwarf` | Pops | - | Province: set pop_dwarf_high (removes other tiers of that type) |
| `add_med_pop_dwarf` | Pops | - | Province: set pop_dwarf_med (removes other tiers of that type) |
| `add_low_pop_dwarf` | Pops | - | Province: set pop_dwarf_low (removes other tiers of that type) |
| `add_high_pop_legion` | Pops | - | Province: set pop_legion_high (removes other tiers of that type) |
| `add_med_pop_legion` | Pops | - | Province: set pop_legion_med (removes other tiers of that type) |
| `add_low_pop_legion` | Pops | - | Province: set pop_legion_low (removes other tiers of that type) |
| `add_high_pop_bos` | Pops | - | Province: set pop_bos_high (removes other tiers of that type) |
| `add_med_pop_bos` | Pops | - | Province: set pop_bos_med (removes other tiers of that type) |
| `add_low_pop_bos` | Pops | - | Province: set pop_bos_low (removes other tiers of that type) |
| `add_high_pop_coa` | Pops | - | Province: set pop_coa_high (removes other tiers of that type) |
| `add_med_pop_coa` | Pops | - | Province: set pop_coa_med (removes other tiers of that type) |
| `add_low_pop_coa` | Pops | - | Province: set pop_coa_low (removes other tiers of that type) |
| `add_high_pop_vault_dweller` | Pops | - | Province: set pop_vault_dweller_high (removes other tiers of that type) |
| `add_med_pop_vault_dweller` | Pops | - | Province: set pop_vault_dweller_med (removes other tiers of that type) |
| `add_low_pop_vault_dweller` | Pops | - | Province: set pop_vault_dweller_low (removes other tiers of that type) |
| `add_high_pop_institute` | Pops | - | Province: set pop_institute_high (removes other tiers of that type) |
| `add_med_pop_institute` | Pops | - | Province: set pop_institute_med (removes other tiers of that type) |
| `add_low_pop_institute` | Pops | - | Province: set pop_institute_low (removes other tiers of that type) |
| `add_high_pop_enclave` | Pops | - | Province: set pop_enclave_high (removes other tiers of that type) |
| `add_med_pop_enclave` | Pops | - | Province: set pop_enclave_med (removes other tiers of that type) |
| `add_low_pop_enclave` | Pops | - | Province: set pop_enclave_low (removes other tiers of that type) |
| `add_high_pop_shi` | Pops | - | Province: set pop_shi_high (removes other tiers of that type) |
| `add_med_pop_shi` | Pops | - | Province: set pop_shi_med (removes other tiers of that type) |
| `add_low_pop_shi` | Pops | - | Province: set pop_shi_low (removes other tiers of that type) |
| `upgrade_pop` | Pops | TYPE | Province pop $TYPE$: none->low->med->high |
| `downgrade_pop` | Pops | TYPE | Province pop $TYPE$: high->med->low->none |
| `downgrade_all_pop` | Pops | - | downgrade_pop for every type |
| `add_base_pops` | Pops | TYPE | All owned provinces get $TYPE$ pop: dev<8 low, 8-15 med, >=16 high |
| `add_pops_to_terrain` | Pops | TERRAIN, TYPE | As add_base_pops but only has_terrain = $TERRAIN$ |
| `update_random_seed` | Random | - | Monthly: set exactly one random_seed_1..10 country flag |
| `apply_religious_propaganda_effect` | Religious Propaganda | - | Fires fallout_religious_propaganda.2 on owner of selected_domain_province |
| `set_scavenging_variables` | Scavenging | - | Init stash_* variables to 0 (startup.2) |
| `start_scavenging_expedition` | Scavenging | - | Flags scavenging_expedition_begins/active; expedition_progress=0, cap 6 (random focus) or 20, -2 with scavenging_encourged_reform |
| `advance_expedition_progress` | Scavenging | - | expedition_progress +1 (clamped to cap) |
| `advance_expedition_progress_massively` | Scavenging | - | expedition_progress +3 (clamped) |
| `reduce_expedition_progress` | Scavenging | - | -1; ends expedition if < 0 |
| `reset_expedition` | Scavenging | - | expedition_progress = 0 |
| `end_scavenging_expedition` | Scavenging | - | Fires fallout_scavenging.101, clears flags/progress |
| `unlock_schematic` | Schematics | schematic | set schematic_$schematic$ flag + global discovered_schematic_$schematic$ |
| `remove_schematic` | Schematics | schematic | clr both flags |
| `steal_schematic` | Schematics | schematic | Give schematic to ROOT; target (event_target:schematic_heist_target) gets schematic_$schematic$_stolen and loses it |
| `transfer_schematics` | Schematics | - | transfer_schematic for every schematic (on_annexed) |
| `transfer_schematic` | Schematics | schematic | Move schematic_$schematic$ flag from FROM to ROOT |
| `save_schematic_location` | Schematics | schematic | Save current_owner_$schematic$ event target (REB if undiscovered) |
| `reset_heist__raider` | Schematics | - | Clear heist flags on raider |
| `reset_heist__target` | Schematics | - | Clear heist flags on target |
| `schematic_focus_cost` | Schematics | - | -500/-300/-150 ducats by is_primitive/urban_scavenger |
| `clear_schematic_focus` | Schematics | - | clr schematic_focus_* flags |
| `reward_schematic` | Schematics | - | Random undiscovered schematic event (fallout_schematic.N) per focus flag |
| `for` | Scripting | amount, effect | Loop: run $effect$ $amount$ times (ForLoopCounter variable; by Stiopa) |
| `set_default_variables` | Setup | - | nuke_stockpile = 0 (startup.2, on_country_creation) |
| `spawn_elite_infantry` | Special Units | ESTATE | Spawns rajput_infantry at capital scaled by provinces with $ESTATE$ (legacy) |
| `spawn_elite_cavalry` | Special Units | ESTATE | Elite cavalry variant (legacy) |
| `spawn_infantry` | Special Units | ESTATE | Infantry scaled by $ESTATE$ provinces |
| `spawn_cavalry` | Special Units | ESTATE | Cavalry scaled by $ESTATE$ provinces |
| `clear_specialization_modifiers_effect` | Specialization | - | Remove speciality_*_modifier (modifiers undefined: dead) |
| `conduct_subject_investment` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Pay gold+power (250/500/1000/... and 50/100/150) and step subject_$TYPE$_N on event_target:current_subject |
| `subject_investment_lack_gold` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Tooltip branch: insufficient gold |
| `subject_investment_lack_power` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Tooltip branch: insufficient power |
| `subject_investment_lack_all` | Subject Management | TYPE, [[adm_type]]/[[dip_type]]/[[mil_type]] | Tooltip branch: insufficient both |
| `teleport_unit_with_any_amount` | Teleport | - | Unrolled 1000..1 x inf/cav/art calls to teleport all ROOT units from chosen_start_portal to chosen_end_portal |
| `teleport_units_with_type_and_amount_effect` | Teleport | amount, [[spawn_infantry]]/[[spawn_cavalry]]/[[spawn_artillery]] | If start portal has $amount$ of type: kill_units there, spawn same via `for` at end portal |
