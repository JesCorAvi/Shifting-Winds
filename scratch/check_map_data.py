with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

import re

print("--- BIOMES ---")
for m in re.finditer(r'b\.biomeId\s*=\s*"([^"]+)";\s*b\.displayName\s*=\s*"([^"]+)";\s*b\.category\s*=\s*BiomeCategory\.([^;]+);', text):
    print(f"{m.group(1)}: {m.group(2)} ({m.group(3)})")

print("\n--- MAP NODES ---")
for m in re.finditer(r'node\.nodeId\s*=\s*"([^"]+)";\s*node\.displayName\s*=\s*"([^"]+)";', text):
    print(f"{m.group(1)}: {m.group(2)}")

print("\n--- WIND PATTERNS ---")
for m in re.finditer(r'p\d*\.patternId\s*=\s*"([^"]+)";\s*p\d*\.patternName\s*=\s*"([^"]+)";\s*p\d*\.dramaticSubtitle\s*=\s*"([^"]+)";', text):
    print(f"{m.group(1)}: {m.group(2)} - {m.group(3)}")
