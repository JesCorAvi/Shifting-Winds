using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class Phase1UIController
    {
        // Capas Desacopladas del Dirigible (Perspectiva 2.5D Picada)
        private VisualElement shipBalloon;
        private VisualElement shipInteriorHull;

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

        private void ApplyBackgroundArt()
        {
            if (controller != null && controller.State != null)
            {
                UpdateEnvironment(controller.State);
                return;
            }

            Sprite deepSky = (database != null) ? database.TerrainDeep : null;
            Sprite foreSky = (database != null) ? database.TerrainFore : null;

            if (skyDeepTile0 != null && deepSky != null) skyDeepTile0.style.backgroundImage = new StyleBackground(deepSky);
            if (skyDeepTile1 != null && deepSky != null) skyDeepTile1.style.backgroundImage = new StyleBackground(deepSky);
            if (skyForeTile0 != null) skyForeTile0.style.backgroundImage = (foreSky != null) ? new StyleBackground(foreSky) : StyleKeyword.None;
            if (skyForeTile1 != null) skyForeTile1.style.backgroundImage = (foreSky != null) ? new StyleBackground(foreSky) : StyleKeyword.None;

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
            }
            else if (database != null && database.shipHullSprite != null)
            {
                shipElement.style.backgroundImage = new StyleBackground(database.shipHullSprite);
            }

            if (database != null && database.flightGroundAerialSprite != null)
            {
                if (flightGroundTile0 != null) flightGroundTile0.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
                if (flightGroundTile1 != null) flightGroundTile1.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
            }
            if (shipGroundShadow != null && database != null && database.shipGroundShadowSprite != null)
            {
                shipGroundShadow.style.backgroundImage = new StyleBackground(database.shipGroundShadowSprite);
            }

            Sprite coverSprite = database != null 
                ? (database.shipPerspectiveHullSprite != null ? database.shipPerspectiveHullSprite : database.shipExteriorCoverSprite) 
                : null;

            if (shipExteriorCover != null && coverSprite != null)
                shipExteriorCover.style.backgroundImage = new StyleBackground(coverSprite);

            if (shipPerspectiveMasts != null && database != null && database.shipPerspectiveMastsSprite != null)
                shipPerspectiveMasts.style.backgroundImage = new StyleBackground(database.shipPerspectiveMastsSprite);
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

            bool isLanded = state != null && state.Map != null && state.Map.IsLanded && state.Map.Travel == null;
            Sprite deepSky = null;
            Sprite foreSky = null;

            if (isLanded)
            {
                // shipElement.style.top gestionado fluidamente por AnimateEnvironment
                if (database.shipLandedSprite != null)
                    shipElement.style.backgroundImage = new StyleBackground(database.shipLandedSprite);
                else if (database.shipHullSprite != null)
                    shipElement.style.backgroundImage = new StyleBackground(database.shipHullSprite);

                MapNodeDefinition currentNode = MapSystem.GetNodeDefinition(state, state.Map.CurrentNodeIndex);
                BiomeDefinition biome = currentNode != null ? currentNode.biome : null;

                if (biome != null)
                {
                    if (biome.backgroundSky != null)
                    {
                        deepSky = biome.backgroundSky;
                        foreSky = null;
                    }
                    else
                    {
                        sky.style.backgroundColor = biome.ambientColor;
                    }

                    if (groundElement != null)
                    {
                        groundElement.AddToClassList("is-visible");
                        if (biome.groundLandscape != null)
                        {
                            groundElement.style.backgroundImage = new StyleBackground(biome.groundLandscape);
                        }
                        else
                        {
                            groundElement.style.backgroundImage = StyleKeyword.None;
                            groundElement.style.backgroundColor = biome.groundColor;
                        }
                    }
                }
            }
            else
            {
                shipElement.style.top = 80f;
                if (database != null && database.shipBalloonSprite != null && database.shipInteriorHullSprite != null)
                {
                    shipElement.style.backgroundImage = StyleKeyword.None;
                    if (shipBalloon != null) shipBalloon.style.backgroundImage = new StyleBackground(database.shipBalloonSprite);
                    if (shipInteriorHull != null) shipInteriorHull.style.backgroundImage = new StyleBackground(database.shipInteriorHullSprite);
                }
                else if (database != null && database.shipHullSprite != null)
                {
                    shipElement.style.backgroundImage = new StyleBackground(database.shipHullSprite);
                }

                if (database != null)
                {
                    deepSky = database.TerrainDeep;
                    foreSky = database.TerrainFore;
                }
                else
                {
                    sky.style.backgroundColor = new Color(0.66f, 0.71f, 0.96f, 1f);
                }

                if (groundElement != null)
                    groundElement.RemoveFromClassList("is-visible");
            }

            Sprite skyDay = (database != null) ? database.SkyDay : null;
            if (skyDay != null)
            {
                if (skyBgTile0 != null) skyBgTile0.style.backgroundImage = new StyleBackground(skyDay);
                if (skyBgTile1 != null) skyBgTile1.style.backgroundImage = new StyleBackground(skyDay);
            }
            else
            {
                if (skyBgTile0 != null) skyBgTile0.style.backgroundImage = StyleKeyword.None;
                if (skyBgTile1 != null) skyBgTile1.style.backgroundImage = StyleKeyword.None;
            }

            if (deepSky != null)
            {
                if (skyDeepTile0 != null) skyDeepTile0.style.backgroundImage = new StyleBackground(deepSky);
                if (skyDeepTile1 != null) skyDeepTile1.style.backgroundImage = new StyleBackground(deepSky);
            }
            else
            {
                if (skyDeepTile0 != null) skyDeepTile0.style.backgroundImage = StyleKeyword.None;
                if (skyDeepTile1 != null) skyDeepTile1.style.backgroundImage = StyleKeyword.None;
            }

            if (foreSky != null)
            {
                if (skyForeTile0 != null) skyForeTile0.style.backgroundImage = new StyleBackground(foreSky);
                if (skyForeTile1 != null) skyForeTile1.style.backgroundImage = new StyleBackground(foreSky);
            }
            else
            {
                if (skyForeTile0 != null) skyForeTile0.style.backgroundImage = StyleKeyword.None;
                if (skyForeTile1 != null) skyForeTile1.style.backgroundImage = StyleKeyword.None;
            }

            if (database != null && database.flightGroundAerialSprite != null)
            {
                if (flightGroundTile0 != null) flightGroundTile0.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
                if (flightGroundTile1 != null) flightGroundTile1.style.backgroundImage = new StyleBackground(database.flightGroundAerialSprite);
            }
            if (shipGroundShadow != null && database != null && database.shipGroundShadowSprite != null)
            {
                shipGroundShadow.style.backgroundImage = new StyleBackground(database.shipGroundShadowSprite);
            }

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
