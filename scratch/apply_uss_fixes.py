with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Update .char-editor-text-input
old_input_css = """.char-editor-text-input {
    flex-grow: 1;
    height: 32px;
    background-color: var(--panel-alt);
    border-width: 1px;
    border-color: var(--border);
    border-radius: 6px;
    color: var(--text);
    padding-left: 8px;
}"""

new_input_css = """.char-editor-text-input {
    flex-grow: 1;
    height: 36px;
    background-color: transparent;
    border-width: 0;
    margin-bottom: 4px;
}

.char-editor-text-input .unity-text-field__input {
    background-color: #0b1119;
    color: #ffffff;
    border-width: 1px;
    border-color: #ffb432;
    border-radius: 6px;
    padding-left: 10px;
    padding-right: 10px;
    padding-top: 4px;
    padding-bottom: 4px;
    font-size: 15px;
    -unity-font-style: bold;
    selection-color: #ffb432;
}

.char-editor-text-input .unity-text-element {
    color: #ffffff;
    -unity-font-style: bold;
}

.char-editor-text-input:focus .unity-text-field__input {
    border-color: #ffffff;
    border-width: 2px;
    background-color: #121c29;
}"""

if old_input_css in text:
    text = text.replace(old_input_css, new_input_css, 1)
    print("Replaced .char-editor-text-input css")

# 2. Update .char-editor-token
old_token_box = """.char-editor-token {
    width: 36px;
    height: 48px;
    margin-right: 12px;
    -unity-background-scale-mode: scale-to-fit;
}"""

new_token_box = """.char-editor-token {
    width: 48px;
    height: 72px;
    margin-right: 12px;
    -unity-background-scale-mode: scale-to-fit;
}"""

if old_token_box in text:
    text = text.replace(old_token_box, new_token_box, 1)
    print("Replaced .char-editor-token css")

# 3. Update .token-character
old_token_char = """.token-character {
    width: 64px;
    height: 92px;
    border-width: 0;
    border-color: transparent;
    border-radius: 4px;
}"""

new_token_char = """.token-character {
    width: 64px;
    height: 96px;
    border-width: 0;
    border-color: transparent;
    border-radius: 4px;
    -unity-background-scale-mode: scale-to-fit;
}"""

if old_token_char in text:
    text = text.replace(old_token_char, new_token_char, 1)
    print("Replaced .token-character css")

# 4. Update .crew-token height
old_crew_token = """.crew-token {
    position: absolute;
    width: 64px;
    height: 112px;
    padding: 0;
    background-color: rgba(0, 0, 0, 0.001);
    border-width: 0;
    align-items: center;
    overflow: visible;
}"""

new_crew_token = """.crew-token {
    position: absolute;
    width: 64px;
    height: 120px;
    padding: 0;
    background-color: rgba(0, 0, 0, 0.001);
    border-width: 0;
    align-items: center;
    overflow: visible;
}"""

if old_crew_token in text:
    text = text.replace(old_crew_token, new_crew_token, 1)
    print("Replaced .crew-token css")

# 5. Update .token-name
old_token_name = """.token-name {
    font-size: 10px;
    color: var(--text);
    -unity-font-style: bold;
    background-color: rgba(0, 0, 0, 0.5);
    padding-left: 4px;
    padding-right: 4px;
    padding-top: 1px;
    padding-bottom: 1px;
    border-radius: 4px;
    margin-top: 2px;
}"""

new_token_name = """.token-name {
    font-size: 11px;
    color: #ffffff;
    -unity-font-style: bold;
    background-color: rgba(10, 15, 22, 0.9);
    border-width: 1px;
    border-color: rgba(255, 180, 50, 0.4);
    padding-left: 6px;
    padding-right: 6px;
    padding-top: 2px;
    padding-bottom: 2px;
    border-radius: 4px;
    margin-top: 2px;
    white-space: nowrap;
}"""

if old_token_name in text:
    text = text.replace(old_token_name, new_token_name, 1)
    print("Replaced .token-name css")

with open('Assets/UI/Phase1.uss', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated Phase1.uss")
