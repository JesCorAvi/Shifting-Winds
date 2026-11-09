# 1. Update Phase1.uss
uss_path = 'Assets/UI/Phase1.uss'
with open(uss_path, 'r', encoding='utf-8') as f:
    uss_text = f.read()

target_uss = '''.map-node-badge {
    position: absolute;
    right: -4px;
    bottom: -4px;
    width: 18px;
    height: 18px;
    border-radius: 9px;
    background-color: rgb(30, 40, 56);
    border-width: 1px;
    border-color: rgba(255, 255, 255, 0.5);
    align-items: center;
    justify-content: center;
}

.map-node-badge-text {
    font-size: 10px;
    color: rgb(220, 235, 245);
    -unity-font-style: bold;
}'''

new_uss = '''.map-node-badge {
    position: absolute;
    right: -4px;
    bottom: -4px;
    width: 20px;
    height: 20px;
    border-radius: 10px;
    background-color: rgb(16, 24, 36);
    border-width: 1.5px;
    border-color: rgba(255, 255, 255, 0.65);
    align-items: center;
    justify-content: center;
    padding: 0;
    margin: 0;
}

.map-node-badge.is-favorable {
    border-color: rgb(240, 180, 40);
    background-color: rgb(28, 40, 58);
}

.map-node-badge-text {
    margin: 0;
    padding: 0;
    width: 100%;
    height: 100%;
    font-size: 11px;
    color: rgb(255, 255, 255);
    -unity-font-style: bold;
    -unity-text-align: middle-center;
}

.map-node-badge.is-favorable .map-node-badge-text {
    color: rgb(255, 220, 100);
}'''

if target_uss in uss_text:
    uss_text = uss_text.replace(target_uss, new_uss, 1)
    with open(uss_path, 'w', encoding='utf-8') as f:
        f.write(uss_text)
    print("Phase1.uss updated successfully!")
else:
    print("Warning: target_uss not found in Phase1.uss!")

# 2. Update Phase1UIController.cs
ui_path = 'Assets/Scripts/UI/Phase1UIController.cs'
with open(ui_path, 'r', encoding='utf-8') as f:
    ui_text = f.read()

target_ui = '''            if (definition.EffectiveLootCharges > 0)
            {
                VisualElement badge = new VisualElement();
                badge.AddToClassList("map-node-badge");
                badge.pickingMode = PickingMode.Ignore;
                Label badgeText = new Label(charges.ToString());
                badgeText.AddToClassList("map-node-badge-text");
                badgeText.pickingMode = PickingMode.Ignore;
                badge.Add(badgeText);
                node.Add(badge);
            }'''

new_ui = '''            // Badge con los turnos que tarda en llegar a este nodo (perfectamente centrado)
            if (!current)
            {
                int travelTurns;
                bool isFavorable = false;

                if (state.Map.Travel != null && index == state.Map.Travel.ToNodeIndex)
                {
                    travelTurns = state.Map.Travel.TurnsRemaining;
                }
                else
                {
                    travelTurns = WindSystem.CalculateTravelTurns(state, state.Map.CurrentNodeIndex, index, out isFavorable);
                }

                VisualElement badge = new VisualElement();
                badge.AddToClassList("map-node-badge");
                if (isFavorable)
                    badge.AddToClassList("is-favorable");
                badge.pickingMode = PickingMode.Ignore;

                Label badgeText = new Label(travelTurns.ToString());
                badgeText.AddToClassList("map-node-badge-text");
                badgeText.pickingMode = PickingMode.Ignore;
                badgeText.style.unityTextAlign = TextAnchor.MiddleCenter;
                badgeText.style.marginLeft = 0;
                badgeText.style.marginRight = 0;
                badgeText.style.marginTop = 0;
                badgeText.style.marginBottom = 0;
                badgeText.style.paddingLeft = 0;
                badgeText.style.paddingRight = 0;
                badgeText.style.paddingTop = 0;
                badgeText.style.paddingBottom = 0;

                badge.Add(badgeText);
                node.Add(badge);
            }'''

if target_ui in ui_text:
    ui_text = ui_text.replace(target_ui, new_ui, 1)
    with open(ui_path, 'w', encoding='utf-8') as f:
        f.write(ui_text)
    print("Phase1UIController.cs updated successfully!")
else:
    print("Warning: target_ui not found in Phase1UIController.cs!")
