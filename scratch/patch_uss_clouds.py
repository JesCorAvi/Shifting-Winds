# -*- coding: utf-8 -*-
with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

new_styles = """

/* --- Capas de Ambiente, Nubes y Viento --- */
.clouds-container {
    position: absolute;
    left: 0;
    top: 0;
    right: 0;
    bottom: 0;
    overflow: hidden;
}

.fore-wind-container {
    position: absolute;
    left: 0;
    top: 0;
    right: 0;
    bottom: 0;
    overflow: hidden;
}

.cloud-element {
    position: absolute;
    -unity-background-scale-mode: stretch-to-fill;
}

/* --- Indicadores de Estado y Animación de Personajes --- */
.token-status-icon {
    position: absolute;
    top: -16px;
    font-size: 14px;
    -unity-text-align: middle-center;
    opacity: 0.95;
}
"""

text += new_styles

with open('Assets/UI/Phase1.uss', 'w', encoding='utf-8') as f:
    f.write(text)

print("Phase1.uss updated with clouds and status icon styles!")
