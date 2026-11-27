using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    public static partial class LogicSmokeTests
    {
        private static void RunPdfEventsAndTraitsSmokeTests(GameState state, GameConfig config)
        {
            List<EventDefinition> defaults = EventLibrary.CreateDefaults();
            Check(defaults.Count == 22, $"default event count is 22 (4 relationship + 11 PDF + 3 Danger + 4 Ship), got {defaults.Count}");

            HashSet<string> expectedIds = new HashSet<string>
            {
                "argument", "breakup", "hate_to_love", "relationship_breakup",
                "forest_giant_mushroom", "ruined_city_wind_beams", "small_town_children",
                "nomad_settlement_caravan", "desert_mirage_oasis", "ocean_calm_shore",
                "farm_united_family", "dense_forest_canopy", "theme_park_rusted_rides",
                "abandoned_church_cross", "bunker_buried_hatch"
            };

            HashSet<string> foundIds = new HashSet<string>();
            EventDefinition forestEvt = null;
            EventDefinition oceanEvt = null;
            EventDefinition desertEvt = null;
            EventDefinition bunkerEvt = null;

            foreach (EventDefinition evt in defaults)
            {
                if (evt == null)
                    continue;

                foundIds.Add(evt.eventId);
                if (evt.eventId == "forest_giant_mushroom") forestEvt = evt;
                else if (evt.eventId == "ocean_calm_shore") oceanEvt = evt;
                else if (evt.eventId == "desert_mirage_oasis") desertEvt = evt;
                else if (evt.eventId == "bunker_buried_hatch") bunkerEvt = evt;
            }

            foreach (string expected in expectedIds)
                Check(foundIds.Contains(expected), $"default event '{expected}' exists");

            Check(!foundIds.Contains("storm") && !foundIds.Contains("crate") && !foundIds.Contains("loot_clinic"),
                "old non-relationship events were removed from defaults");

            TraitId[] newTraits =
            {
                TraitId.Biologo, TraitId.Nudista, TraitId.Canibal, TraitId.Autoritario,
                TraitId.Progresista, TraitId.Endogamo, TraitId.Discapacitado, TraitId.Perezoso,
                TraitId.Creyente, TraitId.Ateo, TraitId.Inmaduro, TraitId.Madurito,
                TraitId.Filosofo, TraitId.Cientifico
            };

            foreach (TraitId trait in newTraits)
            {
                string key = $"trait.{trait}.name";
                Check(Localization.TryGetEntry(key, out string en, out string es)
                      && !string.IsNullOrEmpty(en) && !string.IsNullOrEmpty(es),
                    $"localization exists for {trait}");
            }

            int forestNodeIdx = state.MapNodes.FindIndex(n => n != null && n.biome != null && n.biome.category == BiomeCategory.Forest);
            int desertNodeIdx = state.MapNodes.FindIndex(n => n != null && n.biome != null && n.biome.category == BiomeCategory.Desert);
            int oceanNodeIdx = state.MapNodes.FindIndex(n => n != null && n.biome != null && n.biome.category == BiomeCategory.Ocean);

            Check(forestNodeIdx >= 0 && desertNodeIdx >= 0 && oceanNodeIdx >= 0, "map contains Forest, Desert, and Ocean nodes");

            if (forestNodeIdx >= 0 && desertNodeIdx >= 0 && forestEvt != null && bunkerEvt != null)
            {
                state.Map.IsLanded = false;
                state.Map.CurrentNodeIndex = forestNodeIdx;
                Check(!EventSystem.IsEligible(state, forestEvt, true), "biome event blocked while flying");
                Check(!EventSystem.IsEligible(state, bunkerEvt, true), "bunker event blocked while flying");

                state.Map.IsLanded = true;
                Check(EventSystem.IsEligible(state, forestEvt, true), "forest event eligible while landed on Forest");
                Check(EventSystem.IsEligible(state, bunkerEvt, true), "bunker event eligible while landed on Forest");

                state.Map.CurrentNodeIndex = desertNodeIdx;
                Check(!EventSystem.IsEligible(state, forestEvt, true), "forest event blocked while landed on Desert");
                Check(EventSystem.IsEligible(state, bunkerEvt, true), "bunker event eligible while landed on Desert");
            }

            TraitDefinition natTrait = ScriptableObject.CreateInstance<TraitDefinition>();
            natTrait.id = TraitId.Naturalista;
            natTrait.displayName = "Naturalista";

            TraitDefinition belTrait = ScriptableObject.CreateInstance<TraitDefinition>();
            belTrait.id = TraitId.Creyente;
            belTrait.displayName = "Creyente";

            try
            {
                if (forestEvt != null && forestNodeIdx >= 0)
                {
                    state.Map.IsLanded = true;
                    state.Map.CurrentNodeIndex = forestNodeIdx;

                    CrewMember scout = state.Crew[0];
                    scout.CustomTraits.Clear();
                    state.Crew[1].CustomTraits.Clear();
                    List<CrewMember> party = new List<CrewMember> { scout };

                    Check(!EventSystem.CanChooseOption(state, forestEvt.options[0], party),
                        "Naturalista option blocked when party lacks Naturalista");
                    Check(EventSystem.CanChooseOption(state, forestEvt.options[3], party),
                        "No-trait option stays available when party lacks traits");

                    scout.CustomTraits.Add(natTrait);
                    Check(EventSystem.CanChooseOption(state, forestEvt.options[0], party),
                        "Naturalista option unlocked when party member has Naturalista");

                    MapNodeState node = state.Map.Nodes[forestNodeIdx];
                    node.LootCharges = 0;
                    int foodBefore = state.Food;
                    EventSystem.EventResolution res = EventSystem.Resolve(state, forestEvt, 0, new List<string>(), party);
                    Check(res != null, "forest Naturalista option resolved");
                    Check(state.Food > foodBefore, "forest Naturalista granted food");
                    Check(node.LootCharges == 1, "forest Naturalista replenished current node loot charge");
                }

                if (oceanEvt != null && oceanNodeIdx >= 0)
                {
                    state.Map.IsLanded = true;
                    state.Map.CurrentNodeIndex = oceanNodeIdx;
                    CrewMember swimmer = state.Crew[0];
                    int strBefore = swimmer.Strength;
                    List<CrewMember> party = new List<CrewMember> { swimmer };
                    EventSystem.EventResolution swimRes = EventSystem.Resolve(state, oceanEvt, 3, new List<string>(), party);
                    Check(swimRes != null && swimmer.Strength == strBefore + 1, "ocean swim increased Strength permanently");
                }

                if (desertEvt != null && desertNodeIdx >= 0)
                {
                    state.Map.IsLanded = true;
                    state.Map.CurrentNodeIndex = desertNodeIdx;
                    CrewMember believer = state.Crew[0];
                    believer.CustomTraits.Add(belTrait);
                    believer.Faith = 40f;
                    List<CrewMember> party = new List<CrewMember> { believer };
                    EventSystem.EventResolution faithRes = EventSystem.Resolve(state, desertEvt, 0, new List<string>(), party);
                    Check(faithRes != null && believer.Faith > 40f, "desert believer option increased Faith");
                }
            }
            finally
            {
                Object.DestroyImmediate(natTrait);
                Object.DestroyImmediate(belTrait);
                foreach (EventDefinition evt in defaults)
                {
                    if (evt != null)
                        Object.DestroyImmediate(evt);
                }
            }

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Eventos PDF, Biomas y Rasgos completadas con éxito.");
        }
    }
}
