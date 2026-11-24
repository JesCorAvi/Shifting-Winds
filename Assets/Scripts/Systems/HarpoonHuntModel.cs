using System;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Modelo matemático y físico puro para la caza aérea con arpón.
    /// Sin dependencias de UI ni de VisualElement, determinista y completamente testeable.
    /// Gestiona la balística con gravedad y viento, el movimiento y huida de la presa,
    /// la colisión geométrica continua (evitando tunneling) y el conteo de intentos.
    /// </summary>
    public class HarpoonHuntModel
    {
        private readonly System.Random rng;

        // Configuración de la física y simulación
        public float Gravity { get; set; } = 720f;
        public float LaunchSpeed { get; set; } = 820f;
        public float WindStrength { get; set; } = 0f;
        public float TargetHitboxRadius { get; set; } = 54f;
        public float CloudFloorY { get; set; } = 620f;
        public int MaxAttempts { get; set; } = 3;

        // Estado de la presa
        public Vector2 TargetPosition { get; private set; }
        public Vector2 TargetVelocity { get; private set; }
        public float TargetBaseY { get; private set; }
        public float SinAmplitude { get; private set; } = 28f;
        public float SinFrequency { get; private set; } = 2.2f;
        public float TargetElapsed { get; private set; }
        public bool IsTargetFleeing { get; private set; }

        // Estado del proyectil (arpón)
        public Vector2 HarpoonPosition { get; private set; }
        public Vector2 HarpoonPrevPosition { get; private set; }
        public Vector2 HarpoonVelocity { get; private set; }
        public float HarpoonAngleDegrees { get; private set; }
        public bool IsHarpoonInFlight { get; private set; }
        public bool IsHit { get; private set; }
        public bool IsMissed { get; private set; }
        public Vector2 HitPoint { get; private set; }
        public float FlightDuration { get; private set; }

        // Configuración de cubierta para detección de clavado
        public bool HasDeck { get; set; } = false;
        public float DeckMinX { get; set; } = 220f;
        public float DeckMaxX { get; set; } = 860f;
        public float DeckY { get; set; } = 605f;
        public bool LandedOnDeck { get; private set; }

        // Gestión de la sesión de caza
        public int CurrentAttempt { get; private set; }
        public int SuccessfulCatches { get; private set; }
        public bool CanRetry => CurrentAttempt < MaxAttempts && SuccessfulCatches == 0;
        public bool IsSessionFinished => SuccessfulCatches > 0 || CurrentAttempt >= MaxAttempts;

        public HarpoonHuntModel(int? seed = null)
        {
            rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
            ResetSession();
        }

        public HarpoonHuntModel(System.Random customRng)
        {
            rng = customRng ?? new System.Random();
            ResetSession();
        }

        /// <summary>
        /// Reinicia la sesión de caza completa.
        /// </summary>
        public void ResetSession()
        {
            CurrentAttempt = 0;
            SuccessfulCatches = 0;
            ResetAttempt();
        }

        /// <summary>
        /// Reinicia el intento actual preparando el proyectil y reposicionando la presa si es necesario.
        /// </summary>
        public void ResetAttempt()
        {
            IsHarpoonInFlight = false;
            IsHit = false;
            IsMissed = false;
            LandedOnDeck = false;
            FlightDuration = 0f;
            HitPoint = Vector2.zero;
            HarpoonPosition = Vector2.zero;
            HarpoonPrevPosition = Vector2.zero;
            HarpoonVelocity = Vector2.zero;
            HarpoonAngleDegrees = 0f;
        }

        /// <summary>
        /// Inicializa la posición y trayectoria de la presa bajo o al lado de la nave.
        /// </summary>
        public void SpawnTarget(Vector2 startPos, Vector2 initialVelocity, float sinAmplitude = 28f, float sinFrequency = 2.2f)
        {
            TargetPosition = startPos;
            TargetVelocity = initialVelocity;
            TargetBaseY = startPos.y;
            SinAmplitude = sinAmplitude;
            SinFrequency = sinFrequency;
            TargetElapsed = 0f;
            IsTargetFleeing = false;
        }

        /// <summary>
        /// Sincroniza directamente la posición del blanco con la entidad de la hormiga ambiental en vuelo.
        /// </summary>
        public void SyncTargetPosition(Vector2 pos, Vector2 vel)
        {
            TargetPosition = pos;
            TargetVelocity = vel;
        }

        /// <summary>
        /// Calcula la imprecisión angular de disparo según las estadísticas SHIFT del cazador (Fuerza).
        /// Conserva un suelo mínimo de 1.8° para evitar que el disparo sea 100% infalible incluso con Fuerza máxima.
        /// </summary>
        public static float CalculateAimNoise(float baseNoise, float skillReduction, int hunterStat)
        {
            float reduction = Mathf.Max(0, hunterStat) * skillReduction;
            return Mathf.Clamp(baseNoise - reduction, 1.8f, baseNoise);
        }

        /// <summary>
        /// Dispara el arpón desde el origen hacia la posición estimada del objetivo.
        /// Se aplica balística compensada, viento e imprecisión angular.
        /// </summary>
        public void Launch(Vector2 origin, Vector2 predictedTarget, float aimNoiseDegrees, float customWind = 0f)
        {
            CurrentAttempt++;
            ResetAttempt();

            WindStrength = customWind;
            HarpoonPosition = origin;
            HarpoonPrevPosition = origin;
            IsHarpoonInFlight = true;

            // Cálculo balístico de intercepción
            Vector2 delta = predictedTarget - origin;
            float dist = delta.magnitude;
            float flightTimeEstimate = Mathf.Max(0.08f, dist / LaunchSpeed);

            // Velocidad media necesaria compensando gravedad y viento
            float neededVx = (delta.x - 0.5f * WindStrength * flightTimeEstimate * flightTimeEstimate) / flightTimeEstimate;
            float neededVy = (delta.y - 0.5f * Gravity * flightTimeEstimate * flightTimeEstimate) / flightTimeEstimate;

            Vector2 baseLaunchDir = new Vector2(neededVx, neededVy).normalized;
            float baseAngle = Mathf.Atan2(baseLaunchDir.y, baseLaunchDir.x) * Mathf.Rad2Deg;

            // Imprecisión estocástica controlada por la semilla / habilidad
            float noise = 0f;
            if (aimNoiseDegrees > 0.01f)
            {
                noise = (float)(rng.NextDouble() * 2.0 - 1.0) * aimNoiseDegrees;
            }

            float finalAngle = (baseAngle + noise) * Mathf.Deg2Rad;
            HarpoonVelocity = new Vector2(Mathf.Cos(finalAngle), Mathf.Sin(finalAngle)) * LaunchSpeed;
            HarpoonAngleDegrees = finalAngle * Mathf.Rad2Deg;
        }

        /// <summary>
        /// Avanza la simulación física en un paso dt (tiempo de juego).
        /// </summary>
        public void StepSimulation(float dt)
        {
            if (dt <= 0.00001f) return;

            UpdateTarget(dt);

            if (!IsHarpoonInFlight) return;

            FlightDuration += dt;
            HarpoonPrevPosition = HarpoonPosition;

            // Integración física de proyectil
            Vector2 vel = HarpoonVelocity;
            vel.x += WindStrength * dt;
            vel.y += Gravity * dt;
            HarpoonVelocity = vel;

            HarpoonPosition += vel * dt;
            HarpoonAngleDegrees = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;

            // Verificación de colisión continua para evitar tunneling a alta velocidad
            if (CheckContinuousCollision(HarpoonPrevPosition, HarpoonPosition, TargetPosition, TargetHitboxRadius, out Vector2 hitPt))
            {
                IsHit = true;
                IsHarpoonInFlight = false;
                HitPoint = hitPt;
                SuccessfulCatches++;
                return;
            }

            // Alerta de huida temprana: si el proyectil desciende y ya superó la cota de la presa sin impactarla
            if (!IsTargetFleeing && HarpoonVelocity.y > 0f && HarpoonPosition.y > TargetPosition.y + 40f)
            {
                TriggerFlee();
            }

            // Verificación de impacto en la cubierta del dirigible
            if (HasDeck && !LandedOnDeck && HarpoonVelocity.y > 0f)
            {
                if (HarpoonPrevPosition.y <= DeckY && HarpoonPosition.y >= DeckY)
                {
                    float t = (DeckY - HarpoonPrevPosition.y) / Mathf.Max(0.001f, HarpoonPosition.y - HarpoonPrevPosition.y);
                    float crossX = Mathf.Lerp(HarpoonPrevPosition.x, HarpoonPosition.x, t);
                    if (crossX >= DeckMinX && crossX <= DeckMaxX)
                    {
                        HarpoonPosition = new Vector2(crossX, DeckY);
                        LandedOnDeck = true;
                        IsMissed = true;
                        IsHarpoonInFlight = false;
                        TriggerFlee();
                        return;
                    }
                }
            }

            // Verificación de fallo por tocar nubes / agua o salir del rango visual
            if (HarpoonPosition.y >= CloudFloorY || HarpoonPosition.x > 2300f || HarpoonPosition.x < -400f)
            {
                IsMissed = true;
                IsHarpoonInFlight = false;
                TriggerFlee();
            }
        }

        /// <summary>
        /// Actualiza la posición y oscilación de la presa.
        /// </summary>
        public void UpdateTarget(float dt)
        {
            TargetElapsed += dt;

            if (IsTargetFleeing)
            {
                // Acelera y huye en picado hacia las nubes profundas
                Vector2 fleeVel = TargetVelocity;
                fleeVel.x *= 1.05f;
                fleeVel.y += 180f * dt;
                TargetVelocity = fleeVel;
                TargetPosition += fleeVel * dt;
            }
            else
            {
                Vector2 cur = TargetPosition;
                cur.x += TargetVelocity.x * dt;
                // Ondulación sinusoidal suave
                cur.y = TargetBaseY + Mathf.Sin(TargetElapsed * SinFrequency) * SinAmplitude;
                TargetPosition = cur;
            }
        }

        /// <summary>
        /// Hace que la presa entre en estado de huida rápida tras un tiro fallido.
        /// </summary>
        public void TriggerFlee()
        {
            if (IsTargetFleeing) return;
            IsTargetFleeing = true;
            float dirX = Mathf.Sign(TargetVelocity.x);
            if (Mathf.Abs(dirX) < 0.1f) dirX = 1f;
            TargetVelocity = new Vector2(dirX * Mathf.Max(320f, Mathf.Abs(TargetVelocity.x) * 2.2f), 80f);
        }

        /// <summary>
        /// Comprobación geométrica segmento-círculo de colisión continua.
        /// </summary>
        public static bool CheckContinuousCollision(Vector2 segStart, Vector2 segEnd, Vector2 circleCenter, float radius, out Vector2 hitPoint)
        {
            Vector2 d = segEnd - segStart;
            float lenSq = d.sqrMagnitude;

            if (lenSq < 0.0001f)
            {
                float dist = Vector2.Distance(segStart, circleCenter);
                if (dist <= radius)
                {
                    hitPoint = segStart;
                    return true;
                }
                hitPoint = Vector2.zero;
                return false;
            }

            // Proyección ortogonal del centro del círculo sobre el segmento
            float t = Mathf.Clamp01(Vector2.Dot(circleCenter - segStart, d) / lenSq);
            Vector2 closestPoint = segStart + t * d;

            float distSq = (circleCenter - closestPoint).sqrMagnitude;
            if (distSq <= radius * radius)
            {
                hitPoint = closestPoint;
                return true;
            }

            hitPoint = Vector2.zero;
            return false;
        }
    }
}
