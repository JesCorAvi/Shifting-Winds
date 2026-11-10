import math
import random
from PIL import Image, ImageDraw, ImageFilter

def create_exterior_hull_cover():
    base = Image.open('Assets/Sprites/FlyingShip.png')
    w, h = base.size # 2200 x 1100

    cover = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(cover)

    x0, x1 = 188, 1920
    y0, y1 = 482, 898

    # 1. Base planks (horizontal planking)
    num_planks = 12
    plank_h = (y1 - y0) / num_planks

    # Wood colors from top to bottom (warm maritime teak & mahogany with lower copper belt)
    wood_colors = [
        (138, 86, 48),  # 0: Sunlit upper deck plank
        (128, 78, 42),  # 1
        (120, 72, 38),  # 2: Porthole row 1
        (114, 67, 34),  # 3
        (108, 62, 30),  # 4
        (102, 57, 27),  # 5: Porthole row 2
        (96, 52, 24),   # 6
        (90, 48, 22),   # 7
        (85, 44, 20),   # 8: Transition to copper
        (165, 92, 48),  # 9: Burnished copper plating
        (150, 80, 40),  # 10: Copper plating
        (130, 68, 32),  # 11: Lower copper keel trim
    ]

    # Pre-render planks with woodgrain and seams
    random.seed(42)
    for i in range(num_planks):
        py0 = int(y0 + i * plank_h)
        py1 = int(y0 + (i + 1) * plank_h) if i < num_planks - 1 else y1
        c = wood_colors[i]

        # Draw main plank body
        for y in range(py0, py1):
            t = (y - py0) / max(1, (py1 - py0))
            # Subtle vertical gradient per plank (bevel effect)
            r = int(c[0] * (1.08 - t * 0.16))
            g = int(c[1] * (1.08 - t * 0.16))
            b = int(c[2] * (1.08 - t * 0.16))
            draw.line([(x0, y), (x1, y)], fill=(r, g, b, 255))

        # Plank seam at bottom of plank
        if i < num_planks - 1:
            draw.line([(x0, py1 - 1), (x1, py1 - 1)], fill=(42, 22, 12, 255))
            draw.line([(x0, py1), (x1, py1)], fill=(160, 105, 60, 120))

    # Copper plating rivets on lower planks (rows 9, 10, 11)
    for row in range(9, 12):
        ry = int(y0 + (row + 0.5) * plank_h)
        # Vertical plate seams every 130px
        for px in range(x0 + 65, x1, 130):
            draw.line([(px, int(y0 + 9 * plank_h)), (px, y1)], fill=(50, 25, 12, 220))
            draw.line([(px + 1, int(y0 + 9 * plank_h)), (px + 1, y1)], fill=(190, 120, 70, 100))
            # Rivets along the vertical seam
            for rvy in range(int(y0 + 9 * plank_h) + 10, y1 - 5, 20):
                draw.ellipse([px - 4, rvy - 4, px - 1, rvy - 1], fill=(215, 165, 65, 255))
                draw.ellipse([px - 3, rvy - 3, px - 2, rvy - 2], fill=(255, 225, 120, 255))
                draw.ellipse([px + 2, rvy - 4, px + 5, rvy - 1], fill=(215, 165, 65, 255))
                draw.ellipse([px + 3, rvy - 3, px + 4, rvy - 2], fill=(255, 225, 120, 255))

    # 2. Upper Gilded Deck Molding (y = y0..y0+18)
    # Elegant carved brass & gold bulwark rail
    for y in range(y0, y0 + 16):
        t = (y - y0) / 16.0
        # Brass gradient
        gr = int(210 * (1.1 - t * 0.3))
        gg = int(165 * (1.1 - t * 0.3))
        gb = int(55 * (1.1 - t * 0.3))
        draw.line([(x0, y), (x1, y)], fill=(gr, gg, gb, 255))
    draw.line([(x0, y0), (x1, y0)], fill=(255, 240, 160, 255)) # Top highlight
    draw.line([(x0, y0 + 15), (x1, y0 + 15)], fill=(60, 40, 15, 255)) # Shadow under rail

    # Studded brass rosettes along the upper rail
    for rx in range(x0 + 40, x1 - 20, 60):
        draw.ellipse([rx - 4, y0 + 4, rx + 4, y0 + 12], fill=(255, 225, 110, 255))
        draw.ellipse([rx - 2, y0 + 6, rx + 2, y0 + 10], fill=(255, 255, 200, 255))
        draw.ellipse([rx - 5, y0 + 5, rx - 4, y0 + 11], fill=(120, 80, 20, 200))

    # 3. Vertical Oak Reinforcing Ribs (cuadernas)
    rib_x_coords = [350, 520, 690, 860, 1030, 1200, 1370, 1540, 1710]
    for rx in rib_x_coords:
        rw = 18
        # Shadow on left
        draw.rectangle([rx - rw//2 - 4, y0 + 16, rx - rw//2, y1], fill=(30, 15, 8, 140))
        # Rib body
        for x in range(rx - rw//2, rx + rw//2):
            tx = (x - (rx - rw//2)) / rw
            c_rib = int(80 + tx * 35)
            draw.line([(x, y0 + 16), (x, y1)], fill=(c_rib, int(c_rib * 0.58), int(c_rib * 0.32), 255))
        # Highlight on right
        draw.line([(rx + rw//2, y0 + 16), (rx + rw//2, y1)], fill=(155, 100, 55, 180))

        # Top brass bracket
        by0, by1 = y0 + 16, y0 + 38
        draw.rectangle([rx - rw//2 - 2, by0, rx + rw//2 + 2, by1], fill=(190, 145, 50, 255))
        draw.rectangle([rx - rw//2, by0 + 2, rx + rw//2, by1 - 2], fill=(225, 180, 75, 255))
        draw.ellipse([rx - 4, by0 + 7, rx + 4, by0 + 15], fill=(255, 240, 160, 255))
        draw.ellipse([rx - 2, by0 + 9, rx + 2, by0 + 13], fill=(120, 80, 20, 255))

        # Mid brass bracket (at copper line y0 + 9*plank_h)
        my0 = int(y0 + 9 * plank_h) - 10
        my1 = my0 + 20
        draw.rectangle([rx - rw//2 - 2, my0, rx + rw//2 + 2, my1], fill=(190, 145, 50, 255))
        draw.ellipse([rx - 3, my0 + 6, rx + 3, my0 + 12], fill=(255, 230, 140, 255))

    # 4. Captain's Aft Gallery Windows (Popa, x = 230..320, y = 540..660)
    # Warm amber glowing glass panes with arched wooden frame
    gw_x, gw_y = 275, 600
    gw_w, gw_h = 100, 130
    # Outer bay frame
    draw.rounded_rectangle([gw_x - gw_w//2 - 8, gw_y - gw_h//2 - 8, gw_x + gw_w//2 + 8, gw_y + gw_h//2 + 8], radius=14, fill=(50, 28, 14, 255))
    draw.rounded_rectangle([gw_x - gw_w//2 - 4, gw_y - gw_h//2 - 4, gw_x + gw_w//2 + 4, gw_y + gw_h//2 + 4], radius=12, fill=(180, 130, 50, 255))
    draw.rounded_rectangle([gw_x - gw_w//2, gw_y - gw_h//2, gw_x + gw_w//2, gw_y + gw_h//2], radius=10, fill=(35, 20, 10, 255))

    # 3 Arched window panes with glowing amber interior
    pane_w = 24
    for pi, px in enumerate([gw_x - 30, gw_x, gw_x + 30]):
        py_top = gw_y - gw_h//2 + 10
        py_bot = gw_y + gw_h//2 - 10
        # Glowing glass
        for y in range(py_top, py_bot):
            gt = (y - py_top) / (py_bot - py_top)
            # Amber glow gradient
            gr = int(255 - gt * 25)
            gg = int(205 - gt * 60)
            gb = int(75 - gt * 50)
            draw.line([(px - pane_w//2, y), (px + pane_w//2, y)], fill=(gr, gg, gb, 255))

        # Diamond mullions
        draw.line([(px - pane_w//2, py_top + 30), (px + pane_w//2, py_top + 50)], fill=(70, 40, 20, 200), width=2)
        draw.line([(px - pane_w//2, py_top + 50), (px + pane_w//2, py_top + 30)], fill=(70, 40, 20, 200), width=2)
        draw.line([(px - pane_w//2, py_top + 65), (px + pane_w//2, py_top + 85)], fill=(70, 40, 20, 200), width=2)
        draw.line([(px - pane_w//2, py_top + 85), (px + pane_w//2, py_top + 65)], fill=(70, 40, 20, 200), width=2)

        # Pane frame
        draw.rounded_rectangle([px - pane_w//2, py_top, px + pane_w//2, py_bot], radius=6, outline=(60, 32, 16, 255), width=2)

    # 5. Round Maritime Brass Portholes
    # Upper deck row 1
    porthole_x_row1 = [435, 605, 775, 945, 1115, 1285, 1455, 1625, 1795]
    row1_y = int(y0 + 2.5 * plank_h)

    # Lower deck row 2 (alternating)
    porthole_x_row2 = [520, 860, 1200, 1540]
    row2_y = int(y0 + 5.5 * plank_h)

    def draw_porthole(cx, cy, r_outer=27, r_inner=18):
        # Drop shadow
        draw.ellipse([cx - r_outer - 3, cy - r_outer + 2, cx + r_outer + 3, cy + r_outer + 7], fill=(20, 10, 5, 150))
        # Outer brass ring
        for r in range(r_outer, r_inner, -1):
            t = (r - r_inner) / (r_outer - r_inner)
            # Metallic reflection gradient
            br = int(180 + t * 45)
            bg = int(135 + t * 40)
            bb = int(45 + t * 25)
            draw.ellipse([cx - r, cy - r, cx + r, cy + r], outline=(br, bg, bb, 255), width=2)

        # Brass rim highlight (top-left) & shadow (bottom-right)
        draw.arc([cx - r_outer, cy - r_outer, cx + r_outer, cy + r_outer], start=135, end=315, fill=(255, 240, 170, 255), width=2)
        draw.arc([cx - r_outer, cy - r_outer, cx + r_outer, cy + r_outer], start=-45, end=135, fill=(80, 50, 15, 255), width=2)

        # 8 Rivets around brass bezel
        for ang_deg in range(0, 360, 45):
            rad = math.radians(ang_deg)
            riv_r = (r_outer + r_inner) * 0.5
            riv_x = int(cx + math.cos(rad) * riv_r)
            riv_y = int(cy + math.sin(rad) * riv_r)
            draw.ellipse([riv_x - 2, riv_y - 2, riv_x + 2, riv_y + 2], fill=(255, 235, 140, 255))
            draw.ellipse([riv_x - 1, riv_y - 1, riv_x + 1, riv_y + 1], fill=(100, 65, 18, 255))

        # Deep inner rim
        draw.ellipse([cx - r_inner, cy - r_inner, cx + r_inner, cy + r_inner], fill=(25, 16, 10, 255))

        # Glass circle with sky reflection
        r_glass = r_inner - 2
        for y in range(cy - r_glass, cy + r_glass + 1):
            dy = y - cy
            dx = int(math.sqrt(max(0, r_glass*r_glass - dy*dy)))
            gt = (y - (cy - r_glass)) / (2 * r_glass)
            # Sky reflection gradient (deep azure to crystal blue)
            gr = int(45 + gt * 45)
            gg = int(115 + gt * 65)
            gb = int(185 + gt * 55)
            draw.line([(cx - dx, y), (cx + dx, y)], fill=(gr, gg, gb, 255))

        # Crisp diagonal glare streak on glass (45 degrees)
        glare_poly = [
            (cx - r_glass * 0.65, cy - r_glass * 0.2),
            (cx - r_glass * 0.2, cy - r_glass * 0.65),
            (cx + r_glass * 0.15, cy - r_glass * 0.4),
            (cx - r_glass * 0.4, cy + r_glass * 0.15),
        ]
        draw.polygon(glare_poly, fill=(255, 255, 255, 190))
        # Smaller second glint
        glare2 = [
            (cx + r_glass * 0.15, cy + r_glass * 0.4),
            (cx + r_glass * 0.4, cy + r_glass * 0.15),
            (cx + r_glass * 0.55, cy + r_glass * 0.28),
            (cx + r_glass * 0.28, cy + r_glass * 0.55),
        ]
        draw.polygon(glare2, fill=(255, 255, 255, 150))

    for px in porthole_x_row1:
        draw_porthole(px, row1_y, 25, 17)

    for px in porthole_x_row2:
        draw_porthole(px, row2_y, 23, 15)

    # 6. Mid-Ship Cargo Hatch (x = 1000..1060, y = 675..765)
    ch_x0, ch_x1 = 995, 1065
    ch_y0, ch_y1 = int(y0 + 6.2 * plank_h), int(y0 + 8.6 * plank_h)
    # Heavy dark oak frame
    draw.rectangle([ch_x0 - 4, ch_y0 - 4, ch_x1 + 4, ch_y1 + 4], fill=(35, 20, 10, 255))
    draw.rectangle([ch_x0, ch_y0, ch_x1, ch_y1], fill=(75, 42, 22, 255))
    # Vertical door seam
    mid_ch = (ch_x0 + ch_x1) // 2
    draw.line([(mid_ch, ch_y0), (mid_ch, ch_y1)], fill=(30, 15, 8, 255), width=2)
    # Iron hinge straps
    for hy in [ch_y0 + 16, ch_y1 - 16]:
        draw.rectangle([ch_x0 + 4, hy - 4, mid_ch - 4, hy + 4], fill=(55, 60, 68, 255))
        draw.rectangle([mid_ch + 4, hy - 4, ch_x1 - 4, hy + 4], fill=(55, 60, 68, 255))
        draw.ellipse([ch_x0 + 8, hy - 2, ch_x0 + 12, hy + 2], fill=(160, 170, 180, 255))
        draw.ellipse([ch_x1 - 12, hy - 2, ch_x1 - 8, hy + 2], fill=(160, 170, 180, 255))
    # Brass door ring handles
    draw.ellipse([mid_ch - 14, (ch_y0+ch_y1)//2 - 6, mid_ch - 4, (ch_y0+ch_y1)//2 + 6], outline=(220, 175, 60, 255), width=2)
    draw.ellipse([mid_ch + 4, (ch_y0+ch_y1)//2 - 6, mid_ch + 14, (ch_y0+ch_y1)//2 + 6], outline=(220, 175, 60, 255), width=2)

    # 7. Forward Stowed Sky-Anchor (Proa, x = 1840, y = 600..740)
    # Traditional admiralty anchor pinned against the hull
    anc_x, anc_y = 1845, 660
    # Shank
    draw.line([(anc_x, anc_y - 65), (anc_x, anc_y + 55)], fill=(45, 48, 55, 255), width=8)
    draw.line([(anc_x - 1, anc_y - 65), (anc_x - 1, anc_y + 55)], fill=(90, 95, 105, 255), width=2)
    # Stock (wooden crossbar at top)
    draw.line([(anc_x - 30, anc_y - 45), (anc_x + 30, anc_y - 45)], fill=(120, 75, 40, 255), width=8)
    draw.line([(anc_x - 30, anc_y - 48), (anc_x + 30, anc_y - 48)], fill=(165, 110, 60, 255), width=2)
    # Ring
    draw.ellipse([anc_x - 14, anc_y - 85, anc_x + 14, anc_y - 57], outline=(60, 65, 75, 255), width=5)
    # Flukes (curved arms at bottom)
    draw.arc([anc_x - 38, anc_y + 15, anc_x + 38, anc_y + 75], start=0, end=180, fill=(45, 48, 55, 255), width=8)
    # Triangular fluke tips
    draw.polygon([(anc_x - 42, anc_y + 35), (anc_x - 34, anc_y + 45), (anc_x - 26, anc_y + 30)], fill=(75, 80, 90, 255))
    draw.polygon([(anc_x + 42, anc_y + 35), (anc_x + 34, anc_y + 45), (anc_x + 26, anc_y + 30)], fill=(75, 80, 90, 255))
    # Anchor securing straps
    draw.rectangle([anc_x - 12, anc_y - 20, anc_x + 12, anc_y - 12], fill=(200, 150, 50, 255))
    draw.rectangle([anc_x - 12, anc_y + 25, anc_x + 12, anc_y + 33], fill=(200, 150, 50, 255))

    # 8. Stern Brass Navigation Lantern (Farol de Popa, x = 205, y = 525)
    lan_x, lan_y = 208, 535
    # Wall bracket
    draw.line([(lan_x - 16, lan_y - 15), (lan_x, lan_y - 10)], fill=(140, 95, 30, 255), width=4)
    draw.line([(lan_x - 16, lan_y + 15), (lan_x, lan_y + 5)], fill=(140, 95, 30, 255), width=4)
    # Lantern cap (brass dome)
    draw.polygon([(lan_x - 12, lan_y - 12), (lan_x + 12, lan_y - 12), (lan_x, lan_y - 26)], fill=(215, 165, 55, 255))
    draw.ellipse([lan_x - 4, lan_y - 32, lan_x + 4, lan_y - 24], fill=(255, 230, 130, 255))
    # Glass cage with warm glowing flame
    draw.rectangle([lan_x - 10, lan_y - 12, lan_x + 10, lan_y + 14], fill=(255, 210, 80, 240))
    draw.ellipse([lan_x - 5, lan_y - 6, lan_x + 5, lan_y + 8], fill=(255, 255, 220, 255)) # Flame
    # Cage struts
    draw.line([(lan_x - 10, lan_y - 12), (lan_x - 10, lan_y + 14)], fill=(80, 50, 15, 255), width=2)
    draw.line([(lan_x + 10, lan_y - 12), (lan_x + 10, lan_y + 14)], fill=(80, 50, 15, 255), width=2)
    draw.line([(lan_x, lan_y - 12), (lan_x, lan_y + 14)], fill=(80, 50, 15, 255), width=1)
    # Base
    draw.rectangle([lan_x - 12, lan_y + 14, lan_x + 12, lan_y + 20], fill=(180, 130, 45, 255))

    # 9. Ornamental Brass Plaque (Placa Central)
    # Centered around x = 1200, y = 512
    pl_x, pl_y = 1200, y0 + 30
    pl_w, pl_h = 240, 32
    draw.rounded_rectangle([pl_x - pl_w//2 - 2, pl_y - pl_h//2 - 2, pl_x + pl_w//2 + 2, pl_y + pl_h//2 + 2], radius=6, fill=(30, 18, 10, 255))
    draw.rounded_rectangle([pl_x - pl_w//2, pl_y - pl_h//2, pl_x + pl_w//2, pl_y + pl_h//2], radius=5, fill=(195, 150, 55, 255))
    draw.rounded_rectangle([pl_x - pl_w//2 + 3, pl_y - pl_h//2 + 3, pl_x + pl_w//2 - 3, pl_y + pl_h//2 - 3], radius=4, fill=(85, 55, 18, 255))
    # Brass filigree scroll inside
    draw.line([(pl_x - pl_w//2 + 15, pl_y), (pl_x + pl_w//2 - 15, pl_y)], fill=(235, 195, 90, 255), width=2)
    draw.ellipse([pl_x - 8, pl_y - 8, pl_x + 8, pl_y + 8], fill=(255, 230, 130, 255))
    draw.ellipse([pl_x - 4, pl_y - 4, pl_x + 4, pl_y + 4], fill=(130, 85, 25, 255))

    # Save output
    out_path = 'Assets/Sprites/ShipExteriorCover.png'
    cover.save(out_path)
    print(f'Successfully created {out_path}')

    # Also composite over base for inspection
    merged = Image.alpha_composite(base, cover)
    merged.save('scratch/full_exterior_ship_preview.png')
    thumb = merged.resize((550, 275), Image.Resampling.LANCZOS)
    thumb.save('scratch/full_exterior_ship_thumb.png')
    print('Saved full_exterior_ship_thumb.png')

if __name__ == '__main__':
    create_exterior_hull_cover()
