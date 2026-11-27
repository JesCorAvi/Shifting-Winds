using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Fachada y ciclo de vida de la rutina de caza aérea con arpón del cocinero.
    /// Coordina la subida a cubierta, la sesión de caza balística (GameUIController.HarpoonHunt.cs),
    /// el transporte de la presa y el faenado en la cocina para hasta 2 cazadores independientes.
    /// </summary>
    public enum CookFishingPhase
    {
        CookingInKitchen,       // En la cocina preparando mesas
        WalkToDeck,             // Subiendo hacia la barandilla de cubierta
        HarpoonHunting,         // Sesión activa de caza con arpón (avistamiento, apuntado, tiro balístico y resolución)
        WaitingForAnt,          // Estado compatible de vigía
        AimAndShootHarpoon,     // Estado compatible de tiro
        PullAndDropAntToDeck,   // Estado compatible de impacto
        PickUpFromDeck,         // Estado compatible de recogida
        ReturnToKitchen,        // Bajando de regreso a la cocina cargando la presa
        CookingCatch            // Picando y faenando la carne de la presa en la cocina
    }

    public partial class GameUIController
    {
        private class CookRoutineData
        {
            public CrewMember crew;
            public CookFishingPhase phase = CookFishingPhase.CookingInKitchen;
            public float timer = 0f;
            public float phaseDuration = 14f;
            public Vector2 startPos;
            public Vector2 targetPos;
            public float facing = 1f;
            public Sprite beastSprite;
            public bool foodAwarded;
        }

        private VisualElement cookFishingLayer;
        private readonly Image[] kitchenPrepBeastElements = new Image[MaxHunters];
        private Image kitchenPrepBeastElement => kitchenPrepBeastElements[0];
        private readonly Dictionary<CrewMember, CookRoutineData> cookRoutines = new Dictionary<CrewMember, CookRoutineData>();

        private void InitializeCookFishing()
        {
            if (shipElement == null) return;

            cookFishingLayer = shipElement.Q<VisualElement>("cook-fishing-layer");
            if (cookFishingLayer == null)
            {
                cookFishingLayer = new VisualElement { name = "cook-fishing-layer" };
                cookFishingLayer.AddToClassList("layer");
                cookFishingLayer.pickingMode = PickingMode.Ignore;

                if (crewDeck != null && shipElement.Contains(crewDeck))
                {
                    int index = shipElement.IndexOf(crewDeck);
                    shipElement.Insert(index, cookFishingLayer);
                }
                else
                {
                    shipElement.Add(cookFishingLayer);
                }
            }
            cookFishingLayer.Clear();

            // Presas sobre las mesas de despiece de cocina durante CookingCatch (para hasta 2 cocineros simultáneos)
            for (int h = 0; h < MaxHunters; h++)
            {
                Image prepElem = new Image { name = $"kitchen-prep-beast-{h}" };
                prepElem.AddToClassList("kitchen-prep-beast");
                prepElem.pickingMode = PickingMode.Ignore;
                prepElem.style.position = Position.Absolute;
                prepElem.style.display = DisplayStyle.None;
                cookFishingLayer.Add(prepElem);
                kitchenPrepBeastElements[h] = prepElem;
            }

            InitializeHarpoonHuntEffects();
            HideAllFishingVisuals();
        }

        private void HideAllFishingVisuals()
        {
            for (int h = 0; h < MaxHunters; h++)
            {
                if (kitchenPrepBeastElements[h] != null)
                    kitchenPrepBeastElements[h].style.display = DisplayStyle.None;
            }
            ClearHarpoonHuntVisuals();

            for (int i = 0; i < crewTokens.Count; i++)
                crewTokens[i]?.HideFishingKit();
        }

        private CookRoutineData GetOrCreateCookRoutine(CrewMember crew, int indexInKitchen)
        {
            if (crew == null) return null;
            if (!cookRoutines.TryGetValue(crew, out CookRoutineData data))
            {
                data = new CookRoutineData
                {
                    crew = crew,
                    phase = CookFishingPhase.CookingInKitchen,
                    timer = 0f,
                    phaseDuration = 10f + indexInKitchen * 8f
                };
                cookRoutines[crew] = data;
            }
            return data;
        }

        public void ResetCookFishingRoutine(CrewMember crew)
        {
            if (crew == null) return;
            if (cookRoutines.TryGetValue(crew, out CookRoutineData data))
            {
                data.phase = CookFishingPhase.CookingInKitchen;
                data.timer = 0f;
                data.phaseDuration = UnityEngine.Random.Range(16f, 26f);
                data.beastSprite = null;
                data.foodAwarded = false;
            }

            for (int i = 0; i < crewTokens.Count; i++)
            {
                if (crewTokens[i].Crew == crew)
                {
                    crewTokens[i].HideFishingKit();
                    break;
                }
            }

            AbortHarpoonHuntSession(crew);
            for (int h = 0; h < MaxHunters; h++)
            {
                if (kitchenPrepBeastElements[h] != null)
                    kitchenPrepBeastElements[h].style.display = DisplayStyle.None;
            }
        }

        private bool IsCookInActiveFishingRoutine(CrewMember crew)
        {
            if (crew == null) return false;
            if (cookRoutines.TryGetValue(crew, out CookRoutineData data))
            {
                return data.phase == CookFishingPhase.WalkToDeck ||
                       data.phase == CookFishingPhase.HarpoonHunting ||
                       data.phase == CookFishingPhase.ReturnToKitchen;
            }
            return false;
        }

        private Vector2 GetCookDeckFishingSpot(int workerIndex, float smoothElevation, float deckElevationShift)
        {
            // Separación física en cubierta del velero orientado hacia la derecha:
            // Cazador 0 en proa (765f), Cazador 1 en cubierta media (595f), Cazador 2 en cubierta trasera (445f)
            float spotX = (workerIndex == 0) ? 765f : ((workerIndex == 1) ? 595f : 445f);
            float deckFloorY = (613f - TokenSize.y) + deckWalkBaselineOffsetY;
            float deckPlankY = deckFloorY + deckElevationShift;
            return new Vector2(spotX, Mathf.Lerp(deckFloorY, deckPlankY, smoothElevation));
        }

        private Vector2 GetKitchenStationSpot(CrewMember crew)
        {
            if (crew == null || crew.AssignedRoom == null) return new Vector2(855f, 402f);
            RoomState room = crew.AssignedRoom;
            int workerIndex = Mathf.Max(0, room.Workers.IndexOf(crew));
            Vector2 roomCenter = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
            float offsetX = (workerIndex - (room.Workers.Count - 1) * 0.5f) * 36f;
            return new Vector2(roomCenter.x + offsetX - TokenSize.x * 0.5f, roomCenter.y + RoomSize.y * 0.5f - TokenSize.y - 4f);
        }

        /// <summary>
        /// Actualiza la visualización cinemática del token del cocinero durante el desplazamiento y la caza.
        /// </summary>
        private void UpdateActiveCookFishingToken(CrewTokenUI token, float now, float smoothElevation, float deckElevationShift)
        {
            if (token == null || token.Crew == null || !cookRoutines.TryGetValue(token.Crew, out CookRoutineData routine)) return;

            int workerIndex = Mathf.Clamp(token.Crew.AssignedRoom != null ? token.Crew.AssignedRoom.Workers.IndexOf(token.Crew) : 0, 0, MaxHunters - 1);
            Vector2 deckSpot = GetCookDeckFishingSpot(workerIndex, smoothElevation, deckElevationShift);
            token.Root.style.opacity = 1f;

            switch (routine.phase)
            {
                case CookFishingPhase.WalkToDeck:
                {
                    token.HideFishingKit();
                    float t = Mathf.Clamp01(routine.timer / routine.phaseDuration);
                    Vector2 curPos = Vector2.Lerp(routine.startPos, routine.targetPos, Mathf.SmoothStep(0f, 1f, t));
                    float walkBob = Mathf.Sin(t * Mathf.PI * 8f) * 2.8f;

                    token.CurrentLeft = curPos.x;
                    token.CurrentTop = curPos.y;
                    token.FacingDirection = routine.facing;
                    token.Root.style.left = curPos.x;
                    token.Root.style.top = curPos.y + walkBob;
                    token.Character.style.scale = new Scale(new Vector2(routine.facing, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(t * Mathf.PI * 8f) * 3.5f * routine.facing));
                    if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                    break;
                }

                case CookFishingPhase.HarpoonHunting:
                {
                    token.CurrentLeft = deckSpot.x;
                    token.CurrentTop = deckSpot.y;
                    token.FacingDirection = 1f;
                    token.Root.style.left = deckSpot.x;
                    break;
                }

                case CookFishingPhase.ReturnToKitchen:
                {
                    token.HideFishingKit();
                    float t = Mathf.Clamp01(routine.timer / routine.phaseDuration);
                    Vector2 curPos = Vector2.Lerp(routine.startPos, routine.targetPos, Mathf.SmoothStep(0f, 1f, t));
                    float walkBob = Mathf.Sin(t * Mathf.PI * 8f) * 2.8f;

                    token.CurrentLeft = curPos.x;
                    token.CurrentTop = curPos.y;
                    token.FacingDirection = routine.facing;
                    token.Root.style.left = curPos.x;
                    token.Root.style.top = curPos.y + walkBob;
                    token.Character.style.scale = new Scale(new Vector2(routine.facing, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(t * Mathf.PI * 8f) * 3.5f * routine.facing));
                    if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }

                    if (routine.beastSprite != null)
                        RenderCarriedHarpoonPrey(curPos, routine.facing, routine.beastSprite, workerIndex);
                    break;
                }
            }
        }

        private void UpdateCookFishingRoutines(float dt, float smoothElevation, float deckElevationShift)
        {
            if (!initialized || controller == null || controller.State == null || isMainMenuActive)
            {
                HideAllFishingVisuals();
                return;
            }

            float unscaledDt = Time.unscaledDeltaTime;
            float simDt = dt;

            // Actualizar desvanecimiento y movimiento de partículas de impacto y salpicadura
            UpdateHarpoonParticles(unscaledDt);

            // Limpieza inmediata si algún tripulante ya no está en la cocina
            List<CrewMember> unassignedCooks = null;
            foreach (var kvp in cookRoutines)
            {
                if (kvp.Key == null || kvp.Key.AssignedRoom == null || kvp.Key.AssignedRoom.Type != RoomType.Kitchen)
                {
                    if (unassignedCooks == null) unassignedCooks = new List<CrewMember>();
                    unassignedCooks.Add(kvp.Key);
                }
            }
            if (unassignedCooks != null)
            {
                for (int u = 0; u < unassignedCooks.Count; u++)
                {
                    ResetCookFishingRoutine(unassignedCooks[u]);
                    cookRoutines.Remove(unassignedCooks[u]);
                }
            }

            float now = Time.time;

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewTokenUI token = crewTokens[i];
                if (token.Crew == null || token.Crew.AssignedRoom == null || !token.Crew.AssignedRoom.IsBuilt || token.Crew.AssignedRoom.Type != RoomType.Kitchen)
                {
                    token.HideFishingKit();
                    continue;
                }

                int workerIndex = Mathf.Clamp(token.Crew.AssignedRoom.Workers.IndexOf(token.Crew), 0, MaxHunters - 1);
                CookRoutineData routine = GetOrCreateCookRoutine(token.Crew, workerIndex);

                // Si el cocinero está durmiendo, yendo a camarotes, comiendo o yendo a la cocina, pausar la caza en cubierta
                if (token.Crew.ActivityState == CrewActivityState.Sleeping ||
                    token.Crew.ActivityState == CrewActivityState.WalkingToCabin ||
                    token.Crew.ActivityState == CrewActivityState.Eating ||
                    token.Crew.ActivityState == CrewActivityState.WalkingToKitchen)
                {
                    token.HideFishingKit();
                    if (routine.phase == CookFishingPhase.HarpoonHunting || routine.phase == CookFishingPhase.WalkToDeck)
                    {
                        AbortHarpoonHuntSession(token.Crew);
                    }
                    routine.phase = CookFishingPhase.CookingInKitchen;
                    routine.timer = 0f;
                    continue;
                }

                if (token.Pressed)
                {
                    ResetCookFishingRoutine(token.Crew);
                    continue;
                }

                routine.timer += simDt;
                Vector2 deckSpot = GetCookDeckFishingSpot(workerIndex, smoothElevation, deckElevationShift);
                bool isDeckViewDetailed = cameraElevation > 0.45f;

                switch (routine.phase)
                {
                    case CookFishingPhase.CookingInKitchen:
                        token.HideFishingKit();
                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.WalkToDeck;
                            routine.timer = 0f;
                            routine.phaseDuration = 2.8f;
                            routine.startPos = new Vector2(token.CurrentLeft, token.CurrentTop);
                            routine.targetPos = deckSpot;
                            routine.facing = 1f;
                        }
                        break;

                    case CookFishingPhase.WalkToDeck:
                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.HarpoonHunting;
                            routine.timer = 0f;
                            routine.phaseDuration = 999f;
                            StartHarpoonHunt(token.Crew, deckSpot, workerIndex);
                        }
                        break;

                    case CookFishingPhase.HarpoonHunting:
                        UpdateHarpoonHuntSession(token.Crew, simDt, unscaledDt, token, isDeckViewDetailed, workerIndex);
                        break;

                    case CookFishingPhase.ReturnToKitchen:
                        if (routine.timer >= routine.phaseDuration)
                        {
                            if (routine.beastSprite != null)
                            {
                                routine.phase = CookFishingPhase.CookingCatch;
                                routine.timer = 0f;
                                routine.phaseDuration = 7.0f;
                            }
                            else
                            {
                                routine.phase = CookFishingPhase.CookingInKitchen;
                                routine.timer = 0f;
                                routine.phaseDuration = UnityEngine.Random.Range(18f, 28f);
                            }
                        }
                        break;

                    case CookFishingPhase.CookingCatch:
                        token.HideFishingKit();

                        // Otorga la comida de compensación si aún no se otorgó en cubierta
                        if (!routine.foodAwarded && controller != null && controller.State != null)
                        {
                            routine.foodAwarded = true;
                            GameState state = controller.State;
                            GameConfig cfg = state.Config ?? (database != null ? database.config : null);
                            int reward = cfg != null ? cfg.harpoonFoodReward : 4;
                            state.Food = Mathf.Min(state.MaxFood, state.Food + reward);
                        }

                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.CookingInKitchen;
                            routine.timer = 0f;
                            routine.phaseDuration = UnityEngine.Random.Range(18f, 28f);
                            routine.beastSprite = null;
                            if (kitchenPrepBeastElements[workerIndex] != null)
                                kitchenPrepBeastElements[workerIndex].style.display = DisplayStyle.None;
                        }
                        break;
                }
            }

            RenderHarpoonKitchenPrepVisuals(now);
        }

        private void RenderCarriedHarpoonPrey(Vector2 curPos, float facing, Sprite preySprite, int hunterIdx)
        {
            hunterIdx = Mathf.Clamp(hunterIdx, 0, MaxHunters - 1);
            Image elem = kitchenPrepBeastElements[hunterIdx];
            if (elem == null) return;

            Sprite spriteToUse = preySprite ?? GetRandomAmbientAntSprite();
            elem.style.display = DisplayStyle.Flex;
            elem.sprite = spriteToUse;
            elem.style.unityBackgroundImageTintColor = Color.white;
            float carryW = 160f;
            float carryH = carryW / BaseAntAspect;
            elem.style.width = carryW;
            elem.style.height = carryH;
            float carrySide = (facing > 0) ? 24f : -16f;
            elem.style.left = curPos.x + carrySide - carryW * 0.35f;
            elem.style.top = curPos.y - carryH * 0.2f;
            elem.style.scale = new Scale(new Vector2(0.85f * facing, 0.85f));
            elem.style.rotate = new Rotate(Angle.Degrees(18f * facing));
        }

        private void RenderHarpoonKitchenPrepVisuals(float now)
        {
            if (controller == null || controller.State == null)
            {
                for (int h = 0; h < MaxHunters; h++)
                    if (kitchenPrepBeastElements[h] != null) kitchenPrepBeastElements[h].style.display = DisplayStyle.None;
                return;
            }

            RoomState kitchen = controller.State.BuiltRooms(RoomType.Kitchen).FirstOrDefault();
            if (kitchen == null)
            {
                for (int h = 0; h < MaxHunters; h++)
                    if (kitchenPrepBeastElements[h] != null) kitchenPrepBeastElements[h].style.display = DisplayStyle.None;
                return;
            }

            Vector2 kitchenCenter = CanvasToShipUi(GetSlotCanvasPosition(kitchen.SlotIndex));
            float roomFloorY = kitchenCenter.y + RoomSize.y * 0.5f - 6f;

            for (int h = 0; h < MaxHunters; h++)
            {
                Image elem = kitchenPrepBeastElements[h];
                if (elem == null) continue;

                CookRoutineData match = null;
                for (int i = 0; i < kitchen.Workers.Count; i++)
                {
                    if (i == h && cookRoutines.TryGetValue(kitchen.Workers[i], out CookRoutineData r))
                    {
                        match = r;
                        break;
                    }
                }

                // En la cocina ya no se muestra la hormiga gigante para evitar saturar el espacio de trabajo interior
                if (match == null || match.phase != CookFishingPhase.ReturnToKitchen)
                {
                    elem.style.display = DisplayStyle.None;
                }
            }
        }
    }
}
