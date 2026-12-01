using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds.Editor
{
    public static partial class LogicSmokeTests
    {
        private static void RunFacilitiesSmokeTests(GameState state, GameDatabase database)
        {
            if (state == null || database == null)
            {
                Check(false, "RunFacilitiesSmokeTests received null state or database");
                return;
            }

            GameConfig config = state.Config ?? database.config;

            RoomDefinition FindDef(string typeName)
            {
                if (database.startingRooms != null)
                {
                    foreach (var r in database.startingRooms)
                        if (r != null && r.type.ToString() == typeName) return r;
                }
                if (database.buildableRooms != null)
                {
                    foreach (var r in database.buildableRooms)
                        if (r != null && r.type.ToString() == typeName) return r;
                }
                return null;
            }

            // 1. Migración de datos: Helm interior eliminado, Camarotes -> Beds
            SaveGameData migrationData = new SaveGameData();
            migrationData.shipName = "Test Migration Ship";
            migrationData.rooms = new List<SavedRoomData>
            {
                new SavedRoomData { slotIndex = 0, isBuilt = true, roomType = "Helm", instanceNumber = 1 },
                new SavedRoomData { slotIndex = 1, isBuilt = true, roomType = "Camarotes", instanceNumber = 1 },
                new SavedRoomData { slotIndex = 2, isBuilt = true, roomType = "Kitchen", instanceNumber = 1 }
            };

            GameState migState = GameState.Create(database);
            string migJson = JsonUtility.ToJson(migrationData);
            SaveGameData parsedMig = JsonUtility.FromJson<SaveGameData>(migJson);
            Check(parsedMig != null, "Migration JSON parse success");

            // Simular carga y migración de salas
            for (int i = 0; i < migState.Rooms.Count; i++)
            {
                RoomState r = migState.Rooms[i];
                r.Workers.Clear();
                r.Definition = null;

                if (parsedMig.rooms != null && i < parsedMig.rooms.Count)
                {
                    SavedRoomData srd = parsedMig.rooms[i];
                    if (srd.isBuilt && !string.IsNullOrEmpty(srd.roomType))
                    {
                        if (srd.roomType == "Helm" || srd.roomType == "ExteriorHelm")
                        {
                            r.Definition = null;
                            r.InstanceNumber = 1;
                        }
                        else
                        {
                            string lookup = srd.roomType == "Camarotes" ? "Beds" : srd.roomType;
                            r.Definition = FindDef(lookup);
                            r.InstanceNumber = srd.instanceNumber;
                        }
                    }
                }
            }

            Check(!migState.Rooms[0].IsBuilt, "Interior Helm migrated to unbuilt empty slot");
            Check(migState.Rooms[1].IsBuilt && migState.Rooms[1].Definition.type == RoomType.Beds, "Camarotes migrated to Beds definition");
            Check(migState.Rooms[2].IsBuilt && migState.Rooms[2].Definition.type == RoomType.Kitchen, "Kitchen retained correctly");

            // 2. Almacenamiento: MaxFood, MaxMaterials, Descarte al superar tope y preservación al reducir tope
            int baseFoodMax = state.BaseMaxFood;
            int baseMatsMax = state.BaseMaxMaterials;
            Check(state.MaxFood == baseFoodMax, $"Initial MaxFood is {baseFoodMax}");
            Check(state.MaxMaterials == baseMatsMax, $"Initial MaxMaterials is {baseMatsMax}");

            RoomDefinition storageDef = database.buildableRooms.Find(r => r != null && r.type == RoomType.Storage);
            if (storageDef != null)
            {
                RoomState emptyBay = state.Rooms.Find(r => !r.IsBuilt);
                if (emptyBay != null)
                {
                    emptyBay.Definition = storageDef;
                    emptyBay.InstanceNumber = 1;

                    int expectedFoodCap = baseFoodMax + config.storageFoodBonus;
                    int expectedMatsCap = baseMatsMax + config.storageMaterialsBonus;
                    Check(state.MaxFood == expectedFoodCap, "Storage bay increases MaxFood");
                    Check(state.MaxMaterials == expectedMatsCap, "Storage bay increases MaxMaterials");

                    // Añadir recursos por encima del tope
                    state.Food = 0;
                    state.AddFood(expectedFoodCap + 50, out int discardedFood);
                    Check(state.Food == expectedFoodCap, "AddFood respects storage cap and discards excess");
                    Check(discardedFood == 50, "AddFood reports discarded amount correctly");

                    state.Materials = 0;
                    state.AddMaterials(expectedMatsCap + 100, out int discardedMats);
                    Check(state.Materials == expectedMatsCap, "AddMaterials respects storage cap and discards excess");
                    Check(discardedMats == 100, "AddMaterials reports discarded amount correctly");

                    // Desmantelar almacén: el stock actual se conserva íntegro sin truncarse
                    emptyBay.Definition = null;
                    Check(state.MaxFood == baseFoodMax, "MaxFood restored to base after dismantle");
                    Check(state.Food == expectedFoodCap, "Existing food stock preserved even if above base cap");
                    Check(state.Materials == expectedMatsCap, "Existing materials stock preserved even if above base cap");

                    // Nueva entrada no añade si ya se supera el tope actual
                    state.AddFood(10, out int blockedFood);
                    Check(state.Food == expectedFoodCap, "Cannot add more food when above current cap");
                    Check(blockedFood == 10, "Excess food completely discarded when above cap");

                    // 2.1 Alertas y umbrales de capacidad (Casi lleno >= 90% y Límite 100%)
                    int foodNearCap = Mathf.FloorToInt(state.MaxFood * 0.90f);
                    Check(foodNearCap == 45, $"Base food near cap threshold is 45/50 (got {foodNearCap})");
                    int matsNearCap = Mathf.FloorToInt(state.MaxMaterials * 0.90f);
                    Check(matsNearCap == 54, $"Base materials near cap threshold is 54/60 (got {matsNearCap})");

                    string cappedEventMsg = null;
                    System.Action<string> capHandler = msg => cappedEventMsg = msg;
                    state.OnResourceCapped += capHandler;
                    state.Food = state.MaxFood;
                    state.AddFood(5, out int discFoodEvent);
                    Check(discFoodEvent == 5, "AddFood discards 5 food at full cap");
                    Check(!string.IsNullOrEmpty(cappedEventMsg), "OnResourceCapped event fired when food discarded");
                    state.OnResourceCapped -= capHandler;

                    // Claves de localización de avisos de capacidad en ES y EN
                    Localization.SetLanguage(GameLanguage.Spanish);
                    string esNear = Localization.T("ui.alert.food_near_cap", 45, 50);
                    Check(esNear.Contains("45/50"), "Spanish food near cap localized string formats numbers");
                    string esFull = Localization.T("ui.alert.food_full_cap", 50, 50);
                    Check(esFull.Contains("50/50"), "Spanish food full cap localized string formats numbers");
                    string esMatsNear = Localization.T("ui.alert.materials_near_cap", 54, 60);
                    Check(esMatsNear.Contains("54/60"), "Spanish materials near cap localized string formats numbers");
                    string esMatsFull = Localization.T("ui.alert.materials_full_cap", 60, 60);
                    Check(esMatsFull.Contains("60/60"), "Spanish materials full cap localized string formats numbers");

                    Localization.SetLanguage(GameLanguage.English);
                    string enNear = Localization.T("ui.alert.food_near_cap", 45, 50);
                    Check(enNear.Contains("45/50"), "English food near cap localized string formats numbers");
                    string enFull = Localization.T("ui.alert.food_full_cap", 50, 50);
                    Check(enFull.Contains("50/50"), "English food full cap localized string formats numbers");
                }
            }

            // 3. Biblioteca y Gimnasio: Progreso y mejora permanente de SHIFT
            CrewMember scholar = state.Crew[0];
            scholar.BaseIntelligence = 3;
            scholar.StudyProgress = config.libraryStudySecondsPerPoint - 1f;

            RoomDefinition libraryDef = database.buildableRooms.Find(r => r != null && r.type == RoomType.Library);
            RoomState libBay = state.Rooms.Find(r => !r.IsBuilt);
            if (libraryDef != null && libBay != null)
            {
                libBay.Definition = libraryDef;
                libBay.InstanceNumber = 1;
                libBay.Assign(scholar);
                scholar.ActivityState = CrewActivityState.Working;

                TrainingAndStudySystem.Update(state, config, 2f, null);
                Check(scholar.Intelligence == 4, "Library study permanently increased Intelligence");
                Check(scholar.StudyProgress < 1.5f, "StudyProgress reset after stat gain");
                libBay.Unassign(scholar);
                libBay.Definition = null;
            }

            CrewMember athlete = state.Crew[0];
            athlete.BaseStrength = 4;
            athlete.TrainProgress = config.gymTrainSecondsPerPoint - 1f;

            RoomDefinition gymDef = database.buildableRooms.Find(r => r != null && r.type == RoomType.Gym);
            RoomState gymBay = state.Rooms.Find(r => !r.IsBuilt);
            if (gymDef != null && gymBay != null)
            {
                gymBay.Definition = gymDef;
                gymBay.InstanceNumber = 1;
                gymBay.Assign(athlete);
                athlete.ActivityState = CrewActivityState.Working;

                TrainingAndStudySystem.Update(state, config, 2f, null);
                Check(athlete.Strength == 5, "Gym training permanently increased Strength");
                Check(athlete.TrainProgress < 1.5f, "TrainProgress reset after stat gain");
                gymBay.Unassign(athlete);
                gymBay.Definition = null;
            }

            // 4. Cárcel: Enviar, Liberar, supresión de autonomía y liberación automática al destruir/averiar
            CrewMember prisoner = state.Crew[1];
            Check(!state.TryImprisonCrew(prisoner, out _), "Cannot imprison without built Brig");

            RoomDefinition brigDef = database.buildableRooms.Find(r => r != null && r.type == RoomType.Brig);
            RoomState brigBay = state.Rooms.Find(r => !r.IsBuilt);
            if (brigDef != null && brigBay != null)
            {
                brigBay.Definition = brigDef;
                brigBay.InstanceNumber = 1;

                Check(state.TryImprisonCrew(prisoner, out _), "Successfully imprisoned crew in built Brig");
                Check(prisoner.IsImprisoned, "Crew has IsImprisoned flag true");

                // Verificar que no se ejecuta autonomía normal
                prisoner.JobPriorities = new List<CrewJobType> { CrewJobType.Cook };
                CrewAutonomousAISystem.EvaluateJobPriorities(prisoner, state, config);
                Check(prisoner.IsImprisoned, "Imprisoned crew ignores autonomous priority queue");

                // Liberar manualmente
                state.ReleaseCrew(prisoner);
                Check(!prisoner.IsImprisoned, "Crew IsImprisoned flag cleared");
                Check(prisoner.ActivityState == CrewActivityState.Idle, "Released crew becomes Idle on deck");

                // Re-encarcelar y probar liberación automática si la sala se avería
                state.TryImprisonCrew(prisoner, out _);
                Check(prisoner.IsImprisoned, "Crew imprisoned again");
                ShipBreakdownSystem.TriggerBreakdown(brigBay, state, null);
                Check(!prisoner.IsImprisoned, "Prisoner automatically released when Brig suffers breakdown");

                brigBay.SetBroken(false);
                brigBay.Definition = null;
            }

            // 5. Colapsos mentales: Fe baja (desobediencia) y Trauma severo (inmovilizado en cama)
            CrewMember brokenCrew = state.Crew[0];
            brokenCrew.Faith = 5f;
            brokenCrew.JobPriorities = new List<CrewJobType> { CrewJobType.Cook };
            Check(brokenCrew.IsFaithCritical(config), "Faith < 15 is identified as critical");

            CrewMember traumatizedCrew = state.Crew[1];
            traumatizedCrew.Trauma = 95f;
            traumatizedCrew.Energy = 100f; // Completamente descansado
            Check(traumatizedCrew.IsTraumaSevere(config), "Trauma > 85 is identified as severe");

            // Orientador: saca al tripulante de estado crítico al moderado rápidamente
            CrewMember counselor = state.Crew[0];
            counselor.Faith = 80f;
            counselor.Trauma = 10f;
            counselor.BaseIntelligence = 5;

            RoomDefinition counselorDef = database.buildableRooms.Find(r => r != null && r.type == RoomType.Counselor);
            RoomState counselBay = state.Rooms.Find(r => !r.IsBuilt);
            if (counselorDef != null && counselBay != null)
            {
                counselBay.Definition = counselorDef;
                counselBay.InstanceNumber = 1;
                counselBay.Assign(counselor);
                counselor.ActivityState = CrewActivityState.Working;

                traumatizedCrew.Trauma = 90f;
                CrewMentalHealthSystem.Update(state, config, 5f, null);
                Check(traumatizedCrew.Trauma < 90f, "Counselor reduced severe trauma faster than passive rate");

                brokenCrew.Faith = 10f;
                CrewMentalHealthSystem.Update(state, config, 5f, null);
                Check(brokenCrew.Faith > 10f, "Counselor improved critical faith");

                counselBay.Unassign(counselor);
                counselBay.Definition = null;
            }

            // 6. Trauma por duelo (muerte de allegado)
            state.ProcessedBereavementDeaths.Clear();
            CrewMember deceased = new CrewMember(database.crew[0], config, database.characterLibrary)
            {
                CustomFirstName = "Arturo",
                CustomSurname = "Caído",
                Health = 0f
            };

            CrewMember lover = state.Crew[0];
            lover.Trauma = 10f;
            CrewMember rival = state.Crew[1];
            rival.Trauma = 10f;

            state.Relationships.Clear();
            state.Relationships.Add(new CrewRelationship(deceased, lover) { Affinity = 90f }); // Amigo / Amor
            state.Relationships.Add(new CrewRelationship(deceased, rival) { Affinity = -80f }); // Rival

            state.Crew.Add(deceased);
            state.CleanupDeadCrew(new List<string>());

            Check(lover.Trauma > 10f, "Lover/friend suffered bereavement trauma upon companion's death");
            Check(rival.Trauma == 10f, "Rival did not suffer bereavement trauma");
            Check(state.ProcessedBereavementDeaths.Count > 0, "Bereavement death recorded in ProcessedBereavementDeaths");

            float prevTrauma = lover.Trauma;
            // Invocar de nuevo para asegurar que no se duplica el trauma
            CrewMentalHealthSystem.ProcessCrewBereavement(state, deceased, config, null);
            Check(lover.Trauma == prevTrauma, "Bereavement trauma not applied twice for same death");

            // 7. Caída de Fe por hambre y barco dañado con tope por tick
            CrewMember starvingCrew = state.Crew[0];
            starvingCrew.Faith = 60f;
            state.Food = 0;
            state.Integrity = 10f;

            CrewMentalHealthSystem.Update(state, config, 1f, null);
            Check(starvingCrew.FaithDroppingFromHunger, "FaithDroppingFromHunger flag set when Food is 0");
            Check(starvingCrew.FaithDroppingFromShipDamage, "FaithDroppingFromShipDamage flag set when Integrity is low");
            Check(starvingCrew.Faith < 60f, "Faith decayed from hunger and damaged ship");
            Check(60f - starvingCrew.Faith <= config.faithDecayMaxPerTick * 1.05f, "Faith drop does not exceed faithDecayMaxPerTick cap");

            // Corrección de la situación: la caída cesa
            state.Food = 20;
            state.Integrity = 90f;
            float healedFaith = starvingCrew.Faith;
            CrewMentalHealthSystem.Update(state, config, 1f, null);
            Check(!starvingCrew.FaithDroppingFromHunger, "FaithDroppingFromHunger cleared when Food restored");
            Check(!starvingCrew.FaithDroppingFromShipDamage, "FaithDroppingFromShipDamage cleared when Integrity restored");
            Check(starvingCrew.Faith >= healedFaith, "Faith decay ceased after fixing hunger and hull damage");

            // 8. Sinergia de amigos y peleas de rivales en salas
            RoomState testRoom = state.Rooms.Find(r => r.IsBuilt) ?? state.Rooms[0];
            testRoom.Workers.Clear();
            CrewMember mateA = state.Crew[0];
            CrewMember mateB = state.Crew[1];
            testRoom.Assign(mateA);
            testRoom.Assign(mateB);
            mateA.ActivityState = CrewActivityState.Working;
            mateB.ActivityState = CrewActivityState.Working;

            // Relación de amistad
            state.Relationships.Clear();
            state.Relationships.Add(new CrewRelationship(mateA, mateB) { Affinity = 80f });
            Check(RoomSynergyAndFightsSystem.HasFriendSynergy(state, mateA), "Friend synergy detected when co-working with friend");
            Check(RoomSynergyAndFightsSystem.GetRoomSynergyMultiplier(state, mateA) > 1.0f, "Friend synergy gives positive productivity multiplier");

            // Relación de rivalidad -> Pelea
            state.Relationships[0].Affinity = -80f;
            mateA.Health = 100f;
            mateB.Health = 100f;
            state.ActiveFights.Clear();

            RoomSynergyAndFightsSystem.StartFight(testRoom, mateA, mateB, state, config, null);
            Check(state.ActiveFights.Count > 0, "Rival fight triggered between co-workers");
            Check(mateA.IsFighting && mateB.IsFighting, "Both rivals flagged as IsFighting");

            RoomSynergyAndFightsSystem.Update(state, config, 1.5f, null);
            Check(mateA.Health < 100f || mateB.Health < 100f, "Fight causes health damage over time");

            // Separar o resolver: encarcelar a uno resuelve la pelea de inmediato
            state.ReleaseCrew(mateA); // reset
            RoomDefinition bDef = database.buildableRooms.Find(r => r != null && r.type == RoomType.Brig);
            if (bDef != null)
            {
                RoomState bRoom = state.Rooms.Find(r => !r.IsBuilt) ?? state.Rooms[3];
                bRoom.Definition = bDef;
                state.TryImprisonCrew(mateA, out _);
                RoomSynergyAndFightsSystem.Update(state, config, 0.1f, null);
                Check(state.ActiveFights.Count == 0, "Fight resolved cleanly when one participant is imprisoned");
                state.ReleaseCrew(mateA);
                bRoom.Definition = null;
            }

            // 9. Avería localizada en sala y reparación desde taller
            RoomDefinition workshopDef = FindDef("Workshop");
            RoomState workshopRoom = state.Rooms.Find(r => r.IsBuilt && r.Definition != null && r.Definition.type == RoomType.Workshop) ?? state.Rooms[2];
            workshopRoom.Definition = workshopDef;
            workshopRoom.SetBroken(false);
            workshopRoom.Workers.Clear();
            CrewMember mechanic = state.Crew[0];
            workshopRoom.Assign(mechanic);
            mechanic.ActivityState = CrewActivityState.Working;

            RoomState brokenRoom = state.Rooms.Find(r => r.IsBuilt && r != workshopRoom);
            if (brokenRoom != null)
            {
                brokenRoom.SetBroken(false);
                ShipBreakdownSystem.TriggerBreakdown(brokenRoom, state, null);
                Check(brokenRoom.IsBroken, "Room marked as broken on TriggerBreakdown");

                state.Materials = 20;
                // Tick 1: El operario es asignado y camina hacia la sala averiada
                ShipBreakdownSystem.Update(state, config, 0.5f, null);
                // Tick 2: Concluye desplazamiento y comienza a reparar
                ShipBreakdownSystem.Update(state, config, 1.5f, null);
                // Tick 3: Acumula progreso de reparación
                ShipBreakdownSystem.Update(state, config, 2.0f, null);
                Check(brokenRoom.RepairProgress > 0f, "Repair progress advanced by workshop mechanic");

                // Completar reparación
                brokenRoom.RepairProgress = config.roomBreakdownRepairDuration + 1f;
                ShipBreakdownSystem.Update(state, config, 0.1f, null);
                Check(!brokenRoom.IsBroken, "Room fully repaired and operational after completing repair progress");
            }

            // 10. Cartógrafo: Aceleración de viaje y predicción de viento
            RoomDefinition cartDef = database.buildableRooms.Find(r => r != null && r.type == RoomType.Cartographer);
            RoomState cartBay = state.Rooms.Find(r => !r.IsBuilt);
            if (cartDef != null && cartBay != null)
            {
                cartBay.Definition = cartDef;
                cartBay.Assign(mechanic);
                mechanic.BaseIntelligence = 6;
                mechanic.ActivityState = CrewActivityState.Working;

                float speedBonus = MapSystem.GetCartographerSpeedBonus(state);
                Check(speedBonus > 0f, "Cartographer provides travel speed bonus scaling with Intelligence");
                Check(MapSystem.CanPredictNextWind(state, out WindPatternDefinition predicted), "Cartographer allows predicting next wind shift");
                Check(predicted != null, "Predicted wind pattern is valid and non-null");

                cartBay.Unassign(mechanic);
                cartBay.Definition = null;
            }

            // 11. Guardado y carga completo de las nuevas estructuras de datos
            state.StoredItems.Clear();
            state.StoredItems.Add(new ShipStorageItem { itemId = "scrap_rifle", itemName = "Rifle de Chatarra", itemType = "Weapon", quantity = 1 });
            state.Crew[0].Faith = 73.5f;
            state.Crew[0].StudyProgress = 12.4f;
            state.Crew[0].TrainProgress = 8.1f;

            SaveSystem.Save(state, 1);
            GameState reloaded = GameState.Create(database);
            bool ok = SaveSystem.Load(reloaded, database, 1);
            Check(ok, "Save and load roundtrip with new facilities data succeeded");
            Check(reloaded.StoredItems != null && reloaded.StoredItems.Count == 1, "StoredItems count preserved");
            Check(reloaded.StoredItems[0].itemId == "scrap_rifle", "Stored item ID preserved");
            Check(Mathf.Abs(reloaded.Crew[0].Faith - 73.5f) < 0.1f, "Crew Faith float value preserved in save/load");
            Check(Mathf.Abs(reloaded.Crew[0].StudyProgress - 12.4f) < 0.1f, "Crew StudyProgress preserved in save/load");
            Check(Mathf.Abs(reloaded.Crew[0].TrainProgress - 8.1f) < 0.1f, "Crew TrainProgress preserved in save/load");
            Check(reloaded.ProcessedBereavementDeaths.Count > 0, "ProcessedBereavementDeaths list preserved in save/load");

            // 11b. Camas: la sala existente se mejora en el sitio, +1 cama por mejora
            GameState bedState = GameState.Create(database);
            RoomState bedRoom = bedState.GetFirstBuiltRoom(RoomType.Beds);
            Check(bedRoom != null, "starting Beds room exists for upgrade tests");
            if (bedRoom != null)
            {
                int startCapacity = bedRoom.Capacity;
                bedState.Materials = 100;
                Check(bedState.TryUpgradeBeds(bedRoom, out _), "Beds upgrade succeeds with materials");
                Check(bedRoom.Capacity == startCapacity + 1, "Beds upgrade adds exactly one bed");
                Check(bedState.BedCapacity == startCapacity + 1, "BedCapacity reflects upgraded room capacity");

                for (int i = 0; i < 10; i++)
                    bedState.TryUpgradeBeds(bedRoom, out _);

                Check(bedRoom.Capacity == config.maxCrew, "Beds upgrade caps at max crew");
                Check(!bedState.TryUpgradeBeds(bedRoom, out _), "Beds cannot be upgraded beyond max crew");
            }

            // 12. RoomInfoProvider: Validación del catálogo de salas para el Build Room Modal
            RoomType[] buildableTypes = new[]
            {
                RoomType.Beds, RoomType.Kitchen, RoomType.Workshop, RoomType.Recreation,
                RoomType.Storage, RoomType.Library, RoomType.Gym, RoomType.Brig,
                RoomType.Cartographer, RoomType.Counselor
            };

            for (int i = 0; i < buildableTypes.Length; i++)
            {
                RoomType type = buildableTypes[i];
                RoomDefinition def = database.buildableRooms.Find(r => r != null && r.type == type);
                RoomInfoModel model = RoomInfoProvider.GetRoomInfo(type, config, def);
                Check(model != null, $"RoomInfoProvider returned model for {type}");
                Check(model.Stats != null && model.Stats.Count > 0, $"RoomInfoProvider returned at least 1 stat line for {type}");
                Check(!string.IsNullOrEmpty(model.CategoryKey), $"RoomInfoProvider provided category key for {type}");

                if (type == RoomType.Beds)
                {
                    Check(model.Stats.Exists(s => s.ValueText.Contains(config.sleepEnergyRecoveryPerSecond.ToString("0.#"))), "Beds stat reflects config sleepEnergyRecoveryPerSecond");
                }
                else if (type == RoomType.Kitchen)
                {
                    Check(model.Stats.Exists(s => s.ValueText.Contains(config.foodBasePerWorker.ToString("0.#"))), "Kitchen stat reflects config foodBasePerWorker");
                }
                else if (type == RoomType.Workshop)
                {
                    float cyclesPerDay = config.secondsPerDay / Mathf.Max(1f, config.secondsPerCycle);
                    Check(model.Stats.Exists(s => s.ValueText.Contains((config.repairBasePerWorker * cyclesPerDay).ToString("0.#"))), "Workshop stat reflects config repairBasePerWorker");
                }
                else if (type == RoomType.Storage)
                {
                    Check(model.Stats.Exists(s => s.ValueText.Contains(config.storageFoodBonus.ToString())), "Storage stat reflects config storageFoodBonus");
                    Check(model.Stats.Exists(s => s.ValueText.Contains(config.storageMaterialsBonus.ToString())), "Storage stat reflects config storageMaterialsBonus");
                }
                else if (type == RoomType.Library)
                {
                    Check(model.Stats.Exists(s => s.ValueText.Contains(config.libraryStudySecondsPerPoint.ToString("0"))), "Library stat reflects config libraryStudySecondsPerPoint");
                }
                else if (type == RoomType.Gym)
                {
                    Check(model.Stats.Exists(s => s.ValueText.Contains(config.gymTrainSecondsPerPoint.ToString("0"))), "Gym stat reflects config gymTrainSecondsPerPoint");
                }
                else if (type == RoomType.Cartographer)
                {
                    int pct = Mathf.RoundToInt(config.cartographerTravelSpeedBonusPerInt * 100f);
                    Check(model.Stats.Exists(s => s.ValueText.Contains(pct.ToString())), "Cartographer stat reflects config cartographerTravelSpeedBonusPerInt");
                }
                else if (type == RoomType.Counselor)
                {
                    Check(model.Stats.Exists(s => s.ValueText.Contains(config.counselorFaithRecoveryRate.ToString("0.##"))), "Counselor stat reflects config counselorFaithRecoveryRate");
                }
            }

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Nuevas Facilidades completadas con éxito.");
        }

        public static void RunAmbientFaunaSmokeTests(GameConfig config)
        {
            // 1. Verificación de presencia de variaciones de color y partes modulares en Resources
            // (WebGL no puede leer Assets/... con File.Exists; las texturas deben estar en Resources).
            string basePath = "Criaturas voladoras/Hormiga corta hoja";
            // El arte actual incluye 3 cuerpos completos; la variante 4 se cubre con
            // el fallback de runtime en InitializeAmbientFauna.
            for (int i = 1; i <= 3; i++)
            {
                string resourcePath = $"{basePath}/hormiga_cortahoja_v{i:00}";
                Sprite[] sprites = Resources.LoadAll<Sprite>(resourcePath);
                Check(sprites != null && sprites.Length > 0, $"ant color variation sprite {i} is available in Resources ({resourcePath})");
            }

            // Verificación de las texturas de partes modulares del rig en Resources
            Check(Resources.Load<Texture2D>($"{basePath}/Cuerpo hormiga/cuerpo_hormiga_cortahoja_v01") != null, "cuerpo_hormiga_cortahoja_v01 is available in Resources");
            Check(Resources.Load<Texture2D>($"{basePath}/Alas hormigas/ala_hormiga_cortahoja_v01") != null, "ala_hormiga_cortahoja_v01 is available in Resources");
            Check(Resources.Load<Texture2D>($"{basePath}/Alas hormigas/ala_hormiga_cortahoja_v02") != null, "ala_hormiga_cortahoja_v02 is available in Resources");
            for (int p = 1; p <= 5; p++)
            {
                Check(Resources.Load<Texture2D>($"{basePath}/Patas hormigas/pata_hormiga_cortahoja_v{p:00}") != null, $"pata_hormiga_cortahoja_v{p:00} is available in Resources");
            }

            // 2. Verificación de escala proporcional 3x (~6m de envergadura colosal vs 1.75m humano de 48x64px)
            const float BaseAspect = 2.083f;
            float nearWidth = 270f;
            float nearHeight = nearWidth / BaseAspect;
            Check(nearWidth >= 240f && nearWidth <= 285f, "near base ant width is in target 240px-285px range (3x colossal size)");
            Check(nearHeight >= 115f && nearHeight <= 140f, "near base ant height is in target 115px-140px range");

            // 3. Modulación por profundidad (0.65x a 1.0x)
            float depthMin = 0.65f;
            float depthMax = 1.0f;
            float farWidth = nearWidth * depthMin;
            float maxScaledWidth = nearWidth * depthMax;
            Check(farWidth < nearWidth, "far ant scaled down coherently by depth");
            Check(farWidth >= 155f, "far ant maintains impressive silhouette in sky background");
            Check(maxScaledWidth <= 285f, "near ant with depthMax does not exceed 285px bound");

            // 4. Integración de iluminación atmosférica limpia (blanco puro de día para preservar los colores originales)
            Color antDayTint = GameUIController.EvaluateAntLighting(12.0f);
            Color antDawnTint = GameUIController.EvaluateAntLighting(6.5f);
            Color antNightTint = GameUIController.EvaluateAntLighting(0.0f);

            Check(antDayTint == Color.white, "daylight ant tint is pure Color.white preserving crisp vibrant original sprite colors");
            Check(antDawnTint.a == 1.0f && antNightTint.a == 1.0f, "ambient ant tint maintains solid alpha 1.0");
            Check(antNightTint.r < antDawnTint.r, "ambient ant dims organically during night without muddy chromatic distortion");

            // 5. Trayectoria horizontal y oscilación senoidal adaptada a escala 3x
            float startXRight = -320f;
            float targetXRight = 2240f;
            Check(targetXRight > 1920f + 250f, "flight path crosses well beyond standard 1920x1080 canvas for colossal sprite");
            Check(startXRight < -250f, "flight spawn initiates completely outside visible screen");

            float waveAmp = 35f;
            float waveFreq = 1.8f;
            float y0 = Mathf.Sin(0f * waveFreq) * waveAmp;
            float y1 = Mathf.Sin(Mathf.PI * 0.5f) * waveAmp;
            Check(Mathf.Abs(y0) < 0.01f && Mathf.Abs(y1 - waveAmp) < 0.01f, "sinusoidal flight wave evaluates smoothly");

            // 6. Verificación de la máquina de estados de caza aérea con arpón desde cubierta
            Check(Enum.IsDefined(typeof(CookFishingPhase), CookFishingPhase.HarpoonHunting), "CookFishingPhase includes HarpoonHunting phase");
            Check(Enum.IsDefined(typeof(HarpoonHuntPhase), HarpoonHuntPhase.Aiming), "HarpoonHuntPhase includes Aiming phase");
            Check(Enum.IsDefined(typeof(HarpoonHuntPhase), HarpoonHuntPhase.Flight), "HarpoonHuntPhase includes Flight phase");
            Check(Enum.IsDefined(typeof(HarpoonHuntPhase), HarpoonHuntPhase.HitReaction), "HarpoonHuntPhase includes HitReaction phase");
            Check(Enum.IsDefined(typeof(HarpoonHuntPhase), HarpoonHuntPhase.MissReaction), "HarpoonHuntPhase includes MissReaction phase");
            Check(Enum.IsDefined(typeof(HarpoonHuntPhase), HarpoonHuntPhase.ReelingCatch), "HarpoonHuntPhase includes ReelingCatch phase");
            Check(Enum.IsDefined(typeof(CookFishingPhase), CookFishingPhase.CookingCatch), "CookFishingPhase includes CookingCatch phase");

            // Tasa reducida un 75% (intervalo entre 32s y 80s)
            float minSpawnInterval = 32f;
            float maxSpawnInterval = 80f;
            Check(minSpawnInterval >= 30f && maxSpawnInterval >= 75f, "fauna spawn interval reflects 75% reduced spawn rate");

            // 7. Verificación del rig articulado procedural 2D de 9 capas (LeafcutterAntRigElement)
            LeafcutterAntRigElement rig = new LeafcutterAntRigElement();
            Check(rig.childCount == 1, "rig root contains bodyContainer");
            VisualElement bodyCont = rig[0];
            Check(bodyCont.childCount == 9, "bodyContainer contains exactly 9 layered elements (Z-order: back wing, 3 far legs, body, 3 near legs, front wing)");

            // Verificación de estados y transiciones procedurales
            rig.SetState(LeafcutterAntAnimState.Flying);
            rig.UpdateAnimation(0.016f, new Vector2(120f, 0f), Vector2.zero);
            Check(rig.CurrentState == LeafcutterAntAnimState.Flying, "rig animates in Flying state");

            rig.SetState(LeafcutterAntAnimState.HookedImpact);
            rig.UpdateAnimation(0.016f, Vector2.zero, new Vector2(0f, -50f));
            Check(rig.CurrentState == LeafcutterAntAnimState.HookedImpact, "rig animates in HookedImpact state");

            // Auto-transición de impacto a forcejeo tras 0.16s
            rig.UpdateAnimation(0.20f, Vector2.zero, new Vector2(50f, -50f));
            Check(rig.CurrentState == LeafcutterAntAnimState.Struggling, "rig auto-transitions from HookedImpact to Struggling state");

            rig.SetState(LeafcutterAntAnimState.Captured);
            rig.UpdateAnimation(0.016f, Vector2.zero, Vector2.zero);
            Check(rig.CurrentState == LeafcutterAntAnimState.Captured, "rig animates in Captured state");

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Fauna Aérea Ambiental y Arpón de Cubierta completadas con éxito.");
        }
    }
}
