using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private class CinematicActorVisual
        {
            public CrewMember Crew;
            public VisualElement Container;
            public Image FullBodyImage;
            public VisualElement Shadow;
            public VisualElement FlashOverlay;
            public Label FloatLabel;
            public float BaseScale = 1f;
            public float ReactTimer;
            public float ReactDuration;
            public ActorReactionKind Reaction;
            public float FloatTimer;
            public float EntranceDelay;
            public float EntranceProgress;
            public bool IsDeadDismissed;
        }

        private class CinematicPortraitVisual
        {
            public CrewMember Crew;
            public VisualElement Card;
            public VisualElement Frame;
            public Image PortraitImage;
            public Label NameLabel;
            public Label StatsLabel;
            public VisualElement HpFill;
            public Label HpLabel;
            public VisualElement MentalPill;
            public Label MentalLabel;
            public VisualElement GlowRing;
            public Label DeltaLabel;
            public VisualElement FallenBadge;
            public float FlashTimer;
            public float DeltaTimer;
        }

        private class AmbientParticleVisual
        {
            public VisualElement Element;
            public float X;
            public float Y;
            public float Vx;
            public float Vy;
            public float Phase;
            public float BaseAlpha;
        }

        private enum ActorReactionKind
        {
            None,
            Jump,
            Lean,
            DamageShake,
            DeathFall,
            Celebrate,
            ExploreMarch,
            ExploreScatter
        }

        private VisualElement expeditionFadeOverlay;
        private VisualElement expeditionCinematicOverlay;
        private VisualElement expeditionBackdropImage;
        private VisualElement expeditionVignetteLayer;
        private VisualElement expeditionDangerTint;
        private VisualElement expeditionParticlesLayer;
        private VisualElement expeditionDamageFlash;
        private VisualElement expeditionTopScrim;
        private VisualElement expeditionBottomScrim;
        private VisualElement expeditionStageActors;

        private VisualElement expeditionHudTop;
        private Label expeditionLocBadge;
        private Label expeditionFoodVal;
        private Label expeditionFoodDelta;
        private Label expeditionMatsVal;
        private Label expeditionMatsDelta;
        private Label expeditionIntegrityVal;
        private Label expeditionIntegrityDelta;

        private VisualElement expeditionChroniclePanel;
        private VisualElement expeditionPortraitsColumn;
        private Label expeditionPhaseBadge;
        private Label expeditionNarrativeTitle;
        private Label expeditionNarrativeBody;
        private Label expeditionNarrativeHint;
        private ScrollView expeditionOptionsScroll;
        private VisualElement expeditionOptionsContainer;
        private VisualElement expeditionOutcomeEffectsBox;
        private VisualElement expeditionOutcomePills;
        private Button expeditionIntroModeBtn;
        private Button expeditionContinueBtn;

        private VisualElement expeditionSummaryBackdrop;
        private VisualElement expeditionSummaryCard;
        private Label expeditionSummaryTitle;
        private Label expeditionSummarySubtitle;
        private Label expeditionSummaryLootHeading;
        private Label expeditionSummaryFoodNum;
        private Label expeditionSummaryFoodLbl;
        private Label expeditionSummaryFoodBreakdown;
        private Label expeditionSummaryMatsNum;
        private Label expeditionSummaryMatsLbl;
        private Label expeditionSummaryMatsBreakdown;
        private Label expeditionSummaryExtras;
        private Label expeditionSummaryPartyHeading;
        private VisualElement expeditionSummaryPartyRow;
        private Button expeditionReturnBtn;

        private readonly List<CinematicActorVisual> cinematicActors = new List<CinematicActorVisual>();
        private readonly List<CinematicPortraitVisual> cinematicPortraits = new List<CinematicPortraitVisual>();
        private readonly List<AmbientParticleVisual> cinematicParticles = new List<AmbientParticleVisual>();

        private Texture2D cachedVignetteTexture;
        private Vector2 parallaxCurrent;
        private Vector2 parallaxTarget;
        private float splashZoomCurrent = 1f;
        private float splashZoomTarget = 1f;
        private bool hasDangerTint;

        private float stageShakeTimer;
        private float stageShakeDuration = 0.4f;
        private float stageShakeIntensity = 12f;
        private float damageFlashTimer;
        private const float DamageFlashDuration = 0.42f;
        private float hudDeltaTimer;
        private int lastHudFood;
        private int lastHudMats;
        private int lastHudIntegrity;

        private void BindExpeditionCinematic(VisualElement rootEl)
        {
            if (rootEl == null)
                return;

            expeditionFadeOverlay = rootEl.Q<VisualElement>("expedition-fade-overlay");
            expeditionCinematicOverlay = rootEl.Q<VisualElement>("expedition-cinematic-overlay");
            if (expeditionCinematicOverlay == null)
                return;

            expeditionBackdropImage = expeditionCinematicOverlay.Q<VisualElement>("expedition-backdrop-image");
            expeditionVignetteLayer = expeditionCinematicOverlay.Q<VisualElement>("expedition-vignette-layer");
            expeditionDangerTint = expeditionCinematicOverlay.Q<VisualElement>("expedition-danger-tint");
            expeditionParticlesLayer = expeditionCinematicOverlay.Q<VisualElement>("expedition-particles-layer");
            expeditionDamageFlash = expeditionCinematicOverlay.Q<VisualElement>("expedition-damage-flash");
            expeditionTopScrim = expeditionCinematicOverlay.Q<VisualElement>("expedition-top-scrim");
            expeditionBottomScrim = expeditionCinematicOverlay.Q<VisualElement>("expedition-bottom-scrim");
            expeditionStageActors = expeditionCinematicOverlay.Q<VisualElement>("expedition-stage-actors");

            expeditionHudTop = expeditionCinematicOverlay.Q<VisualElement>("expedition-hud-top");
            expeditionLocBadge = expeditionCinematicOverlay.Q<Label>("expedition-loc-badge");
            expeditionFoodVal = expeditionCinematicOverlay.Q<Label>("expedition-hud-food-val");
            expeditionFoodDelta = expeditionCinematicOverlay.Q<Label>("expedition-hud-food-delta");
            expeditionMatsVal = expeditionCinematicOverlay.Q<Label>("expedition-hud-mats-val");
            expeditionMatsDelta = expeditionCinematicOverlay.Q<Label>("expedition-hud-mats-delta");
            expeditionIntegrityVal = expeditionCinematicOverlay.Q<Label>("expedition-hud-integrity-val");
            expeditionIntegrityDelta = expeditionCinematicOverlay.Q<Label>("expedition-hud-integrity-delta");

            expeditionChroniclePanel = expeditionCinematicOverlay.Q<VisualElement>("expedition-chronicle-panel");
            expeditionPortraitsColumn = expeditionCinematicOverlay.Q<VisualElement>("expedition-portraits-column");
            expeditionPhaseBadge = expeditionCinematicOverlay.Q<Label>("expedition-phase-badge");
            expeditionNarrativeTitle = expeditionCinematicOverlay.Q<Label>("expedition-narrative-title");
            expeditionNarrativeBody = expeditionCinematicOverlay.Q<Label>("expedition-narrative-body");
            expeditionNarrativeHint = expeditionCinematicOverlay.Q<Label>("expedition-narrative-hint");
            expeditionOptionsScroll = expeditionCinematicOverlay.Q<ScrollView>("expedition-options-scroll");
            expeditionOptionsContainer = expeditionCinematicOverlay.Q<VisualElement>("expedition-options-container");
            expeditionOutcomeEffectsBox = expeditionCinematicOverlay.Q<VisualElement>("expedition-outcome-effects-box");
            expeditionOutcomePills = expeditionCinematicOverlay.Q<VisualElement>("expedition-outcome-pills");
            expeditionIntroModeBtn = expeditionCinematicOverlay.Q<Button>("expedition-intro-mode-btn");
            expeditionContinueBtn = expeditionCinematicOverlay.Q<Button>("expedition-continue-btn");

            expeditionSummaryBackdrop = expeditionCinematicOverlay.Q<VisualElement>("expedition-summary-backdrop");
            expeditionSummaryCard = expeditionCinematicOverlay.Q<VisualElement>("expedition-summary-card");
            expeditionSummaryTitle = expeditionCinematicOverlay.Q<Label>("expedition-summary-title");
            expeditionSummarySubtitle = expeditionCinematicOverlay.Q<Label>("expedition-summary-subtitle");
            expeditionSummaryLootHeading = expeditionCinematicOverlay.Q<Label>("expedition-summary-loot-heading");
            expeditionSummaryFoodNum = expeditionCinematicOverlay.Q<Label>("expedition-summary-food-num");
            expeditionSummaryFoodLbl = expeditionCinematicOverlay.Q<Label>("expedition-summary-food-lbl");
            expeditionSummaryFoodBreakdown = expeditionCinematicOverlay.Q<Label>("expedition-summary-food-breakdown");
            expeditionSummaryMatsNum = expeditionCinematicOverlay.Q<Label>("expedition-summary-mats-num");
            expeditionSummaryMatsLbl = expeditionCinematicOverlay.Q<Label>("expedition-summary-mats-lbl");
            expeditionSummaryMatsBreakdown = expeditionCinematicOverlay.Q<Label>("expedition-summary-mats-breakdown");
            expeditionSummaryExtras = expeditionCinematicOverlay.Q<Label>("expedition-summary-extras");
            expeditionSummaryPartyHeading = expeditionCinematicOverlay.Q<Label>("expedition-summary-party-heading");
            expeditionSummaryPartyRow = expeditionCinematicOverlay.Q<VisualElement>("expedition-summary-party-row");
            expeditionReturnBtn = expeditionCinematicOverlay.Q<Button>("expedition-return-btn");

            if (expeditionVignetteLayer != null)
            {
                EnsureVignetteTexture();
                expeditionVignetteLayer.style.backgroundImage = new StyleBackground(cachedVignetteTexture);
            }
            if (expeditionTopScrim != null)
            {
                EnsureTopScrimTexture();
                expeditionTopScrim.style.backgroundImage = new StyleBackground(cachedTopScrimTexture);
            }
            if (expeditionBottomScrim != null)
            {
                EnsureBottomScrimTexture();
                expeditionBottomScrim.style.backgroundImage = new StyleBackground(cachedBottomScrimTexture);
            }
            EnsureContactShadowTexture();

            expeditionCinematicOverlay.RegisterCallback<PointerMoveEvent>(OnCinematicPointerMove);
            expeditionChroniclePanel?.RegisterCallback<ClickEvent>(OnChroniclePanelClicked);
            if (expeditionIntroModeBtn != null)
                expeditionIntroModeBtn.clicked += ToggleExpeditionIntroMode;
            if (expeditionContinueBtn != null)
                expeditionContinueBtn.clicked += AdvanceExpeditionCinematicStep;
            if (expeditionReturnBtn != null)
                expeditionReturnBtn.clicked += BeginReturnToShipFromCinematic;

            RefreshExpeditionCinematicLocalization();
        }

        private void CleanupExpeditionCinematicVisuals()
        {
            if (cachedVignetteTexture != null)
            {
                Destroy(cachedVignetteTexture);
                cachedVignetteTexture = null;
            }
            if (cachedContactShadowTexture != null)
            {
                Destroy(cachedContactShadowTexture);
                cachedContactShadowTexture = null;
            }
            if (cachedTopScrimTexture != null)
            {
                Destroy(cachedTopScrimTexture);
                cachedTopScrimTexture = null;
            }
            if (cachedBottomScrimTexture != null)
            {
                Destroy(cachedBottomScrimTexture);
                cachedBottomScrimTexture = null;
            }
        }

        private void OnCinematicPointerMove(PointerMoveEvent evt)
        {
            if (!IsExpeditionCinematicActive || expeditionCinematicOverlay == null)
                return;

            Rect rect = expeditionCinematicOverlay.worldBound;
            if (rect.width <= 1f || rect.height <= 1f)
                return;

            float normX = ((evt.position.x - rect.x) / rect.width) * 2f - 1f;
            float normY = ((evt.position.y - rect.y) / rect.height) * 2f - 1f;
            parallaxTarget = new Vector2(
                Mathf.Clamp(-normX * 26f, -26f, 26f),
                Mathf.Clamp(-normY * 14f, -14f, 14f));
        }

        private void BuildCinematicStageVisuals(
            EventDefinition evt,
            MapNodeDefinition node,
            IReadOnlyList<CrewMember> party)
        {
            Sprite splash = database != null ? database.ResolveExpeditionSplash(evt, node) : null;
            if (expeditionBackdropImage != null)
            {
                expeditionBackdropImage.style.backgroundImage = splash != null ? new StyleBackground(splash) : null;
                Color bgCol = node != null && node.biome != null ? node.biome.groundColor : new Color(0.12f, 0.10f, 0.08f, 1f);
                expeditionBackdropImage.style.backgroundColor = bgCol;
            }

            parallaxCurrent = Vector2.zero;
            parallaxTarget = Vector2.zero;
            splashZoomCurrent = 1.0f;
            splashZoomTarget = 1.0f;
            stageShakeTimer = 0f;
            damageFlashTimer = 0f;
            hudDeltaTimer = 0f;
            Hide(expeditionFoodDelta);
            Hide(expeditionMatsDelta);
            Hide(expeditionIntegrityDelta);
            if (expeditionDamageFlash != null)
                expeditionDamageFlash.style.opacity = 0f;
            SetDangerTint(false);

            BiomeCategory biome = node != null && node.biome != null
                ? node.biome.category
                : (evt != null && evt.requireSpecificBiome ? evt.requiredBiome : BiomeCategory.Forest);
            if (evt != null && !string.IsNullOrEmpty(evt.eventId) && evt.eventId.Contains("bunker"))
                biome = BiomeCategory.Bunker;

            BuildAmbientParticles(biome);
            BuildStageActors(party);
            BuildPortraitCards(party);
            UpdateCinematicTopHud(node, showDeltas: false);
        }

        private void BuildStageActors(IReadOnlyList<CrewMember> party)
        {
            cinematicActors.Clear();
            if (expeditionStageActors == null)
                return;

            expeditionStageActors.Clear();
            expeditionStageActors.style.display = DisplayStyle.Flex;
            if (party == null || party.Count == 0)
                return;

            EnsureContactShadowTexture();
            int count = party.Count;
            Vector2 actorSize = count == 1
                ? new Vector2(212f, 252f)
                : (count == 2 ? new Vector2(188f, 224f) : new Vector2(164f, 196f));
            float marginH = count == 1 ? 0f : (count == 2 ? 38f : 22f);

            for (int i = 0; i < count; i++)
            {
                CrewMember crew = party[i];
                if (crew == null)
                    continue;

                VisualElement container = new VisualElement();
                container.AddToClassList("expedition-actor-slot");
                container.pickingMode = PickingMode.Ignore;
                container.style.width = actorSize.x;
                container.style.height = actorSize.y;
                container.style.marginLeft = marginH;
                container.style.marginRight = marginH;

                VisualElement shadow = new VisualElement();
                shadow.AddToClassList("expedition-actor-shadow");
                shadow.pickingMode = PickingMode.Ignore;
                if (cachedContactShadowTexture != null)
                    shadow.style.backgroundImage = new StyleBackground(cachedContactShadowTexture);
                shadow.style.opacity = 0f;

                Image bodyImg = new Image();
                bodyImg.AddToClassList("expedition-actor-image");
                bodyImg.pickingMode = PickingMode.Ignore;
                bodyImg.scaleMode = ScaleMode.ScaleToFit;
                bodyImg.sprite = crew.CharacterSprite;
                bodyImg.style.transformOrigin = new TransformOrigin(Length.Percent(50), Length.Percent(100));
                bodyImg.style.opacity = 0f;

                VisualElement flashOverlay = new VisualElement();
                flashOverlay.AddToClassList("expedition-actor-flash");
                flashOverlay.pickingMode = PickingMode.Ignore;
                flashOverlay.style.opacity = 0f;

                Label floatLbl = new Label(string.Empty);
                floatLbl.AddToClassList("expedition-actor-float");
                floatLbl.pickingMode = PickingMode.Ignore;
                floatLbl.style.opacity = 0f;

                container.Add(shadow);
                container.Add(bodyImg);
                container.Add(flashOverlay);
                container.Add(floatLbl);
                expeditionStageActors.Add(container);

                cinematicActors.Add(new CinematicActorVisual
                {
                    Crew = crew,
                    Container = container,
                    FullBodyImage = bodyImg,
                    Shadow = shadow,
                    FlashOverlay = flashOverlay,
                    FloatLabel = floatLbl,
                    BaseScale = 1f,
                    EntranceDelay = i * 0.08f,
                    EntranceProgress = crew.IsAlive ? 0f : 1f,
                    IsDeadDismissed = !crew.IsAlive
                });
            }
        }

        private void BuildPortraitCards(IReadOnlyList<CrewMember> party)
        {
            cinematicPortraits.Clear();
            if (expeditionPortraitsColumn == null)
                return;

            expeditionPortraitsColumn.Clear();
            if (party == null || party.Count == 0)
                return;

            float cardSize = party.Count == 1 ? 58f : 54f;

            for (int i = 0; i < party.Count; i++)
            {
                CrewMember crew = party[i];
                if (crew == null)
                    continue;

                VisualElement card = new VisualElement();
                card.AddToClassList("expedition-portrait-card");
                card.pickingMode = PickingMode.Ignore;

                VisualElement frame = new VisualElement();
                frame.AddToClassList("expedition-portrait-frame");
                frame.style.width = cardSize;
                frame.style.height = cardSize;

                Image portraitImg = new Image();
                portraitImg.AddToClassList("expedition-portrait-img");
                portraitImg.scaleMode = ScaleMode.ScaleToFit;
                portraitImg.sprite = crew.PortraitSprite;

                VisualElement glowRing = new VisualElement();
                glowRing.AddToClassList("expedition-portrait-glow");
                glowRing.style.opacity = 0f;

                VisualElement fallenBadge = new VisualElement();
                fallenBadge.AddToClassList("expedition-portrait-fallen");
                fallenBadge.style.display = crew.IsAlive ? DisplayStyle.None : DisplayStyle.Flex;
                Image fallenIcon = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = GameIconGenerator.FallenIcon };
                fallenIcon.AddToClassList("expedition-portrait-fallen-icon");
                fallenIcon.pickingMode = PickingMode.Ignore;
                fallenBadge.Add(fallenIcon);

                Label deltaLbl = new Label(string.Empty);
                deltaLbl.AddToClassList("expedition-portrait-delta");
                deltaLbl.style.opacity = 0f;

                frame.Add(portraitImg);
                frame.Add(glowRing);
                frame.Add(fallenBadge);
                frame.Add(deltaLbl);

                Label nameLbl = new Label(crew.FirstName);
                nameLbl.AddToClassList("expedition-portrait-name");

                Label statsLbl = new Label(FormatPortraitStats(crew));
                statsLbl.AddToClassList("expedition-portrait-stats");

                VisualElement hpRow = new VisualElement();
                hpRow.AddToClassList("expedition-portrait-hp-row");
                Image heartIcon = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = GameIconGenerator.HeartIcon };
                heartIcon.AddToClassList("expedition-portrait-mini-icon");

                VisualElement hpTrack = new VisualElement();
                hpTrack.AddToClassList("expedition-portrait-hp-track");
                VisualElement hpFill = new VisualElement();
                hpFill.AddToClassList("expedition-portrait-hp-fill");
                hpFill.style.width = Length.Percent(Mathf.Clamp(crew.Health, 0f, 100f));
                hpTrack.Add(hpFill);
                hpRow.Add(heartIcon);
                hpRow.Add(hpTrack);

                VisualElement subRow = new VisualElement();
                subRow.AddToClassList("expedition-portrait-subrow");
                Label hpLbl = new Label($"{crew.Health:0}%");
                hpLbl.AddToClassList("expedition-portrait-hp-val");

                VisualElement mentalPill = new VisualElement();
                mentalPill.AddToClassList("expedition-portrait-mental-pill");
                Label mentalLbl = new Label(string.Empty);
                mentalLbl.AddToClassList("expedition-portrait-mental-val");
                mentalPill.Add(mentalLbl);
                mentalPill.style.display = DisplayStyle.None;

                subRow.Add(hpLbl);
                subRow.Add(mentalPill);

                card.Add(frame);
                card.Add(nameLbl);
                card.Add(statsLbl);
                card.Add(hpRow);
                card.Add(subRow);
                expeditionPortraitsColumn.Add(card);

                CinematicPortraitVisual pv = new CinematicPortraitVisual
                {
                    Crew = crew,
                    Card = card,
                    Frame = frame,
                    PortraitImage = portraitImg,
                    NameLabel = nameLbl,
                    StatsLabel = statsLbl,
                    HpFill = hpFill,
                    HpLabel = hpLbl,
                    MentalPill = mentalPill,
                    MentalLabel = mentalLbl,
                    GlowRing = glowRing,
                    DeltaLabel = deltaLbl,
                    FallenBadge = fallenBadge
                };
                cinematicPortraits.Add(pv);
                UpdatePortraitMentalBadge(pv);
            }
        }

        private string FormatPortraitStats(CrewMember crew)
        {
            if (crew == null)
                return string.Empty;
            if (!crew.IsAlive)
                return Localization.T("ui.exp_cinematic.fallen_short");
            return $"{Localization.T("ui.loot.stat_str", crew.Strength)} · {Localization.T("ui.loot.stat_int", crew.Intelligence)}";
        }

        private void UpdatePortraitMentalBadge(CinematicPortraitVisual pv)
        {
            if (pv == null || pv.MentalPill == null || pv.MentalLabel == null || pv.Crew == null)
                return;

            if (!pv.Crew.IsAlive)
            {
                pv.MentalPill.style.display = DisplayStyle.None;
                return;
            }

            if (pv.Crew.Trauma >= 20f)
            {
                pv.MentalLabel.text = Localization.T("ui.exp_cinematic.badge_trauma_short", Mathf.RoundToInt(pv.Crew.Trauma));
                pv.MentalPill.style.display = DisplayStyle.Flex;
            }
            else if (pv.Crew.Faith < 45f)
            {
                pv.MentalLabel.text = Localization.T("ui.exp_cinematic.badge_faith_short", Mathf.RoundToInt(pv.Crew.Faith));
                pv.MentalPill.style.display = DisplayStyle.Flex;
            }
            else
            {
                pv.MentalPill.style.display = DisplayStyle.None;
            }
        }

        private void RefreshPortraitStates()
        {
            for (int i = 0; i < cinematicPortraits.Count; i++)
            {
                CinematicPortraitVisual pv = cinematicPortraits[i];
                if (pv == null || pv.Crew == null)
                    continue;

                bool alive = pv.Crew.IsAlive;
                if (pv.StatsLabel != null)
                {
                    pv.StatsLabel.text = FormatPortraitStats(pv.Crew);
                    pv.StatsLabel.EnableInClassList("is-fallen", !alive);
                }
                pv.NameLabel?.EnableInClassList("is-fallen", !alive);
                pv.Frame?.EnableInClassList("is-fallen", !alive);
                pv.PortraitImage?.EnableInClassList("is-fallen", !alive);

                if (pv.HpFill != null)
                {
                    pv.HpFill.style.width = Length.Percent(alive ? Mathf.Clamp(pv.Crew.Health, 0f, 100f) : 0f);
                    pv.HpFill.EnableInClassList("low", !alive || pv.Crew.Health < 35f);
                }
                if (pv.HpLabel != null)
                    pv.HpLabel.text = alive ? $"{pv.Crew.Health:0}%" : Localization.T("ui.exp_cinematic.fallen_short");

                if (pv.FallenBadge != null)
                    pv.FallenBadge.style.display = alive ? DisplayStyle.None : DisplayStyle.Flex;

                pv.Card?.EnableInClassList("is-fallen", !alive);
                UpdatePortraitMentalBadge(pv);
            }

            // Mantener los contenedores en posición fija; ocultar permanentemente solo a los actores caídos cuya animación terminó
            for (int i = 0; i < cinematicActors.Count; i++)
            {
                CinematicActorVisual av = cinematicActors[i];
                if (av == null || av.Crew == null || av.Crew.IsAlive)
                    continue;

                if (!av.IsDeadDismissed && av.Reaction != ActorReactionKind.DeathFall)
                {
                    av.IsDeadDismissed = true;
                    if (av.FullBodyImage != null) av.FullBodyImage.style.opacity = 0f;
                    if (av.Shadow != null) av.Shadow.style.opacity = 0f;
                }
            }
        }

        private void UpdateCinematicTopHud(MapNodeDefinition node, bool showDeltas = false)
        {
            GameState state = controller != null ? controller.State : null;
            if (expeditionLocBadge != null && node != null)
            {
                string nodeName = Localization.MapNodeName(node);
                string biomeName = node.biome != null ? Localization.BiomeName(node.biome) : string.Empty;
                expeditionLocBadge.text = string.IsNullOrEmpty(biomeName) ? nodeName : $"{nodeName} · {biomeName}";
            }

            if (state == null)
                return;

            int curFood = state.Food;
            int curMats = state.Materials;
            int curIntegrity = Mathf.RoundToInt(state.Integrity);

            if (expeditionFoodVal != null)
                expeditionFoodVal.text = $"{curFood}/{state.MaxFood}";
            if (expeditionMatsVal != null)
                expeditionMatsVal.text = $"{curMats}/{state.MaxMaterials}";
            if (expeditionIntegrityVal != null)
                expeditionIntegrityVal.text = $"{curIntegrity}%";

            if (showDeltas)
            {
                bool anyDelta = false;
                anyDelta |= ApplyHudPillDelta(expeditionFoodDelta, curFood - lastHudFood, string.Empty);
                anyDelta |= ApplyHudPillDelta(expeditionMatsDelta, curMats - lastHudMats, string.Empty);
                anyDelta |= ApplyHudPillDelta(expeditionIntegrityDelta, curIntegrity - lastHudIntegrity, "%");
                if (anyDelta)
                    hudDeltaTimer = 2.6f;
            }

            lastHudFood = curFood;
            lastHudMats = curMats;
            lastHudIntegrity = curIntegrity;
        }

        private bool ApplyHudPillDelta(Label badge, int delta, string suffix)
        {
            if (badge == null)
                return false;

            if (delta == 0)
            {
                Hide(badge);
                badge.RemoveFromClassList("is-positive");
                badge.RemoveFromClassList("is-negative");
                return false;
            }

            badge.text = string.IsNullOrEmpty(suffix) ? SignedDelta(delta) : $"{SignedDelta(delta)}{suffix}";
            badge.EnableInClassList("is-positive", delta > 0);
            badge.EnableInClassList("is-negative", delta < 0);
            Show(badge);
            return true;
        }

        private void UpdateCinematicBackdropForEvent(EventDefinition evt, MapNodeDefinition node)
        {
            Sprite splash = database != null ? database.ResolveExpeditionSplash(evt, node) : null;
            if (expeditionBackdropImage != null)
                expeditionBackdropImage.style.backgroundImage = splash != null ? new StyleBackground(splash) : null;

            bool isBunker = evt != null && !string.IsNullOrEmpty(evt.eventId) && evt.eventId.Contains("bunker");
            if (isBunker)
            {
                BuildAmbientParticles(BiomeCategory.Bunker);
            }
            else if (node != null && node.biome != null)
            {
                BuildAmbientParticles(node.biome.category);
            }
        }
    }
}
