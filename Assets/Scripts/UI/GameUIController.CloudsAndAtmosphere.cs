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
        private float currentShipFloatingTop = 118f;
        private float currentShipTilt = 0f;
        private float simulatedEnvTime = 0f;

        // Sombra del Dirigible y Nubes Bajas
        private VisualElement shipGroundShadow;
        private VisualElement lowCloudsContainer;
        private readonly List<CloudItem> lowCloudItems = new List<CloudItem>();

        // Astros en Órbita y Fondo Estelar
        private VisualElement celestialContainer;
        private VisualElement sunElement;
        private VisualElement moonElement;
        private VisualElement starfieldElement;
        private VisualElement godRaysElement;

        #region Animaciones de Ambiente y Personajes

        private void InitCloudEnvironment()
        {
            InitCelestialEnvironment();
            if (cloudsContainer == null) return;
            cloudsContainer.Clear();
            if (foreWindContainer != null) foreWindContainer.Clear();
            cloudItems.Clear();

            if (cloudShadowsContainer != null)
            {
                cloudShadowsContainer.Clear();
                if (shipGroundShadow != null)
                    cloudShadowsContainer.Add(shipGroundShadow);
            }

            int cloudCount = (database != null && database.maxActiveClouds > 0) ? database.maxActiveClouds : 14;

            // 1. Capa de Nubes Vivas del Cielo y sus Sombras en el Suelo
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

                // Sombra de la nube proyectada sobre la pradera frontal
                VisualElement shadowEl = null;
                if (cloudShadowsContainer != null)
                {
                    shadowEl = new VisualElement();
                    shadowEl.AddToClassList("cloud-ground-shadow");
                    shadowEl.pickingMode = PickingMode.Ignore;
                    Sprite shadowSp = (database != null) ? database.CloudGroundShadow : null;
                    if (shadowSp != null)
                        shadowEl.style.backgroundImage = new StyleBackground(shadowSp);

                    float shadowW = Mathf.Clamp(w * 0.55f, 180f, 420f);
                    float shadowH = Mathf.Clamp(shadowW * 0.15f, 20f, 42f);
                    shadowEl.style.width = shadowW;
                    shadowEl.style.height = shadowH;
                    shadowEl.style.opacity = 0.40f;
                    shadowEl.style.left = startX + (w - shadowW) * 0.5f;
                    shadowEl.style.bottom = 8f;
                    cloudShadowsContainer.Add(shadowEl);
                }

                cloudItems.Add(new CloudItem
                {
                    Element = el,
                    ShadowElement = shadowEl,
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

            GetShipMotionValues(out float speedMult, out float baseBgSpeed, out float baseDeepSpeed, out float baseForeSpeed, out float spinSpeed, out float groundShadowOp);

            if (simDt > 0f) simulatedEnvTime += simDt;
            float now = isMainMenuActive ? Time.time : simulatedEnvTime;
            // Sincronizar exactamente el mismo factor de suavizado en zoom y paneo para evitar desplazamiento al acercar al puntero
            float camSmooth = Mathf.Clamp01(unscaledDt * 14f);
            currentPanOffset = Vector2.Lerp(currentPanOffset, targetPanOffset, camSmooth);

            GameConfig cfg = (state != null && state.Config != null) ? state.Config : (database != null ? database.config : null);

            // En pantalla de inicio, el tiempo circadiano avanza a x1 (velocidad normal serena)
            if (isMainMenuActive && state != null)
            {
                float daySecs = (cfg != null && cfg.secondsPerDay > 0f) ? cfg.secondsPerDay : 180f;
                state.DayTimeNormalized = (state.DayTimeNormalized + unscaledDt / daySecs) % 1.0f;
            }

            // Evaluación del ciclo solar atmosférico multicapa
            float inGameHour = state != null ? state.InGameHour : 12f;
            SolarLayerTints tints = AtmosphericLightingSystem.EvaluateSolarTints(inGameHour, cfg);
            RimLightingTints rim = AtmosphericGradientSystem.EvaluateRimLighting(inGameHour, cfg);

            // Actualizar nubes y corrientes de viento con efecto parallax al panear
            for (int i = 0; i < cloudItems.Count; i++)
            {
                CloudItem item = cloudItems[i];
                item.Element.style.unityBackgroundImageTintColor = item.IsForeground ? rim.cloudsHighlightTint : tints.cloudsTint;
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

                            if (item.ShadowElement != null)
                            {
                                float sW = Mathf.Clamp(item.Width * 0.55f, 180f, 420f);
                                float sH = Mathf.Clamp(sW * 0.15f, 20f, 42f);
                                item.ShadowElement.style.width = sW;
                                item.ShadowElement.style.height = sH;
                            }
                        }
                    }
                }

                float parallaxMult = item.ParallaxMult;
                // Parallax vertical cinemático: al elevarse la cámara, las nubes descienden sutilmente
                float cloudElevationShift = cameraElevation * (item.IsForeground ? 55f : 30f);
                item.Element.style.left = item.X + currentPanOffset.x * parallaxMult;
                item.Element.style.top = item.Y + wave + currentPanOffset.y * parallaxMult + cloudElevationShift;

                if (item.ShadowElement != null)
                {
                    if (isLanded)
                    {
                        item.ShadowElement.style.opacity = 0f;
                    }
                    else
                    {
                        float baseOp = Mathf.Clamp(item.TargetOpacity * 0.45f, 0.25f, 0.45f);
                        item.ShadowElement.style.opacity = baseOp;
                        float sW = Mathf.Clamp(item.Width * 0.55f, 180f, 420f);
                        float shadowCenterX = item.X + (item.Width - sW) * 0.5f;
                        item.ShadowElement.style.left = shadowCenterX + currentPanOffset.x * 0.20f;
                        float normAlt = Mathf.Clamp01((item.Y - 50f) / 550f);
                        item.ShadowElement.style.bottom = Mathf.Lerp(4f, 14f, normAlt);
                    }
                }
            }

            // Actualizar nubes bajas en profundidad (por debajo del casco pero sobre el suelo)
            for (int i = 0; i < lowCloudItems.Count; i++)
            {
                CloudItem item = lowCloudItems[i];
                item.Element.style.unityBackgroundImageTintColor = rim.cloudsBaseTint;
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

            // Física y flotación suave amortiguada según fase de vuelo/fondeo
            GetShipBobFactors(out float bobDamp, out float cruiseMotionFactor);
            float heave = Mathf.Sin(now * 1.25f) * (6.2f * bobDamp);
            float pitch = Mathf.Sin(now * 0.85f) * (0.72f * bobDamp);
            float engineVibe = Mathf.Sin(now * 32f) * (1.2f * cruiseMotionFactor);
            float windBob = Mathf.Sin(now * 2.2f) * (1.8f * (1f - cruiseMotionFactor) * bobDamp);
            float targetTop = 118f + heave + engineVibe + windBob;
            float targetTilt = pitch - (1.2f * cruiseMotionFactor);

            currentShipFloatingTop = Mathf.Lerp(currentShipFloatingTop, targetTop, unscaledDt * 8f);
            currentShipTilt = Mathf.Lerp(currentShipTilt, targetTilt, unscaledDt * 8f);

            // Interpolación suave de la elevación de cámara (crane move upwards & tilt down)
            cameraElevation = Mathf.Lerp(cameraElevation, isMainMenuActive ? 0f : targetElevation, unscaledDt * 8.5f);
            float smoothElevation = cameraElevation * cameraElevation * (3f - 2f * cameraElevation);
            exteriorHullOpacity = smoothElevation;

            // Enfoque visual estable: el encuadre mantiene el horizonte y la pradera en perspectiva
            if (skyElement != null)
            {
                skyElement.style.top = Mathf.Lerp(0f, -25f, smoothElevation);
            }

            // Tinte y degradado atmosférico circadiano multicapa (Cielo, Nubes, Paisaje, Casco exterior y Salas)
            // Capa 1: Degradado rico no lineal de 3 paradas en el cielo
            Sprite dynamicGrad = AtmosphericGradientSystem.GetOrCreateSkyGradientSprite(inGameHour, cfg);
            if (dynamicGrad != null)
            {
                if (skyBgTile0 != null) { skyBgTile0.style.backgroundImage = new StyleBackground(dynamicGrad); skyBgTile0.style.unityBackgroundImageTintColor = Color.white; }
                if (skyBgTile1 != null) { skyBgTile1.style.backgroundImage = new StyleBackground(dynamicGrad); skyBgTile1.style.unityBackgroundImageTintColor = Color.white; }
            }
            else
            {
                if (skyBgTile0 != null) skyBgTile0.style.unityBackgroundImageTintColor = tints.skyTint;
                if (skyBgTile1 != null) skyBgTile1.style.unityBackgroundImageTintColor = tints.skyTint;
            }
            if (skyElement != null) skyElement.style.unityBackgroundImageTintColor = tints.skyTint;
            if (skyBgTrack != null) skyBgTrack.style.unityBackgroundImageTintColor = Color.white;

            // Astros en Órbita (Sol y Luna), Rayos Crepusculares y Fondo Estelar
            UpdateCelestialOrbitAndLighting(state, cfg, inGameHour, tints, rim);

            // Capa 3: Paisaje de fondo y montañas con Rim Lighting
            ApplyLandscapeAtmosphericTint(rim);

            // Capa 4: Casco Exterior, Globo, Mástiles y Estaciones de Cubierta
            ApplyShipExteriorAtmosphericTint(tints.shipHullTint);

            // Contraste Interior/Exterior: Salas construidas (cálidas) vs bahías vacías
            ApplyRoomsAtmosphericTint(tints.builtRoomTint, tints.unbuiltRoomTint);

            // Integración de iluminación circadiana en tripulantes (exterior vs salas interiores)
            ApplyCrewAtmosphericLighting(tints.shipHullTint, tints.builtRoomTint);

            // Desplazamiento continuo horizontal cíclico con doble capa de parallax:
            // 0. Capa de Cielo Diurno Panorámico: desplazamiento atmosférico sereno
            float bgScrollSpeed = baseBgSpeed * (baseBgSpeed > 0.01f ? speedMult : 1f);
            skyBgScrollX -= bgScrollSpeed * simDt;
            if (skyBgScrollX <= -2083f)
                skyBgScrollX += 2083f;
            else if (skyBgScrollX > 0f)
                skyBgScrollX -= 2083f;

            if (skyBgTrack != null)
            {
                skyBgTrack.style.left = skyBgScrollX + currentPanOffset.x * 0.02f;
            }

            // 1. Fondo Trasero (Back Parallax: Océano, Montañas, Neblina)
            // Desplazamiento lento y majestuoso en el horizonte lejano
            float deepScrollSpeed = baseDeepSpeed * (baseDeepSpeed > 0.01f ? speedMult : 1f);
            skyDeepScrollX -= deepScrollSpeed * simDt;
            if (skyDeepScrollX <= -2083f)
                skyDeepScrollX += 2083f;
            else if (skyDeepScrollX > 0f)
                skyDeepScrollX -= 2083f;

            if (skyDeepTrack != null)
            {
                skyDeepTrack.style.left = skyDeepScrollX + currentPanOffset.x * 0.08f;
            }

            // 2. Fondo Frontal (Front Parallax: Tierra con hierba y arbustos)
            // Desplazamiento más rápido en primer plano para relieve y velocidad
            float foreScrollSpeed = baseForeSpeed * (baseForeSpeed > 0.01f ? speedMult : 1f);
            skyForeScrollX -= foreScrollSpeed * simDt;
            if (skyForeScrollX <= -2083f)
                skyForeScrollX += 2083f;
            else if (skyForeScrollX > 0f)
                skyForeScrollX -= 2083f;

            if (skyForeTrack != null)
            {
                skyForeTrack.style.left = skyForeScrollX + currentPanOffset.x * 0.20f;
            }

            // Sombra suave proyectada del dirigible sobre la pradera
            if (shipGroundShadow != null)
            {
                float shadowX = (ReferenceWidth - 520f) * 0.5f + (currentPanOffset.x * 0.20f);
                float shadowBottom = 8f + (currentShipFloatingTop - 80f) * 0.08f;
                float shadowSway = 1.0f + Mathf.Sin(now * 1.3f) * 0.04f;
                shipGroundShadow.style.left = shadowX;
                shipGroundShadow.style.bottom = Mathf.Clamp(shadowBottom, 4f, 20f);
                shipGroundShadow.style.scale = new Scale(new Vector2(shadowSway * 1.10f, shadowSway * 0.95f));
                shipGroundShadow.style.rotate = new Rotate(Angle.Degrees(currentShipTilt * 0.5f));
                shipGroundShadow.style.opacity = groundShadowOp;
            }

            // Transición vertical fluida: al elevarse la cámara, la nave se desplaza hacia abajo en el encuadre
            float elevationVerticalShift = Mathf.Lerp(0f, 120f, smoothElevation);
            float elevationTilt = Mathf.Lerp(0f, -2.0f, smoothElevation);

            // Compensa el escalado de PanelSettings para que el barco mantenga su
            // tamaño físico mientras el HUD y los textos sí cambian de tamaño.
            float uiScale = Mathf.Max(0.01f, currentUiScale);
            float layoutWidth = ReferenceWidth / uiScale;
            float worldScaleCompensation = 1f / uiScale;

            float baseLeft = (layoutWidth - ShipSize.x) * 0.5f;
            shipElement.style.left = baseLeft + currentPanOffset.x;
            shipElement.style.top = currentShipFloatingTop + currentPanOffset.y + elevationVerticalShift;
            shipElement.style.rotate = new Rotate(Angle.Degrees(currentShipTilt + elevationTilt));

            // Escala imponente equilibrada en 1920x1080 (+12%) pivoteando en el centro del casco/salas (58%) para que el zoom no empuje las salas fuera
            float camScaleSmooth = Mathf.Clamp01(unscaledDt * 14f);
            currentZoom = Mathf.Lerp(currentZoom, targetZoom, camScaleSmooth);
            float displayScale = ShipWorldBaseScale * currentZoom
                                 * Mathf.Lerp(1.0f, 0.96f, smoothElevation)
                                 * worldScaleCompensation;
            shipElement.style.scale = new Scale(new Vector2(displayScale, displayScale));

            // Pivote centrado verticalmente en el casco (58%) para acercar hacia las salas sin desplazar el barco
            float originY = Mathf.Lerp(58f, 44f, smoothElevation);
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
                stationVigia.style.top = 174f - deckElevationShift * 0.55f;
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
                propellerAngle = (propellerAngle + spinSpeed * simDt) % 360f;
                shipPropeller.style.rotate = new Rotate(Angle.Degrees(propellerAngle));
            }
        }

        private void InitCelestialEnvironment()
        {
            if (root == null) return;
            if (celestialContainer == null) celestialContainer = root.Q<VisualElement>("celestial-container");
            if (sunElement == null) sunElement = root.Q<VisualElement>("sun");
            if (moonElement == null) moonElement = root.Q<VisualElement>("moon");
            if (starfieldElement == null) starfieldElement = root.Q<VisualElement>("starfield");
            if (godRaysElement == null) godRaysElement = root.Q<VisualElement>("god-rays");

            if (celestialContainer != null) celestialContainer.pickingMode = PickingMode.Ignore;
            if (starfieldElement != null)
            {
                starfieldElement.pickingMode = PickingMode.Ignore;
                Sprite starSp = CelestialOrbitSystem.GetOrCreateStarfieldSprite(database != null ? database.Starfield : null);
                if (starSp != null) starfieldElement.style.backgroundImage = new StyleBackground(starSp);
            }
            if (sunElement != null)
            {
                sunElement.pickingMode = PickingMode.Ignore;
                Sprite sunSp = CelestialOrbitSystem.GetOrCreateSunSprite(database != null ? database.Sun : null);
                if (sunSp != null) sunElement.style.backgroundImage = new StyleBackground(sunSp);
            }
            if (moonElement != null)
            {
                moonElement.pickingMode = PickingMode.Ignore;
                Sprite moonSp = CelestialOrbitSystem.GetOrCreateMoonSprite(database != null ? database.Moon : null);
                if (moonSp != null) moonElement.style.backgroundImage = new StyleBackground(moonSp);
            }
            if (godRaysElement != null)
            {
                godRaysElement.pickingMode = PickingMode.Ignore;
                Sprite godSp = CelestialOrbitSystem.GetOrCreateGodRaysSprite();
                if (godSp != null) godRaysElement.style.backgroundImage = new StyleBackground(godSp);
            }
        }

        private void UpdateCelestialOrbitAndLighting(GameState state, GameConfig cfg, float inGameHour, SolarLayerTints tints, RimLightingTints rim)
        {
            float dayNorm = state != null ? state.DayTimeNormalized : (inGameHour / 24f);
            float zenY = cfg != null ? cfg.orbitZenithY : 90f;
            float horY = cfg != null ? cfg.orbitHorizonY : 580f;
            float sunSc = cfg != null ? cfg.sunScale : 1.0f;
            float moonSc = cfg != null ? cfg.moonScale : 0.85f;
            float godRaysInt = cfg != null ? cfg.godRaysIntensity : 0.85f;

            // 1. Sol
            if (sunElement != null)
            {
                CelestialOrbitSystem.CalculateSunOrbit(dayNorm, ReferenceWidth, horY, zenY, out Vector2 sunPos, out float sunVis);

                float sunBaseSize = 120f;
                float sunW = sunBaseSize * sunSc;
                float sunH = sunBaseSize * sunSc;
                float sunCenterX = sunPos.x + currentPanOffset.x * 0.03f;
                float sunCenterY = sunPos.y + currentPanOffset.y * 0.03f;

                sunElement.style.width = sunW;
                sunElement.style.height = sunH;
                sunElement.style.left = sunCenterX - (sunW * 0.5f);
                sunElement.style.top = sunCenterY - (sunH * 0.5f);
                sunElement.style.scale = new Scale(Vector2.one);
                sunElement.style.opacity = sunVis;
                sunElement.style.display = sunVis > 0.005f ? DisplayStyle.Flex : DisplayStyle.None;

                // God-Rays: Rayos de luz crepusculares exactamente anclados al centro del Sol
                if (godRaysElement != null)
                {
                    bool isCrepuscular = (inGameHour >= 5.0f && inGameHour <= 8.5f) || (inGameHour >= 17.5f && inGameHour <= 21.0f);
                    float raysAlpha = isCrepuscular ? (sunVis * godRaysInt) : 0f;

                    float raysBaseSize = 360f;
                    float raysW = raysBaseSize * sunSc;
                    float raysH = raysBaseSize * sunSc;

                    godRaysElement.style.width = raysW;
                    godRaysElement.style.height = raysH;
                    godRaysElement.style.left = sunCenterX - (raysW * 0.5f);
                    godRaysElement.style.top = sunCenterY - (raysH * 0.5f);
                    godRaysElement.style.opacity = raysAlpha;
                    godRaysElement.style.display = raysAlpha > 0.005f ? DisplayStyle.Flex : DisplayStyle.None;
                }
            }

            // 2. Luna
            if (moonElement != null)
            {
                CelestialOrbitSystem.CalculateMoonOrbit(dayNorm, ReferenceWidth, horY, zenY, out Vector2 moonPos, out float moonVis);
                moonElement.style.left = moonPos.x - (90f * moonSc * 0.5f) + currentPanOffset.x * 0.03f;
                moonElement.style.top = moonPos.y - (90f * moonSc * 0.5f) + currentPanOffset.y * 0.03f;
                moonElement.style.scale = new Scale(new Vector2(moonSc, moonSc));
                moonElement.style.opacity = moonVis;
                moonElement.style.display = moonVis > 0.005f ? DisplayStyle.Flex : DisplayStyle.None;
            }

            // 3. Estrellas
            if (starfieldElement != null)
            {
                float starVis = CelestialOrbitSystem.CalculateStarfieldVisibility(dayNorm);
                starfieldElement.style.opacity = starVis;
                starfieldElement.style.display = starVis > 0.01f ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }

        private void ApplyLandscapeAtmosphericTint(RimLightingTints rim)
        {
            Color baseTint = rim.mountainsBaseTint;
            Color highlightTint = rim.mountainsHighlightTint;

            if (skyDeepTrack != null) skyDeepTrack.style.unityBackgroundImageTintColor = baseTint;
            if (skyForeTrack != null) skyForeTrack.style.unityBackgroundImageTintColor = baseTint;
            if (oceanTile0 != null) oceanTile0.style.unityBackgroundImageTintColor = baseTint;
            if (oceanTile1 != null) oceanTile1.style.unityBackgroundImageTintColor = baseTint;
            if (midPrairieTile0 != null) midPrairieTile0.style.unityBackgroundImageTintColor = baseTint;
            if (midPrairieTile1 != null) midPrairieTile1.style.unityBackgroundImageTintColor = baseTint;
            if (mountain3Tile0 != null) mountain3Tile0.style.unityBackgroundImageTintColor = highlightTint;
            if (mountain3Tile1 != null) mountain3Tile1.style.unityBackgroundImageTintColor = highlightTint;
            if (mountain2Tile0 != null) mountain2Tile0.style.unityBackgroundImageTintColor = highlightTint;
            if (mountain2Tile1 != null) mountain2Tile1.style.unityBackgroundImageTintColor = highlightTint;
            if (mountain1Tile0 != null) mountain1Tile0.style.unityBackgroundImageTintColor = baseTint;
            if (mountain1Tile1 != null) mountain1Tile1.style.unityBackgroundImageTintColor = baseTint;
            if (mistTile0 != null) mistTile0.style.unityBackgroundImageTintColor = highlightTint;
            if (mistTile1 != null) mistTile1.style.unityBackgroundImageTintColor = highlightTint;
            if (skyForeTile0 != null) skyForeTile0.style.unityBackgroundImageTintColor = baseTint;
            if (skyForeTile1 != null) skyForeTile1.style.unityBackgroundImageTintColor = baseTint;
            if (groundElement != null && groundElement.ClassListContains("is-visible"))
                groundElement.style.unityBackgroundImageTintColor = baseTint;
        }

        private void ApplyShipExteriorAtmosphericTint(Color tint)
        {
            if (shipBalloon != null) shipBalloon.style.unityBackgroundImageTintColor = tint;
            if (shipExteriorCover != null) shipExteriorCover.style.unityBackgroundImageTintColor = tint;
            if (shipPerspectiveMasts != null) shipPerspectiveMasts.style.unityBackgroundImageTintColor = tint;
            if (propFlatMast != null) propFlatMast.style.unityBackgroundImageTintColor = tint;
            if (exteriorStationsLayer != null) exteriorStationsLayer.style.unityBackgroundImageTintColor = tint;
            if (shipPropeller != null) shipPropeller.style.unityBackgroundImageTintColor = tint;
            ApplySailsAtmosphericTint(tint);
        }

        private void ApplyRoomsAtmosphericTint(Color builtTint, Color unbuiltTint)
        {
            if (roomSlots == null) return;
            for (int i = 0; i < roomSlots.Count; i++)
            {
                if (roomSlots[i] != null) roomSlots[i].ApplyAtmosphericTint(builtTint, unbuiltTint);
            }
        }

        #endregion
    }
}
