with open('scratch/found_references.txt', 'r', encoding='utf-8') as f:
    for line in f:
        clean = line.encode('ascii', errors='replace').decode('ascii')
        print(clean.strip())
