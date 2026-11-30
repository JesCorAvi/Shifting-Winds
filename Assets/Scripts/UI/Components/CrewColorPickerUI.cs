using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ShiftingWinds
{
    /// <summary>
    /// Coordina múltiples selectores de color dentro de un mismo modal para que
    /// solo un panel HSV desplegable esté abierto a la vez y libere texturas al reconstruirse.
    /// </summary>
    public class CrewColorPickerGroup
    {
        private readonly List<CrewColorPickerUI> pickers = new List<CrewColorPickerUI>();

        public void Register(CrewColorPickerUI picker)
        {
            if (picker != null && !pickers.Contains(picker))
                pickers.Add(picker);
        }

        public void CollapseOthers(CrewColorPickerUI active)
        {
            for (int i = 0; i < pickers.Count; i++)
            {
                if (pickers[i] != null && pickers[i] != active)
                    pickers[i].SetExpanded(false);
            }
        }

        public void Clear()
        {
            for (int i = 0; i < pickers.Count; i++)
                pickers[i]?.Dispose();
            pickers.Clear();
        }
    }

    /// <summary>
    /// Selector de color completo para UI Toolkit: combina muestras rápidas con un
    /// Color Picker HSV interactivo (cuadrado Saturación/Brillo, barra Hue, campo Hex y lectura RGB).
    /// </summary>
    public class CrewColorPickerUI
    {
        private const int SvTexSize = 64;
        private const int HueTexHeight = 128;

        private static Texture2D sharedHueTex;

        private readonly VisualElement host;
        private readonly CrewColorPickerGroup group;
        private readonly Action<Color> onColorChanged;

        private readonly List<Button> presetButtons = new List<Button>();
        private Button triggerBtn;
        private VisualElement triggerSwatch;
        private Label triggerHexLabel;
        private Label triggerActionLabel;

        private VisualElement popover;
        private VisualElement svArea;
        private VisualElement svCursor;
        private VisualElement hueArea;
        private VisualElement hueCursor;
        private VisualElement previewBox;
        private TextField hexField;
        private Label rgbReadout;
        private Button closeBtn;

        private Texture2D svTex;
        private Color[] svBuffer;

        private float hue;
        private float sat;
        private float val;
        private Color currentColor;
        private bool isExpanded;
        private bool suppressHexCallback;

        public CrewColorPickerUI(
            VisualElement container,
            Color[] presets,
            Color initialColor,
            Action<Color> onColorChanged,
            CrewColorPickerGroup group = null)
        {
            this.host = container;
            this.onColorChanged = onColorChanged;
            this.group = group;
            this.group?.Register(this);

            SetColorInternal(initialColor, updateHsv: true, notify: false);
            BuildUI(presets);
            RefreshVisuals();
        }

        public void SetColor(Color color)
        {
            SetColorInternal(color, updateHsv: true, notify: false);
            RefreshVisuals();
        }

        public void SetExpanded(bool expanded)
        {
            isExpanded = expanded;
            if (popover != null)
                popover.style.display = isExpanded ? DisplayStyle.Flex : DisplayStyle.None;
            if (triggerBtn != null)
                triggerBtn.EnableInClassList("active", isExpanded);

            if (isExpanded)
            {
                group?.CollapseOthers(this);
                UpdateSvTexture();
                RefreshCursors();
            }
        }

        public void UpdateLocalization()
        {
            if (triggerActionLabel != null)
                triggerActionLabel.text = Localization.T("custom.picker.open");
            if (closeBtn != null)
                closeBtn.text = Localization.T("custom.picker.done");
        }

        public void Dispose()
        {
            if (svTex != null)
            {
                UnityEngine.Object.DestroyImmediate(svTex);
                svTex = null;
            }
        }

        private void BuildUI(Color[] presets)
        {
            if (host == null) return;
            host.Clear();
            presetButtons.Clear();

            VisualElement topRow = new VisualElement();
            topRow.AddToClassList("color-picker-row");

            if (presets != null)
            {
                for (int i = 0; i < presets.Length; i++)
                {
                    Color preset = presets[i];
                    Button swatch = new Button();
                    swatch.AddToClassList("char-editor-color-swatch");
                    swatch.style.backgroundColor = preset;
                    swatch.clicked += () =>
                    {
                        SetColorInternal(preset, updateHsv: true, notify: true);
                        RefreshVisuals();
                    };
                    topRow.Add(swatch);
                    presetButtons.Add(swatch);
                }
            }

            // Botón disparador del Color Picker HSV libre
            triggerBtn = new Button();
            triggerBtn.AddToClassList("color-picker-trigger");
            triggerBtn.clicked += () => SetExpanded(!isExpanded);

            triggerSwatch = new VisualElement();
            triggerSwatch.AddToClassList("color-picker-trigger-swatch");
            triggerSwatch.pickingMode = PickingMode.Ignore;

            triggerHexLabel = new Label("#FFFFFF");
            triggerHexLabel.AddToClassList("color-picker-trigger-hex");
            triggerHexLabel.pickingMode = PickingMode.Ignore;

            triggerActionLabel = new Label(Localization.T("custom.picker.open"));
            triggerActionLabel.AddToClassList("color-picker-trigger-action");
            triggerActionLabel.pickingMode = PickingMode.Ignore;

            triggerBtn.Add(triggerSwatch);
            triggerBtn.Add(triggerHexLabel);
            triggerBtn.Add(triggerActionLabel);
            topRow.Add(triggerBtn);
            host.Add(topRow);

            // Panel desplegable HSV
            popover = new VisualElement();
            popover.AddToClassList("color-picker-popover");
            popover.style.display = DisplayStyle.None;

            VisualElement controlsRow = new VisualElement();
            controlsRow.AddToClassList("color-picker-controls-row");

            // 1. Cuadrado Saturación / Valor (SV)
            svTex = new Texture2D(SvTexSize, SvTexSize, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            svBuffer = new Color[SvTexSize * SvTexSize];

            svArea = new VisualElement();
            svArea.AddToClassList("color-picker-sv-area");
            svArea.style.backgroundImage = new StyleBackground(svTex);

            svCursor = new VisualElement();
            svCursor.AddToClassList("color-picker-sv-cursor");
            svCursor.pickingMode = PickingMode.Ignore;
            svArea.Add(svCursor);
            BindSvPointerEvents(svArea);
            controlsRow.Add(svArea);

            // 2. Barra vertical de Tono (Hue)
            EnsureSharedHueTexture();
            hueArea = new VisualElement();
            hueArea.AddToClassList("color-picker-hue-area");
            hueArea.style.backgroundImage = new StyleBackground(sharedHueTex);

            hueCursor = new VisualElement();
            hueCursor.AddToClassList("color-picker-hue-cursor");
            hueCursor.pickingMode = PickingMode.Ignore;
            hueArea.Add(hueCursor);
            BindHuePointerEvents(hueArea);
            controlsRow.Add(hueArea);

            // 3. Columna derecha: Muestra, Hex editable, RGB y botón cerrar
            VisualElement metaCol = new VisualElement();
            metaCol.AddToClassList("color-picker-meta-col");

            previewBox = new VisualElement();
            previewBox.AddToClassList("color-picker-preview-box");
            metaCol.Add(previewBox);

            hexField = new TextField();
            hexField.AddToClassList("color-picker-hex-input");
            hexField.maxLength = 7;
            hexField.RegisterValueChangedCallback(evt =>
            {
                if (suppressHexCallback) return;
                string txt = evt.newValue != null ? evt.newValue.Trim() : string.Empty;
                if (!txt.StartsWith("#")) txt = "#" + txt;
                if (txt.Length == 7 && ColorUtility.TryParseHtmlString(txt, out Color parsed))
                {
                    parsed.a = 1f;
                    SetColorInternal(parsed, updateHsv: true, notify: true);
                    RefreshVisuals(skipHexField: true);
                }
            });
            metaCol.Add(hexField);

            rgbReadout = new Label("R 255  G 255  B 255");
            rgbReadout.AddToClassList("color-picker-rgb-label");
            metaCol.Add(rgbReadout);

            closeBtn = new Button(() => SetExpanded(false))
            {
                text = Localization.T("custom.picker.done")
            };
            closeBtn.AddToClassList("color-picker-done-btn");
            metaCol.Add(closeBtn);

            controlsRow.Add(metaCol);
            popover.Add(controlsRow);
            host.Add(popover);
        }

        private void BindSvPointerEvents(VisualElement target)
        {
            target.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 0) return;
                target.CapturePointer(evt.pointerId);
                evt.StopPropagation();
                ApplySvFromLocalPosition(evt.localPosition);
            });
            target.RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (!target.HasPointerCapture(evt.pointerId)) return;
                evt.StopPropagation();
                ApplySvFromLocalPosition(evt.localPosition);
            });
            target.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (target.HasPointerCapture(evt.pointerId))
                {
                    target.ReleasePointer(evt.pointerId);
                    evt.StopPropagation();
                }
            });
            target.RegisterCallback<PointerCaptureOutEvent>(evt => { });
        }

        private void BindHuePointerEvents(VisualElement target)
        {
            target.RegisterCallback<PointerDownEvent>(evt =>
            {
                if (evt.button != 0) return;
                target.CapturePointer(evt.pointerId);
                evt.StopPropagation();
                ApplyHueFromLocalPosition(evt.localPosition);
            });
            target.RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (!target.HasPointerCapture(evt.pointerId)) return;
                evt.StopPropagation();
                ApplyHueFromLocalPosition(evt.localPosition);
            });
            target.RegisterCallback<PointerUpEvent>(evt =>
            {
                if (target.HasPointerCapture(evt.pointerId))
                {
                    target.ReleasePointer(evt.pointerId);
                    evt.StopPropagation();
                }
            });
            target.RegisterCallback<PointerCaptureOutEvent>(evt => { });
        }

        private void ApplySvFromLocalPosition(Vector2 localPos)
        {
            float w = svArea != null && svArea.resolvedStyle.width > 1f ? svArea.resolvedStyle.width : 128f;
            float h = svArea != null && svArea.resolvedStyle.height > 1f ? svArea.resolvedStyle.height : 112f;

            sat = Mathf.Clamp01(localPos.x / w);
            val = 1f - Mathf.Clamp01(localPos.y / h);
            Color col = Color.HSVToRGB(hue, sat, val);
            col.a = 1f;
            SetColorInternal(col, updateHsv: false, notify: true);
            RefreshVisuals();
        }

        private void ApplyHueFromLocalPosition(Vector2 localPos)
        {
            float h = hueArea != null && hueArea.resolvedStyle.height > 1f ? hueArea.resolvedStyle.height : 112f;
            hue = Mathf.Clamp01(1f - (localPos.y / h));
            Color col = Color.HSVToRGB(hue, sat, val);
            col.a = 1f;
            SetColorInternal(col, updateHsv: false, notify: true);
            UpdateSvTexture();
            RefreshVisuals();
        }

        private void SetColorInternal(Color color, bool updateHsv, bool notify)
        {
            color.a = 1f;
            currentColor = color;
            if (updateHsv)
            {
                Color.RGBToHSV(color, out float newH, out float newS, out float newV);
                if (newS > 0.005f) hue = newH;
                sat = newS;
                val = newV;
            }
            if (notify)
                onColorChanged?.Invoke(currentColor);
        }

        private void RefreshVisuals(bool skipHexField = false)
        {
            string hex = "#" + ColorUtility.ToHtmlStringRGB(currentColor);

            if (triggerSwatch != null)
                triggerSwatch.style.backgroundColor = currentColor;
            if (triggerHexLabel != null)
                triggerHexLabel.text = hex;
            if (previewBox != null)
                previewBox.style.backgroundColor = currentColor;

            if (!skipHexField && hexField != null)
            {
                suppressHexCallback = true;
                hexField.SetValueWithoutNotify(hex);
                suppressHexCallback = false;
            }

            if (rgbReadout != null)
            {
                Color32 c32 = currentColor;
                rgbReadout.text = $"R {c32.r}  G {c32.g}  B {c32.b}";
            }

            for (int i = 0; i < presetButtons.Count; i++)
            {
                Button btn = presetButtons[i];
                Color c = btn.resolvedStyle.backgroundColor;
                if (c.a < 0.01f) c = btn.style.backgroundColor.value;
                bool selected = Vector4.Distance(c, currentColor) < 0.05f;
                btn.EnableInClassList("selected", selected);
            }

            if (isExpanded)
            {
                UpdateSvTexture();
                RefreshCursors();
            }
        }

        private void RefreshCursors()
        {
            if (svCursor != null)
            {
                svCursor.style.left = Length.Percent(sat * 100f);
                svCursor.style.top = Length.Percent((1f - val) * 100f);
            }
            if (hueCursor != null)
            {
                hueCursor.style.top = Length.Percent((1f - hue) * 100f);
            }
        }

        private void UpdateSvTexture()
        {
            if (svTex == null || svBuffer == null) return;

            for (int y = 0; y < SvTexSize; y++)
            {
                float v = (float)y / (SvTexSize - 1);
                for (int x = 0; x < SvTexSize; x++)
                {
                    float s = (float)x / (SvTexSize - 1);
                    svBuffer[y * SvTexSize + x] = Color.HSVToRGB(hue, s, v);
                }
            }
            svTex.SetPixels(svBuffer);
            svTex.Apply();
        }

        private static void EnsureSharedHueTexture()
        {
            if (sharedHueTex != null) return;
            sharedHueTex = new Texture2D(1, HueTexHeight, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                name = "SharedHueSpectrum"
            };
            Color[] cols = new Color[HueTexHeight];
            for (int y = 0; y < HueTexHeight; y++)
            {
                float h = (float)y / (HueTexHeight - 1);
                cols[y] = Color.HSVToRGB(h, 1f, 1f);
            }
            sharedHueTex.SetPixels(cols);
            sharedHueTex.Apply();
        }
    }
}
