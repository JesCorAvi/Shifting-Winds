import re

with open('Assets/Scripts/Data/MapLibrary.cs', 'r', encoding='utf-8') as f:
    text = f.read()

patterns = re.findall(r'(p\d)\.patternName\s*=\s*"([^"]+)";.*?connections\s*=\s*new List<WindConnection>\s*\{([^}]+)\};', text, re.DOTALL)
for pid, name, body in patterns:
    conns = re.findall(r'new WindConnection\((\d+),\s*(\d+)', body)
    from_0 = [c[1] for c in conns if c[0] == '0']
    print(f'{pid}: {name}')
    print(f'  from 0: {from_0}')
    print(f'  all conns: {conns}')
