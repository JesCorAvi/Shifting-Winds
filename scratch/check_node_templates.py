with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
nodes = re.findall(r'Node\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*new Vector2\([^)]+\),\s*Get\("([^"]+)"\)\)', text)
print(f"Total nodes in MapLibrary: {len(nodes)}")
for nid, name, desc, b_id in nodes:
    print(f"[{b_id}] {nid}: {name}")
