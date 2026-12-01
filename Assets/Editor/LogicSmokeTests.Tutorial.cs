using System.Collections.Generic;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    public static partial class LogicSmokeTests
    {
        private static void RunTutorialSmokeTests(GameState state, GameDatabase database)
        {
            if (state == null || database == null)
            {
                Check(false, "RunTutorialSmokeTests received null state or database");
                return;
            }

            Debug.Log("[ShiftingWinds][SmokeTest] Iniciando Smoke Tests del Tutorial Interactivo...");

            // 1. Estado inicial de nueva partida
            GameState testState = GameState.Create(database);
            Check(!testState.TutorialCompleted, "initial game state tutorial is not completed");
            Check(testState.CurrentTutorialStep == TutorialStepId.None, "initial tutorial step is None");
            Check(!testState.IsTutorialActive, "initial tutorial is not active");
            Check(!TutorialSystem.IsLearningProtectionActive(testState), "initial learning protection is false when step is None");

            // 2. Activación del prompt de bienvenida
            TutorialSystem.ShowWelcomePrompt(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.WelcomePrompt, "current step is WelcomePrompt after ShowWelcomePrompt");
            Check(testState.IsTutorialActive, "tutorial is active during WelcomePrompt");
            Check(TutorialSystem.IsLearningProtectionActive(testState), "learning protection is active during WelcomePrompt");
            Check(testState.TutorialStepNumber == 0, "TutorialStepNumber is 0 during WelcomePrompt");

            // 3. Flujo de "Saltar tutorial" desde el inicio
            TutorialSystem.SkipTutorial(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.Completed, "current step is Completed after SkipTutorial");
            Check(testState.TutorialCompleted, "tutorialCompleted is true after SkipTutorial");
            Check(!testState.IsTutorialActive, "tutorial is inactive after SkipTutorial");
            Check(!TutorialSystem.IsLearningProtectionActive(testState), "learning protection is false after SkipTutorial");

            // 4. Reinicio del tutorial y salto a mitad de camino
            TutorialSystem.RestartTutorial(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.TopBarAndClock, "restart resets step to TopBarAndClock (Paso 1/7)");
            Check(!testState.TutorialCompleted, "tutorialCompleted is false after restart");
            Check(testState.IsTutorialActive, "tutorial is active after restart");
            Check(testState.TutorialStepNumber == 1, "TutorialStepNumber is 1 on TopBarAndClock");
            Check(testState.Tutorial.StepDisplay == "1/7", "StepDisplay reports '1/7'");

            // Avanzar a paso 2 y saltar
            TutorialStepId next = TutorialSystem.NextStep(testState);
            Check(next == TutorialStepId.CameraAndViews, "NextStep advances to CameraAndViews");
            Check(testState.TutorialStepNumber == 2, "TutorialStepNumber is 2 on CameraAndViews");
            Check(testState.Tutorial.StepDisplay == "2/7", "StepDisplay reports '2/7'");

            TutorialSystem.SkipTutorial(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.Completed, "SkipTutorial at mid-point sets Completed");
            Check(testState.TutorialCompleted, "tutorialCompleted is true when skipped mid-journey");

            // 5. Avance secuencial, objetivos obligatorios y primera misión (1..7)
            TutorialSystem.StartTutorial(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.TopBarAndClock, "StartTutorial sets TopBarAndClock");
            Check(!testState.TutorialObjectiveCompleted, "new step starts with pending objective");
            Check(!TutorialSystem.CanAdvanceFromObjective(testState), "cannot advance before completing objective");

            // Paso 1: el disparador reactivo completa el objetivo, pero no avanza solo
            bool wrongTrigger = TutorialSystem.TryTriggerReactiveAction(testState, TutorialStepId.RoomsAndBreakdowns);
            Check(!wrongTrigger, "wrong trigger does not complete tutorial");
            Check(testState.CurrentTutorialStep == TutorialStepId.TopBarAndClock, "step remains TopBarAndClock after wrong trigger");

            bool rightTrigger = TutorialSystem.TryTriggerReactiveAction(testState, TutorialStepId.TopBarAndClock);
            Check(rightTrigger, "correct trigger completes the step objective");
            Check(testState.TutorialObjectiveCompleted, "objective completion flag is set");
            Check(TutorialSystem.CanAdvanceFromObjective(testState), "can advance after objective completion");
            Check(testState.CurrentTutorialStep == TutorialStepId.TopBarAndClock, "reactive trigger does not auto-advance");
            TutorialSystem.NextStep(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.CameraAndViews, "advanced to CameraAndViews");
            Check(!testState.TutorialObjectiveCompleted, "objective flag resets on next step");
            Check(TutorialSystem.IsLearningProtectionActive(testState), "learning protection remains true during step 2");

            // Paso 2 -> 3
            Check(TutorialSystem.TryTriggerReactiveAction(testState, TutorialStepId.CameraAndViews), "reactive trigger on camera movement");
            TutorialSystem.NextStep(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.CrewAndShiftStats, "advanced to CrewAndShiftStats");
            Check(testState.TutorialStepNumber == 3, "step number is 3");

            // Paso 3 -> 4
            Check(TutorialSystem.TryTriggerReactiveAction(testState, TutorialStepId.CrewAndShiftStats), "reactive trigger on crew select");
            TutorialSystem.NextStep(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.AutonomousJobQueue, "advanced to AutonomousJobQueue");
            Check(testState.TutorialStepNumber == 4, "step number is 4");

            // Paso 4: cocinero y mecánico distintos
            Check(!TutorialSystem.HasCookAndMechanic(testState), "no cook/mechanic pair before assignment");
            testState.Crew[0].JobPriorities.Add(CrewJobType.Cook);
            testState.Crew[1].JobPriorities.Add(CrewJobType.Repair);
            Check(TutorialSystem.HasCookAndMechanic(testState), "cook and mechanic are detected");
            Check(TutorialSystem.TryCompleteObjective(testState), "step 4 objective completed");
            TutorialSystem.NextStep(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.RoomsAndBreakdowns, "advanced to RoomsAndBreakdowns");
            Check(testState.TutorialStepNumber == 5, "step number is 5");

            // Paso 5: construir al menos una sala nueva
            Check(!TutorialSystem.HasBuiltNewRoom(testState), "no new buildable room before construction");
            int emptySlot = testState.Rooms.FindIndex(r => r != null && !r.IsBuilt);
            RoomDefinition buildDef = database.buildableRooms.Find(r => r != null && r.buildable);
            Check(emptySlot >= 0 && buildDef != null, "empty bay and buildable definition available");
            if (emptySlot >= 0 && buildDef != null)
                Check(testState.TryBuildRoom(emptySlot, buildDef, out _), "tutorial room built successfully");
            Check(TutorialSystem.HasBuiltNewRoom(testState), "new buildable room is detected");
            Check(TutorialSystem.TryCompleteObjective(testState), "step 5 objective completed");
            TutorialSystem.NextStep(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.MapAndWinds, "advanced to MapAndWinds");
            Check(testState.TutorialStepNumber == 6, "step number is 6");
            Check(TutorialSystem.IsLearningProtectionActive(testState), "learning protection is active during MapAndWinds");

            // Paso 6 -> 7
            Check(TutorialSystem.TryTriggerReactiveAction(testState, TutorialStepId.MapAndWinds), "reactive trigger on map open");
            TutorialSystem.NextStep(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.ExpeditionsAndEvents, "advanced to ExpeditionsAndEvents");
            Check(testState.TutorialStepNumber == 7, "step number is 7");
            Check(TutorialSystem.IsLearningProtectionActive(testState), "learning protection covers the first expedition");
            Check(!testState.TutorialObjectiveCompleted, "first expedition objective starts pending");

            // Paso 7: primera expedición resuelta
            testState.TutorialLootObjectiveSeen = true;
            Check(TutorialSystem.TryCompleteObjective(testState), "first expedition objective completed");
            TutorialSystem.NextStep(testState);
            Check(testState.CurrentTutorialStep == TutorialStepId.Completed, "final NextStep sets Completed");
            Check(testState.TutorialCompleted, "TutorialCompleted is true upon finish");
            Check(!testState.IsTutorialActive, "IsTutorialActive is false after finish");
            Check(!TutorialSystem.IsLearningProtectionActive(testState), "learning protection lifts after completion");

            // 6. Localización dinámica en tiempo real (Inglés y Español)
            string[] tutorialKeys = new string[]
            {
                "tutorial.welcome.title",
                "tutorial.welcome.subtitle",
                "tutorial.welcome.desc",
                "tutorial.welcome.start",
                "tutorial.welcome.skip",
                "tutorial.step_badge",
                "tutorial.btn.next",
                "tutorial.btn.finish",
                "tutorial.btn.skip",
                "tutorial.objective_label",
                "tutorial.objective_complete",
                "tutorial.completed.toast",
                "tutorial.topbar.title",
                "tutorial.topbar.desc",
                "tutorial.topbar.obj",
                "tutorial.camera.title",
                "tutorial.camera.desc",
                "tutorial.camera.obj",
                "tutorial.crew.title",
                "tutorial.crew.desc",
                "tutorial.crew.obj",
                "tutorial.jobs.title",
                "tutorial.jobs.desc",
                "tutorial.jobs.obj",
                "tutorial.rooms.title",
                "tutorial.rooms.desc",
                "tutorial.rooms.obj",
                "tutorial.map.title",
                "tutorial.map.desc",
                "tutorial.map.obj",
                "tutorial.expeditions.title",
                "tutorial.expeditions.desc",
                "tutorial.expeditions.obj",
                "tutorial.menu.restart",
                "tutorial.menu.restart_done"
            };

            // Probar Inglés
            Localization.SetLanguage(GameLanguage.English);
            foreach (string key in tutorialKeys)
            {
                string text = Localization.T(key);
                Check(!string.IsNullOrEmpty(text), $"English localization for '{key}' is not empty");
                Check(text != key, $"English localization for '{key}' did not return fallback key");
            }
            Check(Localization.T("tutorial.step_badge", 1) == "STEP 1/7", "English step_badge formatting");
            Check(Localization.T("tutorial.welcome.subtitle", "Test Ship").Contains("Test Ship"), "English welcome subtitle uses ship name");

            // Probar Español
            Localization.SetLanguage(GameLanguage.Spanish);
            foreach (string key in tutorialKeys)
            {
                string text = Localization.T(key);
                Check(!string.IsNullOrEmpty(text), $"Spanish localization for '{key}' is not empty");
                Check(text != key, $"Spanish localization for '{key}' did not return fallback key");
            }
            Check(Localization.T("tutorial.step_badge", 1) == "PASO 1/7", "Spanish step_badge formatting");
            Check(Localization.T("tutorial.welcome.subtitle", "Nave de Prueba").Contains("Nave de Prueba"), "Spanish welcome subtitle uses ship name");

            // 7. Persistencia JSON y retrocompatibilidad
            // Caso A: Guardado y carga con tutorial en curso
            GameState saveSrcState = GameState.Create(database);
            saveSrcState.CurrentTutorialStep = TutorialStepId.RoomsAndBreakdowns;
            saveSrcState.TutorialCompleted = false;

            SaveGameData saveData = new SaveGameData
            {
                shipName = "Test Airship",
                turn = 1,
                tutorialCompleted = saveSrcState.TutorialCompleted,
                currentTutorialStep = (int)saveSrcState.CurrentTutorialStep
            };

            string json = JsonUtility.ToJson(saveData);
            Check(!string.IsNullOrEmpty(json), "Tutorial save JSON serialization success");
            Check(json.Contains("\"tutorialCompleted\":false"), "JSON contains tutorialCompleted: false");
            Check(json.Contains($"\"currentTutorialStep\":{(int)TutorialStepId.RoomsAndBreakdowns}"), "JSON contains currentTutorialStep: 6");

            SaveGameData loadedData = JsonUtility.FromJson<SaveGameData>(json);
            Check(loadedData != null, "Tutorial save JSON parse success");
            Check(loadedData.tutorialCompleted == false, "Parsed tutorialCompleted is false");
            Check((TutorialStepId)loadedData.currentTutorialStep == TutorialStepId.RoomsAndBreakdowns, "Parsed currentTutorialStep is RoomsAndBreakdowns");

            // Caso B: Retrocompatibilidad con partidas antiguas (turn > 1 y campos ausentes)
            string legacyJson = "{\"shipName\":\"Old Vessel\",\"turn\":5,\"food\":20,\"materials\":40,\"integrity\":85.0}";
            SaveGameData legacyData = JsonUtility.FromJson<SaveGameData>(legacyJson);
            Check(legacyData != null, "Legacy save parse success");
            Check(legacyData.turn == 5, "Legacy turn is 5");
            // Simular lógica de carga de SaveSystem:
            bool migratedCompleted = legacyData.tutorialCompleted || (legacyData.turn > 1 && !legacyData.isInitialEmbarkationPending);
            TutorialStepId migratedStep = (TutorialStepId)legacyData.currentTutorialStep;
            Check(migratedCompleted, "Legacy save automatically treated as tutorialCompleted = true");
            Check(migratedStep == TutorialStepId.None, "Legacy save step is None");

            Debug.Log("[ShiftingWinds][SmokeTest] Smoke Tests del Tutorial Interactivo completados con éxito.");
        }
    }
}
