using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        public enum ExpeditionRopePhase
        {
            None,
            Descending,
            RopesHanging,
            Ascending,
            Retracting
        }

        private VisualElement expeditionRopeLayer;
        private readonly List<VisualElement> activeRopeUnits = new List<VisualElement>();
        private readonly List<VisualElement> activeRopeLines = new List<VisualElement>();
        private readonly List<CrewMember> activeExpeditionRopeCrew = new List<CrewMember>();
        private readonly List<float> activeRopeXCoords = new List<float>();

        private ExpeditionRopePhase ropePhase = ExpeditionRopePhase.None;
        private float ropePhaseProgress = 0f;
        private const float RopeDescentDuration = 1.65f;
        private const float RopeAscentDuration = 1.65f;
        private const float RopeRetractDuration = 0.45f;

        private const float DeckRopeY = 577f;
        private const float OffScreenRopeY = 1120f;
        private const float RopeTopAnchorY = 592f;
        private const float RopeLineHeight = 560f;

        private bool wasTravelingLastFrame = false;
        private bool wasExpeditionActiveLastFrame = false;
        private readonly List<CrewMember> cachedExpeditionLooters = new List<CrewMember>();

        /// <summary>
        /// Inicializa la capa de cuerdas de expedición en el dirigible, ubicándola detrás de los tokens
        /// para que los tripulantes queden visualmente agarrados delante de la cuerda.
        /// </summary>
        private void InitializeExpeditionRopes()
        {
            if (shipElement == null) return;

            expeditionRopeLayer = shipElement.Q<VisualElement>("expedition-rope-layer");
            if (expeditionRopeLayer == null)
            {
                expeditionRopeLayer = new VisualElement { name = "expedition-rope-layer" };
                expeditionRopeLayer.AddToClassList("expedition-rope-layer");
                expeditionRopeLayer.pickingMode = PickingMode.Ignore;

                // Insertar justo detrás de la capa de tripulantes (crewDeck)
                if (crewDeck != null && shipElement.Contains(crewDeck))
                {
                    int index = shipElement.IndexOf(crewDeck);
                    shipElement.Insert(index, expeditionRopeLayer);
                }
                else
                {
                    shipElement.Add(expeditionRopeLayer);
                }
            }

            expeditionRopeLayer.Clear();
            activeRopeUnits.Clear();
            activeRopeLines.Clear();
            activeExpeditionRopeCrew.Clear();
            activeRopeXCoords.Clear();

            GameState state = controller != null ? controller.State : null;
            if (state != null && state.Map != null)
            {
                wasTravelingLastFrame = state.Map.Travel != null;
                wasExpeditionActiveLastFrame = state.Map.Expedition != null;

                if (state.Map.Expedition != null && state.Map.Expedition.Looters.Count > 0)
                {
                    DeployRopesForExpedition(state.Map.Expedition.Looters, ExpeditionRopePhase.RopesHanging);
                }
            }
        }

        /// <summary>
        /// Indica si un tripulante está actualmente animando su descenso o ascenso por una cuerda.
        /// </summary>
        public bool IsRopeAnimationActive(CrewMember crew)
        {
            if (crew == null) return false;
            if (ropePhase == ExpeditionRopePhase.Descending || ropePhase == ExpeditionRopePhase.Ascending)
            {
                return activeExpeditionRopeCrew.Contains(crew);
            }
            if (IsExpeditionCinematicActive && ropePhase == ExpeditionRopePhase.RopesHanging)
            {
                return activeExpeditionRopeCrew.Contains(crew);
            }
            return false;
        }

        /// <summary>
        /// Indica si el grupo de expedición está subiendo por las cuerdas (o esperando su ascenso en este frame)
        /// para diferir modales hasta que pisen cubierta.
        /// </summary>
        public bool IsRopeAscentActive()
        {
            if (IsExpeditionCinematicActive)
                return true;

            if (ropePhase == ExpeditionRopePhase.Ascending || ropePhase == ExpeditionRopePhase.Retracting)
                return true;

            GameState state = controller != null ? controller.State : null;
            return wasExpeditionActiveLastFrame
                && state != null
                && state.Map != null
                && state.Map.Expedition == null
                && (ropePhase == ExpeditionRopePhase.Descending || ropePhase == ExpeditionRopePhase.RopesHanging);
        }

        /// <summary>
        /// Dispara la animación de descenso por cuerdas de los tripulantes seleccionados al confirmar la expedición.
        /// </summary>
        public void TriggerRopeDescent(IReadOnlyList<CrewMember> looters)
        {
            if (looters == null || looters.Count == 0) return;

            cachedExpeditionLooters.Clear();
            cachedExpeditionLooters.AddRange(looters);

            DeployRopesForExpedition(looters, ExpeditionRopePhase.Descending);
            ropePhaseProgress = 0f;

            // Posicionar inicialmente los tokens en la parte superior de cada cuerda sobre la barandilla
            for (int i = 0; i < activeExpeditionRopeCrew.Count; i++)
            {
                CrewMember crew = activeExpeditionRopeCrew[i];
                ResetCookFishingRoutine(crew);
                CrewTokenUI token = FindCrewToken(crew);
                if (token != null)
                {
                    token.HideFishingKit();
                    float ropeX = activeRopeXCoords[i];
                    token.CurrentLeft = ropeX - TokenSize.x * 0.5f;
                    token.CurrentTop = DeckRopeY;
                    token.Root.style.left = token.CurrentLeft;
                    token.Root.style.top = token.CurrentTop;
                    token.Root.style.display = DisplayStyle.Flex;
                    token.Root.style.opacity = 1f;
                    if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                }
            }
        }

        /// <summary>
        /// Dispara la animación de ascenso por cuerdas cuando la expedición concluye su misión en tierra.
        /// </summary>
        public void TriggerRopeAscent(IReadOnlyList<CrewMember> returners)
        {
            if (returners == null || returners.Count == 0) return;

            DeployRopesForExpedition(returners, ExpeditionRopePhase.Ascending);
            ropePhaseProgress = 0f;

            // Posicionar los tokens bajo la pantalla al inicio de la subida
            for (int i = 0; i < activeExpeditionRopeCrew.Count; i++)
            {
                CrewMember crew = activeExpeditionRopeCrew[i];
                ResetCookFishingRoutine(crew);
                CrewTokenUI token = FindCrewToken(crew);
                if (token != null)
                {
                    token.HideFishingKit();
                    float ropeX = activeRopeXCoords[i];
                    token.CurrentLeft = ropeX - TokenSize.x * 0.5f;
                    token.CurrentTop = OffScreenRopeY;
                    token.Root.style.left = token.CurrentLeft;
                    token.Root.style.top = token.CurrentTop;
                    token.Root.style.display = DisplayStyle.Flex;
                    token.Root.style.opacity = 1f;
                    if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                }
            }
        }

        /// <summary>
        /// Crea visualmente los elementos de cuerda anclados al dirigible para el número de tripulantes indicado.
        /// </summary>
        private void DeployRopesForExpedition(IReadOnlyList<CrewMember> crewList, ExpeditionRopePhase phase)
        {
            if (expeditionRopeLayer == null) return;

            expeditionRopeLayer.Clear();
            activeRopeUnits.Clear();
            activeRopeLines.Clear();
            activeExpeditionRopeCrew.Clear();
            activeRopeXCoords.Clear();

            int count = crewList.Count;
            if (count == 0) return;

            activeExpeditionRopeCrew.AddRange(crewList);
            ropePhase = phase;

            float[] coords;
            if (count == 1)
                coords = new[] { 700f };
            else if (count == 2)
                coords = new[] { 630f, 750f };
            else
                coords = new[] { 580f, 680f, 780f };

            for (int i = 0; i < count; i++)
            {
                float rx = i < coords.Length ? coords[i] : (600f + i * 110f);
                activeRopeXCoords.Add(rx);

                VisualElement unit = new VisualElement();
                unit.AddToClassList("expedition-rope-unit");
                unit.pickingMode = PickingMode.Ignore;
                unit.style.left = rx;
                unit.style.top = RopeTopAnchorY;

                VisualElement cleat = new VisualElement();
                cleat.AddToClassList("expedition-rope-cleat");
                cleat.pickingMode = PickingMode.Ignore;

                VisualElement line = new VisualElement();
                line.AddToClassList("expedition-rope-line");
                line.pickingMode = PickingMode.Ignore;
                line.style.height = RopeLineHeight;

                unit.Add(cleat);
                unit.Add(line);
                expeditionRopeLayer.Add(unit);

                activeRopeUnits.Add(unit);
                activeRopeLines.Add(line);
            }
        }

        /// <summary>
        /// Oculta y limpia completamente las cuerdas al terminar el ciclo de ascenso y repliegue.
        /// </summary>
        private void ClearRopes()
        {
            if (expeditionRopeLayer != null)
                expeditionRopeLayer.Clear();

            activeRopeUnits.Clear();
            activeRopeLines.Clear();
            activeExpeditionRopeCrew.Clear();
            activeRopeXCoords.Clear();
            ropePhase = ExpeditionRopePhase.None;
            ropePhaseProgress = 0f;
        }

        /// <summary>
        /// Actualiza en cada frame el estado de las cuerdas, oscilación suave con el viento,
        /// interpolación de descenso/ascenso de tripulantes y detección de llegada de viajes.
        /// </summary>
        private void UpdateExpeditionRopes(float dt)
        {
            if (controller == null || controller.State == null || isMainMenuActive)
                return;

            GameState state = controller.State;

            // 0. Salvaguarda si el dirigible está en vuelo sin expedición ni gente fuera: nunca dejar cuerdas colgadas en el aire
            if (state.Map != null && !state.Map.IsLanded && state.Map.Expedition == null && !MapSystem.HasCrewOnExpedition(state))
            {
                if (ropePhase == ExpeditionRopePhase.Descending || ropePhase == ExpeditionRopePhase.RopesHanging)
                {
                    ClearRopes();
                    wasExpeditionActiveLastFrame = false;
                    cachedExpeditionLooters.Clear();
                }
            }

            // 1. Detección de llegada tras un viaje: el barco se detiene y pregunta qué tripulantes deben ir
            bool isTraveling = state.Map != null && state.Map.Travel != null;
            if (wasTravelingLastFrame && !isTraveling && state.Map != null && state.Map.IsLanded)
            {
                if (MapSystem.CanLoot(state) && !IsOpen(lootModal) && !IsOpen(eventModal) && !IsExpeditionCinematicActive)
                {
                    OpenLoot();
                }
            }
            wasTravelingLastFrame = isTraveling;

            // 2. Detección del fin o inicio externo de una expedición activa
            bool isExpeditionActive = state.Map != null && state.Map.Expedition != null;
            if (wasExpeditionActiveLastFrame && !isExpeditionActive && !IsExpeditionCinematicActive)
            {
                if (cachedExpeditionLooters.Count > 0 && ropePhase != ExpeditionRopePhase.Ascending && ropePhase != ExpeditionRopePhase.Retracting)
                {
                    TriggerRopeAscent(cachedExpeditionLooters);
                }
            }
            else if (isExpeditionActive && ropePhase == ExpeditionRopePhase.None && state.Map.Expedition.Looters.Count > 0)
            {
                DeployRopesForExpedition(state.Map.Expedition.Looters, ExpeditionRopePhase.RopesHanging);
            }
            if (isExpeditionActive && state.Map.Expedition != null)
            {
                cachedExpeditionLooters.Clear();
                cachedExpeditionLooters.AddRange(state.Map.Expedition.Looters);
            }
            wasExpeditionActiveLastFrame = isExpeditionActive;

            if (ropePhase == ExpeditionRopePhase.None)
                return;

            float now = Time.time;

            // Oscilación suave de las cuerdas colgando con el viento
            for (int i = 0; i < activeRopeUnits.Count; i++)
            {
                VisualElement unit = activeRopeUnits[i];
                float sway = Mathf.Sin(now * 1.5f + i * 0.75f) * 1.3f;
                unit.style.rotate = new Rotate(Angle.Degrees(sway));
            }

            // 3. Máquina de estados de animación de descenso / ascenso
            if (ropePhase == ExpeditionRopePhase.Descending)
            {
                ropePhaseProgress += dt / RopeDescentDuration;
                float t = Mathf.Clamp01(ropePhaseProgress);
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                float curY = Mathf.Lerp(DeckRopeY, OffScreenRopeY, smoothT);

                for (int i = 0; i < activeExpeditionRopeCrew.Count; i++)
                {
                    CrewMember crew = activeExpeditionRopeCrew[i];
                    CrewTokenUI token = FindCrewToken(crew);
                    if (token != null)
                    {
                        float rx = activeRopeXCoords[i];
                        float sway = Mathf.Sin(now * 1.5f + i * 0.75f) * 1.3f;
                        float swayX = Mathf.Sin(sway * Mathf.Deg2Rad) * Mathf.Max(0f, curY - RopeTopAnchorY);
                        token.CurrentLeft = rx + swayX - TokenSize.x * 0.5f;
                        token.CurrentTop = curY;
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop;
                        token.Root.style.display = DisplayStyle.Flex;

                        float climbSway = Mathf.Sin(now * 16f + i * 2f) * 5.5f;
                        token.Character.style.rotate = new Rotate(Angle.Degrees(climbSway));
                        token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                        if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                    }
                }

                // Fundido anticipado durante el tramo final del descenso para evitar el parpadeo en el barco
                if (expeditionFadeOverlay != null && t >= 0.65f)
                {
                    float fadeT = Mathf.Clamp01((t - 0.65f) / 0.35f);
                    Show(expeditionFadeOverlay);
                    expeditionFadeOverlay.style.opacity = Mathf.SmoothStep(0f, 0.90f, fadeT);
                }

                if (t >= 1f)
                {
                    // Desaparecen bajo la pantalla; las cuerdas se quedan colgando
                    for (int i = 0; i < activeExpeditionRopeCrew.Count; i++)
                    {
                        CrewTokenUI token = FindCrewToken(activeExpeditionRopeCrew[i]);
                        if (token != null)
                        {
                            token.Root.style.display = DisplayStyle.None;
                            if (token.StatusIcon != null) token.StatusIcon.text = "";
                        }
                    }
                    ropePhase = ExpeditionRopePhase.RopesHanging;
                    ropePhaseProgress = 0f;
                    BeginExpeditionCinematicFromDescent();
                }
            }
            else if (ropePhase == ExpeditionRopePhase.Ascending)
            {
                ropePhaseProgress += dt / RopeAscentDuration;
                float t = Mathf.Clamp01(ropePhaseProgress);
                float smoothT = Mathf.SmoothStep(0f, 1f, t);
                float curY = Mathf.Lerp(OffScreenRopeY, DeckRopeY, smoothT);

                for (int i = 0; i < activeExpeditionRopeCrew.Count; i++)
                {
                    CrewMember crew = activeExpeditionRopeCrew[i];
                    CrewTokenUI token = FindCrewToken(crew);
                    if (token != null)
                    {
                        float rx = activeRopeXCoords[i];
                        float sway = Mathf.Sin(now * 1.5f + i * 0.75f) * 1.3f;
                        float swayX = Mathf.Sin(sway * Mathf.Deg2Rad) * Mathf.Max(0f, curY - RopeTopAnchorY);
                        token.CurrentLeft = rx + swayX - TokenSize.x * 0.5f;
                        token.CurrentTop = curY;
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop;
                        token.Root.style.display = DisplayStyle.Flex;

                        float climbSway = Mathf.Sin(now * 15f + i * 2f) * 5.0f;
                        token.Character.style.rotate = new Rotate(Angle.Degrees(climbSway));
                        token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                        if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                    }
                }

                if (t >= 1f)
                {
                    // Tripulantes pisan de nuevo la cubierta
                    for (int i = 0; i < activeExpeditionRopeCrew.Count; i++)
                    {
                        CrewMember crew = activeExpeditionRopeCrew[i];
                        CrewTokenUI token = FindCrewToken(crew);
                        if (token != null)
                        {
                            token.TargetTop = DeckRopeY;
                            token.CurrentTop = DeckRopeY;
                            token.Root.style.top = DeckRopeY;
                            token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                            if (token.StatusIcon != null) token.StatusIcon.text = "";
                        }
                    }
                    ropePhase = ExpeditionRopePhase.Retracting;
                    ropePhaseProgress = 0f;
                }
            }
            else if (ropePhase == ExpeditionRopePhase.Retracting)
            {
                ropePhaseProgress += dt / RopeRetractDuration;
                float t = Mathf.Clamp01(ropePhaseProgress);

                for (int i = 0; i < activeRopeLines.Count; i++)
                {
                    VisualElement line = activeRopeLines[i];
                    line.style.height = Mathf.Lerp(RopeLineHeight, 0f, t);
                    line.style.opacity = 1f - t;
                }

                if (t >= 1f)
                {
                    ClearRopes();
                    cachedExpeditionLooters.Clear();
                    SuppressTooltipsAfterModalReturn();
                    Refresh();
                }
            }
        }

        private CrewTokenUI FindCrewToken(CrewMember crew)
        {
            if (crew == null || crewTokens == null) return null;
            for (int i = 0; i < crewTokens.Count; i++)
            {
                if (crewTokens[i] != null && crewTokens[i].Crew == crew)
                    return crewTokens[i];
            }
            return null;
        }
    }
}
