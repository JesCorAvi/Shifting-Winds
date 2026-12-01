using System.Linq;
using UnityEngine;

namespace ShiftingWinds
{
    /// <summary>
    /// Sistema de entrenamiento y estudio en Biblioteca y Gimnasio.
    /// Acumula progreso continuo y otorga mejoras permanentes de SHIFT (Inteligencia y Fuerza).
    /// </summary>
    public static class TrainingAndStudySystem
    {
        public static void Update(GameState state, GameConfig config, float dt, GameController controller)
        {
            if (state == null || config == null || dt <= 0f)
                return;

            // 1. Estudio en la Biblioteca (Aumento permanente de Inteligencia)
            UpdateLibraryStudy(state, config, dt, controller);

            // 2. Entrenamiento en el Gimnasio (Aumento permanente de Fuerza)
            UpdateGymTraining(state, config, dt, controller);
        }

        private static void UpdateLibraryStudy(GameState state, GameConfig config, float dt, GameController controller)
        {
            float targetSecs = config.libraryStudySecondsPerPoint > 0f ? config.libraryStudySecondsPerPoint : 30f;

            foreach (RoomState library in state.BuiltRooms(RoomType.Library))
            {
                if (library == null || library.IsBroken)
                    continue;

                for (int i = 0; i < library.Workers.Count; i++)
                {
                    CrewMember student = library.Workers[i];
                    if (student == null || !student.IsAlive || student.IsImprisoned || student.IsFighting)
                        continue;

                    if (student.ActivityState != CrewActivityState.Working && student.ActivityState != CrewActivityState.Studying)
                        continue;

                    if (student.Intelligence >= CrewMember.MaxBaseStat)
                    {
                        student.StudyProgress = 0f;
                        continue;
                    }

                    float synergy = RoomSynergyAndFightsSystem.GetRoomSynergyMultiplier(state, student);
                    student.StudyProgress += dt * synergy;

                    if (student.StudyProgress >= targetSecs)
                    {
                        student.StudyProgress -= targetSecs;
                        student.Intelligence++;

                        string msg = Localization.T("study.intelligence_up", student.FullName, student.Intelligence);
                        controller?.AddLog(msg);
                    }
                }
            }
        }

        private static void UpdateGymTraining(GameState state, GameConfig config, float dt, GameController controller)
        {
            float targetSecs = config.gymTrainSecondsPerPoint > 0f ? config.gymTrainSecondsPerPoint : 30f;

            foreach (RoomState gym in state.BuiltRooms(RoomType.Gym))
            {
                if (gym == null || gym.IsBroken)
                    continue;

                for (int i = 0; i < gym.Workers.Count; i++)
                {
                    CrewMember athlete = gym.Workers[i];
                    if (athlete == null || !athlete.IsAlive || athlete.IsImprisoned || athlete.IsFighting)
                        continue;

                    if (athlete.ActivityState != CrewActivityState.Working && athlete.ActivityState != CrewActivityState.Training)
                        continue;

                    if (athlete.Strength >= CrewMember.MaxBaseStat)
                    {
                        athlete.TrainProgress = 0f;
                        continue;
                    }

                    float synergy = RoomSynergyAndFightsSystem.GetRoomSynergyMultiplier(state, athlete);
                    athlete.TrainProgress += dt * synergy;

                    if (athlete.TrainProgress >= targetSecs)
                    {
                        athlete.TrainProgress -= targetSecs;
                        athlete.Strength++;

                        string msg = Localization.T("gym.strength_up", athlete.FullName, athlete.Strength);
                        controller?.AddLog(msg);
                    }
                }
            }
        }
    }
}
