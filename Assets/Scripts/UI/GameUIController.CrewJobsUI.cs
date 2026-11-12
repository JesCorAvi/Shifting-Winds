using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        // Contenedores del panel de Trabajos y Prioridades Autónomas
        private VisualElement inspectorJobsContainer;
        private Label inspectorActivityBadge;
        private VisualElement carnetJobsContainer;
        private Label carnetActivityBadge;

        private CrewMember lastJobsInspectedCrew;
        private CrewMember lastJobsCarnetCrew;

        /// <summary>
        /// Vincula los elementos de UI dedicados a la cola de prioridades autónomas.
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
        /// Separa la actualización reactiva de texto y badges de la reconstrucción destructiva del DOM,
        /// permitiendo interacción fluida sin anular los eventos de clic del usuario.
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
            {
                if (lastJobsInspectedCrew != crew)
                {
                    lastJobsInspectedCrew = crew;
                    BuildJobsList(inspectorJobsContainer, crew);
                }
                else
                {
                    UpdateJobsListStatus(inspectorJobsContainer, crew);
                }
            }

            if (carnetJobsContainer != null && IsOpen(carnetModal))
            {
                if (lastJobsCarnetCrew != crew)
                {
                    lastJobsCarnetCrew = crew;
                    BuildJobsList(carnetJobsContainer, crew);
                }
                else
                {
                    UpdateJobsListStatus(carnetJobsContainer, crew);
                }
            }
        }

        /// <summary>
        /// Actualiza únicamente el estado activo de cada fila sin destruir los botones del DOM.
        /// </summary>
        private void UpdateJobsListStatus(VisualElement container, CrewMember crew)
        {
            if (container == null || crew == null)
                return;

            container.Query<VisualElement>(className: "job-row").ForEach(row =>
            {
                if (row.userData is CrewJobType job)
                {
                    bool isCurrentActive = crew.ActivityState == CrewActivityState.Working && crew.CurrentJob == job;
                    if (isCurrentActive)
                        row.AddToClassList("job-row-active");
                    else
                        row.RemoveFromClassList("job-row-active");
                }
            });
        }

        /// <summary>
        /// Reconstruye visualmente la lista numerada de prioridades con botones interactivos (▲, ▼, X)
        /// y la barra compacta inferior para añadir nuevas tareas.
        /// Se ejecuta ÚNICAMENTE al cambiar de tripulante seleccionado o al interactuar con las tareas.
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

            // Asegurar que la cola de trabajos exista
            if (crew.JobPriorities == null)
                crew.JobPriorities = new List<CrewJobType>();

            // Lista numerada de tareas prioritarias
            VisualElement listElement = new VisualElement();
            listElement.AddToClassList("jobs-list");
            listElement.pickingMode = PickingMode.Position;

            if (crew.JobPriorities.Count == 0)
            {
                // Mensaje cuando la cola está vacía por defecto
                Label emptyLabel = new Label(Localization.T("ui.jobs.empty", "Sin tareas asignadas. Añade tareas abajo."));
                emptyLabel.AddToClassList("job-empty-label");
                listElement.Add(emptyLabel);
            }
            else
            {
                for (int i = 0; i < crew.JobPriorities.Count; i++)
                {
                    int index = i;
                    CrewJobType job = crew.JobPriorities[i];

                    VisualElement row = new VisualElement();
                    row.AddToClassList("job-row");
                    row.userData = job;
                    row.pickingMode = PickingMode.Position;

                    bool isCurrentActive = crew.ActivityState == CrewActivityState.Working && crew.CurrentJob == job;
                    if (isCurrentActive)
                        row.AddToClassList("job-row-active");

                    Label priorityNum = new Label($"{index + 1}.");
                    priorityNum.AddToClassList("job-priority-num");

                    Label jobName = new Label(Localization.JobName(job));
                    jobName.AddToClassList("job-name");

                    VisualElement actionsBox = new VisualElement();
                    actionsBox.AddToClassList("job-actions");
                    actionsBox.pickingMode = PickingMode.Position;

                    // Botón Subir Prioridad (▲)
                    Button upBtn = new Button(() =>
                    {
                        crew.MoveJobUp(index);
                        ReevaluateAndRefresh(crew);
                    }) { text = "▲" };
                    upBtn.AddToClassList("job-btn-move");
                    upBtn.pickingMode = PickingMode.Position;
                    upBtn.SetEnabled(index > 0);

                    // Botón Bajar Prioridad (▼)
                    Button downBtn = new Button(() =>
                    {
                        crew.MoveJobDown(index);
                        ReevaluateAndRefresh(crew);
                    }) { text = "▼" };
                    downBtn.AddToClassList("job-btn-move");
                    downBtn.pickingMode = PickingMode.Position;
                    downBtn.SetEnabled(index < crew.JobPriorities.Count - 1);

                    // Botón Eliminar de la Cola (✕)
                    Button deleteBtn = new Button(() =>
                    {
                        crew.RemoveJob(job);
                        ReevaluateAndRefresh(crew);
                    }) { text = "✕" };
                    deleteBtn.AddToClassList("job-btn-delete");
                    deleteBtn.pickingMode = PickingMode.Position;

                    actionsBox.Add(upBtn);
                    actionsBox.Add(downBtn);
                    actionsBox.Add(deleteBtn);

                    row.Add(priorityNum);
                    row.Add(jobName);
                    row.Add(actionsBox);
                    listElement.Add(row);
                }
            }

            container.Add(listElement);

            // Botones compactos para añadir nuevas tareas no presentes
            VisualElement addSection = new VisualElement();
            addSection.AddToClassList("jobs-add-section");
            addSection.pickingMode = PickingMode.Position;

            Label addLabel = new Label(Localization.T("ui.jobs.add_job"));
            addLabel.AddToClassList("jobs-add-label");
            addSection.Add(addLabel);

            VisualElement addButtonsRow = new VisualElement();
            addButtonsRow.AddToClassList("jobs-add-row");
            addButtonsRow.pickingMode = PickingMode.Position;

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
                addBtn.pickingMode = PickingMode.Position;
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

            if (inspectorJobsContainer != null)
                BuildJobsList(inspectorJobsContainer, crew);

            if (carnetJobsContainer != null && IsOpen(carnetModal))
                BuildJobsList(carnetJobsContainer, crew);

            UpdateCrewJobsUI(crew);
            Refresh();
        }
    }
}
