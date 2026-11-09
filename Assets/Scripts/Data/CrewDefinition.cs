using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Ficha base de un tripulante. El retrato es una referencia sustituible
    /// por un asset dibujado a mano; si está vacío se usa el color + iniciales.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Crew Member", fileName = "Crew")]
    public class CrewDefinition : ScriptableObject
    {
        public string crewName = "Nombre";
        public string surname = "Apellido";

        [Header("Arte sustituible")]
        public Sprite portrait;
        [Tooltip("Sprite de cuerpo completo que se mueve por el barco. Si está vacío se usa el retrato.")]
        public Sprite characterSprite;
        public Color placeholderColor = new Color(0.78f, 0.62f, 0.45f, 1f);
        [Tooltip("Configuración modular de apariencia . Si está vacía se genera aleatoriamente.")]
        public CrewAppearance appearance;

        [Header("Atributos")]
        [Range(1, 10)] public int strength = 3;
        [Range(1, 10)] public int intelligence = 3;
        [Range(1, 10)] public int faith = 3;
        [Min(1)] public int maxHealth = 100;
        [Range(0, 100)] public int startingTrauma = 0;

        [Header("Rasgos")]
        public List<TraitDefinition> traits = new List<TraitDefinition>();

        public string FullName => $"{crewName} {surname}";
        public string Initials => string.IsNullOrEmpty(crewName) ? "?" : crewName.Substring(0, 1) + (string.IsNullOrEmpty(surname) ? "" : surname.Substring(0, 1));
    }
}
