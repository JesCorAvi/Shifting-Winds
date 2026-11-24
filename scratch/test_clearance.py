scaleX = 0.88
scaleY = 0.72
W = 820.0
H = 500.0
canvas_center = (W * 0.5, H * 0.5)

with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re
nodes_raw = re.findall(r'nodes\.Add\(Node\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*new Vector2\(([^,]+)f?,\s*([^)]+)f?\)', text)
positions = {}
for i, n in enumerate(nodes_raw):
    raw_x = float(n[3].replace('f','').strip())
    raw_y = float(n[4].replace('f','').strip())
    positions[i] = (W * 0.5 + raw_x * scaleX, H * 0.5 - raw_y * scaleY)

bypass_cases = [
    (18, 16, 17),
    (16, 18, 17),
    (4, 6, 5),
    (12, 10, 11),
    (2, 16, 3)
]

for u, v, c in bypass_cases:
    pu = positions[u]
    pv = positions[v]
    pc = positions[c]
    dx, dy = pv[0] - pu[0], pv[1] - pu[1]
    mag = (dx**2 + dy**2)**0.5
    mid_x, mid_y = (pu[0] + pv[0])*0.5, (pu[1] + pv[1])*0.5
    nx, ny = -dy / mag, dx / mag
    vx, vy = mid_x - canvas_center[0], mid_y - canvas_center[1]
    if nx * vx + ny * vy < 0:
        nx, ny = -nx, -ny
    
    arc_height = 56.0
    wx = mid_x + nx * arc_height
    wy = mid_y + ny * arc_height
    dist_to_c = ((wx - pc[0])**2 + (wy - pc[1])**2)**0.5
    clearance = dist_to_c - 24.0 # node radius
    print(f'Route {u}->{v} around node {c}: Waypoint=({wx:.1f}, {wy:.1f}), Clearance={clearance:.1f}px, Margin to canvas={min(wx, W-wx, wy, H-wy):.1f}px')
