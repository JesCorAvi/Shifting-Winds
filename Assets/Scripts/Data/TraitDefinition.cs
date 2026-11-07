using UnityEngine;

namespace ShiftingWinds
{
    public enum TraitId
    {
        Manitas,
        Gymrat,
        Optimista,
        Pesimista,
        Impulsivo,
        Naturalista,
        Introvertido,
        Extrovertido,
        // Solo se usa en opciones de evento sin control de rasgo.
        // Se añade al final para no alterar los valores ya serializados.
        None
    }

    /// <summary>
    /// Rasgo de tripulante. Los efectos concretos viven en los sistemas;
    /// este asset solo aporta identidad, texto y arte sustituible.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Trait", fileName = "Trait")]
    public class TraitDefinition : ScriptableObject
    {
        public TraitId id;
        public string displayName;
        [TextArea(2, 5)] public string description;
        public Sprite icon;
        public Color color = new Color(0.85f, 0.85f, 0.85f, 1f);
    }
}
