using UnityEditor;
using UnityEngine;

namespace ShiftingWinds.Editor
{
    /// <summary>
    /// Reglas de alineación, distribución y conversión de coordenadas para la
    /// ventana de edición de bahías.
    /// </summary>
    public partial class RoomLayoutEditorWindow
    {
        private void AlignRow(int row)
        {
            if (layout.slotPositions == null)
                return;

            int start = row * ColumnCount;
            if (start >= layout.slotPositions.Count)
                return;

            float targetY;
            if (selectedSlot / ColumnCount == row && selectedSlot < layout.slotPositions.Count)
            {
                targetY = layout.slotPositions[selectedSlot].y;
            }
            else
            {
                float sum = 0f;
                int count = 0;
                for (int i = 0; i < ColumnCount && start + i < layout.slotPositions.Count; i++)
                {
                    sum += layout.slotPositions[start + i].y;
                    count++;
                }
                if (count == 0)
                    return;
                targetY = sum / count;
            }

            Undo.RecordObject(layout, "Alinear fila");
            for (int i = 0; i < ColumnCount && start + i < layout.slotPositions.Count; i++)
                layout.slotPositions[start + i] = new Vector2(layout.slotPositions[start + i].x, targetY);
            MarkDirty();
        }

        private void AlignColumn()
        {
            if (layout.slotPositions == null || selectedSlot < 0 || selectedSlot >= layout.slotPositions.Count)
                return;

            int column = selectedSlot % ColumnCount;
            float targetX = layout.slotPositions[selectedSlot].x;
            Undo.RecordObject(layout, "Alinear columna");
            for (int row = 0; row < 2; row++)
            {
                int slot = row * ColumnCount + column;
                if (slot < layout.slotPositions.Count)
                    layout.slotPositions[slot] = new Vector2(targetX, layout.slotPositions[slot].y);
            }
            MarkDirty();
        }

        private void DistributeColumns()
        {
            if (layout.slotPositions == null || layout.slotPositions.Count < SlotCount)
                return;

            float left = layout.slotPositions[0].x;
            float right = layout.slotPositions[ColumnCount - 1].x;
            float step = (right - left) / (ColumnCount - 1);
            Undo.RecordObject(layout, "Distribuir columnas");
            for (int col = 0; col < ColumnCount; col++)
            {
                float x = left + step * col;
                layout.slotPositions[col] = new Vector2(x, layout.slotPositions[col].y);
                layout.slotPositions[col + ColumnCount] = new Vector2(x, layout.slotPositions[col + ColumnCount].y);
            }
            MarkDirty();
        }

        private void CenterColumnsOnGuide()
        {
            if (layout.slotPositions == null || layout.slotPositions.Count < SlotCount)
                return;

            float guideCenterUi = artGuideOrigin.x + (ColumnCount - 1) * 0.5f * artGuidePitchX;
            float guideCenterCanvas = ShipToCanvas(new Vector2(guideCenterUi, 0f)).x;
            float currentCenterCanvas =
                (layout.slotPositions[0].x + layout.slotPositions[ColumnCount - 1].x) * 0.5f;
            float delta = guideCenterCanvas - currentCenterCanvas;

            Undo.RecordObject(layout, "Centrar columnas");
            for (int i = 0; i < layout.slotPositions.Count; i++)
                layout.slotPositions[i] = new Vector2(layout.slotPositions[i].x + delta, layout.slotPositions[i].y);
            MarkDirty();
        }

        private void ApplyRowSpacing()
        {
            if (layout.slotPositions == null || layout.slotPositions.Count < SlotCount)
                return;

            Undo.RecordObject(layout, "Separación de filas");
            for (int col = 0; col < ColumnCount; col++)
            {
                Vector2 upperShip = CanvasToShip(layout.slotPositions[col]);
                Vector2 lowerShip = new Vector2(upperShip.x, upperShip.y + rowSpacingUi);
                layout.slotPositions[col + ColumnCount] = ShipToCanvas(lowerShip);
            }
            MarkDirty();
        }

