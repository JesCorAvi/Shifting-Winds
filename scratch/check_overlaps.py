with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
nodes_raw = re.findall(r'nodes\.Add\(Node\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*new Vector2\(([^,]+)f?,\s*([^)]+)f?\)', text)
positions = {}
for i, n in enumerate(nodes_raw):
    positions[i] = (float(n[3].replace('f','').strip()), float(n[4].replace('f','').strip()))

for pid, name, body in re.findall(r'(p\d)\.patternName\s*=\s*"([^"]+)";(.*?)(?=(?:p\d\.patternName|return patterns;))', text, re.DOTALL):
    print(f'=== {pid}: {name} ===')
    conns = [(int(c[0]), int(c[1])) for c in re.findall(r'new WindConnection\((\d+),\s*(\d+)', body)]
    
    for i, (u1, v1) in enumerate(conns):
        for j, (u2, v2) in enumerate(conns):
            if i < j:
                if (u1 == v2 and v1 == u2):
                    print(f'  REVERSE PAIR: ({u1}->{v1}) and ({u2}->{v2})')
                p_u1, p_v1 = positions[u1], positions[v1]
                p_u2, p_v2 = positions[u2], positions[v2]
                
                dx1, dy1 = p_v1[0] - p_u1[0], p_v1[1] - p_u1[1]
                mag1 = (dx1**2 + dy1**2)**0.5
                if mag1 > 0:
                    def dist_to_line(px, py, x1, y1, dx, dy, mag):
                        return abs((px - x1)*dy - (py - y1)*dx) / mag
                    
                    d_u2 = dist_to_line(p_u2[0], p_u2[1], p_u1[0], p_u1[1], dx1, dy1, mag1)
                    d_v2 = dist_to_line(p_v2[0], p_v2[1], p_u1[0], p_u1[1], dx1, dy1, mag1)
                    
                    if d_u2 < 20 and d_v2 < 20 and not (u1 == u2 and v1 == v2):
                        print(f'  COLLINEAR OVERLAP: ({u1}->{v1}) and ({u2}->{v2})')
