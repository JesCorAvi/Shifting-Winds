with open('Assets/UI/Phase1.uxml', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add ship-name-label to top-bar
old_top_bar_end = '<ui:Label name="phase-label" text="ENDLESS FLIGHT" class="phase-label" />'
new_top_bar_end = '<ui:Label name="ship-name-label" text="Céfiro Errante" class="ship-name-label" />\n            <ui:Label name="phase-label" text="ENDLESS FLIGHT" class="phase-label" />'

text = text.replace(old_top_bar_end, new_top_bar_end, 1)

# 2. Add embark-modal before game-over-modal
old_game_over = '        <ui:VisualElement name="game-over-modal" class="modal-overlay hidden">'
embark_modal = """        <!-- Modal Especial de Preparación de Expedición (Creador Inicial de Partida) -->
        <ui:VisualElement name="embark-modal" class="modal-overlay hidden">
            <ui:VisualElement class="modal-panel embark-panel">
                <!-- Cabecera -->
                <ui:VisualElement class="modal-header embark-header">
                    <ui:VisualElement class="embark-header-text">
                        <ui:Label name="embark-title" text="NUEVA EXPEDICIÓN: PREPARAR NAVE" class="modal-title" />
                        <ui:Label name="embark-subtitle" text="Personaliza tu navío volador y selecciona la tripulación inicial antes de zarpar." class="embark-subtitle" />
                    </ui:VisualElement>
                </ui:VisualElement>

                <!-- Barra de Configuración de la Nave -->
                <ui:VisualElement class="embark-ship-bar">
                    <ui:Label name="embark-ship-label" text="Nombre de la Nave:" class="embark-ship-label" />
                    <ui:TextField name="embark-ship-name" class="char-editor-text-input embark-ship-input" />
                    <ui:Button name="embark-ship-random" text="🎲" class="btn secondary embark-dice-btn" />
                </ui:VisualElement>

                <!-- Selector de Pestañas de los 3 Tripulantes -->
                <ui:VisualElement class="embark-crew-selector">
                    <ui:Button name="embark-tab-0" class="embark-crew-tab selected">
                        <ui:Image name="embark-tab-img-0" class="embark-tab-img" />
                        <ui:VisualElement class="embark-tab-info">
                            <ui:Label name="embark-tab-name-0" text="Tripulante 1" class="embark-tab-name" />
                            <ui:Label name="embark-tab-traits-0" text="Sin rasgos" class="embark-tab-traits" />
                        </ui:VisualElement>
                    </ui:Button>
                    <ui:Button name="embark-tab-1" class="embark-crew-tab">
                        <ui:Image name="embark-tab-img-1" class="embark-tab-img" />
                        <ui:VisualElement class="embark-tab-info">
                            <ui:Label name="embark-tab-name-1" text="Tripulante 2" class="embark-tab-name" />
                            <ui:Label name="embark-tab-traits-1" text="Sin rasgos" class="embark-tab-traits" />
                        </ui:VisualElement>
                    </ui:Button>
                    <ui:Button name="embark-tab-2" class="embark-crew-tab">
                        <ui:Image name="embark-tab-img-2" class="embark-tab-img" />
                        <ui:VisualElement class="embark-tab-info">
                            <ui:Label name="embark-tab-name-2" text="Tripulante 3" class="embark-tab-name" />
                            <ui:Label name="embark-tab-traits-2" text="Sin rasgos" class="embark-tab-traits" />
                        </ui:VisualElement>
                    </ui:Button>
                </ui:VisualElement>

                <!-- Contenido del Tripulante Seleccionado -->
                <ui:VisualElement class="char-editor-content embark-content">
                    <!-- Columna Izquierda: Previsualización en Vivo -->
                    <ui:VisualElement class="char-editor-preview-col">
                        <ui:VisualElement class="char-editor-preview-card">
                            <ui:VisualElement class="char-editor-portrait-box">
                                <ui:Image name="embark-preview-portrait" class="char-editor-portrait" />
                            </ui:VisualElement>
                            <ui:Label name="embark-preview-name" text="Nombre Apellido" class="char-editor-preview-name" />
                            <ui:Label name="embark-preview-traits" text="Rasgos seleccionados" class="embark-preview-traits" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-token-box">
                            <ui:Image name="embark-preview-token" class="char-editor-token" />
                            <ui:Label name="embark-token-hint" text="Aspecto en Nave" class="char-editor-token-hint" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-preview-buttons">
                            <ui:Button name="embark-random-all" text="🎲 ALEATORIO COMPLETO" class="btn secondary char-editor-quick-btn" />
                            <ui:Button name="embark-random-name" text="🎲 GENERAR NOMBRE" class="btn secondary char-editor-quick-btn" />
                        </ui:VisualElement>
                    </ui:VisualElement>

                    <!-- Columna Derecha: Controles (Identidad, Rasgos Elegibles, Fisionomía, Pelo, Barba, Ropa) -->
                    <ui:ScrollView class="char-editor-controls-col">
                        <!-- Identidad -->
                        <ui:Label name="embark-sec-identity" text="IDENTIDAD" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-field-row">
                            <ui:Label name="embark-lbl-firstname" text="Nombre:" class="char-editor-field-label" />
                            <ui:TextField name="embark-firstname" class="char-editor-text-input" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-field-row">
                            <ui:Label name="embark-lbl-surname" text="Apellido:" class="char-editor-field-label" />
                            <ui:TextField name="embark-surname" class="char-editor-text-input" />
                        </ui:VisualElement>

                        <!-- RASGOS DE PERSONALIDAD (ELEGIBLES PARA LOS 3 INICIALES) -->
                        <ui:Label name="embark-sec-traits" text="RASGOS DE PERSONALIDAD (ELIGE HASTA 2)" class="char-editor-section-header" />
                        <ui:Label name="embark-traits-desc" text="Selecciona los rasgos iniciales para este tripulante." class="embark-traits-hint" />
                        <ui:VisualElement name="embark-traits-container" class="embark-traits-grid" />

                        <!-- Fisionomía y Piel -->
                        <ui:Label name="embark-sec-body" text="FISIONOMÍA Y PIEL" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label name="embark-lbl-body" text="Tipo de Cuerpo:" class="char-editor-field-label" />
                            <ui:Button name="embark-body-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="embark-body-label" text="Estándar" class="char-editor-stepper-label" />
                            <ui:Button name="embark-body-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label name="embark-lbl-skintone" text="Tono de Piel:" class="char-editor-field-label" />
                            <ui:VisualElement name="embark-skintones" class="char-editor-palette-row" />
                        </ui:VisualElement>

                        <!-- Cabello y Barba -->
                        <ui:Label name="embark-sec-hair" text="CABELLO Y VELLO FACIAL" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label name="embark-lbl-hairstyle" text="Estilo de Pelo:" class="char-editor-field-label" />
                            <ui:Button name="embark-hair-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="embark-hair-label" text="Corto" class="char-editor-stepper-label" />
                            <ui:Button name="embark-hair-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label name="embark-lbl-haircolor" text="Color de Pelo:" class="char-editor-field-label" />
                            <ui:VisualElement name="embark-haircolors" class="char-editor-palette-row" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label name="embark-lbl-facialhair" text="Barba / Vello:" class="char-editor-field-label" />
                            <ui:Button name="embark-beard-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="embark-beard-label" text="Afeitado" class="char-editor-stepper-label" />
                            <ui:Button name="embark-beard-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>

                        <!-- Rostro y Accesorios -->
                        <ui:Label name="embark-sec-face" text="ROSTRO Y ACCESORIOS" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label name="embark-lbl-facedetail" text="Detalle Facial:" class="char-editor-field-label" />
                            <ui:Button name="embark-detail-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="embark-detail-label" text="Ninguno" class="char-editor-stepper-label" />
                            <ui:Button name="embark-detail-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>

                        <!-- Atuendo y Ropa -->
                        <ui:Label name="embark-sec-outfit" text="ATUENDO Y VESTIMENTA" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label name="embark-lbl-outfit" text="Ropa / Uniforme:" class="char-editor-field-label" />
                            <ui:Button name="embark-outfit-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="embark-outfit-label" text="Túnica de Piloto" class="char-editor-stepper-label" />
                            <ui:Button name="embark-outfit-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label name="embark-lbl-cloth1" text="Color Principal:" class="char-editor-field-label" />
                            <ui:VisualElement name="embark-cloth1" class="char-editor-palette-row" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label name="embark-lbl-cloth2" text="Color Secundario:" class="char-editor-field-label" />
                            <ui:VisualElement name="embark-cloth2" class="char-editor-palette-row" />
                        </ui:VisualElement>
                    </ui:ScrollView>
                </ui:VisualElement>

                <!-- Barra Inferior de Acción: ZARPAR -->
                <ui:VisualElement class="modal-actions embark-actions">
                    <ui:Button name="embark-launch-btn" text="🚀 ZARPAR: INICIAR EXPEDICIÓN" class="btn primary embark-launch-btn" />
                </ui:VisualElement>
            </ui:VisualElement>
        </ui:VisualElement>

""" + old_game_over

text = text.replace(old_game_over, embark_modal, 1)

with open('Assets/UI/Phase1.uxml', 'w', encoding='utf-8') as f:
    f.write(text)

print("Added embark-modal and ship-name-label to Phase1.uxml!")
