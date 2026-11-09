with open('Assets/Scripts/UI/Phase1UIController.cs', 'r', encoding='utf-8') as f:
    text = f.read()

old_step = """        private void StepOption(ref string currentId, int dir, List<CustomizationPartOption> list)
        {
            if (list == null || list.Count == 0) return;
            int idx = list.FindIndex(o => o.id == currentId);"""

new_step = """        private void StepOption(ref string currentId, int dir, List<CustomizationPartOption> list)
        {
            if (list == null || list.Count == 0) return;
            string targetId = currentId;
            int idx = list.FindIndex(o => o.id == targetId);"""

text = text.replace(old_step, new_step, 1)

with open('Assets/Scripts/UI/Phase1UIController.cs', 'w', encoding='utf-8') as f:
    f.write(text)

print("Fixed CS1628 in StepOption")
