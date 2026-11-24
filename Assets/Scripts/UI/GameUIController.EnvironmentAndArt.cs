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

        private void ApplyLandscapeSprites()
        {
            if (database == null) return;

            Sprite skyDay = AtmosphericTextureUtility.GetOrCreateNeutralSky(database != null ? database.SkyDay : null);
            if (skyBgTile0 != null) skyBgTile0.style.backgroundImage = skyDay != null ? new StyleBackground(skyDay) : StyleKeyword.None;
            if (skyBgTile1 != null) skyBgTile1.style.backgroundImage = skyDay != null ? new StyleBackground(skyDay) : StyleKeyword.None;

            Sprite ocean = database.Ocean;
            if (oceanTile0 != null) oceanTile0.style.backgroundImage = ocean != null ? new StyleBackground(ocean) : StyleKeyword.None;
            if (oceanTile1 != null) oceanTile1.style.backgroundImage = ocean != null ? new StyleBackground(ocean) : StyleKeyword.None;

            Sprite m3 = database.Mountain3;
            if (mountain3Tile0 != null) mountain3Tile0.style.backgroundImage = m3 != null ? new StyleBackground(m3) : StyleKeyword.None;
            if (mountain3Tile1 != null) mountain3Tile1.style.backgroundImage = m3 != null ? new StyleBackground(m3) : StyleKeyword.None;

            Sprite m2 = database.Mountain2;
            if (mountain2Tile0 != null) mountain2Tile0.style.backgroundImage = m2 != null ? new StyleBackground(m2) : StyleKeyword.None;
            if (mountain2Tile1 != null) mountain2Tile1.style.backgroundImage = m2 != null ? new StyleBackground(m2) : StyleKeyword.None;

            Sprite m1 = database.Mountain1;
            if (mountain1Tile0 != null) mountain1Tile0.style.backgroundImage = m1 != null ? new StyleBackground(m1) : StyleKeyword.None;
            if (mountain1Tile1 != null) mountain1Tile1.style.backgroundImage = m1 != null ? new StyleBackground(m1) : StyleKeyword.None;

            Sprite mist = database.Mist;
            if (mistTile0 != null) mistTile0.style.backgroundImage = mist != null ? new StyleBackground(mist) : StyleKeyword.None;
            if (mistTile1 != null) mistTile1.style.backgroundImage = mist != null ? new StyleBackground(mist) : StyleKeyword.None;

            Sprite prairie = database.GroundPrairie;
            if (skyForeTile0 != null) skyForeTile0.style.backgroundImage = prairie != null ? new StyleBackground(prairie) : StyleKeyword.None;
            if (skyForeTile1 != null) skyForeTile1.style.backgroundImage = prairie != null ? new StyleBackground(prairie) : StyleKeyword.None;

            Sprite shadow = database.CloudGroundShadow;
            if (shipGroundShadow != null && shadow != null)
                shipGroundShadow.style.backgroundImage = new StyleBackground(shadow);

            if (cloudItems != null && shadow != null)
            {
                for (int i = 0; i < cloudItems.Count; i++)
                {
                    if (cloudItems[i] != null && cloudItems[i].ShadowElement != null)
                        cloudItems[i].ShadowElement.style.backgroundImage = new StyleBackground(shadow);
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
                shipExteriorCover.style.backgroundImage = new StyleBackground(coverSprite);

            if (shipPerspectiveMasts != null && database != null && database.shipPerspectiveMastsSprite != null)
                shipPerspectiveMasts.style.backgroundImage = new StyleBackground(database.shipPerspectiveMastsSprite);

            Vector2 shipSize = ShipSize;
            shipElement.style.width = shipSize.x;
            shipElement.style.height = shipSize.y;
            shipElement.style.left = (ReferenceWidth - shipSize.x) * 0.5f;

            // El dirigible vuela y flota majestuoso en el cielo en todo momento (no aterriza en el suelo)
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

            ApplyShipArtTransform();
            UpdateShipSailsSprites();

            if (database == null)
            {
                sky.style.backgroundColor = new Color(0.66f, 0.71f, 0.96f, 1f);
            }

            if (groundElement != null)
                groundElement.RemoveFromClassList("is-visible");

            ApplyLandscapeSprites();

            sky.style.backgroundImage = StyleKeyword.None;
        }

        private void CheckWindShiftModal(GameState state)
        {
            if (state == null || state.Map == null || windShiftModal == null)
                return;

            if (state.Map.WindShiftOccurredThisTurn)
            {
                state.Map.WindShiftOccurredThisTurn = false;
                if (windShiftName != null)
                    windShiftName.text = state.Map.LastShiftPatternName;
                if (windShiftDesc != null)
                    windShiftDesc.text = state.Map.LastShiftSubtitle;

                Show(windShiftModal);
            }
        }
    }
}
