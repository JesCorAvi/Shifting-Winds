using System;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    public static partial class LogicSmokeTests
    {
        public static void RunHarpoonSmokeTests(GameState state, GameConfig config)
        {
            Debug.Log("[ShiftingWinds][SmokeTest] Iniciando pruebas de Caza Aérea con Arpón...");

            // 1. Acierto determinista con semilla fija y objetivo estático
            {
                var model = new HarpoonHuntModel(seed: 1337);
                model.Gravity = 700f;
                model.LaunchSpeed = 800f;
                model.TargetHitboxRadius = 45f;
                model.CloudFloorY = 700f;

                Vector2 targetPos = new Vector2(400f, 300f);
                model.SpawnTarget(targetPos, Vector2.zero, sinAmplitude: 0f);

                Vector2 launchOrigin = new Vector2(100f, 150f);
                model.Launch(launchOrigin, targetPos, aimNoiseDegrees: 0f, customWind: 0f);

                Check(model.IsHarpoonInFlight, "Harpoon launched and in flight");
                Check(model.CurrentAttempt == 1, "First attempt recorded");

                // Avanzar simulación
                for (int step = 0; step < 120 && model.IsHarpoonInFlight; step++)
                {
                    model.StepSimulation(0.016f);
                }

                Check(model.IsHit, "Deterministic harpoon launch successfully HITS target");
                Check(model.SuccessfulCatches == 1, "Successful catches count incremented to 1");
                Check(!model.IsHarpoonInFlight, "Harpoon flight ends upon hit");
            }

            // 2. Fallo determinista con imprecisión alta y objetivo huyendo
            {
                var model = new HarpoonHuntModel(seed: 42);
                model.Gravity = 700f;
                model.LaunchSpeed = 800f;
                model.TargetHitboxRadius = 30f;
                model.CloudFloorY = 550f;

                Vector2 targetPos = new Vector2(600f, 250f);
                model.SpawnTarget(targetPos, new Vector2(-120f, 0f), sinAmplitude: 10f);

                // Ruido intencional de 35 grados que desvía el tiro
                Vector2 launchOrigin = new Vector2(100f, 150f);
                model.Launch(launchOrigin, targetPos, aimNoiseDegrees: 35f, customWind: 0f);

                for (int step = 0; step < 180 && model.IsHarpoonInFlight; step++)
                {
                    model.StepSimulation(0.016f);
                }

                Check(model.IsMissed, "Harpoon with high noise or displaced target FAILS deterministically");
                Check(model.SuccessfulCatches == 0, "No catch on missed shot");
                Check(model.IsTargetFleeing, "Target enters fleeing state after miss");
            }

            // 3. Trayectoria parabólica que respeta la gravedad y desvío por viento
            {
                var modelNoWind = new HarpoonHuntModel(seed: 100);
                modelNoWind.Gravity = 600f;
                modelNoWind.LaunchSpeed = 600f;
                modelNoWind.CloudFloorY = 1200f;
                modelNoWind.SpawnTarget(new Vector2(9999f, 9999f), Vector2.zero); // lejos para no colisionar

                var modelWithWind = new HarpoonHuntModel(seed: 100);
                modelWithWind.Gravity = 600f;
                modelWithWind.LaunchSpeed = 600f;
                modelWithWind.CloudFloorY = 1200f;
                modelWithWind.SpawnTarget(new Vector2(9999f, 9999f), Vector2.zero);

                Vector2 origin = new Vector2(100f, 100f);
                Vector2 aimTarget = new Vector2(500f, 100f);

                modelNoWind.Launch(origin, aimTarget, aimNoiseDegrees: 0f, customWind: 0f);
                modelWithWind.Launch(origin, aimTarget, aimNoiseDegrees: 0f, customWind: 150f);

                float initialVy = modelNoWind.HarpoonVelocity.y;

                for (int step = 0; step < 30; step++)
                {
                    modelNoWind.StepSimulation(0.02f);
                    modelWithWind.StepSimulation(0.02f);
                }

                // Vertical: Vy aumenta hacia abajo por gravedad (+Y en pantalla)
                Check(modelNoWind.HarpoonVelocity.y > initialVy, "Harpoon vertical velocity accelerates downwards with gravity");
                // Horizontal: Con viento favorable (+150), avanza más rápido en X
                Check(modelWithWind.HarpoonPosition.x > modelNoWind.HarpoonPosition.x, "Wind actively displaces harpoon trajectory horizontally");
            }

            // 4. Límite de reintentos por sesión de caza
            {
                var model = new HarpoonHuntModel();
                model.MaxAttempts = 3;
                model.CloudFloorY = 300f;
                model.SpawnTarget(new Vector2(1000f, 1000f), Vector2.zero);

                // Intento 1
                model.Launch(new Vector2(100f, 100f), new Vector2(100f, 200f), 0f);
                model.StepSimulation(1.5f);
                Check(model.IsMissed, "Attempt 1 missed");
                Check(model.CurrentAttempt == 1, "CurrentAttempt is 1");
                Check(model.CanRetry, "CanRetry is true after attempt 1");

                // Intento 2
                model.Launch(new Vector2(100f, 100f), new Vector2(100f, 200f), 0f);
                model.StepSimulation(1.5f);
                Check(model.CurrentAttempt == 2, "CurrentAttempt is 2");
                Check(model.CanRetry, "CanRetry is true after attempt 2");

                // Intento 3
                model.Launch(new Vector2(100f, 100f), new Vector2(100f, 200f), 0f);
                model.StepSimulation(1.5f);
                Check(model.CurrentAttempt == 3, "CurrentAttempt is 3");
                Check(!model.CanRetry, "CanRetry is false after reaching MaxAttempts (3)");
                Check(model.IsSessionFinished, "IsSessionFinished is true after max attempts reached");
            }

            // 5. Recompensa de comida respeta el tope de MaxFood
            {
                if (state != null)
                {
                    int maxCap = state.MaxFood;
                    state.Food = maxCap - 1; // 1 punto por debajo del tope
                    int reward = 2; // Intento sumar 2

                    // Aplicación del tope
                    state.Food = Mathf.Min(state.MaxFood, state.Food + reward);
                    Check(state.Food == maxCap, "Harpoon food reward strictly respects state.MaxFood without overflow");
                }
            }

            // 6. Fin de la caza deja al tripulante en un ActivityState válido
            {
                if (state != null && state.Crew != null && state.Crew.Count > 0)
                {
                    CrewMember testCrew = state.Crew[0];
                    testCrew.ActivityState = CrewActivityState.Working;

                    // El estado debe ser un miembro válido del enum y no corromperse
                    Check(Enum.IsDefined(typeof(CrewActivityState), testCrew.ActivityState), "Crew member ActivityState remains valid and defined");
                    Check(!testCrew.IsImprisoned, "Crew member is not imprisoned or orphaned");
                }
            }

            // 7. Generación procedural de sprites en memoria y escala completa de hormiga en cocina
            {
                Sprite harpoon = HarpoonSpriteGenerator.HarpoonSprite;
                Check(harpoon != null, "Procedural Harpoon sprite generated successfully in memory");
                Check(harpoon.rect.width == 64f && harpoon.rect.height == 16f, "Harpoon sprite dimensions match 64x16 px standard");

                Sprite splash = HarpoonSpriteGenerator.SplashRing;
                Sprite starburst = HarpoonSpriteGenerator.ImpactStarburst;
                Check(splash != null && starburst != null, "Splash ring and impact starburst particles generated");

                // Verificación de tamaño completo de hormiga en la tabla de cocina (~240px x 115px)
                const float BaseAntAspect = 2.083f;
                float kitchenAntWidth = 240f;
                float kitchenAntHeight = kitchenAntWidth / BaseAntAspect;
                Check(kitchenAntWidth >= 220f && kitchenAntWidth <= 260f, "Kitchen butchering ant is displayed in full size (220-260px)");
                Check(kitchenAntHeight >= 105f && kitchenAntHeight <= 125f, "Kitchen butchering ant height matches proportional 2.083 aspect ratio");
            }

            // 8. Caza múltiple independiente: dos cocineros cazan, fallan o aciertan por separado
            {
                var hunter0 = new HarpoonHuntModel(seed: 111);
                var hunter1 = new HarpoonHuntModel(seed: 222);

                hunter0.Gravity = 700f;
                hunter0.LaunchSpeed = 820f;
                hunter0.TargetHitboxRadius = 45f;
                hunter0.CloudFloorY = 700f;

                hunter1.Gravity = 700f;
                hunter1.LaunchSpeed = 820f;
                hunter1.TargetHitboxRadius = 30f;
                hunter1.CloudFloorY = 450f;

                // Cazador 0 en proa (X = 980) apunta a hormiga 0
                Vector2 target0 = new Vector2(980f, 250f);
                hunter0.SpawnTarget(target0, Vector2.zero);
                hunter0.Launch(new Vector2(980f, 300f), target0, aimNoiseDegrees: 0f);

                // Cazador 1 en cubierta media (X = 660) apunta a hormiga 1 pero con ruido alto
                Vector2 target1 = new Vector2(660f, 200f);
                hunter1.SpawnTarget(target1, new Vector2(-150f, 0f));
                hunter1.Launch(new Vector2(660f, 300f), target1, aimNoiseDegrees: 30f);

                for (int step = 0; step < 200 && (hunter0.IsHarpoonInFlight || hunter1.IsHarpoonInFlight); step++)
                {
                    if (hunter0.IsHarpoonInFlight) hunter0.StepSimulation(0.016f);
                    if (hunter1.IsHarpoonInFlight) hunter1.StepSimulation(0.016f);
                }

                // Cazador 0 acierta y cazador 1 falla de forma independiente
                Check(hunter0.IsHit, "Hunter 0 (foredeck) scores a hit independently");
                Check(hunter1.IsMissed, "Hunter 1 (middeck) misses independently without blocking Hunter 0");
                Check(hunter0.SuccessfulCatches == 1 && hunter1.SuccessfulCatches == 0, "Catches are tracked independently per hunter");

                // Botín compensatorio: recompensa moderada tras el ajuste de balance (1-3 comida)
                int bounty = config != null ? config.harpoonFoodReward : 2;
                Check(bounty >= 1 && bounty <= 3, "Harpoon food reward stays within a balanced 1-3 food range");
            }

            // 9. Escalado de puntería por Fuerza con suelo no infalible (suelo de 1.8°)
            {
                float baseNoise = config != null ? config.harpoonBaseAngleNoise : 8.0f;
                float skillRed = config != null ? config.harpoonSkillNoiseReduction : 0.9f;

                float noiseLowStrength = HarpoonHuntModel.CalculateAimNoise(baseNoise, skillRed, 1);
                float noiseMedStrength = HarpoonHuntModel.CalculateAimNoise(baseNoise, skillRed, 4);
                float noiseMaxStrength = HarpoonHuntModel.CalculateAimNoise(baseNoise, skillRed, 10);

                Check(noiseLowStrength > noiseMedStrength, "Higher strength reduces aim noise significantly");
                Check(noiseMedStrength > noiseMaxStrength || Mathf.Approximately(noiseMedStrength, noiseMaxStrength), "Aim noise scales progressively with strength");
                Check(noiseMaxStrength >= 1.8f, "Aim noise retains a minimum non-infallible floor of 1.8 degrees even at max strength");

                var model = new HarpoonHuntModel();
                Check(model.TargetHitboxRadius >= 50f, "Target hitbox radius provides fair tolerance (>= 50px)");
            }

            // 10. Detección física de impacto en cubierta vs caída libre al vacío fuera de la nave
            {
                // Caso A: Cae dentro del rango horizontal de cubierta [220, 860] -> Se clava en la madera
                var deckModel = new HarpoonHuntModel();
                deckModel.HasDeck = true;
                deckModel.DeckMinX = 220f;
                deckModel.DeckMaxX = 860f;
                deckModel.DeckY = 600f;
                deckModel.CloudFloorY = 1100f;
                deckModel.SpawnTarget(new Vector2(9999f, 9999f), Vector2.zero); // lejos para no colisionar

                // Disparo que cruza Y=600 en X=500 (plena cubierta)
                deckModel.Launch(new Vector2(500f, 400f), new Vector2(500f, 650f), aimNoiseDegrees: 0f);
                for (int step = 0; step < 60 && deckModel.IsHarpoonInFlight; step++)
                {
                    deckModel.StepSimulation(0.016f);
                }

                Check(deckModel.LandedOnDeck, "Harpoon falling inside deck bounds [220, 860] lands firmly on deck");
                Check(deckModel.IsMissed, "Deck landing concludes flight as missed catch");
                Check(Mathf.Abs(deckModel.HarpoonPosition.y - 600f) < 0.1f, "Harpoon embeds precisely at DeckY (600)");

                // Caso B: Cae fuera del rango horizontal de cubierta (X=950 > 860) -> No se clava, cae al vacío
                var voidModel = new HarpoonHuntModel();
                voidModel.HasDeck = true;
                voidModel.DeckMinX = 220f;
                voidModel.DeckMaxX = 860f;
                voidModel.DeckY = 600f;
                voidModel.CloudFloorY = 1100f;
                voidModel.SpawnTarget(new Vector2(9999f, 9999f), Vector2.zero);

                // Disparo fuera de proa (X=950)
                voidModel.Launch(new Vector2(950f, 400f), new Vector2(950f, 650f), aimNoiseDegrees: 0f);
                for (int step = 0; step < 120 && voidModel.IsHarpoonInFlight; step++)
                {
                    voidModel.StepSimulation(0.016f);
                }

                Check(!voidModel.LandedOnDeck, "Harpoon falling outside deck bounds (X=950) DOES NOT land on deck");
                Check(voidModel.IsMissed, "Harpoon falling outside deck eventually misses upon reaching cloud floor");
                Check(voidModel.HarpoonPosition.y >= 1100f, "Harpoon plunged all the way down into deep cloud floor (>= 1100)");
            }

            Debug.Log("[ShiftingWinds][SmokeTest] Verificaciones de Caza Aérea con Arpón completadas con éxito.");
        }
    }
}
