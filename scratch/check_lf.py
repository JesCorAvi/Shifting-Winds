with open('Assets/Scripts/Core/GameState.cs', 'rb') as f:
    data = f.read()

target = b"""        public bool TryRecruitNext(out string message)"""
print("Found target:", target in data)
if not target in data:
    target_lf = b"""public bool TryRecruitNext"""
    print("Found substr:", target_lf in data)
