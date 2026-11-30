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
        private bool isAddJobPickerExpanded = false;
        private bool isDraggingJob = false;

        /// <summary>
        /// Comprueba si una estación o sala está actualmente construida en el dirigible.
        /// Garantiza que solo aparezcan tareas operativas y no salas aún no construidas.
        /// </summary>
        public static bool IsJobAvailableOnShip(GameState state, CrewJobType job)
        {
            if (state == null) return false;
            RoomType targetType = job.ToRoomType();

            // 1. Estaciones exteriores de cubierta (Timón, Mástil, Vigía)
            if (state.ExteriorStations != null)
            {
                for (int i = 0; i < state.ExteriorStations.Count; i++)
                {
                    RoomState s = state.ExteriorStations[i];
                    if (s != null && s.IsBuilt && s.Type == targetType)
                        return true;
                }
            }

            // 2. Salas interiores construidas
            if (state.Rooms != null)
            {
                for (int i = 0; i < state.Rooms.Count; i++)
                {
                    RoomState r = state.Rooms[i];
                    if (r != null && r.IsBuilt && r.Type == targetType)
                        return true;
                }
            }

            return false;
        }

        public static Sprite GetJobSprite(CrewJobType job) => GameIconGenerator.GetJobIcon(job);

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
            if (crew == null || !crew.IsAlive || isDraggingJob)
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
            listElement.style.position = Position.Relative;

            // Elemento indicador visual de arrastrar y soltar (posicionamiento absoluto sin alterar el flujo del DOM)
            VisualElement dropIndicator = new VisualElement();
            dropIndicator.AddToClassList("job-drop-indicator");
            dropIndicator.pickingMode = PickingMode.Ignore;
            dropIndicator.style.display = DisplayStyle.None;
            listElement.Add(dropIndicator);

            List<VisualElement> rowElements = new List<VisualElement>();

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
                    rowElements.Add(row);

                    bool isCurrentActive = crew.ActivityState == CrewActivityState.Working && crew.CurrentJob == job;
                    if (isCurrentActive)
                        row.AddToClassList("job-row-active");

                    // Asa de arrastre visual
                    Label dragHandle = new Label("⠿");
                    dragHandle.AddToClassList("job-drag-handle");
                    dragHandle.tooltip = Localization.T("ui.jobs.drag_tooltip", "Arrastra para reordenar la prioridad");

                    Label priorityNum = new Label($"{index + 1}.");
                    priorityNum.AddToClassList("job-priority-num");

                    Image jobIcon = new Image();
                    jobIcon.sprite = GetJobSprite(job);
                    jobIcon.scaleMode = ScaleMode.ScaleToFit;
                    jobIcon.style.width = 15f;
                    jobIcon.style.height = 15f;
                    jobIcon.style.marginRight = 6f;
                    jobIcon.style.alignSelf = Align.Center;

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

                    // Botón Eliminar de la Cola (X)
                    Button deleteBtn = new Button(() =>
                    {
                        crew.RemoveJob(job);
                        ReevaluateAndRefresh(crew);
                    }) { text = "X" };
                    deleteBtn.AddToClassList("job-btn-delete");
                    deleteBtn.pickingMode = PickingMode.Position;

                    actionsBox.Add(upBtn);
                    actionsBox.Add(downBtn);
                    actionsBox.Add(deleteBtn);

                    row.Add(dragHandle);
                    row.Add(priorityNum);
                    row.Add(jobIcon);
                    row.Add(jobName);
                    row.Add(actionsBox);
                    listElement.Add(row);

                    // Soporte de arrastrar y soltar (Drag and Drop)
                    bool isPointerDownOnRow = false;
                    bool hasStartedDrag = false;
                    Vector2 startPointerPos = Vector2.zero;
                    int currentDropSlot = -1;

                    row.RegisterCallback<PointerDownEvent>(evt =>
                    {
                        if (evt.button != 0) return;
                        if (evt.target is VisualElement targetVe && (actionsBox.Contains(targetVe) || targetVe == actionsBox))
                            return;

                        isPointerDownOnRow = true;
                        hasStartedDrag = false;
                        currentDropSlot = -1;
                        startPointerPos = evt.position;
                        row.CapturePointer(evt.pointerId);
                        evt.StopPropagation();
                    });

                    row.RegisterCallback<PointerMoveEvent>(evt =>
                    {
                        if (!isPointerDownOnRow) return;

                        if (!hasStartedDrag)
                        {
                            Vector2 delta = (Vector2)evt.position - startPointerPos;
                            if (delta.sqrMagnitude < 16f) // Umbral de 4 píxeles para distinguir clics de arrastre
                                return;

                            hasStartedDrag = true;
                            isDraggingJob = true;
                            row.AddToClassList("job-row-dragging");
                        }

                        float pointerY = evt.position.y;
                        int targetSlot = CalculateDropSlot(rowElements, pointerY);
                        if (targetSlot != currentDropSlot)
                        {
                            currentDropSlot = targetSlot;
                            UpdateDropIndicator(listElement, dropIndicator, rowElements, targetSlot);
                        }
                        evt.StopPropagation();
                    });

                    row.RegisterCallback<PointerUpEvent>(evt =>
                    {
                        if (!isPointerDownOnRow) return;

                        isPointerDownOnRow = false;
                        row.ReleasePointer(evt.pointerId);
                        row.RemoveFromClassList("job-row-dragging");
                        dropIndicator.style.display = DisplayStyle.None;

                        if (hasStartedDrag)
                        {
                            hasStartedDrag = false;
                            isDraggingJob = false;
                            float pointerY = evt.position.y;
                            int targetSlot = CalculateDropSlot(rowElements, pointerY);
                            ExecuteDropReorder(crew, index, targetSlot);
                        }
                        evt.StopPropagation();
                    });

                    row.RegisterCallback<PointerCaptureOutEvent>(evt =>
                    {
                        if (isPointerDownOnRow || hasStartedDrag)
                        {
                            isPointerDownOnRow = false;
                            hasStartedDrag = false;
                            isDraggingJob = false;
                            row.RemoveFromClassList("job-row-dragging");
                            dropIndicator.style.display = DisplayStyle.None;
                        }
                    });

                    row.RegisterCallback<PointerCancelEvent>(evt =>
                    {
                        if (isPointerDownOnRow || hasStartedDrag)
                        {
                            isPointerDownOnRow = false;
                            hasStartedDrag = false;
                            isDraggingJob = false;
                            row.RemoveFromClassList("job-row-dragging");
                            dropIndicator.style.display = DisplayStyle.None;
                        }
                    });
                }
            }

            container.Add(listElement);

            // Sección amigable y compacta para añadir tareas a la cola
            VisualElement addSection = new VisualElement();
            addSection.AddToClassList("jobs-add-section");
            addSection.pickingMode = PickingMode.Position;

            CrewJobType[] allJobs = new[]
            {
                CrewJobType.Helm,
                CrewJobType.Repair,
                CrewJobType.Cook,
                CrewJobType.Sail,
                CrewJobType.Scout,
                CrewJobType.Recreation,
                CrewJobType.Storage,
                CrewJobType.Study,
                CrewJobType.Train,
                CrewJobType.Counsel,
                CrewJobType.Cartography
            };

            // Filtrar ÚNICAMENTE las tareas cuyas salas/estaciones YA ESTÉN CONSTRUIDAS en el dirigible
            // y que aún no formen parte de la cola de este tripulante
            List<CrewJobType> availableBuiltJobs = new List<CrewJobType>();
            for (int j = 0; j < allJobs.Length; j++)
            {
                CrewJobType candidate = allJobs[j];
                if (IsJobAvailableOnShip(controller?.State, candidate) && !crew.JobPriorities.Contains(candidate))
                {
                    availableBuiltJobs.Add(candidate);
                }
            }

            if (crew.JobPriorities.Count == 0)
            {
                // Si la cola está vacía, mostramos directamente los chips de las estaciones construidas disponibles
                if (availableBuiltJobs.Count > 0)
                {
                    Label availableHeader = new Label(Localization.T("ui.jobs.available_header", "ESTACIONES CONSTRUIDAS EN EL BARCO:"));
                    availableHeader.AddToClassList("jobs-picker-label");
                    addSection.Add(availableHeader);

                    VisualElement addButtonsRow = new VisualElement();
                    addButtonsRow.AddToClassList("jobs-add-row");
                    addButtonsRow.pickingMode = PickingMode.Position;

                    for (int k = 0; k < availableBuiltJobs.Count; k++)
                    {
                        CrewJobType candidate = availableBuiltJobs[k];
                        Button addBtn = new Button(() =>
                        {
                            crew.AddJob(candidate);
                            isAddJobPickerExpanded = false;
                            ReevaluateAndRefresh(crew);
                        });
                        addBtn.AddToClassList("job-add-pill-btn");
                        addBtn.pickingMode = PickingMode.Position;
                        addBtn.style.flexDirection = FlexDirection.Row;
                        addBtn.style.alignItems = Align.Center;

                        Image btnIcon = new Image();
                        btnIcon.sprite = GetJobSprite(candidate);
                        btnIcon.scaleMode = ScaleMode.ScaleToFit;
                        btnIcon.style.width = 14f;
                        btnIcon.style.height = 14f;
                        btnIcon.style.marginRight = 5f;
                        addBtn.Add(btnIcon);

                        Label btnLabel = new Label($"+ {Localization.JobName(candidate)}");
                        btnLabel.AddToClassList("job-add-pill-label");
                        btnLabel.style.color = new Color(0.12f, 0.08f, 0.05f, 1f);
                        btnLabel.style.fontSize = 11;
                        addBtn.Add(btnLabel);

                        addButtonsRow.Add(addBtn);
                    }
                    addSection.Add(addButtonsRow);
                }
            }
            else
            {
                // Si ya hay tareas en cola, usamos un botón toggle para no tapar ni saturar las opciones asignadas
                if (availableBuiltJobs.Count == 0)
                {
                    Label allAssigned = new Label(Localization.T("ui.jobs.all_assigned", "Todas las tareas construidas asignadas"));
                    allAssigned.AddToClassList("job-all-assigned-label");
                    addSection.Add(allAssigned);
                }
                else
                {
                    Button toggleBtn = new Button(() =>
                    {
                        isAddJobPickerExpanded = !isAddJobPickerExpanded;
                        BuildJobsList(container, crew);
                    })
                    {
                        text = isAddJobPickerExpanded
                            ? Localization.T("ui.jobs.hide_add", "▲ Ocultar Tareas Disponibles")
                            : Localization.T("ui.jobs.add_job", "+ Añadir Tarea a la Cola...")
                    };
                    toggleBtn.AddToClassList("job-add-toggle-btn");
                    toggleBtn.pickingMode = PickingMode.Position;
                    addSection.Add(toggleBtn);

                    if (isAddJobPickerExpanded)
                    {
                        VisualElement pickerBox = new VisualElement();
                        pickerBox.AddToClassList("jobs-picker-box");
                        pickerBox.pickingMode = PickingMode.Position;

                        Label pickerLabel = new Label(Localization.T("ui.jobs.available_header", "ESTACIONES CONSTRUIDAS EN EL BARCO:"));
                        pickerLabel.AddToClassList("jobs-picker-label");
                        pickerBox.Add(pickerLabel);

                        VisualElement addButtonsRow = new VisualElement();
                        addButtonsRow.AddToClassList("jobs-add-row");
                        addButtonsRow.pickingMode = PickingMode.Position;

                        for (int k = 0; k < availableBuiltJobs.Count; k++)
                        {
                            CrewJobType candidate = availableBuiltJobs[k];
                            Button addBtn = new Button(() =>
                            {
                                crew.AddJob(candidate);
                                isAddJobPickerExpanded = false;
                                ReevaluateAndRefresh(crew);
                            });
                            addBtn.AddToClassList("job-add-pill-btn");
                            addBtn.pickingMode = PickingMode.Position;
                            addBtn.style.flexDirection = FlexDirection.Row;
                            addBtn.style.alignItems = Align.Center;

                            Image btnIcon = new Image();
                            btnIcon.sprite = GetJobSprite(candidate);
                            btnIcon.scaleMode = ScaleMode.ScaleToFit;
                            btnIcon.style.width = 14f;
                            btnIcon.style.height = 14f;
                            btnIcon.style.marginRight = 5f;
                            addBtn.Add(btnIcon);

                            Label btnLabel = new Label($"+ {Localization.JobName(candidate)}");
                            btnLabel.AddToClassList("job-add-pill-label");
                            btnLabel.style.color = new Color(0.12f, 0.08f, 0.05f, 1f);
                            btnLabel.style.fontSize = 11;
                            addBtn.Add(btnLabel);

                            addButtonsRow.Add(addBtn);
                        }

                        pickerBox.Add(addButtonsRow);
                        addSection.Add(pickerBox);
                    }
                }
            }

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
            NotifyTutorialJobsAction();
        }

        private static int CalculateDropSlot(List<VisualElement> rows, float pointerY)
        {
            if (rows == null || rows.Count == 0)
                return 0;

            for (int i = 0; i < rows.Count; i++)
            {
                VisualElement r = rows[i];
                float midY = r.worldBound.y + (r.worldBound.height * 0.5f);
                if (pointerY < midY)
                    return i;
            }

            return rows.Count;
        }

        private static void UpdateDropIndicator(VisualElement listElement, VisualElement dropIndicator, List<VisualElement> rows, int targetSlot)
        {
            if (listElement == null || dropIndicator == null || rows == null || rows.Count == 0)
                return;

            dropIndicator.style.display = DisplayStyle.Flex;

            float indicatorY = 0f;
            if (targetSlot < rows.Count)
            {
                indicatorY = Mathf.Max(0f, rows[targetSlot].layout.y - 2f);
            }
            else
            {
                VisualElement lastRow = rows[rows.Count - 1];
                indicatorY = lastRow.layout.y + lastRow.layout.height + 1f;
            }

            dropIndicator.style.top = indicatorY;
        }

        private void ExecuteDropReorder(CrewMember crew, int fromIndex, int targetSlot)
        {
            if (crew == null || crew.JobPriorities == null || fromIndex < 0 || fromIndex >= crew.JobPriorities.Count)
                return;

            int insertIndex = targetSlot;
            if (insertIndex > fromIndex)
                insertIndex--;

            insertIndex = Mathf.Clamp(insertIndex, 0, crew.JobPriorities.Count - 1);

            if (insertIndex != fromIndex)
            {
                CrewJobType movedJob = crew.JobPriorities[fromIndex];
                crew.JobPriorities.RemoveAt(fromIndex);
                crew.JobPriorities.Insert(insertIndex, movedJob);
                ReevaluateAndRefresh(crew);
            }
        }
    }
}
