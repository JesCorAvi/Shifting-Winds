using System.Collections.Generic;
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
        }
    }
}
