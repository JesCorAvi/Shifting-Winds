using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Entrada individual de afinidad entre un par de rasgos.
    /// Un valor > 0 favorece interacciones positivas; < 0 genera fricción o roces.
    /// </summary>
    [System.Serializable]
    public class TraitPairEntry
    {
        public TraitId traitA;
        public TraitId traitB;
        [Range(-2f, 2f)]
        public float affinity;

        public TraitPairEntry() { }

        public TraitPairEntry(TraitId a, TraitId b, float val)
        {
            traitA = a;
            traitB = b;
            affinity = val;
        }
    }

    /// <summary>
    /// Matriz oculta de afinidad y compatibilidad entre rasgos.
    /// Define los pesos internos que modulan el azar cuando dos tripulantes interactúan.
    /// </summary>
    [CreateAssetMenu(menuName = "Shifting Winds/Matriz de Compatibilidad de Rasgos", fileName = "TraitCompatibilityMatrix")]
    public class TraitCompatibilityMatrix : ScriptableObject
    {
        [SerializeField]
        private List<TraitPairEntry> entries = new List<TraitPairEntry>();

        [NonSerialized]
        private Dictionary<long, float> lookupCache;

        private void OnEnable()
        {
            BuildCache();
        }

        public void BuildCache()
        {
            if (lookupCache == null)
                lookupCache = new Dictionary<long, float>();
            else
                lookupCache.Clear();

            if (entries == null)
                return;

            for (int i = 0; i < entries.Count; i++)
            {
                TraitPairEntry entry = entries[i];
                if (entry == null) continue;

                long key1 = MakeKey(entry.traitA, entry.traitB);
                long key2 = MakeKey(entry.traitB, entry.traitA);
                lookupCache[key1] = entry.affinity;
                lookupCache[key2] = entry.affinity;
            }
        }

        private static long MakeKey(TraitId a, TraitId b)
        {
            return ((long)(int)a << 32) | (uint)(int)b;
        }

        public float GetCompatibility(TraitId a, TraitId b)
        {
            if (a == TraitId.None || b == TraitId.None)
                return 0f;

            if (lookupCache == null || lookupCache.Count == 0)
                BuildCache();

            long key = MakeKey(a, b);
            if (lookupCache != null && lookupCache.TryGetValue(key, out float val))
                return val;

            return 0f;
        }

        public void SetCompatibility(TraitId a, TraitId b, float affinity, bool symmetric = true)
        {
            if (a == TraitId.None || b == TraitId.None)
                return;

            if (entries == null)
                entries = new List<TraitPairEntry>();

            TraitPairEntry existing = entries.Find(e =>
                e != null && ((e.traitA == a && e.traitB == b) || (symmetric && e.traitA == b && e.traitB == a)));

            if (existing != null)
            {
                existing.affinity = affinity;
            }
            else
            {
                entries.Add(new TraitPairEntry(a, b, affinity));
            }

            BuildCache();
        }

        public void Clear()
        {
            if (entries == null)
                entries = new List<TraitPairEntry>();
            entries.Clear();
            BuildCache();
        }

        public List<TraitPairEntry> Entries => entries;

        /// <summary>
        /// Evalúa la compatibilidad interna acumulada entre los rasgos de dos personajes.
        /// </summary>
        public float EvaluateSynergy(CrewMember a, CrewMember b)
        {
            if (a == null || b == null)
                return 0f;

            var traitsA = a.Traits;
            var traitsB = b.Traits;

            if (traitsA == null || traitsB == null || traitsA.Count == 0 || traitsB.Count == 0)
                return 0f;

            float total = 0f;
            for (int i = 0; i < traitsA.Count; i++)
            {
                TraitDefinition tA = traitsA[i];
                if (tA == null || tA.id == TraitId.None) continue;

                for (int j = 0; j < traitsB.Count; j++)
                {
                    TraitDefinition tB = traitsB[j];
                    if (tB == null || tB.id == TraitId.None) continue;

                    total += GetCompatibility(tA.id, tB.id);
                }
            }

            return total;
        }

        /// <summary>
        /// Configura presets balanceados y con personalidad para la química entre rasgos.
        /// </summary>
        public void SetDefaultCompatibilities()
        {
            Clear();

            // Personalidades sociales y opuestas
            SetCompatibility(TraitId.Extrovertido, TraitId.Extrovertido, 1.0f);   // Se animan mutuamente
            SetCompatibility(TraitId.Extrovertido, TraitId.Introvertido, -1.0f);  // El extrovertido agota al introvertido
            SetCompatibility(TraitId.Introvertido, TraitId.Introvertido, 0.8f);   // Respeto al silencio mutuo

            // Visión del mundo
            SetCompatibility(TraitId.Optimista, TraitId.Pesimista, -1.2f);        // Choque de actitudes
            SetCompatibility(TraitId.Optimista, TraitId.Optimista, 1.0f);         // Alegría compartida
            SetCompatibility(TraitId.Pesimista, TraitId.Pesimista, 0.5f);         // Compañeros de cinismo

            // Físicos / Trabajo
            SetCompatibility(TraitId.Gymrat, TraitId.Gymrat, 1.2f);               // Socios de gimnasio
            SetCompatibility(TraitId.Gymrat, TraitId.Manitas, 0.8f);              // Buena sinergia práctica
            SetCompatibility(TraitId.Manitas, TraitId.Manitas, 0.8f);             // Respeto técnico

            // Impulsivo y dinámicas
            SetCompatibility(TraitId.Impulsivo, TraitId.Introvertido, -0.8f);     // Caos excesivo para el introvertido
            SetCompatibility(TraitId.Impulsivo, TraitId.Extrovertido, 0.8f);      // Aventuras compartidas
            SetCompatibility(TraitId.Impulsivo, TraitId.Optimista, 0.6f);         // Positividad temeraria

            // Naturalista y Biología
            SetCompatibility(TraitId.Naturalista, TraitId.Naturalista, 1.0f);     // Amor común por la naturaleza
            SetCompatibility(TraitId.Naturalista, TraitId.Gymrat, 0.4f);          // Ejercicio al aire libre
            SetCompatibility(TraitId.Naturalista, TraitId.Pesimista, -0.4f);      // Desdén hacia la belleza natural
            SetCompatibility(TraitId.Naturalista, TraitId.Biologo, 1.1f);         // Pasión compartida por la vida
            SetCompatibility(TraitId.Biologo, TraitId.Cientifico, 1.0f);          // Método y curiosidad compartidos

            // Pares opuestos y dinámicas del PDF
            SetCompatibility(TraitId.Creyente, TraitId.Ateo, -1.0f);              // Choque filosófico/espiritual
            SetCompatibility(TraitId.Creyente, TraitId.Creyente, 0.9f);           // Fe compartida
            SetCompatibility(TraitId.Ateo, TraitId.Cientifico, 0.8f);             // Racionalismo compartido
            SetCompatibility(TraitId.Autoritario, TraitId.Progresista, -1.1f);    // Fricción de valores
            SetCompatibility(TraitId.Autoritario, TraitId.Impulsivo, -0.6f);      // Desobediencia choca con mando
            SetCompatibility(TraitId.Gymrat, TraitId.Perezoso, -0.9f);            // Ritmos opuestos de esfuerzo
            SetCompatibility(TraitId.Inmaduro, TraitId.Madurito, -0.7f);          // Brecha generacional
            SetCompatibility(TraitId.Nudista, TraitId.Introvertido, -0.7f);       // Incomodidad por espacio personal
            SetCompatibility(TraitId.Nudista, TraitId.Extrovertido, 0.6f);        // Naturalidad social
            SetCompatibility(TraitId.Filosofo, TraitId.Optimista, 0.5f);          // Reflexión constructiva
            SetCompatibility(TraitId.Canibal, TraitId.Creyente, -1.2f);           // Rechazo moral profundo

            BuildCache();
        }

        public void SetTomodachiDefaults() => SetDefaultCompatibilities();
    }
}
