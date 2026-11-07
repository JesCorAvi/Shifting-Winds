using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Vínculo entre dos tripulantes. La afinidad va de -100 (rivales) a +100
    /// (amigos íntimos) y sube o baja al compartir sala según sus rasgos.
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

        public bool IsFriend(float threshold)
        {
            return Affinity >= threshold;
        }

        public bool IsRival(float threshold)
        {
            return Affinity <= threshold;
        }
    }
}
