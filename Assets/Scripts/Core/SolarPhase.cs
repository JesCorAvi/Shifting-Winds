namespace ShiftingWinds
{
    /// <summary>
    /// Fases solares del ciclo circadiano de 24 horas.
    /// Define la iluminación atmosférica, horarios de descanso y comportamiento autónomo.
    /// </summary>
    public enum SolarPhase
    {
        Dawn,   // 05:00 - 08:00 (Amanecer / Salida del sol)
        Day,    // 08:00 - 18:00 (Pleno día / Navegación y trabajo estándar)
        Dusk,   // 18:00 - 22:00 (Atardecer / Ocaso)
        Night   // 22:00 - 05:00 (Noche cerrada / Descanso en camarotes)
    }
}
