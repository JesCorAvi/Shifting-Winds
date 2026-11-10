import math
import numpy as np
from PIL import Image, ImageDraw

def generate_matched_exterior():
    base = Image.open('Assets/Sprites/FlyingShip.png')
    w, h = base.size # 2200 x 1100
    base_arr = np.array(base)

    cover = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(cover)

    # Slot bounding boxes in texture space:
    # Slot 0: [294..660, 496..684]
    # Slot 1: [682..1048, 496..684]
    # Slot 2: [1071..1437, 496..684]
    # Slot 3: [1460..1826, 496..684]
    # Slot 4: [294..660, 698..886]
    # Slot 5: [682..1048, 698..886]
    # Slot 6: [1071..1437, 698..886]
    # Slot 7: [1460..1826, 698..886]

    col_boxes = [
        (294, 660),   # Col 0 (Helm / Workshop)
        (682, 1048),  # Col 1 (Bunks / Slot 5)
        (1071, 1437), # Col 2 (Kitchen / Slot 6)
        (1460, 1826)  # Col 3 (Slot 3 / Slot 7)
    ]

    row_boxes = [
        (496, 684),   # Row 0 (Upper deck rooms)
        (698, 886)    # Row 1 (Lower deck rooms)
    ]

    # Full cutaway area with frames
    hull_x0 = 280
    hull_x1 = 1840
    hull_y0 = 486
    hull_y1 = 896

    # 1. Base background wood (matching the exact stylized palette of FlyingShip.png)
    # Warm rich teak/mahogany #684226 to #52321c
    for y in range(hull_y0, hull_y1 + 1):
        t = (y - hull_y0) / float(hull_y1 - hull_y0)
        # Gradient matching ship hull
        r = int(108 - t * 34) # 108 down to 74
        g = int(72 - t * 24)  # 72 down to 48
        b = int(44 - t * 15)  # 44 down to 29
        draw.line([(hull_x0, y), (hull_x1, y)], fill=(r, g, b, 255))

    # Horizontal plank seams (every ~32px)
    plank_step = 32
    for py in range(hull_y0 + plank_step, hull_y1, plank_step):
        draw.line([(hull_x0, py - 1), (hull_x1, py - 1)], fill=(40, 24, 14, 255))
        draw.line([(hull_x0, py), (hull_x1, py)], fill=(135, 92, 56, 110))

    # 2. Structural Bulkheads / Dividers (matching the gaps between the 8 rooms!)
    # Top frame under walking deck
    draw.rectangle([hull_x0, hull_y0, hull_x1, hull_y0 + 10], fill=(62, 38, 22, 255))
    draw.line([(hull_x0, hull_y0), (hull_x1, hull_y0)], fill=(155, 110, 68, 255))
    draw.line([(hull_x0, hull_y0 + 10), (hull_x1, hull_y0 + 10)], fill=(32, 18, 10, 255))

    # Bottom frame above keel
    draw.rectangle([hull_x0, hull_y1 - 10, hull_x1, hull_y1], fill=(52, 32, 18, 255))
    draw.line([(hull_x0, hull_y1 - 10), (hull_x1, hull_y1 - 10)], fill=(140, 95, 55, 255))
    draw.line([(hull_x0, hull_y1), (hull_x1, hull_y1)], fill=(30, 16, 8, 255))

    # Middle horizontal deck beam (between Row 0 and Row 1: y = 684..698)
    draw.rectangle([hull_x0, 684, hull_x1, 698], fill=(60, 36, 20, 255))
    draw.line([(hull_x0, 684), (hull_x1, 684)], fill=(160, 112, 70, 255)) # Top bevel
    draw.line([(hull_x0, 698), (hull_x1, 698)], fill=(30, 16, 8, 255))   # Bottom shadow

    # Small brass bolts along middle deck beam
    for bx in range(hull_x0 + 30, hull_x1, 70):
        draw.ellipse([bx - 3, 689, bx + 3, 695], fill=(210, 165, 65, 255))
        draw.ellipse([bx - 1, 691, bx + 1, 693], fill=(255, 235, 140, 255))

    # Vertical structural ribs (in the gaps between room columns)
    vertical_dividers = [
        (280, 294),   # Left stern frame
        (660, 682),   # Between Col 0 (Helm) and Col 1 (Bunks)
        (1048, 1071), # Between Col 1 (Bunks) and Col 2 (Kitchen)
        (1437, 1460), # Between Col 2 (Kitchen) and Col 3
        (1826, 1840)  # Right prow frame
    ]

    for vx0, vx1 in vertical_dividers:
        # Shadow on left
        draw.rectangle([vx0 - 2, hull_y0, vx0, hull_y1], fill=(25, 14, 8, 150))
        # Rib body
        draw.rectangle([vx0, hull_y0, vx1, hull_y1], fill=(55, 34, 18, 255))
        # Highlight on right
        draw.line([(vx1, hull_y0), (vx1, hull_y1)], fill=(145, 98, 58, 200))

        # Brass reinforcement brackets at beam intersections
        for by in [hull_y0 + 5, 691, hull_y1 - 5]:
            draw.rectangle([vx0 - 2, by - 8, vx1 + 2, by + 8], fill=(195, 150, 55, 255))
            draw.ellipse([ (vx0+vx1)//2 - 3, by - 3, (vx0+vx1)//2 + 3, by + 3], fill=(255, 235, 140, 255))
            draw.ellipse([ (vx0+vx1)//2 - 1, by - 1, (vx0+vx1)//2 + 1, by + 1], fill=(100, 65, 20, 255))

    # Helper: draw clean stylized maritime porthole
    def draw_stylized_porthole(cx, cy, r_outer=34, r_inner=24):
        # Drop shadow
        draw.ellipse([cx - r_outer - 2, cy - r_outer + 2, cx + r_outer + 2, cy + r_outer + 6], fill=(25, 15, 8, 160))
        # Brass outer rim
        draw.ellipse([cx - r_outer, cy - r_outer, cx + r_outer, cy + r_outer], fill=(205, 160, 55, 255))
        # Inner dark bezel
        draw.ellipse([cx - r_inner - 2, cy - r_inner - 2, cx + r_inner + 2, cy + r_inner + 2], fill=(45, 28, 15, 255))
        # Glass circle (stylized azure sky reflection matching the game)
        draw.ellipse([cx - r_inner, cy - r_inner, cx + r_inner, cy + r_inner], fill=(65, 135, 195, 255))

        # Sky reflection gradient
        r_g = r_inner
        for y in range(cy - r_g, cy + r_g + 1):
            dy = y - cy
            dx = int(math.sqrt(max(0, r_g*r_g - dy*dy)))
            t_g = (y - (cy - r_g)) / (2 * r_g)
            gr = int(50 + t_g * 45)
            gg = int(120 + t_g * 60)
            gb = int(185 + t_g * 50)
            draw.line([(cx - dx, y), (cx + dx, y)], fill=(gr, gg, gb, 255))

        # Clean diagonal glass glare polygon (stylized 2D glint)
        glint_w = r_g * 0.45
        glint_pts = [
            (cx - r_g * 0.7, cy - r_g * 0.2),
            (cx - r_g * 0.2, cy - r_g * 0.7),
            (cx - r_g * 0.2 + glint_w, cy - r_g * 0.7 + glint_w),
            (cx - r_g * 0.7 + glint_w, cy - r_g * 0.2 + glint_w)
        ]
        draw.polygon(glint_pts, fill=(255, 255, 255, 210))

        # Rivets on brass rim
        for deg in [0, 45, 90, 135, 180, 225, 270, 315]:
            rad = math.radians(deg)
            rr = (r_outer + r_inner + 2) * 0.5
            rx = int(cx + math.cos(rad) * rr)
            ry = int(cy + math.sin(rad) * rr)
            draw.ellipse([rx - 2, ry - 2, rx + 2, ry + 2], fill=(255, 235, 140, 255))
            draw.ellipse([rx - 1, ry - 1, rx + 1, ry + 1], fill=(120, 80, 25, 255))

    # Helper: draw wide observation pilot bridge window (for Helm)
    def draw_helm_bridge_window(cx, cy, w_box=240, h_box=116):
        # Drop shadow
        draw.rounded_rectangle([cx - w_box//2 - 3, cy - h_box//2 + 3, cx + w_box//2 + 3, cy + h_box//2 + 9], radius=12, fill=(25, 15, 8, 160))
        # Brass outer frame
        draw.rounded_rectangle([cx - w_box//2, cy - h_box//2, cx + w_box//2, cy + h_box//2], radius=10, fill=(205, 160, 55, 255))
        # Inner dark frame
        draw.rounded_rectangle([cx - w_box//2 + 5, cy - h_box//2 + 5, cx + w_box//2 - 5, cy + h_box//2 - 5], radius=8, fill=(45, 28, 15, 255))

        # 3 Panes: Forward observation cockpit
        pane_w = (w_box - 34) // 3
        for pi in range(3):
            px0 = cx - w_box//2 + 10 + pi * (pane_w + 7)
            px1 = px0 + pane_w
            py0 = cy - h_box//2 + 10
            py1 = cy + h_box//2 - 10
            # Azure glass
            for y in range(py0, py1):
                t_g = (y - py0) / (py1 - py0)
                gr = int(50 + t_g * 45)
                gg = int(120 + t_g * 60)
                gb = int(185 + t_g * 50)
                draw.line([(px0, y), (px1, y)], fill=(gr, gg, gb, 255))
            # Diagonal glint
            draw.polygon([(px0 + 5, py1 - 10), (px0 + 20, py1 - 10), (px1 - 10, py0 + 10), (px1 - 25, py0 + 10)], fill=(255, 255, 255, 180))
            # Pane frame outline
            draw.rectangle([px0, py0, px1, py1], outline=(170, 130, 45, 255), width=2)

    # Helper: draw double cargo loading hatch (for lower deck)
    def draw_cargo_hatch(cx, cy, w_hatch=140, h_hatch=120):
        # Dark frame
        draw.rectangle([cx - w_hatch//2 - 3, cy - h_hatch//2 - 3, cx + w_hatch//2 + 3, cy + h_hatch//2 + 3], fill=(30, 18, 10, 255))
        draw.rectangle([cx - w_hatch//2, cy - h_hatch//2, cx + w_hatch//2, cy + h_hatch//2], fill=(75, 45, 24, 255))
        # Center seam
        draw.line([(cx, cy - h_hatch//2), (cx, cy + h_hatch//2)], fill=(30, 16, 8, 255), width=2)
        # Iron hinges
        for hy in [cy - h_hatch//2 + 20, cy + h_hatch//2 - 20]:
            draw.rectangle([cx - w_hatch//2 + 4, hy - 4, cx - 8, hy + 4], fill=(55, 60, 68, 255))
            draw.rectangle([cx + 8, hy - 4, cx + w_hatch//2 - 4, hy + 4], fill=(55, 60, 68, 255))
            draw.ellipse([cx - w_hatch//2 + 8, hy - 2, cx - w_hatch//2 + 12, hy + 2], fill=(160, 170, 180, 255))
            draw.ellipse([cx + w_hatch//2 - 12, hy - 2, cx + w_hatch//2 - 8, hy + 2], fill=(160, 170, 180, 255))
        # Brass ring handles
        draw.ellipse([cx - 16, cy - 8, cx - 4, cy + 8], outline=(210, 165, 60, 255), width=2)
        draw.ellipse([cx + 4, cy - 8, cx + 16, cy + 8], outline=(210, 165, 60, 255), width=2)

    # 3. Draw architectural elements corresponding to the 8 rooms!

    # === ROW 0 (Upper Deck Rooms, Center Y = 590) ===
    # Slot 0 (Helm / Timón, Col 0, Center X = 477):
    # Pilot observation bridge cockpit window!
    draw_helm_bridge_window(477, 590, 230, 115)

    # Slot 1 (Bunks / Camastros, Col 1, Center X = 865):
    # Two cabin portholes
    draw_stylized_porthole(805, 590, 33, 23)
    draw_stylized_porthole(925, 590, 33, 23)

    # Slot 2 (Kitchen / Cocina, Col 2, Center X = 1254):
    # Two galley portholes with ventilation plate
    draw_stylized_porthole(1195, 590, 33, 23)
    draw_stylized_porthole(1315, 590, 33, 23)
    # Brass galley vent grille
    draw.rounded_rectangle([1239, 574, 1269, 606], radius=4, fill=(40, 25, 14, 255))
    draw.rounded_rectangle([1241, 576, 1267, 604], radius=3, fill=(195, 150, 55, 255))
    for vy in range(580, 602, 4):
        draw.line([(1244, vy), (1264, vy)], fill=(40, 25, 14, 255), width=2)

    # Slot 3 (Empty Slot 3 / Forward Upper Cabin, Col 3, Center X = 1643):
    # Two forward observation portholes
    draw_stylized_porthole(1585, 590, 33, 23)
    draw_stylized_porthole(1705, 590, 33, 23)

    # === ROW 1 (Lower Deck Rooms, Center Y = 792) ===
    # Slot 4 (Workshop / Taller, Col 0, Center X = 477):
    # Industrial workshop bay with two reinforced ports
    draw_stylized_porthole(415, 792, 31, 21)
    draw_stylized_porthole(539, 792, 31, 21)
    # Industrial riveted plate between them
    draw.rectangle([460, 776, 494, 808], fill=(65, 42, 22, 255), outline=(180, 135, 50, 255), width=2)
    draw.ellipse([464, 780, 468, 784], fill=(225, 180, 75, 255))
    draw.ellipse([486, 780, 490, 784], fill=(225, 180, 75, 255))
    draw.ellipse([464, 800, 468, 804], fill=(225, 180, 75, 255))
    draw.ellipse([486, 800, 490, 804], fill=(225, 180, 75, 255))

    # Slot 5 (Empty Slot 5, Col 1, Center X = 865):
    # Lower hull portholes
    draw_stylized_porthole(805, 792, 31, 21)
    draw_stylized_porthole(925, 792, 31, 21)

    # Slot 6 (Empty Slot 6, Col 2, Center X = 1254):
    # Center cargo loading hatch!
    draw_cargo_hatch(1254, 792, 140, 116)

    # Slot 7 (Empty Slot 7 / Forward Lower Hold, Col 3, Center X = 1643):
    # Forward lower portholes
    draw_stylized_porthole(1585, 792, 31, 21)
    draw_stylized_porthole(1705, 792, 31, 21)

    # 4. Strict Silhouette Clipping!
    # Convert cover to numpy and mask against base_arr alpha!
    cover_arr = np.array(cover)

    # Anywhere in base where alpha is 0, cover alpha MUST be 0
    # Also, we only want the cover in the hull region (y >= 475)
    outside_mask = (base_arr[:, :, 3] == 0) | (np.arange(h)[:, None] < 475)
    cover_arr[outside_mask, 3] = 0

    # Also trim strictly to hull_x0..hull_x1 horizontally:
    cover_arr[:, :hull_x0, 3] = 0
    cover_arr[:, hull_x1:, 3] = 0

    clean_cover = Image.fromarray(cover_arr, mode='RGBA')
    out_path = 'Assets/Sprites/ShipExteriorCover.png'
    clean_cover.save(out_path)
    print(f'Successfully updated {out_path} with matched 8-room exterior architecture!')

    # Composite for visual verification
    merged = Image.alpha_composite(base, clean_cover)
    thumb = merged.resize((600, 300), Image.Resampling.LANCZOS)
    thumb.save('scratch/matched_exterior_thumb.png')
    print('Saved scratch/matched_exterior_thumb.png')

if __name__ == '__main__':
    generate_matched_exterior()
