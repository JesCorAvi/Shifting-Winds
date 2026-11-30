with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
nodes_raw = re.findall(r'nodes\.Add\(Node\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*new Vector2\(([^,]+)f?,\s*([^)]+)f?\)', text)
scaleX = 0.88
scaleY = 0.72
W = 820.0
H = 500.0
positions = {}
for i, n in enumerate(nodes_raw):
    raw_x = float(n[3].replace('f','').strip())
    raw_y = float(n[4].replace('f','').strip())
    positions[i] = (W * 0.5 + raw_x * scaleX, H * 0.5 - raw_y * scaleY)

for pid, name, body in re.findall(r'(p\d)\.patternName\s*=\s*"([^"]+)";(.*?)(?=(?:p\d\.patternName|return patterns;))', text, re.DOTALL):
    print(f'=== {pid}: {name} ===')
    conns = [(int(c[0]), int(c[1])) for c in re.findall(r'new WindConnection\((\d+),\s*(\d+)', body)]
    
    # 1. Reverse pairs
    pairs = set(conns)
    for (u, v) in conns:
        if (v, u) in pairs and u < v:
            print(f'  [Bidirectional pair]: {u} <-> {v}')
            
    # 2. Intermediate node collisions
    for (u, v) in conns:
        pu, pv = positions[u], positions[v]
        dx, dy = pv[0] - pu[0], pv[1] - pu[1]
        mag = (dx**2 + dy**2)**0.5
        if mag < 1: continue
        
        for k in range(len(positions)):
            if k == u or k == v: continue
            pk = positions[k]
            # Projection t onto segment
            t = ((pk[0] - pu[0])*dx + (pk[1] - pu[1])*dy) / (mag**2)
            if 0.15 < t < 0.85:
                # Perpendicular distance
                dist = abs((pk[0] - pu[0])*dy - (pk[1] - pu[1])*dx) / mag
                if dist < 28.0:
                    print(f'  [Bypass route cuts through node {k}]: route {u} -> {v} (dist to node {k} = {dist:.1f}px, t={t:.2f})')
