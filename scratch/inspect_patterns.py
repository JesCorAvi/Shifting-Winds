with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
matches = re.findall(r'(p\d)\.patternName\s*=\s*"([^"]+)";(.*?)return patterns;', text, re.DOTALL)
print(f'Patterns found: {len(matches)}')
for pid, name, body in re.findall(r'(p\d)\.patternName\s*=\s*"([^"]+)";(.*?)(?=(?:p\d\.patternName|return patterns;))', text, re.DOTALL):
    print(f'=== {pid}: {name} ===')
    conns = re.findall(r'new WindConnection\((\d+),\s*(\d+)', body)
    for c in conns:
        u, v = int(c[0]), int(c[1])
        # Check if u, v in [16,17,18] or [10,11,12] or [1,2,3] or [4,5,6]
        if (u in [16,17,18] and v in [16,17,18]) or (u in [10,11,12] and v in [10,11,12]):
            print(f'   flank: {u} -> {v}')
