using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        // Sistema de Cámara, Elevación y Zoom de la Nave
        internal const float ShipWorldBaseScale = 1.12f;
        private float currentZoom = 1.0f;
        private float targetZoom = 1.0f;
        private const float MinZoom = 0.65f;
        // MaxZoom 7.68f: permite que una sala interior abarque la pantalla horizontalmente
        private const float MaxZoom = 7.68f;

        // Bandera de control: modo isométrico exterior desactivado temporalmente (preservado sin borrar)
        private static readonly bool EnableIsometricElevationOnZoomOut = false;

        private VisualElement zoomControls;
        private Button zoomInBtn;
        private Button zoomOutBtn;
        private Button zoomResetBtn;
        private Button viewToggleBtn;
        private VisualElement shipExteriorCover;
        private VisualElement shipPerspectiveMasts;
        private VisualElement propFlatMast;
        private VisualElement viewModePill;
        private Label viewModeLabel;
        private float cameraElevation = 0f; // 0 = interior nivel de ojo, 1 = exterior elevado
        private float targetElevation = 0f;
        private float exteriorHullOpacity = 0f;
        private float viewPillHideTime = 0f;
        private bool isCurrentlyExteriorView = false;
        private bool isInteriorTooltipActive = false;

        // Panning y navegación de cámara
        private Vector2 currentPanOffset = Vector2.zero;
        private Vector2 targetPanOffset = Vector2.zero;
        private bool isPanningCamera = false;
        private bool hasMovedPan = false;
        private int panPointerId = -1;
        private Vector2 panPointerStart = Vector2.zero;
        private Vector2 panOffsetStart = Vector2.zero;
        private const float MaxPanX = 750f;
        private const float MaxPanY = 400f;

        private void OnRootWheel(WheelEvent evt)
        {
            if (isMainMenuActive || IsAnyModalOpen())
                return;

            VisualElement shipParent = shipElement != null && shipElement.parent != null ? shipElement.parent : root;
            Vector2? focalPos = shipParent != null ? shipParent.WorldToLocal(evt.mousePosition) : (Vector2?)null;

            if (evt.delta.y < -0.1f)
                AdjustZoom(0.08f, focalPos);
            else if (evt.delta.y > 0.1f)
                AdjustZoom(-0.08f, focalPos);

            evt.StopPropagation();
        }

        private void AdjustZoom(float delta, Vector2? focalParentPos = null)
        {
            // Modo isométrico exterior al alejar cámara (desactivado temporalmente según petición, código preservado)
            if (EnableIsometricElevationOnZoomOut)
            {
                if (delta < 0f) // Alejar rueda / subir cámara hacia cubierta exterior
                {
                    if (targetZoom > 1.02f)
                    {
                        SetTargetZoom(targetZoom + delta);
                    }
                    else
                    {
                        targetElevation = Mathf.Clamp01(targetElevation + 0.50f);
                        UpdateViewButtonsState();
                    }
                }
                else // Acercar rueda / descender cámara al interior de la nave
                {
                    if (targetElevation > 0.05f)
                    {
                        targetElevation = Mathf.Clamp01(targetElevation - 0.50f);
                        UpdateViewButtonsState();
                    }
                    else
                    {
                        SetTargetZoom(targetZoom + delta);
                    }
                }
                return;
            }

            // Modo transversal 2D directo con anclaje al puntero del ratón:
            float oldZoom = targetZoom;
            float step = Mathf.Max(0.10f, oldZoom * 0.16f);
            float newZoom = Mathf.Clamp(oldZoom + (delta > 0f ? step : -step), MinZoom, MaxZoom);

            if (!Mathf.Approximately(oldZoom, newZoom) && shipElement != null)
            {
                float oldScale = ShipWorldBaseScale * oldZoom;
                float newScale = ShipWorldBaseScale * newZoom;
                float scaleRatio = newScale / Mathf.Max(0.01f, oldScale);

                if (focalParentPos.HasValue)
                {
                    float smoothElev = cameraElevation * cameraElevation * (3f - 2f * cameraElevation);
                    float originYFrac = Mathf.Lerp(58f, 44f, smoothElev) * 0.01f;
                    float elevShift = Mathf.Lerp(0f, 120f, smoothElev);
                    float baseLeft = (ReferenceWidth - ShipSize.x) * 0.5f;
                    float baseTop = (currentShipFloatingTop > 1f ? currentShipFloatingTop : 118f) + elevShift;
                    Vector2 pivotBase = new Vector2(baseLeft + ShipSize.x * 0.5f, baseTop + ShipSize.y * originYFrac);

                    Vector2 newPan = targetPanOffset + (focalParentPos.Value - pivotBase - targetPanOffset) * (1f - scaleRatio);

                    // Al alejar de vuelta hacia <= 100%, recentrar suavemente para no dejar la nave en una esquina
                    if (delta < 0f && newZoom <= 1.02f)
                    {
                        float recenterT = Mathf.InverseLerp(1.02f, 0.88f, newZoom);
                        newPan = Vector2.Lerp(newPan, Vector2.zero, recenterT);
                    }

                    float dynamicMaxPanX = Mathf.Max(MaxPanX, ShipSize.x * newScale * 0.65f);
                    float dynamicMaxPanY = Mathf.Max(MaxPanY, ShipSize.y * newScale * 0.65f);
                    targetPanOffset = new Vector2(
                        Mathf.Clamp(newPan.x, -dynamicMaxPanX, dynamicMaxPanX),
                        Mathf.Clamp(newPan.y, -dynamicMaxPanY, dynamicMaxPanY)
                    );
                }
                else if (delta < 0f && newZoom <= 1.02f)
                {
                    float recenterT = Mathf.InverseLerp(1.02f, 0.88f, newZoom);
                    targetPanOffset = Vector2.Lerp(targetPanOffset, Vector2.zero, recenterT);
                }
            }

            SetTargetZoom(newZoom);
        }

        private void ResetCameraView()
        {
            SetTargetZoom(1.0f);
            targetElevation = 0f;
            targetPanOffset = Vector2.zero;
            UpdateViewButtonsState();
        }

        private void ToggleViewMode()
        {
            // Si el modo isométrico exterior está desactivado temporalmente, centrar y resetear la vista
            if (!EnableIsometricElevationOnZoomOut)
            {
                ResetCameraView();
                return;
            }

            if (targetElevation > 0.5f)
            {
                // Bajar al interior
                targetElevation = 0f;
            }
            else
            {
                // Elevar cámara a cubierta exterior
                targetElevation = 1f;
            }
            UpdateViewButtonsState();
            NotifyTutorialCameraMoved();
        }

        private void SetTargetZoom(float zoom)
        {
            targetZoom = Mathf.Clamp(zoom, MinZoom, MaxZoom);
            UpdateViewButtonsState();
            NotifyTutorialCameraMoved();
        }

        private void UpdateViewButtonsState()
        {
            if (zoomResetBtn != null)
                zoomResetBtn.text = $"{Mathf.RoundToInt(targetZoom * 100f)}%";
            if (viewToggleBtn != null)
            {
                if (!EnableIsometricElevationOnZoomOut)
                {
                    viewToggleBtn.style.display = DisplayStyle.None;
                }
                else
                {
                    viewToggleBtn.style.display = DisplayStyle.Flex;
                    viewToggleBtn.text = (targetElevation > 0.5f) ? "▼ INT" : "▲ EXT";
                    viewToggleBtn.tooltip = (targetElevation > 0.5f) 
                        ? Localization.T("view.toggle_to_interior", "Bajar cámara al interior [X]") 
                        : Localization.T("view.toggle_to_exterior", "Elevar cámara a la cubierta superior [X]");
                }
            }
        }

        private void ShowViewModeNotification(bool exterior)
        {
            if (viewModePill == null || viewModeLabel == null)
                return;

            viewModeLabel.text = exterior
                ? Localization.T("view.mode_exterior", "VISTA ELEVADA: CUBIERTA SUPERIOR")
                : Localization.T("view.mode_xray", "VISTA EN CORTE: SALAS INTERIORES");

            viewModePill.RemoveFromClassList("hidden");
            viewModePill.style.display = DisplayStyle.Flex;
            viewModePill.style.opacity = 1f;
            viewPillHideTime = Time.time + 1.8f;
        }

        private void OnRootPointerDown(PointerDownEvent evt)
        {
            if (isMainMenuActive || IsAnyModalOpen() || isPanningCamera)
                return;

            // Admitir arrastre con clic izquierdo (0), clic derecho (1) o botón central (2)
            if (evt.button != 0 && evt.button != 1 && evt.button != 2)
                return;

            // Si es clic izquierdo, evitar arrastrar si se hizo clic en un control interactivo (botones, inputs, barras fijas)
            if (evt.button == 0 && IsInteractiveElement(evt.target as VisualElement))
                return;

            isPanningCamera = true;
            panPointerId = evt.pointerId;
            panPointerStart = (Vector2)evt.position;
            panOffsetStart = targetPanOffset;
            hasMovedPan = false;
            root.CapturePointer(evt.pointerId);
            root.AddToClassList("is-panning");
        }

        private void OnRootPointerMove(PointerMoveEvent evt)
        {
            NotifyTooltipPointerMoved(evt.position);

            if (!isPanningCamera || evt.pointerId != panPointerId || !root.HasPointerCapture(panPointerId))
                return;

            Vector2 pointer = evt.position;
            Vector2 delta = pointer - panPointerStart;
            if (!hasMovedPan && delta.sqrMagnitude < 9f)
                return;

            hasMovedPan = true;
            // Los límites de paneo se adaptan dinámicamente al nivel de zoom para poder centrar cualquier habitación
            float activeScale = ShipWorldBaseScale * Mathf.Max(currentZoom, targetZoom);
            float dynamicMaxPanX = Mathf.Max(MaxPanX, ShipSize.x * activeScale * 0.65f);
            float dynamicMaxPanY = Mathf.Max(MaxPanY, ShipSize.y * activeScale * 0.65f);

            targetPanOffset = new Vector2(
                Mathf.Clamp(panOffsetStart.x + delta.x, -dynamicMaxPanX, dynamicMaxPanX),
                Mathf.Clamp(panOffsetStart.y + delta.y, -dynamicMaxPanY, dynamicMaxPanY)
            );
            evt.StopPropagation();
        }

        private void OnRootPointerUp(PointerUpEvent evt)
        {
            if (isPanningCamera && evt.pointerId == panPointerId)
            {
                isPanningCamera = false;
                panPointerId = -1;
                if (root.HasPointerCapture(evt.pointerId))
                    root.ReleasePointer(evt.pointerId);
                root.RemoveFromClassList("is-panning");
                if (hasMovedPan)
                    evt.StopPropagation();
            }
        }

        private void OnRootPointerCaptureOut(PointerCaptureOutEvent evt)
        {
            if (isPanningCamera && evt.pointerId == panPointerId)
            {
                isPanningCamera = false;
                panPointerId = -1;
                root.RemoveFromClassList("is-panning");
            }
        }
    }
}
