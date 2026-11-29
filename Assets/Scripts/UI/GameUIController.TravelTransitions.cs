using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Máquina de estados y coreografía temporal de las transiciones de llegada/fondeo y despegue/zarpe.
    /// Coordina de forma unificada el frenado, el plegado/desplegado en cascada de las 3 velas,
    /// el viento aparente, la amortiguación del cabeceo y la apertura diferida del saqueo o cierre del mapa.
    /// </summary>
    public partial class GameUIController
    {
        private enum TravelTransitionPhase
        {
            IdleAir,
            Cruising,
            ArrivalSequence,
            Landed,
            TakeoffSequence
        }

        // Duraciones coreográficas de llegada (Frenado -> Enrollado ~1.12s en cascada Popa->Centro->Proa -> Respiro 0.4s)
        private const float ArrivalBrakeDuration = 1.25f;
        private const float ArrivalFoldStart = 0.35f;
        private const float ArrivalFoldPerSailDuration = 0.72f;
        private const float ArrivalCascadeStep = 0.20f;
        private const float ArrivalSettleDuration = 0.40f;
        // Fin del enrollado = 0.35 + 2*0.20 + 0.72 = 1.47s; fin total con respiro = 1.87s
        private const float ArrivalTotalDuration = 1.47f + ArrivalSettleDuration;

        // Duraciones coreográficas de despegue (Desenrollado ~1.15s Proa->Centro->Popa -> Aceleración solapada)
        private const float TakeoffUnfoldPerSailDuration = 0.75f;
        private const float TakeoffCascadeStep = 0.20f;
        private const float TakeoffAccelStart = 0.60f;
        private const float TakeoffAccelDuration = 1.10f;
        // Fin de desenrollado = 2*0.20 + 0.75 = 1.15s; fin de aceleración = 0.60 + 1.10 = 1.70s
        private const float TakeoffTotalDuration = 1.70f;
        private const float ApproachPreBrakeStartProgress = 0.93f;

        private TravelTransitionPhase travelPhase = TravelTransitionPhase.IdleAir;
        private bool travelTransitionInitialized = false;
        private bool wasMainMenuLastFrame = true;
        private bool wasTravelingStateLastFrame = false;
        private bool wasLandedStateLastFrame = false;
        private GameState lastTransitionObservedState = null;

        // Cinemática suavizada consumida en el mismo frame por entorno, hélice y velas
        private float currentAirborneBlend = 1f;     // 0 = fondeado/parado, 1 = en vuelo
        private float currentCruiseBlend = 0f;       // 0 = anclado/esperando ruta, 1 = velocidad de crucero
        private float currentBobDampFactor = 1f;     // 1 = cabeceo aéreo libre, ~0.42 = reposo fondeado
        private float currentApproachPreBrake = 0f;  // 0..1 suavizado en el último 7% del viaje antes de fondear

        // Estado por vela [0=Popa(3), 1=Centro(2), 2=Proa(1)]
        private readonly float[] sailDeployValues = { 1f, 1f, 1f };
        private readonly float[] sailWindSwellValues = { 0f, 0f, 0f };

        // Capturas al inicio de cada transición para interpolación continua sin tirones
        private float transitionElapsed = 0f;
        private float transitionStartAirborne = 1f;
        private float transitionStartCruise = 0f;
        private float transitionStartBobDamp = 1f;
        private float transitionStartWind = 0.45f;
        private readonly float[] transitionStartDeploys = { 1f, 1f, 1f };

        private bool pendingArrivalLootModal = false;

        /// <summary>
        /// Reinicia la máquina de transiciones de vuelo/llegada al regresar al menú principal o reiniciar UI.
        /// </summary>
        private void ResetTravelTransitionState()
        {
            travelTransitionInitialized = false;
            wasTravelingStateLastFrame = false;
            wasLandedStateLastFrame = false;
            pendingArrivalLootModal = false;
        }

        /// <summary>
        /// Actualiza la coreografía de vuelo/llegada/despegue antes de mover el entorno y repintar las velas.
        /// </summary>
        private void UpdateTravelTransitions(float unscaledDt)
        {
            if (controller == null || controller.State == null)
                return;

            GameState state = controller.State;
            bool menuChanged = wasMainMenuLastFrame != isMainMenuActive;
            bool stateChanged = !ReferenceEquals(lastTransitionObservedState, state);

            if (menuChanged || stateChanged)
            {
                wasMainMenuLastFrame = isMainMenuActive;
                lastTransitionObservedState = state;
                travelTransitionInitialized = false;
                pendingArrivalLootModal = false;
            }

            if (isMainMenuActive)
            {
                SnapTravelTransitionState(isLanded: false, isTraveling: false);
                return;
            }

            bool isLanded = state.Map != null && state.Map.IsLanded && state.Map.Travel == null;
            bool isTraveling = !isLanded && state.Map != null && state.Map.IsTraveling;

            if (!travelTransitionInitialized)
            {
                travelTransitionInitialized = true;
                SnapTravelTransitionState(isLanded, isTraveling);
                wasTravelingStateLastFrame = isTraveling;
                wasLandedStateLastFrame = isLanded;
                return;
            }

            // Detección de transición de estado desde la lógica de juego
            if (!wasLandedStateLastFrame && isLanded)
            {
                bool canOfferLoot = wasTravelingStateLastFrame
                                    && MapSystem.CanLoot(state)
                                    && !IsOpen(lootModal)
                                    && !IsOpen(eventModal)
                                    && !IsExpeditionCinematicActive;
                BeginArrivalTransition(canOfferLoot);
            }
            else if (wasLandedStateLastFrame && !isLanded && travelPhase != TravelTransitionPhase.TakeoffSequence)
            {
                BeginTakeoffTransition();
            }
            else if (!isLanded && isTraveling && travelPhase == TravelTransitionPhase.IdleAir)
            {
                travelPhase = TravelTransitionPhase.Cruising;
            }
            else if (!isLanded && !isTraveling && travelPhase == TravelTransitionPhase.Cruising)
            {
                travelPhase = TravelTransitionPhase.IdleAir;
            }

            wasTravelingStateLastFrame = isTraveling;
            wasLandedStateLastFrame = isLanded;

            // Pre-frenado sutil en el tramo final del viaje (>93%) para enlazar sin escalón con el fondeo
            currentApproachPreBrake = 0f;
            if (isTraveling && state.Map != null && state.Map.Travel != null && state.Map.Travel.TotalDurationSeconds > 0.01f)
            {
                float progress = 1f - Mathf.Clamp01(state.Map.Travel.RemainingSeconds / state.Map.Travel.TotalDurationSeconds);
                if (progress > ApproachPreBrakeStartProgress)
                {
                    float t = Mathf.Clamp01((progress - ApproachPreBrakeStartProgress) / (1f - ApproachPreBrakeStartProgress));
                    currentApproachPreBrake = t * t * (3f - 2f * t);
                }
            }

            float dt = Mathf.Max(0f, unscaledDt);
            switch (travelPhase)
            {
                case TravelTransitionPhase.ArrivalSequence:
                    StepArrivalSequence(state, dt);
                    break;

                case TravelTransitionPhase.TakeoffSequence:
                    StepTakeoffSequence(isTraveling, dt);
                    break;

                case TravelTransitionPhase.Landed:
                    currentAirborneBlend = 0f;
                    currentCruiseBlend = 0f;
                    currentBobDampFactor = 0.42f;
                    for (int i = 0; i < 3; i++)
                    {
                        sailDeployValues[i] = 0f;
                        sailWindSwellValues[i] = 0f;
                    }
                    TryOpenPendingArrivalLoot(state);
                    break;

                case TravelTransitionPhase.Cruising:
                    StepAirborneCruiseBlend(targetCruise: Mathf.Lerp(1f, 0.58f, currentApproachPreBrake), dt);
                    break;

                case TravelTransitionPhase.IdleAir:
                default:
                    StepAirborneCruiseBlend(targetCruise: 0f, dt);
                    break;
            }
        }

        /// <summary>
        /// Inicia manualmente la secuencia visible de despegue tras cerrar WINDS &amp; ROUTES.
        /// </summary>
        private void BeginTakeoffTransition()
        {
            pendingArrivalLootModal = false;
            travelPhase = TravelTransitionPhase.TakeoffSequence;
            transitionElapsed = 0f;
            transitionStartAirborne = currentAirborneBlend;
            transitionStartCruise = currentCruiseBlend;
            transitionStartBobDamp = currentBobDampFactor;
            transitionStartWind = currentWindIntensity;
            for (int i = 0; i < 3; i++)
                transitionStartDeploys[i] = sailDeployValues[i];
        }

        private void BeginArrivalTransition(bool offerLootAfterSettle)
        {
            travelPhase = TravelTransitionPhase.ArrivalSequence;
            transitionElapsed = 0f;
            transitionStartAirborne = currentAirborneBlend;
            transitionStartCruise = currentCruiseBlend;
            transitionStartBobDamp = currentBobDampFactor;
            transitionStartWind = currentWindIntensity;
            for (int i = 0; i < 3; i++)
                transitionStartDeploys[i] = sailDeployValues[i];
            pendingArrivalLootModal = offerLootAfterSettle;
        }

        private void SnapTravelTransitionState(bool isLanded, bool isTraveling)
        {
            travelPhase = isLanded
                ? TravelTransitionPhase.Landed
                : (isTraveling ? TravelTransitionPhase.Cruising : TravelTransitionPhase.IdleAir);

            currentAirborneBlend = isLanded ? 0f : 1f;
            currentCruiseBlend = isTraveling ? 1f : 0f;
            currentBobDampFactor = isLanded ? 0.42f : 1f;
            float deploy = isLanded ? 0f : 1f;
            for (int i = 0; i < 3; i++)
            {
                sailDeployValues[i] = deploy;
                sailWindSwellValues[i] = 0f;
            }
        }

        private void StepArrivalSequence(GameState state, float dt)
        {
            transitionElapsed += dt;

            // Fase A: Frenado progresivo (EaseOutCubic) de parallax, hélice, cabeceo y viento aparente
            float brakeT = Mathf.Clamp01(transitionElapsed / ArrivalBrakeDuration);
            float brakeEase = EaseOutCubic(brakeT);
            currentAirborneBlend = Mathf.Lerp(transitionStartAirborne, 0f, brakeEase);
            currentCruiseBlend = Mathf.Lerp(transitionStartCruise, 0f, brakeEase);
            currentBobDampFactor = Mathf.Lerp(transitionStartBobDamp, 0.42f, brakeEase);

            // Fase B: Plegado en cascada (Popa -> Centro -> Proa) con EaseInOutCubic
            for (int i = 0; i < 3; i++)
            {
                float sailStart = ArrivalFoldStart + i * ArrivalCascadeStep;
                float localT = Mathf.Clamp01((transitionElapsed - sailStart) / ArrivalFoldPerSailDuration);
                sailDeployValues[i] = Mathf.Lerp(transitionStartDeploys[i], 0f, EaseInOutCubic(localT));
                sailWindSwellValues[i] = 0f;
            }

            if (pendingArrivalLootModal && (state.IsGameOver || !MapSystem.CanLoot(state) || IsOpen(lootModal) || IsOpen(eventModal) || IsExpeditionCinematicActive))
                pendingArrivalLootModal = false;

            // Fase C: Respiro final de 0.3s en reposo antes de pasar a Landed y abrir el saqueo
            if (transitionElapsed >= ArrivalTotalDuration)
            {
                travelPhase = TravelTransitionPhase.Landed;
                currentAirborneBlend = 0f;
                currentCruiseBlend = 0f;
                currentBobDampFactor = 0.42f;
                for (int i = 0; i < 3; i++)
                    sailDeployValues[i] = 0f;

                TryOpenPendingArrivalLoot(state);
            }
        }

        private void StepTakeoffSequence(bool isTraveling, float dt)
        {
            transitionElapsed += dt;

            // Fase 1: Desenrollado en cascada inversa (Proa -> Centro -> Popa) con EaseOutCubic y pulso elástico de viento
            for (int i = 0; i < 3; i++)
            {
                int reverseCascadeIdx = 2 - i;
                float sailStart = reverseCascadeIdx * TakeoffCascadeStep;
                float localT = Mathf.Clamp01((transitionElapsed - sailStart) / TakeoffUnfoldPerSailDuration);
                float deployEase = EaseOutCubic(localT);
                sailDeployValues[i] = Mathf.Lerp(transitionStartDeploys[i], 1f, deployEase);

                // Overshoot elástico suave al llenarse la vela de aire en la segunda mitad del despliegue
                if (localT > 0.40f && localT < 1f)
                {
                    float swellT = (localT - 0.40f) / 0.60f;
                    sailWindSwellValues[i] = Mathf.Sin(swellT * Mathf.PI) * Mathf.Exp(-swellT * 1.1f) * 0.55f;
                }
                else
                {
                    float tailT = Mathf.Clamp01((transitionElapsed - (sailStart + TakeoffUnfoldPerSailDuration)) / 0.35f);
                    sailWindSwellValues[i] = Mathf.Sin(tailT * Mathf.PI) * 0.14f * (1f - tailT);
                }
            }

            // Fase 2: Aceleración gradual (EaseInCubic) solapada; si el jugador elige ruta mid-despegue, empalma hacia Cruising sin tirones
            float accelT = Mathf.Clamp01((transitionElapsed - TakeoffAccelStart) / TakeoffAccelDuration);
            float accelEase = EaseInCubic(accelT);
            float spoolPreLift = EaseOutCubic(Mathf.Clamp01(transitionElapsed / 0.55f)) * 0.08f;
            float motionEase = Mathf.Max(spoolPreLift, accelEase);

            currentAirborneBlend = Mathf.Lerp(transitionStartAirborne, 1f, motionEase);
            currentBobDampFactor = Mathf.Lerp(transitionStartBobDamp, 1f, motionEase);
            float targetCruise = isTraveling ? 1f : 0f;
            currentCruiseBlend = Mathf.Lerp(transitionStartCruise, targetCruise, accelEase);

            if (transitionElapsed >= TakeoffTotalDuration)
            {
                travelPhase = isTraveling ? TravelTransitionPhase.Cruising : TravelTransitionPhase.IdleAir;
                currentAirborneBlend = 1f;
                currentBobDampFactor = 1f;
                currentCruiseBlend = targetCruise;
                for (int i = 0; i < 3; i++)
                {
                    sailDeployValues[i] = 1f;
                    sailWindSwellValues[i] = 0f;
                }
            }
        }

        private void StepAirborneCruiseBlend(float targetCruise, float dt)
        {
            float step = dt / Mathf.Max(0.25f, travelTransitionDuration);
            currentAirborneBlend = Mathf.MoveTowards(currentAirborneBlend, 1f, step);
            currentBobDampFactor = Mathf.MoveTowards(currentBobDampFactor, 1f, step);
            float cruiseStep = currentApproachPreBrake > 0f ? step * 2.2f : step;
            currentCruiseBlend = Mathf.MoveTowards(currentCruiseBlend, targetCruise, cruiseStep);

            for (int i = 0; i < 3; i++)
            {
                sailDeployValues[i] = Mathf.MoveTowards(sailDeployValues[i], 1f, step * 1.4f);
                sailWindSwellValues[i] = Mathf.MoveTowards(sailWindSwellValues[i], 0f, dt * 3f);
            }
        }

        private void TryOpenPendingArrivalLoot(GameState state)
        {
            if (!pendingArrivalLootModal || state == null)
                return;

            pendingArrivalLootModal = false;
            if (!state.IsGameOver && state.Map != null && state.Map.IsLanded && !state.Map.IsTraveling
                && MapSystem.CanLoot(state) && !IsOpen(lootModal) && !IsOpen(eventModal) && !IsExpeditionCinematicActive)
            {
                OpenLoot();
            }
        }

        private void GetShipMotionValues(
            out float speedMult,
            out float bgSpeed,
            out float deepSpeed,
            out float foreSpeed,
            out float propSpinSpeed,
            out float shadowOpacity)
        {
            float air = Mathf.Clamp01(currentAirborneBlend);
            float cruise = Mathf.SmoothStep(0f, 1f, currentCruiseBlend);

            speedMult = Mathf.Lerp(0.25f, Mathf.Lerp(1.0f, 2.6f, cruise), air);
            bgSpeed = Mathf.Lerp(0f, Mathf.Lerp(12f, 35f, cruise), air);
            deepSpeed = Mathf.Lerp(0f, Mathf.Lerp(20f, 50f, cruise), air);
            foreSpeed = Mathf.Lerp(0f, Mathf.Lerp(95f, 220f, cruise), air);
            propSpinSpeed = Mathf.Lerp(100f, Mathf.Lerp(1400f, 2800f, cruise), air);
            shadowOpacity = Mathf.Lerp(0.82f, 0.65f, air);
        }

        private void GetShipBobFactors(out float bobDamp, out float cruiseFactor)
        {
            bobDamp = currentBobDampFactor;
            cruiseFactor = Mathf.Clamp01(currentCruiseBlend) * Mathf.Clamp01(currentAirborneBlend);
        }

        private void GetSailTransitionState(int sailIndex, out float fold, out float swellPulse, out float windAttenuation)
        {
            // Orden de cascada: Popa (3 -> idx 0), Centro (2 -> idx 1), Proa (1 -> idx 2)
            int arrIdx = sailIndex == 3 ? 0 : (sailIndex == 2 ? 1 : 2);
            float deploy = Mathf.Clamp01(sailDeployValues[arrIdx]);
            fold = 1f - deploy;
            swellPulse = sailWindSwellValues[arrIdx];

            // Durante los primeros instantes del frenado de llegada, el viento aparente cede primero;
            // al final del viaje (>93%) ya empieza a suavizarse antes de fondear.
            if (travelPhase == TravelTransitionPhase.ArrivalSequence)
            {
                float windDropT = EaseOutCubic(Mathf.Clamp01(transitionElapsed / 0.65f));
                float startNorm = Mathf.Clamp01(transitionStartWind);
                windAttenuation = Mathf.Lerp(Mathf.Max(0.45f, startNorm), 0.18f, windDropT);
            }
            else if (travelPhase == TravelTransitionPhase.Cruising && currentApproachPreBrake > 0f)
            {
                windAttenuation = Mathf.Lerp(1f, 0.72f, currentApproachPreBrake);
            }
            else
            {
                windAttenuation = 1f;
            }
        }

        private static float EaseOutCubic(float t)
        {
            float inv = 1f - Mathf.Clamp01(t);
            return 1f - inv * inv * inv;
        }

        private static float EaseInCubic(float t)
        {
            float c = Mathf.Clamp01(t);
            return c * c * c;
        }

        private static float EaseInOutCubic(float t)
        {
            float c = Mathf.Clamp01(t);
            return c < 0.5f
                ? 4f * c * c * c
                : 1f - Mathf.Pow(-2f * c + 2f, 3f) * 0.5f;
        }
    }
}
