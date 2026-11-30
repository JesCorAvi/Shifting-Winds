import re

# 1. Update Phase1.uss
uss_path = 'Assets/UI/Phase1.uss'
with open(uss_path, 'r', encoding='utf-8') as f:
    uss_text = f.read()

old_uss_block = '''.map-route-line {
    position: absolute;
    height: 3px;
    background-color: rgba(111, 163, 201, 0.45);
    border-radius: 2px;
}

.map-route-line.is-from-current {
    height: 4px;
    background-color: var(--selection);
}

.map-route-line.is-traveling-route {
    height: 5px;
    background-color: rgb(255, 215, 60);
}

.map-route-arrow {
    position: absolute;
    left: 50%;
    top: -7px;
    font-size: 11px;
    color: rgba(111, 163, 201, 0.75);
    -unity-text-align: middle-center;
}

.map-route-line.is-from-current .map-route-arrow {
    color: var(--selection);
    font-size: 12px;
}

.map-route-line.is-traveling-route .map-route-arrow {
    color: rgb(255, 215, 60);
    font-size: 13px;
}'''

new_uss_block = '''.map-route-line {
    position: absolute;
    height: 3px;
    background-color: rgba(111, 163, 201, 0.45);
    border-radius: 2px;
}

.map-route-line.is-from-current {
    height: 4px;
    background-color: var(--selection);
}

.map-route-line.is-traveling-route {
    height: 5px;
    background-color: rgb(255, 215, 60);
}

.map-route-chevron {
    position: absolute;
    width: 12px;
    height: 12px;
    top: -4.5px;
    border-top-width: 3px;
    border-right-width: 3px;
    border-bottom-width: 0;
    border-left-width: 0;
    border-top-color: rgba(140, 200, 245, 0.9);
    border-right-color: rgba(140, 200, 245, 0.9);
    rotate: 45deg;
}

.map-route-line.is-from-current .map-route-chevron {
    top: -4px;
    border-top-width: 3.5px;
    border-right-width: 3.5px;
    border-top-color: var(--selection);
    border-right-color: var(--selection);
}

.map-route-line.is-traveling-route .map-route-chevron {
    top: -3.5px;
    border-top-width: 4px;
    border-right-width: 4px;
    border-top-color: rgb(255, 220, 80);
    border-right-color: rgb(255, 220, 80);
}'''

if old_uss_block in uss_text:
    uss_text = uss_text.replace(old_uss_block, new_uss_block, 1)
    with open(uss_path, 'w', encoding='utf-8') as f:
        f.write(uss_text)
    print("Phase1.uss updated successfully with map-route-chevron!")
else:
    print("Warning: old_uss_block not found in Phase1.uss!")

# 2. Update Phase1UIController.cs
ui_path = 'Assets/Scripts/UI/Phase1UIController.cs'
with open(ui_path, 'r', encoding='utf-8') as f:
    ui_text = f.read()

old_add_route = '''            // Flecha direccional (▶) indicando el sentido del viento
            Label arrow = new Label("\\u25B6");
            arrow.AddToClassList("map-route-arrow");
            arrow.pickingMode = PickingMode.Ignore;
            line.Add(arrow);'''

new_add_route = '''            // Flechas/galones destacados a lo largo de la línea según distancia (estilo >--->--->)
            int chevronCount = distance > 170f ? 3 : (distance > 80f ? 2 : 1);
            for (int i = 1; i <= chevronCount; i++)
            {
                float t = (float)i / (chevronCount + 1);
                VisualElement chevron = new VisualElement();
                chevron.AddToClassList("map-route-chevron");
                chevron.pickingMode = PickingMode.Ignore;
                chevron.style.rotate = new Rotate(new Angle(45f, AngleUnit.Degree));
                chevron.style.left = distance * t - 6f;
                line.Add(chevron);
            }'''

if old_add_route in ui_text:
    ui_text = ui_text.replace(old_add_route, new_add_route, 1)
    with open(ui_path, 'w', encoding='utf-8') as f:
        f.write(ui_text)
    print("Phase1UIController.cs updated with chevrons loop!")
else:
    print("Warning: old_add_route not found in Phase1UIController.cs!")
