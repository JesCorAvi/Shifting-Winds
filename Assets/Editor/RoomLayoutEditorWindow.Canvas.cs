using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Lienzo de previsualización e interacción de la ventana de bahías:
    /// dibujo del casco, rejilla, guías, slots y arrastre con imanes.
    /// </summary>
    public partial class RoomLayoutEditorWindow
    {
        private float viewScale = 1f;
        private Vector2 viewOriginLocal;
        private float snapGuideX = float.NaN;
        private float snapGuideY = float.NaN;

        private void DrawPreviewArea()
        {
            ComputeViewTransform(previewRect.size);

            EditorGUI.DrawRect(new Rect(0f, 0f, previewRect.width, previewRect.height),
                new Color(0.07f, 0.08f, 0.10f, 1f));

            DrawHull();
            DrawShipBounds();
            if (showGrid)
                DrawGrid();
            if (showArtGuides)
                DrawArtGuides();
            DrawSlots();
            DrawDragGuides();
            if (showRulers)
                DrawRulers();
            DrawFooterHelp();
        }

        private void ComputeViewTransform(Vector2 areaSize)
        {
            float fit = Mathf.Min(areaSize.x / HullArtRect.width, areaSize.y / HullArtRect.height);
            viewScale = Mathf.Max(0.0001f, fit * zoom);
            Vector2 content = HullArtRect.size * viewScale;
            Vector2 artTopLeft = (areaSize - content) * 0.5f + panOffset;
            viewOriginLocal = artTopLeft - HullArtRect.min * viewScale;
        }

        private Vector2 ShipToLocal(Vector2 shipUi)
        {
            return viewOriginLocal + shipUi * viewScale;
        }

        private Vector2 LocalToShip(Vector2 local)
        {
            return (local - viewOriginLocal) / viewScale;
        }

        private Rect ShipRectToLocal(Rect shipRect)
        {
            Vector2 min = ShipToLocal(shipRect.min);
            return new Rect(min, shipRect.size * viewScale);
        }

        private void DrawHull()
        {
            if (hullSprite == null || hullSprite.texture == null)
            {
                GUI.Label(new Rect(10f, 10f, 400f, 20f), "Falta el sprite del casco.", rulerStyle);
                return;
            }
            Rect rect = ShipRectToLocal(HullArtRect);
            GUI.DrawTexture(rect, hullSprite.texture, ScaleMode.StretchToFill, true);
        }

        private void DrawShipBounds()
        {
            Vector2 size = GetShipSize();
            Rect rect = ShipRectToLocal(new Rect(Vector2.zero, size));
            DrawRectOutline(rect, new Color(0.45f, 0.58f, 0.75f, 0.55f), 1f);
        }

        private void DrawGrid()
        {
            if (gridStep < 1f)
                return;
            Color minor = new Color(1f, 1f, 1f, 0.07f);
            Color major = new Color(0.55f, 0.75f, 1f, 0.20f);
            for (float x = HullArtRect.xMin; x <= HullArtRect.xMax; x += gridStep)
            {
                bool isMajor = Mathf.Abs(Mathf.Repeat(x, 100f)) < 0.01f;
                DrawVerticalLine(x, isMajor ? major : minor);
            }
            for (float y = HullArtRect.yMin; y <= HullArtRect.yMax; y += gridStep)
            {
                bool isMajor = Mathf.Abs(Mathf.Repeat(y, 100f)) < 0.01f;
                DrawHorizontalLine(y, isMajor ? major : minor);
            }
        }

        private void DrawArtGuides()
        {
            Color outline = new Color(0.20f, 0.90f, 0.95f, 0.70f);
            for (int row = 0; row < 2; row++)
            {
                for (int col = 0; col < ColumnCount; col++)
                {
                    Vector2 center = new Vector2(
                        artGuideOrigin.x + col * artGuidePitchX,
                        artGuideOrigin.y + row * artGuidePitchY);
                    Rect rect = ShipRectToLocal(new Rect(center - artGuideSize * 0.5f, artGuideSize));
                    DrawRectOutline(rect, outline, 1f);
                }
            }
        }

        private void DrawSlots()
        {
            if (layout.slotPositions == null)
                return;

            Vector2 roomSize = GetRoomSize();
            for (int i = 0; i < SlotCount && i < layout.slotPositions.Count; i++)
            {
                Vector2 center = CanvasToShip(layout.slotPositions[i]);
                Vector2 localCenter = ShipToLocal(center);
                Rect rect = ShipRectToLocal(new Rect(center - roomSize * 0.5f, roomSize));
                bool selected = i == selectedSlot;

                Sprite preview = showRoomPreview ? previewSprites[i] : null;
                if (preview != null && preview.texture != null)
                {
                    GUI.DrawTexture(rect, preview.texture, ScaleMode.ScaleAndCrop, true);
                }
                else
                {
                    EditorGUI.DrawRect(rect, new Color(0.10f, 0.09f, 0.08f, 0.55f));
                    DrawBuildPill(rect);
                }

                Color border = selected
                    ? new Color(1f, 0.82f, 0.28f, 1f)
                    : new Color(0.95f, 0.94f, 0.88f, 0.55f);
                DrawRectOutline(rect, border, selected ? 2f : 1f);

                GUI.Label(new Rect(rect.x + 3f, rect.y + 1f, rect.width, 14f), $"B{i + 1}", slotLabelStyle);

                if (selected)
                {
                    Color cross = new Color(1f, 0.82f, 0.28f, 0.65f);
                    EditorGUI.DrawRect(new Rect(localCenter.x, 0f, 1f, previewRect.height), cross);
                    EditorGUI.DrawRect(new Rect(0f, localCenter.y, previewRect.width, 1f), cross);
                    string coords = $"{center.x:0.0}, {center.y:0.0}";
                    GUI.Label(new Rect(rect.x, rect.yMax + 2f, rect.width, 14f), coords, rulerStyle);
                }
            }
        }

        private void DrawBuildPill(Rect rect)
        {
            if (!showBuildPill)
                return;
            Rect pill = new Rect(
                rect.x + rect.width * 0.18f,
                rect.y + rect.height * 0.32f,
                rect.width * 0.64f,
                rect.height * 0.34f);
            EditorGUI.DrawRect(pill, new Color(0.83f, 0.77f, 0.62f, 0.95f));
            GUI.Label(pill, "CONSTRUIR", pillLabelStyle);
        }

        private void DrawDragGuides()
        {
            if (!dragging)
                return;
            if (!float.IsNaN(snapGuideX))
                DrawLocalVerticalLine(snapGuideX, new Color(1f, 0.55f, 0.20f, 0.9f));
            if (!float.IsNaN(snapGuideY))
                DrawLocalHorizontalLine(snapGuideY, new Color(1f, 0.55f, 0.20f, 0.9f));
        }

        private void DrawRulers()
        {
            for (float x = 0f; x <= HullArtRect.xMax; x += 100f)
            {
                Vector2 local = ShipToLocal(new Vector2(x, 0f));
                if (local.x < 0f || local.x > previewRect.width - 30f)
                    continue;
                GUI.Label(new Rect(local.x + 2f, 2f, 60f, 12f), x.ToString("0"), rulerStyle);
            }
            for (float y = 0f; y <= HullArtRect.yMax; y += 100f)
            {
                Vector2 local = ShipToLocal(new Vector2(0f, y));
                if (local.y < 0f || local.y > previewRect.height - 14f)
                    continue;
                GUI.Label(new Rect(2f, local.y + 1f, 34f, 12f), y.ToString("0"), rulerStyle);
            }
        }

        private void DrawFooterHelp()
        {
            const string help = "Arrastra una bahía para moverla · Rueda: zoom · Botón central: pan";
            GUI.Label(new Rect(8f, previewRect.height - 18f, previewRect.width - 16f, 16f), help, rulerStyle);
        }

        private void DrawVerticalLine(float x, Color color)
        {
            DrawLocalVerticalLine(ShipToLocal(new Vector2(x, 0f)).x, color);
        }

        private void DrawHorizontalLine(float y, Color color)
        {
            DrawLocalHorizontalLine(ShipToLocal(new Vector2(0f, y)).y, color);
        }

        private void DrawLocalVerticalLine(float x, Color color)
        {
            if (x < -2f || x > previewRect.width + 2f)
                return;
            EditorGUI.DrawRect(new Rect(x, 0f, 1f, previewRect.height), color);
        }

        private void DrawLocalHorizontalLine(float y, Color color)
        {
            if (y < -2f || y > previewRect.height + 2f)
                return;
            EditorGUI.DrawRect(new Rect(0f, y, previewRect.width, 1f), color);
        }

        private static void DrawRectOutline(Rect rect, Color color, float thickness)
        {
            EditorGUI.DrawRect(new Rect(rect.xMin, rect.yMin, rect.width, thickness), color);
            EditorGUI.DrawRect(new Rect(rect.xMin, rect.yMax - thickness, rect.width, thickness), color);
            EditorGUI.DrawRect(new Rect(rect.xMin, rect.yMin, thickness, rect.height), color);
            EditorGUI.DrawRect(new Rect(rect.xMax - thickness, rect.yMin, thickness, rect.height), color);
        }

        private void HandlePreviewEvents(Event evt)
        {
            if (previewRect.width <= 1f || previewRect.height <= 1f)
                return;

            bool inside = previewRect.Contains(evt.mousePosition);
            Vector2 localMouse = evt.mousePosition - previewRect.position;

            if (inside && evt.type == EventType.ScrollWheel)
            {
                ZoomAt(localMouse, -evt.delta.y);
                evt.Use();
                Repaint();
                return;
            }

            if (inside && evt.type == EventType.MouseDown && evt.button == 2)
            {
                panning = true;
                panStartMouse = localMouse;
                panStartValue = panOffset;
                evt.Use();
                return;
            }
            if (panning && evt.type == EventType.MouseDrag && evt.button == 2)
            {
                panOffset = panStartValue + (localMouse - panStartMouse);
                evt.Use();
                Repaint();
                return;
            }
            if (evt.type == EventType.MouseUp && evt.button == 2)
            {
                panning = false;
                evt.Use();
                return;
            }

            if (inside && evt.type == EventType.MouseDown && evt.button == 0)
            {
                int hit = HitTestSlot(localMouse);
                if (hit >= 0)
                {
                    selectedSlot = hit;
                    BeginDrag(hit, localMouse);
                    evt.Use();
                    Repaint();
                }
                return;
            }

            if (dragging && evt.type == EventType.MouseDrag && evt.button == 0)
            {
                UpdateDrag(localMouse);
                evt.Use();
                Repaint();
                return;
            }

            if (dragging && evt.type == EventType.MouseUp && evt.button == 0)
            {
                EndDrag();
                evt.Use();
                Repaint();
                return;
            }

            if (inside && evt.type == EventType.KeyDown && !EditorGUIUtility.editingTextField)
                HandleNudge(evt);
        }

        private void FocusRoomArea()
        {
            if (layout.slotPositions == null || layout.slotPositions.Count == 0)
                return;
            if (previewRect.width <= 1f || previewRect.height <= 1f)
                return;

            Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 max = new Vector2(float.MinValue, float.MinValue);
            Vector2 half = GetRoomSize() * 0.5f;
            for (int i = 0; i < SlotCount && i < layout.slotPositions.Count; i++)
            {
                Vector2 center = CanvasToShip(layout.slotPositions[i]);
                min = Vector2.Min(min, center - half);
                max = Vector2.Max(max, center + half);
            }

            Vector2 focusCenter = (min + max) * 0.5f;
            Vector2 focusSize = Vector2.Max(max - min, new Vector2(40f, 40f));
            Vector2 areaSize = previewRect.size;
            float fit = Mathf.Min(areaSize.x / HullArtRect.width, areaSize.y / HullArtRect.height);
            float desiredScale = Mathf.Min(areaSize.x / focusSize.x, areaSize.y / focusSize.y) * 0.90f;
            zoom = Mathf.Clamp(desiredScale / Mathf.Max(fit, 0.0001f), MinZoom, MaxZoom);

            panOffset = Vector2.zero;
            ComputeViewTransform(areaSize);
            Vector2 content = HullArtRect.size * viewScale;
            Vector2 areaCenter = areaSize * 0.5f;
            panOffset = areaCenter - (focusCenter - HullArtRect.min) * viewScale
                        - (areaSize - content) * 0.5f;
            ComputeViewTransform(areaSize);
            Repaint();
        }

        private void ResetView()
        {
            zoom = 1f;
            panOffset = Vector2.zero;
            Repaint();
        }

        private void ZoomAt(Vector2 localMouse, float wheelDelta)
        {
            Vector2 shipBefore = LocalToShip(localMouse);
            zoom = Mathf.Clamp(zoom * (1f + wheelDelta * 0.06f), MinZoom, MaxZoom);
            ComputeViewTransform(previewRect.size);
            Vector2 localAfter = ShipToLocal(shipBefore);
            panOffset += localMouse - localAfter;
            ComputeViewTransform(previewRect.size);
        }

        private void HandleNudge(Event evt)
        {
            Vector2 delta = Vector2.zero;
            float step = evt.shift ? Mathf.Max(1f, gridStep) : 1f;
            switch (evt.keyCode)
            {
                case KeyCode.LeftArrow: delta = new Vector2(-step, 0f); break;
                case KeyCode.RightArrow: delta = new Vector2(step, 0f); break;
                case KeyCode.UpArrow: delta = new Vector2(0f, -step); break;
                case KeyCode.DownArrow: delta = new Vector2(0f, step); break;
                default: return;
            }

            if (layout.slotPositions == null || selectedSlot >= layout.slotPositions.Count)
                return;

            Undo.RecordObject(layout, "Mover bahía");
            Vector2 ship = CanvasToShip(layout.slotPositions[selectedSlot]) + delta;
            layout.slotPositions[selectedSlot] = ShipToCanvas(ship);
            MarkDirty();
            evt.Use();
        }

        private int HitTestSlot(Vector2 localMouse)
        {
            if (layout.slotPositions == null)
                return -1;
            Vector2 roomSize = GetRoomSize();
            for (int i = SlotCount - 1; i >= 0; i--)
            {
                if (i >= layout.slotPositions.Count)
                    continue;
                Vector2 center = CanvasToShip(layout.slotPositions[i]);
                Rect rect = ShipRectToLocal(new Rect(center - roomSize * 0.5f, roomSize));
                if (rect.Contains(localMouse))
                    return i;
            }
            return -1;
        }

        private void BeginDrag(int slot, Vector2 localMouse)
        {
            dragSlot = slot;
            dragging = true;
            Vector2 shipMouse = LocalToShip(localMouse);
            Vector2 center = CanvasToShip(layout.slotPositions[slot]);
            dragOffsetLocal = shipMouse - center;
            Undo.RecordObject(layout, "Mover bahía");
        }

        private void UpdateDrag(Vector2 localMouse)
        {
            if (dragSlot < 0 || dragSlot >= layout.slotPositions.Count)
                return;

            Vector2 shipMouse = LocalToShip(localMouse);
            Vector2 desiredCenter = shipMouse - dragOffsetLocal;
            Vector2 snappedCenter = ApplySnapping(desiredCenter);
            layout.slotPositions[dragSlot] = ShipToCanvas(snappedCenter);
            MarkDirty();
        }

        private void EndDrag()
        {
            dragging = false;
            dragSlot = -1;
            snapGuideX = float.NaN;
            snapGuideY = float.NaN;
        }

        private Vector2 ApplySnapping(Vector2 center)
        {
            snapGuideX = float.NaN;
            snapGuideY = float.NaN;
            float threshold = snapScreenPixels / Mathf.Max(viewScale, 0.0001f);

            float x = center.x;
            float y = center.y;
            bool snappedX = false;
            bool snappedY = false;
            float bestX = threshold;
            float bestY = threshold;

            if (snapToBays)
            {
                for (int i = 0; i < SlotCount && i < layout.slotPositions.Count; i++)
                {
                    if (i == dragSlot)
                        continue;
                    Vector2 other = CanvasToShip(layout.slotPositions[i]);
                    SnapAxis(other, ref x, ref bestX, ref snappedX);
                    SnapAxisY(other, ref y, ref bestY, ref snappedY);
                }
            }

            if (snapToArtGuides && showArtGuides)
            {
                for (int row = 0; row < 2; row++)
                {
                    for (int col = 0; col < ColumnCount; col++)
                    {
                        Vector2 guide = new Vector2(
                            artGuideOrigin.x + col * artGuidePitchX,
                            artGuideOrigin.y + row * artGuidePitchY);
                        SnapAxis(guide, ref x, ref bestX, ref snappedX);
                        SnapAxisY(guide, ref y, ref bestY, ref snappedY);
                    }
                }
            }

            if (!snappedX && snapToGrid)
            {
                x = Mathf.Round(center.x / gridStep) * gridStep;
                snappedX = true;
            }
            if (!snappedY && snapToGrid)
            {
                y = Mathf.Round(center.y / gridStep) * gridStep;
                snappedY = true;
            }

            if (snappedX)
                snapGuideX = ShipToLocal(new Vector2(x, 0f)).x;
            if (snappedY)
                snapGuideY = ShipToLocal(new Vector2(0f, y)).y;

            return new Vector2(x, y);
        }

        private void SnapAxis(Vector2 targetCenter, ref float value, ref float best, ref bool snapped)
        {
            Vector2 half = GetRoomSize() * 0.5f;
            float[] dragged = { value - half.x, value, value + half.x };
            float[] targets = { targetCenter.x - half.x, targetCenter.x, targetCenter.x + half.x };
            for (int a = 0; a < dragged.Length; a++)
            {
                for (int b = 0; b < targets.Length; b++)
                {
                    float distance = Mathf.Abs(dragged[a] - targets[b]);
                    if (distance < best)
                    {
                        best = distance;
                        value += targets[b] - dragged[a];
                        snapped = true;
                    }
                }
            }
        }

        private void SnapAxisY(Vector2 targetCenter, ref float value, ref float best, ref bool snapped)
        {
            Vector2 half = GetRoomSize() * 0.5f;
            float[] dragged = { value - half.y, value, value + half.y };
            float[] targets = { targetCenter.y - half.y, targetCenter.y, targetCenter.y + half.y };
            for (int a = 0; a < dragged.Length; a++)
            {
                for (int b = 0; b < targets.Length; b++)
                {
                    float distance = Mathf.Abs(dragged[a] - targets[b]);
                    if (distance < best)
                    {
                        best = distance;
                        value += targets[b] - dragged[a];
                        snapped = true;
                    }
                }
            }
        }
    }
}
