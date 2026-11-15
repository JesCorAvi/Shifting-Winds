using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private float simulatedTokenTime = 0f;

        private void UpdateCrewTokens(GameState state)
        {
            int crewCount = Mathf.Min(state.Crew.Count, crewTokens.Count);
            Vector2 tokenSize = TokenSize;
            Vector2[] centers = new Vector2[crewTokens.Count];
            float centerX = 0f;

            for (int i = 0; i < crewTokens.Count; i++)
            {
                centers[i] = CanvasToShipUi(GetDeckCanvasPosition(i));
                if (i < crewCount)
                    centerX += centers[i].x;
            }

            if (crewCount > 0)
                centerX /= crewCount;

            float shipCenterX = ShipSize.x * 0.5f;
            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewMember crew = i < state.Crew.Count ? state.Crew[i] : null;
                CrewTokenUI token = crewTokens[i];
                float left = centers[i].x - centerX + shipCenterX - tokenSize.x * 0.5f;
                float top = centers[i].y - tokenSize.y * 0.5f;
                token.DeckLeft = left;
                token.DeckTop = top;

                if (!token.MotionInitialized)
                {
                    token.MotionInitialized = true;
                    token.CurrentLeft = left;
                    token.CurrentTop = top;
                    token.TargetLeft = left;
                    token.TargetTop = top;
                    token.NextWanderTime = Time.time + UnityEngine.Random.Range(0.4f, 2f) + i * 0.25f;
                    token.Root.style.left = left;
                    token.Root.style.top = top;
                }

                token.SetCrew(crew, crew != null && crew == controller.SelectedCrew);
            }
        }

        private void AnimateTokens(float dt)
        {
            if (!initialized || controller == null || controller.State == null
                || controller.State.IsGameOver || controller.HasPendingEvent)
            {
                return;
            }

            if (dt > 0f)
                simulatedTokenTime += dt;

            float now = isMainMenuActive ? Time.time : simulatedTokenTime;
            Vector2 tokenSize = TokenSize;
            float shipCenter = ShipSize.x * 0.5f;
            float deckY = CanvasToShipUi(GetDeckCanvasPosition(0)).y;
            float smoothElevation = cameraElevation * cameraElevation * (3f - 2f * cameraElevation);
            float deckElevationShift = Mathf.Lerp(0f, 48f, smoothElevation);

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewTokenUI token = crewTokens[i];
                if (token.Crew == null || (token.Crew.IsOnExpedition && !IsRopeAnimationActive(token.Crew)))
                {
                    token.Root.style.display = DisplayStyle.None;
                    continue;
                }

                if (IsRopeAnimationActive(token.Crew))
                {
                    // La posición y animación del tripulante en la cuerda la gestiona ExpeditionRopes
                    continue;
                }

                token.Root.style.display = DisplayStyle.Flex;

                if (token.Pressed)
                {
                    token.Root.style.opacity = 1f;
                    if (token.StatusIcon != null) token.StatusIcon.text = "";
                    token.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(now * 9f) * 8f));
                    token.Character.style.scale = new Scale(new Vector2(1.12f, 1.12f));
                    token.HideFishingKit();
                    ResetCookFishingRoutine(token.Crew);
                    continue;
                }

                Vector2 target;
                RoomState activeRoom = token.Crew.AssignedRoom ?? token.Crew.TargetRoom;
                bool isAssigned = !token.Crew.IsOnExpedition && activeRoom != null && activeRoom.IsBuilt;
                bool isExteriorStation = isAssigned && (activeRoom.Type == RoomType.ExteriorHelm 
                                                    || activeRoom.Type == RoomType.Mast 
                                                    || activeRoom.Type == RoomType.CrowNest);

                // Si el cocinero está en una fase activa de pesca (desplazándose o pescando en cubierta),
                // la máquina de estados de pesca gestiona de forma exclusiva su posición suave, rotación y kit,
                // evitando conflictos con el bucle estándar de salas y evitando teletransportes al hacer Refresh.
                if (!isMainMenuActive && isAssigned && token.Crew.AssignedRoom != null && token.Crew.AssignedRoom.Type == RoomType.Kitchen && IsCookInActiveFishingRoutine(token.Crew))
                {
                    UpdateActiveCookFishingToken(token, now, smoothElevation, deckElevationShift);
                    continue;
                }

                if (isMainMenuActive)
                {
                    token.Root.style.opacity = 1f;
                    Vector2 current = new Vector2(token.CurrentLeft, token.CurrentTop);
                    Vector2 wanderTarget = new Vector2(token.TargetLeft, token.TargetTop);

                    if (now >= token.NextWanderTime || Vector2.Distance(current, wanderTarget) < 4f)
                    {
                        // Repartir a la tripulación por la amplia cubierta superior en ángulo 45º
                        // 0: Timón exterior (372, 226 + 48)
                        // 1: Cubierta media con profundidad (590, 226 + 48 +- 18)
                        // 2: Mástil con profundidad (830, 226 + 48 +- 14)
                        // 3: Proa hacia el viento (980, 226 + 48)
                        // 4: Vigía alto en cofa (848, 52 + 22)
                        int spot = (i + UnityEngine.Random.Range(0, 4)) % 5;
                        switch (spot)
                        {
                            case 0:
                                token.TargetLeft = 372f + UnityEngine.Random.Range(-15f, 15f);
                                token.TargetTop = 226f;
                                break;
                            case 1:
                                token.TargetLeft = 590f + UnityEngine.Random.Range(-35f, 35f);
                                token.TargetTop = 226f + (i % 2 == 0 ? -18f : 18f);
                                break;
                            case 2:
                                token.TargetLeft = 830f + UnityEngine.Random.Range(-20f, 20f);
                                token.TargetTop = 226f + (i % 2 == 0 ? -14f : 14f);
                                break;
                            case 3:
                                token.TargetLeft = 980f + UnityEngine.Random.Range(-15f, 15f);
                                token.TargetTop = 226f;
                                break;
                            case 4:
                                if (i == 2)
                                {
                                    token.TargetLeft = 848f;
                                    token.TargetTop = 52f;
                                }
                                else
                                {
                                    token.TargetLeft = 700f + UnityEngine.Random.Range(-25f, 25f);
                                    token.TargetTop = 226f + (i % 2 == 0 ? -16f : 16f);
                                }
                                break;
                        }
                        token.NextWanderTime = now + UnityEngine.Random.Range(4f, 8f);
                    }
                    float spotShift = (token.TargetTop <= 60f) ? (deckElevationShift * 0.45f) : deckElevationShift;
                    target = new Vector2(token.TargetLeft, token.TargetTop + spotShift);
                }
                else
                {
                    // En modo navegación exterior, los tripulantes dentro de las salas quedan ocultos tras el casco,
                    // pero los que están en cubierta o estaciones exteriores permanecen siempre visibles.
                    if (isAssigned && !isExteriorStation)
                    {
                        token.Root.style.opacity = Mathf.Clamp01(1f - exteriorHullOpacity);
                    }
                    else
                    {
                        token.Root.style.opacity = 1f;
                    }

                    if (isAssigned && activeRoom != null)
                    {
                        RoomState room = activeRoom;
                        int workerIndex = room.Workers.IndexOf(token.Crew);
                        if (workerIndex < 0)
                            workerIndex = 0;

                        if (room.Type == RoomType.ExteriorHelm)
                        {
                            // Puesto 0: Timón en cubierta (centrado en el eje de la amplia cubierta 45º)
                            target = new Vector2(372f, 226f + deckElevationShift + 2f);
                        }
                        else if (room.Type == RoomType.Mast)
                        {
                            // Puesto 1: Mástil en cubierta (distribución 2.5D con profundidad alrededor del mástil)
                            float mastX = (workerIndex == 0 ? 836f : 872f);
                            float mastY = (workerIndex == 0 ? 226f + deckElevationShift - 12f : 226f + deckElevationShift + 16f);
                            target = new Vector2(mastX, mastY);
                        }
                        else if (room.Type == RoomType.CrowNest)
                        {
                            // Puesto 2: Vigía en la cofia alta del mástil
                            target = new Vector2(848f, 52f + deckElevationShift * 0.45f);
                        }
                        else
                        {
                            Vector2 roomCenter = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
                            float offsetX = (workerIndex - (room.Workers.Count - 1) * 0.5f) * 26f;
                            float centerX = roomCenter.x + offsetX;
                            float targetY = roomCenter.y + RoomSize.y * 0.5f - tokenSize.y - 4f;
                            target = new Vector2(centerX - tokenSize.x * 0.5f, targetY);
                        }
                    }
                    else
                    {
                        Vector2 current = new Vector2(token.CurrentLeft, token.CurrentTop);
                        Vector2 wanderTarget = new Vector2(token.TargetLeft, token.TargetTop);
                        float deckFloorY = 320f;
                        if (now >= token.NextWanderTime || Vector2.Distance(current, wanderTarget) < 4f)
                        {
                            token.TargetLeft = UnityEngine.Random.Range(410f, 1020f) - tokenSize.x * 0.5f;
                            // Variación en profundidad Y para aprovechar la amplia cubierta de 45º (+-24px)
                            float depthSpread = ((i % 3) - 1) * 20f + UnityEngine.Random.Range(-8f, 8f);
                            token.TargetTop = 226f + depthSpread;
                            token.NextWanderTime = now + UnityEngine.Random.Range(3f, 6.5f);
                        }

                        // Interpolación fluida entre la cota plana interior (deckFloorY) y la cubierta ancha 45º
                        float baseStandingY = Mathf.Lerp(deckFloorY - tokenSize.y, token.TargetTop + deckElevationShift, smoothElevation);
                        target = new Vector2(token.TargetLeft, baseStandingY);
                    }
                }

                Vector2 from = new Vector2(token.CurrentLeft, token.CurrentTop);
                float hSpeed = 110f;
                float vSpeed = (isExteriorStation || !isAssigned || isMainMenuActive) ? Mathf.Max(110f, Mathf.Abs(target.y - from.y) * 14f) : 110f;
                Vector2 next = new Vector2(
                    Vector2.MoveTowards(new Vector2(from.x, 0), new Vector2(target.x, 0), hSpeed * dt).x,
                    Vector2.MoveTowards(new Vector2(0, from.y), new Vector2(0, target.y), vSpeed * dt).y
                );
                bool moving = (next - from).sqrMagnitude > 0.0001f;
                token.CurrentLeft = next.x;
                token.CurrentTop = next.y;

                if (moving)
                {
                    float diffX = next.x - from.x;
                    if (Mathf.Abs(diffX) > 0.01f)
                        token.FacingDirection = Mathf.Sign(diffX);

                    if (token.StatusIcon != null) token.StatusIcon.text = "";
                    float walkBob = Mathf.Sin(now * 12f) * 2.8f;
                    float walkTilt = Mathf.Sin(now * 12f) * 3.5f * token.FacingDirection;

                    token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                    token.Character.style.rotate = new Rotate(Angle.Degrees(walkTilt));
                    token.Root.style.left = token.CurrentLeft;
                    token.Root.style.top = token.CurrentTop + walkBob;
                }
                else
                {
                    // En pantalla de inicio, la tripulación respira y contempla el horizonte sobre la cubierta
                    if (isMainMenuActive)
                    {
                        float breathe = Mathf.Sin(now * 3f + i * 1.6f) * 1.2f;
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop + breathe;
                        token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                        token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                        if (token.StatusIcon != null) token.StatusIcon.text = "";
                    }
                    else if (token.Crew.ActivityState == CrewActivityState.Sleeping || (isAssigned && activeRoom.Type == RoomType.Beds))
                    {
                        if (token.StatusIcon != null)
                        {
                            token.StatusIcon.text = "💤";
                            token.StatusIcon.style.top = -18f + Mathf.Sin(now * 2.2f + i) * 3f;
                        }
                        float breath = Mathf.Sin(now * 1.5f + i) * 1.2f;
                        token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                        token.Character.style.rotate = new Rotate(Angle.Degrees(-82f));
                        token.Root.style.left = token.CurrentLeft + 8f;
                        token.Root.style.top = token.CurrentTop + 18f + breath;
                    }
                    else if (token.Crew.ActivityState == CrewActivityState.Eating)
                    {
                        if (token.StatusIcon != null)
                        {
                            token.StatusIcon.text = "🍲";
                            token.StatusIcon.style.top = -18f;
                        }
                        float munchHop = Mathf.Abs(Mathf.Sin(now * 6f + i)) * 2f;
                        token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                        token.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(now * 6f + i) * 3f));
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop - munchHop;
                    }
                    else if (isAssigned && activeRoom != null)
                    {
                        RoomType type = activeRoom.Definition.type;
                        switch (type)
                        {
                            case RoomType.Beds:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "💤";
                                    token.StatusIcon.style.top = -18f + Mathf.Sin(now * 2.2f + i) * 3f;
                                }
                                float breath = Mathf.Sin(now * 1.5f + i) * 1.2f;
                                token.Character.style.scale = new Scale(new Vector2(1f, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(-82f));
                                token.Root.style.left = token.CurrentLeft + 8f;
                                token.Root.style.top = token.CurrentTop + 18f + breath;
                                break;

                            case RoomType.Kitchen:
                                token.HideFishingKit();
                                int cookIdx = (token.Crew.AssignedRoom != null) ? token.Crew.AssignedRoom.Workers.IndexOf(token.Crew) : 0;
                                CookRoutineData cookData = GetOrCreateCookRoutine(token.Crew, Mathf.Max(0, cookIdx));
                                if (cookData != null && cookData.phase == CookFishingPhase.CookingCatch)
                                {
                                    float prepHop = Mathf.Abs(Mathf.Sin(now * 9f + i)) * 3.4f;
                                    float prepTilt = Mathf.Sin(now * 9f + i) * 4f;
                                    if (token.StatusIcon != null)
                                    {
                                        token.StatusIcon.text = "🔥";
                                        token.StatusIcon.style.top = -18f - prepHop;
                                    }
                                    token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                    token.Character.style.rotate = new Rotate(Angle.Degrees(prepTilt));
                                    token.Root.style.left = token.CurrentLeft;
                                    token.Root.style.top = token.CurrentTop - prepHop;
                                }
                                else
                                {
                                    float chopHop = Mathf.Abs(Mathf.Sin(now * 7f + i)) * 2.8f;
                                    float chopTilt = Mathf.Sin(now * 7f + i) * 3f;
                                    if (token.StatusIcon != null)
                                    {
                                        token.StatusIcon.text = "";
                                        token.StatusIcon.style.top = -16f - chopHop;
                                    }
                                    token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                    token.Character.style.rotate = new Rotate(Angle.Degrees(chopTilt));
                                    token.Root.style.left = token.CurrentLeft;
                                    token.Root.style.top = token.CurrentTop - chopHop;
                                }
                                break;

                            case RoomType.Workshop:
                                float cycle = (now * 2.2f + i * 0.4f) % 1f;
                                float strikeBob = cycle < 0.7f ? -cycle * 3f : (cycle - 0.7f) * 8f;
                                float strikeTilt = cycle < 0.7f ? -cycle * 4.5f : (cycle - 0.7f) * 6f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f + (cycle >= 0.7f ? 2f : 0f);
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(strikeTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + strikeBob;
                                break;

                            case RoomType.Recreation:
                                float recHop = Mathf.Max(0f, Mathf.Sin(now * 3f + i)) * 2.5f;
                                float recTilt = Mathf.Sin(now * 2.5f + i) * 3.5f;
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f - recHop;
                                }
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(recTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop - recHop;
                                break;

                            case RoomType.ExteriorHelm:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f;
                                }
                                float extHelmSway = Mathf.Sin(now * 1.8f) * 4f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(extHelmSway));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Sin(now * 1.8f) * 1.2f;
                                break;

                            case RoomType.Mast:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f;
                                }
                                float pullCycle = Mathf.Sin(now * 3.4f + i * 1.6f);
                                float pullHop = Mathf.Abs(pullCycle) * 3f;
                                float pullTilt = pullCycle * 6f;
                                float mastFacing = (i % 2 == 0) ? 1f : -1f;
                                token.Character.style.scale = new Scale(new Vector2(mastFacing, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(pullTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + pullHop;
                                break;

                            case RoomType.CrowNest:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.top = -16f;
                                }
                                float scanCycle = Mathf.Sin(now * 1.1f);
                                float lookTilt = scanCycle * 3.5f;
                                float scanFacing = scanCycle >= 0f ? 1f : -1f;
                                token.Character.style.scale = new Scale(new Vector2(scanFacing, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(lookTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Cos(now * 1.1f) * 1.2f;
                                break;

                            case RoomType.Library:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "📖";
                                    token.StatusIcon.style.top = -18f;
                                }
                                float readBob = Mathf.Sin(now * 1.6f + i * 1.1f) * 1.2f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(2.5f));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + readBob;
                                break;

                            case RoomType.Gym:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "🏋️";
                                    token.StatusIcon.style.top = -18f;
                                }
                                float gymCycle = Mathf.Sin(now * 3.6f + i * 1.8f);
                                float gymDip = Mathf.Abs(gymCycle) * 4.0f;
                                float gymTilt = Mathf.Sign(gymCycle) * 2.5f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(gymTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + gymDip;
                                break;

                            case RoomType.Cartographer:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "🗺️";
                                    token.StatusIcon.style.top = -18f;
                                }
                                float mapCycle = Mathf.Sin(now * 1.8f + i);
                                float mapTilt = mapCycle * 3.5f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(mapTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Cos(now * 1.8f) * 1.2f;
                                break;

                            case RoomType.Counselor:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "🕊️";
                                    token.StatusIcon.style.top = -18f;
                                }
                                float nodTilt = Mathf.Sin(now * 2.0f) * 2.0f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(nodTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Sin(now * 2.0f) * 1.0f;
                                break;

                            case RoomType.Brig:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "🔒";
                                    token.StatusIcon.style.top = -18f;
                                }
                                float cellSway = Mathf.Sin(now * 1.0f) * 1.5f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(cellSway));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + 2f;
                                break;

                            case RoomType.Storage:
                                if (token.StatusIcon != null)
                                {
                                    token.StatusIcon.text = "📦";
                                    token.StatusIcon.style.top = -18f;
                                }
                                float boxCycle = Mathf.Sin(now * 2.4f + i * 1.4f);
                                float boxHop = Mathf.Abs(boxCycle) * 2.2f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(boxCycle * 2.5f));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + boxHop;
                                break;

                            default:
                                if (token.StatusIcon != null) token.StatusIcon.text = "";
                                float idleB = Mathf.Sin(now * 2.2f + i * 1.3f) * 1.2f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + idleB;
                                break;
                        }
                    }
                    else
                    {
                        // En cubierta / paseando (idle)
                        if (token.StatusIcon != null) token.StatusIcon.text = "";
                        float idleB = Mathf.Sin(now * 2.2f + i * 1.3f) * 1.2f;
                        token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                        token.Character.style.rotate = new Rotate(Angle.Degrees(0f));
                        token.Root.style.left = token.CurrentLeft;
                        token.Root.style.top = token.CurrentTop + idleB;
                    }
                }
            }

            UpdateCookFishingRoutines(dt, smoothElevation, deckElevationShift);
        }

        private void OnTokenPointerDown(PointerDownEvent evt, CrewTokenUI token)
        {
            if (evt.button != 0 || token.Crew == null)
                return;

            token.HideFishingKit();
            ResetCookFishingRoutine(token.Crew);
            controller.SelectCrew(token.Crew);
            OpenCarnet(token.Crew);
            evt.StopPropagation();
        }

        private void OnTokenPointerMove(PointerMoveEvent evt, CrewTokenUI token)
        {
            // Drag and drop deshabilitado: La asignación es 100% autónoma por cola de prioridades
        }

        private void OnTokenPointerUp(PointerUpEvent evt, CrewTokenUI token)
        {
            if (evt.button != 0 || token.Crew == null)
                return;

            controller.SelectCrew(token.Crew);
            OpenCarnet(token.Crew);
            evt.StopPropagation();
        }

        private void OnTokenCaptureOut(PointerCaptureOutEvent evt, CrewTokenUI token)
        {
            token.Pressed = false;
            token.Moved = false;
            token.Root.pickingMode = PickingMode.Position;
            token.Root.RemoveFromClassList("dragging");
        }
    }
}
