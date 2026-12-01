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

            RunExpeditionCinematicSmokeTests(state, config);

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Eventos PDF, Biomas y Rasgos completadas con éxito.");
        }

        private static void RunExpeditionCinematicSmokeTests(GameState state, GameConfig config)
        {
            GameDatabase realDb = UnityEditor.AssetDatabase.LoadAssetAtPath<GameDatabase>("Assets/Data/GameDatabase.asset");
            Check(realDb != null, "real GameDatabase.asset loaded for expedition cinematic checks");

            BiomeCategory[] allBiomes =
            {
                BiomeCategory.Forest,
                BiomeCategory.DenseForest,
                BiomeCategory.RuinedCity,
                BiomeCategory.SmallTown,
                BiomeCategory.NomadSettlement,
                BiomeCategory.Desert,
                BiomeCategory.Ocean,
                BiomeCategory.Farm,
                BiomeCategory.ThemePark,
                BiomeCategory.AbandonedChurch,
                BiomeCategory.Bunker
            };

            GameLanguage prevLang = Localization.CurrentLanguage;
            MapNodeDefinition tempNode = ScriptableObject.CreateInstance<MapNodeDefinition>();
            BiomeDefinition tempBiome = ScriptableObject.CreateInstance<BiomeDefinition>();
            tempNode.displayName = "Test Sector";
            tempNode.biome = tempBiome;
            EventDefinition bunkerAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<EventDefinition>("Assets/Data/Events/bunker_buried_hatch.asset");

            try
            {
                foreach (BiomeCategory cat in allBiomes)
                {
                    tempBiome.category = cat;
                    Sprite resolved = realDb != null ? realDb.ResolveExpeditionSplash(null, tempNode) : null;
                    Check(resolved != null, $"splash art resolved cleanly for biome {cat}");

                    Localization.SetLanguage(GameLanguage.English);
                    string en = ExpeditionArrivalLibrary.GetArrivalText(cat, null, tempNode, null);
                    Check(!string.IsNullOrEmpty(en) && !en.Contains("{0}") && !en.Contains("{1}"), $"EN arrival text valid for {cat}");

                    Localization.SetLanguage(GameLanguage.Spanish);
                    string es = ExpeditionArrivalLibrary.GetArrivalText(cat, null, tempNode, null);
                    Check(!string.IsNullOrEmpty(es) && !es.Contains("{0}") && !es.Contains("{1}"), $"ES arrival text valid for {cat}");
                }

                if (realDb != null && bunkerAsset != null)
                {
                    tempBiome.category = BiomeCategory.Forest;
                    Sprite arrivalForestResolved = realDb.ResolveExpeditionSplash(null, tempNode);
                    Check(arrivalForestResolved != null && arrivalForestResolved != realDb.bunkerSplashSprite,
                        "biome landing (null event) resolves host Forest splash instead of bunker splash");

                    Sprite bunkerResolved = realDb.ResolveExpeditionSplash(bunkerAsset, tempNode);
                    Check(bunkerResolved != null && bunkerResolved == realDb.bunkerSplashSprite,
                        "bunker event resolves bunker splash art regardless of host node biome");
                }

                EventDefinition survivorAsset = UnityEditor.AssetDatabase.LoadAssetAtPath<EventDefinition>("Assets/Data/Events/survivor_encounter.asset");
                Check(survivorAsset != null, "survivor_encounter event asset exists");
                if (survivorAsset != null)
                {
                    Check(survivorAsset.options.Count == 3, "survivor_encounter has three options");
                    Check(survivorAsset.options[0].requiredTrait == TraitId.Filosofo
                          && survivorAsset.options[0].requiresTraitPresent
                          && survivorAsset.options[0].requiresFreeBed,
                        "survivor Filosofo option is trait-gated and needs a free bed");
                    Check(survivorAsset.options[1].hasSuccessChance
                          && Mathf.Approximately(survivorAsset.options[1].successChancePercent, 50f)
                          && survivorAsset.options[1].requiresFreeBed,
                        "survivor plain option is a 50% recruit requiring a free bed");
                    Check(survivorAsset.options[2].defaultOutcome != null
                          && !survivorAsset.options[2].defaultOutcome.recruit,
                        "survivor send-away option never recruits");
                }
            }
            finally
            {
                Localization.SetLanguage(prevLang);
                Object.DestroyImmediate(tempNode);
                Object.DestroyImmediate(tempBiome);
            }

            if (realDb != null)
            {
                GameObject tempGo = new GameObject("SmokeTestCinematicCtrl");
                try
                {
                    GameController ctrl = tempGo.AddComponent<GameController>();
                    ctrl.Initialize(realDb);
                    ctrl.State.IsInitialEmbarkationPending = false;

                    int targetNodeIdx = ctrl.State.MapNodes.FindIndex(n => n != null && n.biome != null && n.biome.category != BiomeCategory.CentralHub);
                    if (targetNodeIdx >= 0)
                    {
                        ctrl.State.Map.CurrentNodeIndex = targetNodeIdx;
                        ctrl.State.Map.IsLanded = true;
                        CrewMember explorer = ctrl.State.Crew[0];

                        bool started = ctrl.StartLoot(new[] { explorer });
                        Check(started && ctrl.State.Map.Expedition != null, "cinematic smoke test dispatched expedition");

                        bool completed = ctrl.CompleteExpeditionForCinematic();
                        Check(completed && ctrl.State.Map.Expedition == null && !explorer.IsOnExpedition,
                            "CompleteExpeditionForCinematic resolves expedition immediately and clears off-ship flag");
                        Check(ctrl.HasPendingEvent || ctrl.HasLootResult,
                            "CompleteExpeditionForCinematic opens Loot event or applies base loot");

                        if (ctrl.HasPendingEvent && ctrl.PendingEvent != null && ctrl.PendingEvent.options.Count > 0)
                        {
                            int optIdx = ctrl.PendingEvent.options.Count - 1;
                            Check(ctrl.ChooseEventOption(optIdx), "cinematic loot event option chosen cleanly");
                            ctrl.DismissEvent();
                            if (ctrl.HasPendingEvent && ctrl.PendingEvent.options.Count > 0)
                            {
                                ctrl.ChooseEventOption(ctrl.PendingEvent.options.Count - 1);
                                ctrl.DismissEvent();
                            }
                            Check(!ctrl.HasPendingEvent, "all expedition cinematic events dismissed cleanly");
                        }
                    }

                    VerifyGroundFilteringAndResourceMath(ctrl.State);
                }
                finally
                {
                    Object.DestroyImmediate(tempGo);
                }
            }

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Cinemática de Expedición completadas con éxito.");
        }

        private static void VerifyGroundFilteringAndResourceMath(GameState testState)
        {
            List<EventDefinition> defaults = EventLibrary.CreateDefaults();
            int checkedDanger = 0;
            foreach (EventDefinition evt in defaults)
            {
                if (evt == null || evt.category != EventCategory.Danger)
                    continue;

                checkedDanger++;
                Check(!evt.isShipHullEvent, $"default Danger event '{evt.eventId}' is not flagged as ship-hull only");
                Localization.SetLanguage(GameLanguage.English);
                string enDesc = (evt.GetDescription() ?? string.Empty).ToLowerInvariant();
                Localization.SetLanguage(GameLanguage.Spanish);
                string esDesc = (evt.GetDescription() ?? string.Empty).ToLowerInvariant();
                Check(!enDesc.Contains("beneath the gondola") && !enDesc.Contains("lower tackle") && !enDesc.Contains("hull ribs"),
                    $"default Danger event '{evt.eventId}' EN copy is ground-coherent");
                Check(!esDesc.Contains("bajo la góndola") && !esDesc.Contains("cuadernas") && !esDesc.Contains("aparejo inferior"),
                    $"default Danger event '{evt.eventId}' ES copy is ground-coherent");
            }
            Check(checkedDanger >= 3, $"validated {checkedDanger} default Danger events for ground coherence");

            EventOption dummyOpt = new EventOption { labelEnglish = "Test", defaultOutcome = new EventOutcome() };

            EventDefinition shipOnly = ScriptableObject.CreateInstance<EventDefinition>();
            shipOnly.eventId = "test_ship_gondola";
            shipOnly.category = EventCategory.Danger;
            shipOnly.isShipHullEvent = true;
            shipOnly.weight = 100f;
            shipOnly.cooldownTurns = 0;
            shipOnly.options.Add(dummyOpt);

            EventDefinition gondolaCopy = ScriptableObject.CreateInstance<EventDefinition>();
            gondolaCopy.eventId = "test_gondola_text";
            gondolaCopy.category = EventCategory.Danger;
            gondolaCopy.descriptionEnglish = "Creatures cling beneath the gondola.";
            gondolaCopy.weight = 100f;
            gondolaCopy.cooldownTurns = 0;
            gondolaCopy.options.Add(dummyOpt);

            EventDefinition groundOk = ScriptableObject.CreateInstance<EventDefinition>();
            groundOk.eventId = "test_ground_ambush";
            groundOk.category = EventCategory.Danger;
            groundOk.descriptionEnglish = "Raiders ambush the ground patrol on the ridge.";
            groundOk.weight = 1f;
            groundOk.cooldownTurns = 0;
            groundOk.options.Add(dummyOpt);

            try
            {
                if (testState != null)
                {
                    testState.Map.IsLanded = true;
                    List<EventDefinition> customPool = new List<EventDefinition> { shipOnly, gondolaCopy, groundOk };
                    EventDefinition picked = EventSystem.SelectGroundEvent(testState, customPool, EventCategory.Danger, true);
                    Check(picked == groundOk, "EventSystem.SelectGroundEvent excludes ship-hull and gondola events");
                }
            }
            finally
            {
                Object.DestroyImmediate(shipOnly);
                Object.DestroyImmediate(gondolaCopy);
                Object.DestroyImmediate(groundOk);
            }

            LootSystem.ExpeditionResourceDelta mixed = LootSystem.ReconcileExpeditionResourceDelta(10, 13, 5, 2);
            Check(mixed.Net == 3 && mixed.Gained == 5 && mixed.Spent == 2 && !mixed.WasCapped,
                "expedition resource breakdown reconciles +5 gained / -2 spent = +3 net");

            LootSystem.ExpeditionResourceDelta negative = LootSystem.ReconcileExpeditionResourceDelta(10, 7, 2, 5);
            Check(negative.Net == -3 && negative.Gained == 2 && negative.Spent == 5 && !negative.WasCapped,
                "expedition negative net resource balance preserves -3 without clamping to 0");

            LootSystem.ExpeditionResourceDelta capped = LootSystem.ReconcileExpeditionResourceDelta(48, 50, 6, 1);
            Check(capped.Net == 2 && capped.Gained == 6 && capped.Spent == 1 && capped.WasCapped,
                "expedition capped resource balance detects storage cap and reports exact net +2");

            LootSystem.ExpeditionResourceDelta cleanGain = LootSystem.ReconcileExpeditionResourceDelta(10, 14, 4, 0);
            Check(cleanGain.Net == 4 && cleanGain.Gained == 4 && cleanGain.Spent == 0 && !cleanGain.WasCapped,
                "expedition pure gain resource summary reports exact +4");
        }
    }
}
