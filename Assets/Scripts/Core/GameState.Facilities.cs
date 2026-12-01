using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    public partial class GameState
    {
        // ==================== ALMACENAMIENTO Y TOPES DE RECURSOS ====================
        public readonly List<ShipStorageItem> StoredItems = new List<ShipStorageItem>();
        public event Action<string> OnResourceCapped;

        public int BaseMaxFood => Config != null ? Config.baseMaxFood : 50;
        public int BaseMaxMaterials => Config != null ? Config.baseMaxMaterials : 60;

        public int MaxFood
        {
            get
            {
                int bonus = Config != null ? Config.storageFoodBonus : 30;
                return BaseMaxFood + (CountBuiltRooms(RoomType.Storage) * bonus);
            }
        }

        public int MaxMaterials
        {
            get
            {
                int bonus = Config != null ? Config.storageMaterialsBonus : 30;
                return BaseMaxMaterials + (CountBuiltRooms(RoomType.Storage) * bonus);
            }
        }

        /// <summary>
        /// Añade comida respetando el tope de almacenamiento.
        /// Si se supera el tope, el sobrante se descarta y se notifica al jugador.
        /// Si el stock actual ya supera el tope, se conserva sin admitir nuevas entradas.
        /// </summary>
        public bool AddFood(int amount, out int discarded)
        {
            discarded = 0;
            if (amount <= 0) return true;

            int cap = MaxFood;
            int roomLeft = Mathf.Max(0, cap - Food);
            int added = Mathf.Min(roomLeft, amount);
            discarded = amount - added;

            Food += added;

            if (discarded > 0)
            {
                OnResourceCapped?.Invoke(Localization.T("storage.food_capped", discarded));
                return false;
            }
            return true;
        }

        /// <summary>
        /// Añade materiales respetando el tope de almacenamiento.
        /// Si se supera el tope, el sobrante se descarta y se notifica al jugador.
        /// Si el stock actual ya supera el tope, se conserva sin admitir nuevas entradas.
        /// </summary>
        public bool AddMaterials(int amount, out int discarded)
        {
            discarded = 0;
            if (amount <= 0) return true;

            int cap = MaxMaterials;
            int roomLeft = Mathf.Max(0, cap - Materials);
            int added = Mathf.Min(roomLeft, amount);
            discarded = amount - added;

            Materials += added;

            if (discarded > 0)
            {
                OnResourceCapped?.Invoke(Localization.T("storage.materials_capped", discarded));
                return false;
            }
            return true;
        }

        // ==================== MEJORA DE CAMAS ====================
        /// <summary>
        /// Añade una cama a la sala de Camas existente. No se construyen más salas
        /// de Camas: la única sala se mejora en el sitio.
        /// </summary>
        public bool TryUpgradeBeds(RoomState room, out string message)
        {
            message = string.Empty;

            if (room == null || !room.IsBuilt || room.Type != RoomType.Beds)
            {
                message = Localization.T("log.beds_upgrade_invalid");
                return false;
            }

            if (room.IsBroken)
            {
                message = Localization.T("log.beds_upgrade_broken", room.DisplayName);
                return false;
            }

            if (room.Capacity >= Config.maxCrew)
            {
                message = Localization.T("log.beds_upgrade_max", Config.maxCrew);
                return false;
            }

            int cost = Mathf.Max(0, Config.bedsUpgradeCost);
            if (Materials < cost)
            {
                message = Localization.T("log.no_material", cost, Materials);
                return false;
            }

            Materials -= cost;
            room.BonusBeds++;
            message = Localization.T("log.beds_upgrade", room.DisplayName, room.Capacity, cost);
            return true;
        }

        // ==================== CÁRCEL Y CONTENCIÓN ====================
        public int BrigCapacity => BuiltRooms(RoomType.Brig).Where(r => !r.IsBroken).Sum(r => r.Capacity);
        public int ImprisonedCount => Crew.Count(c => c != null && c.IsAlive && c.IsImprisoned);
        public bool HasBrigSpace => ImprisonedCount < BrigCapacity;

        public RoomState GetFirstBrigWithSpace()
        {
            return Rooms.FirstOrDefault(r => r != null && r.IsBuilt && r.Definition.type == RoomType.Brig && !r.IsBroken && !r.IsFull);
        }

        public bool TryImprisonCrew(CrewMember crew, out string message)
        {
            if (crew == null || !crew.IsAlive)
            {
                message = Localization.T("brig.invalid_crew");
                return false;
            }

            RoomState brig = GetFirstBrigWithSpace();
            if (brig == null)
            {
                message = Localization.T("brig.no_space");
                return false;
            }

            // Anular peleas activas
            StopFightInvolving(crew);

            // Desasignar de sala previa
            if (crew.AssignedRoom != null)
            {
                crew.AssignedRoom.Unassign(crew);
            }

            crew.IsImprisoned = true;
            crew.TargetRoom = brig;
            crew.ActivityState = CrewActivityState.WalkingToBrig;
            brig.Assign(crew);

            message = Localization.T("brig.imprisoned_success", crew.FullName);
            return true;
        }

        public void ReleaseCrew(CrewMember crew)
        {
            if (crew == null) return;
            crew.IsImprisoned = false;
            if (crew.AssignedRoom != null && crew.AssignedRoom.Type == RoomType.Brig)
            {
                crew.AssignedRoom.Unassign(crew);
            }
            crew.ActivityState = CrewActivityState.Idle;
            crew.TargetRoom = null;
        }

        // ==================== PELEAS ACTIVAS EN SALAS ====================
        public readonly List<ActiveRoomFight> ActiveFights = new List<ActiveRoomFight>();

        public bool IsCrewFighting(CrewMember crew)
        {
            if (crew == null) return false;
            return ActiveFights.Any(f => f.Involves(crew));
        }

        public ActiveRoomFight GetCrewFight(CrewMember crew)
        {
            if (crew == null) return null;
            return ActiveFights.FirstOrDefault(f => f.Involves(crew));
        }

        public void StopFightInvolving(CrewMember crew)
        {
            if (crew == null) return;
            for (int i = ActiveFights.Count - 1; i >= 0; i--)
            {
                ActiveRoomFight fight = ActiveFights[i];
                if (fight != null && fight.Involves(crew))
                {
                    if (fight.FighterA != null)
                    {
                        fight.FighterA.IsFighting = false;
                        fight.FighterA.FightOpponent = null;
                    }
                    if (fight.FighterB != null)
                    {
                        fight.FighterB.IsFighting = false;
                        fight.FighterB.FightOpponent = null;
                    }
                    ActiveFights.RemoveAt(i);
                }
            }
        }

        // ==================== DUELO POR MUERTE DE ALLEGADOS ====================
        public readonly HashSet<string> ProcessedBereavementDeaths = new HashSet<string>();
    }
}
