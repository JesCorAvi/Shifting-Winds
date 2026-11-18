using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    public partial class GameUIController
    {
        // Sistema de Cámara, Elevación y Zoom de la Nave
        private float currentZoom = 1.0f;
        private float targetZoom = 1.0f;
        private const float MinZoom = 0.80f;
        private const float MaxZoom = 1.45f;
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

            if (evt.delta.y < -0.1f)
                AdjustZoom(0.08f);
            else if (evt.delta.y > 0.1f)
                AdjustZoom(-0.08f);

            evt.StopPropagation();
        }

        private void AdjustZoom(float delta)
        {
            if (delta < 0f) // Alejar rueda / subir cámara hacia cubierta exterior
            {
                if (targetZoom > 1.02f)
                {
                    SetTargetZoom(targetZoom + delta);
                }
                else
                {
                    // Si ya estamos en escala natural, subimos la cámara a la cubierta exterior sin empequeñecer la nave
                    targetElevation = Mathf.Clamp01(targetElevation + 0.50f);
                    UpdateViewButtonsState();
                }
            }
            else // Acercar rueda / descender cámara al interior de la nave
            {
                if (targetElevation > 0.05f)
                {
                    // Descendemos la cámara al interior antes de acercar salas
                    targetElevation = Mathf.Clamp01(targetElevation - 0.50f);
                    UpdateViewButtonsState();
                }
                else
                {
                    // Estando en el interior, nos acercamos con zoom in a las salas
                    SetTargetZoom(targetZoom + delta);
                }
            }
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
                viewToggleBtn.text = (targetElevation > 0.5f) ? "▼ INT" : "▲ EXT";
                viewToggleBtn.tooltip = (targetElevation > 0.5f) 
                    ? Localization.T("view.toggle_to_interior", "Bajar cámara al interior [X]") 
                    : Localization.T("view.toggle_to_exterior", "Elevar cámara a la cubierta superior [X]");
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
            if (!isPanningCamera || evt.pointerId != panPointerId || !root.HasPointerCapture(panPointerId))
                return;

            Vector2 pointer = evt.position;
            Vector2 delta = pointer - panPointerStart;
            if (!hasMovedPan && delta.sqrMagnitude < 9f)
                return;

            hasMovedPan = true;
            targetPanOffset = new Vector2(
                Mathf.Clamp(panOffsetStart.x + delta.x, -MaxPanX, MaxPanX),
                Mathf.Clamp(panOffsetStart.y + delta.y, -MaxPanY, MaxPanY)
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
