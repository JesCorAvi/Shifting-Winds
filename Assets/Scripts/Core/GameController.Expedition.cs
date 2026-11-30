using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Extensión parcial de GameController para la transición inmediata de expediciones
    /// hacia la cinemática narrativa a pantalla completa.
    /// </summary>
    public partial class GameController
    {
        /// <summary>
        /// Finaliza de inmediato el temporizador de la expedición activa y dispara el evento
        /// de saqueo para presentarlo dentro de la cinemática narrativa sin espera pasiva.
        /// Mantiene intacto el flujo con temporizador para simulaciones headless y smoke tests.
        /// </summary>
        public bool CompleteExpeditionForCinematic()
        {
            if (State == null || State.Map == null || State.Map.Expedition == null)
                return false;

            MapExpedition expedition = State.Map.Expedition;
            expedition.RemainingSeconds = 0f;
            expedition.TurnsRemaining = 0;

            if (expedition.Looters != null)
            {
                for (int i = 0; i < expedition.Looters.Count; i++)
                {
                    if (expedition.Looters[i] != null)
                        expedition.Looters[i].ExpeditionTurnsRemaining = 0;
                }
            }

            CheckExpeditionReturn();
            if (HasLootResult && !LootWasLost && (LootFoodGained > 0 || LootMaterialsGained > 0))
                AudioManager.PlayLootReceived();
            return PendingEvent != null || HasLootResult;
        }
    }
}
