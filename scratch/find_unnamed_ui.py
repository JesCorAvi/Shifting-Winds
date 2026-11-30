import re

with open('Assets/UI/Phase1.uxml', 'r', encoding='utf-8') as f:
    text = f.read()

# Find all Labels and Buttons
elements = re.findall(r'<ui:(Label|Button)[^>]+>', text)
print(f"Total Labels & Buttons in Phase1.uxml: {len(elements)}")

unnamed = []
for tag in re.finditer(r'<ui:(Label|Button)([^>]+)>', text):
    tag_type = tag.group(1)
    attrs = tag.group(2)
    name_match = re.search(r'name="([^"]+)"', attrs)
    text_match = re.search(r'text="([^"]*)"', attrs)
    
    elem_name = name_match.group(1) if name_match else None
    elem_text = text_match.group(1) if text_match else ""
    
    if not elem_name:
        unnamed.append((tag_type, elem_text, tag.group(0)[:80]))

print(f"Unnamed elements: {len(unnamed)}")
for u in unnamed:
    clean = f"{u[0]} (text='{u[1]}') -> {u[2]}".encode('ascii', errors='replace').decode('ascii')
    print(clean)
