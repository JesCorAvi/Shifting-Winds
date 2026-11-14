using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Estructura que agrupa los tintes independientes calculados para cada capa visual del juego.
    /// </summary>
    public struct SolarLayerTints
    {
        public Color skyTint;
        public Color cloudsTint;
        public Color mountainsTint;
        public Color shipHullTint;
        public Color builtRoomTint;
        public Color unbuiltRoomTint;
    }

    /// <summary>
    /// Sistema que calcula y modula de forma suave y continua los tintes de las 4 capas del entorno
    /// (Cielo, Nubes, Montañas/Fondo y Casco Exterior/Salas) según la hora solar del reloj circadiano.
    /// </summary>
    public static class AtmosphericLightingSystem
    {
        // Horas clave de anclaje para las transiciones solares
        public const float NightToDawnStartHour = 4.5f;
        public const float DawnPeakHour = 6.5f;
        public const float DawnToDayEndHour = 8.5f;
        public const float DayToDuskStartHour = 17.5f;
        public const float DuskPeakHour = 19.5f;
        public const float DuskToNightEndHour = 21.5f;

        /// <summary>
        /// Evalúa los tintes de color para las 4 capas según la hora en juego (0f a 24f).
        /// </summary>
        public static SolarLayerTints EvaluateSolarTints(float inGameHour, GameConfig config)
        {
            float h = (inGameHour % 24f + 24f) % 24f;

            // Colores de referencia por fase solar
            Color skyDawn = config != null ? config.skyTintDawn : new Color(1.0f, 0.68f, 0.55f, 1f);
            Color skyDay = config != null ? config.skyTintDay : new Color(0.48f, 0.72f, 0.96f, 1f);
            Color skyDusk = config != null ? config.skyTintDusk : new Color(0.98f, 0.44f, 0.20f, 1f);
            Color skyNight = config != null ? config.skyTintNight : new Color(0.08f, 0.11f, 0.20f, 1f);

            Color cloudsDawn = config != null ? config.cloudsTintDawn : new Color(1.0f, 0.82f, 0.76f, 1f);
            Color cloudsDay = config != null ? config.cloudsTintDay : Color.white;
            Color cloudsDusk = config != null ? config.cloudsTintDusk : new Color(1.0f, 0.65f, 0.45f, 1f);
            Color cloudsNight = config != null ? config.cloudsTintNight : new Color(0.28f, 0.32f, 0.44f, 1f);

            Color mountainsDawn = config != null ? config.mountainsTintDawn : new Color(0.90f, 0.75f, 0.78f, 1f);
            Color mountainsDay = config != null ? config.mountainsTintDay : Color.white;
            Color mountainsDusk = config != null ? config.mountainsTintDusk : new Color(0.70f, 0.45f, 0.42f, 1f);
            Color mountainsNight = config != null ? config.mountainsTintNight : new Color(0.16f, 0.18f, 0.28f, 1f);

            Color hullDawn = config != null ? config.shipHullTintDawn : new Color(1.0f, 0.94f, 0.88f, 1f);
            Color hullDay = config != null ? config.shipHullTintDay : Color.white;
            Color hullDusk = config != null ? config.shipHullTintDusk : new Color(0.96f, 0.80f, 0.70f, 1f);
            Color hullNight = config != null ? config.shipHullTintNight : new Color(0.50f, 0.55f, 0.68f, 1f);

            Color builtNight = config != null ? config.builtRoomNightTint : new Color(1.0f, 0.98f, 0.92f, 1f);
            Color unbuiltNight = config != null ? config.unbuiltRoomNightTint : new Color(0.55f, 0.60f, 0.72f, 1f);

            SolarLayerTints result = new SolarLayerTints();

            if (h >= NightToDawnStartHour && h < DawnPeakHour)
            {
                // Transición Noche -> Amanecer
                float t = Mathf.InverseLerp(NightToDawnStartHour, DawnPeakHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                result.skyTint = Color.Lerp(skyNight, skyDawn, s);
                result.cloudsTint = Color.Lerp(cloudsNight, cloudsDawn, s);
                result.mountainsTint = Color.Lerp(mountainsNight, mountainsDawn, s);
                result.shipHullTint = Color.Lerp(hullNight, hullDawn, s);
                result.builtRoomTint = Color.Lerp(builtNight, Color.white, s);
                result.unbuiltRoomTint = Color.Lerp(unbuiltNight, Color.white, s);
            }
            else if (h >= DawnPeakHour && h < DawnToDayEndHour)
            {
                // Transición Amanecer -> Día pleno
                float t = Mathf.InverseLerp(DawnPeakHour, DawnToDayEndHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                result.skyTint = Color.Lerp(skyDawn, skyDay, s);
                result.cloudsTint = Color.Lerp(cloudsDawn, cloudsDay, s);
                result.mountainsTint = Color.Lerp(mountainsDawn, mountainsDay, s);
                result.shipHullTint = Color.Lerp(hullDawn, hullDay, s);
                result.builtRoomTint = Color.white;
                result.unbuiltRoomTint = Color.white;
            }
            else if (h >= DawnToDayEndHour && h < DayToDuskStartHour)
            {
                // Día pleno
                result.skyTint = skyDay;
                result.cloudsTint = cloudsDay;
                result.mountainsTint = mountainsDay;
                result.shipHullTint = hullDay;
                result.builtRoomTint = Color.white;
                result.unbuiltRoomTint = Color.white;
            }
            else if (h >= DayToDuskStartHour && h < DuskPeakHour)
            {
                // Transición Día -> Atardecer
                float t = Mathf.InverseLerp(DayToDuskStartHour, DuskPeakHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                result.skyTint = Color.Lerp(skyDay, skyDusk, s);
                result.cloudsTint = Color.Lerp(cloudsDay, cloudsDusk, s);
                result.mountainsTint = Color.Lerp(mountainsDay, mountainsDusk, s);
                result.shipHullTint = Color.Lerp(hullDay, hullDusk, s);
                result.builtRoomTint = Color.white;
                result.unbuiltRoomTint = Color.white;
            }
            else if (h >= DuskPeakHour && h < DuskToNightEndHour)
            {
                // Transición Atardecer -> Noche
                float t = Mathf.InverseLerp(DuskPeakHour, DuskToNightEndHour, h);
                float s = Mathf.SmoothStep(0f, 1f, t);

                result.skyTint = Color.Lerp(skyDusk, skyNight, s);
                result.cloudsTint = Color.Lerp(cloudsDusk, cloudsNight, s);
                result.mountainsTint = Color.Lerp(mountainsDusk, mountainsNight, s);
                result.shipHullTint = Color.Lerp(hullDusk, hullNight, s);
                result.builtRoomTint = Color.Lerp(Color.white, builtNight, s);
                result.unbuiltRoomTint = Color.Lerp(Color.white, unbuiltNight, s);
            }
            else
            {
                // Noche cerrada (21:30 a 04:30)
                result.skyTint = skyNight;
                result.cloudsTint = cloudsNight;
                result.mountainsTint = mountainsNight;
                result.shipHullTint = hullNight;
                result.builtRoomTint = builtNight;
                result.unbuiltRoomTint = unbuiltNight;
            }

            return result;
        }
    }
}
