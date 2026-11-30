with open('Assets/UI/Phase1.uxml', 'r', encoding='utf-8') as f:
    text = f.read()

replacements = [
    ('<ui:Label text="Aspecto en Nave" class="char-editor-token-hint" />',
     '<ui:Label name="char-editor-token-hint" text="Aspecto en Nave" class="char-editor-token-hint" />'),
    ('<ui:Label text="IDENTIDAD" class="char-editor-section-header" />',
     '<ui:Label name="char-editor-sec-identity" text="IDENTIDAD" class="char-editor-section-header" />'),
    ('<ui:Label text="Nombre:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-firstname" text="Nombre:" class="char-editor-field-label" />'),
    ('<ui:Label text="Apellido:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-surname" text="Apellido:" class="char-editor-field-label" />'),
    ('<ui:Label text="FISIONOMÍA Y PIEL" class="char-editor-section-header" />',
     '<ui:Label name="char-editor-sec-body" text="FISIONOMÍA Y PIEL" class="char-editor-section-header" />'),
    ('<ui:Label text="Tipo de Cuerpo:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-body" text="Tipo de Cuerpo:" class="char-editor-field-label" />'),
    ('<ui:Label text="Tono de Piel:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-skintone" text="Tono de Piel:" class="char-editor-field-label" />'),
    ('<ui:Label text="CABELLO Y VELLO FACIAL" class="char-editor-section-header" />',
     '<ui:Label name="char-editor-sec-hair" text="CABELLO Y VELLO FACIAL" class="char-editor-section-header" />'),
    ('<ui:Label text="Estilo de Pelo:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-hairstyle" text="Estilo de Pelo:" class="char-editor-field-label" />'),
    ('<ui:Label text="Color de Pelo:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-haircolor" text="Color de Pelo:" class="char-editor-field-label" />'),
    ('<ui:Label text="Barba / Vello:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-facialhair" text="Barba / Vello:" class="char-editor-field-label" />'),
    ('<ui:Label text="ROSTRO Y ACCESORIOS" class="char-editor-section-header" />',
     '<ui:Label name="char-editor-sec-face" text="ROSTRO Y ACCESORIOS" class="char-editor-section-header" />'),
    ('<ui:Label text="Detalle Facial:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-facedetail" text="Detalle Facial:" class="char-editor-field-label" />'),
    ('<ui:Label text="ATUENDO Y VESTIMENTA" class="char-editor-section-header" />',
     '<ui:Label name="char-editor-sec-outfit" text="ATUENDO Y VESTIMENTA" class="char-editor-section-header" />'),
    ('<ui:Label text="Ropa / Uniforme:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-outfit" text="Ropa / Uniforme:" class="char-editor-field-label" />'),
    ('<ui:Label text="Color Principal:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-cloth1" text="Color Principal:" class="char-editor-field-label" />'),
    ('<ui:Label text="Color Secundario:" class="char-editor-field-label" />',
     '<ui:Label name="char-editor-lbl-cloth2" text="Color Secundario:" class="char-editor-field-label" />')
]

for old, new in replacements:
    if old in text:
        text = text.replace(old, new, 1)
        print(f"Replaced {old[:30]}...")
    else:
        print(f"NOT FOUND: {old[:30]}")

with open('Assets/UI/Phase1.uxml', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated Phase1.uxml with element names")
