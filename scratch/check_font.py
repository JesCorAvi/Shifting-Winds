with open('Assets/UI/Phase1.uss', 'r', encoding='utf-8') as f:
    for line in f:
        if 'font' in line:
            print(line.strip())
