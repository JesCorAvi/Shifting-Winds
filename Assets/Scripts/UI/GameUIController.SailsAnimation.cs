using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Gestión y animación procedural orgánica de las 3 velas del dirigible en UI Toolkit.
    /// Emplea generación dinámica de malla subdividida (MeshWriteData) con onda viajera aerodinámica,
    /// hinchamiento asimétrico (billowing), flameo de alta velocidad y anclajes matemáticos (pinning):
    /// - Mástiles (borde izquierdo) y cuerda del bauprés (tack de vela 1): peso 0.0 (cero despegues ni holguras).
    /// - Vientre y caída libre inferior: deformación fluida y respiración viva con el viento.
    /// - Viento aparente al viajar: tensión y ondulación enérgica incluso en zonas de calma (CALM).
    /// - Sincronización continua con iluminación circadiana ambiental (Dawn, Day, Dusk, Night) y opacidad de cámara.
    /// </summary>
    public partial class GameUIController
    {
        // Capas Visuales de Velas (UI Toolkit)
        [System.NonSerialized] private VisualElement shipSailsLayer;
        [System.NonSerialized] private VisualElement shipSail1; // Proa / Trinquete (Delantera)
        [System.NonSerialized] private VisualElement shipSail2; // Central / Mástil Mayor
        [System.NonSerialized] private VisualElement shipSail3; // Popa / Mástil de Mesana (Trasera)

        // Texturas cacheadas para la generación de malla dinámica
        [System.NonSerialized] private Texture2D sail1Tex;
        [System.NonSerialized] private Texture2D sail2Tex;
        [System.NonSerialized] private Texture2D sail3Tex;
        [System.NonSerialized] private bool isSailsMeshInitialized = false;

        // Subdivisión de malla por vela (16 x 8 quads = 153 vértices, 768 índices)
        private const int SailMeshCols = 16;
        private const int SailMeshRows = 8;
        private const int SailVertexCount = (SailMeshCols + 1) * (SailMeshRows + 1);
        private const int SailIndexCount = SailMeshCols * SailMeshRows * 6;

        // Geometría limpia por vela sobre lienzo normalizado 7000x3500 (sin residuos de alfa tenue)
        // Incluye límites de malla UV 1:1, segmento clamped de estáy (x0,y0)->(x1,y1) y eje de mástil
        private readonly struct SailGeometrySpec
        {
            public readonly float MinX, MaxX, MinY, MaxY;
            public readonly float StayX0, StayY0, StayX1, StayY1;
            public readonly float MastNx;
            public readonly float TackNormX, TackNormY;
            public readonly bool OnlyTuckForwardOfMast;

            public SailGeometrySpec(
                float minX, float maxX, float minY, float maxY,
                float stayX0, float stayY0, float stayX1, float stayY1,
                float mastNx, bool onlyTuckForwardOfMast,
                float tackNormX = -1f, float tackNormY = -1f)
            {
                MinX = minX; MaxX = maxX; MinY = minY; MaxY = maxY;
                StayX0 = stayX0; StayY0 = stayY0; StayX1 = stayX1; StayY1 = stayY1;
                MastNx = mastNx;
                OnlyTuckForwardOfMast = onlyTuckForwardOfMast;
                TackNormX = tackNormX; TackNormY = tackNormY;
            }
        }

        private static readonly SailGeometrySpec Sail3Spec = new SailGeometrySpec(
            0.3710f, 0.6660f, 0.3140f, 0.6560f,
            0.4300f, 0.3396f, 0.6420f, 0.6049f,
            0.4000f, false);

        private static readonly SailGeometrySpec Sail2Spec = new SailGeometrySpec(
            0.4720f, 0.7310f, 0.3880f, 0.6670f,
            0.5250f, 0.3921f, 0.7080f, 0.6212f,
            0.4874f, false);

        private static readonly SailGeometrySpec Sail1Spec = new SailGeometrySpec(
            0.4840f, 0.7965f, 0.3180f, 0.6880f,
            0.4866f, 0.3260f, 0.7944f, 0.6843f,
            0.5700f, true,
            5561f / 7000f, 2395f / 3500f);

        [Header("Animación de Tela y Deformación de Malla")]
        [Tooltip("Amplitud de la onda viajera principal a lo largo de la lona en píxeles UI.")]
        [SerializeField] private float sailWaveAmplitude = 5.0f;

        [Tooltip("Intensidad de hinchado de la lona (vientre hacia fuera y ligeramente hacia arriba).")]
        [SerializeField] private float sailBillowStrength = 1.0f;

        [Tooltip("Multiplicador global de velocidad de propagación de la onda de viento.")]
        [SerializeField] private float sailWaveSpeed = 1.0f;

        [Tooltip("Frecuencia del flameo rápido secundario en alta velocidad.")]
        [SerializeField] private float sailFlutterFrequency = 14.0f;

        [Header("Viento Aparente y Dinámica de Vuelo")]
        [Tooltip("Intensidad base del viento ambiental en calma o fondeado (CALM).")]
        [SerializeField] private float sailAmbientWind = 0.45f;

        [Tooltip("Intensidad del viento aparente inyectado por la velocidad de crucero en viaje (TRAVELING).")]
        [SerializeField] private float sailTravelApparentWind = 0.95f;

        [Tooltip("Intensidad y modulación de ráfagas estocásticas periódicas.")]
        [SerializeField] private float sailGustStrength = 0.75f;

        [Tooltip("Duración en segundos de la transición suave entre crucero y vuelo estacionario.")]
        [SerializeField] private float travelTransitionDuration = 1.8f;

        // Estado interno de simulación de viento sobre las telas
        private float sailWaveTime = 0f;
        private float currentWindIntensity = 0.45f;
        private float targetWindIntensity = 0.45f;
        private float currentSailsOpacity = 1f;
        private Color currentSailsTint = Color.white;

        /// <summary>
        /// Información de depuración y estado en vivo de las telas para diagnóstico.
        /// </summary>
        public string GetSailsDebugInfo()
        {
            if (root == null)
            {
                if (document == null) document = GetComponent<UIDocument>();
                if (document != null) root = document.rootVisualElement;
            }
            if (shipSail1 == null && root != null)
            {
                shipSailsLayer = root.Q<VisualElement>("ship-sails-layer");
                shipSail3 = root.Q<VisualElement>("ship-sail-3");
                shipSail2 = root.Q<VisualElement>("ship-sail-2");
                shipSail1 = root.Q<VisualElement>("ship-sail-1");
                InitShipSails();
            }

            Texture2D t1Obj = GetSailTexture(1);
            Texture2D t2Obj = GetSailTexture(2);
            Texture2D t3Obj = GetSailTexture(3);

            string t1 = t1Obj != null ? $"{t1Obj.width}x{t1Obj.height}" : "null";
            string t2 = t2Obj != null ? $"{t2Obj.width}x{t2Obj.height}" : "null";
            string t3 = t3Obj != null ? $"{t3Obj.width}x{t3Obj.height}" : "null";
            return $"Sail1: {shipSail1 != null} (tex: {t1}, w={shipSail1?.resolvedStyle.width}, h={shipSail1?.resolvedStyle.height}), " +
                   $"Sail2: {shipSail2 != null} (tex: {t2}), " +
                   $"Sail3: {shipSail3 != null} (tex: {t3}), " +
                   $"Time: {sailWaveTime:F2}, Wind: {currentWindIntensity:F2}";
        }

        private Texture2D GetSailTexture(int index)
        {
            if (database == null)
            {
                var bs = Object.FindFirstObjectByType<GameBootstrap>();
                if (bs != null && bs.database != null)
                    database = bs.database;
            }

            if (index == 1)
            {
                if (sail1Tex == null && database != null && database.ShipSail1 != null)
                    sail1Tex = database.ShipSail1.texture;
                return sail1Tex;
            }
            if (index == 2)
            {
                if (sail2Tex == null && database != null && database.ShipSail2 != null)
                    sail2Tex = database.ShipSail2.texture;
                return sail2Tex;
            }
            if (index == 3)
            {
                if (sail3Tex == null && database != null && database.ShipSail3 != null)
                    sail3Tex = database.ShipSail3.texture;
                return sail3Tex;
            }
            return null;
        }

        /// <summary>
        /// Inicializa los elementos visuales de las velas, modos de picking y callbacks de generación de malla.
        /// </summary>
        private void InitShipSails()
        {
            if (shipSailsLayer != null)
                shipSailsLayer.pickingMode = PickingMode.Ignore;

            // Limpiar estilos y transformaciones rígidas previas
            if (shipSail3 != null)
            {
                shipSail3.pickingMode = PickingMode.Ignore;
                shipSail3.style.rotate = StyleKeyword.None;
                shipSail3.style.scale = StyleKeyword.None;
                shipSail3.style.translate = StyleKeyword.None;
                shipSail3.style.backgroundImage = StyleKeyword.None;
                if (!isSailsMeshInitialized)
                    shipSail3.generateVisualContent += OnGenerateVisualContentSail3;
            }

            if (shipSail2 != null)
            {
                shipSail2.pickingMode = PickingMode.Ignore;
                shipSail2.style.rotate = StyleKeyword.None;
                shipSail2.style.scale = StyleKeyword.None;
                shipSail2.style.translate = StyleKeyword.None;
                shipSail2.style.backgroundImage = StyleKeyword.None;
                if (!isSailsMeshInitialized)
                    shipSail2.generateVisualContent += OnGenerateVisualContentSail2;
            }

            if (shipSail1 != null)
            {
                shipSail1.pickingMode = PickingMode.Ignore;
                shipSail1.style.rotate = StyleKeyword.None;
                shipSail1.style.scale = StyleKeyword.None;
                shipSail1.style.translate = StyleKeyword.None;
                shipSail1.style.backgroundImage = StyleKeyword.None;
                if (!isSailsMeshInitialized)
                    shipSail1.generateVisualContent += OnGenerateVisualContentSail1;
            }

            isSailsMeshInitialized = true;
            sailsSpritesInitialized = false;
            UpdateShipSailsSprites();
        }

        private bool sailsSpritesInitialized;

        /// <summary>
        /// Asigna y cachea las texturas de las 3 velas desde GameDatabase para renderizado dinámico por malla.
        /// </summary>
        private void UpdateShipSailsSprites()
        {
            Texture2D s1 = (database != null && database.ShipSail1 != null) ? database.ShipSail1.texture : null;
            Texture2D s2 = (database != null && database.ShipSail2 != null) ? database.ShipSail2.texture : null;
            Texture2D s3 = (database != null && database.ShipSail3 != null) ? database.ShipSail3.texture : null;

            if (sailsSpritesInitialized && sail1Tex == s1 && sail2Tex == s2 && sail3Tex == s3)
                return;

            sail1Tex = s1;
            sail2Tex = s2;
            sail3Tex = s3;
            sailsSpritesInitialized = true;

            // Asegurar que el fondo estático de UI Toolkit no dibuje doble imagen
            if (shipSail1 != null) shipSail1.style.backgroundImage = StyleKeyword.None;
            if (shipSail2 != null) shipSail2.style.backgroundImage = StyleKeyword.None;
            if (shipSail3 != null) shipSail3.style.backgroundImage = StyleKeyword.None;

            if (shipSail1 != null) shipSail1.MarkDirtyRepaint();
            if (shipSail2 != null) shipSail2.MarkDirtyRepaint();
            if (shipSail3 != null) shipSail3.MarkDirtyRepaint();
        }

        /// <summary>
        /// Aplica la colorimetría e iluminación circadiana ambiental (Dawn, Day, Dusk, Night) a las velas y casco exterior.
        /// </summary>
        private void ApplySailsAtmosphericTint(Color tint)
        {
            currentSailsTint = tint;
            if (shipHullLayer != null)
                shipHullLayer.style.unityBackgroundImageTintColor = tint;

            if (shipSail1 != null) shipSail1.MarkDirtyRepaint();
            if (shipSail2 != null) shipSail2.MarkDirtyRepaint();
            if (shipSail3 != null) shipSail3.MarkDirtyRepaint();
        }

        /// <summary>
        /// Modula la opacidad general de la capa de velas en transiciones de cámara o zoom interior/exterior.
        /// </summary>
        private void SetSailsOpacity(float opacity)
        {
            currentSailsOpacity = Mathf.Clamp01(opacity);
            if (shipSailsLayer != null)
                shipSailsLayer.style.opacity = currentSailsOpacity;

            if (shipSail1 != null) shipSail1.MarkDirtyRepaint();
            if (shipSail2 != null) shipSail2.MarkDirtyRepaint();
            if (shipSail3 != null) shipSail3.MarkDirtyRepaint();
        }

        /// <summary>
        /// Calcula la envolvente no lineal de ráfagas de viento periódicas.
        /// </summary>
        private float EvaluateGustEnvelope(float t)
        {
            float slow1 = Mathf.Sin(t * 0.32f);
            float slow2 = Mathf.Sin(t * 0.47f + 1.25f);
            float raw = slow1 * 0.65f + slow2 * 0.35f;
            float norm = Mathf.Clamp01((raw + 1f) * 0.5f);
            return Mathf.Pow(norm, 2.0f);
        }

        /// <summary>
        /// Actualiza la dinámica temporal del viento aparente y solicita el repintado de las tres mallas de tela.
        /// Sincronizada con el reloj de simulación (0x congela la tela, 1x/2x/3x avanzan suavemente).
        /// </summary>
        private void UpdateSailsAnimation(float simDt, float unscaledDt)
        {
            if (root == null)
            {
                if (document == null) document = GetComponent<UIDocument>();
                if (document != null) root = document.rootVisualElement;
            }

            if (shipSailsLayer == null && root != null)
            {
                shipSailsLayer = root.Q<VisualElement>("ship-sails-layer");
                shipSail3 = root.Q<VisualElement>("ship-sail-3");
                shipSail2 = root.Q<VisualElement>("ship-sail-2");
                shipSail1 = root.Q<VisualElement>("ship-sail-1");
                isSailsMeshInitialized = false;
                InitShipSails();
            }

            if (shipSailsLayer == null || controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            bool isLanded = !isMainMenuActive && state.Map != null && state.Map.IsLanded && state.Map.Travel == null;
            bool isTraveling = !isLanded && state.Map != null && state.Map.IsTraveling;

            // Determinar la intensidad del viento aparente (Ambiente base + Velocidad de viaje)
            float ambient = sailAmbientWind;
            WindPatternDefinition activePattern = WindSystem.GetActivePattern(state);
            if (activePattern != null)
            {
                ambient = Mathf.Max(ambient, 0.60f);
            }

            if (isTraveling)
            {
                targetWindIntensity = Mathf.Max(ambient, sailTravelApparentWind);
            }
            else if (isLanded)
            {
                targetWindIntensity = ambient * 0.40f;
            }
            else
            {
                targetWindIntensity = ambient;
            }

            float transitionStep = unscaledDt / Mathf.Max(0.1f, travelTransitionDuration);
            currentWindIntensity = Mathf.MoveTowards(currentWindIntensity, targetWindIntensity, transitionStep);

            // Avance temporal sincronizado con la velocidad de simulación
            if (simDt > 0f)
            {
                float timeMultiplier = Mathf.Clamp(simDt / Mathf.Max(0.0001f, unscaledDt), 0f, 4f);
                float windSpeedFactor = Mathf.Lerp(0.85f, 1.35f, currentWindIntensity) * sailWaveSpeed;
                sailWaveTime += unscaledDt * timeMultiplier * windSpeedFactor;
            }

            // Solicitar repintado de mallas deformadas
            if (shipSail3 != null) shipSail3.MarkDirtyRepaint();
            if (shipSail2 != null) shipSail2.MarkDirtyRepaint();
            if (shipSail1 != null) shipSail1.MarkDirtyRepaint();
        }

        private void OnGenerateVisualContentSail3(MeshGenerationContext mgc)
        {
            GenerateDeformedSailMesh(mgc, GetSailTexture(3), 3, Sail3Spec, 0.0f);
        }

        private void OnGenerateVisualContentSail2(MeshGenerationContext mgc)
        {
            GenerateDeformedSailMesh(mgc, GetSailTexture(2), 2, Sail2Spec, 0.35f);
        }

        private void OnGenerateVisualContentSail1(MeshGenerationContext mgc)
        {
            GenerateDeformedSailMesh(mgc, GetSailTexture(1), 1, Sail1Spec, 0.70f);
        }

        /// <summary>
        /// Genera la geometría deformada en tiempo real para una vela mediante UI Toolkit MeshWriteData.
        /// Al plegarse (fold: 0 -> 1), recoge la lona sobre su segmento real de estáy y mástil
        /// manteniendo grosor proporcional al sprite, UVs 1:1 y cero inversión de triángulos.
        /// </summary>
        private void GenerateDeformedSailMesh(
            MeshGenerationContext mgc,
            Texture2D tex,
            int sailIndex,
            SailGeometrySpec spec,
            float wavePhaseDelay)
        {
            if (mgc == null || tex == null)
                return;

            VisualElement sailEl = sailIndex == 1 ? shipSail1 : (sailIndex == 2 ? shipSail2 : shipSail3);
            float w = sailEl != null && !float.IsNaN(sailEl.resolvedStyle.width) && sailEl.resolvedStyle.width > 10f
                ? sailEl.resolvedStyle.width
                : (BaseShipArtWidth * Mathf.Max(0.01f, shipArtScale));
            float h = sailEl != null && !float.IsNaN(sailEl.resolvedStyle.height) && sailEl.resolvedStyle.height > 10f
                ? sailEl.resolvedStyle.height
                : (BaseShipArtHeight * Mathf.Max(0.01f, shipArtScale));

            MeshWriteData mwd = mgc.Allocate(SailVertexCount, SailIndexCount, tex);

            bool isTraveling = controller != null && controller.State != null &&
                               controller.State.Map != null && controller.State.Map.IsTraveling;

            Color finalTint = currentSailsTint * new Color(1f, 1f, 1f, currentSailsOpacity);

            float gxTack = spec.TackNormX > 0f ? Mathf.Clamp01((spec.TackNormX - spec.MinX) / (spec.MaxX - spec.MinX)) : -1f;
            float gyTack = spec.TackNormY > 0f ? Mathf.Clamp01((spec.TackNormY - spec.MinY) / (spec.MaxY - spec.MinY)) : -1f;

            GetSailTransitionState(sailIndex, out float fold, out float swellPulse, out float windAttenuation);
            float gust = EvaluateGustEnvelope(sailWaveTime - wavePhaseDelay) * sailGustStrength;
            float baseWind = (currentWindIntensity * windAttenuation) + gust * 0.25f * (1f - fold * 0.85f);
            float effectiveWind = baseWind * (1f - fold * 0.90f);
            float billowMultiplier = effectiveWind * (1f + swellPulse);

            float staySpanX = Mathf.Max(0.0001f, spec.StayX1 - spec.StayX0);

            // Generación de vértices de la rejilla (SailMeshRows + 1) x (SailMeshCols + 1)
            for (int r = 0; r <= SailMeshRows; r++)
            {
                float gy = (float)r / SailMeshRows;
                float ny = Mathf.Lerp(spec.MinY, spec.MaxY, gy);

                for (int c = 0; c <= SailMeshCols; c++)
                {
                    float gx = (float)c / SailMeshCols;
                    float nx = Mathf.Lerp(spec.MinX, spec.MaxX, gx);

                    // Segmento real de estáy clamped en X (sin extrapolar fuera del aparejo)
                    float clampedStayX = Mathf.Clamp(nx, spec.StayX0, spec.StayX1);
                    float stayT = (clampedStayX - spec.StayX0) / staySpanX;
                    float stayY = Mathf.Lerp(spec.StayY0, spec.StayY1, stayT);
                    float dyBelowStay = ny - stayY;

                    // Los vértices en o sobre el estáy (ej. driza superior de Vela 1) permanecen anclados
                    float furledNx = nx;
                    float furledNy = ny;
                    float clothMask = 0f;
                    if (dyBelowStay > 0f)
                    {
                        float compDy = 0.08f * dyBelowStay + 0.014f * (dyBelowStay / (dyBelowStay + 0.05f));
                        furledNy = stayY + compDy;

                        float tuckMask = SmoothStepRange(0f, 0.04f, dyBelowStay);
                        if (!spec.OnlyTuckForwardOfMast || nx > spec.MastNx)
                            furledNx = nx + (spec.MastNx - nx) * (0.18f * tuckMask);

                        clothMask = SmoothStepRange(0f, 0.06f, dyBelowStay);
                    }

                    float finalNx = Mathf.Lerp(nx, furledNx, fold);
                    float finalNy = Mathf.Lerp(ny, furledNy, fold);
                    float baseX = finalNx * w;
                    float baseY = finalNy * h;

                    // Pliegue sutil normalizado a mitad del arriado (nulo en 0 y 1, sin invertir quads)
                    float pleatRipple = Mathf.Sin(fold * Mathf.PI) * Mathf.Sin(gx * 12f) * (0.0020f * h) * clothMask;

                    // Anclajes en reposo: borde sobre estáy (dy <= 0 -> 0), mástil y nudo de bauprés
                    float stayPin = dyBelowStay <= 0f ? 0f : Mathf.Lerp(0.08f, 1.0f, clothMask);
                    float mastPin = SmoothStepRange(0f, 0.045f, Mathf.Abs(nx - spec.MastNx));
                    if (spec.OnlyTuckForwardOfMast && nx <= spec.MastNx)
                        mastPin *= stayPin;

                    float tackPin = 1.0f;
                    if (gxTack >= 0f && gyTack >= 0f)
                    {
                        float dx = (gx - gxTack);
                        float dy = (gy - gyTack) * 1.25f;
                        float distToTack = Mathf.Sqrt(dx * dx + dy * dy);
                        tackPin = Mathf.SmoothStep(0f, 1f, distToTack / 0.22f);
                    }

                    float pinWeight = mastPin * stayPin * tackPin;

                    // Onda viajera aerodinámica de popa a proa
                    float wavePhase = sailWaveTime * 2.8f - gx * 4.2f + wavePhaseDelay;
                    float wave1 = Mathf.Sin(wavePhase);
                    float wave2 = Mathf.Sin(wavePhase * 2.2f + 0.85f) * 0.35f;
                    float flutter = isTraveling
                        ? Mathf.Sin(sailWaveTime * sailFlutterFrequency - gx * 9.0f + gy * 3.5f) * 0.22f
                        : 0.0f;
                    float totalWave = (wave1 + wave2 + flutter);

                    // Hinchamiento del vientre (con pulso elástico en el despliegue de despegue)
                    float bellyCurve = Mathf.Sin(gx * Mathf.PI);
                    float billowX = bellyCurve * (4.2f * sailBillowStrength);
                    float billowY = -bellyCurve * (3.8f * sailBillowStrength) * (0.35f + 0.65f * gy);

                    float waveDispY = totalWave * sailWaveAmplitude;
                    float waveDispX = Mathf.Cos(wavePhase) * (sailWaveAmplitude * 0.35f);

                    float dispX = (billowX * billowMultiplier + waveDispX * effectiveWind) * pinWeight;
                    float dispY = (billowY * billowMultiplier + waveDispY * effectiveWind) * pinWeight + pleatRipple;

                    Vertex v = new Vertex
                    {
                        position = new Vector3(baseX + dispX, baseY + dispY, Vertex.nearZ),
                        uv = new Vector2(nx, 1.0f - ny),
                        tint = finalTint
                    };
                    mwd.SetNextVertex(v);
                }
            }

            // Generación de índices de los quads de la rejilla
            for (ushort r = 0; r < SailMeshRows; r++)
            {
                for (ushort c = 0; c < SailMeshCols; c++)
                {
                    ushort i0 = (ushort)(r * (SailMeshCols + 1) + c);
                    ushort i1 = (ushort)(i0 + 1);
                    ushort i2 = (ushort)((r + 1) * (SailMeshCols + 1) + c);
                    ushort i3 = (ushort)(i2 + 1);

                    mwd.SetNextIndex(i0);
                    mwd.SetNextIndex(i1);
                    mwd.SetNextIndex(i2);
                    mwd.SetNextIndex(i2);
                    mwd.SetNextIndex(i1);
                    mwd.SetNextIndex(i3);
                }
            }
        }

        private static float SmoothStepRange(float edge0, float edge1, float value)
        {
            float t = Mathf.Clamp01((value - edge0) / Mathf.Max(0.0001f, edge1 - edge0));
            return t * t * (3f - 2f * t);
        }
    }
}
