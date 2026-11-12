using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class Phase1UIController
    {
        // Contenedores del panel de Trabajos Kenshi
        private VisualElement inspectorJobsContainer;
        private Label inspectorActivityBadge;
        private VisualElement carnetJobsContainer;
        private Label carnetActivityBadge;

        /// <summary>
        /// Vincula los elementos de UI dedicados a la cola de prioridades Kenshi.
        /// </summary>
        private void BindJobsUI(VisualElement root)
        {
            if (root == null)
                return;

            inspectorJobsContainer = root.Q<VisualElement>("inspector-jobs-container");
            inspectorActivityBadge = root.Q<Label>("inspector-activity-badge");
            carnetJobsContainer = root.Q<VisualElement>("carnet-jobs-container");
            carnetActivityBadge = root.Q<Label>("carnet-activity-badge");
        }

        /// <summary>
        /// Actualiza la vista de trabajos y actividad del tripulante en el Inspector flotante y Carnet.
        /// </summary>
        private void UpdateCrewJobsUI(CrewMember crew)
        {
            if (crew == null || !crew.IsAlive)
                return;

            string activityText = crew.ActivityLabel;

            if (inspectorActivityBadge != null)
                inspectorActivityBadge.text = activityText;

            if (carnetActivityBadge != null)
                carnetActivityBadge.text = activityText;

            if (inspectorJobsContainer != null)
                BuildJobsList(inspectorJobsContainer, crew);

            if (carnetJobsContainer != null)
                BuildJobsList(carnetJobsContainer, crew);
        }

        /// <summary>
        /// Construye visualmente la lista numerada de prioridades con botones estilo Kenshi (▲, ▼, X)
        /// y la barra compacta inferior para añadir nuevas tareas.
        /// </summary>
        private void BuildJobsList(VisualElement container, CrewMember crew)
        {
            if (container == null || crew == null)
                return;

            container.Clear();

            // Título de la sección
            Label header = new Label(Localization.T("ui.jobs.title"));
            header.AddToClassList("jobs-header-title");
            container.Add(header);

            // Asegurar que la cola de trabajos no esté nula
            if (crew.JobPriorities == null || crew.JobPriorities.Count == 0)
                crew.SetDefaultJobPriorities();

            // Lista numerada de tareas prioritarias
            VisualElement listElement = new VisualElement();
            listElement.AddToClassList("jobs-list");

            for (int i = 0; i < crew.JobPriorities.Count; i++)
            {
                int index = i;
                CrewJobType job = crew.JobPriorities[i];

                VisualElement row = new VisualElement();
                row.AddToClassList("job-row");

                // Indicador si es el trabajo en el que está actualmente ocupado
                bool isCurrentActive = crew.ActivityState == CrewActivityState.Working && crew.CurrentJob == job;
                if (isCurrentActive)
                    row.AddToClassList("job-row-active");

                Label priorityNum = new Label($"{index + 1}.");
                priorityNum.AddToClassList("job-priority-num");

                Label jobName = new Label(Localization.JobName(job));
                jobName.AddToClassList("job-name");

                VisualElement actionsBox = new VisualElement();
                actionsBox.AddToClassList("job-actions");

                // Botón Subir Prioridad (▲)
                Button upBtn = new Button(() =>
                {
                    crew.MoveJobUp(index);
                    ReevaluateAndRefresh(crew);
                }) { text = "▲" };
                upBtn.AddToClassList("job-btn-move");
                upBtn.SetEnabled(index > 0);

                // Botón Bajar Prioridad (▼)
                Button downBtn = new Button(() =>
                {
                    crew.MoveJobDown(index);
                    ReevaluateAndRefresh(crew);
                }) { text = "▼" };
                downBtn.AddToClassList("job-btn-move");
                downBtn.SetEnabled(index < crew.JobPriorities.Count - 1);

                // Botón Eliminar de la Cola ([X])
                Button deleteBtn = new Button(() =>
                {
                    crew.RemoveJob(job);
                    ReevaluateAndRefresh(crew);
                }) { text = "✕" };
                deleteBtn.AddToClassList("job-btn-delete");

                actionsBox.Add(upBtn);
                actionsBox.Add(downBtn);
                actionsBox.Add(deleteBtn);

                row.Add(priorityNum);
                row.Add(jobName);
                row.Add(actionsBox);
                listElement.Add(row);
            }

            container.Add(listElement);

            // Botones compactos para añadir nuevas tareas no presentes
            VisualElement addSection = new VisualElement();
            addSection.AddToClassList("jobs-add-section");

            Label addLabel = new Label(Localization.T("ui.jobs.add_job"));
            addLabel.AddToClassList("jobs-add-label");
            addSection.Add(addLabel);

            VisualElement addButtonsRow = new VisualElement();
            addButtonsRow.AddToClassList("jobs-add-row");

            CrewJobType[] allJobs = new[]
            {
                CrewJobType.Helm,
                CrewJobType.Repair,
                CrewJobType.Cook,
                CrewJobType.Sail,
                CrewJobType.Scout,
                CrewJobType.Recreation
            };

            for (int j = 0; j < allJobs.Length; j++)
            {
                CrewJobType candidate = allJobs[j];
                bool alreadyInQueue = crew.JobPriorities.Contains(candidate);

                Button addBtn = new Button(() =>
                {
                    crew.AddJob(candidate);
                    ReevaluateAndRefresh(crew);
                }) { text = $"+ {Localization.JobName(candidate)}" };
                addBtn.AddToClassList("job-add-pill-btn");
                addBtn.SetEnabled(!alreadyInQueue);

                addButtonsRow.Add(addBtn);
            }

            addSection.Add(addButtonsRow);
            container.Add(addSection);
        }

        private void ReevaluateAndRefresh(CrewMember crew)
        {
            if (controller != null && controller.State != null)
            {
                CrewAutonomousAISystem.EvaluateJobPriorities(crew, controller.State, controller.State.Config);
            }
            UpdateCrewJobsUI(crew);
            Refresh();
        }
    }
}
