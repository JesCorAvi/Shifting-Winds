with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
nodes_raw = re.findall(r'nodes\.Add\(Node\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*new Vector2\(([^,]+)f?,\s*([^)]+)f?\)', text)
scaleX = 0.88
scaleY = 0.72
W = 820.0
H = 500.0
canvas_center = (W * 0.5, H * 0.5)
positions = {}
for i, n in enumerate(nodes_raw):
    raw_x = float(n[3].replace('f','').strip())
    raw_y = float(n[4].replace('f','').strip())
    positions[i] = (W * 0.5 + raw_x * scaleX, H * 0.5 - raw_y * scaleY)

for pid, name, body in re.findall(r'(p\d)\.patternName\s*=\s*"([^"]+)";(.*?)(?=(?:p\d\.patternName|return patterns;))', text, re.DOTALL):
    print(f'=== {pid}: {name} ===')
    conns = [(int(c[0]), int(c[1])) for c in re.findall(r'new WindConnection\((\d+),\s*(\d+)', body)]
    
    # Check each connection
    for (u, v) in conns:
        pu, pv = positions[u], positions[v]
        dx, dy = pv[0] - pu[0], pv[1] - pu[1]
        mag = (dx**2 + dy**2)**0.5
        
        # Check if bidirectional
        is_bidir = (v, u) in conns
        
        # Check if bypass around an intermediate node
        bypass_node = None
        for k in range(len(positions)):
            if k == u or k == v: continue
            pk = positions[k]
            t = ((pk[0] - pu[0])*dx + (pk[1] - pu[1])*dy) / (mag**2)
            if 0.15 < t < 0.85:
                dist = abs((pk[0] - pu[0])*dy - (pk[1] - pu[1])*dx) / mag
                if dist < 32.0:
                    bypass_node = k
                    break
        
        if bypass_node is not None:
            # Calculate outward waypoint
            mid_x, mid_y = (pu[0] + pv[0])*0.5, (pu[1] + pv[1])*0.5
            # Normal
            nx, ny = -dy / mag, dx / mag
            # Outward check
            vx, vy = mid_x - canvas_center[0], mid_y - canvas_center[1]
            if nx * vx + ny * vy < 0:
                nx, ny = -nx, -ny
            arc_height = 48.0
            wx = mid_x + nx * arc_height
            wy = mid_y + ny * arc_height
            # Check distance of waypoint to bypass node
            dist_w = ((wx - positions[bypass_node][0])**2 + (wy - positions[bypass_node][1])**2)**0.5
            print(f'  ROUTE {u} -> {v} curves around node {bypass_node}: waypoint ({wx:.1f}, {wy:.1f}), dist to node {bypass_node} = {dist_w:.1f}px')
        elif is_bidir:
            print(f'  ROUTE {u} -> {v} is bidirectional with {v} -> {u}: offset applied +8px')
