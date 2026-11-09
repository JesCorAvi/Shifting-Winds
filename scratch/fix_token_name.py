with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    text = f.read()

old_tok = """.token-name {
    font-size: 10px;
    color: var(--text);
    -unity-font-style: bold;
    background-color: rgba(0, 0, 0, 0.5);
    padding-left: 4px;
    padding-right: 4px;
    padding-top: 1px;
    padding-bottom: 1px;
    border-radius: 3px;
    margin-top: 2px;
}"""

new_tok = """.token-name {
    font-size: 11px;
    color: #ffffff;
    -unity-font-style: bold;
    background-color: rgba(10, 15, 22, 0.92);
    border-width: 1px;
    border-color: rgba(255, 180, 50, 0.45);
    padding-left: 6px;
    padding-right: 6px;
    padding-top: 2px;
    padding-bottom: 2px;
    border-radius: 4px;
    margin-top: 2px;
    white-space: nowrap;
}"""

text = text.replace(old_tok, new_tok, 1)

with open('Assets/UI/Phase1.uss', 'w', encoding='utf-8') as f:
    f.write(text)

print("Updated .token-name in Phase1.uss")
