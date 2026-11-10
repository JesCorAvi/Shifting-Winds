using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Botín base que se recupera al volver del saqueo. Los eventos de saqueo
    /// añaden o restan recursos y pueden herir a la partida.
    /// </summary>
    public static class LootSystem
    {
        public static void EstimateBaseLoot(
            MapNodeDefinition node,
            int partySize,
            GameConfig config,
            out int food,
            out int materials)
        {
            food = 0;
            materials = 0;

            if (node == null || config == null)
                return;

            float factor = config.lootPartyBaseFactor
                           + config.lootPartyFactorPerCrew * Mathf.Clamp(partySize, 1, config.lootMaxParty);

            food = Mathf.RoundToInt(node.EffectiveFood * factor);
            materials = Mathf.RoundToInt(node.EffectiveMaterials * factor);
        }

        public static void ApplyBaseLoot(
            GameState state,
            int nodeIndex,
            IReadOnlyList<CrewMember> party,
            out int food,
            out int materials,
            out bool lost,
            List<string> log)
        {
            food = 0;
            materials = 0;
            lost = false;

            if (state == null || state.MapNodes == null
                || nodeIndex < 0 || nodeIndex >= state.MapNodes.Count)
            {
                lost = true;
                return;
            }

            MapNodeDefinition node = state.MapNodes[nodeIndex];
            if (node == null || party == null || party.Count == 0)
            {
                lost = true;
                return;
            }

            int survivors = 0;
            foreach (CrewMember looter in party)
            {
                if (looter != null && looter.IsAlive && state.Crew.Contains(looter))
                    survivors++;
            }

            if (survivors == 0)
            {
                lost = true;
                log?.Add(Localization.T("log.loot_lost", Localization.MapNodeName(node)));
                return;
            }

            EstimateBaseLoot(node, survivors, state.Config, out food, out materials);
            state.Food += food;
            state.Materials += materials;

            if (state.Stats != null)
            {
                state.Stats.FoodLooted += food;
                state.Stats.MaterialsLooted += materials;
            }

            log?.Add(Localization.T("log.loot_base", food, materials));

            // Si hay un vigía apostado en la cofia del mástil, localiza suministros adicionales (+25%)
            bool hasLookout = state.GetFirstBuiltRoom(RoomType.CrowNest) != null
                           && state.GetFirstBuiltRoom(RoomType.CrowNest).Workers.Any(w => w != null && w.IsAlive && !w.IsOnExpedition);
            if (hasLookout && (food > 0 || materials > 0))
            {
                int bonusFood = Mathf.Max(food > 0 ? 1 : 0, Mathf.RoundToInt(food * 0.25f));
                int bonusMaterials = Mathf.Max(materials > 0 ? 1 : 0, Mathf.RoundToInt(materials * 0.25f));
                if (bonusFood > 0 || bonusMaterials > 0)
                {
                    food += bonusFood;
                    materials += bonusMaterials;
                    state.Food += bonusFood;
                    state.Materials += bonusMaterials;
                    if (state.Stats != null)
                    {
                        state.Stats.FoodLooted += bonusFood;
                        state.Stats.MaterialsLooted += bonusMaterials;
                    }
                    log?.Add(Localization.T("log.lookout_bonus", bonusFood, bonusMaterials));
                }
            }
        }
    }
}
