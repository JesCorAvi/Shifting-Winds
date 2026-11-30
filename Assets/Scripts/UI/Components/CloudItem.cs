using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public class CloudItem
    {
        public VisualElement Element;
        public float X;
        public float Y;
        public float BaseSpeed;
        public float WavePhase;
        public float WaveAmp;
        public float Width;
        public float Height;
        public float ParallaxMult;
        public float TargetOpacity;
        public bool IsWindStreak;
        public bool IsForeground;
        public CloudCategory Category;
        public VisualElement ShadowElement;
        public float ShadowY;
    }
}
