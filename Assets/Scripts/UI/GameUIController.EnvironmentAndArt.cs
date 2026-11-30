using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        // Capas Desacopladas del Dirigible (Perspectiva 2.5D Picada)
        private VisualElement shipBalloon;
        private VisualElement shipInteriorHull;

        // Contenedor visual agrupado para arte del barco (casco + velas)
        private VisualElement shipArtContainer;
        private VisualElement shipHullLayer;

        [Header("Ajuste Visual del Arte del Barco (Casco + Velas)")]
        [Tooltip("Escala proporcional del contenedor de arte del barco (casco y velas agrupados) respecto al layout de salas fijas.")]
        [SerializeField] private float shipArtScale = 1.0f;

        [Tooltip("Desplazamiento horizontal (X) del contenedor de arte del barco en píxeles UI.")]
        [SerializeField] private float shipArtOffsetX = -553.5f;

        [Tooltip("Desplazamiento vertical (Y) del contenedor de arte del barco en píxeles UI.")]
        [SerializeField] private float shipArtOffsetY = -105.1f;

        private const float BaseShipArtWidth = 2003.34f;
        private const float BaseShipArtHeight = 1001.67f;

        private float lastShipArtScale = -1f;
        private float lastShipArtOffsetX = 99999f;
        private float lastShipArtOffsetY = 99999f;

        /// <summary>
        /// Aplica la escala y posición de desplazamiento al contenedor agrupado de arte del barco (casco + velas).
        /// </summary>
        public void ApplyShipArtTransform()
        {
            if (shipArtContainer == null) return;

            float scale = Mathf.Max(0.01f, shipArtScale);
            float w = BaseShipArtWidth * scale;
            float h = BaseShipArtHeight * scale;

            shipArtContainer.style.width = w;
            shipArtContainer.style.height = h;
            shipArtContainer.style.left = shipArtOffsetX;
            shipArtContainer.style.top = shipArtOffsetY;
        }

        /// <summary>
        /// Comprueba cambios en los parámetros del Inspector durante Play Mode para actualización reactiva al instante.
        /// </summary>
        public void CheckShipArtInspectorUpdate()
        {
            if (!Mathf.Approximately(shipArtScale, lastShipArtScale) ||
                !Mathf.Approximately(shipArtOffsetX, lastShipArtOffsetX) ||
                !Mathf.Approximately(shipArtOffsetY, lastShipArtOffsetY))
            {
                lastShipArtScale = shipArtScale;
                lastShipArtOffsetX = shipArtOffsetX;
                lastShipArtOffsetY = shipArtOffsetY;
                ApplyShipArtTransform();
            }
        }

        // Estaciones Exteriores (Timón, Mástil, Vigía)
        private VisualElement exteriorStationsLayer;
        private VisualElement stationHelm;
        private VisualElement stationMast;
        private VisualElement stationVigia;
        private VisualElement stationHelmBadge;
        private VisualElement stationMastBadge;
        private VisualElement stationVigiaBadge;
        private Label stationHelmCap;
        private Label stationMastCap;
        private Label stationVigiaCap;
        private Label stationHelmTitle;
        private Label stationMastTitle;
        private Label stationVigiaTitle;

        private bool initialSkyApplied;

        private static void SetBackgroundIfChanged(VisualElement el, Sprite sprite)
        {
            if (el == null) return;
            StyleBackground current = el.style.backgroundImage;
            if (sprite == null)
            {
                if (current.keyword != StyleKeyword.None)
                    el.style.backgroundImage = StyleKeyword.None;
                return;
            }
            if (current.keyword != StyleKeyword.None && current.value.sprite == sprite)
                return;
            el.style.backgroundImage = new StyleBackground(sprite);
        }

        private void ApplyLandscapeSprites()
        {
            if (database == null) return;

            if (!initialSkyApplied)
            {
                Sprite skyDay = AtmosphericTextureUtility.GetOrCreateNeutralSky(database.SkyDay);
                SetBackgroundIfChanged(skyBgTile0, skyDay);
                SetBackgroundIfChanged(skyBgTile1, skyDay);
                initialSkyApplied = true;
            }

            Sprite ocean = database.Ocean;
            SetBackgroundIfChanged(oceanTile0, ocean);
            SetBackgroundIfChanged(oceanTile1, ocean);

            Sprite midPrairie = database.GroundMidPrairie;
            SetBackgroundIfChanged(midPrairieTile0, midPrairie);
            SetBackgroundIfChanged(midPrairieTile1, midPrairie);

            Sprite m3 = database.Mountain3;
            SetBackgroundIfChanged(mountain3Tile0, m3);
            SetBackgroundIfChanged(mountain3Tile1, m3);

            Sprite m2 = database.Mountain2;
            SetBackgroundIfChanged(mountain2Tile0, m2);
            SetBackgroundIfChanged(mountain2Tile1, m2);

            Sprite m1 = database.Mountain1;
            SetBackgroundIfChanged(mountain1Tile0, m1);
            SetBackgroundIfChanged(mountain1Tile1, m1);

            Sprite mist = database.Mist;
            SetBackgroundIfChanged(mistTile0, mist);
            SetBackgroundIfChanged(mistTile1, mist);

            Sprite prairie = database.GroundPrairie;
            SetBackgroundIfChanged(skyForeTile0, prairie);
            SetBackgroundIfChanged(skyForeTile1, prairie);

            Sprite shadow = database.CloudGroundShadow;
            if (shadow != null)
            {
                SetBackgroundIfChanged(shipGroundShadow, shadow);

                if (cloudItems != null)
                {
                    for (int i = 0; i < cloudItems.Count; i++)
                    {
                        if (cloudItems[i] != null && cloudItems[i].ShadowElement != null)
                            SetBackgroundIfChanged(cloudItems[i].ShadowElement, shadow);
                    }
                }
            }
        }

        private void ApplyBackgroundArt()
        {
            if (controller != null && controller.State != null)
            {
                UpdateEnvironment(controller.State);
                return;
            }

            ApplyLandscapeSprites();

            VisualElement sky = root.Q<VisualElement>("sky");
            if (sky != null) sky.style.backgroundImage = StyleKeyword.None;

            if (shipElement == null)
                return;

            Vector2 shipSize = ShipSize;
            shipElement.style.width = shipSize.x;
            shipElement.style.height = shipSize.y;
            shipElement.style.left = (ReferenceWidth - shipSize.x) * 0.5f;
            // shipElement.style.top gestionado fluidamente por AnimateEnvironment

            if (database != null && database.shipBalloonSprite != null && database.shipInteriorHullSprite != null)
            {
                shipElement.style.backgroundImage = StyleKeyword.None;
                if (shipBalloon != null) shipBalloon.style.backgroundImage = new StyleBackground(database.shipBalloonSprite);
                if (shipInteriorHull != null) shipInteriorHull.style.backgroundImage = new StyleBackground(database.shipInteriorHullSprite);
                if (shipHullLayer != null) shipHullLayer.style.backgroundImage = StyleKeyword.None;
            }
            else if (database != null && database.shipHullSprite != null)
            {
                shipElement.style.backgroundImage = StyleKeyword.None;
                if (shipHullLayer != null) shipHullLayer.style.backgroundImage = new StyleBackground(database.shipHullSprite);
                if (shipBalloon != null) shipBalloon.style.backgroundImage = StyleKeyword.None;
                if (shipInteriorHull != null) shipInteriorHull.style.backgroundImage = StyleKeyword.None;
            }

            Sprite coverSprite = database != null 
                ? (database.shipPerspectiveHullSprite != null ? database.shipPerspectiveHullSprite : database.shipExteriorCoverSprite) 
                : null;

            if (shipExteriorCover != null && coverSprite != null)
                shipExteriorCover.style.backgroundImage = new StyleBackground(coverSprite);

            if (shipPerspectiveMasts != null && database != null && database.shipPerspectiveMastsSprite != null)
                shipPerspectiveMasts.style.backgroundImage = new StyleBackground(database.shipPerspectiveMastsSprite);

            ApplyShipArtTransform();
            UpdateShipSailsSprites();
        }

        private void UpdateEnvironment(GameState state)
        {
            VisualElement sky = root.Q<VisualElement>("sky");
            if (sky == null || shipElement == null)
                return;

            Sprite coverSprite = database != null 
                ? (database.shipPerspectiveHullSprite != null ? database.shipPerspectiveHullSprite : database.shipExteriorCoverSprite) 
                : null;

            if (shipExteriorCover != null && coverSprite != null)
                SetBackgroundIfChanged(shipExteriorCover, coverSprite);

            if (shipPerspectiveMasts != null && database != null && database.shipPerspectiveMastsSprite != null)
                SetBackgroundIfChanged(shipPerspectiveMasts, database.shipPerspectiveMastsSprite);

            Vector2 shipSize = ShipSize;
            shipElement.style.width = shipSize.x;
            shipElement.style.height = shipSize.y;
            shipElement.style.left = (ReferenceWidth - shipSize.x) * 0.5f;

            // El dirigible vuela y flota majestuoso en el cielo en todo momento (no aterriza en el suelo)
            if (database != null && database.shipBalloonSprite != null && database.shipInteriorHullSprite != null)
            {
                SetBackgroundIfChanged(shipElement, null);
                SetBackgroundIfChanged(shipBalloon, database.shipBalloonSprite);
                SetBackgroundIfChanged(shipInteriorHull, database.shipInteriorHullSprite);
                SetBackgroundIfChanged(shipHullLayer, null);
            }
            else if (database != null && database.shipHullSprite != null)
            {
                SetBackgroundIfChanged(shipElement, null);
                SetBackgroundIfChanged(shipHullLayer, database.shipHullSprite);
                SetBackgroundIfChanged(shipBalloon, null);
                SetBackgroundIfChanged(shipInteriorHull, null);
            }

            ApplyShipArtTransform();
            UpdateShipSailsSprites();

            if (database == null)
            {
                sky.style.backgroundColor = new Color(0.66f, 0.71f, 0.96f, 1f);
            }

            if (groundElement != null)
                groundElement.RemoveFromClassList("is-visible");

            ApplyLandscapeSprites();

            SetBackgroundIfChanged(sky, null);
        }

        private void CheckWindShiftModal(GameState state)
        {
            if (state == null || state.Map == null || windShiftModal == null)
                return;

            if (state.Map.WindShiftOccurredThisTurn)
            {
                state.Map.WindShiftOccurredThisTurn = false;
                WindPatternDefinition activePattern = WindSystem.GetActivePattern(state);
                if (windShiftName != null)
                    windShiftName.text = activePattern != null ? Localization.WindPatternName(activePattern) : state.Map.LastShiftPatternName;
                if (windShiftDesc != null)
                    windShiftDesc.text = activePattern != null ? Localization.WindPatternSubtitle(activePattern) : state.Map.LastShiftSubtitle;

                Show(windShiftModal);
                AudioManager.PlayWindShiftBanner();
            }
        }
    }
}
