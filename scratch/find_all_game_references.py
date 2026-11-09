import os

games = ['kenshi', 'fallout', 'rimworld', '60 seconds', 'ftl', 'tomodachi']
hits = []

for root, dirs, files in os.walk('Assets'):
    for f in files:
        if f.endswith(('.cs', '.uxml', '.uss', '.asset', '.json')):
            p = os.path.join(root, f)
            try:
                with open(p, 'r', encoding='utf-8', errors='ignore') as fp:
                    for line_idx, line in enumerate(fp):
                        for g in games:
                            if g in line.lower():
                                hits.append((p, line_idx + 1, g, line.strip()))
            except Exception as e:
                pass

with open('scratch/found_references.txt', 'w', encoding='utf-8') as out:
    for h in hits:
        out.write(f"{h[0]}:{h[1]} [{h[2]}] -> {h[3]}\n")

print(f"Total occurrences found: {len(hits)}")
