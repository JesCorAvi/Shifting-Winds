using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public enum CookFishingPhase
    {
        CookingInKitchen,       // Cocinando normalmente en la cocina
        WalkToDeck,             // Caminando suavemente desde la cocina hacia la barandilla de cubierta
        CastLine,               // Lanzamiento de caña (balanceo atrás, latigazo adelante y sedal desplegándose)
        FishingIdle,            // Esperando con caña flectando suavemente y sedal oscilando al viento
        BiteReaction,           // ¡Tirón y forcejeo! Sacudida de caña, recogida y destello flotante +Food
        ReturnToKitchen,        // Caminando de regreso a la cocina con la presa izada
        CookingCatch            // Picando la captura en la tabla de cocina antes de volver al ciclo normal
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
            public float biteTime = 4f;
            public Vector2 hookShipPos;
        }

        private VisualElement cookFishingLayer;
        private Image fishingBeastElement;
        private Image kitchenPrepBeastElement;
        private readonly List<VisualElement> fishingPuffElements = new List<VisualElement>();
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
                shipElement.Add(cookFishingLayer);
            }

            cookFishingLayer.Clear();

            // Bestia voladora en el cielo / izada
            fishingBeastElement = new Image { name = "fishing-beast" };
            fishingBeastElement.AddToClassList("fishing-beast");
            fishingBeastElement.pickingMode = PickingMode.Ignore;
            cookFishingLayer.Add(fishingBeastElement);

            // Presa sobre la tabla de cocina durante CookingCatch
            kitchenPrepBeastElement = new Image { name = "kitchen-prep-beast" };
            kitchenPrepBeastElement.AddToClassList("kitchen-prep-beast");
            kitchenPrepBeastElement.pickingMode = PickingMode.Ignore;
            cookFishingLayer.Add(kitchenPrepBeastElement);

            // Partículas de plumas / chispas de viento al forcejear
            fishingPuffElements.Clear();
            for (int p = 0; p < 4; p++)
            {
                VisualElement puff = new VisualElement();
                puff.AddToClassList("fishing-puff");
                puff.pickingMode = PickingMode.Ignore;
                puff.style.display = DisplayStyle.None;
                cookFishingLayer.Add(puff);
                fishingPuffElements.Add(puff);
            }

            HideAllFishingVisuals();
        }

        private void HideAllFishingVisuals()
        {
            if (fishingBeastElement != null) fishingBeastElement.style.display = DisplayStyle.None;
            if (kitchenPrepBeastElement != null) kitchenPrepBeastElement.style.display = DisplayStyle.None;
            for (int i = 0; i < fishingPuffElements.Count; i++)
                fishingPuffElements[i].style.display = DisplayStyle.None;

            for (int i = 0; i < crewTokens.Count; i++)
            {
                if (crewTokens[i] != null)
                    crewTokens[i].HideFishingKit();
            }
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
                    phaseDuration = 10f + indexInKitchen * 8f // Tiempos escalonados para múltiples cocineros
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
                data.phaseDuration = UnityEngine.Random.Range(14f, 22f);
                data.beastSprite = null;
            }

            for (int i = 0; i < crewTokens.Count; i++)
            {
                if (crewTokens[i].Crew == crew)
                {
                    crewTokens[i].HideFishingKit();
                    break;
                }
            }

            if (fishingBeastElement != null) fishingBeastElement.style.display = DisplayStyle.None;
            for (int i = 0; i < fishingPuffElements.Count; i++)
                fishingPuffElements[i].style.display = DisplayStyle.None;
        }

        private bool IsCookInActiveFishingRoutine(CrewMember crew)
        {
            if (crew == null) return false;
            if (cookRoutines.TryGetValue(crew, out CookRoutineData data))
            {
                return data.phase == CookFishingPhase.WalkToDeck ||
                       data.phase == CookFishingPhase.CastLine ||
                       data.phase == CookFishingPhase.FishingIdle ||
                       data.phase == CookFishingPhase.BiteReaction ||
                       data.phase == CookFishingPhase.ReturnToKitchen;
            }
            return false;
        }

        private Vector2 GetCookDeckFishingSpot(int workerIndex, float smoothElevation, float deckElevationShift)
        {
            float spotX = (workerIndex == 0) ? 935f : 905f;
            float deckFloorY = 320f - TokenSize.y; // Cota plana en modo lateral (aprox 208)
            float deckPlankY = 226f + deckElevationShift + 2f; // Cota 2.5D en cubierta elevada (aprox 276)
            float spotY = Mathf.Lerp(deckFloorY, deckPlankY, smoothElevation);
            return new Vector2(spotX, spotY);
        }

        private Vector2 GetKitchenStationSpot(CrewMember crew)
        {
            if (crew == null || crew.AssignedRoom == null) return new Vector2(855f, 402f);
            RoomState room = crew.AssignedRoom;
            int workerIndex = room.Workers.IndexOf(crew);
            if (workerIndex < 0) workerIndex = 0;

            Vector2 roomCenter = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
            float offsetX = (workerIndex - (room.Workers.Count - 1) * 0.5f) * 26f;
            float centerX = roomCenter.x + offsetX;
            float targetY = roomCenter.y + RoomSize.y * 0.5f - TokenSize.y - 4f;
            return new Vector2(centerX - TokenSize.x * 0.5f, targetY);
        }

        /// <summary>
        /// Gestiona el movimiento suave, la animación y la visibilidad del token del cocinero
        /// mientras está en el ciclo de pesca, previniendo conflictos y saltos de posición con salas.
        /// </summary>
        private void UpdateActiveCookFishingToken(CrewTokenUI token, float now, float smoothElevation, float deckElevationShift)
        {
            if (token == null || token.Crew == null) return;
            if (!cookRoutines.TryGetValue(token.Crew, out CookRoutineData routine)) return;

            int workerIndex = token.Crew.AssignedRoom != null ? token.Crew.AssignedRoom.Workers.IndexOf(token.Crew) : 0;
            if (workerIndex < 0) workerIndex = 0;

            Vector2 deckSpot = GetCookDeckFishingSpot(workerIndex, smoothElevation, deckElevationShift);
            Vector2 kitchenSpot = GetKitchenStationSpot(token.Crew);
            bool isDeckViewDetailed = cameraElevation > 0.45f;

            // En todas las fases exteriores el tripulante permanece 100% visible
            token.Root.style.opacity = 1f;

            switch (routine.phase)
            {
                case CookFishingPhase.WalkToDeck:
                {
                    token.HideFishingKit();
                    float t = Mathf.Clamp01(routine.timer / routine.phaseDuration);
                    float smoothT = Mathf.SmoothStep(0f, 1f, t);
                    Vector2 curPos = Vector2.Lerp(routine.startPos, routine.targetPos, smoothT);
                    float walkBob = Mathf.Sin(t * Mathf.PI * 8f) * 2.8f;
                    float walkTilt = Mathf.Sin(t * Mathf.PI * 8f) * 3.5f * routine.facing;

                    token.CurrentLeft = curPos.x;
                    token.CurrentTop = curPos.y;
                    token.FacingDirection = routine.facing;
                    token.Root.style.left = curPos.x;
                    token.Root.style.top = curPos.y + walkBob;
                    token.Character.style.scale = new Scale(new Vector2(routine.facing, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(walkTilt));
                    if (token.StatusIcon != null)
                    {
                        token.StatusIcon.text = isDeckViewDetailed ? "🎣" : "";
                        token.StatusIcon.style.top = -18f;
                    }
                    break;
                }

                case CookFishingPhase.CastLine:
                {
                    token.CurrentLeft = deckSpot.x;
                    token.CurrentTop = deckSpot.y;
                    token.FacingDirection = 1f;
                    token.Root.style.left = deckSpot.x;
                    token.Root.style.top = deckSpot.y;
                    token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                    if (token.StatusIcon != null)
                    {
                        token.StatusIcon.text = "🎣";
                        token.StatusIcon.style.top = -18f;
                    }

                    float castT = Mathf.Clamp01(routine.timer / routine.phaseDuration);
                    float rodAngle;
                    float charTilt;
                    float lineExtendT;

                    if (castT < 0.45f)
                    {
                        // Inclinación atrás y caña atrás
                        float subt = castT / 0.45f;
                        rodAngle = Mathf.Lerp(25f, -32f, Mathf.SmoothStep(0f, 1f, subt));
                        charTilt = -subt * 4.5f;
                        lineExtendT = 0f;
                    }
                    else if (castT < 0.85f)
                    {
                        // Latigazo hacia adelante y despliegue del sedal
                        float subt = (castT - 0.45f) / 0.4f;
                        rodAngle = Mathf.Lerp(-32f, 48f, Mathf.SmoothStep(0f, 1f, subt));
                        charTilt = Mathf.Lerp(-4.5f, 5f, subt);
                        lineExtendT = Mathf.SmoothStep(0f, 1f, subt);
                    }
                    else
                    {
                        // Reposo en ángulo de pesca
                        float subt = (castT - 0.85f) / 0.15f;
                        rodAngle = Mathf.Lerp(48f, 32f, subt);
                        charTilt = Mathf.Lerp(5f, 0f, subt);
                        lineExtendT = 1f;
                    }

                    token.Character.style.rotate = new Rotate(Angle.Degrees(charTilt));
                    RenderFishingKitOnToken(token, rodAngle, lineExtendT, 0f, now, isDeckViewDetailed, out routine.hookShipPos);
                    break;
                }

                case CookFishingPhase.FishingIdle:
                {
                    token.CurrentLeft = deckSpot.x;
                    token.CurrentTop = deckSpot.y;
                    token.FacingDirection = 1f;
                    token.Root.style.left = deckSpot.x;
                    float idleBob = Mathf.Sin(now * 2.4f) * 1.5f;
                    token.Root.style.top = deckSpot.y + idleBob;
                    token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(0f));

                    // Caña flectando suavemente con el viento
                    float rodAngle = 30f + Mathf.Sin(now * 2.8f) * 2.5f + Mathf.Sin(now * 5.6f) * 1f;
                    RenderFishingKitOnToken(token, rodAngle, 1f, 0f, now, isDeckViewDetailed, out routine.hookShipPos);

                    // Acercamiento de la bestia voladora antes de la picada
                    if (routine.timer >= routine.biteTime && routine.phaseDuration > routine.biteTime)
                    {
                        float approachT = Mathf.Clamp01((routine.timer - routine.biteTime) / (routine.phaseDuration - routine.biteTime));
                        RenderFlyingBeastApproach(routine.hookShipPos, routine.beastSprite, approachT, now, isDeckViewDetailed);
                        if (token.StatusIcon != null)
                        {
                            token.StatusIcon.text = "👀";
                            token.StatusIcon.style.top = -20f;
                        }
                    }
                    else
                    {
                        if (token.StatusIcon != null)
                        {
                            token.StatusIcon.text = isDeckViewDetailed ? "..." : "🎣";
                            token.StatusIcon.style.top = -18f;
                        }
                        if (fishingBeastElement != null) fishingBeastElement.style.display = DisplayStyle.None;
                    }
                    break;
                }

                case CookFishingPhase.BiteReaction:
                {
                    token.CurrentLeft = deckSpot.x;
                    token.CurrentTop = deckSpot.y;
                    token.FacingDirection = 1f;
                    token.Root.style.left = deckSpot.x;

                    float biteT = Mathf.Clamp01(routine.timer / routine.phaseDuration);

                    // Etapa 1: Tirón violento, recogida y forcejeo (0.0s - 1.6s)
                    if (biteT < 0.6f)
                    {
                        float struggleT = biteT / 0.6f;
                        float shake = Mathf.Sin(now * 28f) * (isDeckViewDetailed ? 12f : 6f);
                        float rodAngle = 54f + shake;

                        float pullTilt = -8f + Mathf.Sin(now * 20f) * 4f;
                        float pullBob = Mathf.Sin(now * 20f) * 2.5f;
                        token.Character.style.rotate = new Rotate(Angle.Degrees(pullTilt));
                        token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                        token.Root.style.top = deckSpot.y + pullBob;
                        if (token.StatusIcon != null)
                        {
                            token.StatusIcon.text = "❗";
                            token.StatusIcon.style.top = -22f + Mathf.Sin(now * 14f) * 2.5f;
                        }

                        // El sedal se recoge hacia arriba
                        float reelFactor = 1f - struggleT;
                        RenderFishingKitOnToken(token, rodAngle, reelFactor, 1f, now, isDeckViewDetailed, out routine.hookShipPos);
                        RenderHookedBeast(routine.hookShipPos, routine.beastSprite, now, isDeckViewDetailed);
                    }
                    // Etapa 2: Presa izada, celebración y partícula flotante +Food (1.6s - 2.8s)
                    else
                    {
                        float catchT = (biteT - 0.6f) / 0.4f;
                        token.HideFishingKit();

                        float hop = Mathf.Abs(Mathf.Sin(catchT * Mathf.PI * 2f)) * 4f;
                        token.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(catchT * Mathf.PI * 2f) * 4f));
                        token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                        token.Root.style.top = deckSpot.y - hop;
                        if (token.StatusIcon != null)
                        {
                            token.StatusIcon.text = "⭐";
                            token.StatusIcon.style.top = -22f;
                        }

                        // Destello/partícula flotante de comida ganada
                        if (token.FishingCatchFloat != null)
                        {
                            token.FishingCatchFloat.style.display = DisplayStyle.Flex;
                            token.FishingCatchFloat.text = "+1 🍖";
                            token.FishingCatchFloat.style.top = Mathf.Lerp(-24f, -48f, catchT);
                            token.FishingCatchFloat.style.opacity = Mathf.Clamp01(1f - (catchT - 0.5f) * 2f);
                        }

                        RenderHeldBeast(token, routine.beastSprite, now, isDeckViewDetailed);
                    }
                    break;
                }

                case CookFishingPhase.ReturnToKitchen:
                {
                    token.HideFishingKit();
                    float t = Mathf.Clamp01(routine.timer / routine.phaseDuration);
                    float smoothT = Mathf.SmoothStep(0f, 1f, t);
                    Vector2 curPos = Vector2.Lerp(routine.startPos, routine.targetPos, smoothT);
                    float walkBob = Mathf.Sin(t * Mathf.PI * 8f) * 2.8f;
                    float walkTilt = Mathf.Sin(t * Mathf.PI * 8f) * 3.5f * routine.facing;

                    token.CurrentLeft = curPos.x;
                    token.CurrentTop = curPos.y;
                    token.FacingDirection = routine.facing;
                    token.Root.style.left = curPos.x;
                    token.Root.style.top = curPos.y + walkBob;
                    token.Character.style.scale = new Scale(new Vector2(routine.facing, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(walkTilt));
                    if (token.StatusIcon != null)
                    {
                        token.StatusIcon.text = "🍗";
                        token.StatusIcon.style.top = -18f;
                    }

                    RenderCarriedBeast(curPos, routine.facing, routine.beastSprite);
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

            // Limpieza inmediata si algún tripulante ya no está asignado a la cocina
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
            CookRoutineData activePrepRoutine = null;

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewTokenUI token = crewTokens[i];
                if (token.Crew == null || token.Crew.AssignedRoom == null || !token.Crew.AssignedRoom.IsBuilt)
                {
                    token.HideFishingKit();
                    continue;
                }

                if (token.Crew.AssignedRoom.Type != RoomType.Kitchen)
                {
                    token.HideFishingKit();
                    continue;
                }

                int workerIndex = token.Crew.AssignedRoom.Workers.IndexOf(token.Crew);
                if (workerIndex < 0) workerIndex = 0;

                CookRoutineData routine = GetOrCreateCookRoutine(token.Crew, workerIndex);

                // Si el jugador arrastra la ficha, abortar pesca limpiamente sin dejar huérfanos
                if (token.Pressed)
                {
                    ResetCookFishingRoutine(token.Crew);
                    continue;
                }

                routine.timer += dt;
                Vector2 deckSpot = GetCookDeckFishingSpot(workerIndex, smoothElevation, deckElevationShift);
                Vector2 kitchenSpot = GetKitchenStationSpot(token.Crew);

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
                            routine.phase = CookFishingPhase.CastLine;
                            routine.timer = 0f;
                            routine.phaseDuration = 2.0f;
                        }
                        break;

                    case CookFishingPhase.CastLine:
                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.FishingIdle;
                            routine.timer = 0f;
                            routine.phaseDuration = UnityEngine.Random.Range(5.5f, 8f);
                            routine.biteTime = routine.phaseDuration - 2.5f;
                            routine.beastSprite = database != null ? database.GetRandomFlyingBeastSprite() : null;
                        }
                        break;

                    case CookFishingPhase.FishingIdle:
                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.BiteReaction;
                            routine.timer = 0f;
                            routine.phaseDuration = 2.8f;
                        }
                        break;

                    case CookFishingPhase.BiteReaction:
                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.ReturnToKitchen;
                            routine.timer = 0f;
                            routine.phaseDuration = 3.0f;
                            routine.startPos = deckSpot;
                            routine.targetPos = kitchenSpot;
                            routine.facing = -1f;
                            token.HideFishingKit();
                        }
                        break;

                    case CookFishingPhase.ReturnToKitchen:
                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.CookingCatch;
                            routine.timer = 0f;
                            routine.phaseDuration = 7.0f;
                            if (fishingBeastElement != null) fishingBeastElement.style.display = DisplayStyle.None;
                        }
                        break;

                    case CookFishingPhase.CookingCatch:
                        token.HideFishingKit();
                        activePrepRoutine = routine;
                        if (routine.timer >= routine.phaseDuration)
                        {
                            routine.phase = CookFishingPhase.CookingInKitchen;
                            routine.timer = 0f;
                            routine.phaseDuration = UnityEngine.Random.Range(16f, 25f);
                            routine.beastSprite = null;
                            if (kitchenPrepBeastElement != null) kitchenPrepBeastElement.style.display = DisplayStyle.None;
                        }
                        break;
                }
            }

            RenderKitchenPrepVisuals(activePrepRoutine, now);
        }

        /// <summary>
        /// Renderiza la caña, el sedal y el anzuelo en coordenadas locales del token.
        /// </summary>
        private void RenderFishingKitOnToken(CrewTokenUI token, float rodAngle, float lineExtendT, float struggleStrength, float now, bool isDeckView, out Vector2 hookShipPos)
        {
            token.FishingContainer.style.display = DisplayStyle.Flex;
            token.FishingRod.style.display = DisplayStyle.Flex;

            Sprite rodSprite = database != null ? database.fishingRodSprite : null;
            if (rodSprite != null)
            {
                token.FishingRod.style.backgroundImage = new StyleBackground(rodSprite);
                token.FishingRod.style.backgroundColor = Color.clear;
            }
            else
            {
                token.FishingRod.style.backgroundColor = new Color(0.55f, 0.35f, 0.18f);
            }

            float handX = 42f;
            float handY = 46f;
            float rodLen = isDeckView ? 46f : 38f;

            token.FishingRod.style.left = handX;
            token.FishingRod.style.top = handY;
            token.FishingRod.style.width = rodLen;
            token.FishingRod.style.height = 4f;
            token.FishingRod.style.transformOrigin = new TransformOrigin(Length.Percent(0), Length.Percent(50));
            token.FishingRod.style.rotate = new Rotate(Angle.Degrees(rodAngle));

            float rad = rodAngle * Mathf.Deg2Rad;
            Vector2 rodTipLocal = new Vector2(handX + Mathf.Cos(rad) * rodLen, handY + Mathf.Sin(rad) * rodLen);

            if (lineExtendT > 0.02f)
            {
                token.FishingLine.style.display = DisplayStyle.Flex;
                token.FishingHook.style.display = DisplayStyle.Flex;
                Sprite baitSprite = database != null ? database.FishingBait : null;
                if (baitSprite != null)
                {
                    token.FishingHook.style.backgroundImage = new StyleBackground(baitSprite);
                    token.FishingHook.style.backgroundColor = Color.clear;
                    token.FishingHook.style.borderTopColor = Color.clear;
                    token.FishingHook.style.borderRightColor = Color.clear;
                    token.FishingHook.style.borderBottomColor = Color.clear;
                    token.FishingHook.style.borderLeftColor = Color.clear;
                }
                else
                {
                    token.FishingHook.style.backgroundImage = StyleKeyword.None;
                    token.FishingHook.style.backgroundColor = new Color(0.96f, 0.69f, 0.18f);
                    token.FishingHook.style.borderTopColor = Color.white;
                    token.FishingHook.style.borderRightColor = Color.white;
                    token.FishingHook.style.borderBottomColor = Color.white;
                    token.FishingHook.style.borderLeftColor = Color.white;
                }

                float fullDropY = isDeckView ? 82f : 66f;
                float currentDropY = fullDropY * lineExtendT;
                float windSway = Mathf.Sin(now * 3.4f) * (isDeckView ? 14f : 7f) * lineExtendT;
                if (struggleStrength > 0.01f)
                {
                    windSway += Mathf.Sin(now * 26f) * 5f;
                }

                Vector2 hookLocal = new Vector2(rodTipLocal.x + 28f * lineExtendT + windSway, rodTipLocal.y + currentDropY);
                hookShipPos = new Vector2(token.CurrentLeft + hookLocal.x, token.CurrentTop + hookLocal.y);

                if (isDeckView && token.FishingLineSub != null)
                {
                    Vector2 midPoint = (rodTipLocal + hookLocal) * 0.5f + new Vector2(8f, 12f + Mathf.Sin(now * 4f) * 3f);
                    DrawLocalLineSegment(token.FishingLine, rodTipLocal, midPoint);
                    token.FishingLineSub.style.display = DisplayStyle.Flex;
                    DrawLocalLineSegment(token.FishingLineSub, midPoint, hookLocal);
                }
                else
                {
                    DrawLocalLineSegment(token.FishingLine, rodTipLocal, hookLocal);
                    if (token.FishingLineSub != null) token.FishingLineSub.style.display = DisplayStyle.None;
                }

                token.FishingHook.style.left = hookLocal.x - 3f;
                token.FishingHook.style.top = hookLocal.y - 3f;
            }
            else
            {
                token.FishingLine.style.display = DisplayStyle.None;
                if (token.FishingLineSub != null) token.FishingLineSub.style.display = DisplayStyle.None;
                token.FishingHook.style.display = DisplayStyle.None;
                hookShipPos = new Vector2(token.CurrentLeft + rodTipLocal.x, token.CurrentTop + rodTipLocal.y);
            }
        }

        private static void DrawLocalLineSegment(VisualElement element, Vector2 p1, Vector2 p2)
        {
            Vector2 delta = p2 - p1;
            float length = delta.magnitude;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;

            element.style.left = p1.x;
            element.style.top = p1.y;
            element.style.width = length;
            element.style.height = 2f;
            element.style.transformOrigin = new TransformOrigin(Length.Percent(0), Length.Percent(50));
            element.style.rotate = new Rotate(Angle.Degrees(angle));
        }

        private void RenderFlyingBeastApproach(Vector2 hookShipPos, Sprite beastSprite, float progress, float now, bool isDeckView)
        {
            if (fishingBeastElement == null) return;
            fishingBeastElement.style.display = DisplayStyle.Flex;
            fishingBeastElement.sprite = beastSprite != null ? beastSprite : (database != null ? database.GetRandomFlyingBeastSprite() : null);

            float beastSize = isDeckView ? 62f : 50f;
            fishingBeastElement.style.width = beastSize;
            fishingBeastElement.style.height = beastSize;

            Vector2 startSky = new Vector2(1380f, hookShipPos.y - 90f);
            Vector2 cur = Vector2.Lerp(startSky, hookShipPos, Mathf.SmoothStep(0f, 1f, progress));
            float wave = Mathf.Sin(progress * Mathf.PI * 3f) * 16f;

            fishingBeastElement.style.left = cur.x - beastSize * 0.5f;
            fishingBeastElement.style.top = cur.y + wave - beastSize * 0.5f;

            float wingFlap = Mathf.Sin(now * 18f) * 0.35f;
            fishingBeastElement.style.scale = new Scale(new Vector2(-1f, 1f + wingFlap));
            fishingBeastElement.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(now * 8f) * 12f));
        }

        private void RenderHookedBeast(Vector2 hookShipPos, Sprite beastSprite, float now, bool isDeckView)
        {
            if (fishingBeastElement == null) return;
            fishingBeastElement.style.display = DisplayStyle.Flex;
            fishingBeastElement.sprite = beastSprite != null ? beastSprite : (database != null ? database.GetRandomFlyingBeastSprite() : null);

            float beastSize = isDeckView ? 62f : 50f;
            fishingBeastElement.style.width = beastSize;
            fishingBeastElement.style.height = beastSize;
            fishingBeastElement.style.left = hookShipPos.x - beastSize * 0.5f;
            fishingBeastElement.style.top = hookShipPos.y - beastSize * 0.5f;

            float thrash = Mathf.Sin(now * 32f);
            fishingBeastElement.style.scale = new Scale(new Vector2(-1f, 1f + thrash * 0.45f));
            fishingBeastElement.style.rotate = new Rotate(Angle.Degrees(thrash * 26f));

            if (isDeckView)
            {
                for (int p = 0; p < fishingPuffElements.Count; p++)
                {
                    VisualElement puff = fishingPuffElements[p];
                    puff.style.display = DisplayStyle.Flex;
                    float poffX = Mathf.Sin(now * 14f + p * 1.5f) * 20f;
                    float poffY = Mathf.Cos(now * 14f + p * 1.5f) * 16f;
                    puff.style.left = hookShipPos.x + poffX;
                    puff.style.top = hookShipPos.y + poffY;
                }
            }
        }

        private void RenderHeldBeast(CrewTokenUI token, Sprite beastSprite, float now, bool isDeckView)
        {
            if (fishingBeastElement == null) return;
            fishingBeastElement.style.display = DisplayStyle.Flex;
            fishingBeastElement.sprite = beastSprite != null ? beastSprite : (database != null ? database.GetRandomFlyingBeastSprite() : null);

            float beastSize = isDeckView ? 58f : 46f;
            fishingBeastElement.style.width = beastSize;
            fishingBeastElement.style.height = beastSize;
            fishingBeastElement.style.left = token.CurrentLeft + 16f;
            fishingBeastElement.style.top = token.CurrentTop - 24f + Mathf.Sin(now * 7f) * 3f;
            fishingBeastElement.style.scale = new Scale(new Vector2(1.05f, 1.05f));
            fishingBeastElement.style.rotate = new Rotate(Angle.Degrees(15f));

            for (int p = 0; p < fishingPuffElements.Count; p++)
                fishingPuffElements[p].style.display = DisplayStyle.None;
        }

        private void RenderCarriedBeast(Vector2 curPos, float facing, Sprite beastSprite)
        {
            if (fishingBeastElement == null) return;
            fishingBeastElement.style.display = DisplayStyle.Flex;
            fishingBeastElement.sprite = beastSprite != null ? beastSprite : (database != null ? database.GetRandomFlyingBeastSprite() : null);

            float beastSize = 44f;
            fishingBeastElement.style.width = beastSize;
            fishingBeastElement.style.height = beastSize;
            float carrySide = (facing > 0) ? 28f : -10f;
            fishingBeastElement.style.left = curPos.x + carrySide;
            fishingBeastElement.style.top = curPos.y + 32f;
            fishingBeastElement.style.scale = new Scale(new Vector2(0.72f * facing, 0.72f));
            fishingBeastElement.style.rotate = new Rotate(Angle.Degrees(25f * facing));

            for (int p = 0; p < fishingPuffElements.Count; p++)
                fishingPuffElements[p].style.display = DisplayStyle.None;
        }

        private void RenderKitchenPrepVisuals(CookRoutineData prepRoutine, float now)
        {
            if (kitchenPrepBeastElement == null) return;

            if (prepRoutine != null && prepRoutine.phase == CookFishingPhase.CookingCatch && controller != null && controller.State != null)
            {
                RoomState kitchen = controller.State.BuiltRooms(RoomType.Kitchen).FirstOrDefault();
                if (kitchen != null)
                {
                    Vector2 kitchenCenter = CanvasToShipUi(GetSlotCanvasPosition(kitchen.SlotIndex));
                    kitchenPrepBeastElement.style.display = DisplayStyle.Flex;
                    kitchenPrepBeastElement.sprite = prepRoutine.beastSprite != null ? prepRoutine.beastSprite : (database != null ? database.GetRandomFlyingBeastSprite() : null);
                    kitchenPrepBeastElement.style.width = 44f;
                    kitchenPrepBeastElement.style.height = 44f;
                    kitchenPrepBeastElement.style.left = kitchenCenter.x - 14f;
                    kitchenPrepBeastElement.style.top = kitchenCenter.y + 24f;
                    kitchenPrepBeastElement.style.rotate = new Rotate(Angle.Degrees(-12f + Mathf.Sin(now * 8f) * 4f));
                    kitchenPrepBeastElement.style.scale = new Scale(new Vector2(0.85f, 0.85f));
                    return;
                }
            }

            kitchenPrepBeastElement.style.display = DisplayStyle.None;
        }
    }
}
