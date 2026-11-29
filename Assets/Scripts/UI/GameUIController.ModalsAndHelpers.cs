using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        #region Modals & Helpers Fields

        private VisualElement debugModal;
        private Label debugTitle;
        private Label debugNote;
        private Button debugClose;
        private Button debugLanguageButton;
        private Button debugExpIntroButton;
        private const string ExpIntroModePrefsKey = "ShiftingWinds.ExpIntroMode.v1";

        private VisualElement helpModal;
        private Label helpTitle;
        private Label helpSubtitle;
        private Label helpBody;
        private Button helpClose;
        private Button helpCloseBottom;

        private VisualElement gameOverModal;
        private Label gameOverTitle;
        private Label gameOverReason;
        private Label gameOverTurns;
        private Label gameOverSummaryTitle;
        private Label gameOverStats;
        private Label gameOverScore;
        private Label gameOverRecord;
        private Button restartButton;

        // Log Toast & Drawer
        private VisualElement logToast;
        private Label logToastText;
        private float logToastTimer = 0f;
        private VisualElement logHistoryDrawer;
        private Button logHistoryBtn;
        private Button logHistoryClose;
        private int lastSeenLogCount = 0;

        #endregion

        #region Modals & Helpers Logic

        private void UpdateLog()
        {
            IReadOnlyList<string> lines = controller.LogLines;
            if (lines.Count > lastSeenLogCount && lines.Count > 0)
            {
                string latest = lines[lines.Count - 1];
                if (logToastText != null)
                {
                    logToastText.text = latest;
                    logToastTimer = 4.5f;
                    logToast?.RemoveFromClassList("hidden");
                }
                lastSeenLogCount = lines.Count;
            }

            int start = Mathf.Max(0, lines.Count - 25);
            StringBuilder builder = new StringBuilder();
            for (int i = start; i < lines.Count; i++)
            {
                if (builder.Length > 0)
                    builder.Append('\n');
                builder.Append(lines[i]);
            }

            if (logText != null)
                logText.text = builder.Length > 0 ? builder.ToString() : Localization.T("ui.log.empty");
        }

        private void UpdateGameOver(GameState state)
        {
            if (state.IsGameOver && !IsExpeditionCinematicActive)
            {
                HideBuild();
                HideCarnet();
                HideDebug();
                HideRelations();
                HideMap();
                HideLoot();
                HideHelp();
                Hide(eventModal);
                Show(gameOverModal);
                gameOverReason.text = state.GameOverReason;
                gameOverTurns.text = Localization.T("ui.gameover.turns", Mathf.Max(0, state.Turn - 1));

                RunStats stats = controller.Stats;
                int nodes = stats != null ? stats.NodesVisited : 0;
                int events = stats != null ? stats.EventsResolved : 0;
                int lootRuns = stats != null ? stats.LootRuns : 0;
                int recruited = stats != null ? stats.CrewRecruited : 0;
                int lost = stats != null ? stats.CrewLost : 0;
                string threat = DifficultySystem.GetTierName(DifficultySystem.GetTier(state));

                gameOverStats.text = Localization.T(
                    "ui.gameover.stats",
                    nodes,
                    events,
                    lootRuns,
                    recruited,
                    lost,
                    threat);

                gameOverScore.text = Localization.T("ui.gameover.score", controller.RunScore);

                if (controller.IsNewBest)
                {
                    gameOverRecord.text = Localization.T("ui.gameover.new_best", controller.BestScore);
                    gameOverRecord.AddToClassList("is-new-best");
                }
                else
                {
                    gameOverRecord.text = Localization.T("ui.gameover.best", controller.BestScore);
                    gameOverRecord.RemoveFromClassList("is-new-best");
                }
            }
            else
            {
                Hide(gameOverModal);
            }
        }

        private void ToggleHelp()
        {
            if (IsOpen(helpModal))
            {
                HideHelp();
                return;
            }

            OpenHelp();
        }

        private void OpenHelp()
        {
            if (helpModal == null || controller.State == null
                || controller.State.IsGameOver || controller.HasPendingEvent)
            {
                return;
            }

            HideBuild();
            HideCarnet();
            HideDebug();
            HideRelations();
            HideMap();
            HideLoot();
            Show(helpModal);
        }

        private void HideHelp()
        {
            Hide(helpModal);
        }

        private void TryShowOnboarding()
        {
            if (PlayerPrefs.GetInt(OnboardingPrefsKey, 0) != 0)
                return;

            PlayerPrefs.SetInt(OnboardingPrefsKey, 1);
            PlayerPrefs.Save();
            OpenHelp();
        }

        private void ToggleDebug()
        {
            if (controller.State == null || controller.State.IsGameOver)
                return;

            if (IsOpen(debugModal))
            {
                HideDebug();
                return;
            }

            HideBuild();
            HideCarnet();
            HideRelations();
            HideMap();
            HideLoot();
            HideHelp();
            Show(debugModal);
        }

        private void HideDebug()
        {
            Hide(debugModal);
        }

        private ExpeditionBiomeIntroMode GetActiveExpeditionIntroMode()
        {
            int fallback = database != null && database.config != null
                ? (int)database.config.expeditionIntroMode
                : (int)ExpeditionBiomeIntroMode.OptionA_MarchIntoBiome;
            int raw = PlayerPrefs.GetInt(ExpIntroModePrefsKey, fallback);
            return raw == (int)ExpeditionBiomeIntroMode.OptionB_ScatterAndForage
                ? ExpeditionBiomeIntroMode.OptionB_ScatterAndForage
                : ExpeditionBiomeIntroMode.OptionA_MarchIntoBiome;
        }

        private void ToggleExpeditionIntroMode()
        {
            ExpeditionBiomeIntroMode next = GetActiveExpeditionIntroMode() == ExpeditionBiomeIntroMode.OptionA_MarchIntoBiome
                ? ExpeditionBiomeIntroMode.OptionB_ScatterAndForage
                : ExpeditionBiomeIntroMode.OptionA_MarchIntoBiome;

            PlayerPrefs.SetInt(ExpIntroModePrefsKey, (int)next);
            PlayerPrefs.Save();
            if (database != null && database.config != null)
                database.config.expeditionIntroMode = next;

            RefreshExpeditionIntroModeButtons();
        }

        private void RefreshExpeditionIntroModeButtons()
        {
            bool isB = GetActiveExpeditionIntroMode() == ExpeditionBiomeIntroMode.OptionB_ScatterAndForage;
            if (debugExpIntroButton != null)
                debugExpIntroButton.text = Localization.T(isB ? "ui.debug.exp_intro_b" : "ui.debug.exp_intro_a");

            if (expeditionIntroModeBtn != null)
                expeditionIntroModeBtn.text = Localization.T(isB ? "ui.exp_cinematic.intro_toggle_b" : "ui.exp_cinematic.intro_toggle_a");

            if (IsExpeditionCinematicActive && cinematicPhase == ExpeditionCinematicPhase.VignetteArrival && expeditionContinueBtn != null)
                expeditionContinueBtn.text = Localization.T(isB ? "ui.exp_cinematic.explore_b" : "ui.exp_cinematic.explore_a");
        }

        private bool IsAnyModalOpen()
        {
            return IsOpen(embarkModal)
                || IsOpen(carnetModal)
                || IsOpen(characterEditorModal)
                || IsOpen(helpModal)
                || IsOpen(mapModal)
                || IsOpen(lootModal)
                || IsOpen(relationsModal)
                || IsOpen(buildModal)
                || IsOpen(debugModal)
                || IsOpen(eventModal)
                || IsOpen(gameOverModal)
                || IsOpen(customPromptModal)
                || IsOpen(windShiftModal)
                || IsOpen(settingsModal)
                || IsOpen(pauseModal)
                || IsOpen(slotsModal)
                || IsExpeditionCinematicActive;
        }

        private bool IsInteractiveElement(VisualElement el)
        {
            while (el != null && el != root)
            {
                if (el is Button || el is TextField || el is Slider || el is Toggle || el is ScrollView)
                    return true;

                if (el.ClassListContains("top-bar") || el.ClassListContains("bottom-bar") ||
                    el.ClassListContains("zoom-controls") || el.ClassListContains("log-panel") ||
                    el.ClassListContains("modal") || el.ClassListContains("crew-token"))
                {
                    return true;
                }

                el = el.parent;
            }
            return false;
        }

        #endregion
    }
}
