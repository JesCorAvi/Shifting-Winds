using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public enum HarpoonHuntPhase
    {
        Inactive,
        WaitingForNaturalAnt, // En cubierta en guardia, esperando que una hormiga ambiental cruce naturalmente
        Aiming,               // Apuntando con arpón en ristre hacia la hormiga voladora con arco tenue
        WindUp,               // Anticipación y retroceso corporal (squash & stretch)
        Flight,               // Vuelo balístico con gravedad y viento hacia la hormiga
        HitReaction,          // ¡Impacto! Hit-stop, derribo de la hormiga real del cielo
        MissReaction,         // ¡Fallo! La hormiga se sobresalta y huye acelerando, arpón cae a nubes
        ReelingCatch,         // Recogida de la cuerda arrastrando la hormiga abatida hasta cubierta
        TrophyOnDeck          // La hormiga colosal reposa en cubierta mientras el cocinero la levanta
    }

    public partial class GameUIController
    {
        private class HarpoonHuntSession
        {
            public CrewMember cook;
            public int hunterIndex;
            public HarpoonHuntPhase phase = HarpoonHuntPhase.Inactive;
            public float phaseTimer = 0f;
            public HarpoonHuntModel model;
            public AmbientAntItem targetAnt;
            public Sprite antSprite;
            public float antWidth = 260f;
            public float antHeight = 125f;
            public bool antFacingRight = true;
            public Vector2 cookDeckPos;
            public Vector2 cookHandPos;
            public Vector2 launchTargetPos;
            public Vector2 hitImpactPos;
            public float aimJitter = 0f;
            public float hitStopRemaining = 0f;
            public bool foodAwarded = false;

            // Clavado en cubierta o caída al vacío
            public bool landedOnDeck = false;
            public Vector2 stuckPosition;
            public float stuckAngle = 0f;
            public Vector2 fallPosition;
            public Vector2 fallVelocity;
        }

        private readonly Dictionary<CrewMember, HarpoonHuntSession> activeHunts = new Dictionary<CrewMember, HarpoonHuntSession>();

        private Vector2 SkyToHuntLayer(Vector2 skyPos)
        {
            if (skyElement != null && harpoonHuntLayer != null)
            {
                return skyElement.ChangeCoordinatesTo(harpoonHuntLayer, skyPos);
            }
            if (shipElement != null)
            {
                float left = shipElement.resolvedStyle.left;
                float top = shipElement.resolvedStyle.top;
                return new Vector2(skyPos.x - left, skyPos.y - top);
            }
            return skyPos;
        }

        private Vector2 HuntLayerToSky(Vector2 huntPos)
        {
            if (harpoonHuntLayer != null && skyElement != null)
            {
                return harpoonHuntLayer.ChangeCoordinatesTo(skyElement, huntPos);
            }
            if (shipElement != null)
            {
                float left = shipElement.resolvedStyle.left;
                float top = shipElement.resolvedStyle.top;
                return new Vector2(huntPos.x + left, huntPos.y + top);
            }
            return huntPos;
        }

        private void StartHarpoonHunt(CrewMember cook, Vector2 deckSpot, int hunterIndex = 0)
        {
            if (cook == null) return;

            hunterIndex = Mathf.Clamp(hunterIndex, 0, MaxHunters - 1);
            GameConfig cfg = (controller != null && controller.State != null && controller.State.Config != null)
                ? controller.State.Config
                : (database != null ? database.config : null);

            HarpoonHuntSession session = new HarpoonHuntSession
            {
                cook = cook,
                hunterIndex = hunterIndex,
                phase = HarpoonHuntPhase.WaitingForNaturalAnt,
                phaseTimer = 0f,
                cookDeckPos = deckSpot,
                cookHandPos = new Vector2(deckSpot.x + TokenSize.x * 0.90f, deckSpot.y + TokenSize.y * 0.65f),
                model = new HarpoonHuntModel()
            };

            session.model.HasDeck = true;
            session.model.DeckMinX = 220f;
            session.model.DeckMaxX = 860f;
            session.model.DeckY = deckSpot.y + TokenSize.y - 6f;
            session.model.CloudFloorY = 1100f;

            if (cfg != null)
            {
                session.model.Gravity = cfg.harpoonGravity;
                session.model.TargetHitboxRadius = cfg.harpoonHitboxRadius;
                session.model.MaxAttempts = cfg.harpoonMaxAttempts;
            }
            int hunterStrength = (cook != null) ? cook.Strength : 2;
            float baseSpeed = cfg != null ? cfg.harpoonLaunchSpeed : 820f;
            session.model.LaunchSpeed = Mathf.Clamp(baseSpeed + (hunterStrength - 3) * 35f, 740f, 1020f);

            activeHunts[cook] = session;
            ClearHarpoonVisualsForHunter(hunterIndex);
        }

        private void UpdateHarpoonHuntSession(CrewMember cook, float simDt, float unscaledDt, CrewTokenUI cookToken, bool isDeckView, int hunterIndex = 0)
        {
            if (cook == null || controller == null || controller.State == null)
            {
                if (cook != null) AbortHarpoonHuntSession(cook);
                return;
            }

            if (cookToken != null && cookToken.Pressed)
            {
                AbortHarpoonHuntSession(cook);
                return;
            }

            if (!activeHunts.TryGetValue(cook, out HarpoonHuntSession session) || session == null)
                return;

            int h = session.hunterIndex;
            GameConfig cfg = controller.State.Config ?? (database != null ? database.config : null);

            // Manejo de Hit-stop (~80 ms en tiempo no escalado)
            if (session.hitStopRemaining > 0f)
            {
                session.hitStopRemaining -= unscaledDt;
                UpdateScreenShake(unscaledDt);
                return;
            }

            UpdateScreenShake(unscaledDt);

            if (simDt <= 0.00001f) return;

            session.phaseTimer += simDt;

            // Obtener viento del mapa para la balística
            float mapWindFactor = 0f;
            if (controller.State.Map != null)
            {
                WindPatternDefinition pat = WindSystem.GetActivePattern(controller.State);
                if (pat != null)
                    mapWindFactor = Mathf.Cos(pat.visualWindAngle * Mathf.Deg2Rad);
            }
            float activeWindStrength = mapWindFactor * (cfg != null ? cfg.harpoonWindInfluence : 60f);

            switch (session.phase)
            {
                case HarpoonHuntPhase.WaitingForNaturalAnt:
                {
                    // El cocinero aguarda en su puesto de cubierta vigilando el cielo
                    if (cookToken != null)
                    {
                        cookToken.CurrentLeft = session.cookDeckPos.x;
                        cookToken.CurrentTop = session.cookDeckPos.y;
                        cookToken.Root.style.left = session.cookDeckPos.x;
                        cookToken.Root.style.top = session.cookDeckPos.y + Mathf.Sin(Time.time * 2.2f + h) * 1.5f;
                        cookToken.Character.style.scale = new Scale(new Vector2(1f, 1f));
                        cookToken.Character.style.rotate = new Rotate(Angle.Degrees(-4f + Mathf.Sin(Time.time * 1.8f + h) * 2f));
                        if (cookToken.StatusIcon != null) { cookToken.StatusIcon.text = ""; cookToken.StatusIcon.style.backgroundImage = null; }
                        RenderHarpoonKitOnToken(cookToken, -32f, 0f, Vector2.zero, Time.time, isDeckView);
                    }

                    // Buscar si cruza alguna hormiga ambiental real y libre en el arco de tiro de este cazador
                    Vector2 cookSkyPos = HuntLayerToSky(session.cookDeckPos);
                    float minTargetX = cookSkyPos.x - 380f;
                    float maxTargetX = cookSkyPos.x + 380f;
                    AmbientAntItem passingAnt = FindPassingAntOverShip(minTargetX, maxTargetX);

                    if (passingAnt != null)
                    {
                        float antW = passingAnt.Container.resolvedStyle.width > 20f ? passingAnt.Container.resolvedStyle.width : 260f;
                        float antH = passingAnt.Container.resolvedStyle.height > 20f ? passingAnt.Container.resolvedStyle.height : (antW / BaseAntAspect);
                        session.antWidth = antW;
                        session.antHeight = antH;
                        session.antFacingRight = passingAnt.FlyingRight;

                        passingAnt.IsTargetedByHunter = true;
                        session.targetAnt = passingAnt;
                        session.antSprite = ambientAntSprites[passingAnt.ColorVariationIndex] ?? GetRandomAmbientAntSprite();

                        Vector2 antCenterSky = new Vector2(passingAnt.CurrentX + antW * 0.5f, passingAnt.CurrentY + antH * 0.5f);
                        Vector2 antShipPos = SkyToHuntLayer(antCenterSky);

                        float vx = (passingAnt.FlyingRight ? 1f : -1f) * passingAnt.Speed;
                        session.model.SpawnTarget(antShipPos, new Vector2(vx, 0f), passingAnt.WaveAmplitude, passingAnt.WaveFrequency);

                        session.phase = HarpoonHuntPhase.Aiming;
                        session.phaseTimer = 0f;
                        controller?.AddLog(Localization.T("hunt.sighting", $"¡{cook.FirstName}: Hormiga gigante avistada!"));
                    }
                    break;
                }

                case HarpoonHuntPhase.Aiming:
                {
                    // Si la hormiga se desactivó o salió de pantalla, volver a vigía
                    if (session.targetAnt == null || !session.targetAnt.IsActive)
                    {
                        HideTrajectoryPreview(h);
                        session.phase = HarpoonHuntPhase.WaitingForNaturalAnt;
                        session.phaseTimer = 0f;
                        break;
                    }

                    // Sincronizar posición exacta del centro visual del blanco en el espacio de la capa de caza
                    Vector2 antCenterSky = new Vector2(session.targetAnt.CurrentX + session.antWidth * 0.5f, session.targetAnt.CurrentY + session.antHeight * 0.5f);
                    Vector2 antShipPos = SkyToHuntLayer(antCenterSky);
                    float vx = (session.targetAnt.FlyingRight ? 1f : -1f) * session.targetAnt.Speed;
                    session.model.SyncTargetPosition(antShipPos, new Vector2(vx, 0f));

                    // La Fuerza del cazador gobierna la puntería, velocidad de lanzamiento y anticipación de tiro
                    int hunterStrength = (session.cook != null) ? session.cook.Strength : 2;
                    float baseNoise = cfg != null ? cfg.harpoonBaseAngleNoise : 8.0f;
                    float skillRed = cfg != null ? cfg.harpoonSkillNoiseReduction : 0.9f;
                    float aimNoise = HarpoonHuntModel.CalculateAimNoise(baseNoise, skillRed, hunterStrength);

                    float aimProgress = Mathf.Clamp01(session.phaseTimer / (cfg != null ? cfg.harpoonAimDuration : 1.3f));
                    session.aimJitter = Mathf.Sin(Time.time * 24f + h * 3f) * aimNoise * (1f - aimProgress * 0.6f);

                    float baseSpd = cfg != null ? cfg.harpoonLaunchSpeed : 820f;
                    float launchSpd = Mathf.Clamp(baseSpd + (hunterStrength - 3) * 35f, 740f, 1020f);
                    session.model.LaunchSpeed = launchSpd;
                    float grav = cfg != null ? cfg.harpoonGravity : 720f;

                    // Cálculo balístico de anticipación (Lead Prediction) según la Fuerza del cazador
                    float dist = Vector2.Distance(session.cookHandPos, antShipPos);
                    float flightTime = Mathf.Max(0.08f, dist / launchSpd);
                    float leadCoeff = Mathf.Clamp(0.50f + hunterStrength * 0.075f, 0.45f, 0.94f);
                    Vector2 predictedTarget = antShipPos + new Vector2(vx * flightTime * leadCoeff, 0f);

                    RenderTrajectoryPreview(h, session.cookHandPos, predictedTarget, launchSpd, grav, activeWindStrength, session.aimJitter);

                    float facing = (predictedTarget.x >= session.cookDeckPos.x) ? 1f : -1f;

                    if (cookToken != null)
                    {
                        cookToken.FacingDirection = facing;
                        cookToken.Character.style.scale = new Scale(new Vector2(facing, 1f));
                        float aimAngle = Mathf.Atan2(predictedTarget.y - session.cookHandPos.y, predictedTarget.x - session.cookHandPos.x) * Mathf.Rad2Deg;
                        cookToken.Character.style.rotate = new Rotate(Angle.Degrees(-4f * facing));
                        if (cookToken.StatusIcon != null) { cookToken.StatusIcon.text = ""; cookToken.StatusIcon.style.backgroundImage = null; }
                        RenderHarpoonKitOnToken(cookToken, aimAngle + session.aimJitter, 0f, Vector2.zero, Time.time, isDeckView);
                    }

                    if (session.phaseTimer >= (cfg != null ? cfg.harpoonAimDuration : 1.3f))
                    {
                        HideTrajectoryPreview(h);
                        session.phase = HarpoonHuntPhase.WindUp;
                        session.phaseTimer = 0f;
                        session.launchTargetPos = predictedTarget;
                    }
                    break;
                }

                case HarpoonHuntPhase.WindUp:
                {
                    int hunterStrength = (session.cook != null) ? session.cook.Strength : 2;
                    float baseSpd = cfg != null ? cfg.harpoonLaunchSpeed : 820f;
                    float launchSpd = Mathf.Clamp(baseSpd + (hunterStrength - 3) * 35f, 740f, 1020f);
                    session.model.LaunchSpeed = launchSpd;

                    if (session.targetAnt != null && session.targetAnt.IsActive)
                    {
                        Vector2 antCenterSky = new Vector2(session.targetAnt.CurrentX + session.antWidth * 0.5f, session.targetAnt.CurrentY + session.antHeight * 0.5f);
                        Vector2 antShipPos = SkyToHuntLayer(antCenterSky);
                        float vx = (session.targetAnt.FlyingRight ? 1f : -1f) * session.targetAnt.Speed;
                        session.model.SyncTargetPosition(antShipPos, new Vector2(vx, 0f));

                        float dist = Vector2.Distance(session.cookHandPos, antShipPos);
                        float flightTime = Mathf.Max(0.08f, dist / launchSpd);
                        float leadCoeff = Mathf.Clamp(0.50f + hunterStrength * 0.075f, 0.45f, 0.94f);
                        session.launchTargetPos = antShipPos + new Vector2(vx * flightTime * leadCoeff, 0f);
                    }

                    float windUpDur = cfg != null ? cfg.harpoonWindUpDuration : 0.32f;
                    float t = Mathf.Clamp01(session.phaseTimer / windUpDur);

                    if (cookToken != null)
                    {
                        float facing = (session.launchTargetPos.x >= session.cookDeckPos.x) ? 1f : -1f;
                        cookToken.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Lerp(-4f, -18f, t) * facing));
                        cookToken.Character.style.scale = new Scale(new Vector2(Mathf.Lerp(1f, 1.1f, t) * facing, Mathf.Lerp(1f, 0.88f, t)));
                        if (cookToken.StatusIcon != null) { cookToken.StatusIcon.text = ""; cookToken.StatusIcon.style.backgroundImage = null; }
                    }

                    if (session.phaseTimer >= windUpDur)
                    {
                        float baseNoise = cfg != null ? cfg.harpoonBaseAngleNoise : 8.0f;
                        float skillRed = cfg != null ? cfg.harpoonSkillNoiseReduction : 0.9f;
                        float aimNoise = HarpoonHuntModel.CalculateAimNoise(baseNoise, skillRed, hunterStrength);

                        session.model.Launch(session.cookHandPos, session.launchTargetPos, aimNoise, activeWindStrength);
                        session.phase = HarpoonHuntPhase.Flight;
                        session.phaseTimer = 0f;

                        if (cookToken != null) cookToken.HideFishingKit();
                        if (huntSpearElements[h] != null) huntSpearElements[h].style.display = DisplayStyle.Flex;
                    }
                    break;
                }

                case HarpoonHuntPhase.Flight:
                {
                    // La hormiga sigue volando en el fondo
                    if (session.targetAnt != null && session.targetAnt.IsActive)
                    {
                        Vector2 antCenterSky = new Vector2(session.targetAnt.CurrentX + session.antWidth * 0.5f, session.targetAnt.CurrentY + session.antHeight * 0.5f);
                        Vector2 antShipPos = SkyToHuntLayer(antCenterSky);
                        float vx = (session.targetAnt.FlyingRight ? 1f : -1f) * session.targetAnt.Speed;
                        session.model.SyncTargetPosition(antShipPos, new Vector2(vx, 0f));
                    }

                    // Simulación balística del proyectil
                    session.model.StepSimulation(simDt);

                    Vector2 spearPos = session.model.HarpoonPosition;
                    float spearAngle = session.model.HarpoonAngleDegrees;

                    if (huntSpearElements[h] != null)
                    {
                        huntSpearElements[h].style.left = spearPos.x - 45f;
                        huntSpearElements[h].style.top = spearPos.y - 7f;
                        huntSpearElements[h].style.rotate = new Rotate(Angle.Degrees(spearAngle));
                    }

                    Vector2 spearRingPos = spearPos - new Vector2(Mathf.Cos(spearAngle * Mathf.Deg2Rad), Mathf.Sin(spearAngle * Mathf.Deg2Rad)) * 36f;
                    UpdateHarpoonRope(h, session.cookHandPos, spearRingPos, Mathf.Clamp01(session.model.FlightDuration * 1.5f), 24f);

                    // Impacto con la hormiga (ACIERTO)
                    if (session.model.IsHit)
                    {
                        // Punto exacto donde está la hormiga en el cielo en el instante del impacto
                        Vector2 hitCenterSky = new Vector2(session.targetAnt.CurrentX + session.antWidth * 0.5f, session.targetAnt.CurrentY + session.antHeight * 0.5f);
                        Vector2 exactHitPos = SkyToHuntLayer(hitCenterSky);

                        // Interceptar y retirar la hormiga ambiental del cielo
                        InterceptAmbientAnt(session.targetAnt);

                        session.phase = HarpoonHuntPhase.HitReaction;
                        session.phaseTimer = 0f;
                        session.hitImpactPos = exactHitPos;
                        session.hitStopRemaining = cfg != null ? cfg.harpoonHitStopDuration : 0.08f;

                        TriggerHitStop(session.hitStopRemaining);
                        TriggerScreenShake(5.0f);
                        SpawnImpactSparks(session.hitImpactPos);

                        // Mostrar la presa abatida EXACTAMENTE en la posición de impacto sin ningún salto ni teletransporte
                        Vector2 hitPullDir = session.cookHandPos - exactHitPos;
                        UpdateHuntPreyVisuals(h, session, exactHitPos, session.antWidth, session.antHeight, 0f, LeafcutterAntAnimState.HookedImpact, Vector2.zero, hitPullDir, simDt);

                        controller?.AddLog(Localization.T("hunt.hit", $"¡Blanco directo! {cook.FirstName} arponó una presa"));
                    }
                    // Fallo del disparo (FALLO)
                    else if (session.model.IsMissed)
                    {
                        // La hormiga se asusta y huye acelerando
                        if (session.targetAnt != null && session.targetAnt.IsActive)
                        {
                            session.targetAnt.Speed = Mathf.Max(320f, session.targetAnt.Speed * 2.2f);
                            session.targetAnt.IsTargetedByHunter = false;
                        }

                        session.phase = HarpoonHuntPhase.MissReaction;
                        session.phaseTimer = 0f;

                        if (session.model.LandedOnDeck)
                        {
                            // Clavado firme en las tablas de la cubierta del dirigible
                            session.landedOnDeck = true;
                            session.stuckPosition = session.model.HarpoonPosition;
                            float rawAngle = session.model.HarpoonAngleDegrees;
                            session.stuckAngle = session.model.HarpoonVelocity.x >= 0f
                                ? Mathf.Clamp(rawAngle, 35f, 75f)
                                : Mathf.Clamp(rawAngle, 105f, 145f);

                            SpawnImpactSparks(session.stuckPosition);
                            TriggerScreenShake(1.2f);
                            controller?.AddLog(Localization.T("hunt.miss_deck", $"¡Tiro fallido de {cook.FirstName}! El arpón se clavó en la cubierta"));
                        }
                        else
                        {
                            // Cayó fuera de la nave: continúa cayendo hacia el abismo inferior
                            session.landedOnDeck = false;
                            session.fallPosition = session.model.HarpoonPosition;
                            session.fallVelocity = session.model.HarpoonVelocity;

                            SpawnSplashEffect(session.fallPosition);
                            TriggerScreenShake(1.5f);
                            controller?.AddLog(Localization.T("hunt.miss_void", $"¡Tiro fallido de {cook.FirstName}! El arpón cayó al vacío"));
                        }
                    }
                    break;
                }

                case HarpoonHuntPhase.HitReaction:
                {
                    float shake = Mathf.Sin(Time.time * 36f) * 6f;
                    Vector2 hitPos = new Vector2(session.hitImpactPos.x + shake, session.hitImpactPos.y);
                    Vector2 pullDir = session.cookHandPos - session.hitImpactPos;
                    UpdateHuntPreyVisuals(h, session, hitPos, session.antWidth, session.antHeight, shake * 2f, LeafcutterAntAnimState.HookedImpact, Vector2.zero, pullDir, simDt);

                    if (huntSpearElements[h] != null)
                    {
                        huntSpearElements[h].style.left = session.hitImpactPos.x - 30f;
                        huntSpearElements[h].style.top = session.hitImpactPos.y - 7f;
                        huntSpearElements[h].style.rotate = new Rotate(Angle.Degrees(20f + shake));
                    }

                    UpdateHarpoonRope(h, session.cookHandPos, session.hitImpactPos, 1f, Mathf.Sin(Time.time * 40f) * 4f);

                    if (cookToken != null)
                    {
                        cookToken.Character.style.rotate = new Rotate(Angle.Degrees(-8f + Mathf.Sin(Time.time * 24f) * 3f));
                        if (cookToken.StatusIcon != null) { cookToken.StatusIcon.text = ""; cookToken.StatusIcon.style.backgroundImage = null; }
                    }

                    if (session.phaseTimer >= 1.3f)
                    {
                        session.phase = HarpoonHuntPhase.ReelingCatch;
                        session.phaseTimer = 0f;
                    }
                    break;
                }

                case HarpoonHuntPhase.ReelingCatch:
                {
                    float reelDur = 2.4f;
                    float t = Mathf.Clamp01(session.phaseTimer / reelDur);
                    float smoothT = Mathf.SmoothStep(0f, 1f, t);

                    Vector2 deckLandingSpot = new Vector2(session.cookDeckPos.x + 36f, session.cookDeckPos.y + 4f);
                    Vector2 curAntPos = Vector2.Lerp(session.hitImpactPos, deckLandingSpot, smoothT);
                    curAntPos.y += Mathf.Sin(smoothT * Mathf.PI) * -18f;

                    // Escala continua: desde el tamaño de vuelo (~260px) hasta el tamaño de cubierta (~200px)
                    float curW = Mathf.Lerp(session.antWidth, 200f, smoothT);
                    float curH = curW / BaseAntAspect;

                    Vector2 reelPullDir = session.cookHandPos - curAntPos;
                    Vector2 reelVel = (deckLandingSpot - session.hitImpactPos) / reelDur;
                    UpdateHuntPreyVisuals(h, session, curAntPos, curW, curH, Mathf.Lerp(20f, 8f, smoothT), LeafcutterAntAnimState.Struggling, reelVel, reelPullDir, simDt);

                    if (huntSpearElements[h] != null)
                    {
                        huntSpearElements[h].style.left = curAntPos.x - 30f;
                        huntSpearElements[h].style.top = curAntPos.y - 7f;
                        huntSpearElements[h].style.rotate = new Rotate(Angle.Degrees(Mathf.Lerp(20f, 10f, smoothT)));
                    }

                    UpdateHarpoonRope(h, session.cookHandPos, curAntPos, 1f, 2f);

                    if (cookToken != null)
                    {
                        float pullBob = Mathf.Abs(Mathf.Sin(Time.time * 10f)) * 3.5f;
                        cookToken.Character.style.rotate = new Rotate(Angle.Degrees(-6f + Mathf.Sin(Time.time * 10f) * 4f));
                        cookToken.Root.style.top = session.cookDeckPos.y + pullBob;
                        if (cookToken.StatusIcon != null) { cookToken.StatusIcon.text = ""; cookToken.StatusIcon.style.backgroundImage = null; }
                    }

                    if (session.phaseTimer >= reelDur)
                    {
                        session.phase = HarpoonHuntPhase.TrophyOnDeck;
                        session.phaseTimer = 0f;
                        HideHarpoonRope(h);
                        if (huntSpearElements[h] != null) huntSpearElements[h].style.display = DisplayStyle.None;
                    }
                    break;
                }

                case HarpoonHuntPhase.TrophyOnDeck:
                {
                    float trophyDur = 1.8f;
                    float t = Mathf.Clamp01(session.phaseTimer / trophyDur);

                    Vector2 deckLandingSpot = new Vector2(session.cookDeckPos.x + 36f, session.cookDeckPos.y + 4f);
                    float trophyW = 200f;
                    float trophyH = trophyW / BaseAntAspect;
                    UpdateHuntPreyVisuals(h, session, deckLandingSpot, trophyW, trophyH, 8f, LeafcutterAntAnimState.Captured, Vector2.zero, Vector2.zero, simDt);

                    if (cookToken != null)
                    {
                        float hop = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 3f)) * 3f;
                        cookToken.Root.style.top = session.cookDeckPos.y - hop;
                        cookToken.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(t * Mathf.PI * 3f) * 4f));
                        if (cookToken.StatusIcon != null) { cookToken.StatusIcon.text = ""; cookToken.StatusIcon.style.backgroundImage = null; }

                        if (cookToken.FishingCatchFloat != null)
                        {
                            int reward = cfg != null ? cfg.harpoonFoodReward : 3;
                            cookToken.FishingCatchFloat.style.display = DisplayStyle.Flex;
                            cookToken.FishingCatchFloat.text = $"+{reward}";
                            cookToken.FishingCatchFloat.style.top = Mathf.Lerp(-22f, -48f, t);
                            cookToken.FishingCatchFloat.style.opacity = Mathf.Clamp01(1f - (t - 0.4f) * 1.8f);
                        }
                    }

                    if (session.phaseTimer >= trophyDur)
                    {
                        if (!session.foodAwarded && controller != null && controller.State != null)
                        {
                            session.foodAwarded = true;
                            int reward = cfg != null ? cfg.harpoonFoodReward : 3;
                            controller.State.Food = Mathf.Min(controller.State.MaxFood, controller.State.Food + reward);
                        }

                        CompleteHarpoonHuntToKitchen(cook);
                    }
                    break;
                }

                case HarpoonHuntPhase.MissReaction:
                {
                    float missDur = 1.6f;
                    float t = Mathf.Clamp01(session.phaseTimer / missDur);

                    if (session.landedOnDeck)
                    {
                        // 1. Clavada en cubierta: permanece firme en el punto de impacto con temblor elástico que se atenúa
                        float quiver = Mathf.Sin(session.phaseTimer * 42f) * Mathf.Exp(-session.phaseTimer * 7f) * 6.5f;
                        float currentAngle = session.stuckAngle + quiver;

                        if (huntSpearElements[h] != null)
                        {
                            huntSpearElements[h].style.left = session.stuckPosition.x - 45f;
                            huntSpearElements[h].style.top = session.stuckPosition.y - 7f;
                            huntSpearElements[h].style.rotate = new Rotate(Angle.Degrees(currentAngle));
                            huntSpearElements[h].style.opacity = Mathf.Clamp01(1f - (session.phaseTimer / missDur) * 1.4f);
                        }

                        // Cuerda conectada entre el cazador y la anilla trasera del arpón clavado
                        Vector2 ringPos = session.stuckPosition - new Vector2(Mathf.Cos(currentAngle * Mathf.Deg2Rad), Mathf.Sin(currentAngle * Mathf.Deg2Rad)) * 36f;
                        UpdateHarpoonRope(h, session.cookHandPos, ringPos, 1f, 3f);
                    }
                    else
                    {
                        // 2. Caída fuera de la nave: NO se queda flotando en el aire.
                        // Continúa cayendo acelerando con la gravedad hacia el abismo bajo la pantalla
                        float grav = cfg != null ? cfg.harpoonGravity : 720f;
                        session.fallVelocity.y += grav * simDt;
                        session.fallVelocity.x += activeWindStrength * simDt;
                        session.fallPosition += session.fallVelocity * simDt;
                        float fallAngle = Mathf.Atan2(session.fallVelocity.y, session.fallVelocity.x) * Mathf.Rad2Deg;

                        if (huntSpearElements[h] != null)
                        {
                            huntSpearElements[h].style.left = session.fallPosition.x - 45f;
                            huntSpearElements[h].style.top = session.fallPosition.y - 7f;
                            huntSpearElements[h].style.rotate = new Rotate(Angle.Degrees(fallAngle));
                            huntSpearElements[h].style.opacity = Mathf.Clamp01(1f - (session.phaseTimer / 0.7f));
                        }

                        Vector2 ringPos = session.fallPosition - new Vector2(Mathf.Cos(fallAngle * Mathf.Deg2Rad), Mathf.Sin(fallAngle * Mathf.Deg2Rad)) * 36f;
                        UpdateHarpoonRope(h, session.cookHandPos, ringPos, Mathf.Clamp01(1f - (session.phaseTimer / 0.7f)), 18f);

                        if (session.phaseTimer >= 0.7f)
                        {
                            HideHarpoonRope(h);
                            if (huntSpearElements[h] != null) huntSpearElements[h].style.display = DisplayStyle.None;
                        }
                    }

                    if (cookToken != null)
                    {
                        cookToken.Character.style.rotate = new Rotate(Angle.Degrees(Mathf.Sin(Time.time * 16f) * 4f));
                        if (cookToken.StatusIcon != null) { cookToken.StatusIcon.text = ""; cookToken.StatusIcon.style.backgroundImage = null; }
                    }

                    if (session.phaseTimer >= missDur)
                    {
                        HideHarpoonRope(h);
                        if (huntSpearElements[h] != null) huntSpearElements[h].style.display = DisplayStyle.None;

                        if (session.model.CanRetry)
                        {
                            session.phase = HarpoonHuntPhase.WaitingForNaturalAnt;
                            session.phaseTimer = 0f;
                            session.targetAnt = null;
                            int nextAtt = session.model.CurrentAttempt + 1;
                            int maxAtt = session.model.MaxAttempts;
                            controller?.AddLog(Localization.T("hunt.retry", $"{cook.FirstName}: Esperando otra presa ({nextAtt}/{maxAtt})..."));
                        }
                        else
                        {
                            controller?.AddLog(Localization.T("hunt.exhausted", $"{cook.FirstName}: La presa escapó entre las corrientes"));
                            AbortHarpoonHuntSession(cook);
                        }
                    }
                    break;
                }
            }
        }

        private void CompleteHarpoonHuntToKitchen(CrewMember cook)
        {
            if (cook != null && activeHunts.TryGetValue(cook, out HarpoonHuntSession session))
            {
                if (cookRoutines.TryGetValue(cook, out CookRoutineData routine))
                {
                    routine.phase = CookFishingPhase.ReturnToKitchen;
                    routine.timer = 0f;
                    routine.phaseDuration = 3.2f;
                    routine.startPos = new Vector2(session.cookDeckPos.x + 36f, session.cookDeckPos.y + 4f);
                    routine.targetPos = GetKitchenStationSpot(cook);
                    routine.facing = -1f;
                    routine.beastSprite = session.antSprite ?? GetRandomAmbientAntSprite();
                    routine.foodAwarded = true;
                }

                ClearHarpoonVisualsForHunter(session.hunterIndex);
                activeHunts.Remove(cook);
            }
        }

        private void AbortHarpoonHuntSession(CrewMember cook = null)
        {
            if (cook != null)
            {
                if (activeHunts.TryGetValue(cook, out HarpoonHuntSession session))
                {
                    if (session.targetAnt != null)
                    {
                        session.targetAnt.IsTargetedByHunter = false;
                        session.targetAnt = null;
                    }

                    if (cookRoutines.TryGetValue(cook, out CookRoutineData routine))
                    {
                        routine.phase = CookFishingPhase.ReturnToKitchen;
                        routine.timer = 0f;
                        routine.phaseDuration = 2.8f;
                        routine.startPos = session.cookDeckPos;
                        routine.targetPos = GetKitchenStationSpot(cook);
                        routine.facing = -1f;
                        routine.beastSprite = null;
                        routine.foodAwarded = true;
                    }

                    ClearHarpoonVisualsForHunter(session.hunterIndex);
                    activeHunts.Remove(cook);
                }
            }
            else
            {
                foreach (var kvp in activeHunts)
                {
                    HarpoonHuntSession session = kvp.Value;
                    if (session.targetAnt != null)
                    {
                        session.targetAnt.IsTargetedByHunter = false;
                        session.targetAnt = null;
                    }

                    if (cookRoutines.TryGetValue(session.cook, out CookRoutineData routine))
                    {
                        routine.phase = CookFishingPhase.ReturnToKitchen;
                        routine.timer = 0f;
                        routine.phaseDuration = 2.8f;
                        routine.startPos = session.cookDeckPos;
                        routine.targetPos = GetKitchenStationSpot(session.cook);
                        routine.facing = -1f;
                        routine.beastSprite = null;
                        routine.foodAwarded = true;
                    }

                    ClearHarpoonVisualsForHunter(session.hunterIndex);
                }
                activeHunts.Clear();
                ClearHarpoonHuntVisuals();
            }
        }

        private bool IsHarpoonHuntInProgress()
        {
            return activeHunts.Count > 0;
        }

        private void UpdateHuntPreyVisuals(int h, HarpoonHuntSession session, Vector2 pos, float width, float height, float angle, LeafcutterAntAnimState animState, Vector2 velocity, Vector2 pullDir, float dt)
        {
            if (h < 0 || h >= MaxHunters) return;

            if (huntPreyRigs[h] != null && LeafcutterAntTextureCache.IsLoaded)
            {
                huntPreyRigs[h].style.width = width;
                huntPreyRigs[h].style.height = height;
                huntPreyRigs[h].style.left = pos.x - width * 0.5f;
                huntPreyRigs[h].style.top = pos.y - height * 0.5f;
                huntPreyRigs[h].style.rotate = new Rotate(Angle.Degrees(angle));
                huntPreyRigs[h].SetFlipX(session != null && session.antFacingRight);
                huntPreyRigs[h].SetState(animState);
                huntPreyRigs[h].UpdateAnimation(dt, velocity, pullDir);
                huntPreyRigs[h].style.display = DisplayStyle.Flex;

                if (huntPreyElements[h] != null)
                    huntPreyElements[h].style.display = DisplayStyle.None;
            }
            else if (huntPreyElements[h] != null)
            {
                if (huntPreyRigs[h] != null)
                    huntPreyRigs[h].style.display = DisplayStyle.None;

                huntPreyElements[h].sprite = (session != null ? session.antSprite : null) ?? GetRandomAmbientAntSprite();
                huntPreyElements[h].style.width = width;
                huntPreyElements[h].style.height = height;
                huntPreyElements[h].style.left = pos.x - width * 0.5f;
                huntPreyElements[h].style.top = pos.y - height * 0.5f;
                huntPreyElements[h].style.display = DisplayStyle.Flex;
                huntPreyElements[h].style.scale = new Scale(new Vector2((session != null && session.antFacingRight) ? -1f : 1f, 1f));
                huntPreyElements[h].style.rotate = new Rotate(Angle.Degrees(angle));
            }
        }
    }
}
