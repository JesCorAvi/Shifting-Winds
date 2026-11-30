using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Gestiona las sinergias reactivas de amistad y las peleas de rivalidad en las salas.
    /// Amigos: bonificación de eficiencia y recuperación suave de Moral.
    /// Rivales: penalización de eficiencia y probabilidad periódica de iniciar una pelea que daña Salud.
    /// </summary>
    public static class RoomSynergyAndFightsSystem
    {
        private static float fightCheckTimer = 0f;

        public static void Update(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state == null || config == null || dt <= 0f)
                return;

            // 1. Actualizar peleas activas y aplicar daño continuo
            UpdateActiveFights(state, config, dt, controller);

            // 2. Comprobar nuevas peleas entre rivales
            fightCheckTimer += dt;
            if (fightCheckTimer >= config.rivalFightInterval)
            {
                fightCheckTimer = 0f;
                CheckForRivalFights(state, config, controller);
            }

            // 3. Aplicar recuperación de moral por sinergia de amigos
            UpdateFriendSynergies(state, config, dt);
        }

        public static float GetRoomSynergyMultiplier(GameState state, CrewMember worker)
        {
            if (state == null || worker == null || worker.AssignedRoom == null)
                return 1f;

            RoomState room = worker.AssignedRoom;
            if (room.Workers.Count < 2)
                return 1f;

            float mult = 1f;
            for (int i = 0; i < room.Workers.Count; i++)
            {
                CrewMember other = room.Workers[i];
                if (other == null || other == worker || !other.IsAlive)
                    continue;

                float aff = RelationshipSystem.GetAffinity(state, worker, other);
                if (aff >= (state.Config != null ? state.Config.friendThreshold : 15f))
                {
                    mult += (state.Config != null ? state.Config.friendSynergyBonus : 0.20f);
                }
                else if (aff <= (state.Config != null ? state.Config.rivalThreshold : -15f))
                {
                    mult -= (state.Config != null ? state.Config.rivalEfficiencyPenalty : 0.25f);
                }
            }

            return Mathf.Max(0.1f, mult);
        }

        public static bool HasFriendSynergy(GameState state, CrewMember worker)
        {
            if (state == null || worker == null || worker.AssignedRoom == null)
                return false;

            RoomState room = worker.AssignedRoom;
            if (room.Workers.Count < 2)
                return false;

            float friendThresh = state.Config != null ? state.Config.friendThreshold : 15f;
            for (int i = 0; i < room.Workers.Count; i++)
            {
                CrewMember other = room.Workers[i];
                if (other != null && other != worker && other.IsAlive)
                {
                    if (RelationshipSystem.GetAffinity(state, worker, other) >= friendThresh)
                        return true;
                }
            }
            return false;
        }

        private static void UpdateFriendSynergies(GameState state, GameConfig config, float dt)
        {
            float friendThresh = config.friendThreshold;
            float healAmount = config.friendSynergyMoraleRecovery * dt;

            foreach (RoomState room in state.AllStations)
            {
                if (room == null || !room.IsBuilt || room.Workers.Count < 2)
                    continue;

                for (int i = 0; i < room.Workers.Count; i++)
                {
                    CrewMember a = room.Workers[i];
                    if (a == null || !a.IsAlive || a.IsFighting || a.IsImprisoned)
                        continue;

                    for (int j = i + 1; j < room.Workers.Count; j++)
                    {
                        CrewMember b = room.Workers[j];
                        if (b == null || !b.IsAlive || b.IsFighting || b.IsImprisoned)
                            continue;

                        if (RelationshipSystem.GetAffinity(state, a, b) >= friendThresh)
                        {
                            a.Morale = Mathf.Clamp(a.Morale + healAmount, 0f, 100f);
                            b.Morale = Mathf.Clamp(b.Morale + healAmount, 0f, 100f);
                        }
                    }
                }
            }
        }

        private static void CheckForRivalFights(GameState state, GameConfig config, GameController controller)
        {
            float rivalThresh = config.rivalThreshold;

            foreach (RoomState room in state.AllStations)
            {
                if (room == null || !room.IsBuilt || room.Workers.Count < 2)
                    continue;

                for (int i = 0; i < room.Workers.Count; i++)
                {
                    CrewMember a = room.Workers[i];
                    if (a == null || !a.IsAlive || a.IsFighting || a.IsImprisoned)
                        continue;

                    for (int j = i + 1; j < room.Workers.Count; j++)
                    {
                        CrewMember b = room.Workers[j];
                        if (b == null || !b.IsAlive || b.IsFighting || b.IsImprisoned)
                            continue;

                        float aff = RelationshipSystem.GetAffinity(state, a, b);
                        if (aff <= rivalThresh)
                        {
                            // Tirada de probabilidad de pelea
                            if (Random.value <= config.rivalFightChance)
                            {
                                StartFight(room, a, b, state, config, controller);
                                return; // Una pelea por chequeo
                            }
                        }
                    }
                }
            }
        }

        public static void StartFight(RoomState room, CrewMember a, CrewMember b, GameState state, GameConfig config, GameController controller)
        {
            if (room == null || a == null || b == null || !a.IsAlive || !b.IsAlive)
                return;

            a.IsFighting = true;
            a.FightOpponent = b;
            a.ActivityState = CrewActivityState.Fighting;

            b.IsFighting = true;
            b.FightOpponent = a;
            b.ActivityState = CrewActivityState.Fighting;

            ActiveRoomFight fight = new ActiveRoomFight
            {
                Room = room,
                FighterA = a,
                FighterB = b,
                DurationRemaining = config.rivalFightDuration
            };
            state.ActiveFights.Add(fight);

            string msg = Localization.T("fight.started", a.FullName, b.FullName, room.DisplayName);
            controller?.AddLog(msg);
            AudioManager.PlayCrewFightStart();
        }

        private static void UpdateActiveFights(GameState state, GameConfig config, float dt, GameController controller)
        {
            for (int i = state.ActiveFights.Count - 1; i >= 0; i--)
            {
                ActiveRoomFight fight = state.ActiveFights[i];
                if (fight == null)
                {
                    state.ActiveFights.RemoveAt(i);
                    continue;
                }

                CrewMember a = fight.FighterA;
                CrewMember b = fight.FighterB;

                // Resolución limpia si un combatiente muere, es encarcelado o abandona la sala
                if (a == null || b == null || !a.IsAlive || !b.IsAlive ||
                    a.IsImprisoned || b.IsImprisoned ||
                    a.AssignedRoom != fight.Room || b.AssignedRoom != fight.Room)
                {
                    ResolveFight(fight, state, controller, interrupted: true);
                    continue;
                }

                // Daño continuo de salud
                float damage = config.rivalFightDamagePerSecond * dt;
                a.Health = Mathf.Clamp(a.Health - damage, 0f, a.MaxHealth);
                b.Health = Mathf.Clamp(b.Health - damage, 0f, b.MaxHealth);

                // Comprobar si alguno murió por el daño de la pelea
                if (!a.IsAlive || !b.IsAlive)
                {
                    ResolveFight(fight, state, controller, interrupted: true);
                    continue;
                }

                fight.DurationRemaining -= dt;
                if (fight.DurationRemaining <= 0f)
                {
                    ResolveFight(fight, state, controller, interrupted: false);
                }
            }
        }

        public static void ResolveFight(ActiveRoomFight fight, GameState state, GameController controller, bool interrupted)
        {
            if (fight == null) return;

            if (fight.FighterA != null)
            {
                fight.FighterA.IsFighting = false;
                fight.FighterA.FightOpponent = null;
                if (fight.FighterA.IsAlive && !fight.FighterA.IsImprisoned)
                    fight.FighterA.ActivityState = CrewActivityState.Working;
            }

            if (fight.FighterB != null)
            {
                fight.FighterB.IsFighting = false;
                fight.FighterB.FightOpponent = null;
                if (fight.FighterB.IsAlive && !fight.FighterB.IsImprisoned)
                    fight.FighterB.ActivityState = CrewActivityState.Working;
            }

            state.ActiveFights.Remove(fight);

            if (!interrupted && fight.FighterA != null && fight.FighterB != null)
            {
                string msg = Localization.T("fight.resolved", fight.FighterA.FullName, fight.FighterB.FullName);
                controller?.AddLog(msg);
            }
        }
    }
}
