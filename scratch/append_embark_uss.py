with open('Assets/UI/Phase1.uss', 'a', encoding='utf-8') as f:
    f.write("""

/* =========================================================================
   MODAL DE EXPEDICIÓN INICIAL (PREPARACIÓN DE NAVE Y TRIPULACIÓN)
   ========================================================================= */

.ship-name-label {
    font-size: 14px;
    -unity-font-style: bold;
    color: #ffb432;
    margin-right: 14px;
    align-self: center;
    letter-spacing: 1px;
}

.embark-panel {
    width: 900px;
    max-width: 95%;
    max-height: 88%;
    padding: 16px 20px;
}

.embark-header {
    margin-bottom: 6px;
}

.embark-subtitle {
    font-size: 13px;
    color: #9ab0c6;
    margin-top: 2px;
}

.embark-ship-bar {
    flex-direction: row;
    align-items: center;
    background-color: #0b131c;
    border-width: 1px;
    border-color: #1e2c3d;
    border-radius: 6px;
    padding: 8px 14px;
    margin-bottom: 10px;
}

.embark-ship-label {
    font-size: 13px;
    -unity-font-style: bold;
    color: #d1dde8;
    margin-right: 10px;
}

.embark-ship-input {
    flex-grow: 1;
    height: 32px;
    margin-right: 8px;
}

.embark-dice-btn {
    width: 36px;
    height: 32px;
    font-size: 16px;
    padding: 0;
}

.embark-crew-selector {
    flex-direction: row;
    gap: 8px;
    margin-bottom: 10px;
}

.embark-crew-tab {
    flex: 1;
    flex-direction: row;
    align-items: center;
    padding: 6px 10px;
    background-color: #0d1722;
    border-width: 1.5px;
    border-color: #1a2736;
    border-radius: 6px;
    cursor: link;
}

.embark-crew-tab:hover {
    background-color: #132130;
    border-color: #314a66;
}

.embark-crew-tab.selected {
    background-color: #162638;
    border-color: #ffb432;
    border-width: 2px;
}

.embark-tab-img {
    width: 36px;
    height: 36px;
    border-radius: 4px;
    margin-right: 8px;
    background-color: #080d14;
}

.embark-tab-info {
    flex-direction: column;
    justify-content: center;
}

.embark-tab-name {
    font-size: 13px;
    -unity-font-style: bold;
    color: #ffffff;
}

.embark-tab-traits {
    font-size: 11px;
    color: #ffb432;
    margin-top: 1px;
}

.embark-content {
    flex-grow: 1;
    max-height: 400px;
}

.embark-preview-traits {
    font-size: 12px;
    color: #ffb432;
    -unity-font-style: bold;
    margin-top: 3px;
    white-space: normal;
    -unity-text-align: middle-center;
}

.embark-token-hint {
    font-size: 11px;
    color: #7b91a6;
    margin-top: 2px;
}

.embark-traits-hint {
    font-size: 12px;
    color: #8fa6bd;
    margin-bottom: 6px;
}

.embark-traits-grid {
    flex-direction: row;
    flex-wrap: wrap;
    gap: 6px;
    margin-bottom: 12px;
}

.embark-trait-chip {
    flex-direction: row;
    align-items: center;
    padding: 5px 9px;
    background-color: #091018;
    border-width: 1px;
    border-color: #1e2c3d;
    border-radius: 6px;
    cursor: link;
    margin-right: 4px;
    margin-bottom: 4px;
}

.embark-trait-chip:hover {
    border-color: #4a6785;
    background-color: #111e2b;
}

.embark-trait-chip.selected {
    background-color: #2b220d;
    border-color: #ffb432;
    border-width: 1.5px;
}

.embark-trait-icon {
    width: 16px;
    height: 16px;
    margin-right: 6px;
}

.embark-trait-name {
    font-size: 12px;
    -unity-font-style: bold;
    color: #cdd9e5;
}

.embark-trait-chip.selected .embark-trait-name {
    color: #ffb432;
}

.embark-actions {
    flex-direction: row;
    justify-content: flex-end;
    margin-top: 8px;
    padding-top: 8px;
    border-top-width: 1px;
    border-top-color: #1a2736;
}

.embark-launch-btn {
    height: 44px;
    min-width: 260px;
    font-size: 15px;
    letter-spacing: 1px;
    -unity-font-style: bold;
    background-color: #d9822b;
    color: #ffffff;
}

.embark-launch-btn:hover {
    background-color: #ea9136;
}
""")

print("Appended embark styles to Phase1.uss")
