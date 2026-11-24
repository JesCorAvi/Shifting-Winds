using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private const int MaxHunters = 2;
        private VisualElement harpoonHuntLayer;
        private readonly Image[] huntPreyElements = new Image[MaxHunters];
        private readonly LeafcutterAntRigElement[] huntPreyRigs = new LeafcutterAntRigElement[MaxHunters];
        private readonly Image[] huntSpearElements = new Image[MaxHunters];
        private readonly VisualElement[] huntRopeElements = new VisualElement[MaxHunters];
        private readonly List<VisualElement>[] huntTrajectoryDots = new List<VisualElement>[MaxHunters];
        private readonly List<VisualElement>[] huntRopeFallbackSegments = new List<VisualElement>[MaxHunters];

        private readonly Vector2[] currentRopeStarts = new Vector2[MaxHunters];
        private readonly Vector2[] currentRopeEnds = new Vector2[MaxHunters];
        private readonly Vector2[] currentRopeCtrls = new Vector2[MaxHunters];
        private readonly bool[] isRopeVisibles = new bool[MaxHunters];

        private readonly List<VisualElement> splashRingPool = new List<VisualElement>();
        private readonly List<VisualElement> impactSparkPool = new List<VisualElement>();
        private readonly List<VisualElement> dropletParticlePool = new List<VisualElement>();

        private float sparksLifeTimer = 0f;
        private Vector2 sparksOrigin = Vector2.zero;
        private readonly Vector2[] sparkVelocities = new Vector2[8];

        private float splashLifeTimer = 0f;
        private Vector2 splashOrigin = Vector2.zero;
        private readonly Vector2[] dropletVelocities = new Vector2[10];

        private float hitStopTimer = 0f;
        private float screenShakeTimer = 0f;
        private float screenShakeStrength = 0f;
        private Vector2 screenShakeOffset = Vector2.zero;

        private void InitializeHarpoonHuntEffects()
        {
            if (shipElement == null) return;

            harpoonHuntLayer = shipElement.Q<VisualElement>("harpoon-hunt-layer");
            if (harpoonHuntLayer == null)
            {
                harpoonHuntLayer = new VisualElement { name = "harpoon-hunt-layer" };
                harpoonHuntLayer.AddToClassList("layer");
                harpoonHuntLayer.pickingMode = PickingMode.Ignore;
                shipElement.Add(harpoonHuntLayer);
            }
            harpoonHuntLayer.Clear();

            // Elementos individuales para cada cazador (0: proa, 1: cubierta media)
            for (int h = 0; h < MaxHunters; h++)
            {
                int hunterIdx = h;

                // 1. Elemento de presa abatida / arrastrada (Rig procedural articulado y fallback estático)
                huntPreyRigs[h] = new LeafcutterAntRigElement { name = $"hunt-prey-rig-{h}" };
                huntPreyRigs[h].pickingMode = PickingMode.Ignore;
                huntPreyRigs[h].style.position = Position.Absolute;
                huntPreyRigs[h].style.display = DisplayStyle.None;
                harpoonHuntLayer.Add(huntPreyRigs[h]);

                huntPreyElements[h] = new Image { name = $"hunt-prey-{h}" };
                huntPreyElements[h].AddToClassList("hunt-prey");
                huntPreyElements[h].pickingMode = PickingMode.Ignore;
                huntPreyElements[h].style.position = Position.Absolute;
                huntPreyElements[h].style.display = DisplayStyle.None;
                harpoonHuntLayer.Add(huntPreyElements[h]);

                // 2. Proyectil del arpón
                huntSpearElements[h] = new Image { name = $"hunt-spear-{h}" };
                huntSpearElements[h].AddToClassList("hunt-spear");
                huntSpearElements[h].pickingMode = PickingMode.Ignore;
                huntSpearElements[h].style.position = Position.Absolute;
                huntSpearElements[h].style.width = 56f;
                huntSpearElements[h].style.height = 14f;
                huntSpearElements[h].style.transformOrigin = new TransformOrigin(Length.Percent(80), Length.Percent(50));
                huntSpearElements[h].sprite = HarpoonSpriteGenerator.HarpoonSprite;
                huntSpearElements[h].style.display = DisplayStyle.None;
                harpoonHuntLayer.Add(huntSpearElements[h]);

                // 3. Cuerda vectorial propia
                VisualElement rope = new VisualElement { name = $"hunt-rope-{h}" };
                rope.pickingMode = PickingMode.Ignore;
                rope.style.position = Position.Absolute;
                rope.style.left = 0;
                rope.style.top = 0;
                rope.style.width = Length.Percent(100);
                rope.style.height = Length.Percent(100);
                rope.generateVisualContent += (mgc) => OnGenerateHarpoonRopeForHunter(mgc, hunterIdx);
                harpoonHuntLayer.Add(rope);
                huntRopeElements[h] = rope;

                // Segmentos fallback
                huntRopeFallbackSegments[h] = new List<VisualElement>();
                for (int s = 0; s < 4; s++)
                {
                    VisualElement seg = new VisualElement();
                    seg.style.position = Position.Absolute;
                    seg.style.height = 2.5f;
                    seg.style.backgroundColor = new Color(0.85f, 0.74f, 0.55f, 0.95f);
                    seg.style.transformOrigin = new TransformOrigin(Length.Percent(0), Length.Percent(50));
                    seg.pickingMode = PickingMode.Ignore;
                    seg.style.display = DisplayStyle.None;
                    harpoonHuntLayer.Add(seg);
                    huntRopeFallbackSegments[h].Add(seg);
                }

                // 4. Puntos de la parábola de trayectoria tenue
                huntTrajectoryDots[h] = new List<VisualElement>();
                for (int d = 0; d < 9; d++)
                {
                    VisualElement dot = new VisualElement();
                    dot.style.position = Position.Absolute;
                    dot.style.width = 4f;
                    dot.style.height = 4f;
                    dot.style.borderTopLeftRadius = 2f;
                    dot.style.borderTopRightRadius = 2f;
                    dot.style.borderBottomLeftRadius = 2f;
                    dot.style.borderBottomRightRadius = 2f;
                    dot.style.backgroundColor = new Color(1f, 0.9f, 0.6f, 0.65f);
                    dot.pickingMode = PickingMode.Ignore;
                    dot.style.display = DisplayStyle.None;
                    harpoonHuntLayer.Add(dot);
                    huntTrajectoryDots[h].Add(dot);
                }
            }

            // 5. Pool común de partículas de salpicadura y ondas
            splashRingPool.Clear();
            for (int i = 0; i < 6; i++)
            {
                Image ring = new Image();
                ring.sprite = HarpoonSpriteGenerator.SplashRing;
                ring.style.position = Position.Absolute;
                ring.style.width = 32f;
                ring.style.height = 32f;
                ring.pickingMode = PickingMode.Ignore;
                ring.style.display = DisplayStyle.None;
                harpoonHuntLayer.Add(ring);
                splashRingPool.Add(ring);
            }

            // 6. Pool común de destellos de impacto (sparks)
            impactSparkPool.Clear();
            for (int i = 0; i < 8; i++)
            {
                Image spark = new Image();
                spark.sprite = HarpoonSpriteGenerator.ImpactStarburst;
                spark.style.position = Position.Absolute;
                spark.style.width = 24f;
                spark.style.height = 24f;
                spark.pickingMode = PickingMode.Ignore;
                spark.style.display = DisplayStyle.None;
                harpoonHuntLayer.Add(spark);
                impactSparkPool.Add(spark);
            }

            // 7. Pool común de gotas de agua / nubes
            dropletParticlePool.Clear();
            for (int i = 0; i < 10; i++)
            {
                Image drop = new Image();
                drop.sprite = HarpoonSpriteGenerator.DropletParticle;
                drop.style.position = Position.Absolute;
                drop.style.width = 12f;
                drop.style.height = 12f;
                drop.pickingMode = PickingMode.Ignore;
                drop.style.display = DisplayStyle.None;
                harpoonHuntLayer.Add(drop);
                dropletParticlePool.Add(drop);
            }

            ClearHarpoonHuntVisuals();
        }

        private void OnGenerateHarpoonRopeForHunter(MeshGenerationContext mgc, int h)
        {
            if (h < 0 || h >= MaxHunters || !isRopeVisibles[h]) return;

            var painter = mgc.painter2D;
            painter.strokeColor = new Color(0.88f, 0.78f, 0.60f, 0.95f);
            painter.lineWidth = 2.5f;
            painter.lineCap = LineCap.Round;
            painter.lineJoin = LineJoin.Round;

            painter.BeginPath();
            painter.MoveTo(currentRopeStarts[h]);
            painter.QuadraticCurveTo(currentRopeCtrls[h], currentRopeEnds[h]);
            painter.Stroke();
        }

        private void UpdateHarpoonRope(int h, Vector2 start, Vector2 end, float tension, float sagAmount)
        {
            if (h < 0 || h >= MaxHunters) return;

            currentRopeStarts[h] = start;
            currentRopeEnds[h] = end;
            isRopeVisibles[h] = true;

            Vector2 mid = (start + end) * 0.5f;
            mid.y += Mathf.Lerp(sagAmount, 0f, tension);
            currentRopeCtrls[h] = mid;

            huntRopeElements[h]?.MarkDirtyRepaint();

            if (huntRopeFallbackSegments[h] != null && huntRopeFallbackSegments[h].Count >= 2)
            {
                Vector2 p0 = start;
                Vector2 p1 = Vector2.Lerp(start, mid, 0.5f);
                Vector2 p2 = Vector2.Lerp(mid, end, 0.5f);
                Vector2 p3 = end;

                SetSegmentLine(huntRopeFallbackSegments[h][0], p0, p1);
                SetSegmentLine(huntRopeFallbackSegments[h][1], p1, mid);
                if (huntRopeFallbackSegments[h].Count >= 4)
                {
                    SetSegmentLine(huntRopeFallbackSegments[h][2], mid, p2);
                    SetSegmentLine(huntRopeFallbackSegments[h][3], p2, p3);
                }
            }
        }

        private static void SetSegmentLine(VisualElement seg, Vector2 a, Vector2 b)
        {
            Vector2 d = b - a;
            seg.style.left = a.x;
            seg.style.top = a.y;
            seg.style.width = d.magnitude;
            seg.style.rotate = new Rotate(Angle.Degrees(Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg));
            seg.style.display = DisplayStyle.Flex;
        }

        private void HideHarpoonRope(int h)
        {
            if (h < 0 || h >= MaxHunters) return;
            isRopeVisibles[h] = false;
            huntRopeElements[h]?.MarkDirtyRepaint();
            if (huntRopeFallbackSegments[h] != null)
            {
                for (int i = 0; i < huntRopeFallbackSegments[h].Count; i++)
                    huntRopeFallbackSegments[h][i].style.display = DisplayStyle.None;
            }
        }

        private void RenderTrajectoryPreview(int h, Vector2 origin, Vector2 target, float launchSpeed, float gravity, float wind, float jitter)
        {
            if (h < 0 || h >= MaxHunters || huntTrajectoryDots[h] == null) return;

            Vector2 delta = target - origin;
            float dist = delta.magnitude;
            float totalTime = Mathf.Max(0.1f, dist / launchSpeed);

            float neededVx = (delta.x - 0.5f * wind * totalTime * totalTime) / totalTime;
            float neededVy = (delta.y - 0.5f * gravity * totalTime * totalTime) / totalTime;
            Vector2 v0 = new Vector2(neededVx, neededVy).normalized * launchSpeed;

            float radJitter = jitter * Mathf.Deg2Rad;
            float cosJ = Mathf.Cos(radJitter);
            float sinJ = Mathf.Sin(radJitter);
            v0 = new Vector2(v0.x * cosJ - v0.y * sinJ, v0.x * sinJ + v0.y * cosJ);

            int count = huntTrajectoryDots[h].Count;
            for (int i = 0; i < count; i++)
            {
                float t = ((i + 1) / (float)(count + 1)) * totalTime;
                float x = origin.x + v0.x * t + 0.5f * wind * t * t;
                float y = origin.y + v0.y * t + 0.5f * gravity * t * t;

                VisualElement dot = huntTrajectoryDots[h][i];
                dot.style.left = x - 2f;
                dot.style.top = y - 2f;
                dot.style.opacity = Mathf.Lerp(0.85f, 0.25f, (float)i / count);
                dot.style.display = DisplayStyle.Flex;
            }
        }

        private void HideTrajectoryPreview(int h)
        {
            if (h < 0 || h >= MaxHunters || huntTrajectoryDots[h] == null) return;
            for (int i = 0; i < huntTrajectoryDots[h].Count; i++)
                huntTrajectoryDots[h][i].style.display = DisplayStyle.None;
        }

        private void RenderHarpoonKitOnToken(CrewTokenUI token, float angle, float progress, Vector2 targetShipPos, float now, bool isDeckView)
        {
            if (token == null) return;
            token.FishingContainer.style.display = DisplayStyle.Flex;
            token.FishingRod.style.display = DisplayStyle.Flex;

            float handX = 38f;
            float handY = 42f;
            float launcherLen = isDeckView ? 46f : 38f;

            token.FishingRod.style.left = handX;
            token.FishingRod.style.top = handY;
            token.FishingRod.style.width = launcherLen;
            token.FishingRod.style.height = 12f;
            token.FishingRod.style.backgroundImage = new StyleBackground(HarpoonSpriteGenerator.HarpoonSprite);
            token.FishingRod.style.backgroundColor = Color.clear;
            token.FishingRod.style.transformOrigin = new TransformOrigin(Length.Percent(0), Length.Percent(50));
            token.FishingRod.style.rotate = new Rotate(Angle.Degrees(angle));

            token.FishingLine.style.display = DisplayStyle.None;
            token.FishingHook.style.display = DisplayStyle.None;
            if (token.FishingLineSub != null) token.FishingLineSub.style.display = DisplayStyle.None;
        }

        private void TriggerHitStop(float duration)
        {
            hitStopTimer = duration;
        }

        private void TriggerScreenShake(float intensity, float duration = 0.28f)
        {
            screenShakeStrength = intensity;
            screenShakeTimer = duration;
        }

        private void UpdateScreenShake(float dt)
        {
            if (screenShakeTimer > 0f)
            {
                screenShakeTimer -= dt;
                float decay = Mathf.Clamp01(screenShakeTimer / 0.28f);
                float offsetX = (Mathf.PerlinNoise(Time.time * 35f, 0f) * 2f - 1f) * screenShakeStrength * decay;
                float offsetY = (Mathf.PerlinNoise(0f, Time.time * 35f) * 2f - 1f) * screenShakeStrength * decay;
                screenShakeOffset = new Vector2(offsetX, offsetY);

                if (shipElement != null)
                {
                    shipElement.style.translate = new Translate(screenShakeOffset.x, screenShakeOffset.y);
                }
            }
            else if (screenShakeOffset != Vector2.zero)
            {
                screenShakeOffset = Vector2.zero;
                if (shipElement != null)
                    shipElement.style.translate = new Translate(0f, 0f);
            }
        }

        private void SpawnSplashEffect(Vector2 cloudPos)
        {
            splashOrigin = cloudPos;
            splashLifeTimer = 0.65f;

            for (int i = 0; i < splashRingPool.Count; i++)
            {
                VisualElement ring = splashRingPool[i];
                ring.style.display = DisplayStyle.Flex;
                float spread = (i - splashRingPool.Count * 0.5f) * 14f;
                ring.style.left = cloudPos.x - 16f + spread;
                ring.style.top = cloudPos.y - 16f;
                ring.style.scale = new Scale(new Vector2(0.6f + i * 0.3f, 0.4f + i * 0.18f));
                ring.style.opacity = 0.9f;
            }

            for (int j = 0; j < dropletParticlePool.Count; j++)
            {
                VisualElement drop = dropletParticlePool[j];
                drop.style.display = DisplayStyle.Flex;
                float angle = (j / (float)dropletParticlePool.Count) * Mathf.PI;
                float speed = UnityEngine.Random.Range(35f, 75f);
                dropletVelocities[j] = new Vector2(Mathf.Cos(angle) * speed, -Mathf.Sin(angle) * speed);
                drop.style.left = cloudPos.x - 6f;
                drop.style.top = cloudPos.y - 6f;
                drop.style.opacity = 0.85f;
                drop.style.scale = new Scale(new Vector2(1f, 1f));
            }
        }

        private void SpawnImpactSparks(Vector2 impactPos)
        {
            sparksOrigin = impactPos;
            sparksLifeTimer = 0.45f;

            for (int i = 0; i < impactSparkPool.Count; i++)
            {
                VisualElement spark = impactSparkPool[i];
                spark.style.display = DisplayStyle.Flex;
                spark.style.opacity = 1f;

                float angle = (i / (float)impactSparkPool.Count) * Mathf.PI * 2f;
                float speed = UnityEngine.Random.Range(45f, 95f);
                sparkVelocities[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;

                spark.style.left = impactPos.x - 12f;
                spark.style.top = impactPos.y - 12f;
                spark.style.rotate = new Rotate(Angle.Degrees(angle * Mathf.Rad2Deg));
                spark.style.scale = new Scale(new Vector2(1.2f, 1.2f));
            }
        }

        private void UpdateHarpoonParticles(float dt)
        {
            // 1. Chispas de impacto con desvanecimiento progresivo
            if (sparksLifeTimer > 0f)
            {
                sparksLifeTimer -= dt;
                float progress = 1f - Mathf.Clamp01(sparksLifeTimer / 0.45f);

                for (int i = 0; i < impactSparkPool.Count; i++)
                {
                    VisualElement spark = impactSparkPool[i];
                    if (sparksLifeTimer <= 0f)
                    {
                        spark.style.display = DisplayStyle.None;
                    }
                    else
                    {
                        Vector2 curPos = sparksOrigin + sparkVelocities[i] * progress;
                        spark.style.left = curPos.x - 12f;
                        spark.style.top = curPos.y - 12f;
                        spark.style.opacity = Mathf.Clamp01(1f - progress * 1.35f);
                        float sc = Mathf.Lerp(1.2f, 0.3f, progress);
                        spark.style.scale = new Scale(new Vector2(sc, sc));
                    }
                }
            }

            // 2. Ondas y gotas de salpicadura de agua/nubes
            if (splashLifeTimer > 0f)
            {
                splashLifeTimer -= dt;
                float progress = 1f - Mathf.Clamp01(splashLifeTimer / 0.65f);

                for (int i = 0; i < splashRingPool.Count; i++)
                {
                    VisualElement ring = splashRingPool[i];
                    if (splashLifeTimer <= 0f)
                    {
                        ring.style.display = DisplayStyle.None;
                    }
                    else
                    {
                        float spread = (i - splashRingPool.Count * 0.5f) * (14f + progress * 20f);
                        ring.style.left = splashOrigin.x - 16f + spread;
                        ring.style.top = splashOrigin.y - 16f + progress * 8f;
                        float scX = (0.6f + i * 0.3f) * (1f + progress * 0.8f);
                        float scY = (0.4f + i * 0.18f) * (1f + progress * 0.5f);
                        ring.style.scale = new Scale(new Vector2(scX, scY));
                        ring.style.opacity = Mathf.Clamp01(0.9f * (1f - progress * 1.2f));
                    }
                }

                for (int j = 0; j < dropletParticlePool.Count; j++)
                {
                    VisualElement drop = dropletParticlePool[j];
                    if (splashLifeTimer <= 0f)
                    {
                        drop.style.display = DisplayStyle.None;
                    }
                    else
                    {
                        Vector2 vel = dropletVelocities[j];
                        float dropX = splashOrigin.x + vel.x * progress;
                        float dropY = splashOrigin.y + vel.y * progress + 0.5f * 200f * progress * progress;
                        drop.style.left = dropX - 6f;
                        drop.style.top = dropY - 6f;
                        drop.style.opacity = Mathf.Clamp01(0.85f * (1f - progress * 1.15f));
                    }
                }
            }
        }

        private void ClearHarpoonVisualsForHunter(int h)
        {
            if (h < 0 || h >= MaxHunters) return;
            if (huntPreyRigs[h] != null) huntPreyRigs[h].style.display = DisplayStyle.None;
            if (huntPreyElements[h] != null) huntPreyElements[h].style.display = DisplayStyle.None;
            if (huntSpearElements[h] != null) huntSpearElements[h].style.display = DisplayStyle.None;
            HideHarpoonRope(h);
            HideTrajectoryPreview(h);

            if (activeHunts.Count <= 1)
            {
                sparksLifeTimer = 0f;
                splashLifeTimer = 0f;
                for (int i = 0; i < impactSparkPool.Count; i++) impactSparkPool[i].style.display = DisplayStyle.None;
                for (int i = 0; i < splashRingPool.Count; i++) splashRingPool[i].style.display = DisplayStyle.None;
                for (int i = 0; i < dropletParticlePool.Count; i++) dropletParticlePool[i].style.display = DisplayStyle.None;
            }
        }

        private void ClearHarpoonHuntVisuals()
        {
            for (int h = 0; h < MaxHunters; h++)
                ClearHarpoonVisualsForHunter(h);

            sparksLifeTimer = 0f;
            splashLifeTimer = 0f;
            for (int i = 0; i < splashRingPool.Count; i++) splashRingPool[i].style.display = DisplayStyle.None;
            for (int i = 0; i < impactSparkPool.Count; i++) impactSparkPool[i].style.display = DisplayStyle.None;
            for (int i = 0; i < dropletParticlePool.Count; i++) dropletParticlePool[i].style.display = DisplayStyle.None;

            if (shipElement != null) shipElement.style.translate = new Translate(0f, 0f);
            screenShakeOffset = Vector2.zero;
            screenShakeTimer = 0f;
        }
    }
}
