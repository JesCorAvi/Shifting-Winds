using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private const float deckWalkBaselineOffsetY = 14f;

        [Header("Crew Visual Integration")]
        [SerializeField] private float crewWalkBobAmplitude = 2.4f;
        [SerializeField] private float crewAtmosphereTintStrength = 0.80f;
        [SerializeField] private bool showCrewNamesOnlyOnHover = true;

        public IReadOnlyList<CrewTokenUI> DebugCrewTokens => crewTokens;

        private Sprite cachedContactShadowSprite;
        private Texture2D cachedContactShadowTex;

        /// <summary>
        /// Genera de forma procedural en memoria una textura y sprite elíptico con caída suave
        /// (feathered) para la sombra de contacto bajo los pies de cada tripulante.
        /// </summary>
        public Sprite GetOrCreateContactShadowSprite()
        {
            if (cachedContactShadowSprite != null)
                return cachedContactShadowSprite;

            int w = 32;
            int h = 16;
            cachedContactShadowTex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "ProceduralCrewContactShadow"
            };

            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            Color[] pixels = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = (x - cx) / cx;
                    float dy = (y - cy) / cy;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    if (r >= 1f)
                    {
                        pixels[y * w + x] = Color.clear;
                    }
                    else
                    {
                        // Suavizado cuadrático no lineal para bordes difuminados y centro definido
                        float falloff = 1f - r * r;
                        float alpha = falloff * falloff * 0.85f;
                        pixels[y * w + x] = new Color(0.04f, 0.06f, 0.08f, alpha);
                    }
                }
            }

            cachedContactShadowTex.SetPixels(pixels);
            cachedContactShadowTex.Apply();

            cachedContactShadowSprite = Sprite.Create(
                cachedContactShadowTex,
                new Rect(0, 0, w, h),
                new Vector2(0.5f, 0.5f),
                100f
            );

            return cachedContactShadowSprite;
        }

        /// <summary>
        /// Aplica la sombra de contacto procedural a un token de tripulante y asegura sus propiedades.
        /// </summary>
        private void EnsureCrewTokenShadow(CrewTokenUI token)
        {
            if (token == null || token.Shadow == null) return;

            if (token.Shadow.style.backgroundImage.value.sprite == null)
            {
                Sprite shadowSp = GetOrCreateContactShadowSprite();
                token.Shadow.style.backgroundImage = new StyleBackground(shadowSp);
            }
            token.Shadow.pickingMode = PickingMode.Ignore;
        }

        /// <summary>
        /// Integra los cuerpos de la tripulación en el ciclo lumínico circadiano multicapa.
        /// Los tripulantes en cubierta y estaciones exteriores reciben el tinte del casco exterior.
        /// Los tripulantes dentro de las bahías interiores construidas reciben la luz cálida de las salas.
        /// Las etiquetas de nombre y badges de estado permanecen nítidos y sin teñir.
        /// </summary>
        public void ApplyCrewAtmosphericLighting(Color shipHullTint, Color builtRoomTint)
        {
            if (crewTokens == null || crewTokens.Count == 0) return;

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewTokenUI token = crewTokens[i];
                if (token == null || token.Character == null || token.Crew == null) continue;

                EnsureCrewTokenShadow(token);

                RoomState activeRoom = token.Crew.AssignedRoom ?? token.Crew.TargetRoom;
                bool isInterior = activeRoom != null && activeRoom.IsBuilt &&
                                  activeRoom.Type != RoomType.ExteriorHelm &&
                                  activeRoom.Type != RoomType.Mast &&
                                  activeRoom.Type != RoomType.CrowNest &&
                                  token.Crew.ActivityState != CrewActivityState.WalkingToStation;

                Color targetTint = isInterior ? builtRoomTint : shipHullTint;
                Color effectiveTint = Color.Lerp(Color.white, targetTint, crewAtmosphereTintStrength);
                token.Character.tintColor = effectiveTint;

                // Atenuación de sombra de contacto con la iluminación circadiana ambiental (más tenue de noche)
                if (token.Shadow != null)
                {
                    float luminance = (effectiveTint.r * 0.299f + effectiveTint.g * 0.587f + effectiveTint.b * 0.114f);
                    float ambientShadowAlpha = Mathf.Lerp(0.18f, 0.42f, luminance);
                    token.Shadow.style.opacity = ambientShadowAlpha;
                }
            }
        }

        /// <summary>
        /// Gestiona la visibilidad y anticolisión de las etiquetas de nombre de la tripulación.
        /// Soporta modo discreto por hover y desfasado vertical cuando dos tripulantes se cruzan.
        /// </summary>
        private void UpdateCrewNameLabels()
        {
            if (crewTokens == null || crewTokens.Count == 0) return;

            List<CrewTokenUI> visibleLabels = new List<CrewTokenUI>();

            for (int i = 0; i < crewTokens.Count; i++)
            {
                CrewTokenUI token = crewTokens[i];
                if (token == null || token.Name == null || token.Crew == null || token.Root.style.display == DisplayStyle.None)
                    continue;

                bool isSelected = controller != null && controller.SelectedCrew == token.Crew;
                bool shouldShow = !showCrewNamesOnlyOnHover || token.IsHovered || token.Pressed || isSelected;

                if (shouldShow)
                {
                    token.Name.style.display = DisplayStyle.Flex;
                    token.Name.style.top = -15f;
                    visibleLabels.Add(token);
                }
                else
                {
                    token.Name.style.display = DisplayStyle.None;
                }
            }

            // Anticolisión visual cuando dos tripulantes están muy cerca
            for (int i = 0; i < visibleLabels.Count; i++)
            {
                for (int j = i + 1; j < visibleLabels.Count; j++)
                {
                    CrewTokenUI a = visibleLabels[i];
                    CrewTokenUI b = visibleLabels[j];

                    float dx = Mathf.Abs(a.CurrentLeft - b.CurrentLeft);
                    float dy = Mathf.Abs(a.CurrentTop - b.CurrentTop);

                    if (dx < 36f && dy < 28f)
                    {
                        // Desfasar verticalmente la etiqueta del segundo tripulante más arriba
                        b.Name.style.top = -27f;
                    }
                }
            }
        }

        private enum ShipZone
        {
            Vigia,
            Quarterdeck,
            MainDeck,
            UpperFloor,
            LowerFloor
        }

        private static ShipZone ClassifyShipZone(Vector2 pos)
        {
            if (pos.y < 260f)
                return ShipZone.Vigia;
            if (pos.y < 540f && pos.x < 330f)
                return ShipZone.Quarterdeck;
            if (pos.y < 605f && pos.x >= 330f)
                return ShipZone.MainDeck;
            if (pos.y < 690f)
                return ShipZone.UpperFloor;
            return ShipZone.LowerFloor;
        }

        /// <summary>
        /// Traza una ruta de waypoints respetando la topología física del barco, escaleras verticales
        /// de acceso entre pisos y el escalón en rampa del alcázar de popa (quarterdeck).
        /// </summary>
        private void BuildShipPath(Vector2 from, Vector2 to, List<Vector2> path, float deckElevationShift)
        {
            path.Clear();
            float th = TokenSize.y;
            float stairsX = 570f;
            float deckY = (613f - th + deckWalkBaselineOffsetY) + deckElevationShift;
            float upperY = 645f;
            float lowerY = 730f;

            float qdeckX = 258f;
            float qdeckY = (545f - th + deckWalkBaselineOffsetY * 0.92f) + deckElevationShift;

            float mastX = 416f;
            float vigiaY = (225f - th) + deckElevationShift * 0.45f;

            ShipZone fz = ClassifyShipZone(from);
            ShipZone tz = ClassifyShipZone(to);

            if (fz == tz)
            {
                path.Add(to);
                return;
            }

            Vector2 curr = from;

            // 1. Salir de zonas elevadas especiales si se inicia en ellas
            if (fz == ShipZone.Vigia)
            {
                curr = new Vector2(mastX, deckY);
                path.Add(curr);
                fz = ShipZone.MainDeck;
            }
            else if (fz == ShipZone.Quarterdeck)
            {
                // Descenso fluido por los escalones del alcázar hacia la cubierta principal
                path.Add(new Vector2(qdeckX, qdeckY));
                path.Add(new Vector2(305f, Mathf.Lerp(deckY, qdeckY, 0.70f)));
                path.Add(new Vector2(335f, Mathf.Lerp(deckY, qdeckY, 0.35f)));
                curr = new Vector2(375f, deckY);
                path.Add(curr);
                fz = ShipZone.MainDeck;
            }

            // 2. Transición vertical entre pisos por el hueco central de escaleras
            if (fz != tz)
            {
                if (fz == ShipZone.MainDeck)
                {
                    if (tz == ShipZone.UpperFloor || tz == ShipZone.LowerFloor)
                    {
                        path.Add(new Vector2(stairsX, deckY));
                        float targetStairsY = (tz == ShipZone.UpperFloor) ? upperY : lowerY;
                        path.Add(new Vector2(stairsX, targetStairsY));
                        curr = new Vector2(stairsX, targetStairsY);
                        fz = tz;
                    }
                }
                else if (fz == ShipZone.UpperFloor)
                {
                    if (tz == ShipZone.MainDeck || tz == ShipZone.Quarterdeck || tz == ShipZone.Vigia)
                    {
                        path.Add(new Vector2(stairsX, upperY));
                        path.Add(new Vector2(stairsX, deckY));
                        curr = new Vector2(stairsX, deckY);
                        fz = ShipZone.MainDeck;
                    }
                    else if (tz == ShipZone.LowerFloor)
                    {
                        path.Add(new Vector2(stairsX, upperY));
                        path.Add(new Vector2(stairsX, lowerY));
                        curr = new Vector2(stairsX, lowerY);
                        fz = ShipZone.LowerFloor;
                    }
                }
                else if (fz == ShipZone.LowerFloor)
                {
                    if (tz == ShipZone.MainDeck || tz == ShipZone.Quarterdeck || tz == ShipZone.Vigia)
                    {
                        path.Add(new Vector2(stairsX, lowerY));
                        path.Add(new Vector2(stairsX, deckY));
                        curr = new Vector2(stairsX, deckY);
                        fz = ShipZone.MainDeck;
                    }
                    else if (tz == ShipZone.UpperFloor)
                    {
                        path.Add(new Vector2(stairsX, lowerY));
                        path.Add(new Vector2(stairsX, upperY));
                        curr = new Vector2(stairsX, upperY);
                        fz = ShipZone.UpperFloor;
                    }
                }
            }

            // 3. Entrar a zonas especiales elevadas si el destino está en ellas
            if (tz == ShipZone.Quarterdeck)
            {
                if (Mathf.Abs(curr.y - deckY) > 20f)
                    path.Add(new Vector2(stairsX, deckY));

                // Ascenso fluido por los escalones hacia el timón de popa
                path.Add(new Vector2(375f, deckY));
                path.Add(new Vector2(335f, Mathf.Lerp(deckY, qdeckY, 0.35f)));
                path.Add(new Vector2(305f, Mathf.Lerp(deckY, qdeckY, 0.70f)));
                path.Add(new Vector2(qdeckX, qdeckY));
            }
            else if (tz == ShipZone.Vigia)
            {
                if (Mathf.Abs(curr.y - deckY) > 20f)
                    path.Add(new Vector2(stairsX, deckY));
                path.Add(new Vector2(mastX, deckY));
                path.Add(new Vector2(mastX, vigiaY));
            }

            path.Add(to);
        }
    }
}
