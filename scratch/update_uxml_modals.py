with open('Assets/UI/Phase1.uxml', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Add carnet-customize button
carnet_target = '<ui:Button name="carnet-unassign" text="UNASSIGN" class="btn secondary" />'
carnet_replacement = '<ui:Button name="carnet-customize" text="CUSTOMIZE" class="btn secondary" />\n                    <ui:Button name="carnet-unassign" text="UNASSIGN" class="btn secondary" />'

text = text.replace(carnet_target, carnet_replacement, 1)

# 2. Add custom-prompt-modal and character-editor-modal before help-modal or game-over
modal_target = '<ui:VisualElement name="game-over" class="modal-overlay hidden">'

new_modals = """        <!-- Modal de Pregunta de Personalización (Estilo Kenshi al unirse un tripulante) -->
        <ui:VisualElement name="custom-prompt-modal" class="modal-overlay hidden">
            <ui:VisualElement class="modal-panel custom-prompt-panel">
                <ui:VisualElement class="modal-header">
                    <ui:Label name="custom-prompt-title" text="NUEVO TRIPULANTE" class="modal-title" />
                </ui:VisualElement>
                <ui:VisualElement class="custom-prompt-body">
                    <ui:VisualElement name="custom-prompt-avatar-box" class="custom-prompt-avatar-box">
                        <ui:Image name="custom-prompt-avatar" class="custom-prompt-avatar" />
                    </ui:VisualElement>
                    <ui:VisualElement class="custom-prompt-info">
                        <ui:Label name="custom-prompt-name" text="Nombre Apellido" class="custom-prompt-name" />
                        <ui:Label name="custom-prompt-subtitle" text="Se ha unido a la nave. ¿Deseas personalizar su nombre y apariencia al estilo Kenshi?" class="custom-prompt-subtitle" />
                    </ui:VisualElement>
                </ui:VisualElement>
                <ui:VisualElement class="custom-prompt-actions">
                    <ui:Button name="custom-prompt-skip" text="MANTENER ASPECTO" class="btn secondary custom-prompt-btn" />
                    <ui:Button name="custom-prompt-edit" text="PERSONALIZAR" class="btn primary custom-prompt-btn" />
                </ui:VisualElement>
            </ui:VisualElement>
        </ui:VisualElement>

        <!-- Editor Completo de Personaje (Estilo Kenshi) -->
        <ui:VisualElement name="character-editor-modal" class="modal-overlay hidden">
            <ui:VisualElement class="modal-panel character-editor-panel">
                <ui:VisualElement class="modal-header">
                    <ui:Label name="char-editor-title" text="PERSONALIZAR TRIPULANTE" class="modal-title" />
                    <ui:Button name="char-editor-close" text="X" class="icon-button" />
                </ui:VisualElement>
                <ui:VisualElement class="char-editor-content">
                    <!-- Columna Izquierda: Previsualización en Tiempo Real -->
                    <ui:VisualElement class="char-editor-preview-col">
                        <ui:VisualElement class="char-editor-preview-card">
                            <ui:VisualElement name="char-editor-portrait-box" class="char-editor-portrait-box">
                                <ui:Image name="char-editor-portrait" class="char-editor-portrait" />
                            </ui:VisualElement>
                            <ui:Label name="char-editor-preview-name" text="Nombre Apellido" class="char-editor-preview-name" />
                            <ui:Label name="char-editor-preview-role" text="Tripulante del Viento" class="char-editor-preview-role" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-token-box">
                            <ui:Image name="char-editor-token" class="char-editor-token" />
                            <ui:Label text="Aspecto en Nave" class="char-editor-token-hint" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-preview-buttons">
                            <ui:Button name="char-editor-random-all" text="🎲 ALEATORIO COMPLETO" class="btn secondary char-editor-quick-btn" />
                            <ui:Button name="char-editor-random-name" text="🎲 GENERAR NOMBRE" class="btn secondary char-editor-quick-btn" />
                            <ui:Button name="char-editor-reset" text="↺ RESTABLECER" class="btn secondary char-editor-quick-btn" />
                        </ui:VisualElement>
                    </ui:VisualElement>

                    <!-- Columna Derecha: Controles de Personalización -->
                    <ui:ScrollView class="char-editor-controls-col">
                        <!-- Identidad -->
                        <ui:Label text="IDENTIDAD" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-field-row">
                            <ui:Label text="Nombre:" class="char-editor-field-label" />
                            <ui:TextField name="char-editor-firstname" class="char-editor-text-input" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-field-row">
                            <ui:Label text="Apellido:" class="char-editor-field-label" />
                            <ui:TextField name="char-editor-surname" class="char-editor-text-input" />
                        </ui:VisualElement>

                        <!-- Fisionomía -->
                        <ui:Label text="FISIONOMÍA Y PIEL" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label text="Tipo de Cuerpo:" class="char-editor-field-label" />
                            <ui:Button name="char-editor-body-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="char-editor-body-label" text="Estándar" class="char-editor-stepper-label" />
                            <ui:Button name="char-editor-body-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label text="Tono de Piel:" class="char-editor-field-label" />
                            <ui:VisualElement name="char-editor-skintones" class="char-editor-palette-row" />
                        </ui:VisualElement>

                        <!-- Cabello y Barba -->
                        <ui:Label text="CABELLO Y VELLO FACIAL" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label text="Estilo de Pelo:" class="char-editor-field-label" />
                            <ui:Button name="char-editor-hair-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="char-editor-hair-label" text="Corto" class="char-editor-stepper-label" />
                            <ui:Button name="char-editor-hair-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label text="Color de Pelo:" class="char-editor-field-label" />
                            <ui:VisualElement name="char-editor-haircolors" class="char-editor-palette-row" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label text="Barba / Vello:" class="char-editor-field-label" />
                            <ui:Button name="char-editor-beard-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="char-editor-beard-label" text="Ninguna" class="char-editor-stepper-label" />
                            <ui:Button name="char-editor-beard-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>

                        <!-- Rostro y Accesorios -->
                        <ui:Label text="ROSTRO Y ACCESORIOS (KENSHI)" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label text="Detalle Facial:" class="char-editor-field-label" />
                            <ui:Button name="char-editor-detail-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="char-editor-detail-label" text="Ninguno" class="char-editor-stepper-label" />
                            <ui:Button name="char-editor-detail-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>

                        <!-- Atuendo y Uniforme -->
                        <ui:Label text="ATUENDO Y VESTIMENTA" class="char-editor-section-header" />
                        <ui:VisualElement class="char-editor-stepper-row">
                            <ui:Label text="Ropa / Uniforme:" class="char-editor-field-label" />
                            <ui:Button name="char-editor-outfit-prev" text="◀" class="char-editor-stepper-btn" />
                            <ui:Label name="char-editor-outfit-label" text="Túnica de Piloto" class="char-editor-stepper-label" />
                            <ui:Button name="char-editor-outfit-next" text="▶" class="char-editor-stepper-btn" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label text="Color Principal:" class="char-editor-field-label" />
                            <ui:VisualElement name="char-editor-cloth1" class="char-editor-palette-row" />
                        </ui:VisualElement>
                        <ui:VisualElement class="char-editor-palette-box">
                            <ui:Label text="Color Secundario:" class="char-editor-field-label" />
                            <ui:VisualElement name="char-editor-cloth2" class="char-editor-palette-row" />
                        </ui:VisualElement>
                    </ui:ScrollView>
                </ui:VisualElement>

                <!-- Pie de Acciones -->
                <ui:VisualElement class="char-editor-footer">
                    <ui:Button name="char-editor-cancel" text="CANCELAR" class="btn secondary char-editor-footer-btn" />
                    <ui:Button name="char-editor-save" text="✔ GUARDAR TRIPULANTE" class="btn primary char-editor-footer-btn" />
                </ui:VisualElement>
            </ui:VisualElement>
        </ui:VisualElement>

        """ + modal_target

text = text.replace(modal_target, new_modals, 1)

with open('Assets/UI/Phase1.uxml', 'w', encoding='utf-8') as f:
    f.write(text)
print("Updated Phase1.uxml with custom modals")
