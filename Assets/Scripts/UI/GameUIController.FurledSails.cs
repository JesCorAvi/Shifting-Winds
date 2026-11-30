using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Capa B del sistema de velas: renderizado procedural (o con sprites personalizados opcionales)
    /// de los 3 rollos de lona aferrada sobre los cables diagonales reales entre mástiles y bauprés.
    /// Sincronizada con el enrollado ascendente de la Capa A y con la iluminación circadiana del barco.
    /// </summary>
    public partial class GameUIController
    {
        private const int FurledRollCols = 24;
        private const int FurledRollVertexCount = (FurledRollCols + 1) * 2;
        private const int FurledRollIndexCount = FurledRollCols * 6;
        private const int FurledTexWidth = 512;
        private const int FurledTexHeight = 96;

        [Header("Sprites Opcionales de Velas Enrolladas")]
        [SerializeField] private Sprite customFurledSail1Sprite;
        [SerializeField] private Sprite customFurledSail2Sprite;
        [SerializeField] private Sprite customFurledSail3Sprite;

        [System.NonSerialized] private VisualElement shipFurledRoll3;
        [System.NonSerialized] private VisualElement shipFurledRoll2;
        [System.NonSerialized] private VisualElement shipFurledRoll1;
        [System.NonSerialized] private Texture2D proceduralFurledRollTex;
        [System.NonSerialized] private bool furledRollCallbacksBound = false;

        /// <summary>
        /// Crea o reenlaza los 3 VisualElements de rollo aferrado dentro de shipSailsLayer
        /// por encima de las mallas desplegadas para ocultar la línea de enrollado.
        /// </summary>
        private void InitFurledSails()
        {
            if (shipSailsLayer == null)
                return;

            shipFurledRoll3 = EnsureFurledRollElement(shipFurledRoll3, "ship-furled-roll-3");
            shipFurledRoll2 = EnsureFurledRollElement(shipFurledRoll2, "ship-furled-roll-2");
            shipFurledRoll1 = EnsureFurledRollElement(shipFurledRoll1, "ship-furled-roll-1");

            if (!furledRollCallbacksBound)
            {
                furledRollCallbacksBound = true;
                shipFurledRoll3.generateVisualContent += OnGenerateFurledRoll3;
                shipFurledRoll2.generateVisualContent += OnGenerateFurledRoll2;
                shipFurledRoll1.generateVisualContent += OnGenerateFurledRoll1;
            }

            MarkFurledSailsDirty();
        }

        private VisualElement EnsureFurledRollElement(VisualElement existing, string elementName)
        {
            VisualElement el = existing ?? shipSailsLayer.Q<VisualElement>(elementName);
            if (el == null)
            {
                el = new VisualElement { name = elementName };
                el.pickingMode = PickingMode.Ignore;
                el.style.position = Position.Absolute;
                el.style.left = 0;
                el.style.top = 0;
                el.style.width = Length.Percent(100);
                el.style.height = Length.Percent(100);
                shipSailsLayer.Add(el);
            }
            else
            {
                el.pickingMode = PickingMode.Ignore;
                el.BringToFront();
            }

            return el;
        }

        private void MarkFurledSailsDirty()
        {
            if (shipFurledRoll3 != null) shipFurledRoll3.MarkDirtyRepaint();
            if (shipFurledRoll2 != null) shipFurledRoll2.MarkDirtyRepaint();
            if (shipFurledRoll1 != null) shipFurledRoll1.MarkDirtyRepaint();
        }

        private void CleanupFurledSails()
        {
            if (proceduralFurledRollTex != null)
            {
                if (Application.isPlaying)
                    Destroy(proceduralFurledRollTex);
                else
                    DestroyImmediate(proceduralFurledRollTex);
                proceduralFurledRollTex = null;
            }
        }

        private Texture2D GetFurledRollTexture(int sailIndex)
        {
            Sprite custom = sailIndex == 1
                ? customFurledSail1Sprite
                : (sailIndex == 2 ? customFurledSail2Sprite : customFurledSail3Sprite);

            if (custom == null)
            {
                string resName = $"vela_{sailIndex}_enrollada";
                custom = Resources.Load<Sprite>(resName) ?? Resources.Load<Sprite>($"Sprites/Barco/{resName}");
            }

            if (custom != null && custom.texture != null)
                return custom.texture;

            return GetOrCreateProceduralFurledRollTexture();
        }

        /// <summary>
        /// Genera una sola textura cilíndrica de lona enrollada (#DDD6C7 / #9C9383 / #1E1A16)
        /// con 4 cinchas de cuerda oscura y extremos afilados.
        /// </summary>
        private Texture2D GetOrCreateProceduralFurledRollTexture()
        {
            if (proceduralFurledRollTex != null)
                return proceduralFurledRollTex;

            proceduralFurledRollTex = new Texture2D(FurledTexWidth, FurledTexHeight, TextureFormat.RGBA32, false)
            {
                name = "ProceduralFurledSailRoll",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color32[] pixels = new Color32[FurledTexWidth * FurledTexHeight];
            float[] strapCenters = { 0.18f, 0.39f, 0.61f, 0.82f };

            for (int x = 0; x < FurledTexWidth; x++)
            {
                float u = (float)x / (FurledTexWidth - 1);
                float baseProfile = Mathf.Pow(Mathf.Sin(u * Mathf.PI), 0.68f);

                float pinch = 1.0f;
                float strapHit = 0.0f;
                for (int s = 0; s < strapCenters.Length; s++)
                {
                    float du = Mathf.Abs(u - strapCenters[s]);
                    if (du < 0.04f)
                        pinch *= 1.0f - 0.14f * Mathf.Cos((du / 0.04f) * Mathf.PI * 0.5f);
                    if (du < 0.015f)
                        strapHit = Mathf.Max(strapHit, 1.0f - du / 0.015f);
                }

                float halfH = baseProfile * pinch * 0.88f;
                float crease = Mathf.Sin(u * 28.0f) * 0.03f;

                for (int y = 0; y < FurledTexHeight; y++)
                {
                    // En Texture2D, y = 0 es el borde inferior (-1) y y = H-1 el superior iluminado (+1)
                    float v = ((float)y / (FurledTexHeight - 1) - 0.5f) * 2.0f;
                    float av = Mathf.Abs(v);
                    if (halfH <= 0.03f || av > halfH + 0.05f)
                        continue;

                    float alpha = Mathf.Clamp01((halfH + 0.03f - av) / 0.05f);
                    if (alpha <= 0.01f)
                        continue;

                    float radialT = v / Mathf.Max(0.05f, halfH); // +1 luz superior, -1 sombra inferior
                    bool isBorder = (av > halfH - 0.12f) || (baseProfile < 0.15f);

                    byte r, g, b;
                    if (strapHit > 0.25f)
                    {
                        if (strapHit < 0.45f || isBorder)
                        {
                            r = 30; g = 26; b = 22; // Tinta #1E1A16
                        }
                        else
                        {
                            float light = Mathf.Clamp01((radialT + 1.0f) * 0.5f);
                            r = (byte)Mathf.RoundToInt(42f + 46f * light);
                            g = (byte)Mathf.RoundToInt(34f + 38f * light);
                            b = (byte)Mathf.RoundToInt(26f + 30f * light);
                        }
                    }
                    else if (isBorder)
                    {
                        r = 30; g = 26; b = 22; // Contorno #1E1A16
                    }
                    else
                    {
                        float shadeT = Mathf.Clamp01((radialT + 0.85f) / 1.75f + crease * (1.0f - Mathf.Abs(radialT)));
                        float topBoost = Mathf.Max(0f, radialT - 0.40f);
                        float rf = Mathf.Lerp(156f, 221f, shadeT) + topBoost * 14f; // #9C9383 -> #DDD6C7
                        float gf = Mathf.Lerp(147f, 214f, shadeT) + topBoost * 14f;
                        float bf = Mathf.Lerp(131f, 199f, shadeT) + topBoost * 12f;

                        if (Mathf.Abs(radialT + 0.25f) < 0.06f)
                        {
                            rf *= 0.88f; gf *= 0.88f; bf *= 0.88f;
                        }

                        r = (byte)Mathf.Clamp(Mathf.RoundToInt(rf), 0, 255);
                        g = (byte)Mathf.Clamp(Mathf.RoundToInt(gf), 0, 255);
                        b = (byte)Mathf.Clamp(Mathf.RoundToInt(bf), 0, 255);
                    }

                    pixels[y * FurledTexWidth + x] = new Color32(r, g, b, (byte)Mathf.RoundToInt(alpha * 255f));
                }
            }

            proceduralFurledRollTex.SetPixels32(pixels);
            proceduralFurledRollTex.Apply(false, false);
            return proceduralFurledRollTex;
        }

        private void OnGenerateFurledRoll3(MeshGenerationContext mgc)
        {
            GenerateFurledRollMesh(mgc, shipFurledRoll3, 3, Sail3Spec);
        }

        private void OnGenerateFurledRoll2(MeshGenerationContext mgc)
        {
            GenerateFurledRollMesh(mgc, shipFurledRoll2, 2, Sail2Spec);
        }

        private void OnGenerateFurledRoll1(MeshGenerationContext mgc)
        {
            GenerateFurledRollMesh(mgc, shipFurledRoll1, 1, Sail1Spec);
        }

        /// <summary>
        /// Dibuja el rollo cilíndrico aferrado estrictamente a lo largo de su cable real (CableStart -> CableEnd),
        /// creciendo progresivamente entre fold 0.15 y 1.0 con un leve asentamiento elástico final.
        /// </summary>
        private void GenerateFurledRollMesh(
            MeshGenerationContext mgc,
            VisualElement rollEl,
            int sailIndex,
            SailGeometrySpec spec)
        {
            if (mgc == null || currentSailsOpacity <= 0.005f)
                return;

            GetSailTransitionState(sailIndex, out float fold, out _, out _);
            if (fold <= 0.15f)
                return;

            Texture2D tex = GetFurledRollTexture(sailIndex);
            if (tex == null)
                return;

            float w = rollEl != null && !float.IsNaN(rollEl.resolvedStyle.width) && rollEl.resolvedStyle.width > 10f
                ? rollEl.resolvedStyle.width
                : (BaseShipArtWidth * Mathf.Max(0.01f, shipArtScale));
            float h = rollEl != null && !float.IsNaN(rollEl.resolvedStyle.height) && rollEl.resolvedStyle.height > 10f
                ? rollEl.resolvedStyle.height
                : (BaseShipArtHeight * Mathf.Max(0.01f, shipArtScale));

            float rollAppear = SmoothStepRange(0.15f, 0.30f, fold);
            float rollGrowth = SmoothStepRange(0.15f, 0.92f, fold);
            float settlePulse = fold > 0.88f
                ? 1.0f + Mathf.Sin(((fold - 0.88f) / 0.12f) * Mathf.PI) * 0.06f
                : 1.0f;

            float rollAlpha = currentSailsOpacity * rollAppear;
            if (rollAlpha <= 0.005f)
                return;

            Color tint = currentSailsTint * new Color(1f, 1f, 1f, rollAlpha);
            Vector2 p0 = new Vector2(spec.CableStartX * w, spec.CableStartY * h);
            Vector2 p1 = new Vector2(spec.CableEndX * w, spec.CableEndY * h);
            Vector2 dir = p1 - p0;
            float len = Mathf.Max(1f, dir.magnitude);
            Vector2 tang = dir / len;
            // Perpendicular hacia abajo-izquierda (tang.x > 0, tang.y > 0 -> (-tang.y, tang.x) apunta hacia +y/-x)
            Vector2 perpDown = new Vector2(-tang.y, tang.x);
            if (perpDown.y < 0f) perpDown = -perpDown;

            float fullHeightPx = spec.MaxFurledThickness * h * rollGrowth * settlePulse;
            float halfRadius = Mathf.Max(0.5f, fullHeightPx * 0.5f);
            // Desplaza ligeramente hacia abajo para que el borde superior entintado abrace el cable
            Vector2 centerOffset = perpDown * (halfRadius * 0.28f);

            MeshWriteData mwd = mgc.Allocate(FurledRollVertexCount, FurledRollIndexCount, tex);

            for (int c = 0; c <= FurledRollCols; c++)
            {
                float u = (float)c / FurledRollCols;
                Vector2 spine = Vector2.Lerp(p0, p1, u) + centerOffset;
                Vector2 topPos = spine - perpDown * halfRadius;
                Vector2 botPos = spine + perpDown * halfRadius;

                // En MeshWriteData, v = 1 es el borde superior de Texture2D (iluminado) y v = 0 el inferior (sombra)
                mwd.SetNextVertex(new Vertex
                {
                    position = new Vector3(topPos.x, topPos.y, Vertex.nearZ),
                    uv = new Vector2(u, 1.0f),
                    tint = tint
                });
                mwd.SetNextVertex(new Vertex
                {
                    position = new Vector3(botPos.x, botPos.y, Vertex.nearZ),
                    uv = new Vector2(u, 0.0f),
                    tint = tint
                });
            }

            for (ushort c = 0; c < FurledRollCols; c++)
            {
                ushort i0 = (ushort)(c * 2);
                ushort i1 = (ushort)(i0 + 2);
                ushort i2 = (ushort)(i0 + 1);
                ushort i3 = (ushort)(i0 + 3);

                mwd.SetNextIndex(i0);
                mwd.SetNextIndex(i1);
                mwd.SetNextIndex(i2);
                mwd.SetNextIndex(i2);
                mwd.SetNextIndex(i1);
                mwd.SetNextIndex(i3);
            }
        }
    }
}
