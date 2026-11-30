# -*- coding: utf-8 -*-

# 1. Fix Assets/UI/Phase1.uss
with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    uss = f.read()

uss = uss.replace(
"""char-editor-preview-name {
    font-size: 18px;
    color: var(--text);
    -unity-font-style: bold;
    text-align: center;
}""",
"""char-editor-preview-name {
    font-size: 18px;
    color: var(--text);
    -unity-font-style: bold;
    -unity-text-align: middle-center;
}"""
)

uss = uss.replace(
"""char-editor-preview-role {
    font-size: 12px;
    color: var(--muted);
    text-align: center;
}""",
"""char-editor-preview-role {
    font-size: 12px;
    color: var(--muted);
    -unity-text-align: middle-center;
}"""
)

uss = uss.replace(
"""char-editor-stepper-label {
    flex-grow: 1;
    text-align: center;
    font-size: 13px;
    color: var(--text);
    -unity-font-style: bold;
}""",
"""char-editor-stepper-label {
    flex-grow: 1;
    -unity-text-align: middle-center;
    font-size: 13px;
    color: var(--text);
    -unity-font-style: bold;
}"""
)

uss = uss.replace("    selection-color: #ffb432;\n", "")

uss = uss.replace(
""".embark-crew-selector {
    flex-direction: row;
    gap: 8px;
    margin-bottom: 10px;
}

.embark-crew-tab {""",
""".embark-crew-selector {
    flex-direction: row;
    margin-bottom: 10px;
}

.embark-crew-tab {
    margin-right: 8px;"""
)

uss = uss.replace(
""".embark-traits-grid {
    flex-direction: row;
    flex-wrap: wrap;
    gap: 6px;
    margin-bottom: 12px;
}

.embark-trait-chip {""",
""".embark-traits-grid {
    flex-direction: row;
    flex-wrap: wrap;
    margin-bottom: 12px;
}

.embark-trait-chip {
    margin-right: 6px;
    margin-bottom: 6px;"""
)

with open('Assets/UI/Phase1.uss', 'w', encoding='utf-8') as f:
    f.write(uss)

# 2. Fix MapVisualEditorWindow.cs (remove unused selectedCrewIndex)
with open('Assets/Editor/MapVisualEditorWindow.cs', 'r', encoding='utf-8') as f:
    editor_cs = f.read()

editor_cs = editor_cs.replace('        private int selectedCrewIndex = 0;\n', '')

with open('Assets/Editor/MapVisualEditorWindow.cs', 'w', encoding='utf-8') as f:
    f.write(editor_cs)

print("USS warnings and unused field fixed!")
