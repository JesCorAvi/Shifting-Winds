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

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewMember crew = i < state.Crew.Count ? state.Crew[i] : null;
                CrewTokenUI token = crewTokens[i];
                Vector2 deckPos = CanvasToShipUi(GetDeckCanvasPosition(i));
                float left = deckPos.x - tokenSize.x * 0.5f;
                float top = deckPos.y - tokenSize.y;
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
                RoomState activeRoom = (token.Crew.TargetRoom != null && 
                    (token.Crew.ActivityState == CrewActivityState.WalkingToCabin ||
                     token.Crew.ActivityState == CrewActivityState.Sleeping ||
                     token.Crew.ActivityState == CrewActivityState.WalkingToKitchen ||
                     token.Crew.ActivityState == CrewActivityState.Eating ||
                     token.Crew.ActivityState == CrewActivityState.WalkingToBreakdown ||
                     token.Crew.ActivityState == CrewActivityState.RepairingBreakdown ||
                     token.Crew.ActivityState == CrewActivityState.WalkingToBrig ||
                     token.Crew.ActivityState == CrewActivityState.Imprisoned ||
                     token.Crew.ActivityState == CrewActivityState.WalkingToStation))
                    ? token.Crew.TargetRoom
                    : (token.Crew.AssignedRoom ?? token.Crew.TargetRoom);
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
                        // Repartir a la tripulación por la cubierta superior del velero
                        // 0: Timón exterior (popa/quarterdeck)
                        // 1: Proa hacia el viento
                        // 2: Cubierta central
                        // 3: Mástil principal
                        // 4: Vigía alto en mástil o cubierta de popa
                        int spot = (i + UnityEngine.Random.Range(0, 4)) % 5;
                        switch (spot)
                        {
                            case 0:
                                token.TargetLeft = 252f - tokenSize.x * 0.5f + UnityEngine.Random.Range(-10f, 10f);
                                token.TargetTop = 544f - tokenSize.y;
                                break;
                            case 1:
                                token.TargetLeft = 816f - tokenSize.x * 0.5f + UnityEngine.Random.Range(-20f, 20f);
                                token.TargetTop = 613f - tokenSize.y;
                                break;
                            case 2:
                                token.TargetLeft = 558f - tokenSize.x * 0.5f + UnityEngine.Random.Range(-25f, 25f);
                                token.TargetTop = 613f - tokenSize.y;
                                break;
                            case 3:
                                token.TargetLeft = 392f - tokenSize.x * 0.5f + UnityEngine.Random.Range(-15f, 15f);
                                token.TargetTop = 613f - tokenSize.y;
                                break;
                            case 4:
                                if (i == 2)
                                {
                                    token.TargetLeft = 392f - tokenSize.x * 0.5f;
                                    token.TargetTop = 120f - tokenSize.y;
                                }
                                else
                                {
                                    token.TargetLeft = 315f - tokenSize.x * 0.5f + UnityEngine.Random.Range(-20f, 20f);
                                    token.TargetTop = 613f - tokenSize.y;
                                }
                                break;
                        }
                        token.NextWanderTime = now + UnityEngine.Random.Range(4f, 8f);
                    }
                    float spotShift = (token.TargetTop <= 150f) ? (deckElevationShift * 0.45f) : deckElevationShift;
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
                        int totalInRoom = room.Workers.Count;
                        if (workerIndex < 0)
                        {
                            if (room.Type == RoomType.Beds && controller != null && controller.State != null && controller.State.Crew != null)
                            {
                                int sleeperCount = 0;
                                int mySleeperIndex = -1;
                                for (int c = 0; c < controller.State.Crew.Count; c++)
                                {
                                    CrewMember cm = controller.State.Crew[c];
                                    if (cm != null && cm.IsAlive &&
                                        ((cm.ActivityState == CrewActivityState.Sleeping || cm.ActivityState == CrewActivityState.WalkingToCabin) && cm.TargetRoom == room))
                                    {
                                        if (cm == token.Crew)
                                            mySleeperIndex = sleeperCount;
                                        sleeperCount++;
                                    }
                                }
                                workerIndex = mySleeperIndex >= 0 ? mySleeperIndex : 0;
                                totalInRoom = Mathf.Max(room.Capacity, sleeperCount);
                            }
                            else
                            {
                                workerIndex = 0;
                            }
                        }

                        if (room.Type == RoomType.ExteriorHelm)
                        {
                            // Puesto 0: Timón en popa (quarterdeck)
                            target = new Vector2(252f - tokenSize.x * 0.5f, 544f - tokenSize.y + deckElevationShift);
                        }
                        else if (room.Type == RoomType.Mast)
                        {
                            // Puesto 1: Mástil principal en cubierta
                            float mastX = (workerIndex == 0 ? 375f : 410f) - tokenSize.x * 0.5f;
                            float mastY = 613f - tokenSize.y + deckElevationShift;
                            target = new Vector2(mastX, mastY);
                        }
                        else if (room.Type == RoomType.CrowNest)
                        {
                            // Puesto 2: Vigía en lo alto del mástil principal
                            target = new Vector2(392f - tokenSize.x * 0.5f, 120f - tokenSize.y + deckElevationShift * 0.45f);
                        }
                        else
                        {
                            Vector2 roomCenter = CanvasToShipUi(GetSlotCanvasPosition(room.SlotIndex));
                            float offsetX = (workerIndex - (Mathf.Max(1, totalInRoom) - 1) * 0.5f) * 26f;
                            float centerX = roomCenter.x + offsetX;
                            float targetY = roomCenter.y + RoomSize.y * 0.5f - tokenSize.y - 4f;
                            target = new Vector2(centerX - tokenSize.x * 0.5f, targetY);
                        }
                    }
                    else
                    {
                        Vector2 current = new Vector2(token.CurrentLeft, token.CurrentTop);
                        Vector2 wanderTarget = new Vector2(token.TargetLeft, token.TargetTop);
                        float deckFloorY = 613f - tokenSize.y;
                        if (now >= token.NextWanderTime || Vector2.Distance(current, wanderTarget) < 4f)
                        {
                            token.TargetLeft = UnityEngine.Random.Range(340f, 800f) - tokenSize.x * 0.5f;
                            token.TargetTop = deckFloorY;
                            token.NextWanderTime = now + UnityEngine.Random.Range(4f, 8f);
                        }

                        // Los pies del tripulante tocan firmemente la cubierta tanto en reposo como con elevación suave
                        float baseStandingY = token.TargetTop + deckElevationShift;
                        target = new Vector2(token.TargetLeft, baseStandingY);
                    }
                }

                Vector2 from = new Vector2(token.CurrentLeft, token.CurrentTop);

                // Si el objetivo de navegación cambió significativamente, recalcular la ruta física por escaleras
                if (Vector2.Distance(target, token.LastNavTarget) > 5f)
                {
                    token.LastNavTarget = target;
                    BuildShipPath(from, target, token.Waypoints, deckElevationShift);
                    token.WaypointIndex = 0;
                }

                Vector2 currentWaypoint = target;
                if (token.Waypoints != null && token.Waypoints.Count > 0 && token.WaypointIndex < token.Waypoints.Count)
                {
                    currentWaypoint = token.Waypoints[token.WaypointIndex];
                    if (Vector2.Distance(from, currentWaypoint) < 3.5f)
                    {
                        token.WaypointIndex++;
                        if (token.WaypointIndex < token.Waypoints.Count)
                            currentWaypoint = token.Waypoints[token.WaypointIndex];
                    }
                }

                bool isVerticalLeg = Mathf.Abs(currentWaypoint.y - from.y) > Mathf.Abs(currentWaypoint.x - from.x) + 2f;
                float hSpeed = isVerticalLeg ? 45f : 110f;
                float vSpeed = isVerticalLeg ? 95f : 60f;

                Vector2 next = new Vector2(
                    Vector2.MoveTowards(new Vector2(from.x, 0), new Vector2(currentWaypoint.x, 0), hSpeed * dt).x,
                    Vector2.MoveTowards(new Vector2(0, from.y), new Vector2(0, currentWaypoint.y), vSpeed * dt).y
                );
                bool moving = (next - from).sqrMagnitude > 0.0001f;
                token.CurrentLeft = next.x;
                token.CurrentTop = next.y;

                if (moving)
                {
                    float diffX = currentWaypoint.x - from.x;
                    if (Mathf.Abs(diffX) > 0.01f)
                        token.FacingDirection = Mathf.Sign(diffX);

                    if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                    float walkBob = isVerticalLeg ? Mathf.Sin(now * 10f) * 2f : Mathf.Sin(now * 12f) * 2.8f;
                    float walkTilt = isVerticalLeg ? 0f : (Mathf.Sin(now * 12f) * 3.5f * token.FacingDirection);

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
                        if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                    }
                    else if (token.Crew.ActivityState == CrewActivityState.Sleeping || (isAssigned && activeRoom.Type == RoomType.Beds))
                    {
                        if (token.StatusIcon != null)
                        {
                            token.StatusIcon.text = "";
                            token.StatusIcon.style.backgroundImage = new StyleBackground(GameIconGenerator.SleepIcon);
                            token.StatusIcon.style.width = 16f;
                            token.StatusIcon.style.height = 16f;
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
                            token.StatusIcon.text = "";
                            token.StatusIcon.style.backgroundImage = new StyleBackground(GameIconGenerator.EatIcon);
                            token.StatusIcon.style.width = 16f;
                            token.StatusIcon.style.height = 16f;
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
                                    token.StatusIcon.text = "";
                                    token.StatusIcon.style.backgroundImage = new StyleBackground(GameIconGenerator.SleepIcon);
                                    token.StatusIcon.style.width = 16f;
                                    token.StatusIcon.style.height = 16f;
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
                                        token.StatusIcon.text = "";
                                        token.StatusIcon.style.backgroundImage = null;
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
                                if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                                float readBob = Mathf.Sin(now * 1.6f + i * 1.1f) * 1.2f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(2.5f));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + readBob;
                                break;

                            case RoomType.Gym:
                                if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                                float gymCycle = Mathf.Sin(now * 3.6f + i * 1.8f);
                                float gymDip = Mathf.Abs(gymCycle) * 4.0f;
                                float gymTilt = Mathf.Sign(gymCycle) * 2.5f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(gymTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + gymDip;
                                break;

                            case RoomType.Cartographer:
                                if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                                float mapCycle = Mathf.Sin(now * 1.8f + i);
                                float mapTilt = mapCycle * 3.5f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(mapTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Cos(now * 1.8f) * 1.2f;
                                break;

                            case RoomType.Counselor:
                                if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                                float nodTilt = Mathf.Sin(now * 2.0f) * 2.0f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(nodTilt));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + Mathf.Sin(now * 2.0f) * 1.0f;
                                break;

                            case RoomType.Brig:
                                if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                                float cellSway = Mathf.Sin(now * 1.0f) * 1.5f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(cellSway));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + 2f;
                                break;

                            case RoomType.Storage:
                                if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
                                float boxCycle = Mathf.Sin(now * 2.4f + i * 1.4f);
                                float boxHop = Mathf.Abs(boxCycle) * 2.2f;
                                token.Character.style.scale = new Scale(new Vector2(token.FacingDirection, 1f));
                                token.Character.style.rotate = new Rotate(Angle.Degrees(boxCycle * 2.5f));
                                token.Root.style.left = token.CurrentLeft;
                                token.Root.style.top = token.CurrentTop + boxHop;
                                break;

                            default:
                                if (token.StatusIcon != null) { token.StatusIcon.text = ""; token.StatusIcon.style.backgroundImage = null; }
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

        private enum ShipZone
        {
            Vigia,
            Quarterdeck,
            MainDeck,
            UpperFloor,
            LowerFloor
        }

        private static ShipZone ClassifyShipZone(Vector2 pos)
        {
            if (pos.y < 250f)
                return ShipZone.Vigia;
            if (pos.y < 515f && pos.x < 315f)
                return ShipZone.Quarterdeck;
            if (pos.y < 600f && pos.x >= 315f)
                return ShipZone.MainDeck;
            if (pos.y < 685f)
                return ShipZone.UpperFloor;
            return ShipZone.LowerFloor;
        }

        private static void BuildShipPath(Vector2 from, Vector2 to, System.Collections.Generic.List<Vector2> path, float deckElevationShift)
        {
            path.Clear();
            float stairsX = 535f; // centro del hueco vertical de escaleras entre salas (555 - 20)
            float deckY = 613f - 60f + deckElevationShift; // 553f + shift
            float upperY = 644f;
            float lowerY = 727f;

            float qdeckX = 275f;
            float mdeckQx = 330f;
            float qdeckY = 544f - 60f + deckElevationShift; // 484f + shift

            float mastX = 372f;
            float vigiaY = 120f - 60f + deckElevationShift * 0.45f;

            ShipZone fz = ClassifyShipZone(from);
            ShipZone tz = ClassifyShipZone(to);

            if (fz == tz)
            {
                path.Add(to);
                return;
            }

            Vector2 curr = from;

            // 1. Salir de zonas elevadas especiales si se inicia en ellas
            if (fz == ShipZone.Vigia)
            {
                curr = new Vector2(mastX, deckY);
                path.Add(curr);
                fz = ShipZone.MainDeck;
            }
            else if (fz == ShipZone.Quarterdeck)
            {
                path.Add(new Vector2(qdeckX, qdeckY));
                curr = new Vector2(mdeckQx, deckY);
                path.Add(curr);
                fz = ShipZone.MainDeck;
            }

            // 2. Transición vertical entre pisos por el hueco central de escaleras
            if (fz != tz)
            {
                if (fz == ShipZone.MainDeck)
                {
                    if (tz == ShipZone.UpperFloor || tz == ShipZone.LowerFloor)
                    {
                        path.Add(new Vector2(stairsX, deckY));
                        float targetStairsY = (tz == ShipZone.UpperFloor) ? upperY : lowerY;
                        path.Add(new Vector2(stairsX, targetStairsY));
                        curr = new Vector2(stairsX, targetStairsY);
                        fz = tz;
                    }
                }
                else if (fz == ShipZone.UpperFloor)
                {
                    if (tz == ShipZone.MainDeck || tz == ShipZone.Quarterdeck || tz == ShipZone.Vigia)
                    {
                        path.Add(new Vector2(stairsX, upperY));
                        path.Add(new Vector2(stairsX, deckY));
                        curr = new Vector2(stairsX, deckY);
                        fz = ShipZone.MainDeck;
                    }
                    else if (tz == ShipZone.LowerFloor)
                    {
                        path.Add(new Vector2(stairsX, upperY));
                        path.Add(new Vector2(stairsX, lowerY));
                        curr = new Vector2(stairsX, lowerY);
                        fz = ShipZone.LowerFloor;
                    }
                }
                else if (fz == ShipZone.LowerFloor)
                {
                    if (tz == ShipZone.MainDeck || tz == ShipZone.Quarterdeck || tz == ShipZone.Vigia)
                    {
                        path.Add(new Vector2(stairsX, lowerY));
                        path.Add(new Vector2(stairsX, deckY));
                        curr = new Vector2(stairsX, deckY);
                        fz = ShipZone.MainDeck;
                    }
                    else if (tz == ShipZone.UpperFloor)
                    {
                        path.Add(new Vector2(stairsX, lowerY));
                        path.Add(new Vector2(stairsX, upperY));
                        curr = new Vector2(stairsX, upperY);
                        fz = ShipZone.UpperFloor;
                    }
                }
            }

            // 3. Entrar a zonas especiales elevadas si el destino está en ellas
            if (tz == ShipZone.Quarterdeck)
            {
                if (Mathf.Abs(curr.y - deckY) > 20f)
                    path.Add(new Vector2(stairsX, deckY));
                path.Add(new Vector2(mdeckQx, deckY));
                path.Add(new Vector2(qdeckX, qdeckY));
            }
            else if (tz == ShipZone.Vigia)
            {
                if (Mathf.Abs(curr.y - deckY) > 20f)
                    path.Add(new Vector2(stairsX, deckY));
                path.Add(new Vector2(mastX, deckY));
                path.Add(new Vector2(mastX, vigiaY));
            }

            path.Add(to);
        }
    }
}
