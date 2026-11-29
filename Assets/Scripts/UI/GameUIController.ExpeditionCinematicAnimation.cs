using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        private ExpeditionBiomeIntroMode activeExploreMode;
        private float exploreAnimTimer;
        private float exploreAnimDuration = 1.55f;
        private bool exploreSwappedBackdrop;
        private bool exploreTriggeredForageBeat;
        private bool exploreTriggeredFoundBeat;
        private int exploreEstimatedFood;
        private int exploreEstimatedMats;

        private void BeginExploreBiomeTransition()
        {
            Hide(expeditionIntroModeBtn);
            Hide(expeditionContinueBtn);
            Hide(expeditionOptionsScroll);
            Hide(expeditionOutcomeEffectsBox);

            cinematicPhase = ExpeditionCinematicPhase.VignetteExploreTransition;
            activeExploreMode = GetActiveExpeditionIntroMode();
            exploreAnimTimer = 0f;
            exploreSwappedBackdrop = false;
            exploreTriggeredForageBeat = false;
            exploreTriggeredFoundBeat = false;

            GameState state = controller != null ? controller.State : null;
            if (state != null && cinematicNode != null)
            {
                LootSystem.EstimateBaseLoot(
                    cinematicNode,
                    Mathf.Max(1, cinematicParty.Count),
                    state.Config,
                    out exploreEstimatedFood,
                    out exploreEstimatedMats);
            }
            else
            {
                exploreEstimatedFood = 0;
                exploreEstimatedMats = 0;
            }

            string placeName = cinematicNode != null ? Localization.MapNodeName(cinematicNode) : string.Empty;
            bool isModeB = activeExploreMode == ExpeditionBiomeIntroMode.OptionB_ScatterAndForage;
            exploreAnimDuration = isModeB ? 2.15f : 1.55f;
            splashZoomTarget = isModeB ? 1.06f : 1.09f;

            if (expeditionPhaseBadge != null)
            {
                expeditionPhaseBadge.RemoveFromClassList("is-outcome");
                expeditionPhaseBadge.text = Localization.T(isModeB ? "ui.exp_cinematic.exploring_b_badge" : "ui.exp_cinematic.exploring_a_badge");
            }
            expeditionChroniclePanel?.RemoveFromClassList("is-outcome");
            if (expeditionNarrativeTitle != null)
                expeditionNarrativeTitle.text = Localization.T(isModeB ? "ui.exp_cinematic.exploring_b_title" : "ui.exp_cinematic.exploring_a_title", placeName);
            if (expeditionNarrativeBody != null)
                expeditionNarrativeBody.text = Localization.T(isModeB ? "ui.exp_cinematic.exploring_b_body" : "ui.exp_cinematic.exploring_a_body");
            typewriterFullText = expeditionNarrativeBody != null ? expeditionNarrativeBody.text : string.Empty;
            typewriterComplete = true;

            if (expeditionNarrativeHint != null)
            {
                Show(expeditionNarrativeHint);
                expeditionNarrativeHint.text = Localization.T("ui.exp_cinematic.skip_hint");
            }

            ActorReactionKind kind = isModeB ? ActorReactionKind.ExploreScatter : ActorReactionKind.ExploreMarch;
            Color searchColor = new Color(0.95f, 0.84f, 0.48f, 1f);
            for (int i = 0; i < cinematicActors.Count; i++)
            {
                CinematicActorVisual av = cinematicActors[i];
                if (av == null || av.Crew == null || !av.Crew.IsAlive || av.IsDeadDismissed)
                    continue;

                av.Reaction = kind;
                av.ReactDuration = exploreAnimDuration;
                av.ReactTimer = exploreAnimDuration;

                if (isModeB && i == 0 && av.FloatLabel != null)
                {
                    av.FloatLabel.text = Localization.T("ui.exp_cinematic.scavenge_search");
                    av.FloatLabel.style.color = searchColor;
                    av.FloatLabel.style.opacity = 1f;
                    av.FloatTimer = 1.0f;
                }
            }
        }

        private void UpdateExploreTransition(float dt)
        {
            exploreAnimTimer += dt;
            float p = Mathf.Clamp01(exploreAnimTimer / Mathf.Max(0.2f, exploreAnimDuration));

            // En Opción B (Batida): mostrar hallazgos de suministros mientras registran el perímetro y alerta antes del evento
            if (activeExploreMode == ExpeditionBiomeIntroMode.OptionB_ScatterAndForage)
            {
                if (!exploreTriggeredForageBeat && p >= 0.34f)
                {
                    exploreTriggeredForageBeat = true;
                    Color lootCol = new Color(0.54f, 0.92f, 0.56f, 1f);
                    int shown = 0;
                    for (int i = 0; i < cinematicActors.Count; i++)
                    {
                        CinematicActorVisual av = cinematicActors[i];
                        if (av == null || av.Crew == null || !av.Crew.IsAlive)
                            continue;

                        string msg = shown == 0 && exploreEstimatedFood > 0
                            ? $"+{exploreEstimatedFood} {Localization.T("ui.food")}"
                            : (exploreEstimatedMats > 0 ? $"+{exploreEstimatedMats} {Localization.T("ui.material")}" : string.Empty);

                        if (!string.IsNullOrEmpty(msg) && av.FloatLabel != null)
                        {
                            av.FloatLabel.text = msg;
                            av.FloatLabel.style.color = lootCol;
                            av.FloatLabel.style.opacity = 1f;
                            av.FloatTimer = 1.05f;
                        }
                        shown++;
                    }
                }

                if (!exploreTriggeredFoundBeat && p >= 0.68f)
                {
                    exploreTriggeredFoundBeat = true;
                    Color alertCol = new Color(0.98f, 0.80f, 0.36f, 1f);
                    for (int i = 0; i < cinematicActors.Count; i++)
                    {
                        CinematicActorVisual av = cinematicActors[i];
                        if (av != null && av.Crew != null && av.Crew.IsAlive && av.FloatLabel != null)
                        {
                            av.FloatLabel.text = Localization.T("ui.exp_cinematic.scavenge_found");
                            av.FloatLabel.style.color = alertCol;
                            av.FloatLabel.style.opacity = 1f;
                            av.FloatTimer = 0.85f;
                            break;
                        }
                    }
                }
            }

            Sprite biomeSplash = database != null ? database.ResolveExpeditionSplash(null, cinematicNode) : null;
            Sprite eventSplash = database != null ? database.ResolveExpeditionSplash(controller.PendingEvent, cinematicNode) : null;
            bool hasDifferentBackdrop = eventSplash != null && eventSplash != biomeSplash;

            if (hasDifferentBackdrop && expeditionFadeOverlay != null)
            {
                if (p >= 0.66f && p < 0.84f)
                {
                    float fadeIn = (p - 0.66f) / 0.18f;
                    Show(expeditionFadeOverlay);
                    expeditionFadeOverlay.style.opacity = Mathf.SmoothStep(0f, 0.90f, fadeIn);
                }
                else if (p >= 0.84f)
                {
                    if (!exploreSwappedBackdrop)
                    {
                        exploreSwappedBackdrop = true;
                        UpdateCinematicBackdropForEvent(controller.PendingEvent, cinematicNode);
                    }
                    float fadeOut = (p - 0.84f) / 0.16f;
                    expeditionFadeOverlay.style.opacity = Mathf.SmoothStep(0.90f, 0f, fadeOut);
                }
            }

            if (p >= 1f)
                FinishExploreTransition();
        }

        private void FinishExploreTransition()
        {
            Hide(expeditionFadeOverlay);
            if (!exploreSwappedBackdrop)
            {
                exploreSwappedBackdrop = true;
                UpdateCinematicBackdropForEvent(controller.PendingEvent, cinematicNode);
            }

            for (int i = 0; i < cinematicActors.Count; i++)
            {
                CinematicActorVisual av = cinematicActors[i];
                if (av == null || av.Crew == null || !av.Crew.IsAlive || av.IsDeadDismissed)
                    continue;

                av.Reaction = ActorReactionKind.None;
                av.ReactTimer = 0f;
                av.EntranceDelay = i * 0.05f;
                av.EntranceProgress = 0.25f;
                if (av.FullBodyImage != null)
                    av.FullBodyImage.style.scale = new Scale(new Vector2(1f, 1f));
                if (av.Shadow != null)
                {
                    av.Shadow.style.scale = new Scale(new Vector2(1f, 1f));
                    av.Shadow.style.translate = new Translate(0f, 0f, 0f);
                }
            }

            ShowEncounterChoiceVignette(false);
        }

        private void SetDangerTint(bool active)
        {
            hasDangerTint = active;
            if (expeditionDangerTint != null)
                expeditionDangerTint.style.opacity = active ? 1f : 0f;
            if (expeditionChroniclePanel != null)
                expeditionChroniclePanel.EnableInClassList("is-danger", active);
        }

        private void TriggerStageShake(float intensity = 13f, float duration = 0.42f)
        {
            stageShakeIntensity = Mathf.Max(stageShakeIntensity, intensity);
            stageShakeDuration = Mathf.Max(0.15f, duration);
            stageShakeTimer = stageShakeDuration;
        }

        private void TriggerDamageFlash(float alpha = 1f)
        {
            damageFlashTimer = DamageFlashDuration * Mathf.Clamp(alpha, 0.35f, 1.25f);
            if (expeditionDamageFlash != null)
                expeditionDamageFlash.style.opacity = 0.85f;
        }

        private void HighlightQualifiedCrewForOption(EventOption option, IReadOnlyList<CrewMember> party)
        {
            for (int i = 0; i < cinematicPortraits.Count; i++)
            {
                CinematicPortraitVisual pv = cinematicPortraits[i];
                if (pv == null || pv.Crew == null)
                    continue;

                bool qualifies = false;
                bool dim = false;

                if (option != null)
                {
                    bool traitReq = option.requiredTrait != TraitId.None;
                    bool statReq = option.requiredStat != CrewStatType.None;

                    if (traitReq || statReq)
                    {
                        bool hasTrait = !traitReq || (pv.Crew.IsAlive && pv.Crew.HasTrait(option.requiredTrait));
                        bool hasStat = !statReq || CheckCrewStat(pv.Crew, option.requiredStat, option.minStatValue);
                        qualifies = hasTrait && hasStat;
                        dim = !qualifies;
                    }
                }

                if (pv.GlowRing != null)
                    pv.GlowRing.style.opacity = qualifies ? 1f : 0f;
                pv.Card?.EnableInClassList("is-highlighted", qualifies);
                pv.Card?.EnableInClassList("is-dimmed", dim);

                if (qualifies && pv.Crew.IsAlive)
                    TriggerActorReaction(pv.Crew, ActorReactionKind.Jump, 0.35f, null, Color.clear);
            }
        }

        private static bool CheckCrewStat(CrewMember crew, CrewStatType stat, int minValue)
        {
            if (crew == null || !crew.IsAlive)
                return false;

            switch (stat)
            {
                case CrewStatType.Strength: return crew.Strength >= minValue;
                case CrewStatType.Intelligence: return crew.Intelligence >= minValue;
                case CrewStatType.Faith: return Mathf.RoundToInt(crew.Faith) >= minValue;
                default: return true;
            }
        }

        private void UpdateSpeakerHighlightFromText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            for (int i = 0; i < cinematicPortraits.Count; i++)
            {
                CinematicPortraitVisual pv = cinematicPortraits[i];
                if (pv == null || pv.Crew == null || string.IsNullOrEmpty(pv.Crew.FirstName))
                    continue;

                bool mentioned = text.Contains(pv.Crew.FirstName);
                pv.Card?.EnableInClassList("is-speaker", mentioned);
            }
        }

        private void ApplyPreChoiceVisualReactions(CrewMember involved)
        {
            Color damageCol = new Color(1.0f, 0.50f, 0.44f, 1f);
            Color traumaCol = new Color(1.0f, 0.72f, 0.36f, 1f);
            Color gainCol = new Color(0.66f, 0.94f, 0.68f, 1f);

            bool anyDamage = false;
            bool anyDeath = false;

            for (int i = 0; i < preChoiceSnapshots.Count; i++)
            {
                CrewMetricSnapshot before = preChoiceSnapshots[i];
                CrewMember c = before.Crew;
                if (c == null)
                    continue;

                float hpDelta = c.Health - before.Health;
                float moraleDelta = c.Morale - before.Morale;
                float faithDelta = c.Faith - before.Faith;
                float traumaDelta = c.Trauma - before.Trauma;
                int strDelta = c.Strength - before.Strength;

                if (before.WasAlive && !c.IsAlive)
                {
                    anyDeath = true;
                    TriggerActorReaction(c, ActorReactionKind.DeathFall, 0.58f, Localization.T("ui.exp_cinematic.fallen_short"), damageCol);
                }
                else if (hpDelta <= -1f)
                {
                    anyDamage = true;
                    TriggerActorReaction(c, ActorReactionKind.DamageShake, 0.48f, $"{hpDelta:+0;-0} HP", damageCol);
                }
                else if (traumaDelta >= 1f)
                {
                    anyDamage = true;
                    TriggerActorReaction(c, ActorReactionKind.DamageShake, 0.44f, $"Trauma +{traumaDelta:0}", traumaCol);
                }
                else if (strDelta > 0)
                {
                    TriggerActorReaction(c, ActorReactionKind.Celebrate, 0.55f, $"+{strDelta} {Localization.T("event.stat.strength")}", gainCol);
                }
                else if (faithDelta >= 2f)
                {
                    TriggerActorReaction(c, ActorReactionKind.Celebrate, 0.48f, $"+{faithDelta:0} {Localization.T("event.stat.faith")}", gainCol);
                }
                else if (moraleDelta >= 1f || hpDelta >= 2f)
                {
                    string lbl = hpDelta >= 2f ? $"+{hpDelta:0} HP" : $"+{moraleDelta:0} {Localization.T("event.stat.morale")}";
                    TriggerActorReaction(c, ActorReactionKind.Celebrate, 0.48f, lbl, gainCol);
                }
                else if (c == involved)
                {
                    TriggerActorReaction(c, ActorReactionKind.Lean, 0.45f, null, Color.clear);
                }
            }

            if (anyDeath)
            {
                TriggerStageShake(16f, 0.48f);
                TriggerDamageFlash(1.1f);
            }
            else if (anyDamage)
            {
                TriggerStageShake(10f, 0.34f);
                TriggerDamageFlash(0.8f);
            }
        }

        private void TriggerActorReaction(
            CrewMember crew,
            ActorReactionKind kind,
            float duration,
            string floatText,
            Color floatColor)
        {
            if (crew == null)
                return;

            for (int i = 0; i < cinematicActors.Count; i++)
            {
                CinematicActorVisual av = cinematicActors[i];
                if (av == null || av.Crew != crew)
                    continue;

                if (kind == ActorReactionKind.DeathFall)
                    av.IsDeadDismissed = true;
                else if (av.IsDeadDismissed)
                    continue;

                av.Reaction = kind;
                av.ReactDuration = Mathf.Max(0.15f, duration);
                av.ReactTimer = av.ReactDuration;

                if (!string.IsNullOrEmpty(floatText) && av.FloatLabel != null)
                {
                    av.FloatLabel.text = floatText;
                    av.FloatLabel.style.color = floatColor;
                    av.FloatLabel.style.opacity = 1f;
                    av.FloatTimer = 1.4f;
                }
            }

            if (!string.IsNullOrEmpty(floatText))
            {
                for (int i = 0; i < cinematicPortraits.Count; i++)
                {
                    CinematicPortraitVisual pv = cinematicPortraits[i];
                    if (pv == null || pv.Crew != crew)
                        continue;

                    if (kind == ActorReactionKind.DamageShake || kind == ActorReactionKind.DeathFall)
                        pv.FlashTimer = 0.72f;

                    if (pv.DeltaLabel != null)
                    {
                        pv.DeltaLabel.text = floatText;
                        pv.DeltaLabel.style.color = floatColor;
                        pv.DeltaLabel.style.opacity = 1f;
                        pv.DeltaTimer = 1.75f;
                    }
                }
            }
        }

        private void UpdateCinematicStageAnimation(float dt)
        {
            float now = Time.unscaledTime;

            Vector2 shakeOffset = Vector2.zero;
            if (stageShakeTimer > 0f)
            {
                stageShakeTimer = Mathf.Max(0f, stageShakeTimer - dt);
                float decay = stageShakeTimer / Mathf.Max(0.01f, stageShakeDuration);
                shakeOffset = new Vector2(
                    Mathf.Sin(now * 58f) * stageShakeIntensity * decay,
                    Mathf.Cos(now * 47f) * (stageShakeIntensity * 0.5f) * decay);
                if (stageShakeTimer <= 0f)
                    stageShakeIntensity = 0f;
            }

            if (damageFlashTimer > 0f && expeditionDamageFlash != null)
            {
                damageFlashTimer = Mathf.Max(0f, damageFlashTimer - dt);
                expeditionDamageFlash.style.opacity = Mathf.Clamp01(damageFlashTimer / DamageFlashDuration) * 0.78f;
            }

            if (hudDeltaTimer > 0f)
            {
                hudDeltaTimer = Mathf.Max(0f, hudDeltaTimer - dt);
                float deltaAlpha = hudDeltaTimer > 0.5f ? 1f : Mathf.Clamp01(hudDeltaTimer / 0.5f);
                if (expeditionFoodDelta != null) expeditionFoodDelta.style.opacity = deltaAlpha;
                if (expeditionMatsDelta != null) expeditionMatsDelta.style.opacity = deltaAlpha;
                if (expeditionIntegrityDelta != null) expeditionIntegrityDelta.style.opacity = deltaAlpha;
                if (hudDeltaTimer <= 0f)
                {
                    Hide(expeditionFoodDelta);
                    Hide(expeditionMatsDelta);
                    Hide(expeditionIntegrityDelta);
                }
            }

            // 1. Parallax, zoom y micro-sacudida del splash art y escenario
            if (expeditionBackdropImage != null)
            {
                parallaxCurrent = Vector2.Lerp(parallaxCurrent, parallaxTarget, 1f - Mathf.Exp(-6f * dt));
                splashZoomCurrent = Mathf.Lerp(splashZoomCurrent, splashZoomTarget, 1f - Mathf.Exp(-3.5f * dt));
                expeditionBackdropImage.style.translate = new Translate(parallaxCurrent.x + shakeOffset.x, parallaxCurrent.y + shakeOffset.y, 0f);
                expeditionBackdropImage.style.scale = new Scale(new Vector2(splashZoomCurrent, splashZoomCurrent));
            }
            if (expeditionStageActors != null)
                expeditionStageActors.style.translate = new Translate(shakeOffset.x * 1.1f, shakeOffset.y * 0.8f, 0f);

            // 2. Partículas ambientales ligeras
            for (int i = 0; i < cinematicParticles.Count; i++)
            {
                AmbientParticleVisual p = cinematicParticles[i];
                p.X += (p.Vx + Mathf.Sin(now * 1.3f + p.Phase) * 8f) * dt;
                p.Y += p.Vy * dt;

                if (p.X > ReferenceWidth + 20f) p.X = -20f;
                else if (p.X < -20f) p.X = ReferenceWidth + 20f;

                if (p.Y > ReferenceHeight * 0.78f) p.Y = -12f;
                else if (p.Y < -16f) p.Y = ReferenceHeight * 0.76f;

                p.Element.style.left = p.X;
                p.Element.style.top = p.Y;
                float twinkle = 0.75f + 0.25f * Mathf.Sin(now * 2.4f + p.Phase);
                p.Element.style.opacity = p.BaseAlpha * twinkle;
            }

            // 3. Tokens de cuerpo completo (entrada suave + idle + Opción A March / Opción B Batida + caída por muerte)
            int totalActors = cinematicActors.Count;
            for (int i = 0; i < totalActors; i++)
            {
                CinematicActorVisual av = cinematicActors[i];
                if (av == null || av.FullBodyImage == null)
                    continue;

                if (av.IsDeadDismissed && av.Reaction != ActorReactionKind.DeathFall)
                {
                    av.FullBodyImage.style.opacity = 0f;
                    av.FullBodyImage.tintColor = Color.white;
                    if (av.Shadow != null) av.Shadow.style.opacity = 0f;
                    if (av.FlashOverlay != null) av.FlashOverlay.style.opacity = 0f;
                }
                else
                {
                    if (av.EntranceDelay > 0f)
                        av.EntranceDelay = Mathf.Max(0f, av.EntranceDelay - dt);
                    else if (av.EntranceProgress < 1f)
                        av.EntranceProgress = Mathf.Min(1f, av.EntranceProgress + dt / 0.36f);

                    float enterEase = Mathf.SmoothStep(0f, 1f, av.EntranceProgress);
                    float enterOffsetY = (1f - enterEase) * 26f;

                    bool alive = av.Crew != null && av.Crew.IsAlive && !av.IsDeadDismissed;
                    float idleBob = alive ? Mathf.Sin(now * 1.6f + i * 0.9f) * 2.2f : 0f;
                    float idleRot = alive ? Mathf.Sin(now * 1.15f + i * 1.3f) * 1.4f : 0f;

                    float offsetX = 0f;
                    float offsetY = idleBob + enterOffsetY;
                    float rot = idleRot;
                    float actorScale = 1f;
                    float flashAlpha = 0f;
                    float bodyOpacity = enterEase;
                    float shadowOpacity = enterEase * 0.9f;
                    float slotCenterOffset = i - (totalActors - 1) * 0.5f;

                    if (av.ReactTimer > 0f)
                    {
                        av.ReactTimer = Mathf.Max(0f, av.ReactTimer - dt);
                        float progress = 1f - (av.ReactTimer / Mathf.Max(0.01f, av.ReactDuration));

                        switch (av.Reaction)
                        {
                            case ActorReactionKind.Jump:
                            case ActorReactionKind.Celebrate:
                                float arc = Mathf.Sin(progress * Mathf.PI);
                                offsetY -= arc * (av.Reaction == ActorReactionKind.Celebrate ? 18f : 11f);
                                break;
                            case ActorReactionKind.Lean:
                                rot += Mathf.Sin(progress * Mathf.PI) * 6f;
                                break;
                            case ActorReactionKind.DamageShake:
                                offsetX += Mathf.Sin(progress * Mathf.PI * 7f) * 10f * (1f - progress);
                                flashAlpha = (1f - progress) * 0.78f;
                                break;
                            case ActorReactionKind.ExploreMarch:
                                float walkT = Mathf.Clamp01(progress / 0.88f);
                                offsetX = -slotCenterOffset * 34f * Mathf.SmoothStep(0f, 1f, walkT);
                                offsetY = -Mathf.Abs(Mathf.Sin(walkT * Mathf.PI * 5f)) * 10f - walkT * 14f;
                                rot = Mathf.Sin(walkT * Mathf.PI * 5f) * 5.2f;
                                actorScale = Mathf.Lerp(1f, 0.76f, walkT);
                                bodyOpacity = progress < 0.45f ? 1f : Mathf.Lerp(1f, 0f, Mathf.Clamp01((progress - 0.45f) / 0.45f));
                                shadowOpacity = bodyOpacity * 0.85f;
                                break;
                            case ActorReactionKind.ExploreScatter:
                                float scatterDir = Mathf.Abs(slotCenterOffset) > 0.05f ? Mathf.Sign(slotCenterOffset) : 1f;
                                float scatterAmp = (slotCenterOffset * 58f) + (scatterDir * 16f);
                                if (progress < 0.46f)
                                {
                                    float outT = Mathf.SmoothStep(0f, 1f, progress / 0.46f);
                                    offsetX = scatterAmp * outT;
                                    offsetY = -Mathf.Abs(Mathf.Sin(outT * Mathf.PI * 4f)) * 9f;
                                    rot = Mathf.Sin(outT * Mathf.PI * 4f) * 5f;
                                    actorScale = Mathf.Lerp(1f, 0.88f, outT);
                                }
                                else if (progress < 0.72f)
                                {
                                    float searchT = (progress - 0.46f) / 0.26f;
                                    offsetX = scatterAmp;
                                    offsetY = Mathf.Abs(Mathf.Sin(searchT * Mathf.PI * 2f)) * 5f;
                                    rot = scatterDir * 9f * Mathf.Sin(searchT * Mathf.PI * 2f);
                                    actorScale = 0.88f;
                                }
                                else
                                {
                                    float backT = Mathf.SmoothStep(0f, 1f, (progress - 0.72f) / 0.28f);
                                    offsetX = Mathf.Lerp(scatterAmp, 0f, backT);
                                    offsetY = -Mathf.Abs(Mathf.Sin(backT * Mathf.PI * 3f)) * 8f;
                                    rot = Mathf.Sin(backT * Mathf.PI * 3f) * 4f;
                                    actorScale = Mathf.Lerp(0.88f, 1f, backT);
                                }
                                shadowOpacity = 0.88f;
                                break;
                            case ActorReactionKind.DeathFall:
                                float fallEase = Mathf.SmoothStep(0f, 1f, progress);
                                offsetX += Mathf.Sin(progress * Mathf.PI * 5f) * 8f * (1f - progress);
                                offsetY += fallEase * 52f;
                                rot += fallEase * 28f;
                                flashAlpha = (1f - fallEase) * 0.85f;
                                bodyOpacity = 1f - Mathf.SmoothStep(0.32f, 1f, progress);
                                shadowOpacity = (1f - fallEase) * 0.85f;
                                if (av.ReactTimer <= 0f)
                                {
                                    av.Reaction = ActorReactionKind.None;
                                    bodyOpacity = 0f;
                                    shadowOpacity = 0f;
                                }
                                break;
                        }
                    }

                    av.FullBodyImage.style.opacity = bodyOpacity;
                    av.FullBodyImage.style.translate = new Translate(offsetX, offsetY, 0f);
                    av.FullBodyImage.style.rotate = new Rotate(Angle.Degrees(rot));
                    av.FullBodyImage.style.scale = new Scale(new Vector2(actorScale, actorScale));
                    av.FullBodyImage.tintColor = Color.Lerp(Color.white, new Color(0.95f, 0.26f, 0.22f, 1f), flashAlpha);
                    if (av.Shadow != null)
                    {
                        av.Shadow.style.opacity = shadowOpacity;
                        av.Shadow.style.translate = new Translate(offsetX, 0f, 0f);
                        av.Shadow.style.scale = new Scale(new Vector2(actorScale, actorScale));
                    }
                    if (av.FlashOverlay != null) av.FlashOverlay.style.opacity = 0f;
                }

                if (av.FloatTimer > 0f && av.FloatLabel != null)
                {
                    av.FloatTimer = Mathf.Max(0f, av.FloatTimer - dt);
                    float t = 1f - (av.FloatTimer / 1.4f);
                    av.FloatLabel.style.translate = new Translate(0f, -t * 32f, 0f);
                    av.FloatLabel.style.opacity = t < 0.7f ? 1f : Mathf.Clamp01((1f - t) / 0.3f);
                }
            }

            // 4. Retratos (flash de daño y texto flotante)
            for (int i = 0; i < cinematicPortraits.Count; i++)
            {
                CinematicPortraitVisual pv = cinematicPortraits[i];
                if (pv == null)
                    continue;

                if (pv.FlashTimer > 0f)
                {
                    pv.FlashTimer = Mathf.Max(0f, pv.FlashTimer - dt);
                    bool redPulse = Mathf.Sin(pv.FlashTimer * 28f) > 0f;
                    pv.Frame?.EnableInClassList("is-damaged", redPulse && pv.FlashTimer > 0f);
                }
                else
                {
                    pv.Frame?.RemoveFromClassList("is-damaged");
                }

                if (pv.DeltaTimer > 0f && pv.DeltaLabel != null)
                {
                    pv.DeltaTimer = Mathf.Max(0f, pv.DeltaTimer - dt);
                    float t = 1f - (pv.DeltaTimer / 1.75f);
                    pv.DeltaLabel.style.translate = new Translate(0f, -t * 20f, 0f);
                    pv.DeltaLabel.style.opacity = t < 0.7f ? 1f : Mathf.Clamp01((1f - t) / 0.3f);
                }
            }
        }
    }
}
