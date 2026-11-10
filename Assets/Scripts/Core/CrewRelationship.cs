using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Los 5 estados de relación en la escala bipolar de afinidad y convivencia (Estilo RDR2).
    /// Enemigos (izquierda, muy malo) <-> Rivalidad <-> Neutral <-> Amistad <-> Amor (derecha, muy bueno).
    /// </summary>
    public enum RelationshipTier
    {
        Enemies,     // Muy malo (ej. <= -50)
        Rivalry,     // Malo (ej. <= -15)
        Neutral,     // Neutro (punto medio inicial)
        Friendship,  // Bueno (ej. >= +15)
        Love         // Muy bueno (ej. >= +50)
    }

    /// <summary>
    /// Vínculo entre dos tripulantes. La afinidad va de -100 (enemigos acérrimos) a +100
    /// (amor verdadero) con el centro en 0 (neutral).
    /// </summary>
    public class CrewRelationship
    {
        public CrewMember A;
        public CrewMember B;
        public float Affinity;

        public CrewRelationship(CrewMember a, CrewMember b)
        {
            A = a;
            B = b;
            Affinity = 0f;
        }

        public bool Involves(CrewMember crew)
        {
            return crew != null && (A == crew || B == crew);
        }

        public CrewMember Other(CrewMember crew)
        {
            if (A == crew)
                return B;
            if (B == crew)
                return A;
            return null;
        }

        /// <summary>
        /// Evalúa el estado actual de la relación según los umbrales de GameConfig.
        /// </summary>
        public RelationshipTier GetTier(GameConfig config)
        {
            float loveTh = config != null ? config.loveThreshold : 50f;
            float friendTh = config != null ? config.friendThreshold : 15f;
            float rivalTh = config != null ? config.rivalThreshold : -15f;
            float enemyTh = config != null ? config.enemyThreshold : -50f;

            if (Affinity >= loveTh)
                return RelationshipTier.Love;
            if (Affinity >= friendTh)
                return RelationshipTier.Friendship;
            if (Affinity <= enemyTh)
                return RelationshipTier.Enemies;
            if (Affinity <= rivalTh)
                return RelationshipTier.Rivalry;

            return RelationshipTier.Neutral;
        }

        public bool IsLove(GameConfig config) => GetTier(config) == RelationshipTier.Love;
        public bool IsFriend(GameConfig config) => GetTier(config) == RelationshipTier.Friendship;
        public bool IsNeutral(GameConfig config) => GetTier(config) == RelationshipTier.Neutral;
        public bool IsRival(GameConfig config) => GetTier(config) == RelationshipTier.Rivalry;
        public bool IsEnemies(GameConfig config) => GetTier(config) == RelationshipTier.Enemies;

        // Métodos legados por compatibilidad
        public bool IsFriend(float threshold) => Affinity >= threshold;
        public bool IsRival(float threshold) => Affinity <= threshold;
    }
}
