using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        // Capas y elementos de Ambiente, Nubes y Viento
        private VisualElement cloudsContainer;
        private VisualElement foreWindContainer;
        private readonly List<CloudItem> cloudItems = new List<CloudItem>();
        private VisualElement shipPropeller;
        private float propellerAngle = 0f;
        private float currentShipFloatingTop = 80f;
        private float currentShipTilt = 0f;
        private float simulatedEnvTime = 0f;

        // Capas de Suelo en Vuelo Exterior y Sombra a Gran Altitud
        private VisualElement flightGroundLayer;
        private VisualElement flightGroundTrack;
        private VisualElement flightGroundTile0;
        private VisualElement flightGroundTile1;
        private VisualElement shipGroundShadow;
        private VisualElement lowCloudsContainer;
        private readonly List<CloudItem> lowCloudItems = new List<CloudItem>();
        private float flightGroundScrollX = 0f;

        #region Animaciones de Ambiente y Personajes

        private void InitCloudEnvironment()
        {
            if (cloudsContainer == null) return;
            cloudsContainer.Clear();
            if (foreWindContainer != null) foreWindContainer.Clear();
            cloudItems.Clear();

            int cloudCount = (database != null && database.maxActiveClouds > 0) ? database.maxActiveClouds : 14;

            // 1. Capa de Nubes Vivas del Cielo
            for (int i = 0; i < cloudCount; i++)
            {
                CloudCategory cat = null;
                Sprite sp = (database != null) ? database.GetRandomCloudSprite(out cat) : null;
                if (sp == null) continue;

                VisualElement el = new VisualElement();
                el.AddToClassList("cloud-element");
                el.pickingMode = PickingMode.Ignore;
                el.style.backgroundImage = new StyleBackground(sp);

                float scale = (cat != null) ? UnityEngine.Random.Range(cat.minScale, cat.maxScale) : 1f;
                float baseWidth = 950f;
                if (cat != null)
                {
                    if (cat.categoryId == "grande") baseWidth = 1250f;
                    else if (cat.categoryId == "mediana") baseWidth = 950f;
                    else if (cat.categoryId == "pequeña") baseWidth = 720f;
                    else if (cat.categoryId == "debil") baseWidth = 1450f;
                }

                float w = baseWidth * scale;
                float h = w / 2.083f; // aspect ratio 2083x1000
                el.style.width = w;
                el.style.height = h;

                float minOp = (cat != null) ? cat.minOpacity : 0.6f;
                float maxOp = (cat != null) ? cat.maxOpacity : 0.9f;
                float targetOp = UnityEngine.Random.Range(minOp, maxOp);
                el.style.opacity = targetOp;

                float startX = (ReferenceWidth / (float)cloudCount) * i + UnityEngine.Random.Range(-90f, 90f);
                float minY = (cat != null) ? cat.minAltitude : 50f;
                float maxY = (cat != null) ? cat.maxAltitude : 600f;
                float startY = UnityEngine.Random.Range(minY, maxY);

                float minSpd = (cat != null) ? cat.minSpeed : 30f;
                float maxSpd = (cat != null) ? cat.maxSpeed : 60f;
                float speed = UnityEngine.Random.Range(minSpd, maxSpd);
                float pMult = (cat != null) ? cat.parallaxMult : 0.25f;

                cloudsContainer.Add(el);
                cloudItems.Add(new CloudItem
                {
                    Element = el,
                    X = startX,
                    Y = startY,
                    Width = w,
                    Height = h,
                    BaseSpeed = speed,
                    WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                    WaveAmp = UnityEngine.Random.Range(3f, 10f),
                    ParallaxMult = pMult,
                    TargetOpacity = targetOp,
                    IsWindStreak = false,
                    IsForeground = (cat != null && cat.isForeground),
                    Category = cat
                });
            }

            // 2. Estelas de Viento en Primer Plano
            if (foreWindContainer != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    VisualElement el = new VisualElement();
                    el.AddToClassList("cloud-element");
                    el.pickingMode = PickingMode.Ignore;
                    Sprite sp = CloudSpriteGenerator.WindStreak;
                    el.style.backgroundImage = new StyleBackground(sp);
                    float w = sp.rect.width * UnityEngine.Random.Range(1.0f, 1.8f);
                    float h = sp.rect.height * UnityEngine.Random.Range(1.0f, 1.5f);
                    el.style.width = w;
                    el.style.height = h;
                    el.style.opacity = UnityEngine.Random.Range(0.45f, 0.70f);

                    float startX = (ReferenceWidth / 4f) * i + UnityEngine.Random.Range(-60f, 60f);
                    float startY = UnityEngine.Random.Range(120f, 680f);

                    foreWindContainer.Add(el);
                    cloudItems.Add(new CloudItem
                    {
                        Element = el,
                        X = startX,
                        Y = startY,
                        Width = w,
                        Height = h,
                        BaseSpeed = UnityEngine.Random.Range(140f, 220f),
                        WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                        WaveAmp = UnityEngine.Random.Range(2f, 5f),
                        ParallaxMult = 0.45f,
                        TargetOpacity = 0.65f,
                        IsWindStreak = true,
                        IsForeground = true
                    });
                }
            }

            // 3. Capa de Nubes Bajas en Profundidad (debajo del casco pero sobre el suelo en Exterior Flight Mode)
            if (lowCloudsContainer != null)
            {
                lowCloudsContainer.Clear();
                lowCloudItems.Clear();
                int lowCount = (database != null && database.maxActiveLowClouds > 0) ? database.maxActiveLowClouds : 6;

                for (int i = 0; i < lowCount; i++)
                {
                    CloudCategory cat = null;
                    Sprite sp = (database != null) ? database.GetRandomCloudSprite(out cat, lowLayerOnly: true) : null;
                    if (sp == null) continue;

                    VisualElement el = new VisualElement();
                    el.AddToClassList("cloud-element");
                    el.pickingMode = PickingMode.Ignore;
                    el.style.backgroundImage = new StyleBackground(sp);

                    float scale = (cat != null) ? UnityEngine.Random.Range(cat.minScale, cat.maxScale) : 1f;
                    float baseWidth = (cat != null && cat.categoryId == "debil") ? 1400f : 850f;
                    float w = baseWidth * scale;
                    float h = w / 2.083f;
                    el.style.width = w;
                    el.style.height = h;
                    el.style.opacity = 0f;

                    float startX = (ReferenceWidth / (float)lowCount) * i + UnityEngine.Random.Range(-80f, 80f);
                    float startY = UnityEngine.Random.Range(420f, 760f);

                    float minSpd = (cat != null) ? cat.minSpeed : 25f;
                    float maxSpd = (cat != null) ? cat.maxSpeed : 55f;

                    lowCloudsContainer.Add(el);
                    lowCloudItems.Add(new CloudItem
                    {
                        Element = el,
                        X = startX,
                        Y = startY,
                        Width = w,
                        Height = h,
                        BaseSpeed = UnityEngine.Random.Range(minSpd, maxSpd),
                        WavePhase = UnityEngine.Random.Range(0f, Mathf.PI * 2f),
                        WaveAmp = UnityEngine.Random.Range(3f, 8f),
                        ParallaxMult = 0.22f,
                        TargetOpacity = (cat != null) ? cat.maxOpacity : 0.65f,
                        IsWindStreak = false,
                        IsForeground = false,
                        Category = cat
                    });
                }
            }
        }

        private void AnimateEnvironment(float simDt, float unscaledDt)
        {
            if (shipElement == null || controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            bool isLanded = state.Map != null && state.Map.IsLanded && state.Map.Travel == null;
            bool isTraveling = state.Map != null && state.Map.Travel != null;

            float speedMult = isTraveling ? 2.6f : (isLanded ? 0.25f : 1.0f);

            if (simDt > 0f)
                simulatedEnvTime += simDt;

            float now = isMainMenuActive ? Time.time : simulatedEnvTime;

            // Suavizado dinámico del paneo de cámara (utiliza unscaledDt para responder al ratón aun en pausa)
            currentPanOffset = Vector2.Lerp(currentPanOffset, targetPanOffset, unscaledDt * 14f);

            // Actualizar nubes y corrientes de viento con efecto parallax al panear
            for (int i = 0; i < cloudItems.Count; i++)
            {
                CloudItem item = cloudItems[i];
                item.X -= item.BaseSpeed * speedMult * simDt;
                float wave = Mathf.Sin(now * 0.9f + item.WavePhase) * item.WaveAmp;

                if (isLanded && item.IsWindStreak)
                {
                    item.Element.style.opacity = Mathf.Lerp(item.Element.resolvedStyle.opacity, 0f, unscaledDt * 4f);
                }
                else
                {
                    float targetOp = item.TargetOpacity;
                    item.Element.style.opacity = Mathf.Lerp(item.Element.resolvedStyle.opacity, targetOp, unscaledDt * 4f);
                }

                if (item.X < -item.Width - 60f)
                {
                    item.X = ReferenceWidth + UnityEngine.Random.Range(30f, 160f);
                    if (item.IsWindStreak)
                    {
                        item.Y = UnityEngine.Random.Range(100f, 700f);
                    }
                    else if (database != null)
                    {
                        CloudCategory newCat;
                        Sprite newSp = database.GetRandomCloudSprite(out newCat);
                        if (newSp != null && newCat != null)
                        {
                            item.Category = newCat;
                            item.Element.style.backgroundImage = new StyleBackground(newSp);
                            float scale = UnityEngine.Random.Range(newCat.minScale, newCat.maxScale);
                            float baseWidth = (newCat.categoryId == "grande") ? 1250f : ((newCat.categoryId == "mediana") ? 950f : ((newCat.categoryId == "pequeña") ? 720f : 1450f));
                            item.Width = baseWidth * scale;
                            item.Height = item.Width / 2.083f;
                            item.Element.style.width = item.Width;
                            item.Element.style.height = item.Height;
                            item.BaseSpeed = UnityEngine.Random.Range(newCat.minSpeed, newCat.maxSpeed);
                            item.TargetOpacity = UnityEngine.Random.Range(newCat.minOpacity, newCat.maxOpacity);
                            item.ParallaxMult = newCat.parallaxMult;
                            item.IsForeground = newCat.isForeground;
                            item.Y = UnityEngine.Random.Range(newCat.minAltitude, newCat.maxAltitude);
                        }
                    }
                }

                float parallaxMult = item.ParallaxMult;
                // Parallax vertical cinemático: al elevarse la cámara, las nubes descienden sutilmente
                float cloudElevationShift = cameraElevation * (item.IsForeground ? 55f : 30f);
                item.Element.style.left = item.X + currentPanOffset.x * parallaxMult;
                item.Element.style.top = item.Y + wave + currentPanOffset.y * parallaxMult + cloudElevationShift;
            }

            // Actualizar nubes bajas en profundidad (por debajo del casco pero sobre el suelo)
            for (int i = 0; i < lowCloudItems.Count; i++)
            {
                CloudItem item = lowCloudItems[i];
                item.X -= item.BaseSpeed * speedMult * 1.35f * simDt;
                float wave = Mathf.Sin(now * 0.85f + item.WavePhase) * item.WaveAmp;

                if (item.X < -item.Width - 60f)
                {
                    item.X = ReferenceWidth + UnityEngine.Random.Range(30f, 150f);
                    if (database != null)
                    {
                        CloudCategory lowCat;
                        Sprite lowSp = database.GetRandomCloudSprite(out lowCat, lowLayerOnly: true);
                        if (lowSp != null && lowCat != null)
                        {
                            item.Category = lowCat;
                            item.Element.style.backgroundImage = new StyleBackground(lowSp);
                            float scale = UnityEngine.Random.Range(lowCat.minScale, lowCat.maxScale);
                            float baseWidth = (lowCat.categoryId == "debil") ? 1400f : 850f;
                            item.Width = baseWidth * scale;
                            item.Height = item.Width / 2.083f;
                            item.Element.style.width = item.Width;
                            item.Element.style.height = item.Height;
                            item.BaseSpeed = UnityEngine.Random.Range(lowCat.minSpeed, lowCat.maxSpeed);
                            item.TargetOpacity = UnityEngine.Random.Range(lowCat.minOpacity, lowCat.maxOpacity);
                        }
                    }
                    item.Y = UnityEngine.Random.Range(420f, 750f);
                }

                item.Element.style.left = item.X + currentPanOffset.x * 0.25f;
                item.Element.style.top = item.Y + wave + currentPanOffset.y * 0.25f + (cameraElevation * 45f);
                item.Element.style.opacity = cameraElevation * item.TargetOpacity;
            }

            // Física y flotación suave del barco volador
            float targetTop;
            float targetTilt;

            if (isLanded)
            {
                targetTop = 145f;
                targetTilt = 0f;
            }
            else
            {
                float heave = Mathf.Sin(now * 1.3f) * 6.5f;
                float pitch = Mathf.Sin(now * 0.85f) * 0.75f;

                if (isTraveling)
                {
                    float engineVibe = Mathf.Sin(now * 32f) * 1.2f;
                    targetTop = 80f + heave + engineVibe;
                    targetTilt = pitch - 1.2f; // Inclinación aerodinámica hacia adelante al navegar rápido
                }
                else
                {
                    float windBob = Mathf.Sin(now * 2.7f) * 1.8f;
                    targetTop = 80f + heave + windBob;
                    targetTilt = pitch;
                }
            }

            currentShipFloatingTop = Mathf.Lerp(currentShipFloatingTop, targetTop, unscaledDt * 8f);
            currentShipTilt = Mathf.Lerp(currentShipTilt, targetTilt, unscaledDt * 8f);

            // Interpolación suave de la elevación de cámara (crane move upwards & tilt down)
            cameraElevation = Mathf.Lerp(cameraElevation, isMainMenuActive ? 0f : targetElevation, unscaledDt * 8.5f);
            float smoothElevation = cameraElevation * cameraElevation * (3f - 2f * cameraElevation);
            exteriorHullOpacity = smoothElevation;

            // Inclinación de la cámara (tilt down a 45º): el cielo se desplaza físicamente hacia arriba saliendo del plano
            if (skyElement != null)
            {
                skyElement.style.top = Mathf.Lerp(0f, -680f, smoothElevation);
            }

            // Tinte atmosférico circadiano según la hora del día (Amanecer, Día, Atardecer, Noche)
            float inGameHour = (controller != null && controller.State != null) ? controller.State.InGameHour : 12f;
            Color skyTint = ComputeCircadianSkyTint(inGameHour);
            if (skyElement != null)
                skyElement.style.unityBackgroundImageTintColor = skyTint;
            if (skyBgTrack != null)
                skyBgTrack.style.unityBackgroundImageTintColor = skyTint;
            if (skyDeepTrack != null)
                skyDeepTrack.style.unityBackgroundImageTintColor = Color.Lerp(skyTint, Color.white, 0.30f);
            if (flightGroundTrack != null)
                flightGroundTrack.style.unityBackgroundImageTintColor = Color.Lerp(skyTint, Color.white, 0.30f);

            // Desplazamiento continuo horizontal cíclico (sin parallax entre capas de terreno):
            // 0. Capa de Cielo Diurno Panorámico (fondo_cielo_dia_2083x1000_v01): desplazamiento atmosférico sereno
            float baseBgSpeed = isTraveling ? 35f : (isLanded ? 0f : 12f);
            float bgScrollSpeed = baseBgSpeed * (isLanded ? 1f : speedMult);
            skyBgScrollX -= bgScrollSpeed * simDt;
            if (skyBgScrollX <= -2083f)
                skyBgScrollX += 2083f;
            else if (skyBgScrollX > 0f)
                skyBgScrollX -= 2083f;

            if (skyBgTrack != null)
            {
                skyBgTrack.style.left = skyBgScrollX + currentPanOffset.x * 0.02f;
            }

            // 1. Velocidad unificada de terreno (lateral de abajo y aéreo isométrico avanzan a la misma velocidad exacta)
            // Calibrada a un ritmo agradable y un poco más pausado que la antigua vista aérea: 120 px/s en crucero, 240 px/s en viaje
            float baseTerrainSpeed = isTraveling ? 240f : (isLanded ? 0f : 120f);
            float terrainScrollSpeed = baseTerrainSpeed * (isLanded ? 1f : speedMult);
            skyDeepScrollX -= terrainScrollSpeed * simDt;
            if (skyDeepScrollX <= -2083f)
                skyDeepScrollX += 2083f;
            else if (skyDeepScrollX > 0f)
                skyDeepScrollX -= 2083f;

            flightGroundScrollX = skyDeepScrollX; // Sincronización perfecta entre ambas perspectivas

            if (skyDeepTrack != null)
            {
                skyDeepTrack.style.left = skyDeepScrollX + currentPanOffset.x * 0.15f;
            }

            // Capa de Suelo en Vuelo Exterior (fondo_tierra_isometrico_hierba_v01) con scrolling continuo y sombra del dirigible
            if (flightGroundLayer != null && !isLanded)
            {
                // En modo interior (smoothElevation = 0): 100% oculto.
                // En modo exterior (smoothElevation = 1): visible al fondo (bottom: 0, 452px exactos).
                flightGroundLayer.style.opacity = smoothElevation;
                flightGroundLayer.style.display = (smoothElevation > 0.01f) ? DisplayStyle.Flex : DisplayStyle.None;
                flightGroundLayer.style.top = StyleKeyword.Null;
                flightGroundLayer.style.bottom = 0f;

                if (flightGroundTrack != null)
                {
                    flightGroundTrack.style.left = flightGroundScrollX + currentPanOffset.x * 0.15f;
                }

                // Sombra suave proyectada sobre el suelo isométrico (ubicada sobre la hierba a Y local ~35px)
                if (shipGroundShadow != null)
                {
                    float shadowX = (ReferenceWidth - 580f) * 0.5f + (currentPanOffset.x * 0.85f);
                    float shadowY = 35f + (currentShipFloatingTop - 80f) * 0.25f + (currentPanOffset.y * 0.15f);
                    float shadowSway = 1.0f + Mathf.Sin(now * 1.3f) * 0.04f;
                    shipGroundShadow.style.left = shadowX;
                    shipGroundShadow.style.top = shadowY;
                    shipGroundShadow.style.scale = new Scale(new Vector2(shadowSway * 1.15f, shadowSway * 0.95f));
                    shipGroundShadow.style.rotate = new Rotate(Angle.Degrees(currentShipTilt * 0.6f));
                    shipGroundShadow.style.opacity = smoothElevation * 0.72f;
                }
            }
            else if (flightGroundLayer != null)
            {
                flightGroundLayer.style.opacity = 0f;
                flightGroundLayer.style.display = DisplayStyle.None;
            }

            // Transición vertical fluida: al elevarse la cámara, la nave se desplaza hacia abajo en el encuadre
            float elevationVerticalShift = Mathf.Lerp(0f, 120f, smoothElevation);
            float elevationTilt = Mathf.Lerp(0f, -2.0f, smoothElevation);

            float baseLeft = (ReferenceWidth - ShipSize.x) * 0.5f;
            shipElement.style.left = baseLeft + currentPanOffset.x;
            shipElement.style.top = currentShipFloatingTop + currentPanOffset.y + elevationVerticalShift;
            shipElement.style.rotate = new Rotate(Angle.Degrees(currentShipTilt + elevationTilt));

            // Escala imponente sin alejarse: la nave conserva su tamaño completo (~1.0x)
            currentZoom = Mathf.Lerp(currentZoom, targetZoom, unscaledDt * 10f);
            float displayScale = currentZoom * Mathf.Lerp(1.0f, 0.96f, smoothElevation);
            shipElement.style.scale = new Scale(new Vector2(displayScale, displayScale));

            // Pivote ajustado a perspectiva 2.5D al elevar la cámara
            float originY = Mathf.Lerp(55f, 40f, smoothElevation);
            shipElement.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(originY));

            // Globo superior: en vista picada 45º se eleva (-60px) para despejar toda la superficie ampliada de la cubierta
            if (shipBalloon != null)
            {
                float balloonYOffset = Mathf.Lerp(0f, -60f, smoothElevation);
                shipBalloon.style.top = balloonYOffset;
            }

            // Casco interior y salas: compresión vertical 3D y repliegue mecánico al desvanecerse
            float interiorFade = Mathf.SmoothStep(1f, 0f, smoothElevation);
            float interiorCompY = Mathf.Lerp(1.0f, 0.90f, smoothElevation);
            float interiorCompX = Mathf.Lerp(1.0f, 0.98f, smoothElevation);
            if (shipInteriorHull != null)
            {
                shipInteriorHull.style.opacity = interiorFade;
                shipInteriorHull.style.scale = new Scale(new Vector2(interiorCompX, interiorCompY));
                shipInteriorHull.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(38));
            }

            // Bloqueo estricto de interacción/raycast para habitaciones interiores en Modo Exterior
            bool isExteriorMode = cameraElevation > 0.15f || targetElevation > 0.5f;
            PickingMode roomPickMode = isExteriorMode ? PickingMode.Ignore : PickingMode.Position;

            if (roomLayer != null)
            {
                roomLayer.style.opacity = interiorFade;
                roomLayer.style.scale = new Scale(new Vector2(interiorCompX, interiorCompY));
                roomLayer.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(38));
                if (roomLayer.pickingMode != roomPickMode)
                    roomLayer.pickingMode = roomPickMode;
            }

            for (int i = 0; i < roomSlots.Count; i++)
            {
                RoomSlotUI slot = roomSlots[i];
                if (slot != null)
                {
                    if (slot.Root != null && slot.Root.pickingMode != roomPickMode)
                        slot.Root.pickingMode = roomPickMode;
                    if (slot.Hit != null && slot.Hit.pickingMode != roomPickMode)
                        slot.Hit.pickingMode = roomPickMode;
                    if (slot.Action != null && slot.Action.pickingMode != roomPickMode)
                        slot.Action.pickingMode = roomPickMode;
                }
            }

            if (isExteriorMode && isInteriorTooltipActive)
            {
                HideTooltip();
                isInteriorTooltipActive = false;
            }

            // Casco exterior con cubierta ovalada amplia (60% cubierta / 40% casco): despliegue vertical desde la línea de cubierta
            if (shipExteriorCover != null)
            {
                float hullAlpha = Mathf.SmoothStep(0f, 1f, smoothElevation);
                shipExteriorCover.style.opacity = hullAlpha;
                float exteriorUnfoldY = Mathf.Lerp(0.78f, 1.0f, smoothElevation);
                float exteriorUnfoldX = Mathf.Lerp(1.02f, 1.0f, smoothElevation);
                shipExteriorCover.style.scale = new Scale(new Vector2(exteriorUnfoldX, exteriorUnfoldY));
                shipExteriorCover.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(38));
            }

            if (shipPerspectiveMasts != null)
            {
                shipPerspectiveMasts.style.opacity = smoothElevation;
            }

            if (propFlatMast != null)
            {
                // El mástil 2D plano se desvanece suavemente para dar paso a los mástiles en perspectiva
                propFlatMast.style.opacity = 1f - smoothElevation;
            }

            // Las estaciones de cubierta (timón, mástil, vigía) se sitúan en el eje central de la nueva cubierta 45º
            float deckElevationShift = Mathf.Lerp(0f, 48f, smoothElevation);
            if (exteriorStationsLayer != null)
            {
                exteriorStationsLayer.style.top = deckElevationShift;
            }
            if (stationVigia != null)
            {
                // Mantener el puesto de vigía alineado sobre la cofa alta del mástil
                stationVigia.style.top = 45f - deckElevationShift * 0.55f;
            }

            if (crewDeck != null)
            {
                // La tripulación en cubierta permanece visible con total nitidez
                crewDeck.style.opacity = 1.0f;
            }

            // Detección de cambio de modo para notificación HUD elegante
            bool nowExterior = exteriorHullOpacity > 0.50f;
            if (nowExterior != isCurrentlyExteriorView)
            {
                isCurrentlyExteriorView = nowExterior;
                ShowViewModeNotification(isCurrentlyExteriorView);
                UpdateViewButtonsState();
            }

            if (viewModePill != null && Time.time > viewPillHideTime && viewModePill.style.display == DisplayStyle.Flex)
            {
                viewModePill.AddToClassList("hidden");
                viewModePill.style.display = DisplayStyle.None;
            }

            // Rotación suave continua de la hélice según la velocidad de propulsión
            if (shipPropeller != null)
            {
                float spinSpeed = isTraveling ? 2800f : (isLanded ? 100f : 1400f);
                propellerAngle = (propellerAngle + spinSpeed * simDt) % 360f;
                shipPropeller.style.rotate = new Rotate(Angle.Degrees(propellerAngle));
            }
        }

        private Color ComputeCircadianSkyTint(float inGameHour)
        {
            // Amanecer: 05:00 - 08:00
            if (inGameHour >= 5f && inGameHour < 8f)
            {
                float t = (inGameHour - 5f) / 3f;
                Color nightCol = new Color(0.35f, 0.40f, 0.65f, 1f);
                Color dawnCol = new Color(1.0f, 0.84f, 0.70f, 1f);
                return Color.Lerp(nightCol, dawnCol, t);
            }
            // Pleno día: 08:00 - 18:00
            if (inGameHour >= 8f && inGameHour < 18f)
            {
                return Color.white;
            }
            // Atardecer: 18:00 - 22:00
            if (inGameHour >= 18f && inGameHour < 22f)
            {
                float t = (inGameHour - 18f) / 4f;
                Color duskCol = new Color(0.95f, 0.68f, 0.55f, 1f);
                Color nightCol = new Color(0.35f, 0.40f, 0.65f, 1f);
                return Color.Lerp(duskCol, nightCol, t);
            }
            // Noche cerrada: 22:00 - 05:00
            return new Color(0.35f, 0.40f, 0.65f, 1f);
        }

        #endregion
    }
}
