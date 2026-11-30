with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

new_styles = """
/* ========================================================================= */
/* MODAL DE PREGUNTA DE PERSONALIZACIÓN (ESTILO KENSHI)                     */
/* ========================================================================= */

.custom-prompt-panel {
    width: 520px;
    background-color: var(--panel);
    border-radius: 12px;
    border-width: 2px;
    border-color: var(--accent);
    padding: 24px;
}

.custom-prompt-body {
    flex-direction: row;
    align-items: center;
    margin-top: 12px;
    margin-bottom: 20px;
}

.custom-prompt-avatar-box {
    width: 88px;
    height: 88px;
    background-color: var(--panel-alt);
    border-radius: 8px;
    border-width: 1px;
    border-color: var(--border);
    justify-content: center;
    align-items: center;
    margin-right: 18px;
    overflow: hidden;
}

.custom-prompt-avatar {
    width: 84px;
    height: 84px;
    -unity-background-scale-mode: scale-to-fit;
}

.custom-prompt-info {
    flex-grow: 1;
    justify-content: center;
}

.custom-prompt-name {
    font-size: 20px;
    color: var(--text);
    -unity-font-style: bold;
    margin-bottom: 4px;
}

.custom-prompt-subtitle {
    font-size: 13px;
    color: var(--muted);
    white-space: normal;
}

.custom-prompt-actions {
    flex-direction: row;
    justify-content: flex-end;
    margin-top: 8px;
}

.custom-prompt-btn {
    min-width: 160px;
    height: 42px;
    margin-left: 10px;
}

/* ========================================================================= */
/* EDITOR COMPLETO DE PERSONAJES (ESTILO KENSHI)                            */
/* ========================================================================= */

.character-editor-panel {
    width: 900px;
    height: 640px;
    background-color: var(--panel);
    border-radius: 12px;
    border-width: 2px;
    border-color: var(--accent);
    padding: 20px;
}

.char-editor-content {
    flex-direction: row;
    flex-grow: 1;
    margin-top: 10px;
    margin-bottom: 12px;
    overflow: hidden;
}

/* Columna Izquierda: Preview */
.char-editor-preview-col {
    width: 310px;
    margin-right: 20px;
    align-items: center;
}

.char-editor-preview-card {
    width: 100%;
    background-color: var(--panel-alt);
    border-radius: 10px;
    border-width: 1px;
    border-color: var(--border);
    padding: 16px;
    align-items: center;
    margin-bottom: 12px;
}

.char-editor-portrait-box {
    width: 136px;
    height: 136px;
    background-color: #121820;
    border-radius: 8px;
    border-width: 2px;
    border-color: var(--accent);
    justify-content: center;
    align-items: center;
    overflow: hidden;
    margin-bottom: 10px;
}

.char-editor-portrait {
    width: 132px;
    height: 132px;
    -unity-background-scale-mode: scale-to-fit;
}

.char-editor-preview-name {
    font-size: 18px;
    color: var(--text);
    -unity-font-style: bold;
    text-align: center;
}

.char-editor-preview-role {
    font-size: 12px;
    color: var(--muted);
    text-align: center;
}

.char-editor-token-box {
    flex-direction: row;
    align-items: center;
    background-color: var(--panel-alt);
    border-radius: 8px;
    border-width: 1px;
    border-color: var(--border);
    padding: 8px 16px;
    margin-bottom: 12px;
    width: 100%;
    justify-content: center;
}

.char-editor-token {
    width: 36px;
    height: 48px;
    margin-right: 12px;
    -unity-background-scale-mode: scale-to-fit;
}

.char-editor-token-hint {
    font-size: 11px;
    color: var(--muted);
}

.char-editor-preview-buttons {
    width: 100%;
}

.char-editor-quick-btn {
    height: 34px;
    font-size: 12px;
    margin-bottom: 6px;
    border-radius: 6px;
}

/* Columna Derecha: Controles */
.char-editor-controls-col {
    flex-grow: 1;
    background-color: #131922;
    border-radius: 10px;
    border-width: 1px;
    border-color: var(--border);
    padding: 16px;
}

.char-editor-section-header {
    font-size: 12px;
    color: var(--accent);
    -unity-font-style: bold;
    letter-spacing: 1px;
    margin-top: 10px;
    margin-bottom: 8px;
    border-bottom-width: 1px;
    border-bottom-color: rgba(255, 180, 50, 0.25);
    padding-bottom: 4px;
}

.char-editor-field-row {
    flex-direction: row;
    align-items: center;
    margin-bottom: 6px;
}

.char-editor-field-label {
    width: 120px;
    font-size: 13px;
    color: var(--text);
}

.char-editor-text-input {
    flex-grow: 1;
    height: 32px;
    background-color: var(--panel-alt);
    border-width: 1px;
    border-color: var(--border);
    border-radius: 6px;
    color: var(--text);
    padding-left: 8px;
}

.char-editor-stepper-row {
    flex-direction: row;
    align-items: center;
    margin-bottom: 8px;
}

.char-editor-stepper-btn {
    width: 32px;
    height: 30px;
    background-color: var(--panel-alt);
    color: var(--text);
    border-width: 1px;
    border-color: var(--border);
    border-radius: 4px;
    font-size: 14px;
}

.char-editor-stepper-btn:hover {
    background-color: var(--accent);
    color: #121820;
}

.char-editor-stepper-label {
    flex-grow: 1;
    text-align: center;
    font-size: 13px;
    color: var(--text);
    -unity-font-style: bold;
}

.char-editor-palette-box {
    flex-direction: row;
    align-items: center;
    margin-bottom: 8px;
}

.char-editor-palette-row {
    flex-direction: row;
    flex-wrap: wrap;
    flex-grow: 1;
}

.char-editor-color-swatch {
    width: 26px;
    height: 26px;
    border-radius: 13px;
    margin: 3px;
    border-width: 2px;
    border-color: #222c38;
}

.char-editor-color-swatch.selected {
    border-color: var(--accent);
    border-width: 3px;
}

.char-editor-footer {
    flex-direction: row;
    justify-content: flex-end;
    margin-top: 6px;
}

.char-editor-footer-btn {
    min-width: 170px;
    height: 42px;
    margin-left: 12px;
}
"""

if ".char-editor-panel" not in text:
    text += new_styles

with open('Assets/UI/Phase1.uss', 'w', encoding='utf-8') as f:
    f.write(text)
print("Updated Phase1.uss with character customizer styles")
