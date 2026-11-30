with open('Assets/Scripts/Localization/Localization.cs', 'r', encoding='utf-8') as f:
    text = f.read()

# Fix subtitle duplicate if any
text = text.replace(
    'E("custom.prompt.subtitle", "{0} has joined the crew. Would you like to customize their appearance, name, and style?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y su nombre y apariencia?")',
    'E("custom.prompt.subtitle", "{0} has joined the crew. Would you like to customize their appearance, name, and style?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia?")'
)
text = text.replace(
    'E("custom.prompt.subtitle", "{0} has joined the crew. Would you like to customize their appearance, name, and style?", "?{0} se ha unido a la nave! ?Deseas personalizar su nombre y su nombre y apariencia?")',
    'E("custom.prompt.subtitle", "{0} has joined the crew. Would you like to customize their appearance, name, and style?", "¡{0} se ha unido a la nave! ¿Deseas personalizar su nombre y apariencia?")'
)

# Add token_hint if not present
if '"custom.editor.token_hint"' not in text:
    target = 'E("custom.editor.title",'
    replacement = 'E("custom.editor.token_hint", "In-Ship Appearance", "Aspecto en Nave"),\n                ' + target
    text = text.replace(target, replacement, 1)

with open('Assets/Scripts/Localization/Localization.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated Localization.cs")
