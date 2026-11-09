with open('Assets/Scripts/Core/GameState.cs', 'r', encoding='utf-8') as f:
    text = f.read()

old_decl = """        public readonly HashSet<CrewDefinition> usedCrewDefinitions = new HashSet<CrewDefinition>();"""
new_decl = """        public readonly Queue<CrewMember> PendingCustomizationCrew = new Queue<CrewMember>();
        public event System.Action<CrewMember> OnCrewRecruited;
        private readonly HashSet<CrewDefinition> usedCrewDefinitions = new HashSet<CrewDefinition>();"""

if old_decl in text:
    text = text.replace(old_decl, new_decl, 1)
elif "private readonly HashSet<CrewDefinition> usedCrewDefinitions = new HashSet<CrewDefinition>();" in text:
    text = text.replace(
        "private readonly HashSet<CrewDefinition> usedCrewDefinitions = new HashSet<CrewDefinition>();",
        """public readonly Queue<CrewMember> PendingCustomizationCrew = new Queue<CrewMember>();
        public event System.Action<CrewMember> OnCrewRecruited;
        private readonly HashSet<CrewDefinition> usedCrewDefinitions = new HashSet<CrewDefinition>();""",
        1
    )

old_add = """            Crew.Add(member);
            return member;"""
new_add = """            Crew.Add(member);
            PendingCustomizationCrew.Enqueue(member);
            OnCrewRecruited?.Invoke(member);
            return member;"""

text = text.replace(old_add, new_add, 1)

with open('Assets/Scripts/Core/GameState.cs', 'w', encoding='utf-8') as f:
    f.write(text)
print("Updated GameState with PendingCustomizationCrew")