        private void CaptureRowSpacing()
        {
            if (layout.slotPositions == null || layout.slotPositions.Count < SlotCount)
                return;
            float upper = CanvasToShip(layout.slotPositions[0]).y;
            float lower = CanvasToShip(layout.slotPositions[ColumnCount]).y;
            rowSpacingUi = lower - upper;
        }

        private void CaptureGuidesFromSlots()
        {
            if (layout.slotPositions == null || layout.slotPositions.Count < SlotCount)
                return;

            artGuideOrigin = CanvasToShip(layout.slotPositions[0]);
            artGuideSize = GetRoomSize();

            float pitchSum = 0f;
            for (int col = 1; col < ColumnCount; col++)
            {
                float previous = CanvasToShip(layout.slotPositions[col - 1]).x;
                float current = CanvasToShip(layout.slotPositions[col]).x;
                pitchSum += current - previous;
            }
            artGuidePitchX = pitchSum / (ColumnCount - 1);
            artGuidePitchY = CanvasToShip(layout.slotPositions[ColumnCount]).y - artGuideOrigin.y;
            Repaint();
        }

        private void ApplyGuidesToSlots()
        {
            if (layout.slotPositions == null)
                return;

            Undo.RecordObject(layout, "Aplicar guías a las bahías");
            for (int i = 0; i < SlotCount; i++)
            {
                int row = i / ColumnCount;
                int col = i % ColumnCount;
                Vector2 center = new Vector2(
                    artGuideOrigin.x + col * artGuidePitchX,
                    artGuideOrigin.y + row * artGuidePitchY);
                while (layout.slotPositions.Count <= i)
                    layout.slotPositions.Add(center);
                layout.slotPositions[i] = ShipToCanvas(center);
            }
            MarkDirty();
        }

        private void InitializeSlotsFromGuides()
        {
            ApplyGuidesToSlots();
        }

        private Vector2 CanvasToShip(Vector2 canvas)
        {
            Vector2 shipSize = GetShipSize();
            Vector2 worldSize = layout != null && layout.hullWorldSize.x > 0.01f
                ? layout.hullWorldSize
                : new Vector2(41.93f, 31.16f);
            float canvasScale = layout != null && layout.canvasScale > 0.0001f ? layout.canvasScale : 0.01f;

            float worldX = canvas.x * canvasScale;
            float worldY = canvas.y * canvasScale;
            float u = (worldX + worldSize.x * 0.5f) / worldSize.x;
            float v = (worldSize.y * 0.5f - worldY) / worldSize.y;
            return new Vector2(u * shipSize.x, v * shipSize.y);
        }

        private Vector2 ShipToCanvas(Vector2 shipUi)
        {
            Vector2 shipSize = GetShipSize();
            Vector2 worldSize = layout != null && layout.hullWorldSize.x > 0.01f
                ? layout.hullWorldSize
                : new Vector2(41.93f, 31.16f);
            float canvasScale = layout != null && layout.canvasScale > 0.0001f ? layout.canvasScale : 0.01f;

            float u = shipUi.x / Mathf.Max(shipSize.x, 0.0001f);
            float v = shipUi.y / Mathf.Max(shipSize.y, 0.0001f);
            float worldX = (u - 0.5f) * worldSize.x;
            float worldY = (0.5f - v) * worldSize.y;
            return new Vector2(worldX / canvasScale, worldY / canvasScale);
        }

        private Vector2 GetShipSize()
        {
            return layout != null && layout.shipUiSize.x > 1f && layout.shipUiSize.y > 1f
                ? layout.shipUiSize
                : FallbackShipSize;
        }

        private Vector2 GetRoomSize()
        {
            return layout != null && layout.roomUiSize.x > 1f && layout.roomUiSize.y > 1f
                ? layout.roomUiSize
                : FallbackRoomSize;
        }
    }
}
