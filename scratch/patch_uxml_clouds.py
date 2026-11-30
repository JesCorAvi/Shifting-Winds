# -*- coding: utf-8 -*-
with open('Assets/UI/Phase1.uxml', 'r', encoding='utf-8') as f:
    text = f.read()

ground_target = '<ui:VisualElement name="ground" class="ground" />'
new_ground = '<ui:VisualElement name="ground" class="ground" />\n        <ui:VisualElement name="clouds-container" class="clouds-container" picking-mode="Ignore" />'

if ground_target not in text:
    raise RuntimeError("ground_target not found")
text = text.replace(ground_target, new_ground, 1)

# Find ship closing tag before log-panel
ship_end_target = """        <ui:VisualElement name="ship" class="ship">
            <ui:VisualElement name="room-layer" class="layer" />
            <ui:VisualElement name="crew-deck" class="layer" />
        </ui:VisualElement>"""

new_ship_end = """        <ui:VisualElement name="ship" class="ship">
            <ui:VisualElement name="room-layer" class="layer" />
            <ui:VisualElement name="crew-deck" class="layer" />
        </ui:VisualElement>
        <ui:VisualElement name="fore-wind-container" class="fore-wind-container" picking-mode="Ignore" />"""

if ship_end_target not in text:
    raise RuntimeError("ship_end_target not found")
text = text.replace(ship_end_target, new_ship_end, 1)

with open('Assets/UI/Phase1.uxml', 'w', encoding='utf-8') as f:
    f.write(text)

print("Phase1.uxml updated with cloud containers successfully!")
