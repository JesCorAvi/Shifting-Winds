using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Tabla editable de textos. El juego arranca en inglés; el asset permite
    /// añadir o corregir traducciones sin tocar los scripts de UI.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Localization", fileName = "Localization")]
    public class LocalizationDatabase : ScriptableObject
    {
        public List<LocalizationEntry> entries = new List<LocalizationEntry>();
    }
}
