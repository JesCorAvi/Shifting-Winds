using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    public static partial class SaveSystem
    {
        private static void SaveExtraFacilitiesData(GameState state, SaveGameData data)
        {
            if (state == null || data == null) return;

            // Guardar objetos en almacenamiento
            data.storedItems.Clear();
            if (state.StoredItems != null)
            {
                foreach (ShipStorageItem item in state.StoredItems)
                {
                    if (item == null) continue;
                    data.storedItems.Add(new SavedStorageItemData
                    {
                        itemId = item.itemId,
                        itemName = item.itemName,
                        itemType = item.itemType,
                        quantity = item.quantity,
                        capacityCost = item.capacityCost
                    });
                }
            }

            // Guardar peleas activas
            data.activeFights.Clear();
            if (state.ActiveFights != null)
            {
                foreach (ActiveRoomFight fight in state.ActiveFights)
                {
                    if (fight == null) continue;
                    int idxA = state.Crew.IndexOf(fight.FighterA);
                    int idxB = state.Crew.IndexOf(fight.FighterB);
                    int roomIdx = fight.Room != null ? fight.Room.SlotIndex : -1;

                    if (idxA >= 0 && idxB >= 0 && roomIdx >= 0)
                    {
                        data.activeFights.Add(new SavedFightData
                        {
                            roomSlotIndex = roomIdx,
                            fighterAIndex = idxA,
                            fighterBIndex = idxB,
                            durationRemaining = fight.DurationRemaining
                        });
                    }
                }
            }

            // Guardar muertes por duelo ya procesadas
            data.processedBereavementDeaths.Clear();
            if (state.ProcessedBereavementDeaths != null)
            {
                data.processedBereavementDeaths.AddRange(state.ProcessedBereavementDeaths);
            }
        }

        private static void RestoreExtraFacilitiesData(GameState state, SaveGameData data)
        {
            if (state == null || data == null) return;

            // Restaurar almacenamiento
            state.StoredItems.Clear();
            if (data.storedItems != null)
            {
                foreach (SavedStorageItemData sItem in data.storedItems)
                {
                    if (sItem == null) continue;
                    state.StoredItems.Add(new ShipStorageItem
                    {
                        itemId = sItem.itemId,
                        itemName = sItem.itemName,
                        itemType = sItem.itemType,
                        quantity = sItem.quantity,
                        capacityCost = sItem.capacityCost
                    });
                }
            }

            // Restaurar peleas activas
            state.ActiveFights.Clear();
            if (data.activeFights != null)
            {
                foreach (SavedFightData sFight in data.activeFights)
                {
                    if (sFight == null) continue;
                    if (sFight.fighterAIndex < 0 || sFight.fighterAIndex >= state.Crew.Count ||
                        sFight.fighterBIndex < 0 || sFight.fighterBIndex >= state.Crew.Count)
                        continue;

                    RoomState targetRoom = null;
                    if (sFight.roomSlotIndex >= 100)
                    {
                        targetRoom = state.ExteriorStations.Find(s => s.SlotIndex == sFight.roomSlotIndex);
                    }
                    else if (sFight.roomSlotIndex >= 0 && sFight.roomSlotIndex < state.Rooms.Count)
                    {
                        targetRoom = state.Rooms[sFight.roomSlotIndex];
                    }

                    if (targetRoom != null)
                    {
                        CrewMember a = state.Crew[sFight.fighterAIndex];
                        CrewMember b = state.Crew[sFight.fighterBIndex];
                        a.IsFighting = true;
                        b.IsFighting = true;

                        state.ActiveFights.Add(new ActiveRoomFight
                        {
                            Room = targetRoom,
                            FighterA = a,
                            FighterB = b,
                            DurationRemaining = sFight.durationRemaining > 0f ? sFight.durationRemaining : 8f,
                            DamageTickTimer = 1f
                        });
                    }
                }
            }

            // Restaurar muertes de duelo procesadas
            state.ProcessedBereavementDeaths.Clear();
            if (data.processedBereavementDeaths != null)
            {
                foreach (string d in data.processedBereavementDeaths)
                {
                    if (!string.IsNullOrEmpty(d))
                        state.ProcessedBereavementDeaths.Add(d);
                }
            }
        }
    }
}
