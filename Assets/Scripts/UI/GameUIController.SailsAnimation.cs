using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Gestión y animación procedural continua de las 3 velas desacopladas del dirigible en UI Toolkit.
    /// Combina balanceo pendular compuesto (ondas duales), micro-hinchamiento asimétrico (respiración de lona),
    /// sincronización con el reloj de simulación, respuesta a corrientes de viento y colorimetría circadiana.
    /// </summary>
    public partial class GameUIController
    {
        // Capas Visuales de Velas (UI Toolkit)
        private VisualElement shipSailsLayer;
        private VisualElement shipSail1; // Proa / Trinquete (Delantera)
        private VisualElement shipSail2; // Central / Mástil Mayor
        private VisualElement shipSail3; // Popa / Mástil de Mesana (Trasera)

        [Header("Pivotes de Velas (Normalizados 0-1 sobre lienzo 7000x3500)")]
        [Tooltip("Pivote de Vela 3 (Popa / Mesana). Anclaje en mástil aft.")]
        [SerializeField] private Vector2 sail3Pivot = new Vector2(0.3964f, 0.3857f);

        [Tooltip("Pivote de Vela 2 (Centro / Mástil Mayor). Anclaje en mástil central.")]
        [SerializeField] private Vector2 sail2Pivot = new Vector2(0.4843f, 0.4429f);

        [Tooltip("Pivote de Vela 1 (Proa / Trinquete). Anclaje en mástil proel.")]
        [SerializeField] private Vector2 sail1Pivot = new Vector2(0.5679f, 0.5000f);

        [Header("Animación Orgánica de Velas (Ajuste Visual)")]
        [Tooltip("Amplitud base de balanceo en reposo / calma (en grados).")]
        [SerializeField] private float sailIdleRotationAmplitude = 1.6f;

        [Tooltip("Amplitud adicional de balanceo en navegación / viento fuerte (en grados).")]
        [SerializeField] private float sailWindRotationAmplitude = 3.2f;

        [Tooltip("Frecuencia base del balanceo pendular (Hz).")]
        [SerializeField] private float sailBaseFrequency = 1.15f;

        [Tooltip("Amplitud del micro-escalado asimétrico (hinchamiento / respiración de la lona con ráfagas).")]
        [SerializeField] private float sailBillowScaleAmplitude = 0.038f;

        [Tooltip("Velocidad de respuesta e inercia ante cambios de corriente de viento.")]
        [SerializeField] private float sailWindResponsiveness = 2.2f;

        // Estado interno de la simulación de velas
        private float sailAnimTime = 0f;
        private float currentWindIntensity = 0.4f;
        private float targetWindIntensity = 0.4f;
        private float currentSailsOpacity = 1f;

        /// <summary>
        /// Inicializa los elementos visuales de las velas, modos de picking y sus pivotes calculados.
        /// </summary>
        private void InitShipSails()
        {
            if (shipSailsLayer != null)
                shipSailsLayer.pickingMode = PickingMode.Ignore;

            if (shipSail3 != null)
            {
                shipSail3.pickingMode = PickingMode.Ignore;
                shipSail3.style.transformOrigin = new TransformOrigin(
                    Length.Percent(sail3Pivot.x * 100f),
                    Length.Percent(sail3Pivot.y * 100f)
                );
            }

            if (shipSail2 != null)
            {
                shipSail2.pickingMode = PickingMode.Ignore;
                shipSail2.style.transformOrigin = new TransformOrigin(
                    Length.Percent(sail2Pivot.x * 100f),
                    Length.Percent(sail2Pivot.y * 100f)
                );
            }

            if (shipSail1 != null)
            {
                shipSail1.pickingMode = PickingMode.Ignore;
                shipSail1.style.transformOrigin = new TransformOrigin(
                    Length.Percent(sail1Pivot.x * 100f),
                    Length.Percent(sail1Pivot.y * 100f)
                );
            }

            UpdateShipSailsSprites();
        }

        /// <summary>
        /// Asigna o refresca los sprites de las 3 velas desde GameDatabase.
        /// </summary>
        private void UpdateShipSailsSprites()
        {
            if (database == null) return;

            if (shipSail1 != null && database.ShipSail1 != null)
                shipSail1.style.backgroundImage = new StyleBackground(database.ShipSail1);

            if (shipSail2 != null && database.ShipSail2 != null)
                shipSail2.style.backgroundImage = new StyleBackground(database.ShipSail2);

            if (shipSail3 != null && database.ShipSail3 != null)
                shipSail3.style.backgroundImage = new StyleBackground(database.ShipSail3);
        }

        /// <summary>
        /// Aplica la colorimetría e iluminación circadiana ambiental (Dawn, Day, Dusk, Night) a las velas y casco exterior.
        /// </summary>
        private void ApplySailsAtmosphericTint(Color tint)
        {
            if (shipHullLayer != null) shipHullLayer.style.unityBackgroundImageTintColor = tint;
            if (shipSail1 != null) shipSail1.style.unityBackgroundImageTintColor = tint;
            if (shipSail2 != null) shipSail2.style.unityBackgroundImageTintColor = tint;
            if (shipSail3 != null) shipSail3.style.unityBackgroundImageTintColor = tint;
        }

        /// <summary>
        /// Modula la opacidad general de la capa de velas en transiciones de cámara o zoom interior/exterior.
        /// </summary>
        private void SetSailsOpacity(float opacity)
        {
            currentSailsOpacity = Mathf.Clamp01(opacity);
            if (shipSailsLayer != null)
                shipSailsLayer.style.opacity = currentSailsOpacity;
        }

        /// <summary>
        /// Actualiza la animación procedural orgánica de las tres velas por frame.
        /// Sincronizada con el multiplicador de reloj (0x congela, 1x/2x/3x escalan proporcionalmente)
        /// y reactiva a corrientes meteorológicas y navegación en curso.
        /// </summary>
        private void UpdateSailsAnimation(float simDt, float unscaledDt)
        {
            if (shipSailsLayer == null || controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            bool isTraveling = state.Map != null && state.Map.IsTraveling;

            // Determinar la intensidad del viento en base al estado de vuelo y corriente climática
            if (isTraveling)
            {
                // En viaje de navegación las velas se tensan activamente con el viento de marcha
                targetWindIntensity = 1.0f;
                WindPatternDefinition activePattern = WindSystem.GetActivePattern(state);
                if (activePattern != null)
                {
                    // Mayor intensidad si el patrón de viento presenta alta favorabilidad
                    targetWindIntensity = 1.15f;
                }
            }
            else
            {
                // En calma / reposo sobre una región, brisa ligera y respiración pausada
                targetWindIntensity = 0.38f;
            }

            // Suavizado inercial de la intensidad del viento
            currentWindIntensity = Mathf.MoveTowards(
                currentWindIntensity,
                targetWindIntensity,
                unscaledDt * sailWindResponsiveness
            );

            // Avance temporal de la animación escalado con la simulación
            // Si simDt == 0 (pausa 0x), la animación se congela limpiamente sin saltos
            if (simDt > 0f)
            {
                float timeMultiplier = Mathf.Clamp(simDt / Mathf.Max(0.0001f, unscaledDt), 0f, 4f);
                float windSpeedFactor = Mathf.Lerp(0.85f, 1.40f, currentWindIntensity);
                sailAnimTime += unscaledDt * timeMultiplier * windSpeedFactor;
            }

            float t = sailAnimTime;
            float currentMaxRot = Mathf.Lerp(
                sailIdleRotationAmplitude,
                sailIdleRotationAmplitude + sailWindRotationAmplitude,
                currentWindIntensity
            );
            float currentBillowAmp = Mathf.Lerp(0.40f, 1.0f, currentWindIntensity) * sailBillowScaleAmplitude;

            // --- VELA 3 (Popa / Aft - Mástil de Mesana) ---
            // Recibe la corriente inicial de popa, frecuencia base suave
            if (shipSail3 != null)
            {
                float f1 = sailBaseFrequency * 0.94f;
                float f2 = sailBaseFrequency * 2.12f;
                float sway = Mathf.Sin(t * f1) * 0.76f + Mathf.Sin(t * f2 + 0.8f) * 0.24f;
                float rot = sway * currentMaxRot * 0.90f;

                float billow = Mathf.Sin(t * f1 * 1.35f) * 0.72f + Mathf.Cos(t * f2 * 1.1f + 0.4f) * 0.28f;
                float sx = 1.0f + billow * currentBillowAmp;
                float sy = 1.0f - billow * (currentBillowAmp * 0.42f);

                shipSail3.style.rotate = new Rotate(Angle.Degrees(rot));
                shipSail3.style.scale = new Scale(new Vector2(sx, sy));
            }

            // --- VELA 2 (Centro / Main - Mástil Mayor) ---
            // Mayor superficie y resistencia eólica, desfase de fase respecto a popa (~0.72 rad)
            if (shipSail2 != null)
            {
                float phase2 = 0.72f;
                float f1 = sailBaseFrequency * 1.02f;
                float f2 = sailBaseFrequency * 2.28f;
                float sway = Mathf.Sin(t * f1 + phase2) * 0.74f + Mathf.Sin(t * f2 + phase2 * 1.4f) * 0.26f;
                float rot = sway * currentMaxRot * 1.05f;

                float billow = Mathf.Sin(t * f1 * 1.40f + phase2) * 0.70f + Mathf.Cos(t * f2 * 1.15f + phase2) * 0.30f;
                float sx = 1.0f + billow * (currentBillowAmp * 1.12f);
                float sy = 1.0f - billow * (currentBillowAmp * 0.48f);

                shipSail2.style.rotate = new Rotate(Angle.Degrees(rot));
                shipSail2.style.scale = new Scale(new Vector2(sx, sy));
            }

            // --- VELA 1 (Proa / Fore - Trinquete) ---
            // Vanguardia proel, mayor vibración en el gratil, desfase secuencial (~1.48 rad)
            if (shipSail1 != null)
            {
                float phase1 = 1.48f;
                float f1 = sailBaseFrequency * 1.08f;
                float f2 = sailBaseFrequency * 2.45f;
                float sway = Mathf.Sin(t * f1 + phase1) * 0.72f + Mathf.Sin(t * f2 + phase1 * 1.6f) * 0.28f;
                float rot = sway * currentMaxRot * 1.18f;

                float billow = Mathf.Sin(t * f1 * 1.48f + phase1) * 0.68f + Mathf.Cos(t * f2 * 1.2f + phase1) * 0.32f;
                float sx = 1.0f + billow * (currentBillowAmp * 1.25f);
                float sy = 1.0f - billow * (currentBillowAmp * 0.52f);

                shipSail1.style.rotate = new Rotate(Angle.Degrees(rot));
                shipSail1.style.scale = new Scale(new Vector2(sx, sy));
            }
        }
    }
}
